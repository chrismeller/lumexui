// Copyright (c) LumexUI 2024
// LumexUI licenses this file to you under the MIT license
// See the license here https://github.com/chrismeller/lumexui/blob/main/LICENSE

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using LumexUI.Common;
using LumexUI.Styles;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace LumexUI;

/// <summary>
/// Represents a base component for form input field components.
/// </summary>
/// <typeparam name="TValue">The type of the input value.</typeparam>
public abstract partial class LumexInputFieldBase<TValue> : LumexInputBase<TValue>,
	ISlotComponent<InputFieldSlots>,
	IAsyncDisposable
{
	private const string JavaScriptFile = "./_content/LumexUI/js/components/input.js";

	/// <summary>
	/// Gets or sets content to be rendered at the start of the textbox.
	/// </summary>
	[Parameter] public RenderFragment? StartContent { get; set; }

	/// <summary>
	/// Gets or sets content to be rendered at the end of the textbox.
	/// </summary>
	[Parameter] public RenderFragment? EndContent { get; set; }

	/// <summary>
	/// Gets or sets the label for the textbox.
	/// </summary>
	[Parameter] public string? Label { get; set; }

	/// <summary>
	/// Gets or sets the placeholder for the textbox.
	/// </summary>
	[Parameter] public string? Placeholder { get; set; }

	/// <summary>
	/// Gets or sets the description for the textbox.
	/// </summary>
	[Parameter] public string? Description { get; set; }

	/// <summary>
	/// Gets or sets the error message for the textbox.
	/// This message is displayed only when the textbox is invalid.
	/// </summary>
	[Parameter] public string? ErrorMessage { get; set; }

	/// <summary>
	/// Gets or sets the variant for the textbox.
	/// </summary>
	/// <remarks>
	/// The default value is <see cref="InputVariant.Flat"/>
	/// </remarks>
	[Parameter] public InputVariant Variant { get; set; }

	/// <summary>
	/// Gets or sets the border radius of the textbox.
	/// </summary>
	[Parameter] public Radius? Radius { get; set; }

	/// <summary>
	/// Gets or sets the placement of the label for the textbox.
	/// </summary>
	/// <remarks>
	/// The default value is <see cref="LabelPlacement.Inside"/>
	/// </remarks>
	[Parameter] public LabelPlacement LabelPlacement { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the textbox is full-width.
	/// </summary>
	/// <remarks>
	/// The default value is <see langword="true"/>
	/// </remarks>
	[Parameter] public bool FullWidth { get; set; } = true;

	/// <summary>
	/// Gets or sets a value indicating whether the textbox should have a clear button.
	/// </summary>
	[Parameter] public bool Clearable { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the textbox should automatically receive focus.
	/// </summary>
	[Parameter] public bool Autofocus { get; set; }

	/// <summary>
	/// Gets or sets a callback that is fired when the value in the textbox is cleared.
	/// </summary>
	[Parameter] public EventCallback OnCleared { get; set; }

	/// <summary>
	/// Gets or sets the CSS class names for the textbox slots.
	/// </summary>
	[Parameter] public InputFieldSlots? Classes { get; set; }

	[Inject] protected IJSRuntime JSRuntime { get; set; } = default!;

	/// <summary>
	/// Gets or sets the validation error message of the input.
	/// </summary>
	protected string? ValidationMessage { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether the input is filled or focused.
	/// </summary>
	protected virtual bool FilledOrFocused =>
		Focused ||
		HasValue ||
		StartContent is not null ||
		!string.IsNullOrEmpty( Placeholder );

	private protected override string? RootClass =>
		TwMerge.Merge( InputField.GetStyles( this ) );

	protected string? LabelClass =>
		TwMerge.Merge( InputField.GetLabelStyles( this ) );

	private string? MainWrapperClass =>
		TwMerge.Merge( InputField.GetMainWrapperStyles( this ) );

	protected string? InputWrapperClass =>
		TwMerge.Merge( InputField.GetInputWrapperStyles( this ) );

	protected string? InnerWrapperClass =>
		TwMerge.Merge( InputField.GetInnerWrapperStyles( this ) );

	protected string? InputClass =>
		TwMerge.Merge( InputField.GetInputStyles( this ) );

	protected string? ClearButtonClass =>
		TwMerge.Merge( InputField.GetClearButtonStyles( this ) );

	protected string? HelperWrapperClass =>
		TwMerge.Merge( InputField.GetHelperWrapperStyles( this ) );

	protected string? DescriptionClass =>
		TwMerge.Merge( InputField.GetDescriptionStyles( this ) );

	protected string? ErrorMessageClass =>
		TwMerge.Merge( InputField.GetErrorMessageStyles( this ) );

	protected bool HasHelper =>
		!string.IsNullOrEmpty( Description ) ||
		!string.IsNullOrEmpty( ErrorMessage ) ||
		!string.IsNullOrEmpty( ValidationMessage );
	protected bool HasValue => !string.IsNullOrEmpty( CurrentValueAsString );

	/// <summary>
	/// Gets the text to render in the input element.
	/// </summary>
	/// <remarks>
	/// This is what the user typed for as long as nothing else has changed the value. The value itself can lag behind
	/// the text (while a debounce is pending) or format differently ("1.0" is 1), and rendering it would replace the
	/// text while the user is typing.
	/// </remarks>
	private protected string? InputText =>
		_hasTypedText && EqualityComparer<TValue>.Default.Equals( Value, _typedTextValue )
			? _typedText
			: CurrentValueAsString;

	protected bool ClearButtonVisible => ( Clearable || OnCleared.HasDelegate ) && HasValue;

	private readonly RenderFragment _renderMainWrapper;
	private readonly RenderFragment _renderInputWrapper;
	private readonly RenderFragment _renderHelperWrapper;

	private bool _hasTypedText;
	private string? _typedText;
	private TValue? _typedTextValue; // The value when the text was typed, or the one that was then parsed from it.

	private string _inputType = default!;
	private Task<IJSObjectReference>? _jsModule;

	/// <summary>
	/// Initializes a new instance of the <see cref="LumexInputFieldBase{TValue}"/>.
	/// </summary>
	public LumexInputFieldBase()
	{
		_renderMainWrapper = RenderMainWrapper;
		_renderInputWrapper = RenderInputWrapper;
		_renderHelperWrapper = RenderHelperWrapper;

		As = "div";
	}

	/// <inheritdoc />
	public override async Task SetParametersAsync( ParameterView parameters )
	{
		await base.SetParametersAsync( parameters );

		if( parameters.TryGetValue<LabelPlacement>( nameof( LabelPlacement ), out var labelPlacement ) )
		{
			LabelPlacement = labelPlacement;
		}
		// Default LabelPlacement to 'Outside' if the label and its placement are not set
		else if( !parameters.TryGetValue<string>( nameof( Label ), out var _ ) )
		{
			LabelPlacement = LabelPlacement.Outside;
		}
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync( bool firstRender )
	{
		if( firstRender )
		{
			await GetJsModuleAsync();

			if( Autofocus )
			{
				await FocusAsync();
			}
		}
	}

	/// <summary>
	/// Handles input events asynchronously.
	/// </summary>
	/// <remarks>
	/// Override this method in a derived class to implement custom logic for handling input changes.
	/// </remarks>
	/// <param name="args">The change event arguments.</param>
	/// <returns>A <see cref="Task"/> representing the asynchronous value input operation.</returns>
	protected abstract Task OnInputAsync( ChangeEventArgs args );

	/// <summary>
	/// Handles change events asynchronously.
	/// </summary>
	/// <remarks>
	/// Override this method in a derived class to implement custom logic that responds to change events.
	/// </remarks>
	/// <param name="args">The change event arguments.</param>
	/// <returns>A <see cref="Task"/> representing the asynchronous value change operation.</returns>
	protected abstract Task OnChangeAsync( ChangeEventArgs args );

	/// <summary>
	/// Handles the text the user types. The input element must bind to it with <c>@bind:set</c> and not
	/// <c>@oninput</c>: only then does Blazor know that the element already has this text. Otherwise it sends the text
	/// back, and on a slow connection that overwrites whatever was typed in the meantime.
	/// </summary>
	private protected Task OnTextTypedAsync( string? text )
	{
		_hasTypedText = true;
		_typedText = text;
		_typedTextValue = Value;

		return OnInputAsync( new ChangeEventArgs { Value = text } );
	}

	/// <summary>
	/// Goes back to rendering the formatted value instead of what the user typed.
	/// </summary>
	private protected void DiscardTypedText()
	{
		_hasTypedText = false;
	}

	/// <inheritdoc />
	private protected override void OnValueParsed( TValue? value )
	{
		_typedTextValue = value;
	}

	/// <inheritdoc />
	protected override bool TryParseValueFromString( string? value, [MaybeNullWhen( false )] out TValue result )
	{
		return BindConverter.TryConvertTo( value, CultureInfo.InvariantCulture, out result );
	}

	/// <inheritdoc />
	protected override async ValueTask SetValidationMessageAsync()
	{
		// An empty value on a non-required field is valid by definition. Skip the native
		// validity probe so transient `badInput` (e.g. a partially-cleared date input that
		// reports value="" but validity.badInput=true) doesn't surface as an error.
		if( !Required && !HasValue )
		{
			ValidationMessage = null;
		}
		else
		{
			var jsModule = await GetJsModuleAsync();
			ValidationMessage = await jsModule.InvokeAsync<string>( "input.getValidationMessage", ElementReference );
		}

		Invalid = !string.IsNullOrEmpty( ErrorMessage ) ||
				  !string.IsNullOrEmpty( ValidationMessage );
	}

	/// <summary>
	/// Sets the input type for the input field.
	/// </summary>
	/// <param name="type">The input type to set (e.g., "text", "number", "password").</param>
	protected void SetInputType( string type )
	{
		_inputType = type;
	}

	protected async Task FocusInputAsync()
	{
		if( !Disabled && !ReadOnly )
		{
			await FocusAsync();
		}
	}

	protected async Task ClearAsync( MouseEventArgs args )
	{
		await ClearAsyncCore();
	}

	protected async Task ClearAsync( KeyboardEventArgs args )
	{
		if( args.Code is "Enter" or "Space" )
		{
			await ClearAsyncCore();
		}
	}

	/// <summary>
	/// Gets the input's script, importing it the first time. The user can type before the import has finished, so
	/// everything that needs the script must wait for it here.
	/// </summary>
	private Task<IJSObjectReference> GetJsModuleAsync()
	{
		return _jsModule ??= JSRuntime.InvokeAsync<IJSObjectReference>( "import", JavaScriptFile ).AsTask();
	}

	private async Task ClearAsyncCore()
	{
		DiscardTypedText();
		await SetCurrentValueAsync( default );
		await OnCleared.InvokeAsync();
		await FocusAsync();
	}

	/// <inheritdoc />
	public virtual async ValueTask DisposeAsync()
	{
		try
		{
			if( _jsModule is { IsCompletedSuccessfully: true } )
			{
				var jsModule = await _jsModule.ConfigureAwait( false );
				await jsModule.DisposeAsync().ConfigureAwait( false );
			}
		}
		catch( Exception ex ) when( ex is JSDisconnectedException or OperationCanceledException )
		{
			// The JSRuntime side may routinely be gone already if the reason we're disposing is that
			// the client disconnected. This is not an error.
		}
	}
}

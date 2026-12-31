# Changelog

## [3.0.3](https://github.com/chrismeller/lumexui/compare/v3.0.2...v3.0.3) (2026-12-31)


### Dependency Updates

* update .net sdk and images ([#61](https://github.com/chrismeller/lumexui/issues/61)) ([d5f3d03](https://github.com/chrismeller/lumexui/commit/d5f3d03e63ef22727c5a8f21c113cab7378a4da1))
* update actions/cache action to v6 ([#66](https://github.com/chrismeller/lumexui/issues/66)) ([6a4ef43](https://github.com/chrismeller/lumexui/commit/6a4ef436e2f5d905f5212afc18152ff757aa9909))
* update actions/checkout action to v7 ([#67](https://github.com/chrismeller/lumexui/issues/67)) ([a3e80c8](https://github.com/chrismeller/lumexui/commit/a3e80c84f0253bbab027e13d147760853dd8592e))
* update actions/setup-dotnet action to v6 ([#68](https://github.com/chrismeller/lumexui/issues/68)) ([ecda3ae](https://github.com/chrismeller/lumexui/commit/ecda3aef9f48574965fc59a2c16433ff43fe000e))
* update amannn/action-semantic-pull-request action to v6.1.5 ([#64](https://github.com/chrismeller/lumexui/issues/64)) ([bea1964](https://github.com/chrismeller/lumexui/commit/bea1964e5851bbfaf82f15e179e51aa18caed311))
* update codecov/codecov-action action to v7 ([#69](https://github.com/chrismeller/lumexui/issues/69)) ([9054012](https://github.com/chrismeller/lumexui/commit/90540126ed83377f219ae3dda6388acbaee04c85))
* update dependency @floating-ui/dom to v1.8.1 ([#65](https://github.com/chrismeller/lumexui/issues/65)) ([988953d](https://github.com/chrismeller/lumexui/commit/988953d9dd536732cedad961b6ed9ce06b24dfb1))
* update dependency markdig to 1.8.0 ([#75](https://github.com/chrismeller/lumexui/issues/75)) ([b7da8fe](https://github.com/chrismeller/lumexui/commit/b7da8fe48e2b681ca40a3d4bed7f0bb8674a5304))
* update dependency microsoft.net.test.sdk to 18.13.0 ([#77](https://github.com/chrismeller/lumexui/issues/77)) ([e4bbbb2](https://github.com/chrismeller/lumexui/commit/e4bbbb29bb19d3f7a298119ad67680d31fb13c89))
* update dotnet monorepo ([#71](https://github.com/chrismeller/lumexui/issues/71)) ([6a5d09c](https://github.com/chrismeller/lumexui/commit/6a5d09cea32b35980b80a66ab66a80f8a9f31fbd))
* update github/codeql-action action to v4 ([#70](https://github.com/chrismeller/lumexui/issues/70)) ([595fde0](https://github.com/chrismeller/lumexui/commit/595fde01af2a6662b89381b6996f2ead3e1b79ae))
* update googleapis/release-please-action action to v5.0.4 ([#72](https://github.com/chrismeller/lumexui/issues/72)) ([7127a1a](https://github.com/chrismeller/lumexui/commit/7127a1ae3bce0ac6be671f786db3f1113976e4ea))
* update jdx/mise-action digest to 52c224d ([#76](https://github.com/chrismeller/lumexui/issues/76)) ([de0c8ba](https://github.com/chrismeller/lumexui/commit/de0c8ba14bb5fcb1b1e465ae66517ba658238d99))
* update jdx/mise-action digest to a5ec3d5 ([#60](https://github.com/chrismeller/lumexui/issues/60)) ([d786509](https://github.com/chrismeller/lumexui/commit/d786509c93a7b09c3891ba631132406b41e4efb7))
* update LumexUI.Motion to 0.2.1 ([#78](https://github.com/chrismeller/lumexui/issues/78)) ([549a0a5](https://github.com/chrismeller/lumexui/commit/549a0a5d2210afd1f318a716512ad082662e8612))
* update pnpm to v10.34.10 ([#73](https://github.com/chrismeller/lumexui/issues/73)) ([97b8391](https://github.com/chrismeller/lumexui/commit/97b8391c179d9f5c04ee0d1ce7401ec2ecc6dfa2))
* update xunit and microsoft.testing.platform ([#74](https://github.com/chrismeller/lumexui/issues/74)) ([9ee1606](https://github.com/chrismeller/lumexui/commit/9ee160642d01beaca718fd28f245cd12debee128))

## [3.0.2](https://github.com/chrismeller/lumexui/compare/v3.0.1...v3.0.2) (2026-12-27)


### Bug Fixes

* accept typing before the input's script has loaded ([#58](https://github.com/chrismeller/lumexui/issues/58)) ([55cf56b](https://github.com/chrismeller/lumexui/commit/55cf56bd40d8c31cbd50694347f1d090db0f0e44))


### Dependency Updates

* pin dependencies ([#13](https://github.com/chrismeller/lumexui/issues/13)) ([b33c8e5](https://github.com/chrismeller/lumexui/commit/b33c8e5b12b3b9b39968f906a40684dcaf7429e2))

## [3.0.1](https://github.com/chrismeller/lumexui/compare/v3.0.0...v3.0.1) (2026-12-27)


### Bug Fixes

* keep what the user types when a render arrives late ([#57](https://github.com/chrismeller/lumexui/issues/57)) ([58ee230](https://github.com/chrismeller/lumexui/commit/58ee2304e6bba8b8f8fb75cbb9fa53085c00f1d4))


### Dependency Updates

* update dependency rollup to v4.71.1 ([#53](https://github.com/chrismeller/lumexui/issues/53)) ([5c815ae](https://github.com/chrismeller/lumexui/commit/5c815ae04c1a68bcda14e5dd04bb702fd8d5d63f))

## [3.0.0](https://github.com/chrismeller/lumexui/compare/v2.5.0...v3.0.0) (2026-11-23)


### ⚠ BREAKING CHANGES

* the package no longer contains net8.0 or net9.0 builds. Consumers must target net10.0.

### Features

* target .NET 10 only ([#30](https://github.com/chrismeller/lumexui/issues/30)) ([a7e9307](https://github.com/chrismeller/lumexui/commit/a7e9307f9a957969af7491a101dd89def509fb19))


### Dependency Updates

* update @floating-ui/dom to 1.8.0 ([#33](https://github.com/chrismeller/lumexui/issues/33)) ([7cd2092](https://github.com/chrismeller/lumexui/commit/7cd2092c060ebd7a5d947e54bcf00ad90e077001))
* update amannn/action-semantic-pull-request action to v6.1.3 ([#17](https://github.com/chrismeller/lumexui/issues/17)) ([a06c6c8](https://github.com/chrismeller/lumexui/commit/a06c6c8691e00fff0d6150888a74ccc836507e44))
* update dependency microsoft.aspnetcore.components.webassembly.server to 9.0.21 [security] ([#7](https://github.com/chrismeller/lumexui/issues/7)) ([c244b25](https://github.com/chrismeller/lumexui/commit/c244b256eae7f7a1f2e71e825d3e795dd83ff9ff))
* update jdx/mise-action digest to 924e7c5 ([#16](https://github.com/chrismeller/lumexui/issues/16)) ([a40378c](https://github.com/chrismeller/lumexui/commit/a40378cec76e140d00d4814d8ae98dbe136754b8))
* update pnpm to v10.34.5 [security] ([#8](https://github.com/chrismeller/lumexui/issues/8)) ([d9bb215](https://github.com/chrismeller/lumexui/commit/d9bb215a962a0c48c660c8356f8cdd481710d2c8))
* update TailwindMerge.NET to 1.5.0 ([#32](https://github.com/chrismeller/lumexui/issues/32)) ([126c0ee](https://github.com/chrismeller/lumexui/commit/126c0eeff34406b373d0b10930f58957221cee11))

## [2.5.0](https://github.com/chrismeller/lumexui/compare/v2.4.0...v2.5.0) (2026-11-21)


### Features

* use the bundled LumexUI.Motion fork and publish to GitHub Packages ([#1](https://github.com/chrismeller/lumexui/issues/1)) ([07803ae](https://github.com/chrismeller/lumexui/commit/07803aee242c382ef2bac5bd53502b3b82d74130))


### Bug Fixes

* **docs:** stop the docs generator racing the solution build ([fed4074](https://github.com/chrismeller/lumexui/commit/fed4074e0550b42529b9b79bf45416b90dadc9a1))


### Dependency Updates

* **config:** migrate config renovate.jsonc ([#9](https://github.com/chrismeller/lumexui/issues/9)) ([8ab4f31](https://github.com/chrismeller/lumexui/commit/8ab4f31a0f1586ce3ccc5d473a9878021ad63af3))

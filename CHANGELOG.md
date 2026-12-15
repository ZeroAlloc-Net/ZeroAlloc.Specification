# Changelog

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v2.0.1...ZeroAlloc.Specification-v2.0.2) (2026-12-15)


### Bug Fixes

* build with the strict analyzer set of the other libraries ([e89c3e6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/e89c3e6dfd7e7bfb187234319ff37f263d8f4db1))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v2.0.0...ZeroAlloc.Specification-v2.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#134](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/134)) ([6ed1f18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/6ed1f18bf44d172bd29d96b6db8892612ba44983))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.4.1...ZeroAlloc.Specification-v2.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* the ZeroAlloc.Specification package no longer ships net8.0 assets, so consumers must target net10.0 or later; ZA005, a specification nested in a containing type that is not partial, is now an error instead of a warning. See the Behaviour change section of the pull request for migration steps.

### Features

* target net10.0 and net11.0, drop net8.0 ([1c32484](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/1c324841c0021f45c47090aa7f261d4b091e91ee))


### Bug Fixes

* report ZA005 as an error instead of a warning when a containing type of a nested specification is not partial ([1c32484](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/1c324841c0021f45c47090aa7f261d4b091e91ee))

## [1.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.4.0...ZeroAlloc.Specification-v1.4.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#125](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/125)) ([37378ec](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/37378ec1e8a5b4732df588f8dd16e635bb44b881))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.3.3...ZeroAlloc.Specification-v1.4.0) (2026-11-11)


### Features

* add .NET 11 support ([#118](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/118)) ([6d76ac0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/6d76ac0c0d01e36c4db5f27b0d451a7da38433f8))


### Documentation

* add context7.json to claim the library on Context7 ([#115](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/115)) ([6efb82e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/6efb82e2a28a006b1e4a03163aa0f8aa1277a54c))

## [1.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.3.2...ZeroAlloc.Specification-v1.3.3) (2026-10-21)


### Documentation

* re-run the benchmarks pinned, with three launches ([#106](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/106)) ([9a0d853](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/9a0d853ecdc2b415003f1b15f98d350a6259aa81))

## [1.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.3.1...ZeroAlloc.Specification-v1.3.2) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#95](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/95)) ([f84dbdb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/f84dbdb734fb424a78e64a7c399135aba4d17eb4))

## [1.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.3.0...ZeroAlloc.Specification-v1.3.1) (2026-10-15)


### Documentation

* fix the composition-allocation contradiction and refresh the README ([#92](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/92)) ([afbfe85](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/afbfe852538c7c8b763ff25b2909324c3e1ccc2e))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.5...ZeroAlloc.Specification-v1.3.0) (2026-10-10)


### Features

* mark ZeroAlloc.Specification as AOT-compatible ([#84](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/84)) ([5bb9cf3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/5bb9cf3e2847e928eee27d1f934f93ab4a461249))

## [1.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.4...ZeroAlloc.Specification-v1.2.5) (2026-09-30)


### Bug Fixes

* generate nested, generic and global-namespace specs into the real type ([#82](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/82)) ([92f5b7a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/92f5b7a4d420b7f681e10dba2f42739795913fe4)), closes [#79](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/79)
* name generated files after the namespace and containing types ([#80](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/80)) ([5d5924b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/5d5924b78a31e4f047bb2127c4739bae2eb92ddf)), closes [#78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/78)

## [1.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.3...ZeroAlloc.Specification-v1.2.4) (2026-09-26)


### Bug Fixes

* mark released analyzer rules and public api as shipped and automate the move ([#73](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/73)) ([6861ae8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/6861ae8792052dc58d5d59543e0da15c08b35b33))

## [1.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.2...ZeroAlloc.Specification-v1.2.3) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#68](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/68)) ([491d3c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/491d3c23e88c1d88bd597f5f25ecc9cf49162c56))

## [1.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.1...ZeroAlloc.Specification-v1.2.2) (2026-09-20)


### Bug Fixes

* pack the rescue workflow at the single manifest version ([#66](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/66)) ([8a16184](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/8a161841b562a8a8bf1b94b22403065762838913))

## [1.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.2.0...ZeroAlloc.Specification-v1.2.1) (2026-09-20)


### Bug Fixes

* release every package at one version ([#64](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/64)) ([632cd13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/632cd13926b0467d6780e59e91b98ed31f0e4dba))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/compare/ZeroAlloc.Specification-v1.1.0...ZeroAlloc.Specification-v1.2.0) (2026-09-19)


### Features

* **benchmarks:** add Ardalis.Specification as competitor ([#30](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/30)) ([45a78ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/45a78ac006b53d9cb45116714d4342b2d3ad1ca5))


### Bug Fixes

* add a root catch-all release component so no commit releases nothing ([#59](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/59)) ([9382598](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/938259838c3797f43363ae4f1027d0da08365070))
* **ci:** stamp the assembly version when publishing from a manifest ([#58](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/58)) ([79f182a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/79f182a537c081e8033085ba4dbba23c904f5220))
* **release-please:** make publish job paths-driven for multi-component manifest ([#27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/27)) ([9fc061a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/9fc061a23497f864b0fe29b2646302bcc1d8a606))
* turn warnings into errors, and drop the dead package that blocked it ([#47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/issues/47)) ([55ae93e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Specification/commit/55ae93e57a8c78b50b745252bedac10881857719))

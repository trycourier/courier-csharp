# Changelog

## [8.6.5](https://github.com/trycourier/courier-csharp/compare/v8.6.4...v8.6.5) (2026-12-28)


### Documentation

* **api:** remove the provider title from the API reference ([#186](https://github.com/trycourier/courier-csharp/issues/186)) ([2e9efb1](https://github.com/trycourier/courier-csharp/commit/2e9efb1fd40217747b700aa383fbb4216f38f46c))

## [8.6.4](https://github.com/trycourier/courier-csharp/compare/v8.6.3...v8.6.4) (2026-12-28)


### Chores

* **api:** regenerate SDK ([#184](https://github.com/trycourier/courier-csharp/issues/184)) ([6608c6e](https://github.com/trycourier/courier-csharp/commit/6608c6ec60ed801e6ab1fb9ce476c91740403541))

## [8.6.3](https://github.com/trycourier/courier-csharp/compare/v8.6.2...v8.6.3) (2026-12-18)


### Documentation

* **api:** list GPT-6.3 Astra in JourneyAINode model ids [C-23640] ([#181](https://github.com/trycourier/courier-csharp/issues/181)) ([c985265](https://github.com/trycourier/courier-csharp/commit/c9852652b3339a7f4ef8a94f55650804f708cb5a))
* fix namespace and member names in AGENTS.md ([#183](https://github.com/trycourier/courier-csharp/issues/183)) ([5bb8b5c](https://github.com/trycourier/courier-csharp/commit/5bb8b5cefdeb9ea0d8ce384ea1e008a784bbac0c))

## [8.6.2](https://github.com/trycourier/courier-csharp/compare/v8.6.1...v8.6.2) (2026-12-15)


### Bug Fixes

* **api:** document the 409 when another save changed the draft [C-23367] ([#179](https://github.com/trycourier/courier-csharp/issues/179)) ([53e86c8](https://github.com/trycourier/courier-csharp/commit/53e86c8c18a28392f81db158393d47bfe25d542e))

## [8.6.1](https://github.com/trycourier/courier-csharp/compare/v8.6.0...v8.6.1) (2026-12-11)


### Documentation

* **api:** describe Handlebars variables by content scope on Elemental fields ([#177](https://github.com/trycourier/courier-csharp/issues/177)) ([a9d9f9d](https://github.com/trycourier/courier-csharp/commit/a9d9f9deb1aec5192bc03600a0fad4fde9b91320))

## [8.6.0](https://github.com/trycourier/courier-csharp/compare/v8.5.2...v8.6.0) (2026-12-10)


### Features

* **api:** add background_color to Elemental text runs ([#175](https://github.com/trycourier/courier-csharp/issues/175)) ([3e4ddae](https://github.com/trycourier/courier-csharp/commit/3e4ddae037ce7ca92abb322cc7affb423205cd85))

## [8.5.2](https://github.com/trycourier/courier-csharp/compare/v8.5.1...v8.5.2) (2026-12-08)


### Bug Fixes

* **api:** accept full alignment on text elements ([#174](https://github.com/trycourier/courier-csharp/issues/174)) ([f9489bd](https://github.com/trycourier/courier-csharp/commit/f9489bd1785f1c33305f54c48c96669bfefcf692))
* **api:** match text element fields and list limits to what the API accepts ([#172](https://github.com/trycourier/courier-csharp/issues/172)) ([af065dc](https://github.com/trycourier/courier-csharp/commit/af065dc5759fd50c91ec4129b75da0b06205a9ce))

## [8.5.1](https://github.com/trycourier/courier-csharp/compare/v8.5.0...v8.5.1) (2026-12-07)


### Bug Fixes

* **api:** require type on every Elemental node in requests ([#170](https://github.com/trycourier/courier-csharp/issues/170)) ([fefb07e](https://github.com/trycourier/courier-csharp/commit/fefb07e49e27cd4c8e90136f77aa6cf33d9b83c0))


### Documentation

* **api:** correct wait_period and x-idempotency-expiration descriptions ([#171](https://github.com/trycourier/courier-csharp/issues/171)) ([ddd40df](https://github.com/trycourier/courier-csharp/commit/ddd40df79a46e9d3d9aa02ceec02454777d54443))
* **api:** re-adding a list subscriber keeps their preferences ([#168](https://github.com/trycourier/courier-csharp/issues/168)) ([f9c1d86](https://github.com/trycourier/courier-csharp/commit/f9c1d86982a27d6942fd44bb3a4c3c2973fd73b5))

## [8.5.0](https://github.com/trycourier/courier-csharp/compare/v8.4.3...v8.5.0) (2026-12-07)


### Features

* **api:** accept automation step conditions, Elemental text runs, typed audience values and JSON Patch values ([#167](https://github.com/trycourier/courier-csharp/issues/167)) ([11be0f0](https://github.com/trycourier/courier-csharp/commit/11be0f05e7ac45ec8eb78181146b1ef32e6f9d6e))


### Bug Fixes

* **agent-tools:** keep slash ids in one path segment, drop null and empty query values, refuse misplaced arguments ([#163](https://github.com/trycourier/courier-csharp/issues/163)) ([363a0ea](https://github.com/trycourier/courier-csharp/commit/363a0ea699e5ac4c4b070946b05ab6eaae71aaf8))
* **api:** drop `if` from ElementalMetaNode [C-23114] ([#165](https://github.com/trycourier/courier-csharp/issues/165)) ([2d7b7e8](https://github.com/trycourier/courier-csharp/commit/2d7b7e83abd3f477ce39f8471bf8a7d04a03ff1d))
* **api:** tenant template published_at is null for a never-published draft [C-23174] ([#166](https://github.com/trycourier/courier-csharp/issues/166)) ([dccc4df](https://github.com/trycourier/courier-csharp/commit/dccc4dfa305cd5cbea08f1cf0f132cca7cc1b92e))

## [8.4.3](https://github.com/trycourier/courier-csharp/compare/v8.4.2...v8.4.3) (2026-12-03)


### Bug Fixes

* **api:** metrics take lookback or start/end, not both, and lookback has no default ([#162](https://github.com/trycourier/courier-csharp/issues/162)) ([706181d](https://github.com/trycourier/courier-csharp/commit/706181daf25e576c1ef65f8b3872bd036f79d2b1))


### Chores

* **api:** regenerate SDK ([#160](https://github.com/trycourier/courier-csharp/issues/160)) ([2b45206](https://github.com/trycourier/courier-csharp/commit/2b45206ce6fcb142fcfdeeb8d04c5f3e73a6024f))

## [8.4.2](https://github.com/trycourier/courier-csharp/compare/v8.4.1...v8.4.2) (2026-12-03)


### Chores

* **api:** regenerate SDK ([#155](https://github.com/trycourier/courier-csharp/issues/155)) ([13d6c9e](https://github.com/trycourier/courier-csharp/commit/13d6c9edc17d8819766c4cf034538c05d7227d0c))


### Documentation

* **api:** say profile preferences are the legacy store and a replace keeps them [C-22760] ([#158](https://github.com/trycourier/courier-csharp/issues/158)) ([d980455](https://github.com/trycourier/courier-csharp/commit/d980455c5cd3b1f555b2d514ddb1babcb321012b))
* **api:** say replaces start from the draft and rollbacks replace it; real tenant template versions [C-22756] ([#157](https://github.com/trycourier/courier-csharp/issues/157)) ([c25dbe8](https://github.com/trycourier/courier-csharp/commit/c25dbe8fcd3e720f30f71cfb63c58c5c8bb4843a))
* **api:** say template name and tags aren't versioned, and tenant template reads report v0 [C-22756] ([#159](https://github.com/trycourier/courier-csharp/issues/159)) ([033776b](https://github.com/trycourier/courier-csharp/commit/033776b39aa9ef82a5c8485f2e37d2afde1f087c))

## [8.4.1](https://github.com/trycourier/courier-csharp/compare/v8.4.0...v8.4.1) (2026-12-03)


### Bug Fixes

* **api:** say journey versions come back in one page, with the journey's created time ([#153](https://github.com/trycourier/courier-csharp/issues/153)) ([b84f302](https://github.com/trycourier/courier-csharp/commit/b84f3020618105fcc0b7058cf6a3d092539a0e3d))

## [8.4.0](https://github.com/trycourier/courier-csharp/compare/v8.3.0...v8.4.0) (2026-12-03)


### Features

* **api:** journey template versions, optional recipient _type, accurate descriptions ([#151](https://github.com/trycourier/courier-csharp/issues/151)) ([21d3b68](https://github.com/trycourier/courier-csharp/commit/21d3b6885d21b31b2c2f7a5ba9add3f12e1ca748))


### Bug Fixes

* **api:** content replace requires version ([#152](https://github.com/trycourier/courier-csharp/issues/152)) ([e3f8968](https://github.com/trycourier/courier-csharp/commit/e3f8968aafac6cd4f33979d070f9acfff4304ae4))
* **api:** correct request shapes the MCP end-to-end run found ([#150](https://github.com/trycourier/courier-csharp/issues/150)) ([287a31d](https://github.com/trycourier/courier-csharp/commit/287a31dd73039ec120af1c385fd40d6e91427b3f))
* **api:** say what deleting a provider does to routing strategies ([#286](https://github.com/trycourier/courier-csharp/issues/286)) ([#149](https://github.com/trycourier/courier-csharp/issues/149)) ([b9c92dd](https://github.com/trycourier/courier-csharp/commit/b9c92dda9d0a8d41327335308fae6c2a76ca5c0b))


### Chores

* **api:** regenerate SDK ([#147](https://github.com/trycourier/courier-csharp/issues/147)) ([b7edcfa](https://github.com/trycourier/courier-csharp/commit/b7edcfa9fdc4add5d25ab961fa3b2f429fb6a600))

## [8.3.0](https://github.com/trycourier/courier-csharp/compare/v8.2.0...v8.3.0) (2026-11-24)


### Features

* **api:** remove `scope` from v2 notification, journey and broadcast template content ([#145](https://github.com/trycourier/courier-csharp/issues/145)) ([1637344](https://github.com/trycourier/courier-csharp/commit/163734425203ce5eafcf16b73ba16bc67fb51e9f))

## [8.2.0](https://github.com/trycourier/courier-csharp/compare/v8.1.0...v8.2.0) (2026-11-23)


### Features

* **api:** document `scope` on Elemental content [C-23066] ([#144](https://github.com/trycourier/courier-csharp/issues/144)) ([0c0930e](https://github.com/trycourier/courier-csharp/commit/0c0930e9629e5b6a3c43e543d280469d6ed7ecfe))


### Chores

* add context7.json to claim the Context7 library ([#142](https://github.com/trycourier/courier-csharp/issues/142)) ([ac5ae76](https://github.com/trycourier/courier-csharp/commit/ac5ae762ef00b21f73b60504cc3254857f6522e2))

## [8.1.0](https://github.com/trycourier/courier-csharp/compare/v8.0.1...v8.1.0) (2026-11-19)


### Features

* **api:** add POST /feedback for agent and tool feedback [C-22903] ([#141](https://github.com/trycourier/courier-csharp/issues/141)) ([552e6dd](https://github.com/trycourier/courier-csharp/commit/552e6dd8409bafba11ae87b6fe2ee010c4ed8825))


### Documentation

* **api:** list GPT-6.2 Astra and Sol as JourneyAINode models [C-22881] ([#139](https://github.com/trycourier/courier-csharp/issues/139)) ([cc80022](https://github.com/trycourier/courier-csharp/commit/cc800226807f9b446b484d1b4cc46e04d484a4c5))

## [8.0.1](https://github.com/trycourier/courier-csharp/compare/v8.0.0...v8.0.1) (2026-11-17)


### Chores

* **api:** regenerate SDK ([#136](https://github.com/trycourier/courier-csharp/issues/136)) ([31276bf](https://github.com/trycourier/courier-csharp/commit/31276bfe912ddf9e7b0158278f56bd9bbd3f6664))


### Documentation

* **api:** add gpt-6.1-terra to AI node model ids [C-22053] ([#134](https://github.com/trycourier/courier-csharp/issues/134)) ([8af7fc8](https://github.com/trycourier/courier-csharp/commit/8af7fc8bcabd9066dbc225f945908b5ccccdb16e))
* **api:** list Claude Fable 5.2 as a JourneyAINode model [C-22567] ([#137](https://github.com/trycourier/courier-csharp/issues/137)) ([44d4e0e](https://github.com/trycourier/courier-csharp/commit/44d4e0eb034ca419700154c20d387ac57d9b236a))

## [8.0.0](https://github.com/trycourier/courier-csharp/compare/v7.13.0...v8.0.0) (2026-10-29)


### ⚠ BREAKING CHANGES

* **api:** PATCH /providers/{id} takes JSON Patch operations [C-22022] ([#132](https://github.com/trycourier/courier-csharp/issues/132))

### Features

* **api:** PATCH /providers/{id} takes JSON Patch operations [C-22022] ([#132](https://github.com/trycourier/courier-csharp/issues/132)) ([d932a66](https://github.com/trycourier/courier-csharp/commit/d932a66b9aad15841e27f40bfe8188d08a2da16d))

## [7.13.0](https://github.com/trycourier/courier-csharp/compare/v7.12.0...v7.13.0) (2026-10-23)


### Features

* **api:** journey run steps return error and skip_reason ([#129](https://github.com/trycourier/courier-csharp/issues/129)) ([cee994f](https://github.com/trycourier/courier-csharp/commit/cee994f63b60ea977b7860e2bf1ea1c6228747e7))


### Chores

* **api:** regenerate SDK ([#131](https://github.com/trycourier/courier-csharp/issues/131)) ([d2bf36f](https://github.com/trycourier/courier-csharp/commit/d2bf36f10a5cbcdee43e16b85b6829041ecf7ea1))

## [7.12.0](https://github.com/trycourier/courier-csharp/compare/v7.11.3...v7.12.0) (2026-10-21)


### Features

* **api:** add PATCH /providers/{id} for partial provider updates [C-21790] ([#128](https://github.com/trycourier/courier-csharp/issues/128)) ([841fae0](https://github.com/trycourier/courier-csharp/commit/841fae0d5f1283fe22ee6a25f686c8dd65a0f0ad))
* **api:** expose email From, Reply-to, CC and BCC on notification templates [C-21709] ([#125](https://github.com/trycourier/courier-csharp/issues/125)) ([65932d8](https://github.com/trycourier/courier-csharp/commit/65932d80758c21d4bb83028722f20a89c8a7a6ae))


### Bug Fixes

* **client:** deserialize list and list-pattern recipients as their own types, not UserRecipient ([1e53c81](https://github.com/trycourier/courier-csharp/commit/1e53c81520be82dfe44fcff8591756c317e791d4))


### Chores

* **api:** regenerate SDK ([#126](https://github.com/trycourier/courier-csharp/issues/126)) ([29aa792](https://github.com/trycourier/courier-csharp/commit/29aa792148888fb282a7aa3fed9b2c72baaab638))


### Documentation

* **api:** describe the AI node model constraint [C-21614] ([#122](https://github.com/trycourier/courier-csharp/issues/122)) ([c167c2b](https://github.com/trycourier/courier-csharp/commit/c167c2b1bbb294bad8cee292842e1b12ffaacdff))
* **api:** document provider settings.rate_limit [C-21732] ([#124](https://github.com/trycourier/courier-csharp/issues/124)) ([db1c3b5](https://github.com/trycourier/courier-csharp/commit/db1c3b5cebc59744931da13205c3ddc23982ab50))

## [7.11.3](https://github.com/trycourier/courier-csharp/compare/v7.11.2...v7.11.3) (2026-09-30)


### Documentation

* **api:** remove the plan gate from the bulk preferences replace errors [C-21256] ([#120](https://github.com/trycourier/courier-csharp/issues/120)) ([01ecf01](https://github.com/trycourier/courier-csharp/commit/01ecf0103d735c9fdd4056899326b4373dd18950))

## [7.11.2](https://github.com/trycourier/courier-csharp/compare/v7.11.1...v7.11.2) (2026-09-24)


### Chores

* **api:** regenerate SDK ([#118](https://github.com/trycourier/courier-csharp/issues/118)) ([e5f07c1](https://github.com/trycourier/courier-csharp/commit/e5f07c1050b6a4aab10f4d5c8dc1c475f5f521cb))

## [7.11.1](https://github.com/trycourier/courier-csharp/compare/v7.11.0...v7.11.1) (2026-09-24)


### Documentation

* **api:** use OpenAPI 3.0 example on the preview schemas ([#116](https://github.com/trycourier/courier-csharp/issues/116)) ([48ae022](https://github.com/trycourier/courier-csharp/commit/48ae0227520da471777967e13659d15bc34d1db7))

## [7.11.0](https://github.com/trycourier/courier-csharp/compare/v7.10.0...v7.11.0) (2026-09-24)


### Features

* **api:** cross-client previews endpoints ([#114](https://github.com/trycourier/courier-csharp/issues/114)) ([b1b733e](https://github.com/trycourier/courier-csharp/commit/b1b733e5cdf1c6b535f4a58f677b4ce3a14de9a6))

## [7.10.0](https://github.com/trycourier/courier-csharp/compare/v7.9.0...v7.10.0) (2026-09-24)


### Features

* **api:** add GET /preferences/logs [C-21018] ([931e58c](https://github.com/trycourier/courier-csharp/commit/931e58c66d053deb7dd59bb5a20e8ce71c508a88))

## [7.9.0](https://github.com/trycourier/courier-csharp/compare/v7.8.0...v7.9.0) (2026-09-23)


### Features

* **api:** filter notification templates by tag [C-21172] ([#110](https://github.com/trycourier/courier-csharp/issues/110)) ([4d455ce](https://github.com/trycourier/courier-csharp/commit/4d455ce003160996166d1e4569236ba4010a02a5))

## [7.8.0](https://github.com/trycourier/courier-csharp/compare/v7.7.0...v7.8.0) (2026-09-23)


### Features

* **api:** publish the secondary and tertiary action styles [C-19961] ([#108](https://github.com/trycourier/courier-csharp/issues/108)) ([c9483c5](https://github.com/trycourier/courier-csharp/commit/c9483c5a0973a1c385f8239ba68c481851797300))

## [7.7.0](https://github.com/trycourier/courier-csharp/compare/v7.6.0...v7.7.0) (2026-09-22)


### Features

* **api:** add cancelation_token to journey create, replace, and get ([#107](https://github.com/trycourier/courier-csharp/issues/107)) ([f646e88](https://github.com/trycourier/courier-csharp/commit/f646e88c261637fa70451b39eafe3380158f707f))


### Documentation

* **api:** correct the digest schedule contract, and make `schedules` optional ([#105](https://github.com/trycourier/courier-csharp/issues/105)) ([25a3274](https://github.com/trycourier/courier-csharp/commit/25a3274b5f61a340e5e99099381ae0349d31674b))

## [7.6.0](https://github.com/trycourier/courier-csharp/compare/v7.5.0...v7.6.0) (2026-09-15)


### Features

* **api:** digest configuration, per-recipient schedules, and release ([#103](https://github.com/trycourier/courier-csharp/issues/103)) ([770add6](https://github.com/trycourier/courier-csharp/commit/770add6d106f34c4a6a38772276baf2cb4a6240c))


### Documentation

* **api:** group the topic digest endpoints under Digests, and match the docs voice ([#104](https://github.com/trycourier/courier-csharp/issues/104)) ([3b94b79](https://github.com/trycourier/courier-csharp/commit/3b94b79f051bc549529d0ee0f16753bf0cda9fd4))
* **api:** stop teaching an aud_ prefix that Courier does not issue ([#101](https://github.com/trycourier/courier-csharp/issues/101)) ([2029cec](https://github.com/trycourier/courier-csharp/commit/2029cecfefa1627649a87526e47bd7a396aa77aa))

## [7.5.0](https://github.com/trycourier/courier-csharp/compare/v7.4.4...v7.5.0) (2026-09-04)


### Features

* **api:** document the expiry_date contract and allow boolean patch values ([#97](https://github.com/trycourier/courier-csharp/issues/97)) ([23ea6c6](https://github.com/trycourier/courier-csharp/commit/23ea6c6121200d9d5609d764f5954d68636fa6d3))

## [7.4.4](https://github.com/trycourier/courier-csharp/compare/v7.4.3...v7.4.4) (2026-09-03)


### Documentation

* **api:** document the channel-block requirement on template creation ([#94](https://github.com/trycourier/courier-csharp/issues/94)) ([0153bf6](https://github.com/trycourier/courier-csharp/commit/0153bf6b37cad2b11a332cd528538b91d0c8ef25))

## [7.4.3](https://github.com/trycourier/courier-csharp/compare/v7.4.2...v7.4.3) (2026-08-29)


### Bug Fixes

* **api:** text content is not required ([#92](https://github.com/trycourier/courier-csharp/issues/92)) ([44d5107](https://github.com/trycourier/courier-csharp/commit/44d51078628edb9fd855505323e3fbed2bb47679))

## [7.4.2](https://github.com/trycourier/courier-csharp/compare/v7.4.1...v7.4.2) (2026-08-29)


### Bug Fixes

* **api:** correct two Elemental field names the REST API rejects ([#90](https://github.com/trycourier/courier-csharp/issues/90)) ([423dbcf](https://github.com/trycourier/courier-csharp/commit/423dbcf9bff39302c8b0ba5d2a17193c903ad7ba))

## [7.4.1](https://github.com/trycourier/courier-csharp/compare/v7.4.0...v7.4.1) (2026-08-28)


### Bug Fixes

* **api:** give Elemental nodes their properties in every SDK ([#88](https://github.com/trycourier/courier-csharp/issues/88)) ([6a1fb20](https://github.com/trycourier/courier-csharp/commit/6a1fb20ef0ca30b1e38f9715351b91fb9880e831))

## [7.4.0](https://github.com/trycourier/courier-csharp/compare/v7.3.0...v7.4.0) (2026-08-28)


### Features

* **api:** document channel on journey send nodes [C-20309] ([#86](https://github.com/trycourier/courier-csharp/issues/86)) ([6a0ae01](https://github.com/trycourier/courier-csharp/commit/6a0ae018dc0de554f3fff3ca06a7a3714f39ab25))

## [7.3.0](https://github.com/trycourier/courier-csharp/compare/v7.2.0...v7.3.0) (2026-08-27)


### Features

* **api:** document Slack and MS Teams on journey send nodes, and fix over-strict MsTeams tenant requirements [C-20302] ([#84](https://github.com/trycourier/courier-csharp/issues/84)) ([603d668](https://github.com/trycourier/courier-csharp/commit/603d6685a7206250fc5dade1adb13f9f76fccb51))

## [7.2.0](https://github.com/trycourier/courier-csharp/compare/v7.1.0...v7.2.0) (2026-08-26)


### Features

* **api:** document the template send metrics endpoint ([#82](https://github.com/trycourier/courier-csharp/issues/82)) ([88436f3](https://github.com/trycourier/courier-csharp/commit/88436f3f898e5fcebba3fb8fbb3e92e8d0cd0e4a))

## [7.1.0](https://github.com/trycourier/courier-csharp/compare/v7.0.0...v7.1.0) (2026-08-19)


### Features

* **api:** add automation and journey run log endpoints ([#81](https://github.com/trycourier/courier-csharp/issues/81)) ([843dfd7](https://github.com/trycourier/courier-csharp/commit/843dfd7db9adede3a07192b8d32571719c889164))
* **api:** document section_id and section_name on a user's topic preference ([#80](https://github.com/trycourier/courier-csharp/issues/80)) ([28e566a](https://github.com/trycourier/courier-csharp/commit/28e566ace7eca350f33fc511b87f3abc4fbeb41b))


### Chores

* **api:** regenerate SDK ([#78](https://github.com/trycourier/courier-csharp/issues/78)) ([0b2632d](https://github.com/trycourier/courier-csharp/commit/0b2632df98b211e126c59d4d51a22dd156f41bb6))

## [7.0.0](https://github.com/trycourier/courier-csharp/compare/v6.0.0...v7.0.0) (2026-08-17)


### ⚠ BREAKING CHANGES

* **api:** match the spec to the backend — apn/expo token types and the phantom notifications.duplicate ([#76](https://github.com/trycourier/courier-csharp/issues/76))

### Features

* **api:** match the spec to the backend — apn/expo token types and the phantom notifications.duplicate ([#76](https://github.com/trycourier/courier-csharp/issues/76)) ([1a56980](https://github.com/trycourier/courier-csharp/commit/1a56980af13cd3164fef8ad467c8caf8abbc8703))

## [6.0.0](https://github.com/trycourier/courier-csharp/compare/v5.22.2...v6.0.0) (2026-08-17)


### ⚠ BREAKING CHANGES

* **api:** nest the AWS SNS target_arn under aws_sns on the user profile ([#74](https://github.com/trycourier/courier-csharp/issues/74))

### Features

* **api:** nest the AWS SNS target_arn under aws_sns on the user profile ([#74](https://github.com/trycourier/courier-csharp/issues/74)) ([70e1e12](https://github.com/trycourier/courier-csharp/commit/70e1e12340a2aaa1b971dac612d2ea922da99d12))

## [5.22.2](https://github.com/trycourier/courier-csharp/compare/v5.22.1...v5.22.2) (2026-08-13)


### Documentation

* **api:** describe every broadcast id path parameter ([#71](https://github.com/trycourier/courier-csharp/issues/71)) ([1178c77](https://github.com/trycourier/courier-csharp/commit/1178c7700e6f7653a5057762f06f55b13e31955e))
* **api:** say what the bulk job endpoints return ([#73](https://github.com/trycourier/courier-csharp/issues/73)) ([45da359](https://github.com/trycourier/courier-csharp/commit/45da359b849f001bab8e83ca8ab569a5d06fd1c8))

## [5.22.1](https://github.com/trycourier/courier-csharp/compare/v5.22.0...v5.22.1) (2026-08-13)


### Chores

* **api:** regenerate SDK ([#65](https://github.com/trycourier/courier-csharp/issues/65)) ([5048c99](https://github.com/trycourier/courier-csharp/commit/5048c99b53fb8f22fef601e28720f82a67be281d))


### Documentation

* **api:** give every request body an example, and correct the archive status code ([#69](https://github.com/trycourier/courier-csharp/issues/69)) ([60772b0](https://github.com/trycourier/courier-csharp/commit/60772b0ecae5c524fde639e65ae2b180f660cd0a))
* sync README from api-spec ([#62](https://github.com/trycourier/courier-csharp/issues/62)) ([9d35ca6](https://github.com/trycourier/courier-csharp/commit/9d35ca6a32304bb2e2ddecbd4cc09b9d20b1cb1e))

## 5.22.0 (2026-08-10)

Full Changelog: [v5.21.0...v5.22.0](https://github.com/trycourier/courier-csharp/compare/v5.21.0...v5.22.0)

### Features

* Merge pull request [#178](https://github.com/trycourier/courier-csharp/issues/178) from trycourier/geraldosilva/c-19484-elemental-formatting-controls ([1112c39](https://github.com/trycourier/courier-csharp/commit/1112c39dfa8566104f4848b9696acafa47178512))
* Merge pull request [#185](https://github.com/trycourier/courier-csharp/issues/185) from trycourier/geraldosilva/c-19821-notifications-alias-v2 ([9d7a90d](https://github.com/trycourier/courier-csharp/commit/9d7a90d01366214a73d19787e3811128e2df6b4e))
* Merge pull request [#187](https://github.com/trycourier/courier-csharp/issues/187) from trycourier/geraldosilva/name-notification-template-response-fields ([1cccae3](https://github.com/trycourier/courier-csharp/commit/1cccae364bc504bbb2182135868c4946816ef0a9))

## 5.21.0 (2026-08-03)

Full Changelog: [v5.20.0...v5.21.0](https://github.com/trycourier/courier-csharp/compare/v5.20.0...v5.21.0)

### Features

* Merge pull request [#183](https://github.com/trycourier/courier-csharp/issues/183) from trycourier/dantran/c-19684-api-spec-document-messagecontexttenant_id-on-journey-send ([6dd8b87](https://github.com/trycourier/courier-csharp/commit/6dd8b8782b2ebb16f41bc2ccd7a635b7e3ff0333))
* spec: remove inbox message delete/restore endpoints for now (C-19268) ([#182](https://github.com/trycourier/courier-csharp/issues/182)) ([b71e169](https://github.com/trycourier/courier-csharp/commit/b71e1696d6f1f3c4a51824d93f91a545d4469cfe))
* spec: reorder API reference sections to match the Studio nav ([#180](https://github.com/trycourier/courier-csharp/issues/180)) ([e18d035](https://github.com/trycourier/courier-csharp/commit/e18d0353ed947725b76ec973dd54278e3e096f51))

## 5.20.0 (2026-07-29)

Full Changelog: [v5.19.0...v5.20.0](https://github.com/trycourier/courier-csharp/compare/v5.19.0...v5.20.0)

### Features

* **broadcasts:** document Broadcasts CRUD REST API ([#170](https://github.com/trycourier/courier-csharp/issues/170)) ([748c994](https://github.com/trycourier/courier-csharp/commit/748c994f90277d87c144b61571dde86f62aeb2e0))

## 5.19.0 (2026-07-29)

Full Changelog: [v5.18.0...v5.19.0](https://github.com/trycourier/courier-csharp/compare/v5.18.0...v5.19.0)

### Features

* Document DELETE/PUT restore for inbox messages (C-19268) ([#175](https://github.com/trycourier/courier-csharp/issues/175)) ([7d31b31](https://github.com/trycourier/courier-csharp/commit/7d31b3131929453578a800daab025a4eb0798321))
* spec: rename and reorder the API reference sections ([#179](https://github.com/trycourier/courier-csharp/issues/179)) ([69698e4](https://github.com/trycourier/courier-csharp/commit/69698e41674e230756baa15bb1ab07028d3a4213))


### Bug Fixes

* **client:** tolerate JSON null in required untyped fields and prefer more specific union variants ([a5395b3](https://github.com/trycourier/courier-csharp/commit/a5395b32bc046944b3cbac22367645beab24f779))


### Documentation

* **openapi:** describe user topic-preference fields explicitly ([#172](https://github.com/trycourier/courier-csharp/issues/172)) ([7a0f629](https://github.com/trycourier/courier-csharp/commit/7a0f629f65ccaad8b5ca3b1a85dbc57d459da31b))
* **openapi:** document Idempotency-Key header on idempotent POST endpoints ([#176](https://github.com/trycourier/courier-csharp/issues/176)) ([e2612c2](https://github.com/trycourier/courier-csharp/commit/e2612c2134392d8971971fdea49f714b716138fb))
* **openapi:** rewrite operation descriptions for agents and SEO ([#174](https://github.com/trycourier/courier-csharp/issues/174)) ([e22f43f](https://github.com/trycourier/courier-csharp/commit/e22f43f8050b6b71e58c5996e2e591cba57c15be))

## 5.18.0 (2026-07-23)

Full Changelog: [v5.17.0...v5.18.0](https://github.com/trycourier/courier-csharp/compare/v5.17.0...v5.18.0)

### Features

* Remove /bulk endpoints from api-spec (C-19507) ([#171](https://github.com/trycourier/courier-csharp/issues/171)) ([7bd3478](https://github.com/trycourier/courier-csharp/commit/7bd347875defd21e3d0223089d3f0b5a06925740))

## 5.17.0 (2026-07-20)

Full Changelog: [v5.16.2...v5.17.0](https://github.com/trycourier/courier-csharp/compare/v5.16.2...v5.17.0)

### Features

* Document POST /notifications/{id}/duplicate [C-18607] ([#165](https://github.com/trycourier/courier-csharp/issues/165)) ([dcf37df](https://github.com/trycourier/courier-csharp/commit/dcf37dfb7e5b2b1cfb4ba928e4459f7051f7fe69))
* Merge pull request [#149](https://github.com/trycourier/courier-csharp/issues/149) from trycourier/geraldosilva/c-19201-notification-template-subscription-topic-id ([c9acc97](https://github.com/trycourier/courier-csharp/commit/c9acc971c19b04d5d0f36ecfa9231eedd6d84fd7))
* Merge pull request [#168](https://github.com/trycourier/courier-csharp/issues/168) from trycourier/geraldosilva/c-19419-topic-id-notification-template-summary ([97df31f](https://github.com/trycourier/courier-csharp/commit/97df31f54a14b978f1909a9532598cda638ffbd1))
* **stlc:** configurable CI runner and private-production-repo support in workflow templates ([391664e](https://github.com/trycourier/courier-csharp/commit/391664e462cd435a5e41bf573dd57b18f8c5ee0f))

## 5.16.2 (2026-07-10)

Full Changelog: [v5.16.1...v5.16.2](https://github.com/trycourier/courier-csharp/compare/v5.16.1...v5.16.2)

### Documentation

* **openapi:** canonical type-id prefixes across all examples ([#162](https://github.com/trycourier/courier-csharp/issues/162)) ([eabb922](https://github.com/trycourier/courier-csharp/commit/eabb92211988f73a6aafb8e40fb1ac4189cde966))
* **openapi:** use canonical type-id prefixes in id examples ([#160](https://github.com/trycourier/courier-csharp/issues/160)) ([e637fd7](https://github.com/trycourier/courier-csharp/commit/e637fd7cce2cd1d92b8d9a614fd16dd894f86783))

## 5.16.1 (2026-07-09)

Full Changelog: [v5.16.0...v5.16.1](https://github.com/trycourier/courier-csharp/compare/v5.16.0...v5.16.1)

## 5.16.0 (2026-07-09)

Full Changelog: [v5.15.2...v5.16.0](https://github.com/trycourier/courier-csharp/compare/v5.15.2...v5.16.0)

### Features

* Add bulk user preference upsert and replace endpoints ([8f1a11f](https://github.com/trycourier/courier-csharp/commit/8f1a11fb6c73bb6211474077057b06628d0baded))
* Preferences v3 REST fields: section/topic description + publish body ([fbda4ca](https://github.com/trycourier/courier-csharp/commit/fbda4ca2ba3b57a0df2d0b701531db3d3231eead))

## 5.15.2 (2026-07-09)

Full Changelog: [v5.15.1...v5.15.2](https://github.com/trycourier/courier-csharp/compare/v5.15.1...v5.15.2)

### Chores

* update api-spec with new message resend endpoint ([d8eee94](https://github.com/trycourier/courier-csharp/commit/d8eee945a64bc07470fb572f7651aa78250d434e))

## 5.15.1 (2026-07-07)

Full Changelog: [v5.15.0...v5.15.1](https://github.com/trycourier/courier-csharp/compare/v5.15.0...v5.15.1)

### Documentation

* **openapi:** document audiences filter combinator (SUP-686) ([ecfe450](https://github.com/trycourier/courier-csharp/commit/ecfe4505a55faaf5eb2e687861f48e67d6a439b7))

## 5.15.0 (2026-07-06)

Full Changelog: [v5.14.1...v5.15.0](https://github.com/trycourier/courier-csharp/compare/v5.14.1...v5.15.0)

### Features

* **openapi:** Journeys cancel-by-token endpoint + send-node experiments (C-18986) ([02a2736](https://github.com/trycourier/courier-csharp/commit/02a2736e187cb5122838466c3d60b7f7c64a4a44))


### Documentation

* **openapi:** reword Cancel journey runs 400 description (re-trigger deploy) ([61b7742](https://github.com/trycourier/courier-csharp/commit/61b77420b5d68cbcc6af0dd5c4cd8da8035247ff))
* **openapi:** reword Cancel journey runs description (re-trigger deploy) ([2cb9604](https://github.com/trycourier/courier-csharp/commit/2cb9604175162d783448e8fc3cb1e7906f0f076a))
* **openapi:** tighten Journeys cancel/experiment copy (C-19177) ([eaca5a8](https://github.com/trycourier/courier-csharp/commit/eaca5a8ee12f5f4bc0b72235177d1e67d8667d57))

## 5.14.1 (2026-06-25)

Full Changelog: [v5.14.0...v5.14.1](https://github.com/trycourier/courier-csharp/compare/v5.14.0...v5.14.1)

### Documentation

* **openapi:** add full response examples to every endpoint ([e5da86d](https://github.com/trycourier/courier-csharp/commit/e5da86d7d8a5480e1c447f9af6aab97e75c5a732))
* **openapi:** reword Cancel Submission description ([6e96604](https://github.com/trycourier/courier-csharp/commit/6e96604eec5e1abcbeaa547ded30a11aff885f94))
* **openapi:** reword Get Submission Checks description ([610d309](https://github.com/trycourier/courier-csharp/commit/610d309541748df5f7f2ef34be176aa115933fb1))
* **openapi:** reword Replace Submission Checks description ([b6cfc92](https://github.com/trycourier/courier-csharp/commit/b6cfc92e6e0b399cf67dc8964787d5067bd8df97))

## 5.14.0 (2026-06-24)

Full Changelog: [v5.13.0...v5.14.0](https://github.com/trycourier/courier-csharp/compare/v5.13.0...v5.14.0)

### Features

* **preferences:** workspace preference sections & nested topics endpoints ([ff2fa6c](https://github.com/trycourier/courier-csharp/commit/ff2fa6c935a0623bee72927160af13dc6de568bc))

## 5.13.0 (2026-06-23)

Full Changelog: [v5.12.0...v5.13.0](https://github.com/trycourier/courier-csharp/compare/v5.12.0...v5.13.0)

### Features

* **journeys:** add content + locale endpoints to journey-scoped templates ([929be77](https://github.com/trycourier/courier-csharp/commit/929be7701dfbc11de6ed104fe5efac50f75b0dd7))


### Documentation

* **journeys:** clarify checksum usage + re-trigger docs sync for journey content endpoints ([408d46d](https://github.com/trycourier/courier-csharp/commit/408d46da984a97dbe0c7f10aa7abb43b73eb11bf))

## 5.12.0 (2026-06-18)

Full Changelog: [v5.11.0...v5.12.0](https://github.com/trycourier/courier-csharp/compare/v5.11.0...v5.12.0)

### Features

* **csharp:** enable NuGet publishing as TryCourier ([aee991e](https://github.com/trycourier/courier-csharp/commit/aee991e17d095b4163f673bef19558489f050731))

## 5.11.0 (2026-06-17)

Full Changelog: [v5.10.0...v5.11.0](https://github.com/trycourier/courier-csharp/compare/v5.10.0...v5.11.0)

### Features

* **openapi:** add add-to-digest JourneyNode variant ([d19c5da](https://github.com/trycourier/courier-csharp/commit/d19c5da4684e8fb1c9038ae010d4d14cce807b77))
* **openapi:** add DELETE /users/{id}/preferences/{topicId} ([5c0ebe0](https://github.com/trycourier/courier-csharp/commit/5c0ebe0269ee900257075829956234099c66d773))

## 5.10.0 (2026-06-12)

Full Changelog: [v5.9.0...v5.10.0](https://github.com/trycourier/courier-csharp/compare/v5.9.0...v5.10.0)

### Features

* **digests:** document digest REST endpoints in OpenAPI spec ([0571ecc](https://github.com/trycourier/courier-csharp/commit/0571ecc5d4e4127afad66ceece3f98668975e9f5))


### Bug Fixes

* **csharp:** resolve ambiguity in parsing query strings ([66ab73f](https://github.com/trycourier/courier-csharp/commit/66ab73f48d611090e0a528664d9b5b63e258b4dc))

## 5.9.0 (2026-05-28)

Full Changelog: [v5.8.0...v5.9.0](https://github.com/trycourier/courier-csharp/compare/v5.8.0...v5.9.0)

### Features

* C-18612 Add Journeys `batch` node variant to OpenAPI spec ([e87f00c](https://github.com/trycourier/courier-csharp/commit/e87f00c73b2b69f747be33e44e5e084ef8599c54))
* Mark `settings` as required on POST /brands ([2b2cf2c](https://github.com/trycourier/courier-csharp/commit/2b2cf2ca7d0b812cf346a4c38c10636a7ca60141))

## 5.8.0 (2026-05-19)

Full Changelog: [v5.7.1...v5.8.0](https://github.com/trycourier/courier-csharp/compare/v5.7.1...v5.8.0)

### Features

* [C-18276] Publish Journeys endpoints + types in openapi.yml ([c034098](https://github.com/trycourier/courier-csharp/commit/c0340980ce2d84f1e423500a987aea9f01b2ee5a))
* [C-18380] Journeys API reference: copy + naming cleanup ([d1f557f](https://github.com/trycourier/courier-csharp/commit/d1f557fbdbad7955be1259c6ca2d5bfa953d99b7))
* [SUP-607] Add DELETE endpoint for Courier Create tenant templates ([cdd9a01](https://github.com/trycourier/courier-csharp/commit/cdd9a01d65932d070fecc19833a3217aaf26a96d))
* support setting headers via env ([477445b](https://github.com/trycourier/courier-csharp/commit/477445bc8040e4c8d3ed5da14b5b11bf6d3c691d))
* Update requestId description and example in SendMessageResponse ([3b220da](https://github.com/trycourier/courier-csharp/commit/3b220da97e33f22816034467025b629bbcb94591))


### Bug Fixes

* **internal:** disable default HttpClient timeout as we have our own ([1f8049e](https://github.com/trycourier/courier-csharp/commit/1f8049e578cc47409212fc1ff3b70b673cf5c325))
* **tests:** round-trip urls correctly ([886f6ab](https://github.com/trycourier/courier-csharp/commit/886f6ab709bf1ce3dff3b8befe9f908f0f66f8e4))


### Chores

* **openapi:** bump requestId example to re-trigger docs sync ([0432a18](https://github.com/trycourier/courier-csharp/commit/0432a18b4b1969bc9f8c68ecc334bfc448c8d84e))
* **openapi:** bump requestId example to re-trigger docs sync ([303cb3c](https://github.com/trycourier/courier-csharp/commit/303cb3ce9e45f9bcc4d402bfe0f3da6bdf5b52a2))

## 5.7.1 (2026-04-14)

Full Changelog: [v5.7.0...v5.7.1](https://github.com/trycourier/courier-csharp/compare/v5.7.0...v5.7.1)

### Bug Fixes

* **api:** flatten notification template response, make note optional, rename types ([ba7fd30](https://github.com/trycourier/courier-csharp/commit/ba7fd301f6ad86f9d9d71b5920990a6406226705))
* **types:** flatten NotificationTemplateResponse, rename Notification and related models ([60f5f09](https://github.com/trycourier/courier-csharp/commit/60f5f09c3a658b53ec8a1222607891fccbdf2459))

## 5.7.0 (2026-04-13)

Full Changelog: [v5.6.0...v5.7.0](https://github.com/trycourier/courier-csharp/compare/v5.6.0...v5.7.0)

### Features

* **api:** add content/element/locale endpoints, remove draft, update checks API and types ([fd617c3](https://github.com/trycourier/courier-csharp/commit/fd617c368235418735aca04cf9b3d63a17c62fc5))
* **api:** add ListNotifications method to routing strategies ([06ea0a4](https://github.com/trycourier/courier-csharp/commit/06ea0a4ea6152d5de06616b42dc12bcb868a9b61))


### Bug Fixes

* **api:** update notifications/routing strategies return types, correct providers HTTP method ([9c4dd35](https://github.com/trycourier/courier-csharp/commit/9c4dd352e9fbdb69eaefc766f5d5a0626c453e34))
* **tests:** generate dictionary instantiations properly ([681248e](https://github.com/trycourier/courier-csharp/commit/681248e5012fc307cfdceb48fd3b3614087fc562))

## 5.6.0 (2026-04-01)

Full Changelog: [v5.5.0...v5.6.0](https://github.com/trycourier/courier-csharp/compare/v5.5.0...v5.6.0)

### Features

* **api:** add create/retrieve/archive/publish/replace methods, event_id param to notifications ([f857a51](https://github.com/trycourier/courier-csharp/commit/f857a51892cfa3b1089307011943f842bc56ad16))
* **api:** add providers resource with CRUD and catalog endpoints ([d8a762f](https://github.com/trycourier/courier-csharp/commit/d8a762ff628fb461974cc119fa180801965b3545))
* **api:** add routing strategies resource with create/list/retrieve/replace/archive methods ([634aa18](https://github.com/trycourier/courier-csharp/commit/634aa1890769a09509af9675735364ed8d1eb191))
* **api:** add UnionMember7 variant to ElementalNode ([219d6b8](https://github.com/trycourier/courier-csharp/commit/219d6b832fe06f5e4891560bb5f31532ead47b93))
* **client:** enable gzip decompression ([6db30fc](https://github.com/trycourier/courier-csharp/commit/6db30fc0171bfe7a157b270d61c99f4805befec1))


### Bug Fixes

* **client:** allow cancelling when enumerating over an http response ([fd79698](https://github.com/trycourier/courier-csharp/commit/fd7969849208b5a58f7de55bf88615e0a1db98ea))
* **client:** handle path params correctly in `FromRawUnchecked` ([28c65e7](https://github.com/trycourier/courier-csharp/commit/28c65e7eaeaaede6d8e8da6799721855d14b56d2))
* **client:** handle root bodies in requests properly ([2c32f15](https://github.com/trycourier/courier-csharp/commit/2c32f15599be8deb20137cebdd3cae4c78f9f092))
* **docs:** make xml syntactically correct ([85753bd](https://github.com/trycourier/courier-csharp/commit/85753bd6bd99d8381c8ba3adaf0c7d8acb4faa41))


### Chores

* **ci:** skip lint on metadata-only changes ([2f7cd0a](https://github.com/trycourier/courier-csharp/commit/2f7cd0a8453b9e2f51c044eafdf727395aec3549))
* **internal:** tweak CI branches ([f8720a0](https://github.com/trycourier/courier-csharp/commit/f8720a0bec29275a46e22a2e5d3481961ac33a96))
* **internal:** update gitignore ([2d95668](https://github.com/trycourier/courier-csharp/commit/2d95668e1344cfb99b7bf2167fe99de0549f6e1b))
* remove custom code ([e0fb6c0](https://github.com/trycourier/courier-csharp/commit/e0fb6c0dc11df4f1848d650303b1d8db6c0f9800))
* **types:** rename UnionMember7 to ElementalHtmlNodeWithType ([09c113d](https://github.com/trycourier/courier-csharp/commit/09c113d251261571303278664bad67930ae4a092))


### Documentation

* add AGENTS.md for AI coding assistants ([8751217](https://github.com/trycourier/courier-csharp/commit/8751217069ca24cf18bbc1b46fa35681469e0d7d))

## 5.5.0 (2026-02-21)

Full Changelog: [v5.4.0...v5.5.0](https://github.com/trycourier/courier-csharp/compare/v5.4.0...v5.5.0)

### Features

* **api:** remove brand field from elemental content ([5bab12a](https://github.com/trycourier/courier-csharp/commit/5bab12a1ebe4b67fb6b53db097b96d7fff880225))
* **client:** add equality and tostring for multipart data ([4baa4da](https://github.com/trycourier/courier-csharp/commit/4baa4da72e9b8369e0520fec4300c05c68677227))


### Bug Fixes

* **client:** improve behaviour for comma-delimited binary content in multipart requests ([45ff417](https://github.com/trycourier/courier-csharp/commit/45ff417009c39c1b1a28732027287299945a0d41))
* **client:** validate unions properly ([135f8ec](https://github.com/trycourier/courier-csharp/commit/135f8ec7b706a0dfe98165072d01670b2bd08fdb))


### Chores

* **internal:** remove mock server code ([aea5a13](https://github.com/trycourier/courier-csharp/commit/aea5a13099951189ec98b82a3e5d06c0f5e82d50))
* update mock server docs ([5d5bd51](https://github.com/trycourier/courier-csharp/commit/5d5bd51107afdf05f22914b4a39db4cd7c399627))


### Documentation

* add AUTO-GENERATED-OVERVIEW markers for README sync ([0ed6f0e](https://github.com/trycourier/courier-csharp/commit/0ed6f0ef10eeda3bf2fc988823a6ce8be1b72aba))
* sync README from mintlify-docs (2026-02-20 18:11 UTC) ([9d6dd5c](https://github.com/trycourier/courier-csharp/commit/9d6dd5cefda7122a15b665aad4d04cc11c756b31))


### Refactors

* **internal:** default headers ([ceead7c](https://github.com/trycourier/courier-csharp/commit/ceead7ce080c310a5a2c2184105d6a7e3dee8846))

## 5.4.0 (2026-02-06)

Full Changelog: [v5.3.1...v5.4.0](https://github.com/trycourier/courier-csharp/compare/v5.3.1...v5.4.0)

### Features

* **api:** add publish/replace methods, versions subresource to tenants templates ([caa146e](https://github.com/trycourier/courier-csharp/commit/caa146e55ec944b48afa06a91e8c23511948e8d8))
* **api:** add Recipient union type and recipients list variant to To parameter ([4f0d445](https://github.com/trycourier/courier-csharp/commit/4f0d445e4c02aea1f5d8d5d8b7b52d3a081af278))


### Bug Fixes

* **client:** improve union equality method ([ef22dad](https://github.com/trycourier/courier-csharp/commit/ef22dadf300a9bdc1d6cad6a3105bc9ed81e9831))


### Chores

* **internal:** ignore stainless-internal artifacts ([ce5bab5](https://github.com/trycourier/courier-csharp/commit/ce5bab5dae7521ffa231e2b97623fe60f0e72f97))

## 5.3.1 (2026-01-28)

Full Changelog: [v5.3.0...v5.3.1](https://github.com/trycourier/courier-csharp/compare/v5.3.0...v5.3.1)

### Bug Fixes

* **client:** handle unions containing unknown types properly ([b233c01](https://github.com/trycourier/courier-csharp/commit/b233c01ebf9beccff17fa7cfa63bde14ad46e748))


### Chores

* **internal:** improve HttpResponse qualification ([0b31249](https://github.com/trycourier/courier-csharp/commit/0b312493f59c761159f727bbab290f5e9812f76e))

## 5.3.0 (2026-01-27)

Full Changelog: [v5.2.0...v5.3.0](https://github.com/trycourier/courier-csharp/compare/v5.2.0...v5.3.0)

### Features

* **client:** add `ToString` and `Equals` methods ([62f5474](https://github.com/trycourier/courier-csharp/commit/62f54749ab30c777fcbceb401ee297f4632829de))
* **client:** add `ToString` to `ApiEnum` ([afae7cb](https://github.com/trycourier/courier-csharp/commit/afae7cbcdd55579b25181b4a18b219516df860ac))
* **client:** add Equals and ToString to params ([111ddf3](https://github.com/trycourier/courier-csharp/commit/111ddf3b539a5019db0ec88157585dd8fbdc4389))


### Bug Fixes

* **ci:** don't throw an error about missing lsof ([1677a29](https://github.com/trycourier/courier-csharp/commit/1677a29c8ca275b6a612623e9a709acbd28f29cb))


### Chores

* change visibility of QueryString() and AddDefaultHeaders ([1766a12](https://github.com/trycourier/courier-csharp/commit/1766a12fa6f941c4532a1b353214e2194a1f0cf7))
* **internal:** add copy constructor tests ([f251394](https://github.com/trycourier/courier-csharp/commit/f25139429b88e60a999e3dc9c601943b6c4e77a9))
* **internal:** simplify imports ([85e6232](https://github.com/trycourier/courier-csharp/commit/85e6232e04704906c159b7ef8f121d032a7ced57))
* **internal:** update `actions/checkout` version ([853c44c](https://github.com/trycourier/courier-csharp/commit/853c44cf00ccd9a0731569edd1386b6e7c6936ce))


### Documentation

* **types:** clarify Version description in AutomationTemplate ([136d3b9](https://github.com/trycourier/courier-csharp/commit/136d3b9a13e7bead3c7193dac067aa72c1ef3ceb))

## 5.2.0 (2026-01-14)

Full Changelog: [v5.1.0...v5.2.0](https://github.com/trycourier/courier-csharp/compare/v5.1.0...v5.2.0)

### Features

* **client:** add helper functions for raw messages ([1781a38](https://github.com/trycourier/courier-csharp/commit/1781a383b5b5bcce7e006a7977330c60e0378792))


### Bug Fixes

* **client:** add missing serializer options ([73bd7dd](https://github.com/trycourier/courier-csharp/commit/73bd7dd5e3c5894b25f897bb017093d378425892))
* **client:** bad deserialize call for void method ([a2a5845](https://github.com/trycourier/courier-csharp/commit/a2a584544f27a936f8fc5013aa62b49ca5cc183b))
* **client:** bad reference ([9170476](https://github.com/trycourier/courier-csharp/commit/917047605d71bccfa9bf59761d2d25929dab6c3c))
* **client:** dictionary type ([ad0d8ff](https://github.com/trycourier/courier-csharp/commit/ad0d8ff101b399e4641ed08152123a6a64817699))
* **client:** ensure deep immutability for deep array/dict structures ([fda9700](https://github.com/trycourier/courier-csharp/commit/fda9700d880e6d5c2a599cc857eb5084cd6d878a))
* **client:** freeze models on property access ([196bf8e](https://github.com/trycourier/courier-csharp/commit/196bf8ece6a08921215aa1bf4d3629c630a577f6))
* **client:** missing immutable -&gt; readonly conversion ([2afcb10](https://github.com/trycourier/courier-csharp/commit/2afcb10726e2439230fd872b7034619f155f97f6))
* **client:** throw api enum errors as invalid data exception ([9bf8de8](https://github.com/trycourier/courier-csharp/commit/9bf8de8236efef6e948df983098b1fc5a82a4a23))
* **client:** use readonly type for param ([5b2c657](https://github.com/trycourier/courier-csharp/commit/5b2c6573f744cdf6456381871d0d2653aedeb796))


### Performance Improvements

* **client:** add json deserialization caching ([fda9700](https://github.com/trycourier/courier-csharp/commit/fda9700d880e6d5c2a599cc857eb5084cd6d878a))


### Chores

* **client:** consistently use serializer options ([bc7871a](https://github.com/trycourier/courier-csharp/commit/bc7871afce7fc9f938996de63e88cf72a19f5152))
* **client:** refactor union instantiation ([ebb48fc](https://github.com/trycourier/courier-csharp/commit/ebb48fc9ce86e1dbb34b0dcb08e897dc29708c04))
* **client:** use mutable collections for union deserialization ([2d1ab11](https://github.com/trycourier/courier-csharp/commit/2d1ab11aa146ff88da5b65e256c5f590ac8bd713))
* **internal:** regenerate SDK with no functional changes ([0aed83e](https://github.com/trycourier/courier-csharp/commit/0aed83e54c9b607c1eb5d9bfb1d93842f12ec66b))
* **internal:** regenerate SDK with no functional changes ([d7df223](https://github.com/trycourier/courier-csharp/commit/d7df223f4f4aa1c432793713da5d925d8ffbdbaf))
* **internal:** use better namespace aliases ([b754fec](https://github.com/trycourier/courier-csharp/commit/b754fec848c4f2a633817e99521350471ce4500a))
* **readme:** remove beta warning now that we're in ga ([1974856](https://github.com/trycourier/courier-csharp/commit/19748567c2051affb0156e4651f686cbddecf352))
* remove custom code ([0324583](https://github.com/trycourier/courier-csharp/commit/0324583376b98670d8affb868689b3e16da9d366))


### Refactors

* **client:** add `JsonDictionary` identity methods ([588abd9](https://github.com/trycourier/courier-csharp/commit/588abd9557c5cc0a82b257ed9ac2cd17780ac060))
* **internal:** `JsonElement` constant construction ([d9577f1](https://github.com/trycourier/courier-csharp/commit/d9577f117079196532685b723308272e2b53c1ff))

## 5.1.0 (2026-01-12)

Full Changelog: [v5.0.0...v5.1.0](https://github.com/trycourier/courier-csharp/compare/v5.0.0...v5.1.0)

### Features

* **client:** add more `ToString` implementations ([a8cea99](https://github.com/trycourier/courier-csharp/commit/a8cea997724f2ae6a2afe03a91f791eb24ea9dbf))
* **client:** support accessing raw responses ([39f4d21](https://github.com/trycourier/courier-csharp/commit/39f4d214f5f9a8d2097ae16082f6a3c2a8b1b44a))


### Bug Fixes

* **client:** copy path params in params copy constructors ([c06f815](https://github.com/trycourier/courier-csharp/commit/c06f81546394d5b19391061cea3a7213b4ae88c0))
* **client:** union switch method type checks ([7a630d5](https://github.com/trycourier/courier-csharp/commit/7a630d54cf59c26ed4852c7cf918b018283cab61))
* **internal:** remove redundant line ([5681fc8](https://github.com/trycourier/courier-csharp/commit/5681fc8c7205b69a0c807aef9f6f09e3e7e633b8))
* **internal:** remove roundtrip tests for multipart params ([dd118a9](https://github.com/trycourier/courier-csharp/commit/dd118a9488fde43b23a0fe125831e83244f9a03f))
* **types:** change Rules field type from FilterConfig to Filter in NestedFilterConfig ([da4d0f3](https://github.com/trycourier/courier-csharp/commit/da4d0f3780d12d5b931d97ea1c212bc3dbbc8380))


### Chores

* **internal:** regenerate SDK with no functional changes ([4b2ebbf](https://github.com/trycourier/courier-csharp/commit/4b2ebbf9690a594a43345866ae776d54ff066aba))


### Documentation

* add raw responses to readme ([bf9e46d](https://github.com/trycourier/courier-csharp/commit/bf9e46d421e6563c5a6fd24f81ba3b0fac11b431))


### Refactors

* **client:** make unions implement `ModelBase` ([2204d0c](https://github.com/trycourier/courier-csharp/commit/2204d0c7cf1cf5768a0c511431eb1e3c5310a105))

## 5.0.0 (2026-01-08)

Full Changelog: [v4.0.0...v5.0.0](https://github.com/trycourier/courier-csharp/compare/v4.0.0...v5.0.0)

### ⚠ BREAKING CHANGES

* **client:** change casing of some identifiers
* **client:** **Migration:** Only use all-caps in PascalCase for two-letter acronyms. Otherwise, use a capital letter for the first letter and lowercase letters for the rest.

### Bug Fixes

* **ci:** run tests properly on windows ([fde3d83](https://github.com/trycourier/courier-csharp/commit/fde3d836fc3299ac27be468a45e6422540fa883d))
* **client:** don't dispose `HttpResponse` for methods that directly return it ([67b9945](https://github.com/trycourier/courier-csharp/commit/67b99452f085cc12425a002ec9ebe065d4ebda24))


### Chores

* **internal:** add files to sln so they show up in visual studio ([fbc52cb](https://github.com/trycourier/courier-csharp/commit/fbc52cbb1dcff458c591d4b94250011e18685d2b))
* **internal:** regenerate SDK with no functional changes ([5b5c8bf](https://github.com/trycourier/courier-csharp/commit/5b5c8bfbacfd46dc155f71063129d5003ccdc053))
* **internal:** suppress a diagnostic ([6954ea8](https://github.com/trycourier/courier-csharp/commit/6954ea825b91634f7a162a57f8f695496d0f258c))
* rename some identifiers ([bfbebe8](https://github.com/trycourier/courier-csharp/commit/bfbebe8444b3c92c34fe072c9bfc43a09e3f0fc8))


### Refactors

* **client:** change casing of some identifiers ([b71d9c8](https://github.com/trycourier/courier-csharp/commit/b71d9c80faa060b21326ef332e47c97db910571b))

## 4.0.0 (2026-01-05)

Full Changelog: [v3.3.0...v4.0.0](https://github.com/trycourier/courier-csharp/compare/v3.3.0...v4.0.0)

### ⚠ BREAKING CHANGES

* **client:** add pagination

### Features

* **api:** add webhook/slack/msteams/pagerduty/audience recipients, update recipient to union ([b61e9b9](https://github.com/trycourier/courier-csharp/commit/b61e9b93a0bf6e4eb9e118fda6ed71b35d28119f))
* **client:** add multipart form data support ([6f9e8f5](https://github.com/trycourier/courier-csharp/commit/6f9e8f56c2f3374cc2e280395294bf258694f459))
* **client:** add pagination ([02596ff](https://github.com/trycourier/courier-csharp/commit/02596ffe7c1f9d8b443ade01b06ae00e6c38163f))


### Bug Fixes

* **internal:** test nullability warnings ([285d46b](https://github.com/trycourier/courier-csharp/commit/285d46b6c07150da9bd7013ff79b4c1147723125))


### Chores

* **client:** improve object instantiation ([82d71f5](https://github.com/trycourier/courier-csharp/commit/82d71f55b0f5a38ead50d204156e8c13bc545909))
* **internal:** share csproj properties with dir build props ([285d46b](https://github.com/trycourier/courier-csharp/commit/285d46b6c07150da9bd7013ff79b4c1147723125))
* **internal:** turn off overzealous lints ([46c7aad](https://github.com/trycourier/courier-csharp/commit/46c7aad31389cf08ebd0deb365b26d09d35c249b))
* **internal:** use `Random.Shared` in newer .NET versions ([10521ce](https://github.com/trycourier/courier-csharp/commit/10521cec393e6ee2c86b1d5b886636d98b59c36c))
* **internal:** use better test examples ([285d46b](https://github.com/trycourier/courier-csharp/commit/285d46b6c07150da9bd7013ff79b4c1147723125))


### Documentation

* add contributing.md ([f3ceb03](https://github.com/trycourier/courier-csharp/commit/f3ceb03bec24a015c9c204d43ddad6758242d4d6))

## 3.3.0 (2025-12-16)

Full Changelog: [v3.2.0...v3.3.0](https://github.com/trycourier/courier-csharp/compare/v3.2.0...v3.3.0)

### Features

* Add timezone field to Delay schema ([1518fef](https://github.com/trycourier/courier-csharp/commit/1518fefe696d63fcd38b2356e968e172c4ffcec6))
* **client:** add EnvironmentUrl ([3ba6cea](https://github.com/trycourier/courier-csharp/commit/3ba6cea4c71923be5e4c3fe9b19bfe8777120536))
* Update bulk API spec: make event required, document profile.email req… ([eec9c04](https://github.com/trycourier/courier-csharp/commit/eec9c04cbffc88b54de3c89f6d97e589c8e8f8fd))


### Bug Fixes

* **internal:** add nullability checks for tests ([a9be5e2](https://github.com/trycourier/courier-csharp/commit/a9be5e2509e9b07d47a5b64e45b7065f64f81579))


### Chores

* **client:** improve union validation ([7a5bddd](https://github.com/trycourier/courier-csharp/commit/7a5bddd563e23ec7273ebaf13c44571da17af7cc))
* **client:** update test dependencies ([465bcef](https://github.com/trycourier/courier-csharp/commit/465bcef9ccf78cb23f95fe385aac02b9ca972d0c))
* **internal:** add enum tests ([fbb5535](https://github.com/trycourier/courier-csharp/commit/fbb553576bdd617e6c622ce4d1b9543833214f56))
* **internal:** add union tests ([e38039d](https://github.com/trycourier/courier-csharp/commit/e38039dd5a6961f872746ce673b9bb4d72e74392))
* **internal:** codegen related update ([07c7db2](https://github.com/trycourier/courier-csharp/commit/07c7db275f6d4387a0024e2dc890e1c63232ac91))

## 3.2.0 (2025-12-08)

Full Changelog: [v3.1.0...v3.2.0](https://github.com/trycourier/courier-csharp/compare/v3.1.0...v3.2.0)

### Features

* Fix UsersGetAllTokensResponse to return object with tokens property i… ([6b00b29](https://github.com/trycourier/courier-csharp/commit/6b00b297425c2be66699fb7fae8d3c00b719e818))

## 3.1.0 (2025-12-08)

Full Changelog: [v3.0.0...v3.1.0](https://github.com/trycourier/courier-csharp/compare/v3.0.0...v3.1.0)

### Features

* Add event_ids field to Notification schema ([e8f8182](https://github.com/trycourier/courier-csharp/commit/e8f8182b7a3c253c8414f621086b613699d1c076))
* **client:** add x-stainless-retry-count ([a1d9ccf](https://github.com/trycourier/courier-csharp/commit/a1d9ccfd76e895a765ae35b36ec458f3cb04701f))
* **client:** improve some names ([3a375fd](https://github.com/trycourier/courier-csharp/commit/3a375fda45bc8d72838d8df49cbde884b237eaba))


### Bug Fixes

* **client:** with expressions for models ([68ee5c5](https://github.com/trycourier/courier-csharp/commit/68ee5c55e261b29ddd563489f44f5019c846b2e8))


### Documentation

* add more comments ([d7a7206](https://github.com/trycourier/courier-csharp/commit/d7a72066ff643e9df036194e0ae327b319539ada))

## 3.0.0 (2025-12-03)

Full Changelog: [v2.0.0...v3.0.0](https://github.com/trycourier/courier-csharp/compare/v2.0.0...v3.0.0)

### ⚠ BREAKING CHANGES

* **client:** use readonly types for properties

### Features

* **client:** additional methods for positional params ([6a429c3](https://github.com/trycourier/courier-csharp/commit/6a429c3601a83cef722920ee08dd5f85da6c9620))
* **client:** improve csproj ([db90bf5](https://github.com/trycourier/courier-csharp/commit/db90bf5d8f304d2cdef03e30f04155ce4f76920c))
* **client:** support .NET Standard 2.0 ([ee78b7f](https://github.com/trycourier/courier-csharp/commit/ee78b7f540d501ffd037157fd83d86a7aee84a7d))
* **internal:** add additional object tests ([2eff9c9](https://github.com/trycourier/courier-csharp/commit/2eff9c9d3a785032619317de9bd1488bb148992c))


### Bug Fixes

* **client:** check response status when `MaxRetries = 0` ([50dda8e](https://github.com/trycourier/courier-csharp/commit/50dda8ee8d6673ccd073190a91d074018d6f6aad))
* **client:** fix duplicate Go struct resulting from name derivations schema ([54e642d](https://github.com/trycourier/courier-csharp/commit/54e642dd40d477190053b4dd5bb0f0864a7e1bfe))
* **client:** handling of null value type ([4a24e81](https://github.com/trycourier/courier-csharp/commit/4a24e81cc6f994b3ac59332ef82cbf6344360929))
* **client:** support patch properly on .net standard 2.0 ([4576b6b](https://github.com/trycourier/courier-csharp/commit/4576b6b6325c4797b2f8484c150f41f7eb1e3a1a))
* **client:** use `JsonElement` in more places ([aedf080](https://github.com/trycourier/courier-csharp/commit/aedf08000a0e17f209e3caf9e9b451cbc8546ab1))
* **client:** use readonly types for properties ([bf4c4a0](https://github.com/trycourier/courier-csharp/commit/bf4c4a07b76c6a58c42c70989fbcaa4d43f6deee))
* **internal:** don't format csproj files ([b10fc7b](https://github.com/trycourier/courier-csharp/commit/b10fc7b5288317cfafd4bb5c39247e6661dce614))
* **internal:** install csharpier during ci lint phase ([b31b046](https://github.com/trycourier/courier-csharp/commit/b31b046edd1655ff1cdff6f737200fa504c4be29))
* **internal:** minor project fixes ([8032f51](https://github.com/trycourier/courier-csharp/commit/8032f51e9e77a28cb5510ed6da9656ba84b54625))
* **internal:** running net462 tests on ci ([5de3b0d](https://github.com/trycourier/courier-csharp/commit/5de3b0d99985a69d024e795dbd598cd7dbc2ebf7))


### Performance Improvements

* **client:** use async deserialization in `HttpResponse` ([fd07a51](https://github.com/trycourier/courier-csharp/commit/fd07a51a33cd5b21fc8afac1dca6828c7ce2fb7b))


### Chores

* **client:** change name of underlying properties for models and params ([7cce984](https://github.com/trycourier/courier-csharp/commit/7cce9845fa5ef2f5096cb17e5ec36699f45f6d9d))
* **internal:** equality and more unit tests ([24f3333](https://github.com/trycourier/courier-csharp/commit/24f333368798b816c052988679e18908fb321353))
* **internal:** remove redundant keyword ([9775992](https://github.com/trycourier/courier-csharp/commit/9775992cdcb6fcdf8b4aa13ae42d005a9b66db4f))
* **internal:** suppress diagnostic for .netstandard2.0 ([48265c0](https://github.com/trycourier/courier-csharp/commit/48265c01a8b8316e68680d9b701899372412883a))
* **internal:** update csproj formatting ([fe313dc](https://github.com/trycourier/courier-csharp/commit/fe313dcc15889707657db29c8590c528476fe7fb))
* **internal:** update release please config ([69e425f](https://github.com/trycourier/courier-csharp/commit/69e425f0ce6d15ea5c100e2b69dd15abb3177269))


### Documentation

* add more comments ([e7586af](https://github.com/trycourier/courier-csharp/commit/e7586afa54cd801600f0bc962894a2537bb4918e))


### Refactors

* **client:** make unknown variants implicit ([c336420](https://github.com/trycourier/courier-csharp/commit/c336420f9f9f4c60f1f7108fb3ec010d193c46d1))
* **internal:** remove abstract static methods ([8f7e8a0](https://github.com/trycourier/courier-csharp/commit/8f7e8a05bd9b5534c958062eaa404cd4a987b3f0))
* **internal:** share get/set logic ([4a24e81](https://github.com/trycourier/courier-csharp/commit/4a24e81cc6f994b3ac59332ef82cbf6344360929))

## 2.0.0 (2025-11-18)

Full Changelog: [v1.1.0...v2.0.0](https://github.com/trycourier/courier-csharp/compare/v1.1.0...v2.0.0)

### ⚠ BREAKING CHANGES

* **client:** improve names of some types

### Features

* **client:** add `HttpResponse.ReadAsStream` method ([99c74e4](https://github.com/trycourier/courier-csharp/commit/99c74e418467fc19383c38f2c5d11199d8f21e4b))
* JWT scope updates ([f4dab2e](https://github.com/trycourier/courier-csharp/commit/f4dab2ee28442df7777e2fa2774da1f1b89b4cae))
* Test ([a0e9dde](https://github.com/trycourier/courier-csharp/commit/a0e9ddef461c91cb712fcad9831e49b8f648c6f7))


### Chores

* **client:** deprecate some symbols ([f4f7dc0](https://github.com/trycourier/courier-csharp/commit/f4f7dc036413c8333b566609e7bee1fc82b73011))
* **internal:** codegen related update ([a330775](https://github.com/trycourier/courier-csharp/commit/a33077544f5170c34aa5c4c5a11dce86df1c43fb))
* **internal:** update release please config ([86e6a38](https://github.com/trycourier/courier-csharp/commit/86e6a38fe6047e4d69f3ddb5782974db3a9cbfad))


### Documentation

* **internal:** add warning about implementing interface ([6483262](https://github.com/trycourier/courier-csharp/commit/6483262d707519bfb06cbad62cf47c7831911df5))


### Refactors

* **client:** improve names of some types ([0a32bcc](https://github.com/trycourier/courier-csharp/commit/0a32bcc702cef8c8f0d23d0241541a15e8bf7e34))
* **client:** move some defaults out of `ClientOptions` ([7824dc3](https://github.com/trycourier/courier-csharp/commit/7824dc3d616f5c85de8902f64cb8401a54a5f6dd))

## 1.1.0 (2025-11-12)

Full Changelog: [v1.0.0...v1.1.0](https://github.com/trycourier/courier-csharp/compare/v1.0.0...v1.1.0)

### Features

* NPM enabled ([db84330](https://github.com/trycourier/courier-csharp/commit/db84330198fff3d431e4850397d113432b522048))

## 1.0.0 (2025-11-12)

Full Changelog: [v1.0.0-alpha2...v1.0.0](https://github.com/trycourier/courier-csharp/compare/v1.0.0-alpha2...v1.0.0)

### ⚠ BREAKING CHANGES

* **client:** flatten service namespaces
* **client:** interpret null as omitted in some properties
* **client:** make models immutable

### Features

* Attempt kick off again ([cfb2dbe](https://github.com/trycourier/courier-csharp/commit/cfb2dbe8d349a33d850e8a41801c34858bfb0749))
* **client:** add cancellation token support ([4a71c3e](https://github.com/trycourier/courier-csharp/commit/4a71c3e8e32df9641333d420044c2e35940debea))
* **client:** add response validation option ([3e9fae2](https://github.com/trycourier/courier-csharp/commit/3e9fae221cf807c8196e6154634ea10c4db7ae1b))
* **client:** add retries support ([ba8dc40](https://github.com/trycourier/courier-csharp/commit/ba8dc402d27c8c49fc2fb091df1d44d83e5df31b))
* **client:** add some implicit operators ([8c93861](https://github.com/trycourier/courier-csharp/commit/8c938619cf7f3b4203e82a05a5f7ff85f29adcf1))
* **client:** add support for option modification ([fdaacfa](https://github.com/trycourier/courier-csharp/commit/fdaacfa472b5fd83e7b1a3725fabf6b81bc4d8a5))
* **client:** make models immutable ([1a4515b](https://github.com/trycourier/courier-csharp/commit/1a4515b65f1b59a3bc05bfa662e04b78719d9660))
* **client:** send `User-Agent` header ([e03b54b](https://github.com/trycourier/courier-csharp/commit/e03b54bf398bfb8eb59245eb0253140b88f60da3))
* **client:** send `X-Stainless-Arch` header ([355ce4d](https://github.com/trycourier/courier-csharp/commit/355ce4df5a9c23ea908a887e9de0cfcf12d9c47e))
* **client:** send `X-Stainless-Lang` and `X-Stainless-OS` headers ([ec7b4b8](https://github.com/trycourier/courier-csharp/commit/ec7b4b8404519c719d16df319b3e17e671448536))
* **client:** send `X-Stainless-Package-Version` headers ([a4171fd](https://github.com/trycourier/courier-csharp/commit/a4171fd9de7b6329d96c693f5211a409810ad88c))
* **client:** send `X-Stainless-Runtime` and `X-Stainless-Runtime-Version` ([263cbf1](https://github.com/trycourier/courier-csharp/commit/263cbf1d6248ea1c081f22819243ded8660b3c7f))
* **client:** send `X-Stainless-Timeout` header ([c0c691a](https://github.com/trycourier/courier-csharp/commit/c0c691abc95312f3d6fb628b1934da3b698773ca))
* **client:** support request timeout ([7d68644](https://github.com/trycourier/courier-csharp/commit/7d68644246482254f3a0aee0f77808640a4effa8))
* Organization update ([b82d346](https://github.com/trycourier/courier-csharp/commit/b82d346403253e6f0f1ae5107a58a6333f3c538b))
* Spec Comment Change ([eaf3aab](https://github.com/trycourier/courier-csharp/commit/eaf3aabfecc31c2054d3e1e437311f1800277645))
* Token Prop Description Change ([7110be1](https://github.com/trycourier/courier-csharp/commit/7110be1a27a6cca7167eb7292a9480d53e6a8fad))


### Bug Fixes

* Better Python Samples + Updates to naming ([324f06a](https://github.com/trycourier/courier-csharp/commit/324f06ad204a0b4ba30651df5330e992ce6300f2))
* **client:** interpret null as omitted in some properties ([025593e](https://github.com/trycourier/courier-csharp/commit/025593e5aa6aed69408f1af780a7eb39530c42dc))


### Performance Improvements

* **client:** optimize header creation ([8bcbba2](https://github.com/trycourier/courier-csharp/commit/8bcbba2466755dc38cf27ed559847bf7d6c331e6))


### Chores

* **client:** simplify field validations ([3e9fae2](https://github.com/trycourier/courier-csharp/commit/3e9fae221cf807c8196e6154634ea10c4db7ae1b))
* **internal:** add prism log file to gitignore ([6215c41](https://github.com/trycourier/courier-csharp/commit/6215c4157c61129c00494b8243d49195c57b8ca2))
* **internal:** codegen related update ([370e046](https://github.com/trycourier/courier-csharp/commit/370e046e7f4398ac1c07ab17b0bc3c6f0e84ec45))
* **internal:** delete empty test files ([6feb8cd](https://github.com/trycourier/courier-csharp/commit/6feb8cd995e11fb347f3779206ed504c6854b223))
* **internal:** extract `ClientOptions` struct ([ed8a90d](https://github.com/trycourier/courier-csharp/commit/ed8a90d5e1cf1137cde837181830167a2820eea2))
* **internal:** full qualify some references ([f2b2bff](https://github.com/trycourier/courier-csharp/commit/f2b2bff6b34e0ca36ffc09759636ba0311246d50))
* **internal:** improve devcontainer ([e696694](https://github.com/trycourier/courier-csharp/commit/e69669492371d1345b21a023c115f08941558340))
* **internal:** minor improvements to csproj and gitignore ([4c26559](https://github.com/trycourier/courier-csharp/commit/4c26559873809df61b43d0ad48ee55bcbdab3b12))
* **internal:** reduce import qualification ([044c3f8](https://github.com/trycourier/courier-csharp/commit/044c3f877e50bbc53c01465ace3f78d5bdecc27a))
* update SDK settings ([0232166](https://github.com/trycourier/courier-csharp/commit/02321665974d4fc60dd59693ace28142e21243c5))


### Documentation

* **client:** document `WithOptions` ([270f86a](https://github.com/trycourier/courier-csharp/commit/270f86ae473c27464521f814546a9c7b72b8ea46))
* **client:** document max retries ([76b8e6d](https://github.com/trycourier/courier-csharp/commit/76b8e6dba5985ebbbc6dc0d8df6952f68e731bb3))
* **client:** document response validation ([f48fca0](https://github.com/trycourier/courier-csharp/commit/f48fca037ae6894f0fd76999899216424975373e))
* **client:** document timeout option ([472ff48](https://github.com/trycourier/courier-csharp/commit/472ff48b1a9c5cc064b81bb251b6fab1151ebcae))
* **client:** improve snippet formatting ([dc01c18](https://github.com/trycourier/courier-csharp/commit/dc01c180926fa917a3f0c134b689a7219ef5b086))
* **client:** separate comment content into paragraphs ([cd741ed](https://github.com/trycourier/courier-csharp/commit/cd741ed030a9d69d526da947e8a9c08bf958aed1))


### Refactors

* **client:** flatten service namespaces ([b92687e](https://github.com/trycourier/courier-csharp/commit/b92687eb7b0a18fa3e0e43ccc81a2791d991af1c))
* **client:** pass around `ClientOptions` instead of client ([ce05c19](https://github.com/trycourier/courier-csharp/commit/ce05c19c18e94605ebfb9bf3a2ce50093eb82649))

## 1.0.0-alpha2 (2025-10-31)

Full Changelog: [v1.0.0-alpha1...v1.0.0-alpha2](https://github.com/trycourier/courier-csharp/compare/v1.0.0-alpha1...v1.0.0-alpha2)

### Features

* Comment adjustment to kick of build ([6e9e20c](https://github.com/trycourier/courier-csharp/commit/6e9e20c6a5b189684233a90acf5fd20f6b66f901))


### Bug Fixes

* Comment to kick off build ([158b124](https://github.com/trycourier/courier-csharp/commit/158b12492b8e17644ac3868980b6ca74e547d10b))
* **internal:** minor bug fixes on model instantiation and union validation ([c064475](https://github.com/trycourier/courier-csharp/commit/c064475ae553d991dfcb87510e53623fdc278461))

## 1.0.0-alpha1 (2025-10-18)

Full Changelog: [v1.0.0-alpha0...v1.0.0-alpha1](https://github.com/trycourier/courier-csharp/compare/v1.0.0-alpha0...v1.0.0-alpha1)

### Features

* More PHP and attempted node automerge ([bbdaa77](https://github.com/trycourier/courier-csharp/commit/bbdaa77b47d46b8835c5de3e13ede2dc033ef0ab))


### Bug Fixes

* Dep Warning ([09bb055](https://github.com/trycourier/courier-csharp/commit/09bb05576a07ada91cd00acc87c334ee9085c642))
* Updated paths for each model and go example updates ([8324cfd](https://github.com/trycourier/courier-csharp/commit/8324cfde1ecd60e36fdff7bd040c34b3661e7579))

## 1.0.0-alpha0 (2025-10-14)

Full Changelog: [v0.1.0...v1.0.0-alpha0](https://github.com/trycourier/courier-csharp/compare/v0.1.0...v1.0.0-alpha0)

### Features

* Changes to spec, examples and scripts ([6458d15](https://github.com/trycourier/courier-csharp/commit/6458d1581373364ba37c6fa5e8f08123b396e4be))

## 0.1.0 (2025-10-14)

Full Changelog: [v0.0.1...v0.1.0](https://github.com/trycourier/courier-csharp/compare/v0.0.1...v0.1.0)

### Features

* **api:** manual updates ([150c602](https://github.com/trycourier/courier-csharp/commit/150c602a311b6e107e8d4db0bf1e7727e44382fe))
* **api:** manual updates ([0f54d69](https://github.com/trycourier/courier-csharp/commit/0f54d696e80505a8c0952602ef94d1b6860c87bc))
* **api:** manual updates ([6046287](https://github.com/trycourier/courier-csharp/commit/604628763283339bf2dea199cf2a9cd6000ba3e8))
* **api:** manual updates ([3a0716d](https://github.com/trycourier/courier-csharp/commit/3a0716d1680745cfdf5e3914b3f30a73d89d5541))
* **api:** manual updates ([305c2a8](https://github.com/trycourier/courier-csharp/commit/305c2a862f2c469304e01d5b90cb5b6b19008d0c))
* **api:** manual updates ([716af85](https://github.com/trycourier/courier-csharp/commit/716af85b56c054e603dee4a296dfb9f2d31063de))
* **api:** manual updates ([70c393d](https://github.com/trycourier/courier-csharp/commit/70c393d4f4b3b4193bacdb5b8240be509acbd871))
* **api:** manual updates ([0b00456](https://github.com/trycourier/courier-csharp/commit/0b0045622ce6ca027a859b6011c4c16492a4bdd3))
* **api:** manual updates ([ba68884](https://github.com/trycourier/courier-csharp/commit/ba688847d5f3c69032034c7c437a2c973a5d1d62))
* **api:** manual updates ([0aef606](https://github.com/trycourier/courier-csharp/commit/0aef60638a2b129a54699a85ecdc5baad9bc80ba))
* **api:** manual updates ([610c174](https://github.com/trycourier/courier-csharp/commit/610c174d96d9079a4e7a6277f998b1df54efa1e2))
* **api:** manual updates ([f33646a](https://github.com/trycourier/courier-csharp/commit/f33646ad20ed860a83a9a143c552d0c1c1c6aab4))
* **api:** manual updates ([9360a1e](https://github.com/trycourier/courier-csharp/commit/9360a1e31e19a818bcdc39aa34d9e7250538abf5))
* **api:** manual updates ([eba702d](https://github.com/trycourier/courier-csharp/commit/eba702d6f4012affd5db600fb949ea87e0d1a555))
* **api:** manual updates ([eb153f1](https://github.com/trycourier/courier-csharp/commit/eb153f1cf51394246436ba4e7d3933c226550eb8))
* **api:** manual updates ([f3af685](https://github.com/trycourier/courier-csharp/commit/f3af685e18705bb3b678c078572abdaf94cee838))
* **api:** manual updates ([4c0dce4](https://github.com/trycourier/courier-csharp/commit/4c0dce48f115a1fbbd1336c0a037b52d3256b695))
* **api:** manual updates ([c8cd2de](https://github.com/trycourier/courier-csharp/commit/c8cd2de31fa3c47636cc4443d0548a08ed26a264))
* **api:** manual updates ([285843a](https://github.com/trycourier/courier-csharp/commit/285843aabdbd692b7c49497832b9647f81117c0e))
* **api:** manual updates ([22b6664](https://github.com/trycourier/courier-csharp/commit/22b6664af1b901d36a21be9ea5f07ef616be014a))
* **api:** manual updates ([4ad6b6b](https://github.com/trycourier/courier-csharp/commit/4ad6b6b7b0fa115dac3ed546e3db122ee1bc677d))
* **api:** manual updates ([b91cb3d](https://github.com/trycourier/courier-csharp/commit/b91cb3d53914f205f649af1f6c180eab996a7e70))
* **api:** manual updates ([c177c43](https://github.com/trycourier/courier-csharp/commit/c177c436120795ef65a4e99c51d276728e984763))
* **api:** manual updates ([3db70da](https://github.com/trycourier/courier-csharp/commit/3db70dadbcbed8fe12972a6ce110dd262381507a))
* **api:** manual updates ([d382d5e](https://github.com/trycourier/courier-csharp/commit/d382d5e731725f3794563e3f7d5fd3bbbe08236f))
* **api:** manual updates ([23dda11](https://github.com/trycourier/courier-csharp/commit/23dda11e3d100044c6ef3f82d3fae6bef32bfad1))
* **api:** manual updates ([770ff34](https://github.com/trycourier/courier-csharp/commit/770ff34472e014d851834c9ae72eae4c15191fe9))
* **api:** manual updates ([d08651e](https://github.com/trycourier/courier-csharp/commit/d08651e0cbea0bde2daaca033e07d8c157b88ef5))
* **api:** manual updates ([df7481e](https://github.com/trycourier/courier-csharp/commit/df7481e8b56f4cdb8e0ed0b68066c53736ad1eb0))
* **api:** manual updates ([d08289a](https://github.com/trycourier/courier-csharp/commit/d08289a5a50169ba89a6ee399cd22647726bcb1e))
* **client:** refactor unions ([c0de93e](https://github.com/trycourier/courier-csharp/commit/c0de93e4bea470ea6a1e4735764c6e4d8737fc83))
* Examples and ref polish ([0049bd2](https://github.com/trycourier/courier-csharp/commit/0049bd2ba39ce59f0cdec2d082429ba164b01176))
* **internal:** add dev container ([af90ed9](https://github.com/trycourier/courier-csharp/commit/af90ed99cd28ff6fa7ec543460c232303bddb931))
* Model sync ([3ae0cc0](https://github.com/trycourier/courier-csharp/commit/3ae0cc07bb3c9ed658de6a5b79b663411797e3c3))
* Polish and Kick of Java Kit Gen ([af84106](https://github.com/trycourier/courier-csharp/commit/af84106381b0d739cca10981da57d3f9793245d4))
* Template Id ([dcc3ef6](https://github.com/trycourier/courier-csharp/commit/dcc3ef67a4ee5e0bf0c814038cfeb870a010dca8))
* Test Github Action ([9df50a9](https://github.com/trycourier/courier-csharp/commit/9df50a94c7aeec8caf9c4c104fd146bbf54716f4))


### Chores

* **internal:** restructure some imports ([4d553f5](https://github.com/trycourier/courier-csharp/commit/4d553f595f178337856256e910ebd703c0a845ab))
* sync repo ([0dacae4](https://github.com/trycourier/courier-csharp/commit/0dacae4b53bfed438732c9b2eb5dd98e2d72c395))
* update SDK settings ([4e24bdb](https://github.com/trycourier/courier-csharp/commit/4e24bdb64b47ee721c04a100e9ad3f9126665880))
* update SDK settings ([c390781](https://github.com/trycourier/courier-csharp/commit/c390781282cf54a9f6e99b1ff0a5d093b2ca2751))

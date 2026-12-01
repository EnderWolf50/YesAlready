# YesAlready Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/YesAlready> (remote `upstream`, default branch `master`). The fork is EnderWolf50/YesAlready (remote `origin`).
- Base: `ca2288dd1400940af25a17c471023939c63e8bdf` ("Update YesAlready.cs", 2025-11-10), tag `v1.13.04`. At this commit `YesAlready/YesAlready.csproj` uses `Dalamud.NET.Sdk/13.0.0`, `ECommons` 3.0.1.5, `Version` `0.0.0.0`, and lockfile restore (`net9.0-windows`).
- Evidence: the next upstream commit, `1dca4bd08058b2a3b7944a38d0579350bea121eb` ("most of api14", 2025-12-18), has the base as its first parent. It moves `Dalamud.NET.Sdk` from `13.0.0` to `14.0.0` and `ECommons` from 3.0.1.5 to 3.1.0.2. No other first-parent commit sits between them.
- Submodules: `PunishLib` at `570b57b09f4f6d5978944d002a5a528b605e297e`, as pinned by the base. `YesAlready/YesAlready.csproj` does not reference it.
- Other remotes compared: `reference` is cycleapple/YesAlready, branch `api13-tw`. Its merge base with upstream is this same base commit, and it adds one commit, `619d0a3` ("Localize YesAlready interface for zh-TW", 2026-07-30). None of it is ported:
  - Interface translation (skipped): ImGui labels, tooltips, help text, window titles and default folder names in `YesAlready/UI/ConditionsListWindow.cs`, `YesAlready/UI/MainWindow.cs`, `YesAlready/UI/ZoneListWindow.cs` and the seven files under `YesAlready/UI/Tabs/`, plus the manifest `Punchline` and `Description` in `YesAlready/YesAlready.json`. Every changed C# line differs only inside string literals, apart from two removed byte-order marks.
  - Version and repository metadata (skipped): `Version` 0.0.0.0 to 0.0.0.1 in `YesAlready/YesAlready.csproj`, and `RepoUrl` pointed at the cycleapple fork in `YesAlready/YesAlready.json`.
  - Fixes the Taiwan client needs: none in the reference. The two changes below were found by searching the base.

## Changes

- `YesAlready/Features/SelectYesNo.cs`: `collectablePatterns` gains `收為收藏品`. The AutoCollectable check finds the collectable confirmation by a phrase, and upstream lists one only for English, Japanese, German and French, so on the Taiwan client the check never fires. The Taiwan client's `Addon` rows 1463 and 3815 read `確定要將下列道具收為收藏品嗎？<br>收藏價值：<num>` (3815 has ` : `), which matches the screenshot sample in the `dalamud-regional-client-adaptation` skill. `收為收藏品` occurs in no other `Addon` row of the Taiwan client (14,998 rows read from `exd/Addon_0_tc.exd`). The noun `收藏價值` was not used because it also occurs in other Yes/No confirmations, among them row 156 (`的收藏價值為，確定要降低品質變換成以下道具嗎？`, lowering an item's quality) and row 1450 (crafting a collectable), which the check would then confirm.
- `YesAlready/Features/SelectYesNo.cs`: `lfgPatterns` gains `確定要加入.*的小隊嗎？`. PartyFinderJoinConfirm matches the join confirmation with one pattern per language, each the text of `Addon` row 120 (English `Join <name>'s party?`, Japanese `<name>のパーティに参加します。よろしいですか？`, per the xivapi/ffxiv-datamining CSVs). The Taiwan client's row 120 reads `確定要加入<string(lstr1)>的小隊嗎？`.
- Traditional Chinese (Taiwan) interface: added `YesAlready/Loc.cs` and the catalog `YesAlready/Localization/zh-TW.json` (207 entries), embedded in `YesAlready/YesAlready.csproj`, and recorded the string audit in `docs/zh-TW-inventory.tsv`. `Loc.Init` in `YesAlready/YesAlready.cs` activates the catalog only while Dalamud's `UiLanguage` is `tw`; any other language shows the English text. Settings, tooltips, help text, window titles, command help, DTR status and chat or toast notices go through `Loc.T`/`Loc.F` in `YesAlready/YesAlready.cs`, `YesAlready/Features/ItemInspectionResult.cs`, `YesAlready/Features/SatisfactionSupply.cs`, `YesAlready/UI/MainWindow.cs`, `YesAlready/UI/ConditionsListWindow.cs`, `YesAlready/UI/ZoneListWindow.cs`, `YesAlready/UI/Components/NodeType.cs` and the seven files under `YesAlready/UI/Tabs/`; the hotkey combo items are translated at draw time. Unchanged: dialog matchers and collectable patterns, addon names (including the Bothers checkbox labels), tab names, command arguments, logs, and the default texts stored in configuration (`Add some text here!`, `Your text goes here`, `Untitled folder`, `Could not find target`/`name`). Hard-coded: the manifest `Punchline` and `Description` in `YesAlready/YesAlready.json`. The help examples quote Taiwan dialog text from `Addon` rows 533, 1857 and 3217 and NPC names from `ENpcResident`; the Mini Cactpot list line stays in English, since no 7.31 sheet holds its Taiwan text.

Checked and left unchanged:

- `ClientLanguage`: the only explicit use, `Svc.ClientState.ClientLanguage` in `YesAlready/Features/RetainerTaskResult.cs`, goes through Dalamud's `ClientLanguageExtensions.ToLumina`, which maps the Taiwan runtime's `TraditionalChinese` (7) to Lumina `TraditionalChinese`. The Taiwan `Addon` sheet's only language is `TraditionalChinese`.
- Sheet text matches in `YesAlready/Features/PurifyResult.cs` (`Addon` 2171), `YesAlready/Features/RetainerItemTransferProgress.cs` (`Addon` 13528), `YesAlready/Features/RetainerTaskResult.cs` (`Addon` 2365) and the GimmickYesNo check read the client-language sheet, so they compare Taiwan text with Taiwan text.
- `Item.Singular`, which the collectable check matches against the dialog's item name, is filled for all 1482 collectable items in the Taiwan `Item` sheet.
- `YesAlready/Features/ItemInspectionResult.cs` prints a "Received" chat line only when the description contains `※` (or a French phrase). Advancing and closing the window does not depend on it.
- Traditional Chinese gap round (2026-12-01): the tab names (`YesNo`, `Ok`, `List`, `Talk`, `Numerics`, `Custom`, `Bothers`, and `Core` through `UI/Components/BaseTab.cs`) are translated where drawn, through `Loc.Label`, so the English IDs stay unchanged, and the Core tab's view-mode combo maps `ViewMode` members to literals (`UI/Tabs/CoreTab.cs`). The catalog has 218 entries.
- Cross-vendor review fixes (2026-12-01): the Core tab's view-mode combo items keep an ID that does not depend on the translation with tw (`Loc.WithId`, ID = enum member); English IDs are unchanged.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore YesAlready/YesAlready.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build YesAlready/YesAlready.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `4dd39481bef4fac7411566fd56414c162e4bfa66`. The docs commit on top leaves the source identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.0.
- Package: `YesAlready/bin/Release/YesAlready/latest.zip`.
- `latest.zip` SHA-256: `bffbd76a4aafc7daaa688256be6e368c47e4124c0a44b775c7f86c625660ae93`.

The base's `YesAlready/YesAlready.csproj` sets `Version` 0.0.0.0. Upstream CI (`.github/workflows/publish.yml`) injects the release tag with `-p:AssemblyVersion=<tag>`, so a local build packages 0.0.0.0. The cycleapple fork ships 0.0.0.1.

Signature scan: the three patterns in `YesAlready/Watcher.cs`, `YesAlready/Features/DifficultySelectYesNo.cs` and `YesAlready/Features/InclusionShop.cs` each match once in the Taiwan `ffxiv_dx11.exe`, as do the 14 patterns embedded in the packaged `ECommons.dll`. The plugin defines no `[FieldOffset]` structs or fixed offsets of its own.

## Runtime verification

Confirmed in game: none.

Pending for the gap round: with Dalamud's language `tw`, check the main window's tab bar and the Core tab's view-mode combo show Chinese and that each tab keeps its contents and selection after switching Dalamud's language; with English, the tabs read YesNo, Ok, List, Talk, Numerics, Bothers, Custom.

Pending in the Taiwan client:

- Load and reload YesAlready, and open `/yesalready`.
- A YesNo entry the player adds clicks its dialog, and `/yesalready last` captures the Taiwan dialog text.
- AutoCollectable: a gathered or fished collectable confirmation is recognized, the item name is read from `AtkValues[15]`, and the collectability threshold decides Yes or No.
- PartyFinderJoinConfirm: joining from the Party Finder clicks the `確定要加入…的小隊嗎？` confirmation.
- The three signature hooks: the dialog watcher, difficulty selection and InclusionShop category memory.
- Interface language: with Dalamud's language set to `tw`, the main window tabs, Bothers headers and descriptions, entry popups, help tooltips, the Zone and Conditions list windows, `/yesalready help`, the `Added a new ... entry.` and `Duty Confirm ...` messages and the DTR entry show Traditional Chinese; after switching Dalamud to English they show English again.

Pending for the review fixes: with Dalamud's language `tw`, switch the Core tab's view mode through each value; in English, the same.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `1dca4bd`. The base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown, and keep the two pattern additions in `YesAlready/Features/SelectYesNo.cs` on top.

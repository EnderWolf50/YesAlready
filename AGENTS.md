# YesAlready Taiwan API 13 branch

`api13` keeps PunishXIV/YesAlready at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- The per-language dialog patterns in `YesAlready/Features/SelectYesNo.cs` (`lfgPatterns`, `collectablePatterns`) are game text. A Traditional Chinese entry comes from the Taiwan client's own data (the `Addon` row the other languages' entries come from) or a Taiwan-client screenshot, never from a translation.
- The match strings players enter in the YesNo, Ok, List, Talk and Numerics tabs are configuration, not code. This branch adds no default entries.
- The interface is translated only through the catalog `YesAlready/Localization/zh-TW.json` (`docs/zh-TW-inventory.tsv`), shown while Dalamud's language is `tw`; matchers, addon names and stored configuration text stay untranslated.

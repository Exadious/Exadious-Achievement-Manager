# Exadious Achievement Manager · Manual

**English** · [Deutsch](Handbuch.md) · [Русский](Manual.ru.md) · [Français](Manual.fr.md)

[README](../README.md) · [Changelog](../CHANGELOG.md) · [ZIP 1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip)

## Overview

**Version 1.1.0** for ArchiSteamFarm 7.0.0.12 and .NET 11 manages games, achievements and statistics for ASF bots through a dashboard, commands and an IPC interface.

Search your library, find rare achievements and review changes before confirming. Schedules run in ASF even after you close the browser.

| Library | Automation | Management |
| --- | --- | --- |
| Live search, tiles and lists | Multiple games per bot | Backups and history |
| Progress and rarity | Pause and resume | Profiles and notifications |

> [!IMPORTANT]
> [Download plugin ZIP 1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip) · [Changelog](../CHANGELOG.md) · [Build from source](#build-with-powershell)
>
> [Upgrade to EXAAchievementManager](#upgrade-to-exaachievementmanager)

## Quick start

1. Before upgrading, stop ASF and back up the plugin folder and all of `config/` outside `plugins`.
2. Extract `Exadious-Achievement-Manager-1.1.0.zip` to a dedicated subfolder of `plugins` with the DLL alongside `www`. Remove older copies from the search path. Leave settings, bot files and schedules in place.
3. Start ASF and look for `Exadious Achievement Manager 1.1.0.0 loaded` in the log. Double-check with `!ach version`.
4. With IPC enabled, open the [dashboard](http://localhost:1242/EXAAchievementManager/) on the ASF host. For Docker or NAS, substitute the published IPC host and port. Enter the IPC password if prompted.
5. Select a connected bot. Search **Games** by name or App ID, open a game and check **Achievements** and **Statistics**. This creates no Steam writes. Approved schedules may resume automatically on login.

## Naming and compatibility

Products use **Exadious + function name**. **Exadious Achievement Manager** appears in ASF, the dashboard, version replies, file properties and the `Name` field of `Settings`. Update integrations that compare the old name as text.

| Identifier | Purpose |
| --- | --- |
| `EXAAchievementManager.dll` | DLL · 1.1.0 |
| `EXAAchievementManager` | ASF.json key and data folder under config |
| `/EXAAchievementManager/` | Dashboard · 1.1.0 |
| `/Api/EXAAchievementManager` | IPC · 1.1.0 |
| `ach`, `X-ASFAM-Request`, `ASFAM_PUBLISHER_POLICY` | Commands, request header and optional publisher configuration |

## Upgrade to EXAAchievementManager

> [!IMPORTANT]
> Legacy settings and data folders still work independently. If both key names or both directories exist, the plugin disables itself. Check which copy is current before proceeding.

1. Stop ASF. Back up the entire config directory and the old plugin outside the ASF installation. Keep bot names unchanged.
2. Move the old plugin out of the plugin search path. Never load both DLLs. Extract the new ZIP so these paths exist — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. If present, rename the entire data directory, including backups, history and the automatic queue — `config/ASFAchievementManager/` → `config/EXAAchievementManager/`.
4. In `config/ASF.json`, rename the existing key only. Keep all values and permissions. `"ASFAchievementManager"` → `"EXAAchievementManager"`.
5. Update bookmarks, proxy rules and API clients — `/EXAAchievementManager/`, `/Api/EXAAchievementManager`.
6. Restart ASF, reload the browser and verify `!ach version`, backups and the queue. Confirmed schedules may resume when the bot logs in.

Reverse the renames before rollback. Keep bot names because they determine storage paths. To roll back, stop ASF and reinstall the previous program version. Check Steam before restoring older schedules. Local backups cannot undo Steam changes.

## Configuration for 1.1.0

All five options belong in `EXAAchievementManager` in the global ASF.json. Omitting the section uses defaults. Unknown keys, wrong types and duplicate or invalid App IDs disable the section and plugin.

| Option | Default | Effect |
| --- | --- | --- |
| Enabled | true | Enable the plugin |
| LogBotEvents | false | Log bot registrations |
| SteamKitApps | none | Unique positive App IDs approved for experimental SteamKit writes |
| AssumeZeroForPortalWake | false | Experimental first initialization for Portal 2 |
| AssumeZeroForPortalMissingBlocks | false | Experimentally fill missing Portal 2 bitfields |

For read-only Steam access leave the app list empty and omit the publisher policy. With IPC enabled, SteamKit writes require an IPC password. HTTP sends passwords and commands in plain text. Restrict access to trusted devices. Web statistics edits require HTTPS or loopback. Approving an app does not guarantee support for every field.

## Using the dashboard

| Page | Task |
| --- | --- |
| Dashboard | Review library or game progress and activity over 7 or 30 days |
| Bots | Check account, connection and target before acting |
| Games | Live search, favorites, playtime, list and tile views |
| Achievements | Review details, global rarity, filters and selection before confirming approved edits |
| Statistics | Inspect values, types and diagnostics, watch fields and check targets |
| Time management | Keep local time notes. Steam timestamps cannot be backdated |
| Automation | Check confirmed steps, time left and upcoming games, pause or resume |
| History | Review operations, errors and linked backups, export JSON |
| Backups | Check, compare, restore or delete up to 20 backups per bot and account |
| Profiles | Load, rename or delete selections |
| Settings | Language, appearance, start page, chart period and notifications |

## Operation and troubleshooting

- **Restart or scheduler pause.** Mount `config/EXAAchievementManager/automatic` as persistent writable storage. Remaining time is saved every 30 seconds while waiting. The plugin checks Steam after login. A manual pause requires **Resume**. **Stop** ends the job.
- **Check resumption.** Compare bot, App ID, confirmed steps and next achievement. Check the bell for interruption and resume notices, then verify the countdown decreases. The browser can close.
- **Unconfirmed write.** Check Steam, history and backup before retrying. Unknown values do not establish zero.
- **IPC disconnected or wrong version.** Check ASF logs, port, path, password and duplicate installs. Reload and sign in after updating. Direct links override the start page.
- **Languages and storage.** The dashboard supports German, English, Russian and French and translates known status messages. Steam content, technical diagnostics, ASF command replies and unknown server messages may keep their original language. Blocked storage limits preferences to the tab. Invalid date formats and page sizes revert to defaults.
- **Uninstall.** End jobs first if needed. Stop ASF and remove only the program folder from `plugins`. Back up data and configuration separately. Check existing data before starting a reinstallation.

## Feature reference

The [changelog](../CHANGELOG.md) lists changes by release.

### Personal preferences

Settings are saved immediately in this browser for the dashboard address. The start page applies to visits without a page specified. Direct links such as `#automation` take precedence.

- Choose Dashboard, Games, Automation, Bots or History as the start page. The library and settings share the tile/list preference.
- Set a 7- or 30-day default. The dashboard switch changes charts for this session.
- Adjust spacing, mountain artwork and motion. System reduced motion still applies.
- Combine date format, 12/24-hour clock and local time or UTC. Check the live preview.

Confirm Reset preferences to restore local defaults including language, theme and alerts. Read status, Steam data, queues and ASF settings remain intact.

### Notifications

The bell lists the selected bot’s last 50 automation events, newest first. The schedule records them even when the dashboard is closed. Confirmed unlocks and previously earned achievements are distinct. Older plans start with no notices.

Important only shows errors, interruptions and completed games. Mark all as read includes filtered items. The browser remembers read status per bot and account. Settings → Pop-up alerts offers All, Important only or Off. The bell remains available. Alerts appear on the next refresh while open. No external delivery or browser push permission is involved.

### Queueing multiple games

Each bot can run a sequence. Open a library game via **Automation → Add game** and review **Achievements → Legit Game Unlock**. Only explicit confirmation queues it. Each game needs approval in `SteamKitApps`, all states known and saved bitfields. Except for Portal 2, provide two to five complete public comparison profiles.

Reorder or remove waiting games without changing the current delay. After the last confirmed step the next plan is saved atomically and checked against Steam. Earned goals are skipped and the first outstanding step waits its own interval. Manual pause covers the series across restarts. A blocking error halts the remaining queue. Clear it before replanning. **Stop entire queue** ends the current job and removes all waiting games.

Before downgrading, back up the schedule directory and check support for queued games.

IPC previews include `BehindApp` and `Position`. With a running or paused plan, `start` appends the confirmed game. For the active app `status` returns `Waiting` with IDs, names, step counts and minimum delays in seconds. Target the active app with `earlier`, `later` or `remove`, passing only the waiting App ID and setting `Confirm=true`. Use `stopQueue` with empty arguments and `Confirm=true`. Use `stop` for single plans only.

### Backup and history filters

Filter by scope, type and the past 24 hours or 7, 30 or 90 days. Header totals cover all active entries, the match count reflects filters. Search for a backup ID to find related events. History search includes before and after values.

**Check backup** reads a registered backup, checks structure, version, account and index consistency and summarizes contents. It does not prove authenticity, restore data or query Steam. Compare two backups of identical scope. At 20 entries the next to expire is marked.

**Page as JSON** downloads visible history results in the browser. **Export entire history** saves all active events without filters in the ASF bot folder. Older `history-*.json` files stay separate there and are excluded from ZIP archives.

IPC queries `Backups` and `History` accept `q`, `app`, `days=0|1|7|30|90`, `scope=all|bot|game` and `filter=latest|oldest`. History also supports `filter=errors` and `kind=all|steam|local|linked|changes`. Backups also support `kind=all|manual|auto|steam-before|import` and individual inspection with `Backups?inspect=<ID>`.

### Dashboard and charts

View game count, known Steam hours, local favorites and backups. Open the five most played games directly. Bars are relative to the most played game.

Without a game the ring shows the library and the timeline counts retained local events including errors. Select a game for unlocked, locked and unknown counts. Daily bars use Steam dates of currently unlocked achievements, listing undated items separately. Reset achievements disappear from past unlock counts.

Switch locally between 7 and 30 UTC days including today. Touch, focus or hover a bar for its daily count. `Dashboard?app=620` returns Portal 2 aggregates. Without an App ID no individual achievement lists are requested.

### Details and rarity

In Achievements, **Details** shows global unlock rate, API ID, visibility, DLC, unlock time, status source and favorite flag. Search includes descriptions. Sorting by rate puts unknowns last.

Only the App ID is sent to [ISteamUserStats.GetGlobalAchievementPercentagesForApp](https://partner.steamgames.com/doc/webapi/ISteamUserStats#GetGlobalAchievementPercentagesForApp). Cache lifetime is one hour on success and one minute for empty or failed responses. Unknowns have a separate filter. The 1%, 10% and 50% thresholds only affect display. Rates do not affect automation.

Achievements IPC also accepts `rarity=all|ultra|rare|normal|common|missing`, `visibility=all|visible|hidden`, `scope=all|base|dlc` and `sort=rare|common`. Request `rarity=all` for all rates. These filters affect this view including **All matches**. Profiles store the primary filter and actual selection.

### Library views

Responsive tiles are the default. Click anywhere on a tile to open the game. List view preserves search, order and page. The browser remembers the view.

During resume the dashboard displays Steam verification, blocks duplicate resumes and refreshes local job status every two seconds. The first entry and countdown share the same remaining time. Expanded details and scroll position persist across steps on Automation.

### Automation controls

One active plan per bot. **Automation** shows seconds remaining based on the last poll, earliest finish and Steam-confirmed steps. Earned achievements are recognized at resume and the next step check. History dates refer to checks. Older versions retain only counts. Completion alerts appear for the selected bot while the dashboard is open.

**Pause** saves the remaining delay and persists across logins and restarts. **Resume** requires confirmation and a fresh Steam check. Stop ends the plan permanently. `pause` and `resume` take empty argument lists. Only `resume` requires `Confirm=true`.

## Build with PowerShell

Install the .NET 11 SDK. To prioritize a local SDK from the current directory run `$env:PATH = "$PWD\.sdk;$env:PATH"`.

```powershell
# Once in a fresh checkout
.\Get-ASF.ps1
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node Tests/languages.cjs
```

Get-ASF.ps1 verifies the official generic release’s SHA-256 checksum and extracts it into .host without overwriting an existing folder. No local template or ASF sources are required.

## Installation

1. Stop ASF and create `plugins/EXAAchievementManager` inside its directory.
2. From `Plugin/bin/Release/net11.0/` copy `EXAAchievementManager.dll` and the entire `www` folder there, or extract the release ZIP directly into `plugins/EXAAchievementManager/`.
3. Optionally merge the section below into `config/ASF.json`, preserving other settings.
4. Start ASF and look for `Exadious Achievement Manager` in the log. Event logging records each loaded bot by name.

```json
{
  "EXAAchievementManager": {
    "Enabled": true,
    "LogBotEvents": true
  }
}
```

Without this section detection is on and bot name logging off. Keys are case-sensitive. Unknown options or invalid values disable detection with a warning. Restart after changes.

## Architecture and limitations

Based on the [official template](https://github.com/JustArchiNET/ASF-PluginTemplate/tree/729432004d9a1c922a819e4006358bb9d664835c) and [ASF interfaces](https://github.com/JustArchiNET/ArchiSteamFarm/tree/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces). The library references the built host DLL instead of a source submodule. Building leaves running installations untouched. There is no automatic plugin updater.

IPlugin exposes Name, Version and OnLoaded. IASF.OnASFInit reads global settings. IBot.OnBotInit and OnBotDestroy manage instances in the thread-safe BotService. Each List() call refreshes names, SteamID64 and login state. Unknown IDs are null. Disabled bots can be loaded. Commands and IPC expose the list.

## Read commands

Commands target the addressed bot. Only Master and Owner receive replies. Omit the chat prefix in the ASF console. Example app 620 must be in the library for details.

| Chat command | Result |
| --- | --- |
| `!ach help` | Syntax |
| `!ach games 2` | Alphabetical list, page two |
| `!ach games time` | Minutes played, descending |
| `!ach search Portal 2` | Case-insensitive partial title |
| `!ach search Portal --page 2` | Second results page |
| `!ach search 620` | Exact App ID or partial title |
| `!ach game 620` | Game, playtime and possible DLC notice |
| `!ach list 620` | Progress and unlocked, locked and unknown achievements |
| `!ach stats 620` | Reported statistics with type and value |

Append a page number from 1 to games, list or stats for eight entries per page. DLC labels do not establish ownership. Progress uses returned definitions and omits percentages for unknown states. Steam dates appear in UTC. The model includes icon references for the web view.

## Data sources and limits

IBotCommand supplies bot and access level. `Bot.GetRequiredHandler<SteamUnifiedMessages>()` uses the active session. The bundled SteamKit2 Player service provides GetOwnedGames, GetGameAchievements, GetUserAchievements and GetUserStats. Protocol methods may change. No extra login or API key is needed.

In-memory cache per bot and SteamID lasts five minutes for games and one minute for details. One query per bot, four globally, can run at once. Commands wait up to 45 seconds. Sent requests may finish later.

The binary KeyValue schema identifies Int32, Float or average rate. Without a definition the raw hexadecimal value remains visible. Recognized achievement bitfields are excluded. This numeric channel returns no arbitrary strings. Missing values are never filled with zero on read.

xUnit uses local SteamKit response objects, a binary test schema and simulated sessions. The disabled-bot load test checks no live responses. With an online bot run `!ach games` then `!ach list` and `!ach stats` for a listed App ID.

## Local management

Master or Owner and a logged-in bot are required to identify the account. Replace sample App ID, API and stat ID with values from games, list and stats. Display names may differ from API IDs.

| Chat command | Action |
| --- | --- |
| `!ach favorite 620 on` | Favorite a game |
| `!ach favorite 620 WIN on` | Favorite an achievement |
| `!ach watch 620 1 on` | Watch stat 1 locally |
| `!ach time 620 WIN 2020-01-02T03:04:05Z` | Record a desired UTC time locally |
| `!ach local 620` | Show saved game metadata |
| `!ach favorites` and `!ach recent` | Favorites and recent App IDs |
| `!ach profile 620 save Plan hidden WIN` | Save a profile with filter and optional space-separated API IDs |
| `!ach profiles 620` | Show profiles and selections |
| `!ach profile 620 rename Plan Ziele` | Rename a profile |
| `!ach profile 620 delete Ziele confirm` | Delete a profile |

Substitute `off` for `on` or the UTC value to remove the entry. Names allow 1–48 ASCII letters, digits, hyphens and underscores. Filters are stored text and never run automatically. Notes and watch lists leave Steam unchanged.

### Backups and history

Keep 20 newest backups across games per bot and account. Creating a backup, including imports, automatic and pre-write backups, removes older excess entries. After upgrading, excess files remain until the next backup. Archive with `!ach archive` before upgrading if needed.

**Backups → Delete** permanently removes one backup after confirmation, disabling its restore and possibly undo. History, archives, exports, Steam saves and schedules remain.

| Chat command | Action |
| --- | --- |
| `!ach backup 620` | Save fresh game, achievement and statistics data with local fields |
| `!ach backup` | Save all local game metadata and bot history |
| `!ach backups` | List IDs, UTC times, scope and type |
| `!ach backup-delete ID confirm` | Delete one backup by ID |
| `!ach compare ID1 ID2` | Compare local fields and Steam snapshots with matching scope |
| `!ach export ID` | Export a single backup as JSON |
| `!ach import confirm` | Validate import.json and register a new backup |
| `!ach restore ID` | Preview changes |
| `!ach restore ID confirm` | Replace local data within the selected scope |
| `!ach undo` | Preview last local change and show confirmation command |
| `!ach history app=620 favorite --oldest` | Filter by app and text, oldest first |
| `!ach history --errors` | Show logged errors |
| `!ach history export` | Export complete active history as JSON |
| `!ach archive` | Create ZIP with current bot state, history and all referenced backups |

IDs use 32 hex characters without hyphens. Append `--page 2` to lists, history or comparisons. Local changes and restores automatically back up the previous state and append to existing history. Steam snapshots are for documentation and comparison, retaining types and raw 32-bit values. Failed Steam queries abort game backups.

### Storage and recovery

Under ASF’s working directory, `config/EXAAchievementManager/<SteamID64>/<SHA256-des-Botnamens>/` contains `state.json` with bot name, SteamID, local fields, backup index and history. Renaming a bot changes its storage path. Restrict access to these plaintext account files.

* Place a trusted exported JSON backup as `import.json` in the matching bot folder. Import and restore are separate. Version, bot, SteamID and game scope are checked. Files are unsigned.
* For full recovery stop ASF, save the old bot folder separately, extract a verified ZIP into the empty matching folder and restart. Exports and previous ZIPs are excluded.
* Operations run sequentially per account within one ASF process. Never share a data directory across processes. JSON replacement uses temporary files in the same folder. Interruption before index update may leave an unlisted backup.
* Limit 32 MiB per JSON including state and history. Manage exports and ZIPs separately. Monitor disk use and state.json size. Corruption or full storage can prevent error logging.

Steam is read-only by default. Optional SteamKit and publisher modes are described below.

## Commands and ASF IPC

* `!ach help games`, `!ach help local`, `!ach help backup` and `!ach version` display syntax or version.
* `!ach bots [Seite]` lists accessible bots. `!ach bot Demo` shows connection status. `!ach bot Demo games time` runs one command for Demo without changing the permanent selection. Match names exactly. Masters need Master or Owner access on other target bots. Owner has global access.
* `!ach info 620 WIN` matches an API ID or full localized name ignoring case.

### Enable IPC

Enable IPC in ASF.json and set a strong IPCPassword for production. See [ASF IPC](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) for bind addresses and authentication. The controller inherits ASF host rules. Without a password ASF allows loopback among other access. IPC grants administrative access across bots without separate Steam login or added roles.

Base `/Api/EXAAchievementManager`. Send header `Authentication` when a password is configured. Responses include `Success`, `Message` and on success `Result`. SteamID64 is a string or null. OpenAPI is at `/swagger/ASF/swagger.json`. Encode each bot name as one URL segment.

| Relative GET path | Contents |
| --- | --- |
| `/Settings` | Version and capabilities without secrets |
| `/Bots` | Name, SteamId64 and online status |
| `/Bots/{bot}/Dashboard` | Local games, favorites, backup status and recent actions |
| `/Bots/{bot}/Games?q=Portal&sort=time` | Search and sort by name or time |
| `/Bots/{bot}/Games/{app}` | Game details |
| `/Bots/{bot}/Games/{app}/{area}` | Achievements, Statistics, Local, Times or Profiles |
| `/Bots/{bot}/History?app=620&q=favorite` | Local history |
| `/Bots/{bot}/Backups?app=620` | Backup overview |

Bot lists use `page=1&size=25`, maximum 100 items. Responses contain Page, Size, Total and Items. Achievements adds Unlocked and Unknown totals with the page in Results. Combine q with filter. Times contains only local notes. Achievements provides Steam dates. Options — Achievements filter=all, hidden, visible, unlocked, locked, unknown, favorites. Achievements sort=default, name, time, api. Games sort=favorites. History filter=latest, oldest, errors.

### Local actions

`POST /Api/EXAAchievementManager/Bots/{bot}/Operations/{actionName}` requires JSON and `X-ASFAM-Request: 1` to identify an intentional request. ASF handles authentication. Example favorite action for App ID 620 using the selected bot’s SteamID64 from /Bots.

```json
{"SteamId64":"76561198000000000","Arguments":["620","on"],"Confirm":false}
```

Arguments contains command arguments without prefix or action name. The result is in Result.Message. Arbitrary ASF commands are blocked. The allowed operations are — watch, time, profile, backup, backup-delete, archive, compare, export, history-export, import, restore, undo.

* restore with ID and Confirm=false previews changes. Use the same ID with Confirm=true to restore local fields.
* undo with no arguments previews and returns an ID. Confirm with only that ID and Confirm=true.
* import with no arguments and profile with AppID, delete and profile name require Confirm=true. Do not append confirm to Arguments.
* HTTP 400 invalid input, 401/403 authentication depending on ASF, 404 unknown bot, 409 offline, 504 timeout. Account ID changes block execution.

### Windows IPC integration test

After the Release build run `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe` with PowerShell 7.3+ or omit the parameter for a global SDK. The verified ASF-generic.zip supplies an isolated host in Tests/bin with two disabled bots, a random password and dynamic loopback port. Tests cover authentication, errors, routing and OpenAPI. Logs and host files remain in the ignored folder. xUnit simulates successful Steam reads.

## Web interface

After restart with IPC enabled, open [Exadious Achievement Manager](http://localhost:1242/EXAAchievementManager/) and adjust port or PathBase as needed. IWebInterface serves www without a separate server. API base /Api/EXAAchievementManager. On mobile use the top-left menu.

1. Enter the IPC password if prompted. It stays in tab memory until reload. Static assets are public, ASF protects data and operations. Use secured HTTPS remotely.
2. Pick an online account in Bots and an app in Games. The header title returns to the library. Changing accounts resets game and selection.
3. The dashboard shows local activity and selected game progress without extrapolating across Steam. Search, filter, sort and select achievements across pages. “All matches” fetches batches of 100. Profiles store filters and API IDs. Limits are 5,000 IDs and 64 KiB per IPC request.
4. Read and watch stats locally. Time management separates Steam dates and UTC notes. Profiles, history and backups use the ASF bot folder. Import reads import.json there. Export and archive report server filenames without automatic download.
5. Settings store theme, date format, time zone and page size in localStorage. Valid Steam icons load from cdn.cloudflare.steamstatic.com without referrer, otherwise a local icon appears.

### Browser test

Optional Windows test requires Node.js, Edge and playwright-core 1.56.1. From the project root run `npm install --prefix Tests --no-save --package-lock=false playwright-core@1.56.1` then `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser`. Login and offline views use isolated ASF. Online views intercept browser IPC with fixtures. Screenshots go to Tests/bin. Production accounts stay untouched.

## SteamKit mode without a publisher key (experimental)

[Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Client.cs) uses the signed-in desktop Steam client in the context of a game. Its [wrapper](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Wrappers/SteamUserStats013.cs) calls native functions. The [manager](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) applies SetAchievement, ClearAchievement or SetStatValue individually and saves with StoreStats. ResetAllStats is separate.

ASF lacks this desktop game context. Via [IBotSteamClient](https://github.com/JustArchiNET/ArchiSteamFarm/blob/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces/IBotSteamClient.cs) the plugin registers a SteamKit2 handler in the existing bot session. It uses the bundled library’s [protocol messages](https://github.com/SteamTracking/Protobufs/blob/master/steam/steammessages_clientserver_userstats.proto) ClientStoreUserStats2 and ClientStoreUserStatsResponse. Valve does not guarantee this write API for arbitrary games or acceptance of ASF requests. Rejected or unconfirmed requests are never retried automatically.

### Activation

Disabled by default. Extend the existing section in config/ASF.json. AppID 620 is an example, with no guarantee of support. The list applies to all loaded bots. Use only your own accounts and games that permit these changes.

```json
{
  "EXAAchievementManager": {
    "Enabled": true,
    "SteamKitApps": [620]
  }
}
```

Restart ASF. A missing or empty list disables this mode. Active IPC requires IPCPassword. Allowed achievements can be changed over HTTP without extra transport setup. Statistics require HTTPS or loopback. SteamKit takes priority over overlapping publisher settings. Errors never trigger an automatic switch.

1. As ASF Owner, check the schema with `!ach bot Demo support 620`. Results identify candidates only. Steam write access remains unconfirmed. `!ach bot Demo list 620` and `!ach bot Demo stats 620` show the identifiers.
2. Request a preview with `!ach bot Demo unlock 620 WIN`, `!ach bot Demo reset 620 WIN` or `!ach bot Demo setstat 620 3 14 4 1.25`. Values are examples. For statistics, follow the AppID with StatID/value pairs. Use a decimal point for floats. Reset affects only named achievements. No global reset is available.
3. Only `!ach bot Demo confirm <Code>` submits the request. The code lasts two minutes in the same channel. The Achievements and Statistics pages also offer preview and confirmation. Check current status before confirming. Reset can erase the original Steam timestamp.
4. On error check history and Steam. A timeout leaves the outcome unknown. Partial rejection may still change some fields.

### Checks and limits

* Sender and target both use the current bot session’s SteamID. No second login, desktop client or publisher key is needed.
* Requires binary schema, CRC and current raw value. Protected, server-controlled or unmapped fields, grouped achievements and average rates are excluded. For Int32 and finite Float values, existing bounds, maxchange and incrementonly are checked. Steam decides.
* Only affected StatIDs are submitted. Only selected achievement bits change in the current value. Other bits are preserved. A statistics version change invalidates the preview.
* A JSON backup precedes submission. Checks cover AppID, TargetJobID, EResult, stale data and rejected fields. The bot reads the target state again. Success requires a matching response and verified target value. Local undo leaves Steam unchanged.
* Tested with synthetic statistics and disabled bots. Run `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser -SteamKit` for isolation. The browser simulates signed-in accounts. No actual Steam writes occurred in this test.

## Separate Steamworks publisher mode

**Regular ASF bots remain read-only.** ASF 7.0.0.12 supplies the Player service used for reads. Internal SteamKit messages grant no documented right to change third-party games. Valve’s [in-game ISteamUserStats](https://partner.steamgames.com/doc/api/ISteamUserStats) requires the game context. The server-side [SetUserStatsForGame Web API](https://partner.steamgames.com/doc/webapi/ISteamUserStats#SetUserStatsForGame) is reserved for the app publisher. A personal Steam Web API key is insufficient.

### Publisher requirements

Use only on a secured publisher-operated server. Never distribute the key to players or enter it in ASF.json, plugin files, browsers or chats. Allow only trusted plugins and admins. Secure all ASF IPC including the native Owner route /Api/Command. Use TLS and access restrictions remotely. Steam POST requires Authentication and X-ASFAM-Request headers. setstat also requires HTTPS or loopback. Active IPC without IPCPassword disables the publisher adapter.

Configure the server process environment and restart ASF. Without configuration the adapter stays off.

* `ASFAM_PUBLISHER_KEY_<AppID>` holds the app’s authorized publisher key from server secret storage. Valve receives it via [x-webapi-key](https://partner.steamgames.com/doc/webapi_overview/auth).
* `ASFAM_PUBLISHER_POLICY` holds a JSON array with exactly one entry per AppID, bot name and SteamID64 combination. Achievements and Statistics list allowed game API names. No wildcards. Local approval cannot grant Steam rights.
* Sample structure with fictional data and one statistic

```json
[{"App":123456,"Bot":"QA","SteamId64":"76561198000000000","Achievements":[],"Statistics":["score"]}]
```

A nonempty achievement list also requires two distinct publisher-verified uint32 values `UnlockValue` and `ResetValue` for this app. Valve specifies uint32 without a universal unlock/reset mapping. The plugin assumes none. Leave the list empty unless verified. Statistics accept nonnegative Int32 targets up to 2147483647 only. No Float, average rates, unknown types, arbitrary timestamps or global statistics reset. Respect [game rules and server-controlled fields](https://partner.steamgames.com/doc/features/achievements).

### Commands and web interface

Steam commands require ASF Owner. See `!ach help steam` for syntax. IDs and names below are examples.

| Command | Effect |
| --- | --- |
| `!ach support 123456` | Check local permissions without a Valve write test |
| `!ach unlock 123456 WIN FIRST` | Prepare unlocks |
| `!ach reset 123456 WIN` | Preview reset of one achievement |
| `!ach setstat 123456 3 14 4 25` | Prepare two StatID/value pairs |
| `!ach bot QA confirm <Code>` | Confirm this bot’s preview once |

Select achievements in the browser or enter statistics on the current page. Limit per operation is 100 achievements or 50 statistics. Every entry must qualify. Already reached targets invalidate the selection.

Under `/Api/EXAAchievementManager/Bots/{bot}/Games/{app}` use `GET Permissions` and `POST Steam/{operation}`. unlock, reset and setstat receive SteamId64 and Arguments, a string array in command format without AppID. Responses contain Message and Ticket. For confirm, Arguments must contain only that ticket and Confirm must be true.

Only the latest preview per bot lasts two minutes, bound to bot, account, channel and app. Before writing, fresh data is compared with the preview and backed up with a pending history entry. The bot then rereads without cache. Missing or late confirmation remains an error. Partial changes are possible. Check actual status first on failure. No automatic retries or Steam undo. Undo and Restore affect local data only.

Tests use simulated responses and a local HTTP adapter. The live publisher API was never tested with keys or production accounts. Run the IPC test without active publisher permissions.

## Minimal query and optional zero initialization

When both standard Portal 2 responses match and are empty, ClientGetUserStats follows [CatPoweredPlugins](https://github.com/CatPoweredPlugins/ASFAchievementManager/blob/main/ASFAchievementManager/AchievementHandler.cs) with game and Steam IDs only, omitting CRC and schema version. Verified raw values with matching CRC and identical schema take precedence. Statistics diagnostics list the minimal query separately.

This optional setting in the existing ASF.json section defaults to off. Enabling it affects all authorized bots on the instance. Disabled example

```json
{
  "EXAAchievementManager": {
    "SteamKitApps": [620],
    "AssumeZeroForPortalWake": false
  }
}
```

The Weckruf exception for field 0, bit 1 requires `true`, 0/51, matching empty standard responses, an empty minimal query and empty CRC checks. Only bit 0 may be unmapped. Protection and schema checks remain active. **A set bit 0 could be lost.** Backups cannot recover an unknown raw value. Preview and confirmation check independently.

ASF Owner commands require no web proxy. HTTP sends passwords and commands in clear text. `!ach bot Demo support 620` checks support and `!ach bot Demo unlock 620 ACH.SURVIVE_CONTAINER_RIDE` prepares a preview. Only separate confirmation sends data to Steam.

## CRC cross-check and HTTPS behind NGINX Proxy Manager

After two matching empty Portal 2 responses, Statistics repeats both reads once with local statistics CRC 0xFFFFFFFF to test experimentally for cached replies. The protocol does not guarantee a full fetch. Diagnostics show bit 0 only if both checks explicitly return the field ID and value, schemas match and version checks pass. These replies stay separate from permissions, backups and writes.

### Set up HTTPS

1. Use internal DNS with a matching trusted certificate. Restrict the proxy host to intended LAN or VPN clients. Keep ASF management and the NPM admin port private.
2. Forward NPM to ASF. On a dedicated Docker network use the ASF service name and internal HTTP port 1242. Keep the backend on a protected network. Enable Websockets, select the certificate, enable Force SSL and keep the IPC password.
3. The [ASF IPC guide](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) covers Kestrel.KnownNetworks in IPC.config. Verify network mapping first. Add only the dedicated proxy’s actual fixed source IP as /32 or /128. Never trust a shared NAT address or an entire Docker or LAN subnet.
4. NGINX must set Host, X-Forwarded-For and X-Forwarded-Proto correctly. At TLS termination derive the scheme from the actual connection, ignoring client protocol claims. For custom NGINX check effective proxy location directives.
5. Open Settings over HTTPS at /EXAAchievementManager/. “ASF detects HTTPS” confirms server recognition. For HTTPS only, block direct HTTP on the network or proxy. Protect ASF commands and other IPC endpoints with additional network rules.

### Portal 2 and bit 0

In the inspected schema, field 0 maps bits 1–31 to achievements. Bit 0 has no mapping, meaning or value specified. The Weckruf preview shows both possible outcomes separately. Without a raw value, this mask is blocked by default. A missing or duplicate statistic ID blocks writing. With an explicit raw value, bit operations preserve adjacent bits.

### Experimental first unlock

For an empty Portal 2 record, only Weckruf qualifies with SteamKit approval. Two empty responses with identical schema bytes and explicit CRC 0, exactly 0/51, unique names and all 32 target bits mapped are required. Only the AssumeZeroForPortalWake exception above allows bit 0 to be missing. Protection, progress rules or different defaults in the block prevent unlocking. The initial value is inferred. Steam acceptance was not verified live.

1. As ASF Owner use `!ach bot Demo support 620` to check requirements without writing. Achievements also shows the result. The simulation remains separate.
2. Use `!ach bot Demo unlock 620 ACH.SURVIVE_CONTAINER_RIDE` for a read-only bot session preview. The web preview requires separate confirmation over the same transport.
3. Only for a real change, use the displayed confirmation command in the same channel within two minutes. ASF rereads and verifies the schema hash. Only after verification and local backup does it send one block. The backup cannot automatically undo Steam changes.
4. Without confirmation check state again before retrying. Total progress alone cannot prove success.

### Read-only Weckruf preview

Portal 2 → Achievements shows “Read-only preview · Weckruf” when both statistics replies match and are empty and Steam explicitly reports zero unlocks with a matching total. The existing IPC read endpoint adds `Preview`. Complete unique mapping of all achievement names reveals field number, bit position and masks. Otherwise only progress appears.

The simulation lacks a complete raw target. Unmapped bits remain unknown. It cannot be confirmed and creates neither a write request nor a backup entry.

## Local initial value preview

A read-only preview requires two successful queries, byte-identical binary schemas, both statistics CRCs explicitly zero and no statistics entries or achievement blocks. These plugin safeguards cannot prove a fresh save.

Int32, Float and AvgRate use the [Steamworks default for new players](https://partner.steamgames.com/doc/features/achievements) or zero if unspecified. Invalid entries and unknown types stay unresolved. For AvgRate only the displayed number is considered. No time or weighting data is reconstructed.

Dashboard and statistics command identify the source. IPC provides `InitialValue` and `InitialSource` (Schema or ImplicitZero). `Value` and `Raw` stay empty without account values. Initial values never enter backups or Steam writes and generate no achievement bitfields.

## SteamKit2 diagnostics and permission checks

Expand SteamKit2 diagnostics in Statistics. IPC `Diagnostics` shows responses before merging, including schema size, statistics CRC, field and explicit zero counts and up to 256 IDs with hexadecimal raw values per response. “Missing” indicates an absent Protobuf value field. Complete data skips the second query. Diagnostics belong to the cached statistics report and contain personal game progress. Keep them private.

[SAM](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) uses the local Steam schema and queries the Steam client by name. ASF reads data transmitted in the bot session. An empty report proves neither a specific save state nor write permission.

SteamKit permissions use supplemental values only for the same app, successful response, identical binary schema, matching explicit statistics CRC and consistent values. Totals or defaults alone grant nothing. The UI distinguishes missing configuration from insecure transport. Installation alone enables no writes.

### Incomplete statistics responses

Missing statistic IDs trigger ClientGetUserStats even if the first response includes achievement bitfields or numbers. Missing values are filled per ID. Explicit zeros are preserved.

Portal 2’s 118 schema fields describe possible statistics. Steam returns varying counts per account. Dashboard and command show “No account value” and the [Steamworks initial value](https://partner.steamgames.com/doc/features/achievements) when known. These fields stay read-only and are never backed up as account values.

### Game images and missing user data

In the library and recent apps, the browser loads Steam header art by AppID, then tries the second Steam CDN, the game icon if its hash exists, and finally initials or AppID. Requests to shared.akamai.steamstatic.com and cdn.cloudflare.steamstatic.com omit referrer and IPC password. Blocking CDNs may change the display.

Reads require no SteamKitApps. GetGameAchievements definitions are matched with GetUserAchievements first. Gaps trigger game schema mapping from achievement API names to statistic bits. If GetUserStats lacks raw values or schema, SteamKit2 ClientGetUserStats also reads. Only matching replies for the same session and app are used.

GetAchievementsProgress can resolve remaining states only with an exact total and unambiguous result, such as 0 confirmed unlocks for 51 definitions and 51 reported achievements. Ambiguous states stay unknown. The UI flags inferred states. Progress alone gives no unlock dates or write confirmation.

An empty Statistics page distinguishes achievement-only schemas, fields without player values and missing data. No statistics are invented. After installing DLL and www restart ASF and reload the page. With a signed-in bot open AppIDs 620 and 108710 and check state sources and statistics notices. Release tests used synthetic accounts and real Steam CDNs for images.

## Remaining time and reconnection

During waits the plugin saves remaining time in the existing schedule every 30 seconds. Normal pauses save the current remainder. Abrupt interruptions use the last successful save. Offline time does not count. Even less than two minutes is preserved. Older schedules remain readable but lack periodic checkpoints before upgrade. Save errors pause the job. ASF or its scheduler handles bot login.

Temporary read errors trigger retries after 5, 10 and 20 seconds. A persistent marker precedes dispatch. Unclear writes or interruption after marking trigger a Steam recheck. If still locked or unclear, the job halts without automatic resubmission. Targets unlocked elsewhere are skipped at next sync. Newly locked targets outside confirmation require replanning.

Dashboard checks IPC every 15 seconds. Outage delays grow from 2 to 30 seconds maximum. Changes never retry automatically. Expired login requires the IPC password. A plugin version mismatch shows a reload button. Fully reload on first upgrade from an older UI.

Active history splits above 2,000 entries or at 4 MiB with over 100 entries. Older entries reside in history-*.json in the NAS account folder. Dashboard history, exports and new backups use active history. Back up archives separately. They are never automatically deleted. Pending file deletions retry on next save. Dashboard shows their count and legacy backups beyond 20.

## Search, language and appearance

Games updates results 180 milliseconds after the last input. Enter and Search remain available. The header uses the selected game’s Steam image with the same fallback as the library.

Settings offers German, English, Russian and French and 14 palettes with previews. Choices are stored per dashboard address in the browser. Date format and time zone remain independent. Steam content and server messages retain their original language.

On upgrade copy the entire www directory including languages.js and themes.css and fully reload open dashboard tabs.

## Queue

On Dashboard and Achievements, expand the queue to see all pending steps of the confirmed job in order. The first row highlights the next achievement. Earliest times shift with delayed confirmations. While paused, rows show delays from resumption. The display refreshes every 15 seconds using only the local schedule. Confirmed steps disappear but the progress counter remains.

### Automatic resumption

Confirmed schedules are saved per bot under `config/EXAAchievementManager/automatic/`. Mount persistently inside the container and protect against unauthorized writes. Replan and confirm a legacy 0.19.0 job once.

Scheduler stops or disconnections pause the job. Only after the same bot logs back in with the same SteamID does the plugin check states and permissions and skip newly unlocked achievements. Missing bitfields, unknown states or newly locked achievements outside the remaining plan halt execution. The scheduler starts the bot.

Offline time does not reduce the saved remainder. No catch-up bursts. Dashboard and Achievements show pause reason, progress and next time. “Stop automation” ends the job permanently even offline. After save errors check stored state before restarting.

### Automatic schedule

Achievements → Legit Game Unlock → Review automatic schedule lists all locked achievements with earliest times. Leave input blank for Portal 2 or use two to five other public SteamID64 profiles with complete timestamps. Manual selection does not restrict scheduling. Preview expires in five minutes. Only “Start automation” authorizes all listed changes. Jobs continue with the browser closed. Achievements shows status and “Stop automation”. An already sent step may finish.

Order follows comparison ranks. For each achievement per profile, clamp the gap from the previous timestamp to 2–45 minutes. First rank gets 2 minutes. Use the median of these bounded gaps. Add an hour before cumulative gaps exceed two hours. Estimates include possible breaks and do not measure playtime. Skip unlocked steps. Waiting starts after previous confirmation. No game is launched or timestamps changed.

SteamKit only, with existing bitfields and full permissions. One active or paused job per bot maximum. On check or write failure inspect Steam and history before replanning. Each step uses the existing preview, backup and Steam verification. Use HTTP only on trusted networks.

IPC uses POST Bots/{bot}/Games/{app}/Automatic/{actionName} with Authentication, X-ASFAM-Request 1 and LocalOperation. preview takes profile IDs in Arguments. start requires the single-use ticket in Arguments and Confirm=true. status and stop take empty Arguments. For queue changes use the current job’s AppID in the path.

| Action | Arguments | Confirm |
| --- | --- | --- |
| preview | List of comparison profiles | false |
| start | Single-use preview ticket | true |
| status, pause, stop | Empty list | false |
| resume, stopQueue | Empty list | true |
| earlier, later, remove | Queued game’s AppID as a string | true |

`stopQueue` also stops queued games. For status only on app 620, send to `/Api/EXAAchievementManager/Bots/{bot}/Games/620/Automatic/status` and substitute the account ID string from `Bots`.

```json
{"SteamId64":"<SteamID64>","Arguments":[],"Confirm":false}
```

Schedule controller limit is 2048 bytes per request. Reload bots after switching accounts. `Notices` in the bot response provides available notifications with `Id`, `Utc`, `App`, `Kind` and optional `Detail`. Older schedules may omit this field.

## Portal 2 and Legit Game Unlock

In ASF.json’s existing `EXAAchievementManager` section add `"AssumeZeroForPortalMissingBlocks": true` if needed. Default is false. Include app 620 in SteamKitApps. After restart the missing block is allowed only with matching raw data for field 0, correct mapping of 31 and 20 entries, unprotected targets and matching progress. AssumeZeroForPortalWake remains independent.

No zeros are written at startup. Single or multiple previews show target masks. Only confirmed unlocks submit affected fields. Zero is assumed for missing fields. Unknown bits could be lost beyond backup recovery. Real values restore normal checks. Strict Steam verification no longer overwrites the display cache.

Open Legit Game Unlock under Achievements. Leave blank for bundled Portal 2 comparisons. Alternatively supply two to five other public SteamID64 profiles for any game. Read-only IPC route `POST Bots/{bot}/Games/{app}/Order` expects a JSON string array and X-ASFAM-Request 1. It retrieves profiles via SteamKit2. Complete timestamps and matching IDs are required. Hidden profiles, incomplete lists or all-identical timestamps yield no recommendation.

Sort by mean rank, then maximum rank and API ID. Simultaneous unlocks share a rank. Recommendations cannot guarantee story or co-op prerequisites. The next locked achievement gets a separate preview. Unknown states or missing permissions halt the process. Display order again after confirmation. Individual actions remain available. No backdating.

Two public Portal 2 profiles were identified via [completionist.me](https://completionist.me/steam/app/620). Bundled data includes ranks, achievement IDs and anonymized time gaps.

## Achievement selection over HTTP

In Achievements select up to 100 eligible entries with the same status, choose “Unlock selection” or “Reset selection” and review the preview. Only “Apply now” confirms. Previews last two minutes. Per-game permissions and Steam raw data checks still apply.

HTTP is enabled by default for these actions on all reachable ASF IPC addresses. The plugin adds no network filtering. IPC passwords and commands can be intercepted and altered. Restrict access to trusted devices and never expose HTTP publicly. HTTPS remains supported.

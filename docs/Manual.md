# Exadious Achievement Manager · Manual

**English** · [Deutsch](Handbuch.md) · [Русский](Manual.ru.md) · [Français](Manual.fr.md)

[README](../README.md) · [Changelog](../CHANGELOG.md) · [ZIP 1.0.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip)

## Quick start

1. Download the plugin ZIP for ASF 7.0.0.12 (.NET 11). The source archives do not include a built DLL.

2. Stop ASF. Back up the existing plugin and data outside the plugin search path. Extract the ZIP so the DLL and the web folder sit side by side. Keep only one version installed.

```text
plugins/ASFAchievementManager/ASFAchievementManager.dll
plugins/ASFAchievementManager/www/
config/ASFAchievementManager/
```

3. Enable IPC, set a password, start ASF and verify the log or run `!ach version`. Open the dashboard using your ASF host and published port. Select an online bot and search by title or App ID.

[ASF IPC](http://localhost:1242/ASFAchievementManager/) · `!ach version` · `Exadious Achievement Manager 1.0.0.0 loaded`

Upgrading from 0.32.0 needs no migration. Only the display name changed. Clients comparing `Settings.Name` should expect **Exadious Achievement Manager**. To roll back, stop ASF and restore the old program files. Check current Steam progress before restoring any old schedule. Previously approved jobs can resume when a bot signs in.

## Configuration

Merge this section into the existing global configuration. The defaults allow Steam reads. Leave the app list empty and omit the publisher policy for read-only access. Unknown properties, invalid types, zero or duplicate IDs disable the plugin.

`config/ASF.json`

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "LogBotEvents": false,
    "SteamKitApps": [],
    "AssumeZeroForPortalWake": false,
    "AssumeZeroForPortalMissingBlocks": false
  }
}
```

`Enabled` toggles the plugin. `LogBotEvents` logs bot registration. `SteamKitApps` lists approved positive App IDs. Both Portal 2 exceptions are off by default. Restart ASF after editing.

## Dashboard and library

**Bots** — Verify the account before any action. Without a selected game, the ring shows played, unplayed and unknown games. The chart counts local events including errors. Select a game to see unlocked, locked and unknown achievements. Bars count currently unlocked achievements by Steam timestamp over 7 or 30 UTC days. Undated entries appear separately.

**Games** — Live search updates after 180 ms. Switching between tiles and list keeps the search, sort and page. Artwork loads from Steam. A DLC label does not prove ownership.

**Achievements** — Search names and descriptions. Details include API ID, visibility, DLC, source, timestamp and global unlock rate. Thresholds of 1%, 10% and 50% are display filters only. Missing rates sort last. Global rates use the public Steam API with the App ID, cached for an hour or one minute on failure. Select all matches across filtered pages or save specific IDs in a profile.

**Statistics and time** — Inspect types and raw values. Watches and time notes are local. Steam unlock timestamps cannot be backdated. Profiles store a filter and selection without executing changes.

**Settings** — Choose the language, one of 14 themes, spacing, motion, mountain artwork, start page, library view, chart period, page size, date, clock and local time or UTC. Direct links override the start page. Reset affects this browser only and preserves read status and schedules. Blocked storage limits preferences to the current tab.

**Notifications** — The bell retains 50 events per bot and account even while the dashboard is closed. Important events include errors, interruptions and game completion. Marking all as read includes filtered items. Pop-ups work only while the dashboard is open. Steam content and technical messages may retain their original language.

## Automation

1. Select **Automation → Add game**, open an eligible SteamKit game and choose **Achievements → Legit Game Unlock**. The plan includes every remaining locked achievement, regardless of manual selections. Complete known states, stored bitfields and write permissions are required.

2. Leave the field blank for the bundled Portal 2 data or enter 2–5 other public SteamID64 profiles with 100% completion. Missing timestamps, hidden data, mismatched IDs or all timestamps equal prevent a recommendation.

3. Review the order and earliest times. The preview expires after five minutes. Confirm only if you intend to authorize the entire plan. If a job exists, the game joins its queue. Closing the browser does not pause it.

Ties share a rank. Order uses mean rank, then maximum rank and API ID. Story and co-op prerequisites are not guaranteed. The first rank gets two minutes. Other intervals use the median of profile gaps limited to 2–45 minutes. An extra hour is planned before exceeding two cumulative hours. These are estimates. The plugin does not launch a game.

**Pause and resume.** One plan per bot runs at a time. Remaining time is saved every 30 seconds. Offline time does not count. After a disconnect, scheduler stop or ASF restart, sign the same bot back in. Check the bell, next ID and decreasing countdown. A manual pause persists across restarts and requires confirmed resume. Steam is checked before resuming and already earned items are skipped.

Reorder or remove waiting games without changing the current delay. The next game is saved and rechecked before its own countdown. Stopping the entire queue cancels pending games permanently. An action already sent may finish. After a blocking error check Steam and history before clearing the remaining queue and replanning.

## Commands and local management

Use Master or Owner access and an online bot for account-specific operations. For another bot use `!ach bot Demo games` with appropriate rights on the target. Steam writes require Owner access in chat. Replace sample IDs, names and codes with actual values. The ASF console uses commands without the leading exclamation mark.

Use the exact bot name. Targeting a bot affects one command only. A Master needs rights on the target bot and the Owner has global access. SteamKit2 reads the library and details from the bot session. The in-memory cache lasts five minutes for games and one minute for details per bot and account. One request per bot and four overall can run at once. A command waits up to 45 seconds. A request already in flight can finish later.

```text
!ach help
!ach games 2
!ach games time
!ach search Portal 2
!ach search Portal --page 2
!ach search 620
!ach game 620
!ach list 620
!ach stats 620
```

```text
!ach bots
!ach info 620 WIN
!ach help games
!ach help local
!ach help backup
!ach help steam
```

Games, lists and statistics accept a final page number starting at 1, eight entries per page. Search ignores case. Use the API ID rather than a translated name for changes. Profile names accept 1–48 ASCII letters, digits, underscores or hyphens. Use `off` to remove a favorite, watch or time note.

```text
!ach favorite 620 on
!ach favorite 620 WIN on
!ach watch 620 1 on
!ach time 620 WIN 2020-01-02T03:04:05Z
!ach local 620
!ach favorites
!ach recent
!ach profile 620 save Plan hidden WIN
!ach profiles 620
!ach profile 620 rename Plan Ziele
!ach profile 620 delete Ziele confirm
```

## Backups and recovery

```text
!ach backup 620
!ach backup
!ach backups
!ach backup-delete ID confirm
!ach compare ID1 ID2
!ach export ID
!ach import confirm
!ach restore ID
!ach restore ID confirm
!ach undo
!ach history app=620 favorite --oldest
!ach history --errors
!ach history export
!ach archive
```

Use 32 hexadecimal characters without hyphens for backup IDs. Filter history by game, date, scope, type or errors. Inspect the backup before restoring and compare equal scopes. A page download contains only visible results. Export history for the entire active log.

The newest 20 backups per bot and account are retained across games. Local changes and restores create backups. Deleting a backup is permanent and may prevent undo. Restore and undo affect only local fields. Snapshots preserve Steam types and raw values for comparison, never for a Steam rollback.

```text
config/ASFAchievementManager/<SteamID64>/<SHA256(bot)>/state.json
config/ASFAchievementManager/automatic/
```

Keep these directories persistent and private. Bot names affect the path. Do not share one data directory across ASF processes. Put a trusted exported JSON in the matching bot folder as `import.json`. Import verifies version, account, bot and scope and registers a backup. Files are unsigned. Restore separately.

For full local recovery stop ASF, save the current folder separately, extract a verified archive into the empty matching bot folder and restart. Exports and previous ZIPs are excluded. Monitor disk space and the 32 MiB limit per JSON file. A full disk can also prevent error logging.

## SteamKit and Steam writes

**Experimental.** The handler uses the existing bot session without a desktop client or publisher key. Enable only approved games. With IPC enabled, set an IPC password. Restart ASF and check support before trying a change.

`ClientStoreUserStats2` is an internal protocol message. Valve does not guarantee acceptance for arbitrary games. First inspect `!ach bot Demo support 620`, then compare `!ach bot Demo list 620` and `!ach bot Demo stats 620`. A field listed as a candidate may still be rejected.

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "SteamKitApps": [620]
  }
}
```

Select at most 100 compatible achievements in the same state or enter up to 50 stat targets. Blank fields stay unchanged. Review the current and target values. Only confirm if you want to send the changes to Steam. A preview lasts two minutes and is bound to the bot, account, channel and game.

```text
!ach support 123456
!ach unlock 123456 WIN FIRST
!ach reset 123456 WIN
!ach setstat 123456 3 14 4 25
!ach bot QA confirm <Code>
```

The plugin checks the binary schema, CRC, version, raw values, limits, `maxchange` and `incrementonly`. It preserves unrelated bits and excludes protected, server-controlled, grouped or unmapped fields and average rates. Only Int32 and finite Float values are supported here. Steam decides whether to accept the request.

Before writing, fresh data must match the preview. The plugin saves a backup and pending history entry, then reads Steam again without cache. Partial changes are possible. If confirmation is missing, verify Steam and history before any new attempt. There is no automatic resend or Steam undo.

### Diagnostics and Portal 2

Open Statistics to compare `Player.GetUserStats` and `ClientGetUserStats`. Definitions do not establish player values. Portal 2 may show 118 definitions without stored data. Missing IDs trigger a second query. Empty responses can trigger a minimal query and CRC checks. Only consistent results with matching schemas and CRCs can supplement raw values.

Unknown is not zero. Local default estimates and aggregate progress do not prove a writable bitfield. The Wake Up Call simulation sends nothing. Both exceptions below require app 620 and are independent. Leave them disabled unless you understand the risk.

- `AssumeZeroForPortalWake` — At 0/51 with matching empty responses and checks, the first unlock targets field 0, bit 1. **Unassigned bit 0 could be lost. A backup cannot recover an unknown raw value.**

- `AssumeZeroForPortalMissingBlocks` — Requires matching raw field 0, the 31/20 mapping, unprotected targets and consistent progress.

### Publisher mode

Only for a trusted publisher server. Never distribute keys or put them in ASF.json, chat or the dashboard. Set the server environment and restart. Use one policy entry per app, bot and SteamID64 with explicit API names, no wildcards. The policy cannot grant Steam rights.

`ASFAM_PUBLISHER_POLICY`

```json
[{"App":123456,"Bot":"QA","SteamId64":"76561198000000000","Achievements":[],"Statistics":["score"]}]
```

Supply the authorized secret through `ASFAM_PUBLISHER_KEY_<AppID>`. Nonempty achievement lists require distinct publisher-verified uint32 values for `UnlockValue` and `ResetValue`. Otherwise keep the list empty. Stats accept integers from 0 to 2147483647. Publisher tests used simulated responses only.

## ASF IPC

The dashboard keeps the password in tab memory until reload. HTTP exposes credentials and commands. Restrict access to trusted devices. For HTTPS use a trusted certificate on the reverse proxy, forward Host and the original protocol, trust only the proxy in ASF and block direct external HTTP. Verify the detected transport in Settings. Web statistics writes require HTTPS or loopback.

IPC grants administrative access across bots, including `/Api/Command`. Protect the entire host. With NGINX Proxy Manager, forward `Host`, `X-Forwarded-For` and `X-Forwarded-Proto`. Encode bot names as one URL segment. Check `/swagger/ASF/swagger.json` and the [ASF IPC guide](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC).

```text
/Api/ASFAchievementManager
Authentication: <IPCPassword>
Content-Type: application/json
X-ASFAM-Request: 1
```

Use the ASF password in the Authentication header. The extra request header identifies deliberate POST requests and does not authenticate them. Read `Success`, `Message` and `Result`. Get the account ID as a string from Bots. Lists use Page, Size, Total and Items. Achievements wraps the page in Results alongside Unlocked and Unknown.

```text
GET /Settings
GET /Bots
GET /Bots/{bot}/Dashboard
GET /Bots/{bot}/Games?q=Portal&sort=time
GET /Bots/{bot}/Games/{app}
GET /Bots/{bot}/Games/{app}/{area}
GET /Bots/{bot}/History?app=620&q=favorite
GET /Bots/{bot}/Backups?app=620
GET /Bots/{bot}/Games/{app}/Permissions
{area} = Achievements | Statistics | Local | Times | Profiles
```

Combine search with filters. Maximum page size is 100. Use the following values exactly.

```text
page=1&size=25
Games: sort=name|time|favorites
Achievements: q, filter=all|hidden|visible|unlocked|locked|unknown|favorites
  sort=default|name|time|api|rare|common
  rarity=all|ultra|rare|normal|common|missing
  visibility=all|visible|hidden
  scope=all|base|dlc
History, Backups: q, app, days=0|1|7|30|90, scope=all|bot|game, filter=latest|oldest
History: filter=errors, kind=all|steam|local|linked|changes
Backups: kind=all|manual|auto|steam-before|import, inspect=<ID>
```

### POST

Use command arguments without the prefix, action or trailing confirm keyword. The example marks a game as a local favorite. Replace the sample account. Restore and undo require preview followed by the returned ID and confirmation. Confirm imports, profile deletion and backup deletion explicitly.

```text
POST /Bots/{bot}/Operations/favorite
```

```json
{"SteamId64":"76561198000000000","Arguments":["620","on"],"Confirm":false}
```

```text
POST /Bots/{bot}/Operations/{actionName}
  favorite, watch, time, profile, backup, backup-delete, archive,
  compare, export, history-export, import, restore, undo
POST /Bots/{bot}/Games/{app}/Steam/{operation}
  unlock, reset, setstat, confirm
POST /Bots/{bot}/Games/{app}/Order
POST /Bots/{bot}/Games/{app}/Automatic/{actionName}
```

For Steam changes omit the App ID from Arguments. Send the returned ticket as the only argument to confirm with Confirm=true. Order is read-only and takes a JSON array of profile ID strings. Automatic accepts up to 2048 bytes. Queue edits address the active app in the URL and the waiting app in Arguments.

| Automatic | Arguments | Confirm |
| --- | --- | --- |
| preview | `["<SteamID64>", "<SteamID64>"]` | false |
| start | `["<Ticket>"]` | true |
| status, pause, stop | `[]` | false |
| resume, stopQueue | `[]` | true |
| earlier, later, remove | `["<AppID>"]` | true |

The preview returns Position and BehindApp. Starting with an existing plan appends a game. Status includes Waiting. Use stop only for a single plan. For status, replace the placeholder with your SteamID64.

```json
{"SteamId64":"<SteamID64>","Arguments":[],"Confirm":false}
```

## Troubleshooting

- **400 / 401 / 403** — Check arguments, login, headers, permissions and transport. **404 / 409 / 504** — Check the bot name, session and timeout. Refresh Bots after switching accounts.

- The dashboard checks IPC every 15 seconds. If versions differ, reload and sign in again. Check for duplicate DLLs and a stale web folder. Transient automation reads retry after 5, 10 and 20 seconds. Never interpret a timeout as proof a write failed.

- To uninstall, end unwanted plans, stop ASF and remove only the plugin directory. Keep a separate copy of the configuration and data.

## Build and tests

Use PowerShell 7.3+, .NET 11 SDK and Node.js in a fresh checkout. The bootstrap script verifies the ASF archive and protects an existing .host directory. The optional Windows browser test uses Edge, two disabled test bots and simulated online data. Run without production publisher credentials.

```powershell
.\Get-ASF.ps1
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node Tests/languages.cjs
```

**Windows · Edge**

```powershell
npm install --prefix Tests --no-save --package-lock=false playwright-core@1.56.1
.\Tests\Test-Ipc.ps1 -Dotnet dotnet -Browser -SteamKit
```

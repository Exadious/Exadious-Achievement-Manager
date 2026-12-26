<div align="center">
  <img src="docs/brand/exadious-shield.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <hr width="85%">
  <p>Manage Steam achievements and stats for your ArchiSteamFarm bots.</p>
  <p>
    <img alt="v1.1.0" src="https://img.shields.io/badge/v-1.1.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip">1.1.0 · Download plugin (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0">Release notes</a></p>
  <p><a href="docs/Manual.md">Manual</a> · <a href="CHANGELOG.md">Changelog</a> · <a href="ROADMAP.md">Roadmap</a></p>
  <p><strong>English</strong> · <a href="README.de.md">Deutsch</a> · <a href="README.ru.md">Русский</a> · <a href="README.fr.md">Français</a></p>
</div>

<p align="center">
  <img src="docs/dashboard-en.png" width="960" alt="Dashboard preview with sample data, library breakdown and seven days of activity">
</p>

## About the project

Exadious Achievement Manager brings the Steam libraries of your ArchiSteamFarm bots into one web dashboard. Switch between bots to see which achievements each account still needs in a game like Portal 2. Once you confirm an automated schedule, ASF keeps working through the queue even after you close the browser.

## Features

<p align="left">
  <img width="367" src="docs/features/en/library.svg" alt="Library — Find games as you type and mark favorites." title="Library — Search as you type, switch between tiles and lists, and mark favorites.">&nbsp;&nbsp; <img width="367" src="docs/features/en/achievements.svg" alt="Achievements — Filter by rarity and preview unlocks or resets." title="Achievements — Filter by rarity, save selections as profiles, and preview unlocks or resets before confirming.">
</p>

<p align="left">
  <img width="367" src="docs/features/en/statistics.svg" alt="Statistics — Compare progress over 7 or 30 days." title="Statistics — Track values, edit supported fields and compare progress over 7 or 30 days.">&nbsp;&nbsp; <img width="367" src="docs/features/en/automation.svg" alt="Automation — Queue games and resume after ASF restarts." title="Automation — Queue multiple games, pause and resume, and pick up after ASF restarts.">
</p>

<p align="left">
  <img width="367" src="docs/features/en/history.svg" alt="History — Compare backups and export history as JSON." title="History — Review notifications, compare up to 20 backups per bot and account, and export history as JSON.">&nbsp;&nbsp; <img width="367" src="docs/features/en/appearance.svg" alt="Appearance — Choose from 14 themes and four languages." title="Appearance — Choose from 14 themes and four languages, and set your start page.">
</p>

## Quick start

Built for ArchiSteamFarm 7.0.0.12 (.NET 11). The dashboard uses ASF IPC.

> [Upgrade to EXAAchievementManager](docs/Manual.md#upgrade-to-exaachievementmanager)

1. Stop ASF and back up the plugin and config directory. [Build 1.1.0 from source](docs/Manual.md#build-with-powershell).
2. Move the old plugin out of the plugin search path. Never load both DLLs. Extract the new ZIP so these paths exist — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. Start ASF with IPC enabled. Open the **dashboard** (`/EXAAchievementManager/`) and select an online bot.

## Check your first game

Open **Games**, search for Portal 2 by name or AppID `620`, then open **Achievements**. To read the same list in ASF, replace `Demo` with your bot’s name.

```text
!ach bot Demo list 620
```

Steam access is read-only by default. If a value is missing, check the SteamKit2 diagnostics under **Statistics**. An unknown value may differ from zero.

> [!IMPORTANT]
> SteamKit writes are experimental and require explicit permission for each game. HTTP sends your IPC password in plain text. Restrict access to trusted devices. Web edits to statistics require HTTPS or loopback.

---

## Contributors

Exadious

<div align="center">

EXADIOUS

BUILDING TOOLS. CREATING EXPERIENCES.

Made with passion by Exadious.

</div>

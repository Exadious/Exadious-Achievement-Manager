<div align="center">
  <p><strong>English</strong> · <a href="README.de.md">Deutsch</a> · <a href="README.ru.md">Русский</a> · <a href="README.fr.md">Français</a></p>
  <img src="docs/brand/exadious.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <p>Manage Steam achievements and stats for your ArchiSteamFarm bots.</p>
  <p>
    <img alt="v1.0.0" src="https://img.shields.io/badge/v-1.0.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip">Download plugin (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0">Release notes</a></p>
</div>

![Dashboard preview with sample data, library breakdown and seven days of activity](docs/dashboard-en.png)

| Features | What you can do |
| --- | --- |
| **Library** | Search as you type, switch between tiles and lists, and mark favorites. |
| **Achievements** | Filter by rarity, save selections as profiles, and preview unlocks or resets before confirming. |
| **Statistics** | Track values, edit supported fields and compare progress over 7 or 30 days. |
| **Automation** | Queue multiple games, pause and resume, and pick up after ASF restarts. |
| **History** | Review notifications, compare up to 20 backups per bot and account, and export history as JSON. |
| **Appearance** | Choose from 14 themes and four languages, and set your start page. |

## Quick start

1. Download the plugin ZIP above. Stop ASF and back up your existing installation.
2. Extract the ZIP into `plugins/ASFAchievementManager/` with the DLL alongside `www/`.
3. Start ASF with IPC enabled. Open the **dashboard** (`/ASFAchievementManager/`) and select an online bot.

> [!IMPORTANT]
> SteamKit writes are experimental and require explicit permission for each game. HTTP sends your IPC password in plain text. Restrict access to trusted devices.

[Full guide (German)](docs/Handbuch.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md)

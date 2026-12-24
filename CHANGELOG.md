# Changelog · Exadious Achievement Manager

**English** · [Deutsch](CHANGELOG.de.md) · [Русский](CHANGELOG.ru.md) · [Français](CHANGELOG.fr.md)

[README](README.md) · [Manual](docs/Manual.md) · [GitHub Releases](https://github.com/Exadious/Exadious-Achievement-Manager/releases)

Earlier development builds may have no GitHub release.

## [1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0)

[Upgrade to EXAAchievementManager](docs/Manual.md#upgrade-to-exaachievementmanager)

`ASFAchievementManager` → `EXAAchievementManager`

Stop ASF and back up the plugin and the entire config directory. Remove the old plugin from the search path. Rename the old data folder under config and the ASF.json key to the new identifier. Legacy names are accepted individually. Duplicate folders or keys disable the plugin. Update bookmarks and IPC clients. Reverse the renames before rollback.

## [1.0.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0)

- The new name appears in ASF, IPC, the browser and the dashboard. The DLL, settings key, data directory and URLs remain unchanged.
- If browser storage is blocked, preferences work within the tab. Invalid date formats and page sizes revert to defaults.
- Added restart, connection and storage messages in four languages. Automated checks cover 391 entries.
- Documented setup, upgrades, rollback and troubleshooting.

## 0.32.0

Choose a start page, library view, chart period and clock per browser. Added compact spacing, reduced motion and an optional mountain background.

## 0.31.0

The bell shows the last 50 automation events with a priority filter and local read status.

## 0.30.0

Queue, reorder or remove games per bot. The next game starts after the previous one finishes.

## 0.29.0

Added backup checks, filters, linked history entries and JSON downloads.

## 0.28.0

Added library statistics, a progress ring and 7- or 30-day charts.

## 0.27.0

Added achievement details, global unlock rates and rarity, visibility and DLC filters.

## 0.26.0

Added responsive tiles and a saved list view. The queue retains its scroll position between steps.

## 0.25.0

Added an automation page with a countdown, manual pause and confirmed resume.

## 0.24.0

Save remaining time every 30 seconds, reconnect the dashboard and limit retries on read failures.

## 0.23.0

Allow manual deletion and retain 20 backups per bot and account.

## 0.22.0

Added live search, header artwork, four languages and 14 themes.

## 0.21.0

Show each queued achievement, delay and earliest unlock time.

## 0.20.0

Resume saved schedules after scheduler pauses or ASF restarts following a Steam check.

## 0.19.0

Added automatic schedules with previews and intervals derived from comparison profiles.

## 0.18.0

Legit Game Unlock ranks achievements using comparison profiles. Added optional initialization of additional missing Portal 2 bitfields.

## 0.17.1

Change selected achievements over HTTP after preview and confirmation. HTTP sends credentials in plain text.

## 0.16.0

Added an alternative stats query and configurable zero initialization for Portal 2.

## 0.15.0

Added CRC cross-checks and HTTPS detection behind a reverse proxy.

## 0.14.0

Adjusted safeguards for unassigned bit 0 in the Portal 2 schema.

## 0.13.0

Experimental first unlock of Wake Up Call through the ASF bot session.

## 0.12.0

Read-only preview for Wake Up Call.

## 0.11.0

Local preview of initial values for empty stats.

## 0.10.0

SteamKit2 diagnostics and write permission checks.

## 0.9.0

Additional query for incomplete stats responses.

## 0.8.0

Game artwork and clearer reporting of missing player data.

## 0.2.0

Read commands for library, search, achievements and stats.

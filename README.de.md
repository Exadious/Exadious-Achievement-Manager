<div align="center">
  <p><a href="README.md">English</a> · <strong>Deutsch</strong> · <a href="README.ru.md">Русский</a> · <a href="README.fr.md">Français</a></p>
  <img src="docs/brand/exadious.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <p>Verwalte Steam-Achievements und Statistiken deiner ArchiSteamFarm-Bots.</p>
  <p>
    <img alt="v1.0.0" src="https://img.shields.io/badge/v-1.0.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip">Plugin herunterladen (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0">Versionshinweise</a></p>
</div>

## Funktionen

- **Bibliothek durchsuchen.** Finde Spiele, filtere Achievements nach Seltenheit und verfolge deinen Fortschritt in Diagrammen.
- **Warteschlange planen.** Prüfe Änderungen vorab, plane mehrere Spiele und setze Aufträge nach einem ASF-Neustart fort.
- **Aktivitäten prüfen.** Lies Benachrichtigungen, vergleiche Backups und exportiere den Verlauf als JSON.

## Schnellstart

1. Lade die Plugin-ZIP oben herunter. Beende ASF und sichere deine bisherige Installation.
2. Entpacke die ZIP in `plugins/ASFAchievementManager/`. Die DLL und der Ordner `www/` liegen nebeneinander.
3. Starte ASF mit aktiviertem IPC. Öffne das **Dashboard** (`/ASFAchievementManager/`) und wähle einen Bot, der online ist.

> [!IMPORTANT]
> SteamKit-Schreibzugriffe sind experimentell und erfordern eine Freigabe je Spiel. HTTP überträgt dein IPC-Passwort im Klartext. Beschränke den Zugriff auf vertrauenswürdige Geräte.

[Handbuch](docs/Handbuch.md) · [Änderungsverlauf](CHANGELOG.md) · [Roadmap](ROADMAP.md)

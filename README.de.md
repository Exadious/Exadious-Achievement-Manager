<div align="center">
  <img src="docs/brand/exadious-shield.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <hr width="85%">
  <p>Verwalte Steam-Achievements und Statistiken deiner ArchiSteamFarm-Bots.</p>
  <p>
    <img alt="v1.1.0" src="https://img.shields.io/badge/v-1.1.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip">1.1.0 · Plugin herunterladen (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0">Versionshinweise</a></p>
  <p><a href="docs/Handbuch.md">Handbuch</a> · <a href="CHANGELOG.de.md">Änderungsverlauf</a> · <a href="ROADMAP.md">Roadmap</a></p>
  <p><a href="README.md">English</a> · <strong>Deutsch</strong> · <a href="README.ru.md">Русский</a> · <a href="README.fr.md">Français</a></p>
</div>

<p align="center">
  <img src="docs/dashboard-de.png" width="960" alt="Dashboard mit Beispieldaten, Verteilung der Spiele und Aktivitäten der letzten sieben Tage">
</p>

## Über das Projekt

Exadious Achievement Manager bündelt die Steam-Bibliotheken deiner ArchiSteamFarm-Bots in einem gemeinsamen Web-Dashboard. Wechsle zwischen den Bots, um zum Beispiel zu sehen, welche Achievements jedem Konto in Portal 2 noch fehlen. Sobald du einen automatischen Zeitplan bestätigst, arbeitet ASF die Warteschlange auch bei geschlossenem Browser weiter ab.

## Funktionen

<p align="left">
  <img width="367" src="docs/features/de/library.svg" alt="Bibliothek — Spiele live suchen und Favoriten markieren." title="Bibliothek — Spiele live suchen, zwischen Kacheln und Liste wechseln und Favoriten markieren.">&nbsp;&nbsp; <img width="367" src="docs/features/de/achievements.svg" alt="Achievements — Nach Seltenheit filtern und Änderungen vorab prüfen." title="Achievements — Nach Seltenheit filtern, Auswahlen als Profile speichern und Freischaltungen oder Rücksetzungen vorab prüfen.">
</p>

<p align="left">
  <img width="367" src="docs/features/de/statistics.svg" alt="Statistiken — Den Fortschritt über 7 oder 30 Tage vergleichen." title="Statistiken — Werte beobachten, unterstützte Felder ändern und Fortschritt über 7 oder 30 Tage vergleichen.">&nbsp;&nbsp; <img width="367" src="docs/features/de/automation.svg" alt="Automatisierung — Spiele einreihen und nach ASF-Neustarts fortfahren." title="Automatisierung — Mehrere Spiele einreihen, pausieren und nach einem ASF-Neustart automatisch fortfahren.">
</p>

<p align="left">
  <img width="367" src="docs/features/de/history.svg" alt="Verlauf — Backups vergleichen und den Verlauf als JSON exportieren." title="Verlauf — Meldungen lesen, bis zu 20 Backups je Bot und Konto vergleichen und den Verlauf als JSON exportieren.">&nbsp;&nbsp; <img width="367" src="docs/features/de/appearance.svg" alt="Darstellung — Aus 14 Themes und vier Sprachen wählen." title="Darstellung — Aus 14 Themes und vier Sprachen wählen und die Startseite festlegen.">
</p>

## Schnellstart

Entwickelt für ArchiSteamFarm 7.0.0.12 (.NET 11). Das Dashboard nutzt ASF-IPC.

> [Umstellung auf EXAAchievementManager](docs/Handbuch.md#umstellung-auf-exaachievementmanager)

1. Beende ASF und sichere das Plugin und den config-Ordner. [1.1.0 aus dem Quellcode bauen](docs/Handbuch.md#build-mit-powershell).
2. Verschiebe das alte Plugin aus dem Suchpfad. Lade nie beide DLLs. Entpacke die neue ZIP so, dass diese Pfade entstehen — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. Starte ASF mit aktiviertem IPC. Öffne das **Dashboard** (`/EXAAchievementManager/`) und wähle einen Bot, der online ist.

## Erstes Spiel prüfen

Suche unter **Spiele** nach Portal 2 oder der AppID `620` und öffne **Achievements**. Mit diesem ASF-Befehl liest du dieselbe Liste aus. Ersetze `Demo` durch deinen Botnamen.

```text
!ach bot Demo list 620
```

Standardmäßig liest das Plugin Steam-Daten nur aus. Fehlt ein Wert, öffne die SteamKit2-Diagnose unter **Statistiken**. Ein unbekannter Wert kann von null abweichen.

> [!IMPORTANT]
> SteamKit-Schreibzugriffe sind experimentell und erfordern eine Freigabe je Spiel. HTTP überträgt dein IPC-Passwort im Klartext. Beschränke den Zugriff auf vertrauenswürdige Geräte. Statistikänderungen im Browser erfordern HTTPS oder Loopback.

---

## Mitwirkende

Exadious

<div align="center">

EXADIOUS

BUILDING TOOLS. CREATING EXPERIENCES.

Made with passion by Exadious.

</div>

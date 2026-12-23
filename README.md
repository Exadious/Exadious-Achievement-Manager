<div align="center">
  <img src="docs/brand/exadious.png" width="172" alt="Exadious – rotes Schild mit Oni-Maske">
  <h1>Exadious Achievement Manager</h1>
  <p>Steam-Achievements, Statistiken und Warteschlangen für ArchiSteamFarm</p>
  <p>
    <img alt="Version 1.0.0" src="https://img.shields.io/badge/Version-1.0.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong>Deutsch · English · Русский · Français</strong></p>
  <p><a href="#schnellstart">Schnellstart</a> · <a href="#bedienung">Bedienung</a> · <a href="#build-mit-powershell">Entwicklung</a> · <a href="ROADMAP.md">Roadmap</a></p>
</div>

---

## Überblick

**Version 1.0.0** für ArchiSteamFarm 7.0.0.12 und .NET 11. Das Plugin verwaltet die Spiele, Achievements und Statistiken von ASF-Bots. Es enthält ein eigenes Dashboard, Befehle und eine IPC-Schnittstelle.

Im Dashboard kannst du deine Bibliothek durchsuchen, seltene Achievements finden und Änderungen vor der Bestätigung prüfen. Der Zeitplan läuft direkt in ASF weiter, auch wenn du den Browser schließt.

| Bibliothek | Automatisierung | Verwaltung |
| --- | --- | --- |
| Live-Suche, Kacheln und Listen | Mehrere Spiele pro Bot | Sicherungen und Verlauf |
| Fortschritt und Seltenheit | Pause und Wiederaufnahme | Profile und Benachrichtigungen |

> [!IMPORTANT]
> Das GitHub-Quellarchiv enthält den Quellcode. Für eine Installation aus dem Repository folge zuerst der [Build-Anleitung](#build-mit-powershell) und anschließend der [Installation](#installation). SteamKit-Schreibfunktionen sind experimentell.

## Schnellstart

1. Sichere vor einem Update den Plugin-Ordner und den vollständigen Ordner `config/ASFAchievementManager` bei beendetem ASF. Bewahre die Sicherung außerhalb von `plugins` auf.
2. Entpacke `Exadious-Achievement-Manager-1.0.0.zip` in einen eigenen Unterordner von `plugins`. Die DLL und der Ordner `www` liegen nebeneinander. Entferne ältere Plugin-Kopien aus dem Suchpfad. Konfiguration, Bot-Dateien und Zeitpläne bleiben am bisherigen Ort.
3. Starte ASF und prüfe das Log auf `Exadious Achievement Manager 1.0.0.0 loaded`. Mit `!ach version` lässt sich die geladene Version zusätzlich prüfen.
4. Öffne bei aktivem IPC das [Dashboard](http://localhost:1242/ASFAchievementManager/) auf dem ASF-Rechner. Für Docker oder ein NAS ersetze Host und Port durch die veröffentlichte IPC-Adresse. Melde dich bei Bedarf mit dem IPC-Passwort an.
5. Wähle einen verbundenen Bot und suche unter **Spiele** nach Name oder App-ID. Öffne ein Spiel und prüfe die Anzeige unter **Achievements** und **Statistiken**. Diese Schritte lösen keine neuen Steam-Schreibaufträge aus. Bereits bestätigte Zeitpläne können sich nach der Bot-Anmeldung selbstständig fortsetzen.

## Name und Kompatibilität

Die Produktfamilie verwendet das Schema **Exadious + Funktionsname**. Für dieses Plugin lautet der Anzeigename **Exadious Achievement Manager**. Er erscheint in ASF, im Dashboard, in der Versionsantwort, den Dateieigenschaften und im Feld `Name` von `Settings`. Integrationen, die den bisherigen Namen als Text vergleichen, müssen diesen Vergleich anpassen.

| Technische Kennung | Bedeutung |
| --- | --- |
| `ASFAchievementManager.dll` | Bestehende Assembly und Ladekennung |
| `ASFAchievementManager` | Schlüssel in ASF.json und Datenordner unter config |
| `/ASFAchievementManager/` | Webadresse einschließlich bisheriger Lesezeichen |
| `/Api/ASFAchievementManager` | IPC-Basis für bestehende Clients |
| `ach`, `X-ASFAM-Request`, `ASFAM_PUBLISHER_POLICY` | Befehle, Anforderungsheader und optionale Publisher-Konfiguration |

Beim Wechsel von 0.32.0 ist keine Datenmigration erforderlich. Botnamen beibehalten, da sie die Ablage mitbestimmen. Zum Zurückwechseln ASF beenden und die vorherige Programmversion wieder einsetzen. Einen älteren Zeitplan nur nach Abgleich mit dem aktuellen Steam-Stand wiederherstellen. Eine lokale Sicherung macht bereits übernommene Steam-Änderungen nicht rückgängig.

## Konfiguration für 1.0.0

Alle fünf Optionen liegen im Objekt `ASFAchievementManager` der globalen ASF.json. Ein fehlender Abschnitt nutzt die Vorgaben. Unbekannte Eigenschaften, falsche Typen sowie doppelte oder ungültige App-IDs deaktivieren den Abschnitt und damit das Plugin.

| Option | Vorgabe | Wirkung |
| --- | --- | --- |
| Enabled | true | Aktiviert das Plugin |
| LogBotEvents | false | Protokolliert Bot-Registrierungen |
| SteamKitApps | keine | Liste eindeutiger positiver App-IDs für die experimentelle SteamKit-Freigabe |
| AssumeZeroForPortalWake | false | Experimentelle Erstinitialisierung für Portal 2 |
| AssumeZeroForPortalMissingBlocks | false | Experimentelle Ergänzung fehlender Portal-2-Bitfelder |

Für einen reinen Lesebetrieb gegenüber Steam die App-Liste leer lassen und keine Publisher-Richtlinie konfigurieren. Bei aktiviertem IPC erfordert der SteamKit-Schreibmodus ein IPC-Passwort. HTTP überträgt Passwort und Befehle im Klartext. Den Zugang auf vertrauenswürdige Geräte beschränken. Statistikänderungen im Web erfordern HTTPS oder Loopback. Die Freigabe einer App garantiert keine Unterstützung aller Felder.

## Bedienung

| Seite | Aufgabe |
| --- | --- |
| Dashboard | Bibliothek oder Spielfortschritt und Aktivität über 7 oder 30 Tage prüfen |
| Bots | Aktives Konto und Verbindung prüfen, vor Aktionen das Ziel kontrollieren |
| Spiele | Live-Suche, Favoriten, Spielzeit und Wechsel zwischen Liste und Kacheln |
| Achievements | Details, globale Seltenheit und Filter ansehen, Auswahl prüfen und freigegebene Änderungen bestätigen |
| Statistiken | Werte, Typen und Diagnose ansehen, Felder beobachten und zulässige Zielwerte prüfen |
| Zeitverwaltung | Lokale Zeitangaben pflegen. Steam-Zeitstempel lassen sich damit nicht zurückdatieren |
| Automatisierung | Bestätigte Schritte, Restzeit und weitere Spiele kontrollieren, pausieren oder fortsetzen |
| Verlauf | Vorgänge, Fehler und zugehörige Sicherungen prüfen, JSON exportieren |
| Backups | Sicherungen prüfen, vergleichen, wiederherstellen oder löschen. Es bleiben höchstens 20 je Bot und Konto |
| Profile | Auswahlen laden, umbenennen oder löschen |
| Einstellungen | Sprache, Darstellung, Startseite, Diagrammzeitraum und Benachrichtigungen anpassen |

## Betrieb und Fehlersuche

- **Neustart oder Scheduler-Pause.** Der Zeitplan liegt in `config/ASFAchievementManager/automatic`. Diesen Ordner persistent und beschreibbar einbinden. Die Restzeit wird beim Warten alle 30 Sekunden gesichert. Nach der Anmeldung prüft das Plugin den Steam-Stand. Bei manueller Pause ist ausdrücklich **Fortsetzen** erforderlich. **Stoppen** beendet den Auftrag.
- **Fortsetzung prüfen.** Bot, App-ID, bestätigte Schritte und nächstes Achievement vergleichen. Die Glocke zeigt Unterbrechung und Fortsetzung an. Anschließend prüfen, ob der Countdown sinkt. Ein aktiver Zeitplan benötigt keinen geöffneten Browser.
- **Unklarer Schreibstatus.** Bei ausbleibender Bestätigung zuerst Steam-Stand, Verlauf und Sicherung abgleichen. Keine blinde Wiederholung. Unbekannte Werte sind keine bestätigten Nullwerte.
- **IPC getrennt oder falsche Version.** ASF-Log, Port, Pfad, Passwort und doppelte Installationen prüfen. Nach einem Update die neue Oberfläche laden und erneut anmelden. Ein direkter Seitenlink hat Vorrang vor der gewählten Startseite.
- **Sprachen und Speicherung.** Deutsch, Englisch, Russisch und Französisch sind im Dashboard verfügbar. Das Plugin übersetzt bekannte Statusmeldungen. Steam-Inhalte, technische Diagnosen, ASF-Befehlsantworten und unbekannte Servertexte können in der Ausgangssprache erscheinen. Bei gesperrtem Browserspeicher gelten Änderungen nur im Tab. Ungültige Datumsformate und Seitengrößen fallen auf Standardwerte zurück.
- **Deinstallation.** Laufende Aufträge bei Bedarf vorab beenden. ASF beenden und nur den Programmordner aus `plugins` entfernen. Datenordner und Konfiguration getrennt sichern. Zur erneuten Installation den bisherigen Datenbestand vor dem Start prüfen.

## Ausführliche Funktionsreferenz

Die folgenden Abschnitte nennen die Einführungsversion der jeweiligen Funktion. Die Anleitung oben gilt für das aktuelle Release.

## Version 0.32.0

Unter „Einstellungen“ werden Änderungen sofort in diesem Browser für die jeweilige Dashboard-Adresse gespeichert. Die Startseite gilt für Aufrufe ohne Seitenangabe. Direkte Links wie `#automation` haben Vorrang.

- Wähle Dashboard, Spiele, Automatisierung, Bots oder Verlauf als Startseite. Die Bibliothek teilt sich ihre Kachel- oder Listenansicht mit den Einstellungen.
- Wähle 7 oder 30 Tage als Standard für die Diagramme. Der Umschalter im Dashboard ändert den Zeitraum für die laufende Sitzung.
- Passe Abstände, Bergmotiv und Bewegung an. Die Einstellung zur Bewegungsreduktion des Systems bleibt wirksam.
- Kombiniere Datumsformat, 12- oder 24-Stunden-Uhr und lokale Zeit oder UTC. Die Vorschau zeigt das Ergebnis direkt an.

„Einstellungen zurücksetzen“ stellt nach Bestätigung die lokalen Vorgaben einschließlich Sprache, Theme und Kurzmeldungen wieder her. Lesestand, Steam-Daten, Warteschlangen und ASF-Konfiguration bleiben erhalten.

## Version 0.31.0

Die Glocke zeigt die letzten 50 Automatikmeldungen des ausgewählten Bots, neueste zuerst. Der Zeitplan speichert sie auch bei geschlossenem Dashboard. Bestätigte Freischaltungen und bereits erreichte Erfolge werden getrennt ausgewiesen. Ältere Zeitpläne beginnen ohne Meldungen.

„Nur wichtige“ zeigt Fehler, Unterbrechungen und Spielabschlüsse. „Alle als gelesen markieren“ gilt auch für ausgeblendete Meldungen. Der Lesestand bleibt je Bot und Steam-Konto im Browser gespeichert. Unter Einstellungen → Kurzmeldungen stehen „Alle“, „Nur wichtige“ und „Aus“ zur Wahl. Die Glocke bleibt verfügbar. Kurzmeldungen erscheinen bei geöffnetem Dashboard nach der nächsten Aktualisierung. Es gibt keinen externen Versand und keine Browser-Push-Berechtigung.

## Version 0.30.0

Pro Bot kann eine Folge von Spielen geplant werden. Unter **Automatisierung → Spiel hinzufügen** ein Spiel aus der Bibliothek öffnen und unter **Achievements → Legit Game Unlock** den Zeitplan prüfen. Erst die ausdrückliche Bestätigung reiht das Spiel ein. Für jedes Spiel gelten weiterhin die SteamKit-Freigabe in `SteamKitApps`, vollständige Zustände und gespeicherte Bitfelder. Außerhalb von Portal 2 sind zwei bis fünf öffentliche, vollständige Vergleichsprofile erforderlich.

Das aktive Spiel behält seine Restzeit. Wartende Spiele lassen sich verschieben oder entfernen. Nach dem letzten bestätigten Schritt wird der nächste Plan atomar gespeichert und erneut mit Steam abgeglichen. Der erste noch offene Schritt startet mit seiner eigenen Wartezeit. Bereits erreichte Ziele werden übersprungen. Eine manuelle Pause gilt für die gesamte Reihe und bleibt nach Neustarts bestehen. Bei einem blockierenden Fehler bleibt die Restliste angehalten. Vor der Neuplanung die Restliste leeren. **Gesamte Warteschlange stoppen** beendet den aktiven Auftrag und entfernt alle wartenden Spiele.

Einzelpläne aus 0.29.0 werden weiter gelesen. Vor einem Downgrade mit mehreren Spielen das Zeitplanverzeichnis sichern. Alte Versionen kennen das Feld `Following` nicht.

Die IPC-Vorschau enthält `BehindApp` und `Position`. Bei einem aktiven oder pausierten Plan hängt `start` das bestätigte Spiel an. `status` für die aktive App liefert `Waiting` mit App-ID, Name, Schrittzahl und Mindestwartezeit in Sekunden. `earlier`, `later` und `remove` adressieren die aktive App und erwarten die App-ID des wartenden Spiels als einziges Argument und `Confirm=true`. `stopQueue` erwartet leere Argumente und `Confirm=true`. Das bisherige IPC-`stop` gilt nur für einen Einzelplan.

## Version 0.29.0

Backups und Verlauf lassen sich nach Zeitraum, Umfang und Typ filtern. Die Zeiträume reichen vom aktuellen Zeitpunkt jeweils 24 Stunden oder 7, 30 bzw. 90 Tage zurück. Die Kopfzahlen beziehen sich auf alle aktiven Einträge, der Trefferzähler auf die Filter. Eine Suche nach der Backup-ID verbindet Sicherungen mit den zugehörigen Ereignissen. Die Verlaufssuche umfasst auch Vorher- und Nachher-Werte.

**Backup prüfen** liest eine registrierte Sicherung und prüft Struktur, Version, Konto und Übereinstimmung mit dem Index. Die Ansicht zeigt die enthaltenen Daten als Zusammenfassung. Die Prüfung ist kein kryptografischer Echtheitsnachweis. Sie löst weder eine Wiederherstellung noch eine Steam-Abfrage aus. Für den Vergleich lassen sich zwei Sicherungen gleichen Umfangs auswählen. Bei 20 Einträgen ist die nächste automatisch auslaufende Sicherung markiert.

**Seite als JSON** lädt die gerade angezeigten Verlaufstreffer direkt im Browser herunter. **Gesamten Verlauf exportieren** speichert alle aktiven Ereignisse ohne Filter im ASF-Botordner. Bereits ausgelagerte Verlaufsdateien liegen separat als `history-*.json` im Botordner und sind im ZIP-Archiv nicht enthalten.

Die IPC-Abfragen `Backups` und `History` unterstützen `q`, `app`, `days=0|1|7|30|90`, `scope=all|bot|game` und `filter=latest|oldest`. Der Verlauf unterstützt zusätzlich `filter=errors` und `kind=all|steam|local|linked|changes`. Für Sicherungen gelten `kind=all|manual|auto|steam-before|import` sowie `Backups?inspect=<ID>` für die Einzelprüfung.

## Version 0.28.0

Das Dashboard zeigt die Anzahl der Spiele, die Summe der bekannten Steam-Spielzeiten in Stunden, lokale Favoriten und Sicherungen. Die fünf meistgespielten Spiele lassen sich direkt öffnen. Ihre Balken beziehen sich auf das Spiel mit der höchsten Spielzeit.

Ohne Spielauswahl zeigt das Ringdiagramm die Bibliothek. Der Zeitverlauf zählt vorhandene lokale Verlaufseinträge einschließlich Fehlern. Mit Spielauswahl zeigt der Ring freigeschaltete, gesperrte und unbekannte Achievements. Das Tagesdiagramm zählt aktuell freigeschaltete Achievements anhand ihrer Steam-Zeitstempel. Einträge ohne Datum werden separat ausgewiesen. Zurückgesetzte Achievements erscheinen nicht als historische Freischaltungen.

Die Umschaltung zwischen 7 und 30 UTC-Kalendertagen einschließlich heute funktioniert lokal. Einzelne Balken zeigen per Berührung, Tastaturfokus oder Maus den Tageswert. Die IPC-Abfrage `Dashboard?app=620` liefert die aggregierten Spielwerte für Portal 2. Ohne App-ID liest das Dashboard keine einzelnen Achievement-Listen.

## Version 0.27.0

Unter Achievements öffnet **Details** die globale Steam-Freischaltquote, die API-ID, Sichtbarkeit, DLC-Zuordnung, Freischaltzeit, Statusquelle und Favoritenmarkierung. Die Suche erfasst auch Beschreibungen. Die Sortierungen nach globaler Quote zeigen unbekannte Werte zuletzt.

Die globalen Quoten stammen aus [ISteamUserStats.GetGlobalAchievementPercentagesForApp](https://partner.steamgames.com/doc/webapi/ISteamUserStats#GetGlobalAchievementPercentagesForApp). Das Plugin sendet nur die App-ID an die öffentliche Steam-API. Erfolgreiche Antworten werden eine Stunde, leere oder fehlgeschlagene Antworten eine Minute zwischengespeichert. Unbekannte Werte sind separat filterbar. Die Grenzen 1 %, 10 % und 50 % sind Anzeigefilter des Plugins. Die Quoten haben keinen Einfluss auf die Automatik.

IPC für Achievements unterstützt zusätzlich `rarity=all|ultra|rare|normal|common|missing`, `visibility=all|visible|hidden`, `scope=all|base|dlc` und `sort=rare|common`. Für globale Quoten ohne Einschränkung `rarity=all` angeben. Die Zusatzfilter gelten für die aktuelle Ansicht einschließlich **Alle Treffer**. Profile speichern weiterhin den Hauptfilter und die konkrete Auswahl.

## Version 0.26.0

Die Spielebibliothek öffnet sich standardmäßig mit responsiven Kacheln. Die gesamte Kachel öffnet das Spiel. Der Wechsel zur Liste erhält Suchbegriff, Sortierung und Seite. Der Browser merkt sich die Ansicht lokal.

Beim Fortsetzen zeigt das Dashboard die laufende Steam-Prüfung an und sperrt eine zweite Fortsetzung. Während einer Prüfung aktualisiert es den lokalen Auftragsstatus alle zwei Sekunden. Der erste Warteschlangeneintrag und der Countdown verwenden dieselbe Restzeit. Auf der Automatisierungsseite bleiben geöffnete Details und die Scrollposition der Liste beim Schrittwechsel erhalten.

## Automatisierung ab 0.25.0

Pro Bot bleibt ein Zeitplan aktiv. Unter **Automatisierung** zeigt das Dashboard die Restzeit sekundengenau auf Basis der letzten Statusabfrage, die frühestmögliche Endzeit und die von Steam bestätigten Schritte. Bereits erspielte Erfolge werden beim Fortsetzen und bei der nächsten Schrittprüfung berücksichtigt. Die Zeit im Verlauf bezeichnet die Prüfung. Für frühere Versionen bleibt nur der Zähler erhalten. Bei erfolgreichem Abschluss erscheint im geöffneten Dashboard für den ausgewählten Bot eine Meldung.

**Pausieren** speichert während der Wartezeit die Restzeit. Die Pause bleibt über Anmeldungen und Neustarts hinweg bestehen. **Fortsetzen** erfordert eine Bestätigung und eine erneute Steam-Prüfung. Stoppen beendet den Plan dauerhaft. Die IPC-Aktionen `pause` und `resume` verwenden leere Argumentlisten und nur bei `resume` den Wert `Confirm=true`.

Version 1.0.0 für [ASF 7.0.0.12](https://github.com/JustArchiNET/ArchiSteamFarm/releases/tag/7.0.0.12) und .NET 11. Eigenständiges Plugin ohne Abhängigkeit von anderen Achievement-Managern.

## Build mit PowerShell

Voraussetzung ist das .NET-11-SDK. Im aktuellen Arbeitsverzeichnis kann dafür auch der lokale SDK-Pfad mit `$env:PATH = "$PWD\.sdk;$env:PATH"` vorangestellt werden.

```powershell
# Einmalig im frischen Checkout
.\Get-ASF.ps1
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node Tests/languages.cjs
```

Get-ASF.ps1 prüft die SHA-256-Prüfsumme des offiziellen generischen Releases und entpackt es nach .host. Ein bestehender Ordner bleibt geschützt. Die lokale Vorlage und der Quellcode sind für den Build nicht erforderlich.

## Installation

1. ASF beenden. Im ASF-Verzeichnis den Ordner `plugins/ASFAchievementManager` erstellen.
2. Aus `Plugin/bin/Release/net11.0/` die Datei `ASFAchievementManager.dll` und den gesamten Ordner `www` dorthin kopieren. Alternativ das Release-ZIP direkt in `plugins/ASFAchievementManager/` entpacken.
3. Optional den folgenden Eintrag in das bestehende JSON-Objekt von `config/ASF.json` integrieren. Die übrigen Einstellungen beibehalten.
4. ASF starten und im Log nach `Exadious Achievement Manager` suchen. Bei aktivierter Ereignisprotokollierung erscheint pro geladenem Bot eine Registrierung mit Botname.

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "LogBotEvents": true
  }
}
```

Ohne Abschnitt ist die Erkennung aktiv und das Protokollieren der Botnamen aus. Groß- und Kleinschreibung beachten. Unbekannte Optionen oder ungültige Werte im Abschnitt deaktivieren die Erkennung mit einer Warnung. Änderungen erfordern einen Neustart.

## Architektur und Grenzen

Grundlage sind die [offizielle Vorlage](https://github.com/JustArchiNET/ASF-PluginTemplate/tree/729432004d9a1c922a819e4006358bb9d664835c) und die [ASF-Schnittstellen](https://github.com/JustArchiNET/ArchiSteamFarm/tree/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces). Die Bibliothek referenziert die fertige Host-DLL statt des Quellcode-Untermoduls. Der Build schreibt nichts in eine laufende ASF-Installation. Es gibt keinen automatischen Plugin-Updater.

IPlugin liefert Name, Version und OnLoaded. IASF.OnASFInit liest die globale Konfiguration. IBot.OnBotInit und OnBotDestroy verwalten die Instanzen im threadsicheren BotService. List() liest Namen, SteamID64 und Anmeldestatus bei jedem Aufruf frisch. Eine unbekannte ID wird als null dargestellt. Auch deaktivierte Bots können geladen sein. Die Liste ist über Commands und IPC abrufbar.

## Lesebefehle ab Version 0.2.0

Die Befehle gelten für den angesprochenen Bot. Nur ASF Master und Owner erhalten Antworten. In der ASF-Konsole entfällt das Chat-Präfix. AppID 620 ist ein Beispiel und muss für Detailabfragen in der Bibliothek vorhanden sein.

| Chat-Befehl | Ergebnis |
| --- | --- |
| `!ach help` | Syntax |
| `!ach games 2` | Alphabetische Liste, zweite Seite |
| `!ach games time` | Absteigende Spielzeit in Minuten |
| `!ach search Portal 2` | Teil des Namens, unabhängig von Großschreibung |
| `!ach search Portal --page 2` | Zweite Seite der Treffer |
| `!ach search 620` | Exakte AppID oder Teil des Namens |
| `!ach game 620` | Spiel, Spielzeit und ggf. DLC-Hinweis |
| `!ach list 620` | Fortschritt, freigeschaltete, gesperrte und unbekannte Achievements |
| `!ach stats 620` | Gemeldete Statistiken mit Typ und Wert |

games, list und stats akzeptieren optional eine abschließende Seitenzahl ab 1. Pro Seite werden acht Einträge ausgegeben. Ein DLC-Hinweis bedeutet keine Besitzbestätigung. Fortschritt bezieht sich auf die gelieferten Definitionen. Bei verbleibenden unbekannten Zuständen entfällt die Prozentangabe. Zeitstempel stammen aus Steam und werden in UTC angezeigt. Icon-Referenzen stehen im Datenmodell für die spätere Webansicht bereit.

## Datenquellen und Grenzen

IBotCommand übergibt den Bot und die ASF-Zugriffsstufe. Bot.GetRequiredHandler<SteamUnifiedMessages>() nutzt dessen bestehende Sitzung. Der Player-Dienst aus SteamKit2 im ASF-Release stellt GetOwnedGames, GetGameAchievements, GetUserAchievements und GetUserStats bereit. Diese Steam-Protokollmethoden können sich ändern. Es gibt keine zusätzliche Anmeldung und keinen API-Key.

Der Steam-Lesecache bleibt im Speicher. Pro Bot und SteamID gilt ein Cache von fünf Minuten für die Bibliothek und einer Minute für Details. Pro Bot wird eine Abfrage gleichzeitig bearbeitet, global maximal vier. Die Wartezeit pro Befehl beträgt maximal 45 Sekunden. Bereits versandte Steam-Anfragen können danach noch auslaufen.

Das binäre KeyValue-Schema bestimmt die Interpretation der Statistikwerte als Int32, Float oder Durchschnittsrate. Ohne passende Definition bleibt der Wert als hexadezimaler Rohwert sichtbar. Erkennbare Achievement-Bitfelder werden ausgefiltert. Beliebige String-Statistiken liefert dieser numerische Kanal nicht. Fehlende Einträge werden nicht mit Null aufgefüllt.

Die xUnit-Tests verwenden lokale SteamKit-Antwortobjekte, ein binäres Testschema und simulierte Sitzungen. Der ASF-Ladetest mit deaktivierten Bots prüft keine Live-Antworten. Für eine manuelle Prüfung mit angemeldetem Bot zunächst `!ach games` ausführen und dann eine gelistete AppID mit `!ach list` und `!ach stats` abrufen.

## Phase 3 – lokale Verwaltung

Alle Befehle erfordern Master oder Owner und einen angemeldeten Bot für die eindeutige Kontozuordnung. AppID, API und Statistik-ID in den Beispielen durch Werte aus games, list und stats ersetzen. Die Anzeigenamen können vom API-Identifier abweichen.

| Chat-Befehl | Funktion |
| --- | --- |
| `!ach favorite 620 on` | Spiel als Favorit markieren |
| `!ach favorite 620 WIN on` | Achievement markieren |
| `!ach watch 620 1 on` | Statistik 1 lokal vormerken |
| `!ach time 620 WIN 2020-01-02T03:04:05Z` | Gewünschten UTC-Zeitpunkt lokal notieren |
| `!ach local 620` | Gespeicherte Spielmetadaten anzeigen |
| `!ach favorites` und `!ach recent` | Favoriten und zuletzt bearbeitete AppIDs |
| `!ach profile 620 save Plan hidden WIN` | Profil mit Filter und optionalen, durch Leerzeichen getrennten API-IDs speichern |
| `!ach profiles 620` | Profile und Auswahl anzeigen |
| `!ach profile 620 rename Plan Ziele` | Profil umbenennen |
| `!ach profile 620 delete Ziele confirm` | Profil löschen |

Mit `off` anstelle von `on` oder dem UTC-Wert wird der Eintrag entfernt. Profilnamen erlauben 1–48 ASCII-Buchstaben, Ziffern, Bindestriche und Unterstriche. Filter sind gespeicherte Textwerte ohne automatische Ausführung. Zeitnotizen und Beobachtungslisten ändern keine Steam-Werte.

### Sicherungen und Historie

Ab 0.23.0 zeigt die Liste die neuesten 20 Sicherungen je Bot und Steam-Konto, über alle Spiele hinweg. Beim Anlegen einer Sicherung entfernt das Plugin ältere Sicherungen über dem Limit automatisch. Dies gilt auch für Importe, automatische Sicherungen und Sicherungen vor Steam-Änderungen. Nach einem Update bleibt ein größerer Altbestand bis zur nächsten Sicherung auf der Festplatte. Vor dem Update bei Bedarf mit `!ach archive` archivieren.

Unter **Backups → Löschen** kann eine einzelne Sicherung nach Bestätigung endgültig gelöscht werden. Die zugehörige Wiederherstellung und gegebenenfalls „Rückgängig“ sind danach nicht mehr verfügbar. Verlauf, ZIP-Archive, exportierte Dateien, Spielstände bei Steam und Zeitpläne bleiben erhalten.


| Chat-Befehl | Funktion |
| --- | --- |
| `!ach backup 620` | Frisch abgerufene Spiel-, Achievement- und Statistikdaten samt lokalen Feldern und Spielhistorie sichern |
| `!ach backup` | Alle lokalen Spielmetadaten und die Historie dieses Bots sichern |
| `!ach backups` | Sicherungen mit ID, UTC-Zeit, Umfang und Typ anzeigen |
| `!ach backup-delete ID confirm` | Genau eine Sicherung anhand ihrer ID löschen |
| `!ach compare ID1 ID2` | Lokale Felder und vorhandene Steam-Snapshots gleichen Umfangs vergleichen |
| `!ach export ID` | Einzelne Sicherung als JSON exportieren |
| `!ach import confirm` | import.json prüfen und als neue Sicherung registrieren |
| `!ach restore ID` | Änderungen vorab anzeigen |
| `!ach restore ID confirm` | Lokale Daten im gewählten Umfang ersetzen |
| `!ach undo` | Letzte lokale Änderung anzeigen und Bestätigungsbefehl ausgeben |
| `!ach history app=620 favorite --oldest` | Historie nach App und Text filtern, älteste zuerst |
| `!ach history --errors` | Protokollierte Fehler anzeigen |
| `!ach history export` | Vollständige aktuelle Historie als JSON exportieren |
| `!ach archive` | ZIP mit aktuellem Bot-Zustand, Historie und allen referenzierten Backups erstellen |

IDs sind 32 Hex-Zeichen ohne Bindestriche. Für Listen, Historie und Vergleiche kann `--page 2` angehängt werden. Vor Änderungen der lokalen Spieldaten wird automatisch der vorherige Stand gesichert. Eine Wiederherstellung legt ebenfalls eine Sicherung an. Die Historie bleibt erhalten und wird um die Änderungen ergänzt. Steam-Snapshots dienen der Dokumentation und dem Vergleich. Statistikwerte werden mit Typ und ursprünglichem 32-Bit-Rohwert gesichert. Fehlgeschlagene Steam-Abfragen brechen das Spielbackup ab.

### Ablage und Wiederherstellung

Im ASF-Arbeitsverzeichnis liegt `config/ASFAchievementManager/<SteamID64>/<SHA256-des-Botnamens>/`. Die Datei `state.json` enthält Botname, SteamID, lokale Felder, Sicherungsindex und Historie. Eine Umbenennung des Bots erzeugt einen anderen Speicherpfad. Die Dateien enthalten Kontodaten im Klartext und sollten nur für berechtigte Benutzer lesbar sein.

* Für Einzelimporte eine vertrauenswürdige exportierte Backup-JSON als `import.json` im passenden Botordner ablegen. Import und Wiederherstellung sind getrennt. Formatversion, Bot, SteamID und Spielumfang werden geprüft. Die Dateien sind nicht signiert.
* Für eine vollständige Wiederherstellung ASF beenden, den bisherigen Botordner separat sichern und ein eigenes geprüftes ZIP in einen leeren passenden Botordner entpacken. ASF wieder starten. Exporte und vorherige ZIPs sind nicht Teil des Archivs.
* Die Koordination gilt innerhalb eines ASF-Prozesses. Keine parallelen ASF-Instanzen mit demselben Datenordner verwenden. Pro Konto laufen Aktionen nacheinander. JSON-Dateien werden über temporäre Dateien im selben Ordner ersetzt. Bei einem Abbruch zwischen Backup und Index-Update kann eine nicht gelistete Sicherung verbleiben.
* Das Limit beträgt 32 MiB je JSON-Datei, einschließlich Zustand und Historie. Es gibt keine automatische Löschung. Speicherverbrauch und Größe von state.json überwachen. Bei beschädigter Datei oder vollem Datenträger kann auch die Fehlerprotokollierung ausfallen.

Im Standardbetrieb bleibt Steam schreibgeschützt. Der optionale SteamKit-Modus und der separate Publisher-Betrieb sind unten beschrieben. Ein Live-Test mit einem angemeldeten Konto steht noch aus.

## Phase 4 – Commands und ASF-IPC

* `!ach help games`, `!ach help local`, `!ach help backup` und `!ach version` zeigen Syntax bzw. Version.
* `!ach bots [Seite]` listet die für den Absender zugänglichen Bots. `!ach bot Demo` zeigt den Verbindungsstatus. `!ach bot Demo games time` führt einen einzelnen Befehl für Demo aus. Es gibt keine dauerhafte Bot-Auswahl. Botnamen exakt schreiben. Für fremde Bots benötigt ein Master die Master- oder Owner-Berechtigung am Zielbot. ASF Owner hat globalen Zugriff.
* `!ach info 620 WIN` sucht einen API-Identifier oder vollständigen lokalisierten Namen ohne Beachtung der Großschreibung.

### IPC aktivieren

In der bestehenden ASF.json IPC aktivieren und für den produktiven Zugriff ein starkes IPCPassword konfigurieren. Die [ASF-IPC-Dokumentation](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) erläutert Listen-Adressen und Authentifizierung. Der Plugin-Controller nutzt den ASF-Host und dessen Zugriffsregeln. Ohne IPCPassword erlaubt ASF unter anderem Loopback-Zugriffe. IPC-Zugriff ist administrativ und umfasst alle Bots. Keine eigene Steam-Anmeldung oder zusätzliche Benutzerrollen.

Basis ist `/Api/ASFAchievementManager`. Bei aktiviertem Passwort den HTTP-Header `Authentication` senden. Die ASF-Antwort enthält `Success`, `Message` und bei Erfolg `Result`. Die SteamID64 ist ein String oder null. OpenAPI steht unter `/swagger/ASF/swagger.json`. Botnamen als einzelnes URL-Segment kodieren.

| GET relativ zur Basis | Inhalt |
| --- | --- |
| `/Settings` | Version und Fähigkeiten ohne Geheimnisse |
| `/Bots` | Name, SteamId64 und Online-Status |
| `/Bots/{bot}/Dashboard` | Lokale Spiele, Favoriten, Backup-Status und letzte Aktionen |
| `/Bots/{bot}/Games?q=Portal&sort=time` | Suche, Sortierung name oder time |
| `/Bots/{bot}/Games/{app}` | Spieldetails |
| `/Bots/{bot}/Games/{app}/{area}` | Achievements, Statistics, Local, Times oder Profiles |
| `/Bots/{bot}/History?app=620&q=favorite` | Lokale Historie |
| `/Bots/{bot}/Backups?app=620` | Sicherungsübersicht |

Listen für einzelne Bots verwenden `page=1&size=25` mit maximal 100 Ergebnissen. Die Antwort enthält Page, Size, Total und Items. Achievements enthält zusätzlich die Gesamtzahlen für Unlocked und Unknown und die Seite unter Results. Der Suchparameter q und der Achievement-Filter filter lassen sich kombinieren. Filterwerte sind all, hidden, visible, unlocked, locked, unknown und favorites. Achievements unterstützt sort=default, name, time oder api. Spiele unterstützen zusätzlich sort=favorites und History filter=latest, oldest oder errors. Times enthält nur lokale Notizen. Steam-Zeitstempel liefert Achievements.

### Lokale Aktionen

`POST /Api/ASFAchievementManager/Bots/{bot}/Operations/{actionName}` erwartet JSON und den zusätzlichen Header `X-ASFAM-Request: 1`. Dieser Header dient der Kennzeichnung einer beabsichtigten Anfrage. Die Authentifizierung erfolgt über ASF. Beispiel für die Aktion favorite mit der SteamID64 des ausgewählten Bots aus /Bots und AppID 620:

```json
{"SteamId64":"76561198000000000","Arguments":["620","on"],"Confirm":false}
```

Arguments enthält die einzelnen Argumente des jeweiligen Commands ohne Präfix und Aktionsnamen. Zulässig sind favorite, watch, time, profile, backup, archive, compare, export, history-export, import, restore und undo. Das Ergebnis steht in Result.Message. Kein beliebiger ASF-Command wird über diesen Endpunkt ausgeführt.

* restore mit einer Backup-ID und Confirm=false zeigt die Vorschau. Dieselbe ID mit Confirm=true stellt die lokalen Felder wieder her.
* undo mit leerer Argumentliste liefert die Vorschau und die ID. Bestätigen mit der zurückgegebenen ID als einzigem Argument und Confirm=true.
* import mit leerer Liste und profile mit den Argumenten AppID, delete und Profilname erfordern Confirm=true. Kein zusätzliches confirm in Arguments senden.
* Ungültige Eingaben ergeben HTTP 400, fehlende Authentifizierung je nach ASF-Konfiguration 401 oder 403, unbekannte Bots 404, Offline-Bots 409 und Zeitüberschreitungen 504. Eine geänderte Konto-ID verhindert die Ausführung.

### IPC-Integrationstest unter Windows

Nach dem Release-Build mit PowerShell 7.3+ `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe` ausführen. Bei globalem SDK kann der Parameter entfallen. Das Skript verwendet das geprüfte ASF-generic.zip, einen unabhängigen Host in Tests/bin, zwei deaktivierte Bots, ein zufälliges Testpasswort und einen dynamischen Loopback-Port. Es prüft Authentifizierung, Fehlermeldungen, Command-Routing und OpenAPI. Logs und Hostdateien verbleiben im ignorierten Testverzeichnis. Erfolgreiche Datenabfragen werden mit simulierten Steam-Antworten in den xUnit-Tests geprüft.

## Phase 5 – Webinterface

Mit aktiviertem ASF-IPC nach dem Neustart [Exadious Achievement Manager öffnen](http://localhost:1242/ASFAchievementManager/). Bei abweichendem Port oder PathBase die Adresse anpassen. Das Frontend wird über IWebInterface aus dem Unterordner www geladen. Es braucht keinen separaten Webserver. Der Pfad /Api/ASFAchievementManager ist die API-Basis. Auf mobilen Geräten öffnet das Menü oben links die Navigation.

1. Bei Bedarf das ASF-IPC-Passwort eingeben. Es bleibt im Arbeitsspeicher des Tabs. Ein Neuladen verwirft es. Die statischen Dateien sind öffentlich erreichbar, die Daten und Operationen über ASF geschützt. Für entfernten Zugriff eine geschützte HTTPS-Verbindung verwenden.
2. Unter Bots ein angemeldetes Konto wählen und in Spiele eine App öffnen. Der Spielname in der Kopfleiste führt zurück zur Bibliothek. Beim Wechsel des Kontos werden Spiel und Auswahl zurückgesetzt.
3. Das Dashboard zeigt lokale Aktivität und die Fortschrittswerte des ausgewählten Spiels. Zahlen über alle Steam-Spiele werden nicht hochgerechnet. Die Achievement-Liste unterstützt Suche, Filter, Sortierung und seitenübergreifende Auswahl. Alle Treffer lädt die gefilterte Liste in 100er-Seiten. Profile speichern Filter und API-IDs. Grenzen sind 5.000 IDs und 64 KiB pro IPC-Anfrage.
4. Statistiken sind lesbar und können lokal vorgemerkt werden. Zeitverwaltung zeigt Steam-Zeit und lokale UTC-Notizen getrennt. Profil-, Verlaufs- und Backup-Aktionen verwenden den Botordner der ASF-Instanz. Import liest dort import.json. Export und Archiv melden den auf dem Server erzeugten Dateinamen. Es erfolgt kein automatischer Browserdownload.
5. Unter Einstellungen lassen sich Farbschema, Datumsformat, Zeitzone und Seitengröße ändern. Nur diese Präferenzen werden im localStorage gespeichert. Falls gültige Steam-Icon-Dateinamen vorliegen, lädt der Browser die Icons von cdn.cloudflare.steamstatic.com ohne Referrer. Sonst erscheint ein lokales Symbol.

### Browserprüfung

Für den optionalen End-to-End-Test unter Windows werden Node.js, Microsoft Edge und playwright-core 1.56.1 benötigt. Im Projektstamm bei verfügbarer npm-Installation mit `npm install --prefix Tests --no-save --package-lock=false playwright-core@1.56.1` einrichten. Danach `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser` starten. Die Anmeldung und Offline-Anzeige werden mit dem isolierten ASF-Host getestet. Für Online-Ansichten fängt der Test IPC-Aufrufe im Browser ab und liefert definierte Testdaten. Screenshots stehen in Tests/bin. Es werden keine produktiven Konten verändert.

## SteamKit-Modus ohne Publisher-Key (experimentell)

[Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Client.cs) verwendet den lokal angemeldeten Steam-Desktop-Client im Kontext einer App. Der [Wrapper](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Wrappers/SteamUserStats013.cs) ruft native Funktionen auf. Im [Manager](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) folgen auf die Einzeländerungen SetAchievement, ClearAchievement bzw. SetStatValue die Speicherung über StoreStats. ResetAllStats ist eine getrennte Aktion.

ASF hat keinen solchen Desktop-Spielkontext. Dieses Plugin registriert über [IBotSteamClient](https://github.com/JustArchiNET/ArchiSteamFarm/blob/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces/IBotSteamClient.cs) einen eigenen SteamKit2-Handler in der vorhandenen Bot-Sitzung. Es verwendet die in der mitgelieferten Bibliothek vorhandenen [Protokollnachrichten](https://github.com/SteamTracking/Protobufs/blob/master/steam/steammessages_clientserver_userstats.proto) ClientStoreUserStats2 und ClientStoreUserStatsResponse. Die Nachrichten sind keine von Valve zugesicherte Schreib-API für beliebige Spiele. Es gibt keine Garantie, dass Steam Anfragen aus einem ASF-Client akzeptiert. Eine Ablehnung oder fehlende Bestätigung führt zu keiner automatischen Wiederholung.

### Aktivierung

Standardmäßig ist der Modus aus. In config/ASF.json den vorhandenen Abschnitt ergänzen. 620 dient nur als AppID-Beispiel und ist kein Nachweis der Unterstützung. Die Liste gilt für alle geladenen Bots. Nur eigene Konten und Spiele verwenden, für die solche Änderungen zulässig sind.

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "SteamKitApps": [620]
  }
}
```

ASF neu starten. Ohne Liste oder mit leerer Liste ist die Funktion aus. Bei aktivem IPC muss ein IPCPassword gesetzt sein. Ab 0.17.1 können freigegebene Achievements über HTTP ohne zusätzliche Transportkonfiguration geändert werden. Statistikänderungen erfordern HTTPS oder Loopback. Die SteamKit-Liste hat bei Überschneidungen Vorrang vor der Publisher-Konfiguration. Der Ablauf wechselt bei einem Fehler nicht automatisch die Methode.

1. Als ASF Owner mit `!ach bot Demo support 620` das Schema prüfen. Die Ausgabe beschreibt Kandidaten, keine bestätigte Schreibberechtigung von Steam. `!ach bot Demo list 620` und `!ach bot Demo stats 620` zeigen die verwendeten Bezeichner.
2. Vorschau mit `!ach bot Demo unlock 620 WIN`, `!ach bot Demo reset 620 WIN` oder `!ach bot Demo setstat 620 3 14 4 1.25` anfordern. Die Werte sind Beispiele. Für Statistiken folgen auf die AppID Paare aus StatID und Wert. Bei Float einen Dezimalpunkt verwenden. Ein Reset betrifft nur ausdrücklich genannte Achievements. Es gibt keinen globalen Reset.
3. Erst `!ach bot Demo confirm <Code>` sendet den Auftrag. Der Code gilt zwei Minuten im gleichen Kanal. Die Weboberfläche bietet die entsprechende Vorschau und Bestätigung in Achievements und Statistiken. Den aktuellen Status vor dem Bestätigen prüfen. Für ein zurückgesetztes Achievement kann die ursprüngliche Steam-Zeit verloren gehen.
4. Bei einer Fehlermeldung den Verlauf und den Steam-Status prüfen. Ein Timeout bedeutet, dass der Ausgang unbekannt ist. Auch bei einer teilweisen Ablehnung können einzelne Felder geändert worden sein.

### Prüfungen und Grenzen

* Der Handler setzt Absender und Ziel auf die SteamID der laufenden Bot-Sitzung. Keine zweite Anmeldung, kein separater Desktop-Client und kein Publisher-Key für diesen Modus.
* Benötigt werden ein binäres Schema, CRC und aktueller Rohwert. Geschützte bzw. servergebundene Felder, nicht zuordenbare Einträge, gruppierte Achievements und Durchschnittsraten sind ausgeschlossen. Bei Int32 und endlichen Float-Werten werden vorhandene Grenzen, maxchange und incrementonly geprüft. Die endgültige Entscheidung liegt bei Steam.
* Die Speicheranfrage enthält nur betroffene StatIDs. Bei Achievements werden nur die gewählten Bits des aktuellen Wertes geändert. Andere Bits bleiben erhalten. Die Vorschau wird bei geänderter Statistikversion verworfen.
* Vor dem Versand erfolgt ein JSON-Backup. Die AppID, TargetJobID, EResult, veraltete Daten und abgelehnte Felder werden geprüft. Zusätzlich wird der Zielzustand frisch über die Bot-Sitzung gelesen. Ohne passende Antwort und bestätigten Zielwert gibt es keine Erfolgsmeldung. Lokales Undo ändert Steam nicht.
* Getestet mit synthetischen Statistikdaten und deaktivierten Bots. Für den isolierten Test `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser -SteamKit` verwenden. Der Browser simuliert angemeldete Konten. Es wurde kein echter Steam-Schreibvorgang ausgeführt.

## Separater Steamworks-Publisher-Modus

**Normale ASF-Bots bleiben im Lesemodus.** Der in ASF 7.0.0.12 gelieferte Player-Dienst bietet die verwendeten Leseoperationen. Interne SteamKit-Nachrichten sind keine dokumentierte Berechtigung, fremde Spiele zu ändern. Valves [ISteamUserStats im Spiel](https://partner.steamgames.com/doc/api/ISteamUserStats) erfordert den passenden Spielkontext. Die serverseitige [Web-API SetUserStatsForGame](https://partner.steamgames.com/doc/webapi/ISteamUserStats#SetUserStatsForGame) ist dem Publisher der App vorbehalten. Ein persönlicher Steam-Web-API-Key reicht nicht aus.

### Voraussetzung für Publisher

Die Option ist ausschließlich für einen gesicherten, vom Publisher betriebenen Server gedacht. Den Schlüssel niemals an Spieler verteilen, in ASF.json, die Plugin-Dateien, den Browser oder einen Chat eingeben. Nur vertrauenswürdige Plugins und Administratoren auf dem Server zulassen. ASF-IPC vollständig absichern, einschließlich der nativen Owner-Schnittstelle /Api/Command. Für Remote-Zugriffe TLS und Zugriffsbeschränkungen verwenden. Die Steam-POST-Route verlangt den Authentication-Header und X-ASFAM-Request. Für setstat ist zusätzlich HTTPS oder Loopback erforderlich. Bei aktivem IPC ohne IPCPassword deaktiviert sich der Publisher-Adapter.

Konfiguration über die Prozessumgebung des Servers, anschließend ASF neu starten. Ohne Konfiguration bleibt der Adapter aus.

* `ASFAM_PUBLISHER_KEY_<AppID>` enthält den für diese App autorisierten Publisher-Schlüssel aus dem serverseitigen Secret-Management. Die Übertragung an Valve erfolgt per [x-webapi-key](https://partner.steamgames.com/doc/webapi_overview/auth).
* `ASFAM_PUBLISHER_POLICY` enthält ein JSON-Array mit genau einem Eintrag pro Kombination aus AppID, Botname und SteamID64. Die Felder Achievements und Statistics listen die freigegebenen API-Namen des Spiels auf. Keine Wildcards. Die Freigabe ersetzt keine Steam-Berechtigung.
* Beispiel für die Struktur mit fiktiven Daten und nur einer Statistik:

```json
[{"App":123456,"Bot":"QA","SteamId64":"76561198000000000","Achievements":[],"Statistics":["score"]}]
```

Für eine nicht leere Achievement-Liste sind zusätzlich zwei unterschiedliche, für die jeweilige App vom Publisher geprüfte uint32-Werte `UnlockValue` und `ResetValue` erforderlich. Valve beschreibt den Parameter als uint32 und dokumentiert dort keine allgemein garantierte Zuordnung für Freischalten und Zurücksetzen. Das Plugin nimmt keine Wertzuordnung an. Ohne bestätigte Zuordnung die Liste leer lassen. Statistiken sind auf nichtnegative Int32-Zielwerte bis 2147483647 begrenzt. Float, Durchschnittsraten, unbekannte Typen, beliebige Zeitstempel und ein globales Zurücksetzen aller Statistiken sind ausgeschlossen. [Spielregeln und servergebundene Felder](https://partner.steamgames.com/doc/features/achievements) müssen beachtet werden.

### Commands und Webinterface

Die Steam-Commands erfordern ASF Owner. Mit `!ach help steam` die Syntax anzeigen. Die folgenden IDs und Namen sind Beispiele.

| Befehl | Wirkung |
| --- | --- |
| `!ach support 123456` | Lokale Freigabe prüfen, keine Schreibprobe bei Valve |
| `!ach unlock 123456 WIN FIRST` | Freischaltungen vorbereiten |
| `!ach reset 123456 WIN` | Einzelnes Achievement zurücksetzen, zunächst Vorschau |
| `!ach setstat 123456 3 14 4 25` | Zwei StatID/Wert-Paare vorbereiten |
| `!ach bot QA confirm <Code>` | Vorschau für diesen Bot einmal bestätigen |

Im Browser die gewünschten Achievements markieren oder bei Statistiken neue Werte auf der aktuellen Seite eintragen. Bis zu 100 Achievements oder 50 Statistiken pro Vorgang. Jeder Eintrag muss für die Aktion geeignet sein. Eine Auswahl mit bereits erreichten Zielwerten wird abgelehnt.

Die neuen Endpunkte unter `/Api/ASFAchievementManager/Bots/{bot}/Games/{app}` sind `GET Permissions` und `POST Steam/{operation}`. Operationen unlock, reset und setstat empfangen SteamId64 und Arguments als String-Array im Format der Commands ohne AppID. Die Antwort enthält Message und Ticket. Für confirm ist Arguments ein Array mit genau diesem Ticket und Confirm muss true sein.

Die jeweils letzte Vorschau pro Bot ist zwei Minuten gültig und an Bot, Konto, Kanal und App gebunden. Vor dem Schreiben werden die Daten frisch abgerufen, mit der Vorschau verglichen und zusammen mit einem ausstehenden Verlaufseintrag gesichert. Nach der Anfrage liest der Bot die Werte ohne Cache erneut. Eine fehlende oder verspätete Bestätigung bleibt als Fehler sichtbar. Teiländerungen sind möglich. Bei Fehlern zuerst den echten Status prüfen. Es gibt keine automatischen Wiederholungen und kein Steam-Undo. Lokales Undo und Restore verändern weiterhin ausschließlich lokale Daten.

Die Tests verwenden simulierte Antworten und einen lokalen HTTP-Testadapter. Die echte Publisher-API wurde weder mit Schlüsseln noch mit produktiven Konten getestet. Der IPC-Test muss in einer Umgebung ohne aktive Publisher-Freigaben laufen.


## 0.16.0 – Minimalabfrage und optionale Nullinitialisierung

Bei übereinstimmend leeren Standardantworten für Portal 2 wird ClientGetUserStats wie bei [CatPoweredPlugins](https://github.com/CatPoweredPlugins/ASFAchievementManager/blob/main/ASFAchievementManager/AchievementHandler.cs) mit Spiel- und Steam-ID ohne CRC und Schemaversion angefragt. Bestätigte Rohwerte mit passender CRC und identischem Schema haben Vorrang. Die Diagnose unter Statistiken zeigt die Minimalabfrage separat.

Die optionale Einstellung im vorhandenen Abschnitt der ASF.json ist standardmäßig aus. Bei Aktivierung gilt sie für alle freigegebenen Bots der Instanz. Beispiel für den deaktivierten Zustand

```json
{
  "ASFAchievementManager": {
    "SteamKitApps": [620],
    "AssumeZeroForPortalWake": false
  }
}
```

Nur bei `true`, 0/51, passenden leeren Standardantworten, leerer Minimalabfrage und leeren CRC-Gegenproben ist die Ausnahme für Weckruf in Feld 0, Bit 1 möglich. Die einzige zulässige Lücke ist Bit 0. Die Schutz- und Schema-Prüfungen bleiben aktiv. **Ein gesetztes Bit 0 könnte verloren gehen.** Ein Backup kann einen unbekannten Rohwert nicht wiederherstellen. Vorschau und Bestätigung prüfen die Daten getrennt.

Die ASF-Owner-Befehle benötigen keinen Web-Proxy. HTTP überträgt Passwort und Befehle unverschlüsselt. Die Befehle `!ach bot Exadious support 620` und `!ach bot Exadious unlock 620 ACH.SURVIVE_CONTAINER_RIDE` prüfen bzw. erstellen eine Vorschau. Erst eine separate Bestätigung sendet Daten an Steam.

## 0.15.0 – CRC-Gegenprobe und HTTPS hinter NGINX Proxy Manager

Bei zwei übereinstimmenden leeren Antworten für Portal 2 wiederholt die Statistikansicht beide Leseabrufe einmal mit der abweichenden lokalen Statistik-CRC 0xFFFFFFFF. Das ist eine experimentelle Prüfung auf eine mögliche Cache-Antwort. Das Protokoll garantiert damit keinen vollständigen Abruf. Die Diagnose zeigt Bit 0 nur bei expliziter Feld-ID und Wert in beiden Gegenproben, übereinstimmendem Schema und passender Versionsprüfung. Diese Antworten bleiben getrennt von Freigaben, Backups und Schreibaufträgen.

### HTTPS einrichten

1. Einen internen DNS-Namen mit passendem vertrauenswürdigem Zertifikat verwenden. Proxy Host nur für die vorgesehenen Clients im LAN oder VPN zugänglich machen. Keine öffentliche Freigabe der ASF-Verwaltung oder des NPM-Adminports.
2. NPM an ASF weiterleiten. In einem dedizierten Docker-Netz kann der ASF-Dienstname mit internem HTTP-Port 1242 genutzt werden. Das Backend nur innerhalb eines geschützten Netzes betreiben. Websockets einschalten, Zertifikat auswählen und Force SSL aktivieren. IPC-Passwort beibehalten.
3. Die [ASF-IPC-Dokumentation](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) beschreibt Kestrel.KnownNetworks in IPC.config. Nur die tatsächliche feste Quelladresse des exklusiven Proxy-Peers als /32 bzw. /128 ergänzen. Keine gemeinsam genutzte NAT-Adresse, kein pauschales Docker- oder LAN-Subnetz vertrauen. Konfiguration erst nach Prüfung der Netzwerkzuordnung anwenden.
4. NGINX muss Host, X-Forwarded-For und X-Forwarded-Proto korrekt setzen. Am TLS-Endpunkt das Protokoll aus dem tatsächlichen Verbindungsschema übernehmen. Vom Client vorgegebene Protokollangaben dürfen die Entscheidung nicht beeinflussen. Bei eigener NGINX-Konfiguration die wirksamen Direktiven der Proxy-Location prüfen.
5. Über die HTTPS-Adresse unter /ASFAchievementManager/ die Einstellungen öffnen. „ASF erkennt HTTPS“ bestätigt die serverseitige Erkennung. Wer ausschließlich HTTPS zulassen möchte, muss den direkten HTTP-Zugriff am Netzwerk oder Proxy sperren. ASF-Kommandos und andere IPC-Endpunkte zusätzlich durch Netzwerkregeln absichern.

## 0.14.0 – Portal 2 und Bit 0

Im geprüften Schema sind in Feld 0 die Bits 1 bis 31 Achievements zugeordnet. Bit 0 fehlt in der Zuordnung. Über seine Bedeutung oder seinen Wert sagt das Schema nichts aus. Die [Weckruf-Vorschau](Weckruf-Vorschau.md) zeigt beide möglichen Ergebnisse getrennt. Ohne Rohwert bleibt die Erstfreischaltung für diese Maske gesperrt. Eine fehlende oder doppelte Statistik-ID verhindert die Schreibfreigabe. Bei explizitem Rohwert erhält die bestehende Bitoperation alle Nachbarbits.

## 0.13.0 – Experimentelle Erstfreischaltung über die ASF-Bot-Sitzung

Die einzige Ausnahme von der Rohwertpflicht gilt für „Weckruf“ in Portal 2 mit aktiver SteamKit-Freigabe. Zwei leere Antworten mit gleicher Schema-Datei und expliziter CRC 0, genau 0/51, eindeutige Namen und eine vollständige Zuordnung aller 32 Bits des Zielblocks sind erforderlich. Schutzmerkmale, Fortschrittsregeln oder abweichende Startwerte im Block sperren die Erstfreischaltung. Der Ausgangswert ist abgeleitet. Die Annahme durch Steam wurde nicht live geprüft.

1. Als ASF-Owner mit `!ach bot Exadious support 620` die Voraussetzungen ohne Schreibprobe prüfen. Das Plugin zeigt den Befund auch auf der Achievement-Seite. Die bisherige Simulation bleibt separat.
2. Mit `!ach bot Exadious unlock 620 ACH.SURVIVE_CONTAINER_RIDE` eine Vorschau für die Bot-Sitzung anfordern. Die Vorschau schreibt nichts. Die Webvorschau erfordert eine separate Bestätigung im selben Transportmodus.
3. Nur bei gewünschter echter Änderung innerhalb von zwei Minuten den ausgegebenen Bestätigungsbefehl im selben Kanal verwenden. Dann liest ASF die Daten erneut und prüft zusätzlich den Schema-Hash. Erst nach erfolgreicher Prüfung und lokalem Backup wird ein einzelner Block gesendet. Ein Backup kann die Steam-Änderung nicht automatisch rückgängig machen.
4. Bei fehlender Bestätigung den Zustand vor jedem weiteren Versuch erneut prüfen. Der Gesamtfortschritt allein gilt nicht als Erfolgsnachweis.

## 0.12.0 – Schreibfreie Vorschau für Weckruf

Unter Portal 2 → Achievements erscheint „Schreibfreie Vorschau · Weckruf“, wenn beide Statistikantworten übereinstimmend leer sind und Steam ausdrücklich null Freischaltungen bei passender Gesamtzahl meldet. Der bestehende IPC-Leseendpunkt liefert dann zusätzlich `Preview`. Bei vollständiger und eindeutiger Zuordnung aller Achievement-Namen zeigt die Ansicht Feldnummer, Bitposition und Masken. Sonst bleibt es bei der Fortschrittsvorschau.

Die Simulation enthält keinen vollständigen Zielrohwert. Unbelegte Bits bleiben unbekannt. Die Vorschau lässt sich nicht bestätigen und erzeugt weder einen Schreibauftrag noch einen Backup-Eintrag.

## 0.11.0 – Lokale Startwertvorschau

Wenn beide Abfragen erfolgreich sind, das binäre Schema bytegleich ist, beide Statistik-CRCs ausdrücklich null sind und weder Statistikeinträge noch Achievement-Blöcke vorliegen, berechnet der Manager eine schreibgeschützte Vorschau. Diese Bedingungen sind eine Vorsichtsmaßnahme des Plugins. Sie beweisen keinen neuen Spielstand.

Für Int32, Float und AvgRate gilt der [Steamworks-Startwert für neue Spieler](https://partner.steamgames.com/doc/features/achievements). Ohne Vorgabe gilt null. Ungültige Angaben und unbekannte Typen bleiben offen. Bei AvgRate wird nur der angezeigte Zahlenwert berücksichtigt. Das Plugin rekonstruiert keine Zeit- oder Gewichtungsdaten.

Dashboard und Statistikbefehl kennzeichnen die Herkunft. IPC liefert dafür `InitialValue` und `InitialSource` (Schema oder ImplicitZero). `Value` und `Raw` bleiben bei fehlenden Kontowerten leer. Startwerte gelangen weder in Backups noch in Steam-Schreibvorgänge. Es entstehen keine Achievement-Bitfelder.

## 0.10.0 – SteamKit2-Diagnose und Freigabeprüfung

Unter Statistiken die SteamKit2-Diagnose aufklappen. Der IPC-Wert `Diagnostics` zeigt die Antworten vor der Zusammenführung. Die Übersicht enthält Schema-Größe, Statistik-CRC, Anzahl der Felder und expliziten Nullen sowie bis zu 256 IDs mit hexadezimalen Rohwerten pro Antwort. „fehlt“ bedeutet, dass das Wertfeld im Protobuf fehlt. Bei vollständigen Daten entfällt die zweite Abfrage. Die Diagnose gehört zum zwischengespeicherten Statistikbericht. Sie enthält persönliche Spielstände und sollte nicht öffentlich geteilt werden.

[SAM](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) verwendet das lokale Steam-Schema und fragt Werte nach Namen beim Steam-Client ab. ASF liest die übermittelten Daten der Bot-Sitzung. Ein leerer Bericht belegt weder einen bestimmten Spielstand noch eine Schreibberechtigung.

Für SteamKit-Freigaben werden ergänzende Werte nur bei passender App, erfolgreicher Antwort, identischem binärem Schema, gleicher vorhandener Statistik-CRC und widerspruchsfreien Werten berücksichtigt. Aus Gesamtfortschritt oder Standardwerten entsteht keine Freigabe. Die Oberfläche nennt fehlende Konfiguration und ungeschützten Transport separat. Installation allein aktiviert keine Schreibrechte.

## 0.9.0 – Unvollständige Statistikantworten

Bei fehlenden Statistik-IDs fragt das Plugin auch dann über ClientGetUserStats nach, wenn die erste Antwort bereits Achievement-Bitfelder oder einzelne Zahlen enthält. Es ergänzt fehlende Werte pro ID. Eine ausdrücklich gemeldete Null bleibt erhalten.

Die 118 Felder im Portal-2-Schema beschreiben mögliche Statistiken. Wie viele davon Steam für ein bestimmtes Konto liefert, kann variieren. Dashboard und Befehl zeigen für fehlende Werte „Kein Kontowert“ und, soweit bekannt, den [Steamworks-Startwert](https://partner.steamgames.com/doc/features/achievements). Solche Felder bleiben schreibgeschützt und werden nicht als Kontowerte gesichert.

## 0.8.0 – Spielebilder und fehlende Nutzerdaten

In der Bibliothek und bei zuletzt bearbeiteten Apps lädt der Browser das Steam-Titelbild anhand der AppID. Bei einem Ladefehler versucht er das zweite Steam-CDN, danach bei verfügbarem Icon-Hash das Spielsymbol. Zuletzt erscheinen Initialen oder die AppID. An shared.akamai.steamstatic.com und cdn.cloudflare.steamstatic.com gehen die Bildanfragen ohne Referrer oder IPC-Passwort. Bei gesperrten CDNs kann die Darstellung abweichen.

Für Lesezugriffe muss SteamKitApps nicht aktiviert werden. Die Definitionen aus GetGameAchievements werden zuerst mit GetUserAchievements verknüpft. Bei Lücken liest das Plugin im Spielschema die Zuordnung von Achievement-API-Namen zu Statistikbits. Fehlen Rohwerte oder Schema in GetUserStats, versucht es zusätzlich die lesende SteamKit2-Nachricht ClientGetUserStats. Nur eine passende Antwort für dieselbe Sitzung und App wird verwendet.

Bleiben Zustände offen, kann GetAchievementsProgress bei exakt passender Gesamtzahl und eindeutigem Ergebnis helfen. Ein Beispiel sind 0 bestätigte Freischaltungen bei 51 Definitionen und 51 gemeldeten Achievements. Bei einem nicht eindeutig aufteilbaren Fortschritt bleiben die betroffenen Felder unbekannt. Die Oberfläche kennzeichnet ergänzte Zustände. Eine reine Fortschrittszahl erzeugt weder Freischaltzeiten noch eine Schreibbestätigung.

Eine leere Statistikseite unterscheidet reine Achievement-Schemata, definierte Felder ohne Spielerwerte und fehlende Daten. Das Plugin erfindet keine Statistikwerte. Nach Installation von DLL und www ASF neu starten und die Webseite neu laden. Mit einem angemeldeten Bot die AppIDs 620 und 108710 öffnen, Statusquellen und Statistikhinweise prüfen. Der Release wurde mit synthetischen Kontodaten getestet. Die Bildtests verwenden die echten Steam-CDNs.

## 0.24.0 – Restzeit und Wiederverbindung

Während einer Wartephase speichert das Plugin alle 30 Sekunden die Restzeit im bisherigen Zeitplan. Bei einer regulären Pause wird der aktuelle Rest gespeichert. Bei einem abrupten Abbruch gilt der letzte erfolgreiche Speicherstand. Offlinezeit zählt nicht. Auch eine Restzeit unter zwei Minuten bleibt erhalten. Alte Pläne sind lesbar, enthalten vor dem Update aber keine regelmäßigen Zwischenstände. Bei Speicherfehlern pausiert der Auftrag. Die Bot-Anmeldung bleibt Aufgabe von ASF bzw. des Schedulers.

Bei vorübergehenden Lesefehlern wartet die Automatik 5, 10 und 20 Sekunden vor weiteren Versuchen. Sie markiert den bevorstehenden Versand dauerhaft. Bei einem unklaren Schreibergebnis oder einem Abbruch nach dieser Markierung prüft sie Steam erneut. Bleibt der Erfolg gesperrt oder unklar, hält der Auftrag an. Es gibt keinen automatischen zweiten Versand. Bereits anderweitig freigeschaltete Ziele entfallen beim nächsten Abgleich. Zusätzliche gesperrte Ziele außerhalb der Bestätigung erfordern eine neue Planung.

Das Dashboard prüft die IPC-Verbindung alle 15 Sekunden. Bei Ausfällen steigt die Wartezeit von 2 auf maximal 30 Sekunden. Änderungen werden nicht automatisch wiederholt. Eine abgelaufene Anmeldung erfordert das IPC-Passwort. Bei einer abweichenden Pluginversion erscheint eine Schaltfläche zum Neuladen. Beim ersten Wechsel von einer älteren Oberfläche vollständig neu laden.

Die aktive Historie wird bei über 2.000 Einträgen oder ab 4 MiB mit mehr als 100 Einträgen geteilt. Ältere Einträge liegen als history-*.json im Kontoordner auf dem NAS. Der Dashboard-Verlauf, Export und die neuen Sicherungen verwenden die aktive Historie. Historienarchive separat sichern, sie werden nicht automatisch gelöscht. Ausstehende Dateilöschungen werden beim nächsten Speichern erneut versucht. Das Dashboard zeigt ihre Anzahl und den Altbestand über 20 Sicherungen an.

## 0.22.0 – Suche, Sprache und Darstellung

Unter Spiele aktualisiert sich die Trefferliste 180 Millisekunden nach der letzten Eingabe. Eingabetaste und Suchbutton bleiben verfügbar. Die Kopfzeile verwendet das Steam-Bild des ausgewählten Spiels mit demselben Ersatzbild wie in der Bibliothek.

Unter Einstellungen gibt es Deutsch, Englisch, Russisch und Französisch sowie 14 Farbpaletten mit Vorschau. Die Auswahl wird für die jeweilige Dashboard-Adresse im Browser gespeichert. Das Datumsformat und die Zeitzone bleiben separat einstellbar. Steam-Inhalte und Meldungen des Servers behalten ihre ursprüngliche Sprache.

Beim Update das vollständige www-Verzeichnis einschließlich languages.js und themes.css übernehmen und offene Dashboard-Tabs vollständig neu laden.

## 0.21.0 – Warteschlange

Auf dem Dashboard und unter Achievements zeigt die aufklappbare Warteschlange alle ausstehenden Schritte des bestätigten Auftrags in ihrer Reihenfolge. Die erste Zeile hebt den nächsten Erfolg hervor. Die Zeiten sind frühestmögliche Termine und verschieben sich bei verzögerten Bestätigungen. Bei einer Pause zeigt jede Zeile die Wartezeit ab Wiederaufnahme. Die Anzeige aktualisiert sich alle 15 Sekunden. Bestätigte Schritte entfallen, der Fortschrittszähler bleibt sichtbar. Die Anzeige liest ausschließlich den lokalen Zeitplan.

## 0.20.0 – Automatische Wiederaufnahme

Ab 0.20.0 speichert das Plugin bestätigte Zeitpläne pro Bot unter `config/ASFAchievementManager/automatic/`. Dieses Verzeichnis im Container dauerhaft einbinden und vor fremden Schreibzugriffen schützen. Ein alter Auftrag aus 0.19.0 muss einmal neu geplant und bestätigt werden.

Wenn der Scheduler den Bot stoppt oder die Verbindung abbricht, pausiert der Auftrag. Erst nach erneuter Anmeldung desselben Bots mit derselben SteamID prüft das Plugin die aktuellen Zustände und Freigaben. Es überspringt inzwischen erreichte Erfolge. Fehlende Bitfelder, unbekannte Zustände oder neu gesperrte Erfolge außerhalb des Restplans halten den Ablauf an. Der Scheduler bleibt für den Botstart zuständig.

Die Offlinezeit zählt nicht zur Wartezeit. Bis einschließlich 0.23.0 blieben nach der Anmeldung mindestens zwei Minuten bis zum nächsten Schritt und bei einem abrupten Abbruch begann das Intervall erneut. Ab 0.24.0 gilt die gespeicherte Restzeit. Es gibt keine nachgeholten Freischaltungen in Serie. Dashboard und Achievements zeigen Pausengrund, Fortschritt und den nächsten Termin. „Automatik stoppen“ beendet den Auftrag auch offline dauerhaft. Bei einem Speicherfehler vor einem Neustart den gespeicherten Zustand prüfen.

### Automatischer Zeitplan

Unter Achievements → Legit Game Unlock → Automatischen Zeitplan prüfen werden alle noch gesperrten Erfolge mit frühestem Zeitpunkt angezeigt. Für Portal 2 kann die Eingabe leer bleiben. Sonst zwei bis fünf fremde öffentliche SteamID64 mit vollständigen Zeitstempeln verwenden. Die manuelle Auswahl begrenzt den Zeitplan nicht. Die Vorschau verfällt nach fünf Minuten. Erst „Automatik starten“ autorisiert alle aufgeführten Änderungen. Ein laufender Auftrag bleibt bei geschlossenem Browser aktiv. Unter Achievements erscheinen Status und „Automatik stoppen“. Ein bereits gesendeter Schritt kann noch abgeschlossen werden.

Die Reihenfolge folgt den Vergleichsrängen. Für jedes Achievement wird je Profil der Abstand zum vorigen Zeitpunkt auf 2 bis 45 Minuten begrenzt. Der erste Rang erhält 2 Minuten. Aus den begrenzten Abständen wird der Median gebildet. Vor Überschreiten von zwei Stunden kumulierter Abstände wird eine zusätzliche Stunde eingeplant. Die Abstände sind Schätzungen inklusive möglicher Pausen, keine gemessenen Spielzeiten. Bereits erreichte Schritte entfallen. Wartezeiten beginnen nach Bestätigung des vorherigen Schritts. Die Funktion startet kein Spiel und ändert keine Zeitstempel.

Nur für SteamKit mit vorhandenen Bitfeldern und vollständigen Freigaben. Maximal ein aktiver oder pausierter Auftrag pro Bot. Bei einem Prüf- oder Schreibfehler Steam und Verlauf prüfen, dann neu planen. Jeder Schritt verwendet die bestehende Vorschau, Backup und Steam-Rückprüfung. HTTP ausschließlich in vertrauenswürdigen Netzen verwenden.

IPC über POST Bots/{bot}/Games/{app}/Automatic/{actionName} mit Authentication, X-ASFAM-Request 1 und LocalOperation. preview erhält die Profil-IDs in Arguments. start benötigt das einmalige Ticket in Arguments und Confirm=true. status und stop erhalten leere Arguments. Für Version 1.0.0 gelten folgende Werte. Der Pfad enthält bei Änderungen an der Warteliste die App-ID des aktuellen Auftrags.

| Aktion | Arguments | Confirm |
| --- | --- | --- |
| preview | Vergleichsprofile als Liste | false |
| start | Einmaliges Ticket der Vorschau | true |
| status, pause, stop | Leere Liste | false |
| resume, stopQueue | Leere Liste | true |
| earlier, later, remove | App-ID des wartenden Spiels als Zeichenkette | true |

`stopQueue` beendet auch die wartenden Spiele. Für einen reinen Statusabruf bei App 620 an `/Api/ASFAchievementManager/Bots/{bot}/Games/620/Automatic/status` senden und die Konto-ID durch die Zeichenkette aus `Bots` ersetzen.

```json
{"SteamId64":"<SteamID64>","Arguments":[],"Confirm":false}
```

Der Zeitplan-Controller akzeptiert maximal 2048 Byte pro Anfrage. Bei einem Kontowechsel die Bot-Liste neu laden. `Notices` in der Bot-Antwort enthält verfügbare Meldungen mit `Id`, `Utc`, `App`, `Kind` und optionalem `Detail`. Bei alten Zeitplänen kann das Feld fehlen.

## 0.18.0 – Portal 2 und Legit Game Unlock

Im bestehenden Abschnitt `ASFAchievementManager` der ASF.json kann `"AssumeZeroForPortalMissingBlocks": true` ergänzt werden. Standard ist false. App 620 muss in SteamKitApps stehen. Nach einem Neustart wird der fehlende Bereich nur bei übereinstimmenden Rohdaten für Feld 0, passender Zuordnung von 31 und 20 Einträgen, ungeschützten Zielfeldern und passendem Fortschritt freigegeben. Die frühere Option AssumeZeroForPortalWake bleibt unabhängig.

Das Plugin schreibt beim Start keine Nullwerte. Eine Einzel- oder Mehrfachvorschau zeigt die Zielmasken. Erst die bestätigte Freischaltung übermittelt die betroffenen Felder. Für bislang fehlende Felder ist Null eine Annahme. Unbekannte Bits können verloren gehen und sind nicht aus dem Backup rekonstruierbar. Nach Eingang echter Werte gelten die regulären Freigaben. Die strenge Steam-Kontrolle überschreibt den Anzeigecache nicht mehr.

Unter Achievements den Bereich „Legit Game Unlock“ öffnen. Für Portal 2 das Eingabefeld für die mitgelieferten Vergleichsdaten leer lassen. Alternativ für beliebige Spiele zwei bis fünf fremde öffentliche SteamID64 eingeben. Die lesende IPC-Route `POST Bots/{bot}/Games/{app}/Order` erwartet ein JSON-Array von Zeichenketten und X-ASFAM-Request 1. Sie ruft Profile über SteamKit2 ab. Vollständige Zeitstempel und übereinstimmende IDs sind erforderlich. Verdeckte Profile, lückenhafte Listen und durchgehend identische Zeitstempel liefern keine Empfehlung.

Die Ansicht sortiert nach mittlerem Rang, dann nach maximalem Rang und API-ID. Gleichzeitige Freischaltungen teilen sich einen Rang. Dies ist eine Empfehlung ohne Garantie für Story- oder Koop-Voraussetzungen. Der nächste noch gesperrte Erfolg erhält eine eigene Vorschau. Unbekannte Zustände und fehlende Freigaben stoppen den Ablauf. Nach Bestätigung die Reihenfolge erneut anzeigen. Die Einzelaktion bleibt verfügbar. Für den Zeitplan ab 0.19.0 siehe oben. Rückdatierungen sind nicht möglich.

[completionist.me](https://completionist.me/steam/app/620) lieferte die zwei Profilreferenzen. Für [Profil A](https://steamcommunity.com/profiles/76561199187837267/stats/Portal2/?tab=achievements) und [Profil B](https://steamcommunity.com/profiles/76561199528091136/stats/Portal2/?tab=achievements) wurden jeweils 51 eindeutige freigeschaltete IDs mit Zeitstempeln auf Steam Community ausgewertet. Das Plugin enthält nur Ränge, Achievement-IDs und ab 0.19.0 anonymisierte Zeitabstände.

## 0.17.1 – Achievement-Auswahl über HTTP

Unter Achievements bis zu 100 freigegebene Einträge mit gleichem Status markieren, „Auswahl freischalten“ oder „Auswahl zurücksetzen“ wählen und die Vorschau prüfen. Erst „Jetzt ändern“ bestätigt den Vorgang. Eine Vorschau ist zwei Minuten gültig. Die Freigaben pro Spiel und die Prüfung der Steam-Rohwerte gelten weiterhin.

HTTP ist für diese Aktionen standardmäßig auf allen erreichbaren ASF-IPC-Adressen verfügbar. Es gibt keine zusätzliche Netzfilterung im Plugin. IPC-Passwort und Befehle sind mitlesbar und manipulierbar. Zugriff auf vertrauenswürdige Geräte begrenzen und HTTP nicht öffentlich zugänglich machen. HTTPS bleibt unterstützt.

# Änderungsverlauf · Exadious Achievement Manager

[English](CHANGELOG.md) · **Deutsch** · [Русский](CHANGELOG.ru.md) · [Français](CHANGELOG.fr.md)

[README](README.de.md) · [Handbuch](docs/Handbuch.md) · [GitHub Releases](https://github.com/Exadious/Exadious-Achievement-Manager/releases)

Die Einträge fassen die dokumentierten Änderungen in absteigender Versionsfolge zusammen. Frühere Entwicklungsstände sind hier auch dann aufgeführt, wenn es dafür kein eigenes GitHub-Release gibt.

## [1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0)

[Umstellung auf EXAAchievementManager](docs/Handbuch.md#umstellung-auf-exaachievementmanager)

`ASFAchievementManager` → `EXAAchievementManager`

Beende ASF und sichere das Plugin und den gesamten config-Ordner. Entferne das alte Plugin aus dem Suchpfad. Benenne den bisherigen Datenordner unter config und den Schlüssel in ASF.json in die neue Kennung um. Alte Namen werden einzeln unterstützt. Doppelte Ordner oder Schlüssel deaktivieren das Plugin. Aktualisiere Lesezeichen und IPC-Clients. Mache die Umbenennung vor einem Rollback rückgängig.

## [1.0.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0)

- Der neue Produktname **Exadious Achievement Manager** erscheint in ASF, IPC, Browser und Dashboard. DLL, Konfigurationsschlüssel, Datenpfad und Webadressen bleiben kompatibel.
- Bei blockiertem Browserspeicher bleiben Einstellungen im Tab nutzbar. Ungültige Datumsformate und Seitengrößen fallen auf Standardwerte zurück.
- Die vier Dashboard-Sprachen enthalten zusätzliche Meldungen für Neustart, Verbindungsabbruch und Speicherfehler. Ein automatischer Test prüft 391 Spracheinträge.
- Die Dokumentation enthält jetzt Schnellstart, Update, Rückwechsel und Fehlersuche.

## 0.32.0

Startseite, Listenansicht, Diagrammzeitraum und Uhrzeit lassen sich pro Browser festlegen. Dazu kommen kompakte Abstände, reduzierte Bewegung und ein optionales Bergmotiv.

## 0.31.0

Die Glocke zeigt die letzten 50 Automatikmeldungen mit Wichtigkeitsfilter und lokalem Lesestand.

## 0.30.0

Mehrere Spiele lassen sich pro Bot einreihen, verschieben und entfernen. Der nächste Auftrag beginnt nach dem Abschluss des vorherigen Spiels.

## 0.29.0

Backup-Prüfung, Filter, verknüpfte Verlaufseinträge und JSON-Downloads ergänzt.

## 0.28.0

Dashboard um Bibliotheksstatistiken, Fortschrittsring und Diagramme für 7 oder 30 Tage erweitert.

## 0.27.0

Achievement-Details, globale Freischaltquoten und Filter für Seltenheit, Sichtbarkeit und DLC ergänzt.

## 0.26.0

Spielebibliothek mit responsiven Kacheln und gespeicherter Listenansicht eingeführt. Die Warteschlange behält ihre Scrollposition beim Schrittwechsel.

## 0.25.0

Eigene Automatisierungsseite mit Countdown, manueller Pause und bestätigter Fortsetzung eingeführt.

## 0.24.0

Restzeitsicherung alle 30 Sekunden, Wiederverbindung zum Dashboard und begrenzte Wiederholungen bei Lesefehlern ergänzt.

## 0.23.0

Sicherungen lassen sich manuell löschen. Die Aufbewahrung ist auf 20 Sicherungen je Bot und Steam-Konto begrenzt.

## 0.22.0

Live-Suche, Spielebilder in der Kopfzeile, vier Sprachen und 14 Farbpaletten eingeführt.

## 0.21.0

Die Warteschlange zeigt einzelne Achievements, Abstände und frühestmögliche Freischaltzeiten.

## 0.20.0

Gespeicherte Zeitpläne werden nach Scheduler-Pausen und ASF-Neustarts nach einer Steam-Prüfung fortgesetzt.

## 0.19.0

Automatische Zeitpläne mit Vorschau und zeitlichen Abständen aus Vergleichsprofilen eingeführt.

## 0.18.0

Legit Game Unlock ermittelt eine Reihenfolge aus Vergleichsprofilen. Optionale Initialisierung weiterer fehlender Portal-2-Bitfelder ergänzt.

## 0.17.1

Ausgewählte Achievements lassen sich über HTTP nach Vorschau und Bestätigung ändern. HTTP überträgt die Zugangsdaten unverschlüsselt.

## 0.16.0

Alternative Statistikabfrage und konfigurierbare Nullinitialisierung für Portal 2 eingeführt.

## 0.15.0

CRC-Gegenprobe und Erkennung von HTTPS hinter einem Reverse Proxy ergänzt.

## 0.14.0

Schutzprüfung für das unbelegte Bit 0 im Portal-2-Schema angepasst.

## 0.13.0

Experimentelle Erstfreischaltung von „Weckruf“ über die ASF-Bot-Sitzung eingeführt.

## 0.12.0

Schreibfreie Vorschau für „Weckruf“ ergänzt.

## 0.11.0

Lokale Startwertvorschau für leere Statistikdatensätze hinzugefügt.

## 0.10.0

SteamKit2-Diagnose und Prüfung der Schreibfreigaben hinzugefügt.

## 0.9.0

Zusätzliche Abfrage für unvollständige Statistikantworten eingeführt.

## 0.8.0

Spielebilder und eine differenzierte Anzeige fehlender Nutzerdaten ergänzt.

## 0.2.0

Lesebefehle für die Spielebibliothek, Suche, Achievements und Statistiken eingeführt.

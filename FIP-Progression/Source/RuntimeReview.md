# Prüfung des installierten FIP-Progression-Codes

Grundlage waren die drei installierten DLLs von FIP Progression einschließlich Landwirtschaft, Forschungsspeicherung, Warteschlange/Entdeckungen, Darstellung und optionaler Interaction-Bubbles-Integration. Der Quellstand unter `Source` wurde daraus gewonnen. Externe Entwicklungs- oder Uploadkopien wurden nicht als Vorlage übernommen.

## Ergebnis und Änderungen

| Fund | Änderung |
| --- | --- |
| Zweifacher harter Abbruch bei mehr als zehn direkten Forschungskindern | Mengenbegrenzung entfernt. Der optionale Bericht beschreibt die tatsächlichen Kinderzahlen. |
| Balance-/Katalogprüfungen und Exporte mitten im normalen Aufbau | In einen ausdrücklich aktivierten Entwicklungslauf hinter den Aufbau verschoben; jeder Prüfschritt wird einzeln aufgefangen. |
| Dasselbe Entfernen redundanter Eltern direkt zweimal hintereinander | Ein Durchlauf entfernt. |
| Diagnose-Zeilen und vollständige Katalogexporte trotz normalem Spielstart | Im normalen Aufbau entfernt. |
| Zwei ResearchManager-Patches, die ausschließlich Entwickler-Logs erzeugten, und unbenutzter Emergence-Erzeuger | Aus der kompilierten Spielfassung entfernt. |
| Bei jeder Abfrage zusätzlicher Freischaltungen vollständige Suche durch Pflanzen und Rezepte | Ein Index pro Definitionsstand; Invalidierung nach dem Aufbau/Neuladen und automatische Aktualisierung bei hinzugefügten Definitionen. |
| Einfache Elternzuweisung konnte einen durch andere Mods entstandenen Rückweg übersehen | Prüfung auf einen bestehenden Rückweg vor dem Hinzufügen von Elternkanten ergänzt. |
| Ruinenbeute griff auch auf eine leere Saatgutliste zu | Leere optionale Listen werden übersprungen; bestehende Beute bleibt bestehen. |
| Ein älterer Spielstand ohne gespeicherte Saatgutmenge konnte eine Null-Liste erzeugen | Leere, benutzbare Menge nach dem Einlesen initialisiert. |
| Optionales Bubbles-Farbschema konnte beim Initialisieren oder Zeichnen der Einstellungen werfen | Optionale Integration wird bei fehlenden Schnittstellen mit einem Hinweis deaktiviert. |
| Fehlendes technisches Level wurde als Fehler protokolliert, fehlende Labels konnten die Suche stören | Bestehender Fallback wird als Warnung erklärt; Suchbegriffe verwenden nötigenfalls die Def-ID. |

Die Zusammenführung der aktiven Mod-Inhalte, Freischaltungen, Saatgut-Mechanik, Speicherkompatibilität, Warteschlange und Forschungsdarstellung benötigen weiterhin Laufzeitcode. Die mehrstufige Zuordnung nutzt tatsächlich die Ergebnisse der vorherigen Schritte; sie wurde nicht pauschal durch eine starre, für eine einzelne Modliste vorab erzeugte Tabelle ersetzt.

## Geprüft

- Alle drei Module gebaut. Interface und Bubbles ohne Compilerwarnungen; im Produktionsmodul die vier bereits vorher vorhandenen Warnungen zu XML-befüllten Feldern und einer veralteten Konstante.
- 32 ausgelieferte XML-Dokumente einschließlich `Assets.zip` syntaktisch geprüft.
- Vollständiger isolierter Headless-Spielstart mit der aktiven Modliste: erfolgreicher Aufbau von 1.171 baubaren Gebäuden, 2.050 Rezepten und 103 ergänzenden Forschungen. Kein Produktions-Audit-Verzeichnis beim normalen Start.
- Zweiter sauberer Spielstart mit 46 zusätzlichen Forschungen, die unmittelbar `Machining` voraussetzen: `Machining` hatte im exportierten endgültigen Baum 60 direkte Kinder. Vollständiger Aufbau, keine Fehler im Startprotokoll.
- In diesem Lauf tatsächliche Prüfungen der Forschungsfortschrittsmigration, zweier Abschlusskategorie-Erweiterungen, leerer mechanischer Freischaltungen und Pflanzenanzeige bestanden.
- Sieben isolierte Regressionstests bestanden: gleiche zusätzliche Pflanzen-/Aktionsfreischaltungen, keine erneuten Katalogscans oder Duplikate bei 200 Wiederholungen, Aktualisierung bei neuen Definitionen, Invalidierung geänderter Voraussetzungen, leere Saatgutlisten, weiterhin erzeugte Saatgutbeute und fehlende Saatgutmenge beim Laden.
- Temporäres Testpaket wieder entfernt. Aktive Spieler-Modliste unverändert. Von den ursprünglichen Mod-Dateien wurden nur die drei DLLs verändert; Inhalte und Ressourcen anhand der Eingangshashes geprüft. Sicherungen liegen im Wartungsverzeichnis.

## Grenzen und Beobachtungen

Dies war ein Start- und Regressionstest, kein Langzeitdurchlauf eines vorhandenen Spielstands. Spieler-Spielstände wurden nicht geladen oder verändert. Fremde Warnungen aus der Modliste bleiben unabhängig davon bestehen.

Der ausdrücklich gestartete Entwicklungsbericht meldete einen Zeitaltersprung zwischen `FCP_Research_Advanced_Agriculture` und `TreeSowing`. Das ist eine Balancebeobachtung aus einer alten Gestaltungsregel, kein technischer Ladefehler; der Aufbau und die anschließenden Prüfungen wurden fortgesetzt. Daraus wurde keine ungefragte Umgestaltung der Landwirtschaft abgeleitet.

Ein erster temporärer Testdatensatz hatte keine eindeutigen Vanilla-Forschungskoordinaten und erzeugte deshalb Vanilla-Konfigurationsfehler. Der Datensatz wurde korrigiert; die oben berichtete erfolgreiche Prüfung bezieht sich auf den danach neu gestarteten, fehlerfreien Lauf.

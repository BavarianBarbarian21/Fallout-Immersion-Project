# FIP Progression – installierter Quellstand

Dieser Quellstand wurde aus den tatsächlich installierten drei FIP-Progression-DLLs rekonstruiert und anschließend überarbeitet. Andere Projekt- oder Uploadkopien waren keine Vorlage.

## Zweck

Der Mod verbindet den Inhalt der aktiven Modliste mit dem Fallout-Forschungsbaum. Dazu gehören Gebäude- und Rezeptfreischaltungen, Landwirtschaft und Saatgut, Forschungsspeicherung, Warteschlange, Entdeckungen und Darstellung. Dieser Teil muss beim Laden der tatsächlich verwendeten Modliste laufen. Prüfberichte zur Entwicklung sind keine Spielvoraussetzung.

## Laufzeit und Entwicklung

- Keine Obergrenze für direkte Forschungs-Kinder. Große Knoten werden im optionalen Bericht beschrieben.
- Balance- und Bestandsprüfungen, Testobjekte und CSV/TSV-Exporte laufen ausschließlich mit dem expliziten Startargument `-fipProductionAudit`.
- Diese Prüfungen werden nach dem eigentlichen Aufbau getrennt ausgeführt. Eine fehlgeschlagene Entwicklungsprüfung verhindert keine weiteren Prüfschritte und bricht den Forschungsbaum nicht ab.
- Der Audit-Modus beendet nach seinen Prüfungen den dafür gestarteten Spielprozess. Er gehört nicht in normale Steam-Startoptionen.
- Der normale Start erzeugt keine Produktions-Audit-Dateien.
- Saatgut-Freischaltungen und Pflanzen-/Rezept-Zuordnungen benötigen weiterhin Laufzeitcode. Der zusätzliche Freischaltungsindex wird nach dem Aufbau, bei Neuladen und beim Hinzufügen von Definitionen verworfen beziehungsweise aktualisiert.
- Die zwei früheren ResearchManager-Diagnosepatches liegen nur noch als `.development-only`-Dateien vor und werden nicht kompiliert. Der unbenutzte Erzeuger alter Emergence-Definitionen ist entfernt.
- Alte gespeicherte Forschungs-IDs, Fortschrittsmigration und Lesekompatibilität mit den früheren FEP-Komponentennamen bleiben erhalten.

## Bauen

Die drei Projekte in `ProductionTree`, `Progression` und `InteractionBubbles` bauen in die jeweiligen installierten `LoadFolders/.../Assemblies`-Verzeichnisse. Die Namen und Rollen der drei Module bleiben stabil. Referenzpakete sind im Projekt festgelegt; die optionale Bubbles-Integration nutzt standardmäßig die mitgelieferte Legacy-1.6-Referenz des installierten Interaction-Bubbles-Pakets. Bei abweichendem Workshop-Pfad kann `InteractionBubblesAssembly` gesetzt werden.

`FIP-Progression/.codex-maintenance` enthält Sicherungen, wiederholbare Prüfungen, isolierte Testprofile und Arbeitswerkzeuge. Dieses Verzeichnis nicht als Mod-Inhalt veröffentlichen. Die installierten Mod-Dateien und dieser Source-Ordner sind die Arbeitsgrundlage für spätere Änderungen.

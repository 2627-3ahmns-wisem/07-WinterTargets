# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.
Festgestellte Probleme – Crosshair und Zielscheiben
Beim Testen des Spiels sind mir mehrere Probleme mit dem Crosshair aufgefallen:
* Crosshair zu groß: Das Fadenkreuz ist beim Start des Spiels viel zu groß und erschwert dadurch das genaue Zielen auf die Zielscheiben.
* Bewegung über gesamten Bildschirm: Im Game-Modus bewegt sich das Crosshair über den ganzen Bildschirm. Die Steuerung wirkt dabei teilweise verzögert bzw. ruckelig (Lag).
* Probleme beim Treffen: Wenn ich mit dem Crosshair auf die oberen Bereiche der Zielscheiben ziele, werden die Treffer teilweise nicht erkannt und es werden keine Punkte gezählt.
Geplante Verbesserungen
Ich möchte das Crosshair verkleinern und seine Bewegung verbessern, damit es flüssiger und genauer gesteuert werden kann. Außerdem soll die Treffererkennung überprüft und angepasst werden, damit Treffer auf allen Bereichen der Zielscheiben zuverlässig erkannt und die Punkte korrekt gezählt werden.
Ziel ist es, eine genauere Steuerung und ein besser funktionierendes Spielerlebnis zu ermöglichen.


# P05 – Winterliches Design mit Sound und Trefferanimation

Ein kleines Unity-Winterspektakel-Spiel mit animierten Zielen, Timer, Punktestand und Sound-Effekten.

## Asset-Quellen & Lizenzhinweise
- **Sound (Eis/Treffer):** Heruntergeladen von [Freesound]https://freesound.org Name der Datei: freesound_community-breaking-ice-98676. Lizenz: Creative Commons / Free to use.
- Hintergrund und Sprites (Schneemann, Geschenk, Eiswürfel):** Selbst erstellt / aus Unity Standard-Assets bzw. lizenzfreien Bildquellen.

- # Testprotokoll & Fehlerdokumentation

## 1. Übersicht der Testfälle

| Test-ID | Testbereich | Beschreibung / Durchführung | Erwartetes Ergebnis | Tatsächliches Ergebnis | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC-01** | **Punktewerte** | Anklicken der verschiedenen Ziel-Sprites (Schneemann: +10, Geschenk: +20, Eiswürfel: -10). | Der Punktestand (`MScore`) wird entsprechend addiert bzw. subtrahiert. | Punkte werden für alle drei Zieltypen exakt wie definiert berechnet. | Bestanden |
| **TC-02** | **Spawn-Verteilung** | Beobachten der spawnenden Objekte über einen Zeitraum von 30 Sekunden. | Ziele erscheinen zufällig im sichtbaren Bereich gemäß Wahrscheinlichkeit (ca. 60 % Schneemann, 30 % Geschenk, 10 % Eiswürfel). | Alle drei Zieltypen spawnen regelmäßig und in der erwarteten Häufigkeit. | Bestanden |
| **TC-03** | **Bewegung & Audio** | Beobachten der Flugbahn nach dem Spawn und Anklicken eines bewegten Ziels. | Ziele driften gleichmäßig in eine zufällige Richtung; beim Klick ertönt der Treffer-Sound und das Ziel verschwindet. | Bewegung ist flüssig und der Sound wird zuverlässig über die `AudioSource` des GameManagers abgespielt. | Bestanden |
| **TC-04** | **Countdown (Timer)** | Spiel starten und den Timer (`TimerText`) von 60 Sekunden abwärts beobachten. | Der Countdown zählt im Sekundentakt herunter; bei `0s` stoppt das Spawnen neuer Ziele (Game Over). | Timer läuft präzise ab und beendet die aktive Spielrunde bei 0 Sekunden. | Bestanden |
| **TC-05** | **Neustart / Projektstart** | Unity-Projekt komplett schließen, neu öffnen und die Szene über den Play-Button starten. | Das Spiel startet fehlerfrei ohne manuelle Anpassungen; Punkte stehen auf `0`, Timer auf `60s`. | Spiel startet sauber aus einer frischen Projektöffnung heraus. | Bestanden |
| **TC-06** | **Grenzfall: Klick bei Zeitablauf** | Ein Ziel exakt in dem Moment anklicken, in dem der Timer `0s` erreicht (oder direkt nach dem Gewinn bei 100 Punkten). | Nach Ablauf der Zeit (`isGameActive = false`) dürfen keine weiteren Punkte gezählt oder Sounds ausgelöst werden. | Klicks nach Spielende werden durch die `isGameActive`-Abfrage ignoriert; der Endstand bleibt unverändert. | Bestanden |

---

## 2. Ergebnis und Fehlerbehebung

### Gefundener Fehler während der Entwicklung: Fehlende Sound-Wiedergabe beim Treffer
* **Problembeschreibung:** Beim Anklicken eines Ziels wurden die Punkte zwar korrekt gezählt, jedoch wurde kein Treffer-Sound abgespielt, obwohl die Audiodatei (`freesound_community-breaking-ice-98676`) im Projektfenster funktionierte und im Inspector zugewiesen war.
* **Ursache:** Ursprünglich wurde versucht, den Ton über `AudioSource.PlayClipAtPoint()` an der Kameraposition direkt aus dem `Target`-Skript abzuspielen. Da die Ziele jedoch UI-Elemente innerhalb eines Canvas sind und direkt beim Klick zerstört wurden (`Destroy(gameObject)`), kam es zu Konflikten bei der 3D-Audio-Positionierung bzw. dem Event-System.
* **Lösung / Behebung:** 
  1. Dem `GameManager`-Objekt wurde eine eigene `AudioSource`-Komponente hinzugefügt.
  2. Die Audio-Logik wurde aus der `Target.cs` entfernt und zentral in die Methode `IncrementScore()` im `GameManager.cs` verlagert.
  3. Über `audioSource.PlayOneShot(clickSound)` wird der Sound nun direkt und zuverlässig über den GameManager ausgelöst, sobald ein Treffer registriert wird.

### Gesamtergebnis
Nach der Behebung des Audio-Fehlers verliefen alle 6 definierten Testfälle (inklusive des Grenzfalls bei Zeitablauf) ohne weitere Fehler. Alle Akzeptanzkriterien sind erfüllt.

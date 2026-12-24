# Dieser Fork: JellyMax Core

Fork von [streamyfin/jellyfin-plugin-streamyfin](https://github.com/streamyfin/jellyfin-plugin-streamyfin)
mit eigenen Änderungen auf **`main`**. `develop` im Fork bleibt ein reiner Spiegel von `upstream/develop` und wird nie geändert, damit sich Upstream-Änderungen einfach ansehen und übernehmen lassen. Im Dashboard heißt das Plugin **JellyMax Core**. Installiert wird es über
das Repository aus [jellyfin-plugins](https://github.com/zerso0408/jellyfin-plugins).

## Was sich gegenüber dem Original ändert

Nur der Anzeigename (`Name`, `MenuDisplayName`, `Description` in `Jellyfin.Plugin.Streamyfin/Plugin.cs`)
und die Version. **Alles andere bleibt absichtlich unverändert**, weil andere Teile daran hängen:

- GUID `1e9e5d38-6e67-4615-8719-e98a5c34f004`: Jellyfin behält Konfiguration und Geräte, `push-notifications`
  liest die Geräte-Datenbank per Reflection über diese GUID (Eigenschaft `Database`).
- Namensraum und Assembly `Jellyfin.Plugin.Streamyfin`: der Name der Konfigurationsdatei folgt daraus.
- Route `[Route("streamyfin")]`, Datei `streamyfin.db`, Klasse `StreamyfinController`: der HSS-Fork findet den
  Controller über den vollen Namen.

Der Anzeigename dient im Code nirgends als Schlüssel für Konfigurationsdatei oder Datenordner.

## README

Die README des Originals liegt unter `docs/upstream/streamyfin-README.md`, die `README.md` im Hauptordner ist
eigenständig. Bei einem Merge-Konflikt dort: `git checkout --ours README.md`.

## Änderungen vom Original holen

Auf GitHub: **Sync fork → Update branch** für `develop` (der Spiegel). Dann in `main` übernehmen, lokal:

```bash
git fetch upstream
git checkout main
git merge upstream/develop   # in main; develop selbst nur auf den Upstream-Stand vorspulen
git push origin main
# den Spiegel nachziehen: git push origin upstream/develop:develop
```

In einem neuen Klon fehlt `upstream` noch:

```bash
git remote add upstream https://github.com/streamyfin/jellyfin-plugin-streamyfin.git
```

Auf dem Mac `git -c core.autocrlf=true` verwenden, falls die Arbeitskopie Windows-Zeilenenden hat.

## Neue Version veröffentlichen

Das Holen allein veröffentlicht nichts. Ein Release baut GitHub Actions (`release.yml`, von Hand starten:
**Actions → Release → Run workflow**, Zweig `main`). Er läuft auf `main`, dem Zweig mit den JellyMax-Änderungen.

`release.yml` baut die Zips für Jellyfin 10.11 und 12, legt Tag und Release in diesem Fork an und trägt beide
Builds in `manifest.json` auf `main` ein. Die Version ergibt sich aus den Tags (`0.71.0.0` ist der letzte
des Originals), leer gelassen zählt der Workflow weiter. `prerelease.yml` macht dasselbe nach
`manifest-unstable.json`.

Angepasst gegenüber dem Original: `GITHUB_REPO` und Zip-Name im `Makefile`, Name, Eigentümer und Bild in beiden
Manifesten (die Versionsliste ist leer, Einträge des Originals würden auf dessen Zips zeigen), `logo.png`.
Nicht angepasst: `crowdin.yml` (braucht Zugangsdaten des Originals), `app-parity.yml` und `scripts/trial`
(lesen das Original), die README.

Der Fork hat dieselbe Plugin-ID wie das Original. Jellyfin nimmt aus allen eingetragenen Repositories die
höchste Version, die des Forks muss deshalb über der des Originals liegen. Bei jedem Merge der Upstream-
Version prüfen.

## Was diese Fork gegenüber dem Original anders macht

- **Tabs Home und Yaml** sind aus dem Dashboard entfernt (`HiddenPages` in `Plugin.cs`, `HIDDEN_TABS` in
  `Pages/shared.js`). Die Startseite kommt über Home Screen Sections, Einstellungen über den Tab Application.
  Der Editor (Monaco, 15 MB) wird nicht mehr eingebettet (`csproj`, `ServeEditorBundle`).
- **`JellyMax/JellyMaxBridge.cs`** ist die feste Schnittstelle für das Plugin Push Notifications (Geräte lesen,
  tote Tokens entfernen). `JellyMaxBridgeTests` hält Namen und Signaturen fest. Nicht umbenennen.
- **Benachrichtigungen:** Die Ereignisse „Neu hinzugefügt“ und „Titel verfügbar“ des Core bleiben aus, sonst
  kommen sie zusätzlich zu denen von Push Notifications.

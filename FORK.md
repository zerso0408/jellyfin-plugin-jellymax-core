# Dieser Fork: JellyMax Core

Fork von [streamyfin/jellyfin-plugin-streamyfin](https://github.com/streamyfin/jellyfin-plugin-streamyfin)
mit eigenen Änderungen auf `develop` (Standardzweig des Forks, wie im Original). Im Dashboard heißt das Plugin **JellyMax Core**. Installiert wird es über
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

## Änderungen vom Original holen

Auf GitHub: **Sync fork → Update branch**. Bei Konflikten, oder lokal:

```bash
git fetch upstream
git merge upstream/main    # Release-Stand; upstream/develop ist der Entwicklungsstand
git push
```

In einem neuen Klon fehlt `upstream` noch:

```bash
git remote add upstream https://github.com/streamyfin/jellyfin-plugin-streamyfin.git
```

Auf dem Mac `git -c core.autocrlf=true` verwenden, falls die Arbeitskopie Windows-Zeilenenden hat.

## Neue Version veröffentlichen

Das Holen allein veröffentlicht nichts, solange die Version gleich bleibt. `AssemblyVersion` und `FileVersion`
in `Jellyfin.Plugin.Streamyfin/Jellyfin.Plugin.Streamyfin.csproj` ändern und auf `develop` pushen. Die Release-
Workflows und `manifest.json` stammen noch vom Original und sind noch nicht auf diesen Fork angepasst.

Der Fork hat dieselbe Plugin-ID wie das Original. Jellyfin nimmt aus allen eingetragenen Repositories die
höchste Version, die des Forks muss deshalb über der des Originals liegen (Original zuletzt 0.71.0.0,
Fork 0.71.0.1). Bei jedem Merge der Upstream-Version prüfen und die Fork-Version darüber setzen.

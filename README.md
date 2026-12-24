# JellyMax Core

Der Server-Teil der **JellyMax-App**: ein Fork des [Streamyfin-Plugins](https://github.com/streamyfin/jellyfin-plugin-streamyfin)
für **Jellyfin 12** (und 10.11). Die App holt hier ihre Einstellungen, meldet ihre Geräte für Push an und liest
die eigenen Benachrichtigungs-Schalter.

> Das Plugin behält die **Plugin-ID, den Namensraum, die Route `/streamyfin` und `streamyfin.db`** des Originals. Nur der
> Anzeigename ist „JellyMax Core“. Dadurch bleiben Einstellungen und Geräte beim Umstieg erhalten, und die Plugins
> *Push Notifications* und *Home Screen Sections* finden es weiter. Was sich sonst ändert, steht in [FORK.md](FORK.md).

## Was die App nutzt

| Aufruf | Wofür |
|---|---|
| `GET /Streamyfin/v1/config/resolved` (sonst `/Streamyfin/config`) | Einstellungen der App, nach Gruppe und Nutzer aufgelöst, einzelne Werte gesperrt |
| `POST` / `DELETE /Streamyfin/device` | Push-Registrierung eines Geräts |
| `/Streamyfin/v1/notifications/mine` (+ `pause`, `shows/{id}/mute`) | die eigenen Benachrichtigungs-Schalter eines Nutzers |
| `/Streamyfin/v1/notifications/mine/awaited` | „Benachrichtige mich, wenn ein Titel da ist“ |

## Dashboard

Unter **Dashboard → Plugins → JellyMax Core**:

| Tab | Wofür |
|---|---|
| **Application** | Jede App-Einstellung: *Free* (der Nutzer entscheidet), *Suggested* (dein Wert als Startwert) oder *Locked* (dein Wert, nicht änderbar). **Reset** setzt den Standard der App zurück. |
| **Targeting** | Dieselben Einstellungen und Benachrichtigungen für eine Gruppe oder einen Nutzer. Nutzer schlägt Gruppe, Gruppe schlägt „alle“, zwischen zwei Gruppen gewinnt die höhere Priorität. |
| **Notifications** | Welche Ereignisse eine Benachrichtigung auslösen, und an wen. |
| **Other** | Startseite des Plugins, Sicherung und Wiederherstellung. |

Die Tabs **Home** und **Yaml** des Originals sind ausgeblendet: Die Startseite kommt über Home Screen Sections.

## Benachrichtigungen

Der Core sendet **Admin-Ereignisse** (Sitzung gestartet, Wiedergabe, gesperrtes Konto, fehlgeschlagene Aufgabe) und kann
Nachrichten von Skripten oder Seerr über `/streamyfin/notification` weiterreichen. **Neue Folgen, Seerr-Anfragen und
Watchlist** übernimmt das Plugin *Push Notifications*. Damit nichts doppelt kommt, bleiben „Item Added“ und
„Awaited Title“ im Tab Notifications **aus**. Mehr dazu in [NOTIFICATIONS.md](NOTIFICATIONS.md).

*Push Notifications* liest die Geräte über `JellyMax/JellyMaxBridge.cs`, eine feste Schnittstelle mit
Versionsnummer, die ein Test absichert.

## Installieren

1. Dashboard → Plugins → **Repositories** → diese Adresse eintragen (eine für alle Plugins aus
   [jellyfin-plugins](https://github.com/zerso0408/jellyfin-plugins)):
   ```
   https://raw.githubusercontent.com/zerso0408/jellyfin-plugins/main/manifest.json
   ```
2. Im Katalog **JellyMax Core** installieren, Server neu starten.

**Vom offiziellen Streamyfin-Plugin umsteigen:** Weil die Plugin-ID gleich ist, ersetzt der Fork das Original.
Vorher `data/streamyfin.db` und die Sicherung unter *Other* kopieren, das Streamyfin-Plugin deinstallieren,
JellyMax Core installieren, neu starten. Einstellungen, Gruppen und Geräte bleiben.

Nur ein Build pro Jellyfin-Linie ist nötig: Der Katalog liefert `-jf12` für Jellyfin 12 und `-jf11` für 10.11.

## Bauen und testen

```bash
dotnet build Jellyfin.Plugin.Streamyfin                    # Jellyfin 12, .NET 10
dotnet test Jellyfin.Plugin.Streamyfin.Tests               # .NET-Tests
bun install && bun test                                    # Tests der Dashboard-Seiten
```

## Neue Version veröffentlichen

Auf GitHub **Actions → Release → Run workflow** (Zweig `main`; `git push origin develop:main` vorher). Die Version
zählt aus den Tags weiter. Das Verfahren, Upstream-Änderungen zu holen, steht in [FORK.md](FORK.md).

## Herkunft und Lizenz

Fork von [streamyfin/jellyfin-plugin-streamyfin](https://github.com/streamyfin/jellyfin-plugin-streamyfin),
**MPL-2.0** wie das Original. Die README des Originals liegt unter
[docs/upstream/streamyfin-README.md](docs/upstream/streamyfin-README.md). JellyMax und Streamyfin sind nicht mit Jellyfin verbunden.

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Streamyfin.Injection;

/// <summary>
/// Puts the plugin's mark on its row in the dashboard drawer, in the drawer's own colour.
/// </summary>
/// <remarks>
/// Jellyfin 12's drawer renders the icon as <c>&lt;Icon&gt;{MenuIcon}&lt;/Icon&gt;</c>, MUI's
/// icon font component, so <c>MenuIcon</c> can only ever be a Material ligature, and 10.11's
/// draws the Folder icon, an SVG, for every plugin whatever its <c>MenuIcon</c>. The only
/// way to show an image is to reach the page from outside, which is what File
/// Transformation exists for.
///
/// <para>
/// This is deliberately CSS and not script. The drawer is a React tree that re-renders,
/// and a script that rewrote the DOM would have its work thrown away on the next render
/// unless it kept a MutationObserver alive. A stylesheet survives every render.
/// </para>
/// </remarks>
public static class DrawerLogoPatch
{
    /// <summary>
    /// Injects the stylesheet into the web client's entry point.
    /// </summary>
    /// <param name="payload">The file as it stands.</param>
    /// <returns>The file with the stylesheet before its closing head tag.</returns>
    /// <remarks>
    /// The signature is fixed by File Transformation, which passes the payload and
    /// nothing else. The rule itself is <see cref="Inject"/>, which takes the row it
    /// aims at, so it can be exercised without a running server.
    /// </remarks>
    public static string IndexHtml(FileTransformationPayload payload) =>
        Inject(payload?.Contents, StreamyfinPlugin.LandingPageName);

    /// <summary>
    /// Puts the stylesheet in a document, aimed at one drawer row.
    /// </summary>
    /// <param name="contents">The document.</param>
    /// <param name="landingPage">
    /// The page the drawer row points at, which follows <c>Other.HomePage</c>. Nothing is
    /// injected without one: a rule aimed at a row that is not rendered would fail
    /// silently, with no logo and nothing to say why.
    /// </param>
    /// <returns>The document, patched or unchanged.</returns>
    internal static string Inject(string? contents, string? landingPage)
    {
        var document = contents ?? string.Empty;

        if (document.Length == 0 || string.IsNullOrWhiteSpace(landingPage))
        {
            return document;
        }

        if (document.Contains(Marker, StringComparison.Ordinal))
        {
            // Already patched. The transformation runs per request, and appending a
            // second copy on every page load would grow the document without bound.
            return document;
        }

        return Regex.Replace(document, "(</head>)", Style(landingPage) + "$1", RegexOptions.IgnoreCase);
    }

    private const string Marker = "streamyfin-drawer-logo";

    /// <summary>
    /// The JellyMax mark drawn the way the drawer's Material icons are: one colour, on their 24 px
    /// grid. A skewed bar and a play triangle, both filled.
    /// </summary>
    /// <remarks>
    /// The logo in colour, which this used to show, was the only coloured thing in a list of
    /// white glyphs. The mark is a mask filled with the row's own colour, so it is white on
    /// the dark theme, dark on the light one, and follows the row when it is hovered or
    /// selected, as the glyphs beside it do.
    /// </remarks>
    internal const string Mark =
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">"
        + "<path d=\"M3.2 5.6Q3.2 4.6 4.1 5.1L8.1 7.4Q8.6 7.7 8.6 8.3L8.6 15.7Q8.6 16.3 8.1 16.6L4.1 18.9Q3.2 19.4 3.2 18.4Z\"/>"
        + "<path d=\"M10.8 7.2Q10.8 6.2 11.7 6.7L20.3 11.2Q21.1 11.7 20.3 12.2L11.7 16.9Q10.8 17.4 10.8 16.4Z\"/>"
        + "</svg>";

    /// <summary>
    /// The stylesheet that draws the mark on the drawer row of <paramref name="landingPage"/>
    /// and hides the icon the dashboard draws there.
    /// </summary>
    /// <param name="landingPage">The name of the plugin page the row opens.</param>
    private static string Style(string landingPage)
    {
        var mark = "data:image/svg+xml," + Uri.EscapeDataString(Mark);

        // Scoped to the drawer's plugin list, which jellyfin-web labels
        // plugins-subheader, so the rule cannot reach a link anywhere else in the app.
        // Inside that list it matches the end of the link, because the drawer renders
        // nothing identifying the plugin: a page whose name only begins the same, Home
        // Screen Sections when the landing page is Home, keeps its own icon. Another
        // plugin with a page of exactly this name, also asking for a drawer row, would
        // pick this up. The cost is a wrong icon.
        var row = "[aria-labelledby=\"plugins-subheader\"] a[href$=\"configurationpage?name=" + landingPage + "\"]";

        // Drawn in the icon's container, which both lines render, with the icon inside it
        // hidden, whichever it is: the icon font on 12, the Folder SVG on 10.11. The mark
        // is a background, which a contrast theme would paint over with the canvas colour
        // without forced-color-adjust.
        return string.Create(
            CultureInfo.InvariantCulture,
            $$"""
            <style id="{{Marker}}">
            {{row}} .MuiListItemIcon-root > * {
                display: none;
            }
            {{row}} .MuiListItemIcon-root::before {
                content: "";
                width: 1.5rem;
                height: 1.5rem;
                background-color: currentColor;
                forced-color-adjust: preserve-parent-color;
                -webkit-mask: url("{{mark}}") center / contain no-repeat;
                mask: url("{{mark}}") center / contain no-repeat;
            }
            </style>

            """);
    }
}

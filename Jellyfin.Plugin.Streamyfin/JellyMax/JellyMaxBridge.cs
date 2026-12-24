using System;
using System.Collections.Generic;
using System.Linq;

namespace Jellyfin.Plugin.Streamyfin.JellyMax;

/// <summary>
/// One registered app installation, as other plugins see it.
/// </summary>
/// <remarks>
/// Plain properties of plain types, on purpose: another plugin reaches this by reflection,
/// without a compile time reference, and reads the properties by name. Names and types here
/// are the contract; see <see cref="JellyMaxBridge"/>.
/// </remarks>
public sealed class BridgeDevice
{
    /// <summary>Gets the Jellyfin user the device is signed in as.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the app's own id for the device.</summary>
    public Guid DeviceId { get; init; }

    /// <summary>Gets the Expo push token.</summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>Gets the language the device asked for, as a BCP 47 tag, or null.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the address the device reaches the server at, or null.</summary>
    public string? ServerUrl { get; init; }
}

/// <summary>
/// The one surface other plugins (Push Notifications) may rely on.
/// </summary>
/// <remarks>
/// <para>
/// Before this class, Push Notifications read <c>StreamyfinPlugin.Instance.Database</c> and
/// called <c>GetUserDeviceTokens</c> on it by reflection. That works until an upstream
/// refactor renames one of them, and then pushes stop with one log line. This class is the
/// replacement: the name, the members and their types are kept by this fork, and a test
/// pins them, so a merge from upstream cannot change them without a red build.
/// </para>
/// <para>
/// Reach it with
/// <c>plugin.Instance.GetType().Assembly.GetType("Jellyfin.Plugin.Streamyfin.JellyMax.JellyMaxBridge")</c>
/// and check <see cref="ApiVersion"/> first. The version goes up only when a member changes
/// shape. New members do not raise it.
/// </para>
/// </remarks>
public static class JellyMaxBridge
{
    /// <summary>The version of this surface.</summary>
    public const int ApiVersion = 1;

    /// <summary>
    /// Gets the devices of one user.
    /// </summary>
    /// <param name="userId">The Jellyfin user id.</param>
    /// <returns>The user's devices, empty when the plugin is not running.</returns>
    public static IReadOnlyList<BridgeDevice> GetDevices(Guid userId) =>
        StreamyfinPlugin.Instance?.Database.GetUserDeviceTokens(userId).Select(ToDevice).ToList() ?? [];

    /// <summary>
    /// Gets every registered device.
    /// </summary>
    /// <returns>All devices, empty when the plugin is not running.</returns>
    public static IReadOnlyList<BridgeDevice> GetAllDevices() =>
        StreamyfinPlugin.Instance?.Database.GetAllDeviceTokens().Select(ToDevice).ToList() ?? [];

    /// <summary>
    /// Forgets the devices that registered these tokens, for a caller whom Expo said they are gone.
    /// </summary>
    /// <param name="tokens">Tokens Expo answered with <c>DeviceNotRegistered</c>.</param>
    /// <returns>How many devices were removed.</returns>
    public static int RemoveTokens(IReadOnlyCollection<string> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        var database = StreamyfinPlugin.Instance?.Database;
        if (database is null || tokens.Count == 0)
        {
            return 0;
        }

        // Stamped now: the tokens were reported dead after a send that was just made, and a
        // registration written later belongs to a newer installation (see RemoveDeviceTokensNamed).
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        return database.RemoveDeviceTokensNamed(tokens.ToDictionary(token => token, _ => now, StringComparer.Ordinal));
    }

    private static BridgeDevice ToDevice(Db.DeviceToken row) => new()
    {
        UserId = row.UserId,
        DeviceId = row.DeviceId,
        Token = row.Token,
        Language = row.Language,
        ServerUrl = row.ServerUrl
    };
}

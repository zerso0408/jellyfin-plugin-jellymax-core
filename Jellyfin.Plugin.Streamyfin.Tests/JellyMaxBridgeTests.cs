using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jellyfin.Plugin.Streamyfin.JellyMax;
using Xunit;

namespace Jellyfin.Plugin.Streamyfin.Tests;

/// <summary>
/// Pins what Push Notifications reaches by reflection. A rename here is a silent failure
/// there, so it is a red test here.
/// </summary>
public class JellyMaxBridgeTests
{
    [Fact]
    public void TheBridgeIsFoundByItsFullName()
    {
        var type = typeof(StreamyfinPlugin).Assembly.GetType("Jellyfin.Plugin.Streamyfin.JellyMax.JellyMaxBridge");

        Assert.NotNull(type);
        Assert.Equal(1, (int)type!.GetField("ApiVersion", BindingFlags.Public | BindingFlags.Static)!.GetRawConstantValue()!);
    }

    [Theory]
    [InlineData("GetDevices", typeof(Guid))]
    [InlineData("GetAllDevices")]
    [InlineData("RemoveTokens", typeof(IReadOnlyCollection<string>))]
    public void TheMembersKeepTheirShape(string name, params Type[] parameters)
    {
        var method = typeof(JellyMaxBridge).GetMethod(name, BindingFlags.Public | BindingFlags.Static, parameters);

        Assert.NotNull(method);
    }

    [Fact]
    public void TheDeviceKeepsItsProperties()
    {
        var names = typeof(BridgeDevice).GetProperties().Select(p => p.Name).ToHashSet();

        Assert.Superset(new HashSet<string> { "UserId", "DeviceId", "Token", "Language", "ServerUrl" }, names);
    }

    [Fact]
    public void WithoutAPluginInstanceTheBridgeAnswersEmpty()
    {
        Assert.Empty(JellyMaxBridge.GetAllDevices());
        Assert.Equal(0, JellyMaxBridge.RemoveTokens(["x"]));
    }
}

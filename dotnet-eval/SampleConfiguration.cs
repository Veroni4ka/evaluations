// SPDX-License-Identifier: MIT
// Copyright (c) 2026 AgentEval Contributors

using Microsoft.Extensions.Configuration;

namespace AgentEval.Samples;

internal static class SampleConfiguration
{
    private static readonly Lazy<IConfigurationRoot> s_configuration = new(BuildConfiguration);

    public static void Initialize() => _ = s_configuration.Value;

    public static string? GetEnvironmentVariable(string name) =>
        Environment.GetEnvironmentVariable(name) ?? s_configuration.Value[name];

    private static IConfigurationRoot BuildConfiguration() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
            .Build();
}

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 AgentEval Contributors

namespace AgentEval.Samples;

internal static class SampleOutcome
{
    private static bool s_failed;

    public static void Skip(string reason)
    {
        Console.WriteLine($"   ⚠️ NOT MEASURED: {reason}");
        if (!s_failed)
            Environment.ExitCode = 11;
    }

    public static void Fail(string reason)
    {
        s_failed = true;
        Console.Error.WriteLine($"   ❌ FAIL: {reason}");
        Environment.ExitCode = 1;
    }
}

namespace Asalapanlas.CcUsage.Tests;

/// <summary>Fixture shaped like the real <c>ccusage daily --json --breakdown</c> output (trimmed to two days).</summary>
internal static class SampleJson
{
    public const string Full = """
    {
      "daily": [
        {
          "agent": "all",
          "cacheCreationTokens": 8774,
          "cacheReadTokens": 51552,
          "inputTokens": 4207336,
          "metadata": { "agents": [ "claude", "copilot" ] },
          "modelBreakdowns": [
            {
              "cacheCreationTokens": 0,
              "cacheReadTokens": 0,
              "cost": 2.1821195,
              "inputTokens": 4207334,
              "modelName": "Mitrais IPS Gateway/claude-haiku-5-5",
              "outputTokens": 31381
            },
            {
              "cacheCreation1hTokens": 0,
              "cacheCreationTokens": 8774,
              "cacheReadTokens": 51552,
              "cost": 0.00169497,
              "inputTokens": 2,
              "modelName": "claude-haiku-5-5",
              "outputTokens": 165
            }
          ],
          "modelsUsed": [ "Mitrais IPS Gateway/claude-haiku-5-5", "claude-haiku-5-5" ],
          "outputTokens": 31546,
          "period": "2026-12-01",
          "totalCost": 2.18381447,
          "totalTokens": 4299208
        },
        {
          "agent": "all",
          "cacheCreationTokens": 0,
          "cacheReadTokens": 0,
          "inputTokens": 1294067,
          "metadata": { "agents": [ "copilot" ] },
          "modelBreakdowns": [
            {
              "cacheCreationTokens": 0,
              "cacheReadTokens": 0,
              "cost": 0.66149100,
              "inputTokens": 1294067,
              "modelName": "Mitrais IPS Gateway/claude-haiku-5-5",
              "outputTokens": 5783
            }
          ],
          "modelsUsed": [ "Mitrais IPS Gateway/claude-haiku-5-5" ],
          "outputTokens": 5783,
          "period": "2026-12-02",
          "totalCost": 0.661491,
          "totalTokens": 1299850
        }
      ],
      "totals": { "totalCost": 2.845, "totalTokens": 5599058 }
    }
    """;
}

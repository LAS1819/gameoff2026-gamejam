using UnityEngine;

internal static class FeedbackDurationPolicy
{
    private const float BaseDuration = 4.5f;
    private const float AdditionalLineDuration = 1f;
    private const float MaximumDuration = 10f;
    private const int CharactersPerEstimatedLine = 68;

    public static float Resolve(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return 0f;
        }

        var estimatedLines = 0;
        var normalizedMessage = message.Trim().Replace("\r\n", "\n").Replace('\r', '\n');
        foreach (var line in normalizedMessage.Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var characterCount = line.Trim().Length;
            estimatedLines += Mathf.CeilToInt(
                characterCount / (float)CharactersPerEstimatedLine);
        }

        estimatedLines = Mathf.Max(1, estimatedLines);
        var duration = BaseDuration
            + Mathf.Max(0, estimatedLines - 1) * AdditionalLineDuration;

        return Mathf.Min(duration, MaximumDuration);
    }
}

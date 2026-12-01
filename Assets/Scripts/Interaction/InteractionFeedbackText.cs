using UnityEngine;

internal static class InteractionFeedbackText
{
    public static string Pick(params string[] variants)
    {
        if (variants == null || variants.Length == 0)
        {
            return string.Empty;
        }

        return variants[Random.Range(0, variants.Length)];
    }
}

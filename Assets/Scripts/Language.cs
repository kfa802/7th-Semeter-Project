using UnityEngine;

public static class Language
{
    private const string PrefKey = "language";

    ///True when Danish was chosen (also the default)
    public static bool IsDanish => PlayerPrefs.GetString(PrefKey, "da") != "en";

    ///Returns the Danish text if Danish is chosen and it isn't empty, otherwise the English
    public static string Pick(string english, string danish)
    {
        return IsDanish && !string.IsNullOrWhiteSpace(danish) ? danish : english;
    }

    public static T Pick<T>(T english, T danish) where T : Object
    {
        return IsDanish && danish != null ? danish : english;
    }

    public static System.Collections.Generic.List<T> Pick<T>(
        System.Collections.Generic.List<T> english,
        System.Collections.Generic.List<T> danish)
    {
        return IsDanish && danish != null && danish.Count > 0 ? danish : english;
    }
}
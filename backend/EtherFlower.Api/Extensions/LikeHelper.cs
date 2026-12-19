namespace EtherFlower.Api.Extensions;

public static class LikeHelper
{
    /// <summary>W LIKE/ILIKE znaki %, _ i \ mają znaczenie specjalne – wyszukiwany tekst traktujemy dosłownie.</summary>
    public static string Escape(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}

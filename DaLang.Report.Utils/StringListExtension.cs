namespace DaLang.Report.Utils;

public static class StringListExtension
{
    public static bool AnyExists(this List<string> list, List<string> list2)
    {
        return list.Exists(v => list2.Any(x => v == x));
    }
    public static bool AnyExists(this string str, List<string> list2)
    {
        if (string.IsNullOrWhiteSpace(str))
            return false;
        var list1 = str.Split(',').ToList();
        return list1.Exists(v => list2.Any(x => v == x));
    }
    public static bool AnyExists(this string str, string str2)
    {
        if (string.IsNullOrWhiteSpace(str) || string.IsNullOrWhiteSpace(str2))
            return false;
        var list1 = str.Split(',').ToList();

        var list2 = str2.Split(',').ToList();

        return list1.Exists(v => list2.Any(x => v == x));
    }
}

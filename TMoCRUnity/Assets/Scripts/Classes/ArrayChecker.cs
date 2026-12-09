using System;
using System.Diagnostics;

public class CheckPageForChoice
{
    public static bool SearchPages(int Page)
    {
        int[] pagesToSearch = { 3, 5  };
        return Array.Exists(pagesToSearch, page => page == Page);
    }
}

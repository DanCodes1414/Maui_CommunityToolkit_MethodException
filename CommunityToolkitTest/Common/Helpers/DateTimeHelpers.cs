using System.Globalization;

namespace CommunityToolkitTest.Common.Helpers;

public static class DateTimeHelpers
{
    public static string GetDateWeekString(DateTime startDate, DateTime endDate)
    {
        var isSameMonthAndYear = startDate.Month == endDate.Month && startDate.Year == endDate.Year;
        var isSameMonthOnly = startDate.Month == endDate.Month && startDate.Year != endDate.Year;

        if (isSameMonthAndYear)
        {
            return $"{startDate.Day} - {endDate.Day} {MonthName(startDate.Month)} {startDate.Year}";
        }

        return isSameMonthOnly
            ? $"{startDate.Day} {MonthName(startDate.Month)} {startDate.Year} - {endDate.Day} {MonthName(endDate.Month)} {endDate.Year}"
            : $"{startDate.Day} {MonthName(startDate.Month)} - {endDate.Day} {MonthName(endDate.Month)} {startDate.Year}";
    }

    public static string GetShortenedDateWeekString(DateTime startDate, DateTime endDate)
    {
        var isSameMonthAndYear = startDate.Month == endDate.Month && startDate.Year == endDate.Year;
        var isSameMonthOnly = startDate.Month == endDate.Month && startDate.Year != endDate.Year;

        if (isSameMonthAndYear)
        {
            return $"{startDate.Day} - {endDate.Day} {ShortMonthName(startDate.Month)} {startDate.Year}";
        }

        return isSameMonthOnly
            ? $"{startDate.Day} {ShortMonthName(startDate.Month)} {startDate.Year} - {endDate.Day} {ShortMonthName(endDate.Month)} {endDate.Year}"
            : $"{startDate.Day} {ShortMonthName(startDate.Month)} - {endDate.Day} {ShortMonthName(endDate.Month)} {startDate.Year}";
    }

    private static string MonthName(int month)
    {
        return CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month);
    }

    private static string ShortMonthName(int month)
    {
        return CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(month);
    }
}
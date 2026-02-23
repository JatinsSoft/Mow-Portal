namespace MealsOnWheels.SPA.CommonHelper
{
    public static class DateTimeExtensions
    {
        public static string ToCustomDateFormat(this DateTime date)
        {
            return date.ToString("dd-MM-yyyy");
        }
        
        public static string ToCustomDateFormat(this DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd-MM-yyyy") : string.Empty;
        }

        public static string GetFriendlyDateText(this DateTime date, bool IsOnlyDate = false)
        {
            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);
            if (date.Date == today && !IsOnlyDate)
            {
                return "Today";
            }
            else if (date.Date == yesterday && !IsOnlyDate)
            {
                return "Yesterday";
            }
            else
            {
                return date.ToString("dd MMM yyyy");
            }
        }

        public static string GetFriendlyTimeText(this DateTime date)
        {
            return date.ToString("HH:mm:ss");
        }

        public static string GetFriendlyDateTimeText(this DateTime date)
        {
            return date.ToString("dd-MM-yyyy HH:mm");
        }
        
        public static string GetFriendlyDateTimeAMPMText(this DateTime date)
        {
            return date.ToString("dd-MM-yyyy hh:mm tt");
        }

        public static string GetOnlyMonthYear(this DateTime date)
        {
            return date.ToString("MMM yyyy");
        }

        public static string GetCustomFilterFormat(this DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("yyyy-MM-dd"):string.Empty;
        }
    }
}
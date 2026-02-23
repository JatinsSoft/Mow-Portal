using Newtonsoft.Json;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace MealsOnWheels.SPA.CommonHelper
{
    public static class MethodHelper
    {
        public static string FormatException(Exception ex, string errorSource = "Q3 Error", string correlationId = "")
        {
            if (ex != null)
            {
                return $"|ErrorSource: {errorSource} | CorrelationId: {correlationId} |Message: {ex.Message}|Exception: {ex}|Stack Trace: {ex.StackTrace}";
            }
            return string.Empty;
        }

        public static string GetDescription<T>(this T enumValue)
        {
            var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

            if (fieldInfo != null)
            {
                var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                {
                    return descriptionAttributes[0].Description;
                }
            }

            return string.Empty;
        }

        public static string GetEnumDescriptionById<TEnum>(int id) where TEnum : Enum
        {
            if (id > 0)
            {
                // Check if the id corresponds to a defined enum value
                if (Enum.IsDefined(typeof(TEnum), id))
                {
                    // Cast the id to the enum type
                    TEnum enumValue = (TEnum)(object)id;

                    // Get the field info for the enum value
                    FieldInfo fieldInfo = typeof(TEnum).GetField(enumValue.ToString());

                    // Get the Description attribute of the enum value
                    var descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute));

                    // Return the description or the enum name if no description is found
                    return descriptionAttribute != null ? descriptionAttribute.Description : enumValue.ToString();
                }
                else
                {
                    throw new ArgumentException("Invalid id value");
                }
            }
            else
            {
                return string.Empty;
            }
        }

        public static string ExceptBlanks(this string str)
        {
            StringBuilder sb = new(str.Length);
            for (int i = 0; i < str.Length; i++)
            {
                char c = str[i];
                if (!char.IsWhiteSpace(c) && char.IsLetterOrDigit(c))
                    sb.Append(c);
            }
            return sb.ToString();
        }

        public static string ToTitleCase(this string s) => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(s.ToLower());

        public static string UpdateTimeAgo(DateTime data)
        {
            var timeDifference = DateTime.Now - data;

            if (timeDifference.TotalDays >= 31)
            {
                int weeks = (int)(timeDifference.TotalDays / 30);
                return $"{weeks} month{(weeks > 1 ? "s" : "")}";
            }

            if (timeDifference.TotalDays >= 7)
            {
                int weeks = (int)(timeDifference.TotalDays / 7);
                return $"{weeks} week{(weeks > 1 ? "s" : "")}";
            }
            else if (timeDifference.TotalDays >= 1)
            {
                int days = (int)timeDifference.TotalDays;
                return $"{days} day{(days > 1 ? "s" : "")}";
            }
            else if (timeDifference.TotalHours >= 1)
            {
                int hours = (int)timeDifference.TotalHours;
                return $"{hours} hour{(hours > 1 ? "s" : "")}";
            }
            else if (timeDifference.TotalMinutes >= 1)
            {
                int minutes = (int)timeDifference.TotalMinutes;
                return $"{minutes} minute{(minutes > 1 ? "s" : "")}";
            }
            else
            {
                int seconds = (int)timeDifference.TotalSeconds;
                return $"{seconds} second{(seconds > 1 ? "s" : "")}";
            }
        }

      

    }
}
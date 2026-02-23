namespace MealsOnWheels.SPA.CommonHelper
{
    public static class AppConstants
    {
        public static class ApiHeaders
        {
            public const string CompanyId = "CompanyId";
            public const string ChannelId = "ChannelId";
            public const string ApiKey = "Api-Key";
            public const string ApiClient = "Api-Client";
            public const string UserId = "UserId";
            public const string Authorization = "Authorization";
            public const string ClientId = "clientId";
        }

        public static class NumberConstants
        {
            public const int Zero = 0;
            public const int One = 1;
            public const int Two = 2;
        }
        public static class MaterConstants
        {
            public const string MessageTitle = "Are you sure?";
            public const string Message1 = "Do you want to update this record?";
            public const string Message2 = "Do you want to proceed?";
            public const string Message3 = "Do you want to stop this record?";
            public const string Message4 = "Do you want to skip Walkthrough?";
            public const string PauseEscalation = "Do you want to pause this escalation?";
            public const string PauseReminder = "Do you want to pause this reminder?";
        }
        public static class AuditConstants
        {
            public const string Saved = "Audit - {0} created successfully.";
            public const string Updated = "Audit - {0} updated successfully.";
            public const string Auditor = "Auditor details updated successfully.";
            public const string Auditee = "Auditee details updated successfully.";
        }
        public static class ToastMessages
        {
            public const string MealPriceExists = "A meal price already exists for this Kitchen and Cost Centre.";
            public const string EnterMealPrice = "Please enter meal price";
            public const string MealPriceMore1D = "Unit Selling Price must be greater than 1 NZD.";
            public const string MessageConfirm = "Are you sure you want to save changes?";
            public const string MessageNotSaved = "Failed to save Meal Price. Please try again.";
            public const string DuplicateCheck = "This kitchen is already added.";
            public const string SellingPriceValidation = "Please enter meal price. 0 or near around 0 will not be considered as a price, the price should be greater than 1 NZD.";
        }
    }
}
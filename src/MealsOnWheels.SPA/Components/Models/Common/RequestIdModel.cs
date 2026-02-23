namespace MealsOnWheels.SPA.Components.Models.Common
{
    public class RequestIdModel
    {
        public long Id { get; set; }
        public int MailSend { get; set; } = 0;
        public string StartDate { get; set; } = "";
        public string UserEmail { get; set; } = "";

    }
}

namespace MealsOnWheels.SPA.Config
{
    public class ConfigurationOptions
    {
        public Integrations Integrations { get; set; } = new Integrations();
        public ToggleSettings ToggleSettings { get; set; } = new ToggleSettings();
        public OtpConfiguration OtpConfiguration { get; set; } = new OtpConfiguration();
        public ControlSampleExcelFile ControlSampleExcelFile { get; set; } = new ControlSampleExcelFile();
        public RtpConfig RtpConfig { get; set; } = new RtpConfig();
        public AuthConfiguration AuthConfiguration { get; set; } = new AuthConfiguration();
        public SessionConfiguration SessionConfiguration { get; set; } = new SessionConfiguration();
        public NotificationConfiguration NotificationConfiguration { get; set; } = new NotificationConfiguration();
        public FileUploadConfig FileUploadConfig { get; set; } = new FileUploadConfig();
    }

    public class ToggleSettings
    {
        public bool DisplayStackTrace { get; set; } = false;
    }

    public class Integrations
    {
        public Api? Api { get; set; }
    }

    public class Api : BaseApiSettings
    {
        public string? RefreshTokenApi { get; set; }
    }

    public abstract class BaseApiSettings
    {
        public string? ApiClient { get; set; }
        public string? ApiSecret { get; set; }
        public string? URL { get; set; }
    }

    public class OtpConfiguration
    {
        public int ResendOtpDelay { get; set; }
    }

    public class ControlSampleExcelFile
    {
        public string? URL { get; set; }
        public string? FileName { get; set; }
    }

    public class RtpConfig
    {
        public string? AllowRolesForControlObservation { get; set; }
        public int AllowMaxFilesUploadInRTP { get; set; }
        public int AllowOnceMaxFilesUploadInRTP { get; set; }
    }

    public class AuthConfiguration
    {
        public int ExpireInSeconds { get; set; }
    }

    public class SessionConfiguration
    {
        public int ExpireInMilliseconds { get; set; }
        public int ExpireInMinutes { get; set; }
        public int LoginExpireInMinutes { get; set; }
    }

    public class NotificationConfiguration
    {
        public int IncreaseNotificationCount { get; set; }
    }

    public class FileUploadConfig
    {
        public int MaxFileUploadSupport { get; set; }
        public int AuditMaxFileUpload { get; set; }
        public int AuditMaxFileUploadSize { get; set; }
        public int EvidenceMaxFileUpload { get; set; }
        public int EvidenceFileUploadSize { get; set; }
        public int WalkthroughMaxFileUpload { get; set; }
        public int WalkthroughFileUploadSize { get; set; }
        public int TestResultMaxFileUpload { get; set; }
        public int TestResultFileUploadSize { get; set; }
        public int RtpMaxFileUpload { get; set; }
        public int RtpFileUploadSize { get; set; }
        public int BulkUploadMaxFileUploadSize { get; set; }
    }
}
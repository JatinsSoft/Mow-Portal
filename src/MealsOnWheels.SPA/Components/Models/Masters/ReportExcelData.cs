using System.ComponentModel;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Models.Masters
{
    public class ReportExcelData
    {
        public AuditExcelData auditExcelData { get; set; } = new AuditExcelData();
        public List<AuditControlExcelData> auditControlExcelData { get; set; } = new List<AuditControlExcelData>();
    }

    public class AuditExcelData
    {
        [Description("Audit ID")]
        public int AuditId { get; set; }
        [Description("Audit Type")]
        public string AuditType { get; set; } = null!;
        [Description("Client / Third Party Name")]
        public string ClientName { get; set; } = null!;
        [Description("Industry")]
        public string Industry { get; set; } = null!;
        [Description("Audit")]
        public string Audit { get; set; } = null!;
        [Description("Review period")]
        public string ReviewPeriod { get; set; } = null!;
        [Description("Audit Start Date")]
        public DateTime? AuditStartDate { get; set; }
        [Description("Audit End Date")]
        public DateTime? AuditEndDate { get; set; }
        [Description("Audit Status")]
        public string AuditStatus { get; set; } = null!;
        [Description("Auditor Manager")]
        public string AuditorManager { get; set; } = null!;        
        [Description("Auditee Manager")]
        public string AuditeeManager { get; set; } = null!;        
        [Description("TOD&TOE Separated/ Combined")]
        public string TodToe { get; set; } = null!;
        [Description("Audit Scope")]
        public string AuditScope { get; set; } = null!;
    }

    public class AuditControlExcelData
    {
        [Description("Control Domain")]
        public string ControlDomain { get; set; } = null!;
        [Description("Control Name")]
        public string ControlName { get; set; } = null!;
        [Description("Global Policy  Reference")]
        public string GlobalPolicyReference { get; set; } = null!;
        [Description("Control Number")]
        public string ControlNumber { get; set; } = null!;
        [Description("Control Description")]
        public string ControlDescription { get; set; } = null!;
        [Description("Auditor Team Member")]
        public string AuditorTeamManager { get; set; } = null!;        
        public List<AuditSubControlExcelData> auditSubControlExcelData { get; set; } = new List<AuditSubControlExcelData>();

    }

    public class AuditSubControlExcelData
    {
        [Description("Sub-control Number")]
        public string SubControlNumber { get; set; } = null!;
        [Description("Sub Control Description")]
        public string SubControlDescription { get; set; } = null!;
        [Description("Auditee Team Member")]
        public string AuditeeTeamManager { get; set; } = null!;
        [Description("Sub Control Status")]
        public string SubControlStatus { get; set; } = null!;

        [Description("Review Findings from Control Effectiveness")]
        public string ReviewFinding { get; set; } = null!;
        public List<AuditRtpExcelData> auditRtpExcelData { get; set; } = new List<AuditRtpExcelData>();
    }

    public class AuditRtpExcelData
    {
        [Description("Review Findings from RTP")]
        public string ReviewFinding { get; set; } = null!;
        [Description("Audit Team Recommended Action")]
        public string AuditTeamAction { get; set; } = null!;        
        public int Priority { get  ; set; }
        [Description("Priority")]
        public string PriorityType
        {
            get
            {
                // Return the string representation of the Priority enum
                //return ((Priority)Priority).ToString();
                return Enum.IsDefined(typeof(Priority), Priority)
            ? ((Priority)Priority).ToString()
            : string.Empty;
            }
        } 
        [Description("Root Cause Analysis (RCA) Summary")]
        public string RcaSummary { get; set; } = null!;
        [Description("RTP Actions & Progress Notes")]
        public string RTPAction { get; set; } = null!;
        [Description("Closure Date")]
        public DateTime? ClosureDate { get; set; }
    }
}

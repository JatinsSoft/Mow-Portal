using MealsOnWheels.SPA.Components.Models.Common;
using MealsOnWheels.SPA.Components.Models.Masters;
using MealsOnWheels.SPA.Components.Models.Reports;
using MealsOnWheels.SPA.OperationResult;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Report
{
    public interface IReportApi


    {
        [Get("/api/Report/auditreport")]
        Task<ServiceOperationResult<ReportExcelData>> Get([FromQuery] CustomData? customData);

        [Post("/api/ClientReport/clientlisting")]
        Task<ServiceOperationResult<byte[]?>> GetClientReport(RequestIdModel request);
        [Post("/api/ClientReport/driverlistassociation")]
        Task<ServiceOperationResult<byte[]?>> GetDriverAssociation(RequestIdModel request);

        [Post("/api/ClientReport/exceptionlisting")]
        Task<ServiceOperationResult<byte[]?>> GetExceptionReport(RequestIdModel request);
        
        [Get("/api/report/traylist")]
        Task<ServiceOperationResult<List<byte[]?>>> TrayList([FromQuery] ReportTrayListDto? customData);

        [Get("/api/report/driverlist")]
        Task<ServiceOperationResult<byte[]?>> DriverList([FromQuery] ReportDto? customData);

        [Get("/api/report/labellist")]
        Task<ServiceOperationResult<byte[]?>> LabelList([FromQuery] ReportDto? customData);

        [Post("/api/report/sendmailTraylist")]
        Task<ServiceOperationResult<bool>> SendTrayListEmail([FromQuery] ReportDto? customData);

        [Post("/api/report/sendmailDriverlist")]
        Task<ServiceOperationResult<bool>> SendDriverListEmail([FromQuery] ReportDto? customData);

        [Post("/api/report/sendmaillabellist")]
        Task<ServiceOperationResult<bool>> SendLabelListEmail([FromQuery] ReportDto? customData);
    }
}

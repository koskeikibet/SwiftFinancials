using SwiftFinancials.Web.Areas.Payroll.Models;
using SwiftFinancials.Web.Areas.Payroll.Services;
using System;
using System.Web.Http;

namespace SwiftFinancials.Web.Areas.Payroll.Controllers
{
    [RoutePrefix("api/annual-tax-reports")]
    public class AnnualTaxReportsController : ApiController
    {
        private readonly AnnualTaxReportService _service = new AnnualTaxReportService();

        private IHttpActionResult ApiResponse(bool success, string message, object data = null)
        {
            return Ok(new { success, message, data });
        }

        // GET /api/annual-tax-reports?EmployeeId=1001&EmployeeName=Jane&KRAPIN=A1234567X&TaxYear=2025
        [HttpGet, Route("")]
        public IHttpActionResult Get(
            [FromUri] int? EmployeeId = null,
            [FromUri] string EmployeeName = null,
            [FromUri] string KRAPIN = null,
            [FromUri] int? TaxYear = null)
        {
            try
            {
                var reports = _service.GetReports(EmployeeId, EmployeeName, KRAPIN, TaxYear);
                return ApiResponse(true, "Annual tax reports retrieved successfully", reports);
            }
            catch (Exception ex)
            {
                return ApiResponse(false, ex.Message);
            }
        }

        // POST
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] AnnualTaxReport report)
        {
            try
            {
                if (report == null)
                    return ApiResponse(false, "Invalid report data");

                _service.Add(report);
                return ApiResponse(true, "Annual tax report created successfully", report);
            }
            catch (Exception ex)
            {
                return ApiResponse(false, ex.Message);
            }
        }

        // PUT
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] AnnualTaxReport report)
        {
            try
            {
                if (report == null || report.Id != id)
                    return ApiResponse(false, "Invalid report data");

                _service.Update(report);
                return ApiResponse(true, "Annual tax report updated successfully", report);
            }
            catch (Exception ex)
            {
                return ApiResponse(false, ex.Message);
            }
        }

        // DELETE
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                _service.Delete(id);
                return ApiResponse(true, "Annual tax report deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse(false, ex.Message);
            }
        }
    }
}

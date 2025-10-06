using System.Web.Http;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [RoutePrefix("api/annual-tax-reports")]
    public class AnnualTaxReportController : ApiController
    {
        private readonly AnnualTaxReportService _service = new AnnualTaxReportService();

        // GET with filters
        [HttpGet, Route("")]
        public IHttpActionResult Get(int? employeeId = null, string employeeName = null, string krapin = null, int? taxYear = null)
        {
            var data = _service.GetAnnualTaxReports(employeeId, employeeName, krapin, taxYear);
            return Ok(new { success = true, message = "Annual tax reports retrieved", data });
        }

        // POST
        [HttpPost, Route("")]
        public IHttpActionResult Post([FromBody] AnnualTaxReport report)
        {
            var success = _service.CreateAnnualTaxReport(report);
            return Ok(new { success, message = success ? "Created successfully" : "Failed to create" });
        }

        // PUT
        [HttpPut, Route("{id}")]
        public IHttpActionResult Put(int id, [FromBody] AnnualTaxReport report)
        {
            report.Id = id;
            var success = _service.UpdateAnnualTaxReport(report);
            return Ok(new { success, message = success ? "Updated successfully" : "Failed to update" });
        }

        // DELETE
        [HttpDelete, Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            var success = _service.DeleteAnnualTaxReport(id);
            return Ok(new { success, message = success ? "Deleted successfully" : "Failed to delete" });
        }
    }
}

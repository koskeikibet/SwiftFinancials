using System.Collections.Generic;
using System.Web.Http;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [RoutePrefix("api/p9forms")]
    public class EmployeeP9FormsController : ApiController
    {
        private readonly EmployeeP9FormService _service = new EmployeeP9FormService();

        private IHttpActionResult ApiResponse(bool success, string message, object data = null)
        {
            return Ok(new { success, message, data });
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(EmployeeP9Form p)
        {
            _service.Add(p);
            return ApiResponse(true, "P9 Form created successfully", p);
        }

        [HttpGet, Route("")]
        public IHttpActionResult Get([FromUri] int? EmployeeId = null, [FromUri] int? TaxYear = null, [FromUri] string KRAPin = null, [FromUri] string Name = null)
        {
            var data = _service.Get(EmployeeId, TaxYear, KRAPin, Name);
            return ApiResponse(true, "P9 Forms retrieved", data);
        }

        [HttpPut, Route("{id}")]
        public IHttpActionResult Update(int id, EmployeeP9Form p)
        {
            p.Id = id;
            _service.Update(p);
            return ApiResponse(true, "P9 Form updated successfully", p);
        }

        [HttpDelete, Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            _service.Delete(id);
            return ApiResponse(true, "P9 Form deleted successfully");
        }

        [HttpPost, Route("generate")]
        public IHttpActionResult Generate([FromBody] GenerateP9Request request)
        {
            try
            {
                _service.GenerateP9(request.TaxYear, request.MonthNo, request.GeneratedBy);
                return ApiResponse(true, $"P9 forms generated for TaxYear={request.TaxYear}, Month={request.MonthNo}");
            }
            catch (System.Exception ex)
            {
                return ApiResponse(false, $"Error generating P9 forms: {ex.Message}");
            }
        }
    }

    public class GenerateP9Request
    {
        public int TaxYear { get; set; }
        public int MonthNo { get; set; }
        public string GeneratedBy { get; set; }
    }
}

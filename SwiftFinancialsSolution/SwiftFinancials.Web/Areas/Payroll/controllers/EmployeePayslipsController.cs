using SwiftFinancials.Web.Areas.Payroll.Models;
using SwiftFinancials.Web.Areas.Payroll.Services;
using System;
using System.Web.Http;

namespace SwiftFinancials.Web.Areas.Payroll.Controllers
{
    [RoutePrefix("api/employee-payslips")]
    public class EmployeePayslipsController : ApiController
    {
        private readonly EmployeePayslipService _service = new EmployeePayslipService();

        private IHttpActionResult ApiResponse(bool success, string message, object data = null)
        {
            return Ok(new { success, message, data });
        }

        // ====================
        // GET: Flexible filter
        // ====================
        [HttpGet, Route("")]
        public IHttpActionResult Get(
            [FromUri] int? employeeId = null,
            [FromUri] string designation = null,
            [FromUri] string salaryCycleName = null,
            [FromUri] DateTime? createdFrom = null,
            [FromUri] DateTime? createdTo = null
        )
        {
            var list = _service.GetFilteredPayslips(employeeId, designation, salaryCycleName, createdFrom, createdTo);
            return ApiResponse(true, "Payslips retrieved successfully", list);
        }

        // ====================
        // POST: Create
        // ====================
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] EmployeePayslip p)
        {
            if (p == null) return BadRequest("Invalid payslip data");
            _service.Add(p);
            return ApiResponse(true, "Payslip created successfully", p);
        }

        // ====================
        // PUT: Update
        // ====================
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] EmployeePayslip p)
        {
            if (p == null || p.PayslipId != id) return BadRequest("Invalid payslip data");
            _service.Update(p);
            return ApiResponse(true, "Payslip updated successfully", p);
        }

        // ====================
        // DELETE: Delete
        // ====================
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            _service.Delete(id);
            return ApiResponse(true, "Payslip deleted successfully");
        }
    }
}

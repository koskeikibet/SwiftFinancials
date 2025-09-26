using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-payroll")]
    public class BoardPayrollController : ApiController
    {
        private readonly BoardPayrollService _service = new BoardPayrollService();

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Payroll records retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null) return NotFound();

                return Ok(new { success = true, message = "Payroll record retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] PayrollRecord payroll)
        {
            try
            {
                if (payroll == null) return BadRequest("Invalid data");

                _service.Add(payroll);
                return Created(Request.RequestUri, new { success = true, message = "Payroll record created", data = payroll });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] PayrollRecord payroll)
        {
            try
            {
                if (payroll == null || payroll.PayrollId != id) return BadRequest("Invalid data");

                _service.Update(payroll);
                return Ok(new { success = true, message = "Payroll record updated", data = payroll });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null) return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Payroll record deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-payslip")]
    public class BoardPayslipController : ApiController
    {
        private readonly BoardPayslipService _service = new BoardPayslipService();

        // GET: api/board-payslip
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Payslip records retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-payslip/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null) return NotFound();

                return Ok(new { success = true, message = "Payslip retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-payslip
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardPayslip payslip)
        {
            try
            {
                if (payslip == null) return BadRequest("Invalid data");

                _service.Add(payslip);
                return Created(Request.RequestUri, new { success = true, message = "Payslip created", data = payslip });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-payslip/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null) return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Payslip deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

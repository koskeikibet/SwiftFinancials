using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-deductions")]
    public class BoardDeductionController : ApiController
    {
        private readonly BoardDeductionService _service = new BoardDeductionService();

        // GET: api/board-deductions
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Deductions retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-deductions/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Deduction retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-deductions
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardDeduction deduction)
        {
            try
            {
                if (deduction == null)
                    return BadRequest("Invalid data");

                _service.Add(deduction);
                return Created(Request.RequestUri, new { success = true, message = "Deduction created", data = deduction });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-deductions/5
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] BoardDeduction deduction)
        {
            try
            {
                if (deduction == null || deduction.DeductionId != id)
                    return BadRequest("Invalid data");

                _service.Update(deduction);
                return Ok(new { success = true, message = "Deduction updated", data = deduction });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-deductions/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null)
                    return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Deduction deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

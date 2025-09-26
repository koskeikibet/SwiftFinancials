using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-employees")]
    public class BoardEmployeeController : ApiController
    {
        private readonly BoardEmployeeService _service = new BoardEmployeeService();

        // GET: api/board-employees
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Employees retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-employees/EMP001
        [HttpGet, Route("{empNo}")]
        public IHttpActionResult Get(string empNo)
        {
            try
            {
                var item = _service.GetById(empNo);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Employee retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-employees
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardEmployee emp)
        {
            try
            {
                if (emp == null)
                    return BadRequest("Invalid data");

                _service.Add(emp);
                return Created(Request.RequestUri, new { success = true, message = "Employee created", data = emp });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-employees/EMP001
        [HttpPut, Route("{empNo}")]
        public IHttpActionResult Update(string empNo, [FromBody] BoardEmployee emp)
        {
            try
            {
                if (emp == null || emp.EmployeeNo != empNo)
                    return BadRequest("Invalid data");

                _service.Update(emp);
                return Ok(new { success = true, message = "Employee updated", data = emp });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-employees/EMP001
        [HttpDelete, Route("{empNo}")]
        public IHttpActionResult Delete(string empNo)
        {
            try
            {
                var existing = _service.GetById(empNo);
                if (existing == null)
                    return NotFound();

                _service.Delete(empNo);
                return Ok(new { success = true, message = "Employee deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

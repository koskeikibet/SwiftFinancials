using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using SwiftFinancials.Web.Areas.BoardPayroll.Services;
using System;
using System.Web.Http;
using System.Web.Http.Cors;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-project-summary")]
    public class BoardProjectSummaryController : ApiController
    {
        private readonly BoardProjectSummaryService _service = new BoardProjectSummaryService();

        // GET: api/board-project-summary
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Project summaries retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-project-summary/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null) return NotFound();

                return Ok(new { success = true, message = "Project summary retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-project-summary
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardProjectSummary summary)
        {
            try
            {
                if (summary == null) return BadRequest("Invalid data");

                _service.Add(summary);
                return Created(Request.RequestUri, new { success = true, message = "Project summary created", data = summary });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-project-summary/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null) return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Project summary deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

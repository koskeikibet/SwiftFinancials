using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-projects")]
    public class BoardProjectController : ApiController
    {
        private readonly BoardProjectService _service = new BoardProjectService();

        // GET: api/board-projects
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Projects retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-projects/PRJ001
        [HttpGet, Route("{code}")]
        public IHttpActionResult Get(string code)
        {
            try
            {
                var item = _service.GetById(code);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Project retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-projects
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardProject project)
        {
            try
            {
                if (project == null)
                    return BadRequest("Invalid data");

                _service.Add(project);
                return Created(Request.RequestUri, new { success = true, message = "Project created", data = project });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-projects/PRJ001
        [HttpPut, Route("{code}")]
        public IHttpActionResult Update(string code, [FromBody] BoardProject project)
        {
            try
            {
                if (project == null || project.ProjectCode != code)
                    return BadRequest("Invalid data");

                _service.Update(project);
                return Ok(new { success = true, message = "Project updated", data = project });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-projects/PRJ001
        [HttpDelete, Route("{code}")]
        public IHttpActionResult Delete(string code)
        {
            try
            {
                var existing = _service.GetById(code);
                if (existing == null)
                    return NotFound();

                _service.Delete(code);
                return Ok(new { success = true, message = "Project deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

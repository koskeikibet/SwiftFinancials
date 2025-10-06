using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-p9")]
    public class BoardP9Controller : ApiController
    {
        private readonly BoardP9Service _service = new BoardP9Service();

        // GET: api/board-p9
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "P9 records retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-p9/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null) return NotFound();

                return Ok(new { success = true, message = "P9 record retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-p9
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardP9 p9)
        {
            try
            {
                if (p9 == null) return BadRequest("Invalid data");

                _service.Add(p9);
                return Created(Request.RequestUri, new { success = true, message = "P9 record created", data = p9 });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-p9/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null) return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "P9 record deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

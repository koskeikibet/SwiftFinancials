using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-paye-setup")]
    public class BoardPAYESetupController : ApiController
    {
        private readonly BoardPAYESetupService _service = new BoardPAYESetupService();

        // GET: api/board-paye-setup
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Board PAYE setups retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-paye-setup/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Board PAYE setup retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-paye-setup
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardPAYESetup setup)
        {
            try
            {
                if (setup == null)
                    return BadRequest("Invalid data");

                _service.Add(setup);
                return Created(Request.RequestUri, new { success = true, message = "Board PAYE setup created", data = setup });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-paye-setup/5
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] BoardPAYESetup setup)
        {
            try
            {
                if (setup == null || setup.PayeId != id)
                    return BadRequest("Invalid data");

                _service.Update(setup);
                return Ok(new { success = true, message = "Board PAYE setup updated", data = setup });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-paye-setup/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null)
                    return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Board PAYE setup deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

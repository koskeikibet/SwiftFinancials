using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-earnings")]
    public class BoardEarningController : ApiController
    {
        private readonly BoardEarningService _service = new BoardEarningService();

        // GET: api/board-earnings
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Earnings retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-earnings/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var item = _service.GetById(id);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Earning retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-earnings
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardEarning earning)
        {
            try
            {
                if (earning == null)
                    return BadRequest("Invalid data");

                _service.Add(earning);
                return Created(Request.RequestUri, new { success = true, message = "Earning created", data = earning });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-earnings/5
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] BoardEarning earning)
        {
            try
            {
                if (earning == null || earning.EarningId != id)
                    return BadRequest("Invalid data");

                _service.Update(earning);
                return Ok(new { success = true, message = "Earning updated", data = earning });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-earnings/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null)
                    return NotFound();

                _service.Delete(id);
                return Ok(new { success = true, message = "Earning deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

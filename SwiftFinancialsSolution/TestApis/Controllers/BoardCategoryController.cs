using System;
using System.Web.Http;
using System.Web.Http.Cors;
using TestApis.Models;
using TestApis.Services;

namespace TestApis.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [AllowAnonymous]
    [RoutePrefix("api/board-categories")]
    public class BoardCategoryController : ApiController
    {
        private readonly BoardCategoryService _service = new BoardCategoryService();

        // GET: api/board-categories
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(new { success = true, message = "Board categories retrieved", data = items });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: api/board-categories/HR001
        [HttpGet, Route("{code}")]
        public IHttpActionResult Get(string code)
        {
            try
            {
                var item = _service.GetById(code);
                if (item == null)
                    return NotFound();

                return Ok(new { success = true, message = "Board category retrieved", data = item });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: api/board-categories
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] BoardCategory category)
        {
            try
            {
                if (category == null)
                    return BadRequest("Invalid data");

                _service.Add(category);
                return Created(Request.RequestUri, new { success = true, message = "Board category created", data = category });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: api/board-categories/HR001
        [HttpPut, Route("{code}")]
        public IHttpActionResult Update(string code, [FromBody] BoardCategory category)
        {
            try
            {
                if (category == null || category.CategoryCode != code)
                    return BadRequest("Invalid data");

                _service.Update(category);
                return Ok(new { success = true, message = "Board category updated", data = category });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/board-categories/HR001
        [HttpDelete, Route("{code}")]
        public IHttpActionResult Delete(string code)
        {
            try
            {
                var existing = _service.GetById(code);
                if (existing == null)
                    return NotFound();

                _service.Delete(code);
                return Ok(new { success = true, message = "Board category deleted" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

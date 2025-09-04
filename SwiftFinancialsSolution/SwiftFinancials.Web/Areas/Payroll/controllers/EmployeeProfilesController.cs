using SwiftFinancials.Web.Areas.Payroll.models;
using SwiftFinancials.Web.Areas.Payroll.services;
using System;
using System.Web.Http;

namespace SwiftFinancials.Web.Areas.Payroll.controllers
{
    [RoutePrefix("api/employee-profiles")]
    public class EmployeeProfilesController : ApiController
    {
        private readonly EmployeeProfileService _service = new EmployeeProfileService();

        // Standard response wrapper
        private IHttpActionResult ApiResponse(bool success, string message, object data = null)
        {
            return Ok(new
            {
                success,
                message,
                data
            });
        }

        // GET api/employee-profiles
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var profiles = _service.GetAll();
                return ApiResponse(true, "Employee profiles retrieved successfully", profiles);
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { success = false, message = ex.Message });
            }
        }

        // GET api/employee-profiles/{id}
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            try
            {
                var profile = _service.GetById(id);
                if (profile == null)
                    return Content(System.Net.HttpStatusCode.NotFound,
                        new { success = false, message = "Employee profile not found" });

                return ApiResponse(true, "Employee profile retrieved successfully", profile);
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { success = false, message = ex.Message });
            }
        }

        // POST api/employee-profiles
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] EmployeeProfile profile)
        {
            try
            {
                if (profile == null)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest,
                        new { success = false, message = "Invalid profile data" });
                }

                if (string.IsNullOrEmpty(profile.Name) ||
                    string.IsNullOrEmpty(profile.Branch) ||
                    string.IsNullOrEmpty(profile.Designation))
                {
                    return Content(System.Net.HttpStatusCode.BadRequest,
                        new { success = false, message = "Name, Branch, and Designation are required." });
                }

                _service.Add(profile);
                return Content(System.Net.HttpStatusCode.Created,
                    new { success = true, message = "Employee profile created successfully", data = profile });
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { success = false, message = ex.Message });
            }
        }

        // PUT api/employee-profiles/{id}
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] EmployeeProfile profile)
        {
            try
            {
                if (profile == null || profile.EmployeeNumber != id)
                    return Content(System.Net.HttpStatusCode.BadRequest,
                        new { success = false, message = "Invalid profile data" });

                _service.Update(profile);
                return ApiResponse(true, "Employee profile updated successfully", profile);
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { success = false, message = ex.Message });
            }
        }

        // DELETE api/employee-profiles/{id}
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var existing = _service.GetById(id);
                if (existing == null)
                    return Content(System.Net.HttpStatusCode.NotFound,
                        new { success = false, message = "Employee profile not found" });

                _service.Delete(id);
                return ApiResponse(true, "Employee profile deleted successfully");
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { success = false, message = ex.Message });
            }
        }
    }
}

using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;


namespace RealEstateAPI.Controllers
{
    public class AgentController : ApiController
    {
        [HttpGet]
        [Route("api/agents")]
        public HttpResponseMessage Agents()
        {
            try
            {
                var data = AgentService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/agents/{id}")]
        public HttpResponseMessage Agent(int id)
        {
            try
            {
                var data = AgentService.Get(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/agents/{id}/properties")]
        public HttpResponseMessage AgentProperties(int id)
        {
            try
            {
                var data = AgentService.GetWithProperties(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("api/agents/create")]
        public HttpResponseMessage Create(AgentDTO obj)
        {
            try
            {
                var data = AgentService.Create(obj);
                if (data != null)
                    return Request.CreateResponse(HttpStatusCode.Created, data);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Creation Failed!");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("api/agents/update/{id}")]
        public HttpResponseMessage Update(int id, AgentDTO obj)
        {
            try
            {
                var data = AgentService.Update(id, obj);
                if (data != null)
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Updation Failed!");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPatch]
        [Route("api/agents/updatepatch/{id}")]
        public HttpResponseMessage UpdatePatch(int id, AgentDTO obj)
        {
            try
            {
                var data = AgentService.Update(id, obj);
                if (data != null)
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Updation Failed!");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/agents/delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = AgentService.Delete(id);
                if (data)
                    return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully!");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Deletion Failed!");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
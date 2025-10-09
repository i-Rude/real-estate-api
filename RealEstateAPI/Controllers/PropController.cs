using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace RealEstateAPI.Controllers
{
    public class PropController : ApiController
    {
        [HttpGet]
        [Route("api/properties")]
        public HttpResponseMessage Properties()
        {
            try
            {
                var data = PropertyService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/properties/{id}")]
        public HttpResponseMessage Property(int id) {
            try
            {
                var data = PropertyService.Get(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("api/properties/{id}/agent")]
        public HttpResponseMessage PropertyAgent(int id)
        {
            try
            {
                var data = PropertyService.GetWithAgent(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}

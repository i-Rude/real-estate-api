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
    public class ClientController : ApiController
    {
        [HttpGet]
        [Route("api/clients")]
        public HttpResponseMessage Clients()
        {
            try
            {
                var data = ClientService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/clients/{id}")]
        public HttpResponseMessage Client(int id)
        {
            try
            {
                var data = ClientService.Get(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/clients/{id}/favorites")]
        public HttpResponseMessage ClientFavorites(int id)
        {
            try
            {
                var data = ClientService.GetWithFavorites(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("api/clients/create")]
        public HttpResponseMessage Create(ClientDTO obj)
        {
            try
            {
                var data = ClientService.Create(obj);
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
        [Route("api/clients/update/{id}")]
        public HttpResponseMessage Update(int id, ClientDTO obj)
        {
            try
            {
                var data = ClientService.Update(id, obj);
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
        [Route("api/clients/updatepatch/{id}")]
        public HttpResponseMessage UpdatePatch(int id, ClientDTO obj)
        {
            try
            {
                var data = ClientService.Update(id, obj);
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
        [Route("api/clients/delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = ClientService.Delete(id);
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
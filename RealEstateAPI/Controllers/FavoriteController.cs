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
    public class FavoriteController : ApiController
    {
        [HttpPost]
        [Route("api/favorites/create")]
        public HttpResponseMessage Create(FavoriteDTO obj)
        {
            try
            {
                var data = FavoriteService.Create(obj);
                return Request.CreateResponse(HttpStatusCode.Created, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/favorites/client/{clientId}")]
        public HttpResponseMessage GetFavoritesByClient(int clientId)
        {
            try
            {
                var data = FavoriteService.GetClientFavorites(clientId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/favorites/delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = FavoriteService.Delete(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
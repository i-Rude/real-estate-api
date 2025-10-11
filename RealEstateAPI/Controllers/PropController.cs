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

        [HttpPost]
        [Route("api/properties/create")]
        public HttpResponseMessage Create(PropertyDTO obj)
        {
            try
            {
                var data = PropertyService.Create(obj);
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
        [Route("api/properties/update/{id}")]
        public HttpResponseMessage Update(int id, PropertyDTO obj)
        {
            try
            {
                var data = PropertyService.Update(id, obj);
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
        [Route("api/properties/updatepatch/{id}")]
        public HttpResponseMessage UpdatePatch(int id, PropertyDTO obj)
        {
            try
            {
                var data = PropertyService.Update(id, obj);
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
        [Route("api/properties/delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var data = PropertyService.Delete(id);
                if (data)
                    return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully!");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Deletion Failed!");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // Advanced Search Endpoint
        [HttpGet]
        [Route("api/properties/search")]
        public HttpResponseMessage Search(string location = null, decimal? minPrice = null, decimal? maxPrice = null, int? bedrooms = null, int? bathrooms = null, int? minArea = null, int? maxArea = null, string type = null, string status = null)
        {
            try
            {
                var data = PropertyService.Search(location, minPrice, maxPrice, bedrooms, bathrooms, minArea, maxArea, type, status);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // Property Analytics
        [HttpGet]
        [Route("api/properties/analytics")]
        public HttpResponseMessage GetAnalytics()
        {
            try
            {
                var data = PropertyService.GetAnalytics();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // Property Recommendations based on Client's Favorites (Property Type + Available)
        [HttpGet]
        [Route("api/properties/recommendations/{clientId}")]
        public HttpResponseMessage GetRecommendations(int clientId)
        {
            try
            {
                var data = PropertyService.GetRecommendedProperties(clientId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // Update Property Status (e.g., Available, Sold, Rented)
        [HttpPatch]
        [Route("api/properties/{id}/status")]
        public HttpResponseMessage UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var data = PropertyService.UpdatePropertyStatus(id, status);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

    }
}

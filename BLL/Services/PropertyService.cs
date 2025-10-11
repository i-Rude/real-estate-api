using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BLL.Services
{
    public class PropertyService
    {
        public static List<PropertyDTO> Get()
        {
            var data = DataAccessFactory.PropertyData().Read();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<PropertyDTO>>(data);
            return mapped;
        }

        public static PropertyDTO Get(int id)
        {
            var data = DataAccessFactory.PropertyData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<PropertyDTO>(data);
            return mapped;
        }

        public static PropertyAgentDTO GetWithAgent(int id)
        {
            var data = DataAccessFactory.PropertyData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Property, PropertyAgentDTO>();
                c.CreateMap<Agent, AgentDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<PropertyAgentDTO>(data);
            return mapped;
        }


        public static PropertyDTO Create(PropertyDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<PropertyDTO, Property>();
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Property>(obj);
            var ret = DataAccessFactory.PropertyData().Create(mapped);
            if (ret != null) return mapper.Map<PropertyDTO>(ret);
            return null;
        }

        public static PropertyDTO Update(int id, PropertyDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<PropertyDTO, Property>();
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Property>(obj);
            var ret = DataAccessFactory.PropertyData().Update(id, mapped);
            if (ret != null) return mapper.Map<PropertyDTO>(ret);
            return null;
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.PropertyData().Delete(id);
        }

        // Advanced Search
        public static List<PropertyDTO> Search(string location, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, int? minArea, int? maxArea, string type, string status)
        {
            var data = DataAccessFactory.PropertyData().Search(location, minPrice, maxPrice, bedrooms, bathrooms, minArea, maxArea, type, status);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<PropertyDTO>>(data);
            return mapped;
        }

        // Property Analytics
        public static object GetAnalytics()
        {
            var properties = DataAccessFactory.PropertyData().Read();
            var favorites = DataAccessFactory.FavoriteData().Read();

            return new
            {
                // Basic Counts
                TotalProperties = properties.Count,
                AvailableProperties = properties.Count(p => p.Status == "Available"),
                SoldProperties = properties.Count(p => p.Status == "Sold"),
                RentedProperties = properties.Count(p => p.Status == "Rented"),

                // Price Analytics
                AveragePrice = properties.Average(p => p.Price),
                HighestPrice = properties.Max(p => p.Price),
                LowestPrice = properties.Min(p => p.Price),
                MostExpensiveProperty = properties.OrderByDescending(p => p.Price).FirstOrDefault()?.Title,
                LeastExpensiveProperty = properties.OrderBy(p => p.Price).FirstOrDefault()?.Title,

                // Favorite Analytics
                TotalFavorites = favorites.Count,
                MostFavoritedProperty = properties.OrderByDescending(p => favorites.Count(f => f.PropertyId == p.Id)).FirstOrDefault()?.Title,

                // Sales Analytics
                MostSoldProperty = properties.Where(p => p.Status == "Sold").OrderByDescending(p => p.Price).FirstOrDefault()?.Title,
                TotalSoldValue = properties.Where(p => p.Status == "Sold").Sum(p => p.Price),

                // Grouping Analytics
                PropertiesByType = properties.GroupBy(p => p.Type).ToDictionary(g => g.Key, g => g.Count()),

                PropertiesByStatus = properties.GroupBy(p => p.Status).ToDictionary(g => g.Key, g => g.Count()),

                // Additional Statistics
                AverageBedrooms = (int)Math.Floor(properties.Average(p => p.Bedrooms)),
                AverageBathrooms = (int)Math.Floor(properties.Average(p => p.Bathrooms)),
            };
        }


        // Property Recommendations based on Client's Favorites (Property Type + Available)
        public static List<PropertyDTO> GetRecommendedProperties(int clientId)
        {
            var favorites = DataAccessFactory.FavoriteData().Read().Where(f => f.ClientId == clientId).ToList();

            if (!favorites.Any())
                return new List<PropertyDTO>();

            var lastFavorite = favorites.Last();
            var properties = DataAccessFactory.PropertyData().Read();

            var favoritePropertyIds = favorites.Select(f => f.PropertyId).ToList();

            var recommendations = properties.Where(p => !favoritePropertyIds.Contains(p.Id) && p.Type == lastFavorite.Property.Type && p.Status == "Available").Take(3).ToList();

            var cfg = new MapperConfiguration(c => c.CreateMap<Property, PropertyDTO>());
            var mapper = new Mapper(cfg);
            return mapper.Map<List<PropertyDTO>>(recommendations);
        }


        // Property Status Workflow
        public static bool UpdatePropertyStatus(int propertyId, string newStatus)
        {
            var property = DataAccessFactory.PropertyData().Read(propertyId);
            if (property == null) return false;

            if (property.Status == "Sold" && newStatus == "Available")
                return false; // Cannot make sold property available again

            if (property.Status == "Rented" && newStatus == "Available")
                return false; // Cannot make rented property available immediately

            property.Status = newStatus;
            var result = DataAccessFactory.PropertyData().Update(propertyId, property);
            return result != null;
        }


    }


}



//namespace BLL.Services
//{
//    public class PropertyService
//    {
//        public static Mapper GetMapper()
//        {
//            var config = new MapperConfiguration(cfg =>
//            {
//                cfg.CreateMap<Property, PropertyDTO>().ReverseMap();
//                cfg.CreateMap<Property, PropertyAgentDTO>();
//                cfg.CreateMap<Agent, AgentDTO>();
//            });
//            return new Mapper(config);
//        }

//        public static List<PropertyDTO> Get()
//        {
//            var data = DataAccessFactory.PropertyData().Read();
//            return GetMapper().Map<List<PropertyDTO>>(data);
//        }

//        public static PropertyDTO Get(int id)
//        {
//            var data = DataAccessFactory.PropertyData().Read(id);
//            return GetMapper().Map<PropertyDTO>(data);
//        }

//        public static PropertyAgentDTO GetWithAgent(int id)
//        {
//            var data = DataAccessFactory.PropertyData().Read(id);
//            return GetMapper().Map<PropertyAgentDTO>(data);
//        }

//        public static PropertyDTO Create(PropertyDTO propertyDTO)
//        {
//            var property = GetMapper().Map<Property>(propertyDTO);
//            var data = DataAccessFactory.PropertyData().Create(property);

//            if (data != null)
//                return GetMapper().Map<PropertyDTO>(data);
//            return null;
//        }

//        public static PropertyDTO Update(int id, PropertyDTO updatedProperty)
//        {
//            var property = GetMapper().Map<Property>(updatedProperty);
//            var data = DataAccessFactory.PropertyData().Update(id, property);

//            if (data != null)
//                return GetMapper().Map<PropertyDTO>(data);
//            return null;
//        }

//        public static bool Delete(int id)
//        {
//            var data = DataAccessFactory.PropertyData().Delete(id);
//            return data;
//        }
//    }
//}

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

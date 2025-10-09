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
    }


}

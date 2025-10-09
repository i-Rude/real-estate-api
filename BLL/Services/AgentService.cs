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
    public class AgentService
    {
        public static List<AgentDTO> Get()
        {
            var data = DataAccessFactory.AgentData().Read();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Agent, AgentDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<AgentDTO>>(data);
            return mapped;
        }

        public static AgentDTO Get(int id)
        {
            var data = DataAccessFactory.AgentData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Agent, AgentDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<AgentDTO>(data);
            return mapped;
        }

        public static AgentPropertyDTO GetWithProperties(int id)
        {
            var data = DataAccessFactory.AgentData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Agent, AgentPropertyDTO>();
                c.CreateMap<Property, PropertyDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<AgentPropertyDTO>(data);
            return mapped;
        }

        public static AgentDTO Create(AgentDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<AgentDTO, Agent>();
                c.CreateMap<Agent, AgentDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Agent>(obj);
            var ret = DataAccessFactory.AgentData().Create(mapped);
            if (ret != null) return mapper.Map<AgentDTO>(ret);
            return null;
        }

        public static AgentDTO Update(int id, AgentDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<AgentDTO, Agent>();
                c.CreateMap<Agent, AgentDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Agent>(obj);
            var ret = DataAccessFactory.AgentData().Update(id, mapped);
            if (ret != null) return mapper.Map<AgentDTO>(ret);
            return null;
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.AgentData().Delete(id);
        }
    }
}
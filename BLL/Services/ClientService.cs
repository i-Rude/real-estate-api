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
    public class ClientService
    {
        public static List<ClientDTO> Get()
        {
            var data = DataAccessFactory.ClientData().Read();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Client, ClientDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<ClientDTO>>(data);
            return mapped;
        }

        public static ClientDTO Get(int id)
        {
            var data = DataAccessFactory.ClientData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Client, ClientDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<ClientDTO>(data);
            return mapped;
        }

        public static ClientFavoriteDTO GetWithFavorites(int id)
        {
            var data = DataAccessFactory.ClientData().Read(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<Client, ClientFavoriteDTO>();
                c.CreateMap<Favorite, FavoriteDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<ClientFavoriteDTO>(data);
            return mapped;
        }


        public static ClientDTO Create(ClientDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<ClientDTO, Client>();
                c.CreateMap<Client, ClientDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Client>(obj);
            var ret = DataAccessFactory.ClientData().Create(mapped);
            if (ret != null) return mapper.Map<ClientDTO>(ret);
            return null;
        }

        public static ClientDTO Update(int id, ClientDTO obj)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<ClientDTO, Client>();
                c.CreateMap<Client, ClientDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<Client>(obj);
            var ret = DataAccessFactory.ClientData().Update(id, mapped);
            if (ret != null) return mapper.Map<ClientDTO>(ret);
            return null;
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.ClientData().Delete(id);
        }
    }
}
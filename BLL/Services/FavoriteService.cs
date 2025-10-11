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
    public class FavoriteService
    {
        public static FavoriteDTO Create(FavoriteDTO obj)
        {
            var cfg = new MapperConfiguration(c => c.CreateMap<FavoriteDTO, Favorite>());
            var mapper = new Mapper(cfg);
            var favorite = mapper.Map<Favorite>(obj);

            var data = DataAccessFactory.FavoriteData().Create(favorite);

            var cfg2 = new MapperConfiguration(c => c.CreateMap<Favorite, FavoriteDTO>());
            var mapper2 = new Mapper(cfg2);
            return data != null ? mapper2.Map<FavoriteDTO>(data) : null;
        }

        public static List<FavoriteDTO> GetClientFavorites(int clientId)
        {
            var data = DataAccessFactory.FavoriteData().Read();
            var clientFavorites = data.Where(f => f.ClientId == clientId).ToList();

            var cfg = new MapperConfiguration(c => c.CreateMap<Favorite, FavoriteDTO>());
            var mapper = new Mapper(cfg);
            return mapper.Map<List<FavoriteDTO>>(clientFavorites);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.FavoriteData().Delete(id);
        }
    }
}
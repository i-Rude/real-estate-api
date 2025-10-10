using DAL.Interfaces;
using DAL.Models;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IPropertyRepo PropertyData()
        {
            return new PropertyRepo();
        }

        public static IAgentRepo AgentData()
        {
            return new AgentRepo();
        }

        public static IClientRepo ClientData()
        {
            return new ClientRepo();
        }

        public static IFavoriteRepo FavoriteData()
        {
            return new FavoriteRepo();
        }
    }
}

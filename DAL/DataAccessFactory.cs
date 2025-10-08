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
        public static IRepo<Property, int, Property> PropertyData()
        {
            return new PropertyRepo();
        }

        public static IRepo<Agent, int, Agent> AgentData()
        {
            return new AgentRepo();
        }

        public static IRepo<Client, int, Client> ClientData()
        {
            return new ClientRepo();
        }
    }
}

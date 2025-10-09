using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAgentRepo
    {
        Agent Create(Agent obj);
        List<Agent> Read();
        Agent Read(int id);
        Agent Update(int id, Agent obj);
        bool Delete(int id);
    }
}

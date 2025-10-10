using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IClientRepo
    {
        Client Create(Client obj);
        List<Client> Read();
        Client Read(int id);
        Client Update(int id, Client obj);
        bool Delete(int id);
    }
}

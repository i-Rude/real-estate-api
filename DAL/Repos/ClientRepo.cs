using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ClientRepo : Repo, IRepo<Client, int, Client>
    {
        public Client Create(Client obj)
        {
            db.Clients.Add(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            db.Clients.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Client> Read()
        {
            return db.Clients.ToList();
        }

        public Client Read(int id)
        {
            return db.Clients.Find(id);
        }

        public Client Update(Client obj)
        {
            var ex = Read(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }
    }
}

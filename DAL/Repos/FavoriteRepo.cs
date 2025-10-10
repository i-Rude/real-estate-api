using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class FavoriteRepo : Repo, IFavoriteRepo
    {
        public Favorite Create(Favorite obj)
        {
            db.Favorites.Add(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            db.Favorites.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Favorite> Read()
        {
            return db.Favorites.ToList();
        }

        public Favorite Read(int id)
        {
            return db.Favorites.Find(id);
        }

        public Favorite Update(int id, Favorite obj)
        {
            var ex = Read(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }
    }
}

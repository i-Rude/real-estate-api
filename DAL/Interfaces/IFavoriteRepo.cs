using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IFavoriteRepo
    {
        Favorite Create(Favorite obj);

        List<Favorite> Read();
        Favorite Read(int id);

        Favorite Update(int id, Favorite obj);

        bool Delete(int id);
    }
}

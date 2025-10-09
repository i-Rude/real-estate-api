using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPropertyRepo
    {
        Property Create(Property obj);

        List<Property> Read();
        Property Read(int id);

        Property Update(int id, Property obj);

        bool Delete(int id);
    }
}

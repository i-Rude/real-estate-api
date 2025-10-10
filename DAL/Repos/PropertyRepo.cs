using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class PropertyRepo : Repo, IPropertyRepo
    {
        public Property Create(Property obj)
        {
            db.Properties.Add(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            db.Properties.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Property> Read()
        {
            return db.Properties.ToList();
        }

        public Property Read(int id)
        {
            return db.Properties.Find(id);
        }

        public Property Update(int id, Property obj)
        {
            var ex = Read(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }


        // Advanced Search
        public List<Property> Search(string location, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, int? minArea, int? maxArea, string type, string status)
        {
            var query = db.Properties.AsQueryable();
            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(p => p.Location.Contains(location));
            }
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }
            if (bedrooms.HasValue)
            {
                query = query.Where(p => p.Bedrooms == bedrooms.Value);
            }
            if (bathrooms.HasValue)
            {
                query = query.Where(p => p.Bathrooms == bathrooms.Value);
            }
            if (minArea.HasValue)
            {
                query = query.Where(p => p.AreaSqFt >= minArea.Value);
            }
            if (maxArea.HasValue)
            {
                query = query.Where(p => p.AreaSqFt <= maxArea.Value);
            }
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(p => p.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }
            return query.ToList();


        }
    }
}

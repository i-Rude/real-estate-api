using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class ClientFavoriteDTO : ClientDTO
    {
        public List<FavoriteDTO> Favorites { get; set; }
        public ClientFavoriteDTO()
        {
            Favorites = new List<FavoriteDTO>();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class AgentPropertyDTO : AgentDTO
    {
       public List<PropertyDTO> Properties { get; set; }

        public AgentPropertyDTO() 
        {
            Properties = new List<PropertyDTO>();
        }
    }
}

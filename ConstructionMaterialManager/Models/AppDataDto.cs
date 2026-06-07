using System.Collections.Generic;

namespace ConstructionMaterialManager.Models
{
    public class AppDataDto
    {
        public List<Material> Materials { get; set; }
        public List<Order> Orders { get; set; }
    }
}
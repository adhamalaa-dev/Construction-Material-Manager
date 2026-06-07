using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructionMaterialManager.Models
{
    //This class is used for saving and loading data
    public class AppData
    {
        public ObservableCollection<Material> Materials { get; set; }
        public ObservableCollection<Order> Orders { get; set; }

        // Constructor public AppData()
        public AppData()
        {
            Materials = new ObservableCollection<Material>();
            Orders = new ObservableCollection<Order>();
        }
    }
}

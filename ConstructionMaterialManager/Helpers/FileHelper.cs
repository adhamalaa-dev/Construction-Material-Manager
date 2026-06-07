using ConstructionMaterialManager.Models;
using Newtonsoft.Json;
using System.IO;
using System.Linq;

namespace ConstructionMaterialManager.Helpers
{
    public static class FileHelper
    {
        // This class is used for saving and loading data

        private static string _filePath = "appdata.json";

        public static void Save(AppData appData)
        {
            AppDataDto dto = new AppDataDto
            {
                Materials = appData.Materials.ToList(),
                Orders = appData.Orders.ToList()
            };

            string json = JsonConvert.SerializeObject(dto, Formatting.Indented);

            File.WriteAllText(_filePath, json);
        }

        public static void Load(AppData appData)
        {
            if (!File.Exists(_filePath))
                return;

            string json = File.ReadAllText(_filePath);

            AppDataDto dto = JsonConvert.DeserializeObject<AppDataDto>(json);

            if (dto == null)
                return;

            appData.Materials.Clear();
            appData.Orders.Clear();

            foreach (var material in dto.Materials)
                appData.Materials.Add(material);

            foreach (var order in dto.Orders)
                appData.Orders.Add(order);
        }
    }
}
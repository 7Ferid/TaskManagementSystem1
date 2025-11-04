using System.Collections.Generic;
using Newtonsoft.Json;
using TaskManagementSystem1.Models;
using System.IO;


namespace TaskManagementSystem1.Data
{
    public static class VerilenlerBazasi
    {
        private static string istifadeciYolu = "istifadeciler.json";
        private static string tapshiriqlarYolu = "tapshiriqlar.json";

        public static List<Istifadeci> Istifadeciler { get; set; } = new List<Istifadeci>();
        public static List<Tapshiriq> Tapshiriqlar { get; set; } = new List<Tapshiriq>();

        public static void Yukle()
        {
            if(File.Exists(istifadeciYolu))
                Istifadeciler = JsonConvert.DeserializeObject<List<Istifadeci>>(File.ReadAllText(istifadeciYolu)) ?? new List<Istifadeci>();
            else
            {
                // ilk dəfə proqram açılanda admin yaradırıq
                Istifadeciler.Add(new Istifadeci { Ad = "admin", Parol = "1234", Rol = "admin" });
                Saxla();
            }

            if (File.Exists(tapshiriqlarYolu))
                Tapshiriqlar = JsonConvert.DeserializeObject<List<Tapshiriq>>(File.ReadAllText(tapshiriqlarYolu)) ?? new List<Tapshiriq>();
        }

        public static void Saxla()
        {
            File.WriteAllText(istifadeciYolu, JsonConvert.SerializeObject(Istifadeciler, Formatting.Indented));
            File.WriteAllText(tapshiriqlarYolu, JsonConvert.SerializeObject(Tapshiriqlar, Formatting.Indented));
        }
    }
}


using System;
using System.IO;
using System.Web.Script.Serialization;

namespace WorkSync
{
    public class AdminRecord
    {
        public string AdminUsername { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
    }

    public class AdminData
    {
        private static string DataFile = "Admin.json";

        public static AdminRecord Load()
        {
            if (!File.Exists(DataFile))
            {
                return null;
            }

            string json = File.ReadAllText(DataFile);

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            return serializer.Deserialize<AdminRecord>(json);
        }

        public static void Save(AdminRecord admin)
        {
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string json = serializer.Serialize(admin);

            File.WriteAllText(DataFile, json);
        }
    }
}

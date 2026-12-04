
using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.IO;

namespace WorkSync
{
    public class EmployeeRecord
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }

        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }

        public string Status { get; set; }
        public string AssignedPC { get; set; }

        public DateTime JoinDate { get; set; }

        public string SessionToken { get; set; }
    }

   
public class EmployeeData
{
    public List<EmployeeRecord> Employees { get; set; }
    public int LastEmployeeSerial { get; set; }

    public EmployeeData()
{
    Employees = new List<EmployeeRecord>();
    LastEmployeeSerial = 199;
}

    private static string DataFile =
        "Employees.json";

    public static void Save(EmployeeData data)
    {
        JavaScriptSerializer serializer =
            new JavaScriptSerializer();

        string json = serializer.Serialize(data);

        File.WriteAllText(DataFile, json);
    }

    public static EmployeeData Load()
    {
        if (!File.Exists(DataFile))
        {
            return new EmployeeData();
        }

        string json = File.ReadAllText(DataFile);

        JavaScriptSerializer serializer =
            new JavaScriptSerializer();

        EmployeeData data =
            serializer.Deserialize<EmployeeData>(json);

        if (data == null)
        {
            return new EmployeeData();
        }

        return data;
    }
}

}


using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace WorkSync
{
    public class AttendanceRecord
    {
        public string EmployeeID { get; set; }
        public string PCName { get; set; }

        public DateTime AttendanceDate { get; set; }

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }

        public double BreakMinutes { get; set; }
        public double BreakWorkMinutes { get; set; }
        public double LunchWorkSeconds { get; set; }
        public double VerifiedWorkSeconds { get; set; }

        public double RegularWorkMinutes { get; set; }
        public double OvertimeMinutes { get; set; }
public double EarlyOvertimeMinutes { get; set; }
public double LateOvertimeMinutes { get; set; }

        public string AttendanceStatus { get; set; }
        public string OvertimeStatus { get; set; }
        public string SessionStatus { get; set; }
public DateTime? LastHeartbeat { get; set; }
    }

    public class AttendanceData
    {
        public List<AttendanceRecord> Records { get; set; }

        public AttendanceData()
        {
            Records = new List<AttendanceRecord>();
        }

        private static string FilePath
        {
            get
            {
                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Attendance.json");
            }
        }

        public void Save()
        {
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string json = serializer.Serialize(this);

            File.WriteAllText(FilePath, json);
        }

        public static AttendanceData Load()
        {
            if (!File.Exists(FilePath))
            {
                return new AttendanceData();
            }

            try
            {
                string json = File.ReadAllText(FilePath);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                AttendanceData data =
                    serializer.Deserialize<AttendanceData>(json);

                if (data == null)
                    return new AttendanceData();

                if (data.Records == null)
                    data.Records = new List<AttendanceRecord>();

                return data;
            }
            catch
            {
                return new AttendanceData();
            }
        }
    }
}

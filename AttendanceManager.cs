
using System;
using System.Linq;

namespace WorkSync
{
    public class AttendanceManager
    {
        private static readonly TimeSpan OfficeStart =
            new TimeSpan(10, 0, 0);

        private static readonly TimeSpan LunchStart =
            new TimeSpan(13, 0, 0);

        private static readonly TimeSpan LunchEnd =
            new TimeSpan(14, 0, 0);

        private static readonly TimeSpan OfficeEnd =
            new TimeSpan(18, 30, 0);

        public AttendanceRecord CheckIn(
            string employeeID,
            string pcName,
            DateTime checkInTime)
        {
            AttendanceData data = AttendanceData.Load();

            AttendanceRecord existing = data.Records.FirstOrDefault(
                r => r.EmployeeID == employeeID &&
                     r.CheckInTime.HasValue &&
                     r.CheckInTime.Value.Date == checkInTime.Date &&
                     r.CheckOutTime == null);

            if (existing != null)
                return existing;

            AttendanceRecord record = new AttendanceRecord();

            record.EmployeeID = employeeID;
            record.PCName = pcName;
            record.AttendanceDate = checkInTime.Date;
            record.CheckInTime = checkInTime;

            record.SessionStatus = "Active";
record.LastHeartbeat = checkInTime;

            record.AttendanceStatus =
                checkInTime.TimeOfDay > OfficeStart
                ? "Late"
                : "Present";

            record.OvertimeStatus = "Pending";

            data.Records.Add(record);
            data.Save();

            return record;
        }
public void UpdateHeartbeat(
    string employeeID,
    DateTime heartbeatTime,
    double lunchWorkSeconds)
{
    AttendanceData data = AttendanceData.Load();

    AttendanceRecord record = data.Records.FirstOrDefault(
        r => r.EmployeeID == employeeID &&
             r.CheckInTime.HasValue &&
             r.CheckOutTime == null);

    if (record == null)
        return;

    record.LastHeartbeat = heartbeatTime;
    record.SessionStatus = "Active";
    record.LunchWorkSeconds = lunchWorkSeconds;

    data.Save();
}
        public void CheckOut(
    string employeeID,
    DateTime checkOutTime,
    double lunchWorkSeconds)
        {
            AttendanceData data = AttendanceData.Load();

            AttendanceRecord record = data.Records.FirstOrDefault(
                r => r.EmployeeID == employeeID &&
                     r.CheckInTime.HasValue &&
                     r.CheckInTime.Value.Date == checkOutTime.Date &&
                     r.CheckOutTime == null);

            if (record == null)
            {
                throw new InvalidOperationException(
                    "No active attendance session found.");
            }

            record.CheckOutTime = checkOutTime;
            record.SessionStatus = "Completed";
            record.LastHeartbeat = checkOutTime;

            CalculateAttendance(record, lunchWorkSeconds);

            data.Save();
        }

        private void CalculateAttendance(
    AttendanceRecord record,
    double lunchWorkSeconds)
        {
            if (!record.CheckInTime.HasValue ||
                !record.CheckOutTime.HasValue)
                return;

            DateTime start = record.CheckInTime.Value;
            DateTime end = record.CheckOutTime.Value;

            if (end <= start)
            {
                throw new InvalidOperationException(
                    "Check-out time must be after check-in time.");
            }

            DateTime attendanceDate = start.Date;

            DateTime officeStart =
                attendanceDate.Add(OfficeStart);

            DateTime lunchStart =
                attendanceDate.Add(LunchStart);

            DateTime lunchEnd =
                attendanceDate.Add(LunchEnd);

            DateTime officeEnd =
                attendanceDate.Add(OfficeEnd);

            // Early Overtime
            double earlyOvertimeMinutes = 0;

            if (start < officeStart)
            {
                DateTime earlyEnd =
                    end < officeStart ? end : officeStart;

                if (earlyEnd > start)
                {
                    earlyOvertimeMinutes =
                        (earlyEnd - start).TotalMinutes;
                }
            }

            // Late Overtime
            double lateOvertimeMinutes = 0;

            if (end > officeEnd)
            {
                DateTime lateStart =
                    start > officeEnd ? start : officeEnd;

                if (end > lateStart)
                {
                    lateOvertimeMinutes =
                        (end - lateStart).TotalMinutes;
                }
            }

            // Total Overtime
            record.EarlyOvertimeMinutes =
                earlyOvertimeMinutes;

            record.LateOvertimeMinutes =
                lateOvertimeMinutes;

            record.OvertimeMinutes =
                earlyOvertimeMinutes + lateOvertimeMinutes;

          // Smart Lunch Break
DateTime breakStart =
    start > lunchStart ? start : lunchStart;

DateTime breakEnd =
    end < lunchEnd ? end : lunchEnd;

double lunchDurationMinutes = 0;

if (breakEnd > breakStart)
{
    lunchDurationMinutes =
        (breakEnd - breakStart).TotalMinutes;
}

// Lunch work cannot exceed the actual lunch overlap
double lunchWorkMinutes =
    Math.Min(
        lunchDurationMinutes,
        Math.Max(0, lunchWorkSeconds / 60.0));

// Remaining lunch time is actual break
record.BreakMinutes =
    lunchDurationMinutes - lunchWorkMinutes;

// Work performed during lunch
record.BreakWorkMinutes =
    lunchWorkMinutes;

// Regular Work
double totalMinutes =
    (end - start).TotalMinutes;

double regularMinutes =
    totalMinutes -
    lunchDurationMinutes -
    record.OvertimeMinutes +
    lunchWorkMinutes;

record.RegularWorkMinutes =
    Math.Max(0, regularMinutes);

            // Overtime Approval Status
            record.OvertimeStatus =
                record.OvertimeMinutes > 0
                ? "Pending"
                : "Not Applicable";
        }
public AttendanceRecord GetOpenSession(
    string employeeID)
{
    AttendanceData data = AttendanceData.Load();

    return data.Records.FirstOrDefault(
        r => r.EmployeeID == employeeID &&
             r.CheckInTime.HasValue &&
             r.CheckOutTime == null);
}
public bool IsSessionInterrupted(
    AttendanceRecord record)
{
    if (record == null ||
        record.CheckOutTime.HasValue)
        return false;

    if (!record.LastHeartbeat.HasValue)
        return true;

    TimeSpan elapsed =
        DateTime.Now - record.LastHeartbeat.Value;

    return elapsed.TotalSeconds > 30;
}
public void MarkSessionInterrupted(
    AttendanceRecord record)
{
    if (record == null)
        return;

    AttendanceData data = AttendanceData.Load();

    AttendanceRecord savedRecord =
        data.Records.FirstOrDefault(
            r => r.EmployeeID == record.EmployeeID &&
                 r.CheckInTime == record.CheckInTime &&
                 r.CheckOutTime == null);

    if (savedRecord == null)
        return;

    if (IsSessionInterrupted(savedRecord))
    {
        savedRecord.SessionStatus = "Interrupted";
        data.Save();
    }
}
        public bool ReviewOvertime(
            string employeeID,
            DateTime attendanceDate,
            bool approved)
        {
            AttendanceData data = AttendanceData.Load();

            AttendanceRecord record = data.Records.FirstOrDefault(
                r => r.EmployeeID == employeeID &&
                     r.CheckInTime.HasValue &&
                     r.CheckInTime.Value.Date == attendanceDate.Date);

            if (record == null ||
                record.OvertimeMinutes <= 0)
                return false;

            if (record.OvertimeStatus != "Pending")
                return false;

            record.OvertimeStatus =
                approved ? "Approved" : "Rejected";

            data.Save();

            return true;
        }
    }
}

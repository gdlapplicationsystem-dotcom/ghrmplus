using System;
using System.Data;
using BasicDataAccess;
using System.Data.SqlClient;
using System.Globalization;
using gHRM.Data.DBDetailModels.Payroll;
using System.Collections.Generic;
using gHRM.Core.Filters.Payroll;
using gHRM.Data.CodeFirstMigration;
using System.Linq;
using gHRM.Data.DBDetailModels.OverTimes;
using gHRM.Core.Filters.TimeKeepings;
using System.Data.Entity.Validation;
using gHRM.Core.Utilities.Constants;
using gHRM.Core.Filters.Employee;
using gHRM.Data.DBDetailModels.Employee;
using gHRM.Core.Utilities;
using BasicDataAccess.Data;
using gHRM.Data.CodeFirstMigration.Payroll;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Diagnostics;

namespace gHRM.Service.StoreProcedure
{
    public interface IEmployeeSPService
    {
        DataSet GetDataWithParameterIncrement<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class;
        DataSet GetDataWithParameter<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class;
        DataSet GetDataWithoutParameter(string storeProcedureName);
        List<EmployeeProfileModel> GetEmployeeProfileHeaderByFilter(EmployeeSearchFilter filter);
        List<DBPRComponentListViewModel> GetListingByFilter(PRComponentSearchFilter filter);
        IEnumerable<TimeKeepingReportModel> GetTimeKeepingReportDataByFilter(TimeKeepingReportSearchFilter filter);
        List<EmployeeBasicServiceBookModel> GetEmployeeServiceBookInfoListingByFilter(EmployeeSearchFilter filter);
        List<MonthlySalaryForServiceBookModel> GetMonthlySalaryForServiceBookListingByFilter(EmployeeSearchFilter filter);
        List<LeaveRecordServiceBookModel> GetLeaveRecordServiceBookListingByFilter(EmployeeSearchFilter filter);
        List<CaseNoSlNoModel> GetEmployeeWiseCaseHistoryServiceBookListingByFilter(EmployeeSearchFilter filter);
    }

    public class EmployeeSPService : IEmployeeSPService
    {
        public DataSet GetDataWithParameter<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class
        {
            using (var gbData = new gHRMDataAccess())
            {
                return gbData.GetDataOnDateset(storeProcedureName, target);
            }
        }

        public DataSet GetDataWithoutParameter(string storeProcedureName)
        {
            using (var gbData = new gHRMDataAccess())
            {
                return gbData.GetDataOnDatesetWithoutParam(storeProcedureName);
            }
        }

        public List<DBPRComponentListViewModel> GetListingByFilter(PRComponentSearchFilter filter)
        {
            var filterList = new List<DBPRComponentListViewModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var employeeTypeId = filter.EmployeeTypeId > 0 ? filter.EmployeeTypeId.ToString() : "NULL";
                    var employeeStatusId = filter.EmployeeStatusId > 0 ? filter.EmployeeStatusId.ToString() : "NULL";

                    var sqlCommand = $@"[prl].[PRComponent_GetComponentListByFilter]
                                '{employeeTypeId}',
                                '{employeeStatusId}'
                                ";

                    filterList = db.Database.SqlQuery<DBPRComponentListViewModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<DBPRComponentListViewModel>();
            }

            return filterList;
        }

        public IEnumerable<TimeKeepingReportModel> GetTimeKeepingReportDataByFilter(TimeKeepingReportSearchFilter filter)
        {
            var filterList = new List<TimeKeepingReportModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var sqlCommand = $@"[att].[SP_RPT_Timekeeping_ByEmployeeCode]
                                '{filter.EmployeeCode}',
                                '{Convert.ToDateTime(filter.StartDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)}',
                                '{Convert.ToDateTime(filter.EndDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)}',
                                {filter.PreparedBy}
                                ";

                    filterList = db.Database.SqlQuery<TimeKeepingReportModel>(sqlCommand)
                        .AsParallel().ToList();

                    //populate total overtime
                    if (filter.GHRMPlusCompany == GHRMPlusCompanyConstants.GrameenCommunications)
                        PopulateTotalOvertimeForGC(filterList, filter);
                    else
                        PopulateTotalOvertime(filterList, filter);
                }
            }
            catch (Exception ex)
            {
                filterList = new List<TimeKeepingReportModel>();
            }
            return filterList;
        }

        public List<EmployeeProfileModel> GetEmployeeProfileHeaderByFilter(EmployeeSearchFilter filter)
        {
            var filterList = new List<EmployeeProfileModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var sqlCommand = $@"[emp].[SP_RPT_PROFILE_EmployeeBasicInfo_Header] '{filter.EmployeeId}'";

                    filterList = db.Database.SqlQuery<EmployeeProfileModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<EmployeeProfileModel>();
            }
            return filterList;
        }

        public List<EmployeeBasicServiceBookModel> GetEmployeeServiceBookInfoListingByFilter(EmployeeSearchFilter filter)
        {
            var filterList = new List<EmployeeBasicServiceBookModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var employeeCode = !string.IsNullOrWhiteSpace(filter.EmployeeCode) ? $"'{filter.EmployeeCode}'" : "NULL";
                    var officeId = filter.OfficeId > 0 ? filter.OfficeId.ToString() : "NULL";
                    var departmentId = filter.DepartmentId > 0 ? filter.DepartmentId.ToString() : "NULL";

                    var sqlCommand = $@"[dbo].[Employee_GetEmployeeServiceBookInfo]
                                {employeeCode},
                                {officeId},
                                {departmentId}";

                    filterList = db.Database.SqlQuery<EmployeeBasicServiceBookModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<EmployeeBasicServiceBookModel>();
            }

            return filterList;
        }

        public List<MonthlySalaryForServiceBookModel> GetMonthlySalaryForServiceBookListingByFilter(EmployeeSearchFilter filter)
        {
            var filterList = new List<MonthlySalaryForServiceBookModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var employeeCode = !string.IsNullOrWhiteSpace(filter.EmployeeCode) ? $"'{filter.EmployeeCode}'" : "NULL";
                    var officeId = filter.OfficeId > 0 ? filter.OfficeId.ToString() : "NULL";
                    var departmentId = filter.DepartmentId > 0 ? filter.DepartmentId.ToString() : "NULL";

                    var sqlCommand = $@"[prl].[EmployeeMonthlySalaryApproved_MonthlySalaryForServiceBook]
                                {employeeCode},
                                {officeId},
                                {departmentId}";

                    filterList = db.Database.SqlQuery<MonthlySalaryForServiceBookModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<MonthlySalaryForServiceBookModel>();
            }

            return filterList;
        }

        public List<LeaveRecordServiceBookModel> GetLeaveRecordServiceBookListingByFilter(EmployeeSearchFilter filter)
        {
            var filterList = new List<LeaveRecordServiceBookModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var employeeCode = !string.IsNullOrWhiteSpace(filter.EmployeeCode) ? $"'{filter.EmployeeCode}'" : "NULL";
                    var officeId = filter.OfficeId > 0 ? filter.OfficeId.ToString() : "NULL";
                    var departmentId = filter.DepartmentId > 0 ? filter.DepartmentId.ToString() : "NULL";
                    var leaveTypeId = filter.LeaveTypeId > 0 ? filter.LeaveTypeId.ToString() : "NULL";

                    var sqlCommand = $@"[leave].[LeaveHistory_GetLeaveRecordServiceBook]
                                {employeeCode},
                                {officeId},
                                {departmentId},
                                {leaveTypeId}";

                    filterList = db.Database.SqlQuery<LeaveRecordServiceBookModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<LeaveRecordServiceBookModel>();
            }

            return filterList;
        }

        public List<CaseNoSlNoModel> GetEmployeeWiseCaseHistoryServiceBookListingByFilter(EmployeeSearchFilter filter)
        {
            var filterList = new List<CaseNoSlNoModel>();

            try
            {
                using (var db = new gHRMDBContext())
                {
                    var employeeCode = !string.IsNullOrWhiteSpace(filter.EmployeeCode) ? $"'{filter.EmployeeCode}'" : "NULL";
                    var officeId = filter.OfficeId > 0 ? filter.OfficeId.ToString() : "NULL";
                    var departmentId = filter.DepartmentId > 0 ? filter.DepartmentId.ToString() : "NULL";

                    var sqlCommand = $@"[disc].[DiscCaseMaster_GetEmployeeWiseCaseHistoryServiceBook]
                                {employeeCode},
                                {officeId},
                                {departmentId}";

                    filterList = db.Database.SqlQuery<CaseNoSlNoModel>(sqlCommand)
                        .AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {
                filterList = new List<CaseNoSlNoModel>();
            }

            return filterList;
        }

        #region Private Methods

        private void PopulateTotalOvertimeForGC(List<TimeKeepingReportModel> filterList, TimeKeepingReportSearchFilter filter)
        {
            if (filterList.Any())
            {
                var holidayDeclarations = new List<AttHolidayDeclaration>();
                var overtimeExceptions = new List<OvertimeException>();
                var exceptionalTimeKeepingList = new List<EmployeeTimeKeepingException>();

                double totalOvertime = 0, totalHours = 0, totalMinutes = 0, totalSeconds = 0;

                var employee = GetEmployeeByCode(filter.EmployeeCode);
                if (employee == null && employee.EmployeeId == 0)
                    return;

                filter.EmployeeId = (int)employee.EmployeeId;

                //Get Holiday Declaration form [AttHolidayDeclaration]
                if (employee.IsOverTime.Value && employee.IsOvertimeException)
                {
                    overtimeExceptions = GetOvertimeExceptions(filter);
                    holidayDeclarations = GetHolidayDeclaration(filter);
                }

                if (employee.DesignationId.ToString() == GCDesignationConstants.Driver)
                {
                    //Get employeetime keeping exceptions
                    exceptionalTimeKeepingList = GetEmployeeTimeKeepingExceptions(filter);
                }

                foreach (var item in filterList)
                {
                    if (employee.IsOverTime.Value && employee.IsOvertimeException)
                    {
                        var overtime = item.OverTime;

                        //Get Overtime Exception
                        overtime = GetOvertimeException(holidayDeclarations, overtimeExceptions, item, overtime);

                        try
                        {
                            if (string.IsNullOrWhiteSpace(overtime))
                                overtime = "00:00:00";

                            item.OverTime = overtime;

                            //let's fragmented item
                            var fragmentedWorkingHour = item.WorkingHour.Split(':');

                            if (overtime.Split(':').Length < 3)
                            {
                                overtime = "00:00:00";
                                item.OverTime = overtime;
                            }

                            if (fragmentedWorkingHour.Length < 3)
                                item.WorkingHour = "00:00:00";

                            var fragmentedOvertime = overtime.Split(':');

                            //Populate Overtimes
                            PopulateOvertimes(filter, ref totalHours, ref totalMinutes, ref totalSeconds, item, fragmentedOvertime);
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                    else if (employee.DesignationId.ToString() == GCDesignationConstants.Driver)
                    {
                        try
                        {
                            var overtime = item.OverTime;
                            if (!exceptionalTimeKeepingList.Any(f => f.EventDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) == Convert.ToDateTime(item.AttendanceDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)))
                            {
                                overtime = "00:00:00";
                                item.OverTime = overtime;
                            }

                            if (string.IsNullOrWhiteSpace(item.OverTime)) 
                                continue;                            

                            //let's fragmented item
                            var fragmentedWorkingHour = item.WorkingHour.Split(':');

                            if (overtime.Split(':').Length < 3)
                            {
                                overtime = "00:00:00";
                                item.OverTime = overtime;
                            }

                            if (fragmentedWorkingHour.Length < 3)
                                item.WorkingHour = "00:00:00";

                            var fragmentedOvertime = overtime.Split(':');

                            totalHours += Convert.ToDouble(fragmentedOvertime[0]);
                            totalMinutes += Convert.ToDouble(fragmentedOvertime[1]);
                            totalSeconds += Convert.ToDouble(fragmentedOvertime[2]);
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        try
                        {
                            if (string.IsNullOrWhiteSpace(item.OverTime))
                                continue;

                            var overtime = item.OverTime;

                            //let's fragmented item
                            var fragmentedWorkingHour = item.WorkingHour.Split(':');

                            if (overtime.Split(':').Length < 3)
                            {
                                overtime = "00:00:00";
                                item.OverTime = overtime;
                            }

                            if (fragmentedWorkingHour.Length < 3)
                                item.WorkingHour = "00:00:00";

                            var fragmentedOvertime = overtime.Split(':');

                            totalHours += Convert.ToDouble(fragmentedOvertime[0]);
                            totalMinutes += Convert.ToDouble(fragmentedOvertime[1]);
                            totalSeconds += Convert.ToDouble(fragmentedOvertime[2]);
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                }

                totalOvertime = totalHours + totalMinutes / 60 + (totalSeconds / (60 * 60));

                var overTimeHourSUMInText = $"{totalHours} Hours {totalMinutes} Minutes {totalSeconds} Seconds";

                filterList.ForEach(f => f.OverTimeHourSUM = String.Format("{0:0.##}", totalOvertime));
            }
        }

        private List<EmployeeTimeKeepingException> GetEmployeeTimeKeepingExceptions(TimeKeepingReportSearchFilter filter)
        {
            var exceptionalTimeKeepingList = new List<EmployeeTimeKeepingException>();
            try
            {
                var sqlCommand = $@"SELECT *
                                FROM att.EmployeeTimeKeepingException tke
                                WHERE (tke.EventDate BETWEEN '{Convert.ToDateTime(filter.StartDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)}' AND '{Convert.ToDateTime(filter.EndDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)}') 
                                AND tke.EmployeeId = {filter.EmployeeId}
                                AND tke.IsActive = 1";
           
                using (var db = new gHRMDBContext())
                {
                    exceptionalTimeKeepingList = db.Database.SqlQuery<EmployeeTimeKeepingException>(sqlCommand).AsParallel().ToList();
                }
            }
            catch (Exception ex)
            {

            }

            return exceptionalTimeKeepingList;
        }

        private void PopulateTotalOvertime(List<TimeKeepingReportModel> filterList, TimeKeepingReportSearchFilter filter)
        {
            if (filterList.Any())
            {
                double totalOvertime = 0, totalHours = 0, totalMinutes = 0, totalSeconds = 0;

                var employee = GetEmployeeByCode(filter.EmployeeCode);
                if (employee == null && employee.EmployeeId == 0)
                    return;

                filter.EmployeeId = (int)employee.EmployeeId;

                foreach (var item in filterList)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(item.OverTime))
                            continue;

                        var overtime = item.OverTime;

                        //let's fragmented item
                        var fragmentedWorkingHour = item.WorkingHour.Split(':');

                        if (overtime.Split(':').Length < 3)
                        {
                            overtime = "00:00:00";
                            item.OverTime = overtime;
                        }

                        if (fragmentedWorkingHour.Length < 3)
                            item.WorkingHour = "00:00:00";

                        var fragmentedOvertime = overtime.Split(':');

                        totalHours += Convert.ToDouble(fragmentedOvertime[0]);
                        totalMinutes += Convert.ToDouble(fragmentedOvertime[1]);
                        totalSeconds += Convert.ToDouble(fragmentedOvertime[2]);
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }

                totalOvertime = totalHours + totalMinutes / 60 + (totalSeconds / (60 * 60));

                var overTimeHourSUMInText = $"{totalHours} Hours {totalMinutes} Minutes {totalSeconds} Seconds";

                filterList.ForEach(f => f.OverTimeHourSUM = String.Format("{0:0.##}", totalOvertime));
            }
        }

        private void PopulateOvertimes(TimeKeepingReportSearchFilter filter, ref double totalHours, ref double totalMinutes, ref double totalSeconds, TimeKeepingReportModel item, string[] fragmentedOvertime)
        {
            if (filter.GHRMPlusCompany == GHRMPlusCompanyConstants.GrameenCommunications)
            {
                var totalHour = Convert.ToDouble(fragmentedOvertime[0]);
                if (totalHour < 8)
                {
                    totalHours += Convert.ToDouble(fragmentedOvertime[0]);
                    totalMinutes += Convert.ToDouble(fragmentedOvertime[1]);
                    totalSeconds += Convert.ToDouble(fragmentedOvertime[2]);
                }
                else
                {
                    totalHours += 8;
                    totalMinutes += 0;
                    totalSeconds += 0;

                    item.OverTime = $"08:00:00";
                }
            }
            else
            {
                totalHours += Convert.ToDouble(fragmentedOvertime[0]);
                totalMinutes += Convert.ToDouble(fragmentedOvertime[1]);
                totalSeconds += Convert.ToDouble(fragmentedOvertime[2]);
            }
        }


        private string GetOvertimeException(List<AttHolidayDeclaration> holidayDeclarations, List<OvertimeException> overtimeExceptions, TimeKeepingReportModel item, string overTime)
        {
            if (!holidayDeclarations.Any())
            {
                overTime = "00:00:00";
                return overTime;
            }

            //get OvertimeException
            var overtimeException = GetOvertimeException(overtimeExceptions, item);
            if (overtimeException == null)
            {
                overTime = "00:00:00";
                return overTime;
            }

            var overtimeHolidayDeclaration = GetOvertimeHolidayDeclaration(holidayDeclarations, overtimeException);

            //TODO: for testing
            //if (item.AttendanceDate == "Jul  5 2020 12:00AM")
            //{
            //    var attendanceDate = Convert.ToDateTime(item.AttendanceDate);
            //}

            if (!overtimeHolidayDeclaration.Any(f => f.HolidayDate == Convert.ToDateTime(item.AttendanceDate)))
            {
                overTime = "00:00:00";
                return overTime;
            }

            return overTime;
        }


        #endregion

        public DataSet GetDataWithParameterIncrement<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class
        {
            using (var gbData = new IncrementDataAccess())
            {
                return gbData.GetDataOnDateset(storeProcedureName, target);
            }
        }


        #region Private Methods

        private List<OvertimeException> GetOvertimeExceptions(TimeKeepingReportSearchFilter filter)
        {
            var listins = new List<OvertimeException>();
            var currentdate = DateTime.Now;
            using (var db = new gHRMDBContext())
            {
                listins = db.OvertimeExceptions
                    .Where(f => f.IsActive && f.EmployeeId == filter.EmployeeId)
                    .AsParallel().ToList();
            }

            return listins;
        }

        private OvertimeException GetOvertimeException(List<OvertimeException> overtimeExceptions, TimeKeepingReportModel timeKeepingReport)
        {
            var overtimeException = new OvertimeException();
            overtimeException = overtimeExceptions
                .FirstOrDefault(f =>
                                f.IsActive
                            && f.EmployeeId == timeKeepingReport.EmployeeId
                            && (
                                    f.EffectiveStartDate <= Convert.ToDateTime(timeKeepingReport.AttendanceDate)
                                    || f.EffectiveEndDate >= Convert.ToDateTime(timeKeepingReport.AttendanceDate)
                                )
                            );

            return overtimeException;
        }

        private List<AttHolidayDeclaration> GetOvertimeHolidayDeclaration(List<AttHolidayDeclaration> attHolidayDeclarations, OvertimeException overtimeException)
        {
            var listing = new List<AttHolidayDeclaration>();

            if (overtimeException.ExceptionType == OvertimeExceptionTypeConstants.Weekend)
                listing = attHolidayDeclarations
                            .Where(f => f.AttHolidayTypeId == Convert.ToInt32(OvertimeExceptionTypeConstants.Weekend)
                       ).AsParallel().ToList();

            if (overtimeException.ExceptionType == OvertimeExceptionTypeConstants.PublicHoliday)
                listing = attHolidayDeclarations
                            .Where(f => f.AttHolidayTypeId != Convert.ToInt32(OvertimeExceptionTypeConstants.Weekend)
                       ).AsParallel().ToList();

            else if (overtimeException.ExceptionType == OvertimeExceptionTypeConstants.WeekendAndPublicHoliday)
                listing = attHolidayDeclarations;

            return listing;
        }

        private List<AttHolidayDeclaration> GetHolidayDeclaration(TimeKeepingReportSearchFilter filter)
        {
            var listing = new List<AttHolidayDeclaration>();
            var holidayYearStart = filter.StartDate.Value.Year;
            var holidayYearEnd = filter.EndDate.Value.Year;
            using (var db = new gHRMDBContext())
            {
                listing = db.AttHolidayDeclarations
                    .Where(f => f.IsActive == true
                       && (f.HolidayYear >= holidayYearStart && f.HolidayYear <= holidayYearEnd)
                ).AsParallel().ToList();
            }

            return listing;
        }

        private Employee GetEmployeeByCode(string employeeCode)
        {
            var employee = new Employee();
            var currentdate = DateTime.Now;
            using (var db = new gHRMDBContext())
            {
                employee = db.Employees
                    .FirstOrDefault(f => f.IsActive && f.EmployeeCode == employeeCode);
            }

            return employee;
        }

        #endregion

    }
}

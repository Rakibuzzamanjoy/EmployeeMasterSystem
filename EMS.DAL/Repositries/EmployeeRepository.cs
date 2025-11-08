using EMS.DAL.Context;
using EMS.DAL.Models;
using EMS.DAL.Models.SP;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Repositries
{
    public interface IEmployeeRepository
    {
        Task<EmployeeMaster>CreateNewEmployeeMaster(EmployeeMaster employeeInfo);
        Task<EmployeeOfficial> CreateNewEmployeeOffice(EmployeeOfficial officeInfo);
        Task<List<EmployeeDetailList>> GetEmployeesDetailList();

        Task<Attendance> CreateEmployeeAttendance(Attendance attendanceInfo);

        Task<Attendance> UpdateEmployeeAttendance(Attendance attendanceInfo);
        Task<List<EmployeeMaster>> GetEmployees();
        Task<List<CurrentAttendance>> GetCurrentAttendance();
        Task<object> GetEmployeeByCode(string code);
        Task<EmployeeMaster> ModifyMasterInfo(EmployeeMaster masterInfo);
        Task<EmployeeOfficial> ModifyOfficeInfo(EmployeeOfficial officeInfo);
        Task<List<EmployeeAttendanceReport>> GetEmployeeAttendanceReport(DateTime fdate, DateTime tdate);
        Task<EmployeeMaster> EmployeeJobConfirmation(EmployeeMaster res);
        Task<EmployeeMaster> EmployeeJobTermination(EmployeeMaster res);
        Task<Attendance> SearchEmployeeAttendance(string employeeCode, DateTime adate);
    }
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public EmployeeRepository(ApplicationDbContext context) 
        {
            _dbContext = context;
        }

        public async Task<EmployeeMaster> CreateNewEmployeeMaster(EmployeeMaster employeeInfo)
        {
            try
            {
                _dbContext.EmployeeMaster.Add(employeeInfo);
                await _dbContext.SaveChangesAsync();
                return employeeInfo;
            }
            catch(Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public async Task<EmployeeOfficial> CreateNewEmployeeOffice(EmployeeOfficial officeInfo)
        {
            _dbContext.EmployeeOfficial.Add(officeInfo);
            await _dbContext.SaveChangesAsync();
            return officeInfo;
        }
        public async Task<List<EmployeeDetailList>> GetEmployeesDetailList()
        {
            var employee = await _dbContext.EmployeeDetailLists.FromSqlRaw("EXEC sp_GetEmployeDetailList").ToListAsync();
            return employee;
        }

        public async Task<List<EmployeeMaster>> GetEmployees()
        {
            var result = await _dbContext.EmployeeMaster.ToListAsync();
            return result;
        }

        public async Task<object> GetEmployeeByCode(string code)
        {
            var result = await (from emp in _dbContext.EmployeeMaster
                                join official in _dbContext.EmployeeOfficial
                                on emp.EmployeeCode equals official.EmployeeCode into empOfficial
                                from official in empOfficial.DefaultIfEmpty() // Left join
                                where emp.EmployeeCode == code
                                select new
                                {
                                    emp.EmployeeCode,
                                    emp.EmployeeName,
                                    emp.EmployeePhone,
                                    emp.EmployeeEmail,
                                    emp.DateOfJoining,
                                   
                                    Salary = official != null ? official.Salary : (decimal?)null,
                                    Department = official != null ? official.Department : null,
                                    Designation = official != null ? official.Designation : null,
                                    OfficeLocation = official != null ? official.OfficeLocation : null
                                }).FirstOrDefaultAsync();
            return result;
        }

        public async Task<EmployeeMaster> ModifyMasterInfo(EmployeeMaster masterInfo)
        {
            try
            {
                var oldInfo = await _dbContext.EmployeeMaster.FirstOrDefaultAsync(x => x.EmployeeCode == masterInfo.EmployeeCode);
                if (oldInfo != null)
                {
                    oldInfo.EmployeeName = masterInfo.EmployeeName;
                    oldInfo.EmployeePhone = masterInfo.EmployeePhone;
                    oldInfo.EmployeeEmail = masterInfo.EmployeeEmail;
                    oldInfo.ModifiedDate = DateTime.Now;

                    _dbContext.EmployeeMaster.Update(oldInfo);
                    await _dbContext.SaveChangesAsync();
                    return oldInfo;
                }
                return null;
            }
            catch(Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public async Task<EmployeeOfficial> ModifyOfficeInfo(EmployeeOfficial officeInfo)
        {
            try
            {
                var oldInfo = await _dbContext.EmployeeOfficial.FirstOrDefaultAsync(x => x.EmployeeCode == officeInfo.EmployeeCode);
                if (oldInfo != null)
                {
                    oldInfo.Department = officeInfo.Department;
                    oldInfo.Designation = officeInfo.Designation;
                    oldInfo.Salary = officeInfo.Salary;
                    oldInfo.OfficeLocation = officeInfo.OfficeLocation;
                    oldInfo.ModifiedDate = DateTime.Now;

                    _dbContext.EmployeeOfficial.Update(oldInfo);
                    await _dbContext.SaveChangesAsync();
                    return oldInfo;
                }
                return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public async Task<Attendance> CreateEmployeeAttendance(Attendance attendanceInfo)
        {
            if(attendanceInfo.CheckInTime != null)
            {
                attendanceInfo.Status = AttendanceStatus.Present.ToString();
            }
            if (attendanceInfo.CheckInTime == null)
            {
                attendanceInfo.Status = AttendanceStatus.Absent.ToString();
            }

            _dbContext.Attendance.Add(attendanceInfo);
            await _dbContext.SaveChangesAsync();
            return attendanceInfo;
        }

        public async Task<Attendance> UpdateEmployeeAttendance(Attendance attendanceInfo)
        {
            var res = await _dbContext.Attendance.FirstOrDefaultAsync(x => x.EmployeeCode == attendanceInfo.EmployeeCode && x.AttendanceDate == attendanceInfo.AttendanceDate);
            if (res != null)
            {
                res.CheckOutTime = attendanceInfo.CheckOutTime;
                res.ModifiedDate = DateTime.Now;

                _dbContext.Attendance.Update(res);
                await _dbContext.SaveChangesAsync();
                return res;
            }
            return null;
            
        }

        public async Task<List<CurrentAttendance>> GetCurrentAttendance()
        {
            var data = await _dbContext.GetCurrentAttendances.FromSqlRaw("EXEC sp_MarkCurrentAttendance").ToListAsync();
            return data;
        }

        public async Task<List<EmployeeAttendanceReport>> GetEmployeeAttendanceReport(DateTime fdate, DateTime tdate)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@FromDate", fdate),
                    new SqlParameter("@ToDate", tdate)
                };

                var data = await _dbContext.EmployeeAttendanceReports
                    .FromSqlRaw("EXEC sp_GetEmployeeAttendanceReport @FromDate, @ToDate", parameters)
                    .AsNoTracking()
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeMaster> EmployeeJobConfirmation(EmployeeMaster res)
        {
            var result = await _dbContext.EmployeeMaster.FirstOrDefaultAsync(x=>x.EmployeeCode == res.EmployeeCode);
            if (result != null) 
            {
                result.DateOfConfirmation = res.DateOfConfirmation;
                result.ModifiedDate = DateTime.Now;

                _dbContext.EmployeeMaster.Update(result);
                await _dbContext.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<EmployeeMaster> EmployeeJobTermination(EmployeeMaster res)
        {
            var result = await _dbContext.EmployeeMaster.FirstOrDefaultAsync(x => x.EmployeeCode == res.EmployeeCode);
            if (result != null)
            {
                result.DateOfConfirmation = res.DateOfConfirmation;
                result.ModifiedDate = DateTime.Now;
                result.IsActive = false;               

                _dbContext.EmployeeMaster.Update(result);
                await _dbContext.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<Attendance> SearchEmployeeAttendance(string employeeCode, DateTime adate)
        {
            var data = await _dbContext.Attendance.FirstOrDefaultAsync(x => x.EmployeeCode == employeeCode && x.AttendanceDate == adate);
            return data;
        }
    }
}

using AutoMapper;
using EMS.BLL.DTOs;
using EMS.DAL.Models;
using EMS.DAL.Models.SP;
using EMS.DAL.Repositries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.BLL.Services
{   
    public interface IEmployeeServices
    {
        Task<EmployeeMaster> CreateNewEmployee(EmployeeCreateModel employeeInfo);
        Task<List<EmployeeDetailList>> GetEmployeesDetailList();
        Task<List<CurrentAttendance>> GetCurrentAttendance();
        Task<Attendance> CreateEmployeeAttendance(AttendanceDTO attendanceInfo);

        Task<Attendance> UpdateEmployeeAttendance(AttendanceDTO attendanceInfo);
        Task<List<EmployeeMaster>> GetEmployees();
        Task<object> GetEmployeeByCode(string code);
        Task<EmployeeMaster> ModifyEmployeeInformation(EmployeeCreateModel employee);
        Task<List<EmployeeAttendanceReport>> GetEmployeeAttendanceReport(DateTime fdate, DateTime tdate);
        Task<EmployeeMaster> EmployeeJobConfirmation(EmployeeMasterDTO employee);

        Task<EmployeeMaster> EmployeeJobTermination(EmployeeMasterDTO employee);
        Task<Attendance> SearchEmployeeAttendance(string employeeCode, DateTime adate);
    }

    public class EmployeeServices : IEmployeeServices
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        public EmployeeServices(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public async Task<EmployeeMaster> CreateNewEmployee(EmployeeCreateModel employeeInfo)
        {
            var employee = new EmployeeMaster
            {
                EmployeeCode = employeeInfo.EmployeeCode,
                EmployeeName = employeeInfo.EmployeeName,
                EmployeePhone = employeeInfo.EmployeePhone,
                EmployeeEmail = employeeInfo.EmployeeEmail,
                DateOfBirth = employeeInfo.DateOfBirth,
                DateOfJoining = employeeInfo.DateOfJoining,                
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var result = await _employeeRepository.CreateNewEmployeeMaster(employee);

            var officeInfo = new EmployeeOfficial
            {
                EmployeeCode = employeeInfo.EmployeeCode,
                Salary = employeeInfo.Salary,
                Department = employeeInfo.Department,
                Designation = employeeInfo.Designation,
                CreatedDate = DateTime.Now,
                OfficeLocation = employeeInfo.OfficeLocation
            };
            await _employeeRepository.CreateNewEmployeeOffice(officeInfo);
            return result;

        }
        public async Task<List<EmployeeDetailList>> GetEmployeesDetailList()
        {
            var result = await _employeeRepository.GetEmployeesDetailList();            
            return result;
        }

        public async Task<List<EmployeeMaster>> GetEmployees()
        {
            return await _employeeRepository.GetEmployees();
        }

        public async Task<object> GetEmployeeByCode(string code)
        {
            return await _employeeRepository.GetEmployeeByCode(code);
        }

        public async Task<EmployeeMaster> ModifyEmployeeInformation(EmployeeCreateModel employee)
        {
            var masterInfo = new EmployeeMaster
            {
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.EmployeeName,
                EmployeePhone = employee.EmployeePhone,
                EmployeeEmail = employee.EmployeeEmail,
            };
            var updatedMasterInfo = await _employeeRepository.ModifyMasterInfo(masterInfo);

            var officeInfo = new EmployeeOfficial
            {
                EmployeeCode = employee.EmployeeCode,
                Designation = employee.Designation,
                Department = employee.Department,
                Salary = employee.Salary,
                OfficeLocation = employee.OfficeLocation,
            };
            var updatedOfficeInfo = await _employeeRepository.ModifyOfficeInfo(officeInfo);

            return updatedMasterInfo;
        }

        public async Task<List<CurrentAttendance>> GetCurrentAttendance()
        {
            return await _employeeRepository.GetCurrentAttendance();
        }

        public async Task<Attendance> CreateEmployeeAttendance(AttendanceDTO attendanceInfo)
        {
            var data = _mapper.Map<Attendance>(attendanceInfo);
            return await _employeeRepository.CreateEmployeeAttendance(data);
        }
        public async Task<Attendance> UpdateEmployeeAttendance(AttendanceDTO attendanceInfo)
        {
            var data = _mapper.Map<Attendance>(attendanceInfo);
            return await _employeeRepository.UpdateEmployeeAttendance(data);
        }

        public async Task<List<EmployeeAttendanceReport>> GetEmployeeAttendanceReport(DateTime fdate, DateTime tdate)
        {
            var data = await _employeeRepository.GetEmployeeAttendanceReport(fdate, tdate);
            return data;
        }

        public async Task<EmployeeMaster> EmployeeJobConfirmation(EmployeeMasterDTO employee)
        {
            var res = _mapper.Map<EmployeeMaster>(employee);
            var data = await _employeeRepository.EmployeeJobConfirmation(res);
            return data;
        }
       
        public async Task<EmployeeMaster> EmployeeJobTermination(EmployeeMasterDTO employee)
        {
            var res = _mapper.Map<EmployeeMaster>(employee);
            var data = await _employeeRepository.EmployeeJobTermination(res);
            return data;
        }

        public async Task<Attendance> SearchEmployeeAttendance(string employeeCode, DateTime adate)
        {
            var result = await _employeeRepository.SearchEmployeeAttendance(employeeCode, adate);
            return result;
        }
    }
}

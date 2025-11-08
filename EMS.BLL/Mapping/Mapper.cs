using AutoMapper;
using EMS.BLL.DTOs;
using EMS.DAL.Models;
using EMS.DAL.Models.SP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.BLL.Mapping
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<EmployeeMaster, EmployeeMasterDTO>().ReverseMap();
            CreateMap<EmployeeOfficial, EmployeeOfficialDTO>().ReverseMap();
            CreateMap<Attendance, AttendanceDTO>().ReverseMap();
            CreateMap<EmployeeDetailList, EmployeeDetailListDTO>();
            CreateMap<EmployeeAttendanceReport, EmployeeAttendanceReportDTO>();

            CreateMap<CurrentAttendance, CurrentAttendanceDTO>();
        }
    }
}

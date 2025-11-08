using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.BLL.DTOs
{
    public class EmployeeCreateModel
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePhone { get; set; }
        public string EmployeeEmail { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime DateOfConfirmation { get; set; }
        public decimal Salary { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string? OfficeLocation { get; set; }
    }
}

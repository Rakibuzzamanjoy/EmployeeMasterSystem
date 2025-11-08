using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Models.SP
{
    public class EmployeeDetailList
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePhone { get; set; }
        public string EmployeeEmail { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }
}

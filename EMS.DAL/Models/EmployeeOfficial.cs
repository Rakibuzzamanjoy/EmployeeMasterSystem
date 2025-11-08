using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Models
{
    public class EmployeeOfficial
    {
        public int Id { get; set; }

        required
        public string EmployeeCode { get; set; }

        required
        public string Designation { get; set; }

        required
        public string Department { get; set; }    
        public string? OfficeLocation { get; set; }
        public decimal Salary { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

    }
}

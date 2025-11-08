using EMS.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EMS.BLL.DTOs
{
    public class EmployeeMasterDTO
    {
        public int Id { get; set; }
      
        [Required]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        public string EmployeeName { get; set; } = string.Empty;

        [Required] 
        public string EmployeePhone { get; set; } = string.Empty;

        public string? EmployeeEmail { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; } 

        [Required]
        public DateTime DateOfJoining { get; set; }
 
        public DateTime? DateOfConfirmation { get; set; }

        public DateTime? DateOfTermination { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;   

        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

    }
}

using EMS.BLL.DTOs;
using EMS.BLL.Services;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace EMS.Web.Controllers.EmployeeController
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeService;
        public EmployeeController(IEmployeeServices employeeServices)
        {
            _employeeService = employeeServices;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewEmployee([FromBody] EmployeeCreateModel employeeInfo)
        {
            var employees = await _employeeService.CreateNewEmployee(employeeInfo);
            if (employees != null) {
                return Json(new { Success = true, Message = "Employee created successfully" });
            }
            return Json(new { Success = false, Message = "Employee creation failed" });
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesDetailList()
        {
            var employees = await _employeeService.GetEmployeesDetailList();
            return Ok(employees);

        }
        [HttpGet]
        public async Task<IActionResult> GetCurrentAttendance()
        {
            var employees = await _employeeService.GetCurrentAttendance();
            return Ok(employees);

        }
        
        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            var employees = await _employeeService.GetEmployees();
            return Ok(employees);

        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeByCode(string code)
        {
            var employees = await _employeeService.GetEmployeeByCode(code);
            return Ok(employees);

        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeAttendance([FromBody] AttendanceDTO attendanceInfo)
        {
            var attendance = await _employeeService.CreateEmployeeAttendance(attendanceInfo);
            if (attendance != null)
            {
                return Json(new { Success = true, Message = "Employee Attendance created successfully" });
            }
            return Json(new { Success = false, Message = "Employee Attendance creation failed" });
        }

        [HttpPut]
        public async Task<IActionResult> ModifyEmployeeInformation([FromBody] EmployeeCreateModel employee)
        {
            var result = await _employeeService.ModifyEmployeeInformation(employee);
            if(result != null)
            {
                return Json(new { Success = true, Message = "Information Update Successful!" });
            }
            return Json(new { Success = false, Message = "Information Update Failed!" });
        }

        [HttpGet]
        public async Task<object> EmployeeReport(DateTime fdate, DateTime tdate, bool isExcel)
        {
            var result = await _employeeService.GetEmployeeAttendanceReport(fdate, tdate);

            if (result.Count > 0)
            {
                if (isExcel)
                {

                    ExcelPackage.License.SetNonCommercialPersonal("Joy");
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("EmployeeAttendanceReport");
                        int row = 1;
                        int col = 1;
                        var range = worksheet.Cells["1:row"];
                        range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                        worksheet.Cells[row, col++].Value = "Employee Code";
                        worksheet.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "Employee Name";
                        worksheet.Cells[row, 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "Department";
                        worksheet.Cells[row, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 3].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "Designation";
                        worksheet.Cells[row, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 4].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 4].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "AttendanceDate";
                        worksheet.Cells[row, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 5].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "TimeIn";
                        worksheet.Cells[row, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 6].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 6].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "TimeOut";
                        worksheet.Cells[row, 7].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 7].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 7].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        worksheet.Cells[row, col++].Value = "Status";
                        worksheet.Cells[row, 8].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 8].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[row, 8].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                        row++;
                        col = 1;

                        foreach (var i in result)
                        {
                            worksheet.Cells[row, col++].Value = i.EmployeeCode;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.EmployeeName;
                            worksheet.Cells[row, 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.Department;
                            worksheet.Cells[row, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.Designation;
                            worksheet.Cells[row, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.AttendanceDate.ToString("dd-MM-yyyy");
                            worksheet.Cells[row, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.TimeIn;
                            worksheet.Cells[row, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.TimeOut;
                            worksheet.Cells[row, 7].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            worksheet.Cells[row, col++].Value = i.Status;
                            worksheet.Cells[row, 8].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            row++;
                            col = 1;
                        }
                        byte[] fileBytes = excelPackage.GetAsByteArray();
                        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EmployeeAttendanceReport.xlsx");

                    }
                }
                return Json(result);                
            }            
            return Json("No data found");
        }

        [HttpPut]
        public async Task<IActionResult> EmployeeJobConfirmation([FromBody] EmployeeMasterDTO employee)
        {
            var result = await _employeeService.EmployeeJobConfirmation(employee);
            if (result != null)
            {
                return Json(new { Success = true, Message = "Information Update Successful!" });
            }
            return Json(new { Success = false, Message = "Information Update Failed!" });
        }

        [HttpPut]
        public async Task<IActionResult> EmployeeJobTermination([FromBody] EmployeeMasterDTO employee)
        {
            var result = await _employeeService.EmployeeJobTermination(employee); 
            if (result != null)
            {
                return Json(new { Success = true, Message = "Information Update Successful!" });
            }
            return Json(new { Success = false, Message = "Information Update Failed!" });
        }

        [HttpGet]
        public async Task<IActionResult> SearchEmployeeAttendance(string employeeCode, DateTime Adate)
        {
            var result = await _employeeService.SearchEmployeeAttendance(employeeCode, Adate);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployeeAttendance([FromBody] AttendanceDTO attendance)
        {
            var result = await _employeeService.UpdateEmployeeAttendance(attendance);
            if (result != null)
            {
                return Json(new { Success = true, Message = "Information Update Successful!" });
            }
            return Json(new { Success = false, Message = "Information Update Failed!" });
        }

    }
}

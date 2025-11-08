using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.DAL.Migrations
{
   
    public partial class CreateStoredProcedure : Migration
    {
   
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE PROCEDURE sp_GetEmployeDetailList
                
                AS
                BEGIN
                    SELECT 
                        e.EmployeeCode,
                        e.EmployeeName,
                        e.EmployeePhone,
                        e.EmployeeEmail,
                        o.Department,
                        o.Designation
                       
                    FROM  EmployeeMaster e 
                    LEFT JOIN EmployeeOfficial o ON e.EmployeeCode = o.EmployeeCode
                    WHERE e.IsActive = 1
                    ORDER BY o.Department, e.EmployeeName
                END
            ");

            migrationBuilder.Sql(@"
            CREATE PROCEDURE sp_MarkCurrentAttendance
               
                AS
                BEGIN
                    SELECT 
                    e.EmployeeCode,
                    e.EmployeeName,
                    o.Department,
                    o.Designation,
                    a.AttendanceDate,
                    CONVERT(VARCHAR(8), a.CheckInTime, 108) AS CheckInTime,                   
                    a.Status
                
                FROM Attendance a
                INNER JOIN EmployeeMaster e ON a.EmployeeCode = e.EmployeeCode
                LEFT JOIN EmployeeOfficial o ON e.EmployeeCode = o.EmployeeCode
                WHERE CAST(a.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
                AND e.IsActive = 1
                ORDER BY o.Department, e.EmployeeName
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetEmployeeAttendanceReport
                    @FromDate DATE,
                    @ToDate DATE
                AS
                BEGIN
                    SELECT 
                        e.EmployeeCode,
                        e.EmployeeName,
                        o.Department,
                        o.Designation,
                        a.AttendanceDate,
                        CONVERT(VARCHAR(8), a.CheckInTime, 108) AS TimeIn,
                        CONVERT(VARCHAR(8), a.CheckOutTime, 108) AS TimeOut,                        
                        a.Status
                      
                    FROM Attendance a
                    INNER JOIN EmployeeMaster e ON a.EmployeeCode = e.EmployeeCode
                    LEFT JOIN EmployeeOfficial o ON e.EmployeeCode = o.EmployeeCode
                    WHERE a.AttendanceDate BETWEEN @FromDate AND @ToDate
                    AND e.IsActive = 1
                    ORDER BY o.Department, e.EmployeeName
                END
            ");
        }

   
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetEmployeDetailList");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_MarkCurrentAttendance");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetEmployeeAttendanceReport");
        }
    }
}

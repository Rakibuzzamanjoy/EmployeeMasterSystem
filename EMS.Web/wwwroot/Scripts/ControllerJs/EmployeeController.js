var app = angular.module("SPapp", []);

app.controller("EmployeeController", function ($scope, $http) {


    $scope.Employeedata = [];
    $scope.attendancedata = [];


    $scope.employee = {};
    $scope.employeeInfoVM = {};

    $http({
        method: 'GET',
        url: '/Employee/GetCurrentAttendance'
    }).then(function (response) {
        debugger;
        if (response.data) {

            $scope.attendancedata = response.data;

        } else {

            alert('Error: ' + 'No Data Found!');
        }
    });

    $http({
        method: 'GET',
        url: '/Employee/GetEmployeesDetailList'
    }).then(function (response) {
        debugger;
        if (response.data) {

            $scope.Employeedata = response.data;          

        } else {

            alert('Error: ' + 'No Data Found!');
        }
    });
    

    $scope.addEmployee = function () {

        debugger;

        $scope.employeeInfoVM = {
            EmployeeCode: $scope.employee.code,
            EmployeeName: $scope.employee.name,
            EmployeePhone: $scope.employee.phone,
            EmployeeEmail: $scope.employee.email,
            DateOfBirth: $scope.employee.dob,
            DateOfJoining: $scope.employee.doj,
            DateOfConfirmation: $scope.employee.doc,          
            OfficeLocation: $scope.employee.address,          
            Salary: $scope.employee.salary ? parseFloat($scope.employee.salary) : 0,
            Department: $scope.employee.department,
            Designation: $scope.employee.designation
        };


        $http({
            method: 'POST',
            url: '/Employee/CreateNewEmployee',
            data: $scope.employeeInfoVM
        }).then(function (response) {
            debugger;

            if (response.data.success) {
                
                alert(response.data.message);
                $scope.clearForm();
               
            } else {
                
                alert('Error: ' + response.data.message);
            }
        }).catch(function (error) {
      
            alert('Server error: ' + (error.data?.message || error.statusText));
            console.error('Error creating employee:', error);
        });
    };

 
    $scope.clearForm = function () {
        $scope.employee = {
            code: '',
            name: '',
            phone: '',
            email: '',
            dob: '',
            doj: '',
            doc: '',
            salary: '',
            department: '',
            designation: '',
            address: ''
        };

       
    };
});
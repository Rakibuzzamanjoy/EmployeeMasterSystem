var app = angular.module("SAPapp", []);

app.controller("AttendanceController", function ($scope, $http) {


    $scope.Employeedata = [];

    $scope.employee = {};
    $scope.attendanceInfoVM = {};
    $scope.updateAttendance = {}

    $http({
        method: 'GET',
        url: '/Employee/GetEmployeeList'
    }).then(function (response) {
        debugger;
        if (response.data) {

            $scope.Employeedata = response.data;

        } else {

            alert('Error: ' + 'No Data Found!');
        }
    });


    $scope.saveAttendance = function () {

        debugger;

        $scope.Adate = jQuery('#Adate').val();
        $scope.checkInTime = jQuery('#checkInTime').val();
        $scope.checkOutTime = jQuery('#checkInTime').val();

        $scope.attendanceInfoVM = {
            EmployeeCode: $scope.employee.employeeCode,                     

            AttendanceDate: $scope.Adate,
            CheckInTime: $scope.checkInTime,
            CheckOutTime: $scope.checkOutTime,
            
        }

        $http({
            method: 'POST',
            url: '/Employee/CreateEmployeeAttendance',
            data: $scope.attendanceInfoVM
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

    $scope.searchAttendance = function () {

        debugger;

        $scope.Adate = jQuery('#Adate').val();    
        $scope.employeeCode = $scope.employee.employeeCode;
        

        $http({
            method: 'GET',
            url: '/Employee/SearchEmployeeAttendance?employeeCode=' + $scope.employeeCode + '&Adate=' + $scope.Adate
        }).then(function (response) {
            debugger;

            if (response.data) {

                $scope.employee = response.data;

            } else {

                alert('Error: Data not found');
            }
        });
    };
    

    $scope.editAttendance = function () {

        debugger;

        $scope.Adate = jQuery('#Adate').val();
        $scope.checkOutTime = jQuery('#checkOutTime').val();
        $scope.updateAttendance = {
            EmployeeCode: $scope.employee.employeeCode,
            AttendanceDate: $scope.Adate,            
            CheckOutTime: $scope.checkOutTime,

        }
        $http({
            method: 'PUT',
            url: '/Employee/UpdateEmployeeAttendance',
            data: $scope.updateAttendance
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
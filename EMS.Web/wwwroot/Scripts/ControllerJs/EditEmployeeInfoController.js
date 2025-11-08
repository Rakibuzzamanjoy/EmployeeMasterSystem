var app = angular.module("Editapp", []);

app.controller("EditEmployeeInfoController", function ($scope, $http) {


    $scope.Employeedata = [];

    $scope.employee = {};
    $scope.editedInfoVM = {};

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

    $scope.searchEmployee = function () {

        $scope.code = $scope.employeeCode;
        $http({
            method: 'GET',
            url: '/Employee/GetEmployeeByCode?code=' + $scope.code
        }).then(function (response) {
            debugger;
            if (response.data) {

                $scope.employee = response.data;

            } else {

                alert('Error: ' + 'No Data Found!');
            }
        });
    }

    $scope.editEmployee = function () {

        debugger;        

        $scope.editedInfoVM = {
            EmployeeCode: $scope.employee.employeeCode,
            EmployeeName: $scope.employee.employeeName,
            EmployeePhone: $scope.employee.employeePhone,
            EmployeeEmail: $scope.employee.employeeEmail,            
            OfficeLocation: $scope.employee.officeLocation,
            Salary: $scope.employee.salary ? parseFloat($scope.employee.salary) : 0,
            Department: $scope.employee.department,
            Designation: $scope.employee.designation

        };

        $http({
            method: 'PUT',
            url: '/Employee/ModifyEmployeeInformation',
            data: $scope.editedInfoVM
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

    
    $scope.jobConfirm = function () {

        $scope.editedInfoVM = {
            EmployeeCode: $scope.employee.employeeCode,
            DateOfConfirmation: jQuery('#doc').val()           

        };

        $http({
            method: 'PUT',
            url: '/Employee/EmployeeJobConfirmation',
            data: $scope.editedInfoVM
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
    }

    $scope.jobTerminate = function () {

        $scope.editedInfoVM = {
            EmployeeCode: $scope.employee.employeeCode,
            DateOfConfirmation: jQuery('#dot').val()

        };

        $http({
            method: 'PUT',
            url: '/Employee/EmployeeJobTermination',
            data: $scope.editedInfoVM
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
    }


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
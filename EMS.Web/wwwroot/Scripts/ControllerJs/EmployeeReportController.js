var app = angular.module("Repapp", []);

app.controller("EmployeeReportController", function ($scope, $http) {


    $scope.pdfView = function () {

        debugger;

        $scope.fdate = jQuery('#fdate').val();
        $scope.tdate = jQuery('#tdate').val();
        $scope.excel = false;
        
        window.open('/Employee/EmployeeReport?fDate=' + $scope.fdate + '&tDate=' + $scope.tdate + '&isExcel=' + $scope.excel + '', '_blank');
        
    };

    $scope.excelView = function () {

        debugger;

        $scope.fdate = jQuery('#fdate').val();
        $scope.tdate = jQuery('#tdate').val();
        $scope.isExcel = true;


        window.open('/Employee/EmployeeReport?fDate=' + $scope.fdate + '&tDate=' + $scope.tdate + '&isExcel=' + $scope.isExcel + '', '_blank');

    };


   
});












id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {


    LoadDataPensionForm();
    LoadDataTaxReliefForm();
   



}



function LoadDataPensionForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadPensionForm",
        success: function (data) {


            $('#tblPensionAmt').DataTable().destroy();

            var datatableVariable = $('#tblPensionAmt').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }, { "width": "20%", "targets": 7 }, { "width": "20%", "targets": 8 }, { "width": "20%", "targets": 9 }, { "width": "20%", "targets": 10 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffCode' },
                     { 'data': 'StaffID' },
                       { 'data': 'SalaryGroup' },
                    { 'data': 'StaffType' },
                     { 'data': 'GradeLevel' },
                      { 'data': 'Step' },
                        { 'data': 'EmpPercent' },
                          { 'data': 'TotalPenAmt' },
                           { 'data': 'AnnualPensionAmt' },

                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },

                 {

                     'render': function (data, type, full, row) {
                         return '<a  class="btn btn-default btn-primary" id=btnDelete>Delete</a>'

                     }


                 },


                ]



            })
            ;

            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#tblPensionAmt tfoot th').each(function () {
                var placeHolderTitle = $('#tblPensionAmt thead th').eq($(this).index()).text();
                $(this).html('<input type="text" class="form-control input input-sm" placeholder = "Search ' + placeHolderTitle + '" />');
            });
            datatableVariable.columns().every(function () {
                var column = this;
                $(this.footer()).find('input').on('keyup change', function () {
                    column.search(this.value).draw();
                });
            });
            $('.showHide').on('click', function () {
                var tableColumn = datatableVariable.column($(this).attr('data-columnindex'));
                tableColumn.visible(!tableColumn.visible());
            });

            $('#tblPensionAmt tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblPensionAmt').DataTable()
                var Data = table.row(currentrow).data();


                id = Data["StaffID"]
             //   document.getElementById("txtstaffid").value = id


                $("#ddlsalarygrp option").each(function () {
                    if ($(this).text() == Data["SalaryGroup"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlstafftype option").each(function () {
                    if ($(this).text() == Data["StaffType"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlgrade option").each(function () {
                    if ($(this).text() == Data["GradeLevel"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlstep option").each(function () {
                    if ($(this).text() == Data["Step"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                document.getElementById("txtemployerpercent").value = Data["EmpPercent"]


                var almt = Data["IndividualPenAmt"]
                var allmt = almt.replace(/,/g, '');

                document.getElementById("txtemployeepension").value = allmt
                document.getElementById("pensionformid").value = Data["PensionID"];

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["StaffCode"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtstaffcode").value = bursid;

                Mainform.Staffid.value = id



            });

            $('#tblPensionAmt tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#tblPensionAmt').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["PensionID"]

                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemPensionAmt(ID, comid);
                }

            });


            // if it is a datatable


        }
        ,
        error: function (xhr, ajaxOptions, thrownError) {
            alert(xhr.status);
            alert(xhr.responseText);
            alert(thrownError);
        }

    });



}


function DeleteItemPensionAmt(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeletePensionAmount?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataPensionForm();



        }
    })

}











function LoadDataTaxReliefForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadTaxReliefForm",
        success: function (data) {


            $('#tbltaxitem').DataTable().destroy();

            var datatableVariable = $('#tbltaxitem').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "30%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "10%", "targets": 3 }, { "width": "10%", "targets": 4 }, { "width": "10%", "targets": 5 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'Pension' },
                        { 'data': 'NHF' },
                    { 'data': 'NHIS' },
                     { 'data': 'NSITF' },
                    


                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },


                {

                    'render': function (data, type, full, row) {
                        return '<a  class="btn btn-default btn-primary" id=btnDelete>Delete</a>'

                    }


                },

                ]



            })
            ;

            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#tbltaxitem tfoot th').each(function () {
                var placeHolderTitle = $('#tbltaxitem thead th').eq($(this).index()).text();
                $(this).html('<input type="text" class="form-control input input-sm" placeholder = "Search ' + placeHolderTitle + '" />');
            });
            datatableVariable.columns().every(function () {
                var column = this;
                $(this.footer()).find('input').on('keyup change', function () {
                    column.search(this.value).draw();
                });
            });
            $('.showHide').on('click', function () {
                var tableColumn = datatableVariable.column($(this).attr('data-columnindex'));
                tableColumn.visible(!tableColumn.visible());
            });

            $('#tbltaxitem tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tbltaxitem').DataTable()
                var Data = table.row(currentrow).data();

               // id = Data["StaffID"]


                $("#ddlpensionoption option").each(function () {
                    if ($(this).text() == Data["Pension"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlnhf option").each(function () {
                    if ($(this).text() == Data["NHF"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlnhis option").each(function () {
                    if ($(this).text() == Data["NHIS"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlnsitf option").each(function () {
                    if ($(this).text() == Data["NSITF"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                document.getElementById("taxformid").value = Data["TaxReliefID"]
              


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

              


             //   Mainform.Staffid.value = id






            });

            $('#tbltaxitem tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#tbltaxitem').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["TaxReliefID"]


                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemTaxItem(ID, comid);
                }

            });


            // if it is a datatable


        }
        ,
        error: function (xhr, ajaxOptions, thrownError) {
            alert(xhr.status);
            alert(xhr.responseText);
            alert(thrownError);
        }



    });




}


function DeleteItemTaxItem(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteTaxRelief?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTaxReliefForm();



        }
    })

}















//function SaveStaffClass() {

//    const Action = document.getElementById("action");
//    Action.name = "Action"
//    Action.value = "Save"
//    Mainform.submit()
//}


//function GetAge() {
//    var dob = document.getElementById("txtdateofbirth").value;
//    var Vdob = dob.split('-');
//    var yers = Vdob[0].split('-');
//    var yrs = yers[0];
//    var today = new Date();

//    var yyyy = today.getFullYear();
//    var ages = yyyy - yrs;
//    document.getElementById("txtage").value = ages;

//}


function DeleteItem(id) {

    //var CheckCookieValue = document.cookie.split(';');
    //var UserInfo = CheckCookieValue[0].toString().split('&');
    //var getcompanyid = UserInfo[0].split('=');
    //var getValue = getcompanyid[2];
    var params = { vid: id };
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: JSON.stringify(params),
        url: "WebService/DataService.asmx/DeleteFaculty?&vid =" + id + "",
        success: function (data) {

            // document.getElementById("txtSubject").value = "";


            id = 0;
            LoadDataTable();



        }
    })

}






//$(document).ready(function () {
//    $(".tab_content").hide();
//    $("ul.tab-menu li:first").addClass("active").show();
//    $(".tab_content:first").show();

//    $("ul.tab-menu li").click(function () {
//        $("ul.tab-menu li").removeClass("active");
//        $(this).addClass("active");
//        $(".tab_content").hide();

//        var activeTab = $(this).find("a").attr("href");
//        $(activeTab).fadeIn(600);
//        return false;
//    });

//});




id = 0;
ID = 0;
DedID = 0;


const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {


    LoadDataAllowanceForm();
   
    LoadDataDeductionForm();

    LoadOtherDataDeductionForm();
   


}



function LoadDataAllowanceForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];

    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadSalaryAllowance",
        success: function (data) {


            $('#tblAllow').DataTable().destroy();

            var datatableVariable = $('#tblAllow').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffID' },
                       { 'data': 'StaffCode' },
                    { 'data': 'AllowanceName' },
                     { 'data': 'AllowanceAmount' },
                     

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
            $('#tblAllow tfoot th').each(function () {
                var placeHolderTitle = $('#tblAllow thead th').eq($(this).index()).text();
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

            $('#tblAllow tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblAllow').DataTable()
                var Data = table.row(currentrow).data();


                id = Data["StaffID"]
               // document.getElementById("txtstaffid").value = id
                                
               
                $("#ddlallowname option").each(function () {
                    if ($(this).text() == Data["AllowanceName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var almt = Data["AllowanceAmount"]
                var allmt = almt.replace(/,/g, '');

                document.getElementById("txtamount").value = allmt
                document.getElementById("allowanceid").value = Data["SalaryAllowanceID"];

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["StaffCode"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtstaffcode").value = bursid

                Mainform.Staffid.value = id


               
            });

            $('#tblAllow tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#tblAllow').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["SalaryAllowanceID"]


                var comid = Data["CompanyID"]





                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItem(ID, comid);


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

function DeleteItem(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteStaffAllowanceItems?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataAllowanceForm();



        }
    })

}






function LoadDataDeductionForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadSalaryDeduction",
        success: function (data) {


            $('#tblDeduct').DataTable().destroy();

            var datatableVariable = $('#tblDeduct').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffID' },
                       { 'data': 'StaffCode' },
                    { 'data': 'DeductionName' },
                     { 'data': 'DeductionAmount' },
                   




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
            $('#tblDeduct tfoot th').each(function () {
                var placeHolderTitle = $('#tblDeduct thead th').eq($(this).index()).text();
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

            $('#tblDeduct tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblDeduct').DataTable()
                var Data = table.row(currentrow).data();


                id = Data["StaffID"]
               

             
               

                $("#ddldeduct option").each(function () {
                    if ($(this).text() == Data["DeductionName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtdeductamt").value = Data["DeductionAmount"]
                document.getElementById("deductionid").value = Data["SalaryDeductionID"]
                

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["StaffCode"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtdeductstaffcode").value = bursid



                Mainform.Staffid.value = id






            });

            $('#tblDeduct tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#tblDeduct').DataTable()
                var Data = table.row(currentrow).data();
                DedID = Data["SalaryDeductionID"]


                var comid = Data["CompanyID"]





                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteDeductionItem(DedID, comid);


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










function DeleteDeductionItem(DedID, comid) {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteStaffDeductionItems?id= " + DedID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            DedID = 0;
            LoadDataDeductionForm();



        }
    })

}



function LoadOtherDataDeductionForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadSalaryDeduction",
        success: function (data) {


            $('#tblOtherDeduct').DataTable().destroy();

            var datatableVariable = $('#tblOtherDeduct').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffID' },
                       { 'data': 'StaffCode' },
                    { 'data': 'DeductionName' },
                     { 'data': 'DeductionAmount' },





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
            $('#tblOtherDeduct tfoot th').each(function () {
                var placeHolderTitle = $('#tblOtherDeduct thead th').eq($(this).index()).text();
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

            $('#tblOtherDeduct tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblOtherDeduct').DataTable()
                var Data = table.row(currentrow).data();


                id = Data["StaffID"]





                $("#ddlotherdeduct option").each(function () {
                    if ($(this).text() == Data["DeductionName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtotherdeductamt").value = Data["DeductionAmount"]
                document.getElementById("OtherDeductID").value = Data["SalaryDeductionID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["StaffCode"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtotherdeductstaffcode").value = bursid



                Mainform.Staffid.value = id






            });

            $('#tblOtherDeduct tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#tblOtherDeduct').DataTable()
                var Data = table.row(currentrow).data();
                DedID = Data["SalaryDeductionID"]


                var comid = Data["CompanyID"]





                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteOtherDeductionItem(DedID, comid);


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










function DeleteOtherDeductionItem(DedID, comid) {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteStaffDeductionItems?id= " + DedID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            DedID = 0;
            LoadOtherDataDeductionForm();



        }
    })

}

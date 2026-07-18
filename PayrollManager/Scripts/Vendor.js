

























id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {

   
  

    LoadDataTable();
    LoadVendorBank();

}

function LoadDataTable() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadVendorDetail",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [


                           {
                               'data': 'VendorCode'},

                              { 'data': 'CompanyName' },
                                { 'data': 'Address' },
                           { 'data': 'Phone' },
                              { 'data': 'EmailAddress' },
                                 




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
            $('#table tfoot th').each(function () {
                var placeHolderTitle = $('#table thead th').eq($(this).index()).text();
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

            $('#table tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["VendorID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

               

                
                document.getElementById("txtvendorcode").value = Data["VendorCode"]

                document.getElementById("txtcompanyname").value = Data["CompanyName"]

                document.getElementById("txtaddress").value = Data["Address"]
                document.getElementById("txtphone").value = Data["Phone"]

                document.getElementById("txtemail").value = Data["EmailAddress"]
             
                           

              document.getElementById("VendorID").value = id;




              Mainform.VotebookID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["VendorID"]


                var comid = Data["CompanyID"]





                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItem(ID, comid);


                }

            });





        }
        ,
        error: function (xhr, ajaxOptions, thrownError) {
            alert(xhr.status);
            alert(xhr.responseText);
            alert(thrownError);
        }

    });

}



function LoadVendorBank() {

   // var CheckCookieValue = document.cookie.split("=");
  //  var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadVendorBankDetails",
        success: function (data) {


            $('#tblBank').DataTable().destroy();

            var datatableVariable = $('#tblBank').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }],
                pageLength: 25,
                //   dom: "Bfrtip",
                //buttons: [
                //	{
                //		text: function (editor, datatableVariable) {

                //		}
                //	}
                //],
                columns: [


                           {
                               'data': 'VendorCode'
                           },
                         

                              { 'data': 'BankName' },
                                { 'data': 'AccountName' },
                           { 'data': 'AccountNo' },
                              { 'data': 'SortCode' },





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
            $('#tblBank tfoot th').each(function () {
                var placeHolderTitle = $('#tblBank thead th').eq($(this).index()).text();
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

            $('#tblBank tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblBank').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["BankID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;




                document.getElementById("txtbankvendorcode").value = Data["VendorCode"]


                $("#ddlbankname option").each(function () {
                    if ($(this).text() == Data["BankName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtaccountname").value = Data["AccountName"]

                document.getElementById("txtaccountno").value = Data["AccountNo"]
                document.getElementById("txtsortcode").value = Data["SortCode"]

               



                document.getElementById("BankID").value = id;




                Mainform.BankID.value = id



            });

            $('#tblBank tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#tblBank').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["BankID"]


                var comid = Data["CompanyID"]





                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteBankItem(ID, comid);


                }

            });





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
        url: "../api/Setup/DeleteVendorDetail?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTable();



        }
    })

}


function DeleteBankItem(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteVendorBankDetail?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadVendorBank();



        }
    })

}

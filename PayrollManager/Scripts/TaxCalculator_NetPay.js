

id = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {


   
    LoadDataTaxForm();
    
    LoadDataNetPayForm();



}

function LoadDataTaxForm() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadTaxTable",
        success: function (data) {


            $('#tbltax').DataTable().destroy();

            var datatableVariable = $('#tbltax').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "30%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "10%", "targets": 3 }, { "width": "10%", "targets": 4 }, { "width": "10%", "targets": 5 }, { "width": "10%", "targets": 6 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [

                      { 'data': 'StaffCode' },
                     { 'data': 'StaffID' },
                       
                     { 'data': 'MonthlyTax' },
                      { 'data': 'YearlyTax' },
                      { 'data': 'GrossPay' },
                       { 'data': 'AnnualGrossIncome' },


                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },


                ]



            })
            ;

            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#tbltax tfoot th').each(function () {
                var placeHolderTitle = $('#tbltax thead th').eq($(this).index()).text();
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

            $('#tbltax tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tbltax').DataTable()
                var Data = table.row(currentrow).data();

            //    id = Data["StaffID"]

            //    document.getElementById("taxformid").value = Data["TaxID"]
            //    document.getElementById("txtgross").value = Data["GrossPay"]
            //    document.getElementById("txtannualgross").value = Data["AnnualGrossIncome"]
            //    document.getElementById("txtmonthlytax").value = Data["MonthlyTax"]
            ////    //document.getElementById("txtpension").value = Data["Pension"]
            //    document.getElementById("txttaxstaffid").value = id



            //    var comid = Data["CompanyID"]

            //    document.getElementById("companyid").value = comid;

            //    //var bursid = Data["StaffCode"]
            //    //document.getElementById("Bursaryid").value = bursid;


            //    Mainform.Staffid.value = id






            });

            $('#tbltax tbody').on('click', "#btnDelete", function () {

                id = $(this).closest("tr").find("td:eq(0)").text()
                // var subjectname = $(this).closest("tr").find("td:eq(1)").text()

                // document.getElementById("txtSubject").value = subjectname;

                var Result = confirm("You are about to delete this record?")
                if (Result) {
                    DeleteItem(id);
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

function LoadDataNetPayForm() {
    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadNetPayForm",
        success: function (data) {

            $('#tblNet').DataTable().destroy();

            var datatableVariable = $('#tblNet').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }, { "width": "20%", "targets": 7 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                  { 'data': 'StaffCode' },
                     { 'data': 'StaffID' },
                       
                    { 'data': 'Pension' },
                     { 'data': 'Tax' },
                      { 'data': 'Deductions' },
                      { 'data': 'GrossPay' },
                       { 'data': 'NetPay' },



                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },


                ]



            })
            ;

            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#tblNet tfoot th').each(function () {
                var placeHolderTitle = $('#tblNet thead th').eq($(this).index()).text();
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

            $('#tblNet tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tblNet').DataTable()
                var Data = table.row(currentrow).data();
                //id = Data["StaffID"]
                //Pensionid = Data["NetPayID"]

                //document.getElementById("txtnetstaffid").value = id
                //document.getElementById("netpayid").value = Pensionid



                //document.getElementById("txtgrossnet").value = Data["GrossPay"]
                //document.getElementById("txttaxnet").value = Data["Tax"]

                //document.getElementById("txtpensionnet").value = Data["Pension"]
                //document.getElementById("txtdeductnet").value = Data["Deductions"]
                //document.getElementById("txtnetpay").value = Data["NetPay"]

                //var comid = Data["CompanyID"]

                //document.getElementById("companyid").value = comid;

                //var bursid = Data["StaffCode"]
                //document.getElementById("Bursaryid").value = bursid;



                //Mainform.Staffid.value = id






            });

            $('#tblNet tbody').on('click', "#btnDelete", function () {

                id = $(this).closest("tr").find("td:eq(0)").text()
                // var subjectname = $(this).closest("tr").find("td:eq(1)").text()

                // document.getElementById("txtSubject").value = subjectname;

                var Result = confirm("You are about to delete this record?")
                if (Result) {
                    DeleteItem(id);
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




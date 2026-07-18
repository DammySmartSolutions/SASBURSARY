








































id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    today = yyyy + '-' + mm + '-' + dd;


    document.getElementById("txtdate").value = today;
    //  document.getElementById("txtdeliverydate").value = today;


    LoadDataTable();
 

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
        url: "../api/Setup/LoadBudgetCommitmentProcessing",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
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


                           {
                               'data': 'Date',
                               'render': function (data) {
                                   if (data == null) {
                                       return data;

                                   }

                                   else {
                                       new_data = data.split("T");
                                       new_data[0] = moment(new_data[0]).format('DD-MM-YYYY');
                                       return new_data[0];

                                   }

                               }
                           },

                              { 'data': 'RefNo' },
                                { 'data': 'Description' },
                           { 'data': 'Faculty' },
                              { 'data': 'Dept' },
                                { 'data': 'EstimateAmount' },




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
                id = Data["BCPID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                $("#ddlrefno option").each(function () {
                    if ($(this).text() == Data["RefNo"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtdescription").value = Data["Description"]
                document.getElementById("txtbenefiary").value = Data["Beneficiary"]
                document.getElementById("txtestimate").value = Data["EstimateAmount"]

                

                $("#ddlfaculty option").each(function () {
                    if ($(this).text() == Data["Faculty"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddldept option").each(function () {
                    if ($(this).text() == Data["Dept"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var dateofapp = Data["Date"]
                var corrapp = moment(dateofapp).format('YYYY-MM-DD')
                document.getElementById("txtdate").value = corrapp

                document.getElementById("txtremark").value = Data["Remarks"]

                $("#ddlaccount option").each(function () {
                    if ($(this).text() == Data["Account"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtremark").value = Data["Remarks"]
                
                document.getElementById("txtcommdescription").value = Data["VoucherDescription"]
                

                document.getElementById("txtamtcharge").value = Data["Amountto"]

                
                $("#ddlcharging option").each(function () {
                    if ($(this).text() == Data["BudgetCharging"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                

                $("#ddlfacultycommit option").each(function () {
                    if ($(this).text() == Data["FacultyBudget"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlDeptcommit option").each(function () {
                    if ($(this).text() == Data["DeptBudget"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                

                 $("#ddlaccountname option").each(function () {
                    if ($(this).text() == Data["AccountName"]) {
                        $(this).attr("selected", "selected")
                    }
                 });

              $("#chkreject").is(":checked");

                 




              document.getElementById("BCPID").value = id




              Mainform.BCPID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["BCPID"]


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














function DeleteItem(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteBudgetCommitmentProcess?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTable();



        }
    })

}







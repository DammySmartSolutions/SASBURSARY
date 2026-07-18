





















id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {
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
        url: "../api/Setup/LoadBudgetItem",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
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


                           { 'data': 'BudgetID' },
                              { 'data': 'Category' },
                                { 'data': 'Year' },
                           { 'data': 'FacultyBudgetCode' },
                              { 'data': 'Faculty' },
                                  { 'data': 'DeptBudgetCode' },
                             { 'data': 'Dept' },
                         { 'data': 'ItemDescription' },
                           { 'data': 'TotalAmount' },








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
                id = Data["BudgetID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                $("#ddlstartmonth option").each(function () {
                    if ($(this).text() == Data["StartMonth"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlendmonth option").each(function () {
                    if ($(this).text() == Data["EndMonth"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlyear option").each(function () {
                    if ($(this).text() == Data["Year"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlcategory option").each(function () {
                    if ($(this).text() == Data["Category"]) {
                        $(this).attr("selected", "selected")
                    }
                });



                $("#ddlfaculty option").each(function () {
                    if ($(this).text() == Data["Faculty"]) {
                        $(this).attr("selected", "selected")
                    }
                });


               


                var selectlocal = document.getElementById("ddlDept");

                var el = document.createElement("option");
                el.textContent = Data["Dept"];
                el.value = Data["Dept"];
                $("#ddlDept").empty();
                var length = selectlocal.options.length;

                selectlocal.appendChild(el);
                var lg = document.getElementById("ddlDept").value


                document.getElementById("txtfacultybudgetcode").value = Data["FacultyBudgetCode"];
                document.getElementById("txtdeptbudgetcode").value = Data["DeptBudgetCode"];
                document.getElementById("EditDept").value = lg
                

                document.getElementById("txtitem").value = Data["ItemDescription"];
                document.getElementById("txtamount").value = Data["TotalAmount"];

                document.getElementById("BudgetsetupID").value = id;




                Mainform.BudgetsetupID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {

               
                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["BudgetID"]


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




function SaveEmployeeClass() {

    const Action = document.getElementById("action");
    Action.name = "Action"
    Action.value = "Save"
    Mainform.submit()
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
        url: "../api/Setup/DeleteBudgetItem?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTable();



        }
    })

}






id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {
    LoadDataTable();
}

function LoadDataTable() {
    id = 0;
    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];



    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadSalaryGroup",
        success: function (data) {

          
                $('#table').DataTable().destroy();

                var datatableVariable = $('#table').DataTable({
                  
                    data: data,
                    "bFilter": true,
                    "bInfo": false,
                    "bDisplayLength": 1000,
                    "bLengthChange": true,
                    "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                    "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }],
                    pageLength: 50,
                    dom: "Bfrtip",
                    buttons: [

                    'copy', 'csv', 'excel', 'pdf', 'print'


                    ],
                    columns: [

                        { 'data': 'StaffType' },
                         { 'data': 'SalaryGroup' },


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
                    id = Data["SalaryGroupID"]
                    

                    $("#ddlstafftype option").each(function () {

                        if ($(this).text() == Data["StaffType"]) {
                            $(this).attr("selected", "selected")
                        }
                    });

                    var comid = Data["CompanyID"]

                    document.getElementById("companyid").value = comid;

                    document.getElementById("txtsalarygroup").value = Data["SalaryGroup"];
                  
                    Mainform.salarygroupid.value = id

                    //var select = document.getElementById("MainContent_ddlclass");

                    //var el = document.createElement("option");
                    //el.textContent = classname;
                    //el.value = classname;
                    //$("#MainContent_ddlclass").empty();
                    //var length = select.options.length;
                    // clear all select options


                    //select.appendChild(el);
                    //    openForm();
                    //   window.location.href = "ClassInformationDetail.aspx?ClassID=" + tr;
                });

                $('#table tbody').on('click', "#btnDelete", function () {

                    var currentrow = $(this).closest("tr")
                    var table = $('#table').DataTable()
                    var Data = table.row(currentrow).data();
                    ID = Data["SalaryGroupID"]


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




function SaveSalaryGroup() {
 
    const Action = document.getElementById("action");
    Action.name="Action"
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
        url: "../api/Setup/DeleteSalaryGroup?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTable();



        }
    })

}
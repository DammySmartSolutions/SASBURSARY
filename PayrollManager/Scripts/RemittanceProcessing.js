


id = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    today = yyyy + '-' + mm + '-' + dd;
   

    document.getElementById("txtdate").value = today;
    document.getElementById("txtdatebetween").value = today;
    document.getElementById("txtanddate").value = today;

    //$(document).ready(function () {
    //    $('#table1').DataTable({
    //        columnDefs: [{
    //            orderable: false,
    //            className: 'select-checkbox',
    //            targets: 0
    //        }],
    //        select: {
    //            style: 'os',
    //            selector: 'td:first-child'
    //        },
    //        order: [[1, 'asc']]
    //    });
    //});

    //$(document).ready(function () {
    //    $('#table2').DataTable({
    //        columnDefs: [{
    //            orderable: false,
    //            className: 'select-checkbox',
    //            targets: 0
    //        }],
    //       
    //    });
    //});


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
        url: "../api/Setup/LoadDept",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table1').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000, 
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ 
                    "width": "20%", 
                    "targets": 0, 
                    "data": null, 
                    "defaultContent": '',
                    "orderable": false, 
                    "className": 'select-checkbox', 
                    'checkboxes': {
                        'selectRow': true
                    },

                    'select': {
                        'style': 'multi',
                         'selector': 'td:first-child',
                    },
                    'order': [[1, 'asc']]
                },
                    
                { "width": "20%", "targets": 1 }, 
                { "width": "20%", "targets": 2 }, 
                { "width": "20%", "targets": 3 }, 
                { "width": "20%", "targets": 4 }, 
                { "width": "20%", "targets": 5 },
                { "width": "20%", "targets": 6 },
                { "width": "20%", "targets": 7 }, 
                { "width": "20%", "targets": 8 }, 
                { "width": "20%", "targets": 9 }],
                pageLength: 50,
              
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                    columns: [
                         { 'data': '' },
                         { 'data': 'DeptID' },
                         { 'data': 'DeptName' },
                        { 'data': 'FacultyName' },
                         { 'data': 'FacultyType' },
                         { 'data': 'DeptID' },
                         { 'data': 'DeptName' },
                        { 'data': 'FacultyName' },
                     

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
            
            table1.on("click", "th.select-checkbox", function () {
                if ($("th.select-checkbox").hasClass("selected")) {
                    table1.rows().deselect();
                    $("th.select-checkbox").removeClass("selected");
                } else {
                    table1.rows().select();
                    $("th.select-checkbox").addClass("selected");
                }
            }).on("select deselect", function () {
                ("Some selection or deselection going on")
                if (table1.rows({
                    selected: true
                }).count() !== table1.rows().count()) {
                    $("th.select-checkbox").removeClass("selected");
                } else {
                    $("th.select-checkbox").addClass("selected");
                }
            });

           
            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#table1 tfoot th').each(function () {
                var placeHolderTitle = $('#table1 thead th').eq($(this).index()).text();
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

            $('#table1 tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#table1').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["DeptID"]
                 
                var DeptName = Data["DeptName"]
                var fac = document.getElementById("ddlfaculty")
                $("#ddlfaculty option").each(function () {
                    if ($(this).text() == Data["FacultyName"]) {
                        $(this).attr("selected","selected")
                    }
                });
                var comid = Data["CompanyID"]
               
                document.getElementById("companyid").value = comid;

                document.getElementById("txtfacultytype").value = Data["FacultyType"];
               
                document.getElementById("txtDept").value = DeptName;
                Mainform.Deptid.value = id

                

            });

            $('#table1 tbody').on('click', "#btnDelete", function () {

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




function SaveDept() {

    const Action = document.getElementById("action");
    Action.name = "Action"
    Action.value = "Save"
    Mainform.submit()
}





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










id = 0;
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
        url: "../api/Setup/LoadPayrollCreated",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }, { "width": "20%", "targets": 7 }, { "width": "20%", "targets": 8 }, { "width": "20%", "targets": 9 }],
                pageLength: 50,
              dom: "Bfrtip",
                buttons: [
               
               	'copy', 'csv', 'excel', 'pdf', 'print'

              
                ],
                columns: [
                     { 'data': 'PayrollID' },
                      { 'data': 'StaffID' },
                       { 'data': 'StaffCode' },
                        { 'data': 'StaffType' },
                         { 'data': 'BasicPay' },
                      //  { 'data': 'AllowanceNames' },
                       //  { 'data': 'AllowancesAmount' },
                        //  { 'data': 'DeductionNames' },
                       //    { 'data': 'DeductionsAmount' },
                              { 'data': 'Pension' },
                               { 'data': 'Tax' },
                                { 'data': 'GrossPay' },
                                 { 'data': 'Netpay' },
                               
                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },

                 //{

                 //    'render': function (data, type, full, row) {
                 //        return '<a  class="btn btn-default" id=btnDelete>Delete</a>'

                 //    }


                 //},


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
                //id = Data["DeductionID"]
                //var deductions = Data["DeductionName"]

                //var comid = Data["CompanyID"]

                //document.getElementById("companyid").value = comid;


                //document.getElementById("txtdeduction").value = deductions;

                //Mainform.deductionid.value = id



            });

            //       $('#table tbody').on('click', "#btnDelete", function () {

            //id = $(this).closest("tr").find("td:eq(0)").text()

            //var currentrow = $(this).closest("tr")
            //var table = $('#table').DataTable()
            //var Data = table.row(currentrow).data();
            //id = Data["StaffTypeID"]
            //var stafftype = Data["StaffTypeName"]



            //var Result = confirm("You are about to delete this record?")
            //if (Result) {
            //    DeleteItem(id);
            //      }

            //  });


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




function SaveDeduction() {

    const Action = document.getElementById("action");
    Action.name = "Action"
    Action.value = "Save"
    Mainform.submit()
}

//function LoadDept()

//{


//    var fac = $("#ddlfaculty option:selected").text()
//    $.ajax({
//    type: "GET",
//    contentType: "application/json; charset=utf-8",
//    dataType: "json",
//    cache: false,
//    data: "{}",
//    url: "../api/Setup/LoadDeptByFaculty?facultyname="+fac+"",
//    success: function (data) {

//        var select = document.getElementById("ddlDept");

//        data.map(dataarray => {

//            var el = document.createElement("option");
//            el.textContent = dataarray.DeptName;
//            el.value = dataarray.DeptID;
//            $("#ddlDept").empty();
//            var length = select.options.length;
//            select.appendChild(el);
//            document.getElementById("DeptName").value = dataarray.DeptName
//        })
//        if (data.length == 0) { $("#ddlDept").empty(); }


//    }
//})
//}

//function GetValue(id,hiddenid)

//{
//    document.getElementById(hiddenid).value = $("#"+id+ " option:selected").text();



//}



//function DeleteItem(id) {


//   // var params = { vid: id };
//    $.ajax({
//        type: "POST",
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        cache: false,
//        data: JSON.stringify(params),
//        url: "WebService/DataService.asmx/DeleteFaculty?&vid =" + id + "",
//        success: function (data) {

//            // document.getElementById("txtSubject").value = "";


//            id = 0;
//            LoadDataTable();



//        }
//    })

//}
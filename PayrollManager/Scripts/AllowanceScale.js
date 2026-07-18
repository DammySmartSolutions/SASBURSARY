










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
        url: "../api/Setup/LoadAllowanceScaleSetup",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "10%", "targets": 0 }, { "width": "10%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }, { "width": "20%", "targets": 6 }, { "width": "20%", "targets": 7 }, { "width": "20%", "targets": 8 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                    { 'data': 'StaffType' },
                     { 'data': 'SalaryGroup' },
                     { 'data': 'GradeLevel' },
                      { 'data': 'Step' },
                       { 'data': 'Allowance' },
                         { 'data': 'Amount' },
                              { 'data': 'Percentage' },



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



                id = Data["AllowanceScaleID"]

                //var selectGrade = document.getElementById("ddlGradeLevel");
                //var el = document.createElement("option");
                //el.textContent = Data["GradeLevel"];
                //el.value = Data["GradeLevel"];
                //$("#ddlGradeLevel").empty();
                //var length = selectGrade.options.length;
                //selectGrade.appendChild(el);

                //var selectStep = document.getElementById("ddlstep");
                //var el = document.createElement("option");
                //el.textContent = Data["Step"];
                //el.value = Data["Step"];
                //$("#ddlstep").empty();
                //var length = selectStep.options.length;
                //selectStep.appendChild(el);


                $("#ddlsalarygroup option").each(function () {

                    if ($(this).text() == Data["SalaryGroup"]) {
                        $(this).attr("selected", "selected")
                    }
                });



                $("#ddlstafftype option").each(function () {

                    if ($(this).text() == Data["StaffType"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlGradeLevel option").each(function () {

                    if ($(this).text() == Data["GradeLevel"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlstep option").each(function () {

                    if ($(this).text() == Data["Step"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlallow option").each(function () {

                    if ($(this).text() == Data["Allowance"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var basicpay = Data["BasicPay"];
                var Bpay = basicpay.replace(/,/g, '');

                var annpay = Data["AnnualBasicPay"];
                var Apay = annpay.replace(/,/g, '');

                var perc = Data["Percentage"];
                var amt = Data["Amount"];
                var NewAmt = amt.replace(/,/g, '');

                document.getElementById("txtbasicpay").value = Bpay;
                document.getElementById("txtannual").value = Apay;
                document.getElementById("txtpercentage").value = perc;
                document.getElementById("txtamount").value = NewAmt;

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;




                Mainform.allowscaleid.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["AllowanceScaleID"]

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




function SaveAllowanceScale() {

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
        url: "../api/Setup/DeleteAllowanceDetail?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTable();



        }
    })

}













//function GetBasicPay()
//{

//    var Consol =  document.getElementById("txtconsol").value;
//    var Peculiar =  document.getElementById("txtpeculiar").value;
//    var highrisk =  document.getElementById("txthighrisk").value;

//    var basicpay = (Consol + Peculiar +  highrisk);

//    document.getElementById("txtbasicpay").value = basicpay;

//    var annualpay = (basicpay * 12);

//    document.getElementById("txtannualbasic").value = annualpay;


//}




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
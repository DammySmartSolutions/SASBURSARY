


id = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); 
    var yyyy = today.getFullYear();

    today = yyyy + '-' + mm + '-' + dd;


    document.getElementById("txtinvoicedate").value = today;
    document.getElementById("txtregistrationdate").value = today;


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
        url: "../api/Setup/LoadContractorAdvanceInvoiceReg",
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
                     { 'data': 'SupplierName' },
                     { 'data': 'PurchaseInvoice' },
                   
                        {
                          'data': 'InvoiceDate',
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

                   
                     
                         {
                           'data': 'RegisteredDate',
                           'render': function (data) {
                               if (data == null) {
                                   return data;

                               }

                               else {
                                   new_datas = data.split("T");
                                   new_datas[0] = moment(new_datas[0]).format('DD-MM-YYYY');
                                   return new_datas[0];

                               }
                           }

        },







                    
                      { 'data': 'InvoiceAmount' },
                       { 'data': 'Remarks' },
                        { 'data': 'Faculty' },
                         { 'data': 'Department' },
                          { 'data': 'Unit' },


                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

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
                id = Data["ContractorAdvanceInvoiceID"]

                
                $("#ddlsuppliername option").each(function () {
                    if ($(this).text() == Data["SupplierName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlfaculty option").each(function () {
                    if ($(this).text() == Data["Faculty"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                var selectdept = document.getElementById("ddlDept");

                var el = document.createElement("option");
                el.textContent = Data["Department"];
                el.value = Data["Department"];
                $("#ddlDept").empty();
                var length = selectdept.options.length;

                selectdept.appendChild(el);


                var selectunit = document.getElementById("ddlunit");

                var el = document.createElement("option");
                el.textContent = Data["Unit"];
                el.value = Data["Unit"];
                $("#ddlunit").empty();
                var length = selectunit.options.length;

                selectunit.appendChild(el);



                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;
                document.getElementById("ContractorAdvID").value = id;

                document.getElementById("txtpurchaseInvoice").value = Data["PurchaseInvoice"];


                document.getElementById("txtremarks").value = Data["Remarks"];
                document.getElementById("txtinvoiceamt").value = Data["InvoiceAmount"];

                var dateofadm = Data["InvoiceDate"]
                var corradm = moment(dateofadm).format('YYYY-MM-DD')
                document.getElementById("txtinvoicedate").value = corradm

                var dateofgrad = Data["RegisteredDate"]
                var corrgrad = moment(dateofgrad).format('YYYY-MM-DD')
                document.getElementById("txtregistrationdate").value = corrgrad

                Mainform.ContractorAdvID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {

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
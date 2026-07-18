








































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
    document.getElementById("txtdatecode").value = today;
   

    LoadDataTable();
  ////  LoadLPODetail();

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
        url: "../api/Setup/LoadInvoiceCoding",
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


                     {
                         'data': 'CodeDate',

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
                               'data': 'SupplierName'
                           },

                              { 'data': 'LPOnum' },
                                { 'data': 'InvoiceCodeNumber' },
                           { 'data': 'Amount' },
                              { 'data': 'Description' },


                                { 'data': 'DebitedAccount' },

                                  { 'data': 'Dept' },

                                    { 'data': 'ApprovedBy' },
                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" > Edit </a>'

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
              //   fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["InvoiceRegistrationID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;


                $("#ddlsuppliername option").each(function () {
                    if ($(this).text() == Data["SupplierName"]) {
                        $(this).attr("selected", "selected")
                    }
                });



                var selectlocal = document.getElementById("ddllpo");

                var el = document.createElement("option");
                el.textContent = Data["LPO"];
                el.value = Data["LPO"];
                $("#ddllpo").empty();
                var length = selectlocal.options.length;

                selectlocal.appendChild(el);

                var lpo = document.getElementById("ddllpo").value

                document.getElementById("editLPO").value = lpo

                document.getElementById("txtoriginalamt").value = Data["OriginalAmount"]

                document.getElementById("txtbalance").value = Data["OriginalAmount"]

                document.getElementById("txtpurchaseinvoiceno").value = Data["PurchaseInvoiceNo"]
                document.getElementById("txtinvoiceamt1").value = Data["InvoiceAmount"]

                document.getElementById("txtdescription").value = Data["Description"]
                

               


                var dateofb = Data["InvoiceDate"]
                var corrdob = moment(dateofb).format('YYYY-MM-DD')
                document.getElementById("txtinvoicedate").value = corrdob

                var regdate = Data["RegisteredDate"]
                var datereg = moment(regdate).format('YYYY-MM-DD')

                document.getElementById("txtregistered").value = datereg;




                //Mainform.ItemID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {


                //var currentrow = $(this).closest("tr")
                //var table = $('#table').DataTable()
                //var Data = table.row(currentrow).data();
                //ID = Data["ItemID"]


                //var comid = Data["CompanyID"]





                //var Result = confirm("You are about to delete this record?")
                //if (Result) {

                //    DeleteItem(ID, comid);


                //}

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
        url: "../api/Setup/DeleteGECPVItem?id= " + ID + "&CompanyID=" + comid + "",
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
        url: "../api/Setup/DeleteGECPVDetail?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadLPODetail();



        }
    })

}


function GetValue()
{
    var unit = document.getElementById("txtrate").value;

    var quantity = document.getElementById("txtquantity").value;

    var amt = unit * quantity;


    document.getElementById("txtamount").value = amt;


}

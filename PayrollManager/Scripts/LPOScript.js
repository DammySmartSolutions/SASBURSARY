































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
    LoadLPODetail();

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
        url: "../api/Setup/LoadLPOItems",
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
                               'data': 'Items'
                           },

                              { 'data': 'Description' },
                                { 'data': 'Quantity' },
                           { 'data': 'UnitPrice' },
                              { 'data': 'Amount' },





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
                id = Data["LPOItemID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;




                document.getElementById("txtlponum").value = Data["LPONum"]

                document.getElementById("txtitem").value = Data["Items"]

                document.getElementById("txtdescription").value = Data["Description"]
                document.getElementById("txtunit").value = Data["UnitPrice"]

                document.getElementById("txtquantity").value = Data["Quantity"]
                

                document.getElementById("txtamount").value = Data["Amount"]
                document.getElementById("ItemID").value = id;




                Mainform.ItemID.value = id



            });

            $('#table tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["LPOItemID"]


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



function LoadLPODetail() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadLPODetails",
        success: function (data) {


            $('#tblBank').DataTable().destroy();

            var datatableVariable = $('#tblBank').DataTable({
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
                               'data': 'LPONum'
                           },


                              { 'data': 'VendorName' },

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


                                {
                                    'data': 'DeliveryDate',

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


                           { 'data': 'ModeofPayment' },
                              { 'data': 'ApprovedBy' },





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
                id = Data["LPOID"]


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;




                document.getElementById("txtlponotab2").value = Data["LPONum"]
             
                $("#ddlvendor option").each(function () {
                    if ($(this).text() == Data["VendorName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtdate").value = Data["Date"]

                document.getElementById("txtdeliverydate").value = Data["DeliveryDate"]
                document.getElementById("txttermpayment").value = Data["TermsofPayment"]
                
                

                $("#ddlpaymentmode option").each(function () {
                    if ($(this).text() == Data["ModeofPayment"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                


                $("#ddltax option").each(function () {
                    if ($(this).text() == Data["Tax"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtdiscount").value = Data["Discount"]

                
                document.getElementById("txtcomment").value = Data["Comment"]

                
                document.getElementById("txtapprovedby").value = Data["ApprovedBy"]
                document.getElementById("LPOID").value = id;




                Mainform.LPOID.value = id



            });

            $('#tblBank tbody').on('click', "#btnDelete", function () {


                var currentrow = $(this).closest("tr")
                var table = $('#tblBank').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["LPOID"]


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
        url: "../api/Setup/DeleteLPOItem?id= " + ID + "&CompanyID=" + comid + "",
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
        url: "../api/Setup/DeleteLPODetail?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadLPODetail();



        }
    })

}


function GetValue()
{
    var unit = document.getElementById("txtunit").value;

    var quantity = document.getElementById("txtquantity").value;


    if (unit == "" || quantity == "")

    {
        document.getElementById("txtamount").value = "";


    }

    
    else
    {

    var amt = unit * quantity;


    document.getElementById("txtamount").value = amt;
    }

}

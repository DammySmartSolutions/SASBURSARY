


//$(document).ready(function () {
//    $(".tab_content").hide();
//    $("ul.tab-menu li:first").addClass("active").show();
//    $(".tab_content:first").show();

//    $("ul.tab-menu li").click(function () {
//        $("ul.tab-menu li").removeClass("active");
//        $(this).addClass("active");
//        $(".tab_content").hide();

//        var activeTab = $(this).find("a").attr("href");
//        $(activeTab).fadeIn(600);
//        return false;
//    });

//});




id = 0;
ID = 0;
const Mainform = document.getElementById("mainform")
window.onload = function onloadTable() {


            LoadDataTable();
            LoadDataTableAcademic();
            LoadDataTableBank();
            LoadDataTablePension();
            LoadDataTableNextofKin();
    
   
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
        url: "../api/Setup/LoadEmployeeData",
            success: function (data) {


            $('#table3').DataTable().destroy();

            var datatableVariable = $('#table3').DataTable({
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
                     { 'data': 'StaffID' },
                       { 'data': 'BursaryID' },
                    { 'data': 'EmpFname' },
                     { 'data': 'EmpLname' },
                      { 'data': 'Gender' },
                       { 'data': 'PhoneNumber' },
                        { 'data': 'StaffStatus' },

                {

                    "render": function (data, type, full, meta) {
                        return '<a id=btnEdit class="btn btn-default btn-primary" >Edit</a>'

                    }


                },


                ]



            })
            ;

            datatableVariable.buttons(0, null).container().appendTo(datatableVariable.table().container());
            $('#table3 tfoot th').each(function () {
                var placeHolderTitle = $('#table3 thead th').eq($(this).index()).text();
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

            $('#table3 tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#table3').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["StaffID"]
                var dateofb = Data["DateOfBirth"]
                var corrdob = moment(dateofb).format('YYYY-MM-DD')

                document.getElementById("txtstaffid").value = id
                document.getElementById("txtfirstname").value = Data["EmpFname"]
                document.getElementById("txtmiddlename").value = Data["EmpMname"]
                document.getElementById("txtlastname").value = Data["EmpLname"]
                document.getElementById("txtdateofbirth").value = corrdob
                document.getElementById("txtage").value = Data["Age"]
                document.getElementById("txtphonenumber").value = Data["PhoneNumber"]
                document.getElementById("txtemail").value = Data["EmailAddress"]
                document.getElementById("txtcontact").value = Data["ContactAddress"]
               
                $("#ddltitle option").each(function () {
                    if ($(this).text() == Data["Title"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlgender option").each(function () {
                    if ($(this).text() == Data["Gender"]) {
                            $(this).attr("selected", "selected")
                       }
                });

                $("#ddlmaritalstatus option").each(function () {
                    if ($(this).text() == Data["MaritalStatus"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlstateoforigin option").each(function () {
                    if ($(this).text() == Data["StateofOrigin"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var selectlocal = document.getElementById("ddllocalgovt");

                var el = document.createElement("option");
                el.textContent = Data["LocalGovt"];
                el.value = Data["LocalGovt"];
                $("#ddllocalgovt").empty();
                var length = selectlocal.options.length;
                
                selectlocal.appendChild(el);

                //$("#ddllocalgovt option").each(function () {
                //    if ($(this).text() == Data["LocalGovt"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                $("#ddlfaculty option").each(function () {
                    if ($(this).text() == Data["Faculty"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var selectdept = document.getElementById("ddlDept");

                var el = document.createElement("option");
                el.textContent = Data["Dept"];
                el.value = Data["Dept"];
                $("#ddlDept").empty();
                var length = selectdept.options.length;

                selectdept.appendChild(el);


                //$("#ddlDept option").each(function () {
                //    if ($(this).text() == Data["Dept"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                var selectunit = document.getElementById("ddlunit");

                var el = document.createElement("option");
                el.textContent = Data["Unit"];
                el.value = Data["Unit"];
                $("#ddlunit").empty();
                var length = selectunit.options.length;

                selectunit.appendChild(el);


                //$("#ddlunit option").each(function () {
                //    if ($(this).text() == Data["Unit"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                $("#ddlstafftype option").each(function () {
                    if ($(this).text() == Data["StaffType"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                var selectstafftype = document.getElementById("ddlstafftypeclass");

                var el = document.createElement("option");
                el.textContent = Data["StaffTypeClass"];
                el.value = Data["StaffTypeClass"];
                $("#selectstafftype").empty();
                var length = selectstafftype.options.length;

                selectstafftype.appendChild(el);

                //$("#ddlstafftypeclass option").each(function () {
                //    if ($(this).text() == Data["StaffTypeClass"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                $("#ddlstaffstatus option").each(function () {
                    if ($(this).text() == Data["StaffStatus"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                var selectstaffDesg = document.getElementById("ddldesg");

                var el = document.createElement("option");
                el.textContent = Data["Designation"];
                el.value = Data["Designation"];
                $("#selectstaffDesg").empty();
                var length = selectstaffDesg.options.length;

                selectstaffDesg.appendChild(el);


                //$("#ddldesg option").each(function () {
                //    if ($(this).text() == Data["Designation"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                var selectstaffsalary = document.getElementById("ddlsalary");

                var el = document.createElement("option");
                el.textContent = Data["SalaryGroup"];
                el.value = Data["SalaryGroup"];
                $("#selectstaffsalary").empty();
                var length = selectstaffsalary.options.length;

                selectstaffsalary.appendChild(el);




                //$("#ddlsalary option").each(function () {
                //    if ($(this).text() == Data["SalaryGroup"]) {
                //        $(this).attr("selected", "selected")
                //    }
                //});

                $("#ddlgrade option").each(function () {
                    if ($(this).text() == Data["GradeLevel"]) {
                        $(this).attr("selected", "selected")
                    }
                });


                $("#ddlstep option").each(function () {
                    if ($(this).text() == Data["Step"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                $("#ddlJobStatus option").each(function () {
                    if ($(this).text() == Data["JobStatus"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtjobduration").value = Data["Duration"]

                var dateofapp = Data["AppointmentDate"]
                var corrapp = moment(dateofapp).format('YYYY-MM-DD')
                document.getElementById("txtappointmentdate").value = corrapp

                var dateofpro = Data["LastPromotionDate"]
                var corrpro = moment(dateofpro).format('YYYY-MM-DD')
                document.getElementById("txtpromoteddate").value = corrpro


                var dateofterm = Data["TerminationDate"]
                var corrterm = moment(dateofterm).format('YYYY-MM-DD')
                document.getElementById("txtterminationdate").value = corrterm


                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["BursaryID"]
                document.getElementById("Bursaryid").value = bursid;
                              
                Mainform.Staffid.value = id

                var lg = document.getElementById("ddllocalgovt").value
                var dt = document.getElementById("ddlDept").value
                var ut = document.getElementById("ddlunit").value
                //var st = document.getElementById("ddlstafftypeclass").value = Data["StaffTypeClass"]
                var st =  Data["StaffTypeClass"]
              //  var dg = document.getElementById("ddldesg").value
                var dg = Data["Designation"]
               // var sy = document.getElementById("ddlsalary").value
                var sy = Data["SalaryGroup"]


                document.getElementById("editlocalgovt").value = lg
                document.getElementById("editdept").value = dt
                document.getElementById("editunit").value = ut
                document.getElementById("editstafftypeclass").value = st
                document.getElementById("editdesg").value = dg
                document.getElementById("editsalary").value = sy

            });

            $('#table3 tbody').on('click', "#btnDelete", function () {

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


function LoadDataTableAcademic() {

     var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];

   
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadEmployeeAcademics",
        success: function (data) {


            $('#table').DataTable().destroy();

            var datatableVariable = $('#table').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "30%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "10%", "targets": 3 }, { "width": "10%", "targets": 4 }, { "width": "10%", "targets": 5 }, { "width": "10%", "targets": 6 }, { "width": "10%", "targets": 7 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffID' },
                        { 'data': 'BursaryID' },
                    { 'data': 'InstitutionName' },
                     { 'data': 'Qualification' },
                      {
                          'data': 'AdmittedDate',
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
                           'data': 'GraduatedDate',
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
                id = Data["StaffID"]
                AcadId = Data["AcademicID"]

                document.getElementById("staffacadbackid").value = AcadId

                document.getElementById("txtacadstaffid").value = id
                document.getElementById("txtschoolname").value = Data["InstitutionName"]

                var dateofadm = Data["AdmittedDate"]
                var corradm = moment(dateofadm).format('YYYY-MM-DD')
                document.getElementById("txtadmitteddate").value = corradm

                var dateofgrad = Data["GraduatedDate"]
                var corrgrad = moment(dateofgrad).format('YYYY-MM-DD')
                document.getElementById("txtgraduateddate").value = corrgrad

                document.getElementById("txtqualification").value = Data["Qualification"]



                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["BursaryID"]
                document.getElementById("Bursaryid").value = bursid;

                document.getElementById("txtacadstaffcode").value = bursid;

                Mainform.Staffid.value = id






            });

            $('#table tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#table').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["AcademicID"]

                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemAcademic(ID, comid);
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



function DeleteItemAcademic(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteEmployeeAcad?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTableAcademic();



        }
    })

}







function LoadDataTableBank() {

    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
   

    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadEmployeeBank",
        success: function (data) {
        

            $('#table1').DataTable().destroy();

            var datatableVariable = $('#table1').DataTable({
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
                     { 'data': 'StaffID' },
                       { 'data': 'BursaryID' },
                    { 'data': 'BankName' },
                     { 'data': 'AccountName' },
                       { 'data': 'AccountNo' },
                       
                           
                      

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
                id = Data["StaffID"]
                BankId = Data["BankID"]

                document.getElementById("txtbankstaffid").value = id
                document.getElementById("staffbankid").value = BankId

                $("#ddlbankname option").each(function () {
                    if ($(this).text() == Data["BankName"]) {
                        $(this).attr("selected", "selected")
                    }
                });

                document.getElementById("txtaccountname").value = Data["AccountName"]
                document.getElementById("txtaccountno").value = Data["AccountNo"]
                document.getElementById("txtsortcode").value = Data["SortCode"]

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["BursaryID"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtbankstaffcode").value = bursid;




                Mainform.Staffid.value = id






            });

            $('#table1 tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#table1').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["BankID"]

                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemBank(ID, comid);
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


function DeleteItemBank(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteEmployeeBank?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTableBank();



        }
    })

}





function LoadDataTablePension() {
     var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];


    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadEmployeePensionDetail",
        success: function (data) {
          
            $('#tablePension').DataTable().destroy();

            var datatableVariable = $('#tablePension').DataTable({
                data: data,
                "bFilter": true,
                "bInfo": false,
                "bDisplayLength": 1000,
                "bLengthChange": true,
                "lengthMenu": [[5, 10, 15, 20, 25, 50, -1], [5, 10, 25, 50, "All"]],
                "columnDefs": [{ "width": "20%", "targets": 0 }, { "width": "20%", "targets": 1 }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }, { "width": "20%", "targets": 5 }],
                pageLength: 50,
                dom: "Bfrtip",
                buttons: [

               	'copy', 'csv', 'excel', 'pdf', 'print'


                ],
                columns: [
                     { 'data': 'StaffID' },
                         { 'data': 'BursaryID' },
                    { 'data': 'PFA' },
                     { 'data': 'PinNumber' },
                     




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
            $('#tablePension tfoot th').each(function () {
                var placeHolderTitle = $('#tablePension thead th').eq($(this).index()).text();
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

            $('#tablePension tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#tablePension').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["StaffID"]
                Pensionid = Data["PensionID"]

                document.getElementById("txtpensionstaffid").value = id
                document.getElementById("staffpensionid").value = Pensionid

               

               // document.getElementById("txtpfa").value = Data["PFA"]
                document.getElementById("txtpin").value = Data["PinNumber"]


                $("#ddlpfa option").each(function () {
                    if ($(this).text() == Data["PFA"]) {
                        $(this).attr("selected", "selected")
                    }
                });
               

                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["BursaryID"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtpensionstaffcode").value = bursid;


                Mainform.Staffid.value = id






            });

            $('#tablePension tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#tablePension').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["PensionID"]

                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemPension(ID, comid);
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



function DeleteItemPension(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteEmployeePension?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTablePension();



        }
    })

}







function LoadDataTableNextofKin() {
    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];

    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/LoadEmployeeNextofKin",
        success: function (data) {
           
            $('#table2').DataTable().destroy();

            var datatableVariable = $('#table2').DataTable({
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
                     { 'data': 'StaffID' },
                        { 'data': 'BursaryID' },
                    { 'data': 'NextofKinName' },
                     { 'data': 'PhoneNumber' },
                       { 'data': 'Relationship' },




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
            $('#table2 tfoot th').each(function () {
                var placeHolderTitle = $('#table2 thead th').eq($(this).index()).text();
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

            $('#table2 tbody').on('click', "#btnEdit", function () {
                // fetch the value on the grid
                var currentrow = $(this).closest("tr")
                var table = $('#table2').DataTable()
                var Data = table.row(currentrow).data();
                id = Data["StaffID"]
                NextId = Data["NextofKinID"]

                document.getElementById("txtnextofkinstaffid").value = id
                document.getElementById("staffnextid").value = NextId
                document.getElementById("txtnextofkinname").value = Data["NextofKinName"]
                document.getElementById("txtnextofkinphone").value = Data["PhoneNumber"]
                document.getElementById("txtnextofkinaddress").value = Data["Address"]


                $("#ddlrelationship option").each(function () {
                    if ($(this).text() == Data["Relationship"]) {
                        $(this).attr("selected", "selected")
                    }
                });

               
                var comid = Data["CompanyID"]

                document.getElementById("companyid").value = comid;

                var bursid = Data["BursaryID"]
                document.getElementById("Bursaryid").value = bursid;
                document.getElementById("txtnextofkinstaffcode").value = bursid;




                Mainform.Staffid.value = id






            });

            $('#table2 tbody').on('click', "#btnDelete", function () {

                var currentrow = $(this).closest("tr")
                var table = $('#table2').DataTable()
                var Data = table.row(currentrow).data();
                ID = Data["NextofKinID"]

                var comid = Data["CompanyID"]




                var Result = confirm("You are about to delete this record?")
                if (Result) {

                    DeleteItemNextKin(ID, comid);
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




function DeleteItemNextKin(ID, comid) {


    var CheckCookieValue = document.cookie.split("=");
    var getcomid = CheckCookieValue[2];
    $.ajax({
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: "{}",
        url: "../api/Setup/DeleteEmployeeNextKin?id= " + ID + "&CompanyID=" + comid + "",
        success: function (data) {
            alert("Record Deleted!!!");
            ID = 0;
            LoadDataTableNextofKin();



        }
    })

}







//function SaveStaffClass() {

//    const Action = document.getElementById("action");
//    Action.name = "Action"
//    Action.value = "Save"
//    Mainform.submit()
//}


function GetAge()
{
    var dob = document.getElementById("txtdateofbirth").value;
    var Vdob = dob.split('-');
    var yers = Vdob[0].split('-');
    var yrs = yers[0];
    var today = new Date();

    var yyyy = today.getFullYear();
    var ages = yyyy - yrs;
    document.getElementById("txtage").value = ages;
    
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

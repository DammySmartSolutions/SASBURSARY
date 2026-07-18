<%@ Page Title ="DASHBOARD"  Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="PayrollManager.Dashboard"  EnableEventValidation="true" MasterPageFile="~/Site.Master"  %>


<asp:Content ContentPlaceHolderID="MainContent" runat="server" ID ="Content" >
   
      <div class="content-wrapper">

     

           <section class="content">
            <div class="container-fluid">



                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        


                        <div class="col-lg-3 col-6">
                        <!-- small box -->
                        <div class="small-box bg-danger">
                            <div class="inner">
                                <h3><label id="depttotal" style ="position:relative;"> </label></h3>

                                <p>System Users</p>
                            </div>
                            <div class="icon">
                                <i class="ion ion-pie-graph"></i>
                            </div>
                            <a href="#" class="small-box-footer"><i class="fas fa-arrow-circle-right"></i></a>
                        </div>
                    </div>

                        <div class="col-lg-3 col-6">
                        <!-- small box -->
                        <div class="small-box bg-info">
                            <div class="inner">
                                <h3>  <label id="stdtotal" style ="position:relative;"> </label></h3>

                                <p>Total No of Staffs</p>
                            </div>
                            <div class="icon">
                                <i class="ion ion-stats-bars"></i>
                            </div>
                            <a href="#" class="small-box-footer"><i class="fas fa-arrow-circle-right"></i></a>
                        </div>
                    </div>


                        <div class="col-lg-3 col-6">
                        <!-- small box -->
                        <div class="small-box bg-warning">
                            <div class="inner">
                                <h3><label id="stdcreditor" style ="position:relative;"> </label></h3>

                                <p>Number of Academic Staffs </p>
                            </div>
                            <div class="icon">
                                <i class="ion ion-person-add"></i>
                            </div>
                            <a href="#" class="small-box-footer"> <i class="fas fa-arrow-circle-right"></i></a>
                        </div>
                    </div>


                        <div class="col-lg-3 col-6">
                        <!-- small box -->
                        <div class="small-box bg-success">
                            <div class="inner">
                                <h3><label id="stddebitor" style ="position:relative;"> </label></h3>

                                <p>Number of Non-Academic Staffs</p>
                            </div>
                            <div class="icon">
                                <i class="ion ion-stats-bars"></i>
                            </div>
                            <a href="#" class="small-box-footer"> <i class="fas fa-arrow-circle-right"></i></a>
                        </div>
                    </div>


                        

                        


                        
                    </div>
                
       
        
                 <div class="row">

                 <section class="col-lg-12 connectedSortable">
                        <!-- Custom tabs (Charts with tabs)-->
                        <div class="card">
                            <div class="card-header">
                                <h3 class="card-title">
                                    <i class="fas fa-chart-pie mr-1"></i>
                                NUMBER OF STAFF BY FACULTY
                                </h3>
                                <div class="card-tools">
                                    <ul class="nav nav-pills ml-auto">
                                        <li class="nav-item">
                                            <a class="nav-link active" href="#revenue-chart" data-toggle="tab">Barchart</a>
                                        </li>
                                        <li class="nav-item">
<%--                                            <a class="nav-link" href="#sales-chart" data-toggle="tab">Donut</a>--%>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                            <!-- /.card-header -->
                            <div class="card-body">
                                <div class="tab-content p-0">
                                    <!-- Morris chart - Sales -->
                                    <div class="chart tab-pane active" <%--id="revenue-chart"--%>
                                        style="position: relative; height: 350px;">
                                        <canvas id="staffchart" height="300" style="height: 300px;"></canvas>
                                    </div>
                                    <%--<div class="chart tab-pane" id="sales-chart" style="position: relative; height: 1200px;">
                                        <canvas id="staffchart" height="300" style="height: 300px;"></canvas>
                                    </div>--%>
                                </div>
                            </div>
                            <!-- /.card-body -->
                        </div>


                     </section>
                     </div>

        
        
                                    

                   <div class="row">


                        <section class="col-lg-12 connectedSortable">
                        <!-- Custom tabs (Charts with tabs)-->
                        <div class="card">
                            <div class="card-header">
                                <h3 class="card-title">
                                    <i class="fas fa-chart-pie mr-1"></i>
                                   Payroll Statistics
                                </h3>
                                <div class="card-tools">
                                    <ul class="nav nav-pills ml-auto">
                                        <li class="nav-item">
                                            <a class="nav-link active" href="#revenue-chart" data-toggle="tab">Payroll</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" href="#sales-chart" data-toggle="tab">Tax </a>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                            <!-- /.card-header -->
                            <div class="card-body">
                                <div class="tab-content p-0">
                                    <!-- Morris chart - Sales -->
                                    <div class="chart tab-pane active" id="revenue-chart"
                                        style="position: relative; height: 350px;">
                                        <canvas id="barchart" height="300" style="height: 300px;"></canvas>
                                    </div>
                                    <div class="chart tab-pane" id="sales-chart" style="position: relative; height: 350px;">
                                        <canvas id="taxchart" height="300" style="height: 300px;"></canvas>
                                    </div>
                                </div>
                            </div>
                            <!-- /.card-body -->
                        </div>
                     

                            </section>

                       </div>








                </div>




   </section>
     
   </div>

   
 
   
 <%-- <script src="js/charts/Chart.js"></script>
   
   <link href="Content/Chart.min.css" rel="stylesheet" />


    <link href="Content/Chart.css" rel="stylesheet" />--%>


    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/3.5.1/chart.min.js"></script>

    <script type ="text/javascript">

         
      
        window.onload = function onloadTable() {
            

            LoadTotalSystemUser();

            LoadTotalStaffs();
            LoadAcadTotalStaffs();
            LoadNonAcadTotalStaffs();
            LoadPayrollDetails();
            LoadStaffDetails();
           // LoadTaxDetails();
           
           
    
        }

       

        function LoadTotalSystemUser() {

            var CheckCookieValue = document.cookie.split("=");
            var getcomid = CheckCookieValue[2];


            $.ajax({
                type: "GET",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: false,
                data: "{}",
                url: "../api/Setup/LoadTotalSystemUser",
                success: function (data) {

                    document.getElementById("depttotal").innerHTML = data;

                }
            })

        }



           function LoadTotalStaffs() {

               var CheckCookieValue = document.cookie.split("=");
               var getcomid = CheckCookieValue[2];


               $.ajax({
                   type: "GET",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   cache: false,
                   data: "{}",
                   url: "../api/Setup/LoadTotalStaffs",
                   success: function (data) {
            
                    document.getElementById("stdtotal").innerHTML = data;
        
                         }
            })

           }


           function LoadAcadTotalStaffs() {

               var CheckCookieValue = document.cookie.split("=");
               var getcomid = CheckCookieValue[2];


               $.ajax({
                   type: "GET",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   cache: false,
                   data: "{}",
                   url: "../api/Setup/LoadAcadTotalStaffs",
                   success: function (data) {

                       document.getElementById("stdcreditor").innerHTML = data;

                   }
               })

           }

           function  LoadNonAcadTotalStaffs() {

               var CheckCookieValue = document.cookie.split("=");
               var getcomid = CheckCookieValue[2];


               $.ajax({
                   type: "GET",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   cache: false,
                   data: "{}",
                   url: "../api/Setup/LoadNonAcadTotalStaffs",
                   success: function (data) {

                       document.getElementById("stddebitor").innerHTML = data;

                   }
               })

           }


             function LoadPayrollDetails() {

            var CheckCookieValue = document.cookie.split("=");
            var getcomid = CheckCookieValue[2];


            $.ajax({
                type: "GET",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: false,
                data: "{}",
                url: "../api/Setup/LoadPayrollBarchart",
                success: function (data) {


                    var elements = Array();
                    elements = data;

                    var monthLbel = Array();
                    var grosspaylabel= Array();

                    var i;

                    for (i = 0; i < elements.length; i++) {
                        monthLbel.push(elements[i].Month);
                        var getdata = elements[i].totalGrossPay;
                        var datas = getdata.replace(/,/g, '');
                        grosspaylabel.push(parseFloat(datas));

                      
                       
                    }

                 
                    var ctx = document.getElementById('barchart').getContext('2d');
                                  var myChart = new Chart(ctx, {
                                    type: 'bar',
                                    data: {
                                        labels: monthLbel,
                                        datasets: [{
                                            label: 'Monthly Payroll Per Gross Pay',
                                            data: grosspaylabel,
                                            backgroundColor: [
                                                'blue',
                                                'rgba(54, 162, 235, 0.2)',
                                                'rgba(255, 206, 86, 0.2)',
                                                'rgba(75, 192, 192, 0.2)',
                                                'rgba(153, 102, 255, 0.2)',
                                                'violet',
                                                  'blue',
                                                  'green',
                                                  'almond',
                                                   'maroon',
                                                   'gold',
                                                   'pink',
                                                   'purple',
                                                   '#ead'
                                            ],

                                          
                                            borderColor: [
                                                'black',
                                                   'black',
                                                   'black',
                                                   'black',
                                                   'black',
                                                   'black',
                                                'black',
                                                  'black',
                                                   'black',
                                                   'black',
                                                    'black',
                                                   'black',
                                                    'black',
                                                     'black'

                                            ],
                                            borderWidth: 0
                                        },
                                            ]
                                    },
                                    options: {
                                        scales: {
                                            yAxes: [{
                                                display: true,
                                                ticks: {
                                                    beginAtZero: true,
                                                 //   min: 0,
                                                  //  max: 100000000,

                                                }
                                            }]
                                        }
                                    }
                    
                    });
                    
                }

            });

             }



             function LoadStaffDetails() {

                 var CheckCookieValue = document.cookie.split("=");
                 var getcomid = CheckCookieValue[2];


                 $.ajax({
                     type: "GET",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     cache: false,
                     data: "{}",
                     url: "../api/Setup/LoadStaffBarchart",
                     success: function (data) {


                         var elements = Array();
                         elements = data;

                         var monthLbel = Array();
                         var grosspaylabel = Array();

                         var i;

                         for (i = 0; i < elements.length; i++) {
                             monthLbel.push(elements[i].Faculty);
                             grosspaylabel.push(elements[i].BursaryID);
                             



                         }


                         var ctx = document.getElementById('staffchart').getContext('2d');
                         var myChart = new Chart(ctx, {
                             type: 'bar',
                             data: {
                                 labels: monthLbel,
                                 datasets: [{
                                     label: 'Number of Staffs by Faculty',
                                     data: grosspaylabel,
                                     backgroundColor: [
                                         'blue',
                                         'rgba(54, 162, 235, 0.2)',
                                         'rgba(255, 206, 86, 0.2)',
                                         'rgba(75, 192, 192, 0.2)',
                                         'rgba(153, 102, 255, 0.2)',
                                         'violet',
                                           'blue',
                                           'green',
                                           'almond',
                                            'maroon',
                                            'gold',
                                            'pink',
                                            'purple',
                                            '#ead'
                                     ],


                                     borderColor: [
                                         'black',
                                            'black',
                                            'black',
                                            'black',
                                            'black',
                                            'black',
                                         'black',
                                           'black',
                                            'black',
                                            'black',
                                             'black',
                                            'black',
                                             'black',
                                              'black'

                                     ],
                                     borderWidth: 0
                                 },
                                 ]
                             },
                             options: {
                                 scales: {
                                     yAxes: [{
                                         display: true,
                                         ticks: {
                                             beginAtZero: true,
                                             //   min: 0,
                                             //  max: 100000000,

                                         }
                                     }]
                                 }
                             }

                         });

                     }

                 });

             }


             function LoadTaxDetails() {

                 var CheckCookieValue = document.cookie.split("=");
                 var getcomid = CheckCookieValue[2];


                 $.ajax({
                     type: "GET",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     cache: false,
                     data: "{}",
                     url: "../api/Setup/LoadTaxBarchart",
                     success: function (data) {


                         var elements = Array();
                         elements = data;

                         var monthLbel = Array();
                         var grosspaylabel = Array();

                         var i;

                         for (i = 0; i < elements.length; i++) {
                             monthLbel.push(elements[i].Month);
                             var getdata = elements[i].totalTax;
                             var datas = getdata.replace(/,/g, '');
                             grosspaylabel.push(parseFloat(datas));



                         }


                         var ctx = document.getElementById('taxchart').getContext('2d');
                         var myChart = new Chart(ctx, {
                             type: 'doughnut',
                             data: {
                                 labels: monthLbel,
                                 datasets: [{
                                     label: 'Monthly Tax Per Values',
                                     data: grosspaylabel,
                                     backgroundColor: [
                                         'blue',
                                         'rgba(54, 162, 235, 0.2)',
                                         'rgba(255, 206, 86, 0.2)',
                                         'rgba(75, 192, 192, 0.2)',
                                         'rgba(153, 102, 255, 0.2)',
                                         'violet',
                                           'blue',
                                           'green',
                                           'almond',
                                            'maroon',
                                            'gold',
                                            'pink',
                                            'purple',
                                            '#ead'
                                     ],


                                     //borderColor: [
                                     //    'black',
                                     //       'black',
                                     //       'black',
                                     //       'black',
                                     //       'black',
                                     //       'black',
                                     //    'black',
                                     //      'black',
                                     //       'black',
                                     //       'black',
                                     //        'black',
                                     //       'black',
                                     //        'black',
                                     //         'black'

                                     //],
                                     //borderWidth: 5
                                     hoverOffset: 4
                                 },
                                 ]
                             },
                             //options: {
                             //    scales: {
                             //        yAxes: [{
                             //            display: true,
                             //            ticks: {
                             //                beginAtZero: true,
                             //                //   min: 0,
                             //                //  max: 100000000,

                             //            }
                             //        }]
                             //    }
                             //}

                         });

                     }

                 });

             }

     



        
    
    </script>
   
</asp:Content>


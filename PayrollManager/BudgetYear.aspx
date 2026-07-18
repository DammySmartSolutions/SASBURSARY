<%@ Page Language="C#" Title="Setup Budget Year" ClientIDMode="Static" MasterPageFile="~/Site.Master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="BudgetYear.aspx.cs" Inherits="PayrollManager.BudgetYear" %>

<asp:content id="Content1" contentplaceholderid="MainContent" runat="server">

  
      <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
        

     <link href="https://cdn.datatables.net/1.11.4/css/jquery.dataTables.min.css" rel="stylesheet" />
   <link href="https://cdn.datatables.net/buttons/2.2.2/css/buttons.dataTables.min.css" rel="stylesheet" />
      

  <script src="https://code.jquery.com/jquery-3.5.1.js"></script>
 <script src="https://cdn.datatables.net/1.11.4/js/jquery.dataTables.min.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/dataTables.buttons.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/buttons.html5.min.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/buttons.print.min.js"></script>


      <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/BudgetYear.js"></script>

   <script src="https://code.jquery.com/jquery-1.9.1.js"></script>
  <script src="https://code.jquery.com/ui/1.9.1/jquery-ui.js"></script>
<link rel="stylesheet" href="http://code.jquery.com/ui/1.9.1/themes/base/jquery-ui.css" />

    <script type="text/javascript">

        $(function () {
            $('#datepicker2').datepicker({
                yearRange: "c-100:c",
                changeMonth: false,
                changeYear: true,
                showButtonPanel: true,
                closeText: 'Select',
                currentText: 'This year',
                onClose: function (dateText, inst) {
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).val($.datepicker.formatDate('yy', new Date(year, 1, 1)));
                }
            }).focus(function () {
                $(".ui-datepicker-month").hide();
                $(".ui-datepicker-calendar").hide();
                $(".ui-datepicker-current").hide();
                $(".ui-datepicker-prev").hide();
                $(".ui-datepicker-next").hide();
                $("#ui-datepicker-div").position({
                    my: "left top",
                    at: "left bottom",
                    of: $(this)
                });
            }).attr("readonly", false);
        });
        // --------------------------------






    </script>
    


   
             <div class="row" style="position:relative; margin-top:1%; left:1%">
                                <div class="col-sm-3">
                                    <label for="ddlstart" style="float: right">Start Month:</label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:DropDownList ID="ddlstart" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                </div>
                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                                    <div class="col-sm-3">
                                     <label for="ddlend" style="float: right">End Month:</label>
                                    </div>
                                 <div class="col-sm-3">
                                    <asp:DropDownList ID="ddlend" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                </div>
                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                                    <div class="col-sm-3">
                                     <label for="ddlend" style="float: right">Year:</label>
                                    </div>
                                 <div class="col-sm-3">
                                    <input type="text"    id="datepicker2" runat="server" class="form-control" />
                                </div>
                                </div>
                                <br />
                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                                    <div class="col-sm-4">
                                        <button type="button" id="btnsave" onclick="SaveEmployeeClass()" runat="server"
                                        class="btn  btn-primary " style="float:right">
                                        Save</button>
                                    </div>

                                </div>

                                    

                                
                         
                <div class="row" style="position:relative; margin-top:1%; left:10%">

                       <table id="table" class="table  table-hover  table-striped">
                           <thead>
                               <tr>


                                   <th>Start Month</th>
                                   <th>End Month</th>
                                   <th>Year</th>

                                   <th>#</th>
                                   <%-- <th>#</th>--%>
                               </tr>
                           </thead>
                           <tbody style="width: 100%"></tbody>

                       </table>

        </div>





        
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="budgetid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
    </div>

  
  

  



</asp:content>
<%@ Page Language="C#" Title="Setup Accounting Year" MasterPageFile="~/Site.Master"  ClientIDMode="Static" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="AccountingYear.aspx.cs" Inherits="PayrollManager.AccountingYear" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  



    <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
        

    


        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3">
                <label for="txtstartdate" style="float: right">Start Date:</label>
            </div>
            <div class="col-sm-3">
                <input type="date" runat="server" id="txtstartdate" class="form-control" />
            </div>
        </div>

    
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3">
                <label for="txtenddate" style="float: right">End Date:</label>
            </div>
            <div class="col-sm-3">
                <input type="date" runat="server" id="txtenddate" class="form-control" />
            </div>
        </div>

      
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3"></div>
             <div class="col-sm-3">
                <button type="button" id="btnsave" onclick="SaveEmployeeClass()" runat="server"
                    class="btn btn-primary ">
                    Save</button>
            </div>

        </div>


        <div class="row"  style="position:relative; margin-top:2%; left:5%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>


                        <th>Start Date</th>
                        <th>End Date</th>

                        <th>#</th>
                         <th>#</th>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>






        <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="accountingyearid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
    </div>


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
    <script src="Scripts/AccountingYear.js"></script>
  


</asp:Content>
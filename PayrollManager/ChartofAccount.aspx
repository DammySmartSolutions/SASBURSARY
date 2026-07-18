<%@ Page Language="C#" Title="Chart of Account" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"   AutoEventWireup="true" CodeBehind="ChartofAccount.aspx.cs" Inherits="PayrollManager.ChartofAccount" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  
     <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />





        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="ddlacctCategory" style="float: right">Account Category:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlacctCategory" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="txtcodeno" style="float: right">Account Code:</label>
            </div>

            <div class="col-sm-3">

                <input type="number" runat="server" class="form-control" id="txtcodeno" />
            </div>

        </div>


        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtcodename" style="float: right">Account Code Name:</label>
            </div>
            <div class="col-sm-3">

                <input type="text" runat="server" class="form-control" id="txtcodename" />
            </div>

             <div class="col-sm-3">
                <label for="txtacctno" style="float: right">Account Number:</label>
            </div>

             <div class="col-sm-3">

                <input type="number" runat="server" class="form-control" id="txtacctno" />
            </div>
        </div>

        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtacctname" style="float: right">Account Name:</label>
            </div>
            <div class="col-sm-3">

                <input type="text" runat="server" class="form-control" id="txtacctname" />
            </div>
        </div>



        <div class="row" style="position:relative; margin-top:1%; left:1%">
           
            <div class="col-sm-3">
            </div>
             <div class="col-sm-3">

     <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary float-right" runat="server" OnClick="btnsave_Click" />


            </div>
            
        </div>





        <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>


                        <th>Account Category</th>
                        <th>Account Heading Number</th>
                        <th>Account Heading Name</th>
                         <th>Account Number</th>
                         <th>Account Name</th>
                        <th>#</th>
                        <th>#</th>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>







        <asp:HiddenField runat="server" ClientIDMode="Static" ID="chartaccountID" />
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
    <script src="Scripts/ChartofAccount.js"></script>



</asp:Content>
<%@ Page Language="C#" Title="Setup Bank Details" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BankAccountDetails.aspx.cs" Inherits="PayrollManager.BankAccountDetails" %>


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
                <label for="txtbankcode" style="float: right">Bank Code:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtbankcode" class="form-control" readonly="readonly" />

            </div>

            <div class="col-sm-3">
                <label for="ddlbankname" style="float: right">Bank Name:</label>
            </div>

            <div class="col-sm-3">
                <asp:DropDownList ID="ddlbankname" runat="server" CssClass="form-control" Width="77%">
                </asp:DropDownList>

            </div>


        </div>


        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtaccountname" style="float: right">Account Name:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtaccountname" class="form-control" />

            </div>

            <div class="col-sm-3">
                <label for="txtaccountno" style="float: right">Account Number:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtaccountno" class="form-control" />

            </div>


        </div>


        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtsortcode" style="float: right">Sort Code:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtsortcode" class="form-control" />

            </div>

            <div class="col-sm-3">
                <label for="ddlaccounttype" style="float: right">Account Type:</label>
            </div>

            <div class="col-sm-3">
                <asp:DropDownList ID="ddlaccounttype" runat="server" CssClass="form-control">
                </asp:DropDownList>

            </div>


        </div>



        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-6">
            </div>
            <div class="col-sm-6">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click"  />
            </div>
        </div>





        <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>



                        <th>Bank Code</th>
                        <th>Bank Name</th>
                        <th>Account Name</th>
                        <th>Account Number</th>
                        <th>Sort Code</th>
                        <th>Account Type</th>

                        <th>#</th>
                        <th>#</th>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>







        <asp:HiddenField runat="server" ClientIDMode="Static" ID="BankID" />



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
    <script src="Scripts/BankAccountDetails.js"></script>



</asp:Content>
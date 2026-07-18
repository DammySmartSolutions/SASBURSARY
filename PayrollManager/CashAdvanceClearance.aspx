<%@ Page Language="C#" Title="CASH ADVANCE CLEARANCE" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CashAdvanceClearance.aspx.cs" Inherits="PayrollManager.CashAdvanceClearance" %>







<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

   


    <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>

        <br />



        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txtrefnumber" style="float: right">Ref. Number:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtrefnumber" class="form-control"  />

            </div>

            <div class="col-sm-3">
              <label for="txtstaffname" style="float: right">Staff Name:</label>
            </div>

            <div class="col-sm-3">
               <input type="text" runat="server" id="txtstaffname" class="form-control"  />

            </div>


        </div>

        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txttransdate" style="float: right">Transaction Date:</label>
            </div>

            <div class="col-sm-3">
                <input type="Date" runat="server" id="txttransdate" class="form-control"  />

            </div>

            <div class="col-sm-3">
              <label for="txtpurpose" style="float: right">Purpose:</label>
            </div>

            <div class="col-sm-3">
                <textarea id="txtpurpose" runat="server"  class="form-control" ></textarea>
                        </div>


        </div>
        <br />
        
        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txtexpectdate" style="float: right">Expected Date:</label>
            </div>

            <div class="col-sm-3">
                <input type="Date" runat="server" id="txtexpectdate" class="form-control"  />

            </div>

            <div class="col-sm-3">
              <label for="txtamtcollected" style="float: right">Amt Collected:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtamtcollected" class="form-control"  placeholder="0.00" />
                        </div>


        </div>

        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txtamtreturned" style="float: right">Amt Returned:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtamtreturned" class="form-control" placeholder="0.00"  />

            </div>

            <div class="col-sm-3">
              <label for="txtdatecleared" style="float: right">Date Cleared</label>
            </div>

            <div class="col-sm-3">
                <input type="date" runat="server" id="txtdatecleared" class="form-control"  />
                        </div>


        </div>

        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txtcomment" style="float: right">Comment:</label>
            </div>

            <div class="col-sm-3">

                <textarea runat="server" id="txtcomment" class="form-control" ></textarea>
            

            </div>

            <div class="col-sm-3">
            
            </div>

            <div class="col-sm-3">
               
                        </div>


        </div>
        <br />


        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-5">
            </div>
            <div class="col-sm-6">
                <asp:Button ID="btnclearadvance" Text="Clear Advance" CssClass="btn  btn-primary" runat="server" OnClick="btnclearadvance_Click"  />
            </div>
        </div>





        <div class="row" style="position:relative; margin-top:1%; left:4%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>



                        <th>Ref.No</th>
                         <th>Staff Name</th>
                         <th>Transaction Date</th>
                         <th>Expected Date</th>
                         <th>Amount Collected</th>
                         <th>Amount Returned</th>
                        
                        <th>#</th>
                     <%--   <th>#</th>--%>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>







        <asp:HiddenField runat="server" ClientIDMode="Static" ID="CashAdvanceClearID" />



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
   

    <script src="Scripts/CashAdvClearance.js"></script>

</asp:Content>
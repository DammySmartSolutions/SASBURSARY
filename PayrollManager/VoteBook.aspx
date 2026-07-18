<%@ Page Language="C#" Title="Vote Book" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"   AutoEventWireup="true" CodeBehind="VoteBook.aspx.cs" Inherits="PayrollManager.VoteBook" %>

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
                <label for="txtdate" style="float: right">Date:</label>
            </div>
            <div class="col-sm-3">
                <input type="date" id="txtdate" runat="server" Class="form-control" />
               
            </div>

            <div class="col-sm-3">
                <label for="txtpaymentvoucher" style="float: right">PV Number:</label>
            </div>
            <div class="col-sm-3">
               <input type="text" id="txtpaymentvoucher" runat="server" Class="form-control" />
            </div>
        </div>

         <div class="row" style="position:relative; margin-top:1%; left:1%">

            <div class="col-sm-3">
                <label for="txtparticular" style="float: right">Particular:</label>
            </div>
            <div class="col-sm-3">
               <textarea runat="server" class="form-control" id="txtparticular"></textarea>
            </div>

            <div class="col-sm-3">
                <label for="txtpayment" style="float: right">Payment:</label>
            </div>
            <div class="col-sm-3">
                 <input type="text" id="txtpayment" runat="server" Class="form-control" />
            </div>

            
        </div>


        <br />
         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtcommitedpay" style="float: right">Committed Payment:</label>
            </div>
            <div class="col-sm-3">
            <input type="text" id="txtcommitedpay" runat="server" Class="form-control" />       

            </div>

            <div class="col-sm-3">
                <label for="txtbalance" style="float: right">Balance:</label>
            </div>
            <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtbalance"  />
            </div>


        </div>


         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="txtuncommitedbalance" style="float: right">Uncommitted Balance:</label>
            </div>
            <div class="col-sm-3">
                <input type="text" runat="server" class="form-control" id="txtuncommitedbalance"  />          

            </div>

            <div class="col-sm-3">
                <label for="txtremark" style="float: right">Remarks:</label>
            </div>
            <div class="col-sm-3">
           <textarea runat="server" class="form-control" id="txtremark"></textarea>
            </div>


        </div>

        <br />



         <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3">
                <label for="txtLiabilityref" style="float: right">Liability Ref.:</label>
            </div>
             <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtLiabilityref"  />
            </div>


             <div class="col-sm-3">
                <label for="txtLiabilityinc" style="float: right">Liability Inc.::</label>
            </div>
             <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtLiabilityinc"  />
            </div>
        </div>
        
         <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3">

                <label for="txtoutstliability" style="float: right">Outstanding Liability:</label>
            </div>
             <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtoutstliability"  />
            </div>


             <div class="col-sm-3">
               
            </div>
             <div class="col-sm-3">
          
            </div>
        </div>


        
         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-6">
            </div>
            <div class="col-sm-6">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn  btn-primary" runat="server" OnClick="btnsave_Click"     />
            </div>
        </div>





         <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>

                        
                      
                         <th>Date</th>
                        <th>PV.No</th>
                        <th>Particular</th>
                        <th>Payment</th>
                        <th>Committed Payment</th>
                          <th>Balance</th>
                        <th>Uncommitted Balance</th>
                         <th>Remarks</th>
                         <th>Liabilities Ref</th>
                        <th>Liabilities Incured</th>
                        <th>Outstanding Liabilities</th>
                          <th>#</th>
                        <th>#</th>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>







        <asp:HiddenField runat="server" ClientIDMode="Static" ID="VotebookID" />

         

        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
    </div>





    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/VoteBook.js"></script>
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



</asp:Content>

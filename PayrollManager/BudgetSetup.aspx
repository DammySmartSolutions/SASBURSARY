<%@ Page Language="C#" Title="Budget Setup" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BudgetSetup.aspx.cs" Inherits="PayrollManager.BudgetSetup" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
 
           <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <asp:UpdatePanel runat="server" id="UpdatePanel" updatemode="Conditional">

              <ContentTemplate>

         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="ddlstartmonth" style="float: right">Start Month:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlstartmonth" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="ddlendmonth" style="float: right">End Month:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlendmonth" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
        </div>

         <div class="row" style="position:relative; margin-top:1%; left:1%">

            <div class="col-sm-3">
                <label for="ddlyear" style="float: right">Year:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlyear" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="ddlcategory" style="float: right">Category:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlcategory" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            
        </div>

         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="ddlfaculty" style="float: right">Faculty:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlfaculty" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged" Width="77%"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="txtfacultybudgetcode" style="float: right">Faculty Budget Code:</label>
            </div>
            <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtfacultybudgetcode" readonly="readonly"  />
            </div>


        </div>


         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
                <label for="ddlDept" style="float: right">Department:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDept_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="txtdeptbudgetcode" style="float: right">Dept Budget Code:</label>
            </div>
            <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtdeptbudgetcode"  readonly="readonly" />
            </div>


        </div>



         <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3">
                <label for="txtitem" style="float: right">Item:</label>
            </div>
             <div class="col-sm-3">
            <textarea runat="server" class="form-control" id="txtitem"></textarea>
            </div>


             <div class="col-sm-3">
                <label for="txtamount" style="float: right">Amount:</label>
            </div>
             <div class="col-sm-3">
            <input type="text" runat="server" class="form-control" id="txtamount" placeholder="0.00"   />
            </div>
        </div>

                   </ContentTemplate>
        </asp:UpdatePanel>
        
        <br />
         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-6">
            </div>
            <div class="col-sm-6">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click" />
            </div>
        </div>





         <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                    <tr>

                        
                      
                         <th>S/N</th>
                        <th>Category</th>
                        <th>Year</th>
                        <th>Faculty Budget Code</th>
                        <th>Faculty</th>
                          <th>Department Budget Code</th>
                        <th>Department</th>
                         <th>Item</th>
                         <th>Amount</th>
                          <th>#</th>
                        <th>#</th>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>







        <asp:HiddenField runat="server" ClientIDMode="Static" ID="BudgetsetupID" />

         <asp:HiddenField runat="server" ClientIDMode="Static" ID="EditDept" />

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
  
    <script src="Scripts/BudgetSetup.js"></script>


</asp:Content>
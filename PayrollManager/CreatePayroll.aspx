<%@ Page Language="C#" Title="Create Payroll" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreatePayroll.aspx.cs" Inherits="PayrollManager.CreatePayroll" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
    <div class="content-wrapper"> 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


          <div class="row" style="position:relative; margin-top:1%; left:1%">
 
            <div class="col-sm-2">
                 <label for="txtmonth" style="float:right">Month and Year :</label>
            </div>

            <div class="col-sm-3">
             <input type="month" id="txtmonth" runat="server" class="form-control"  />
             
            </div>



             <div class="col-sm-3">
                <asp:Button ID="btnCreatePayroll" runat="server" CssClass="btn  btn-primary" Text="Create Payroll" OnClick="btnCreatePayroll_Click" OnClientClick="return confirm_method()" />
            </div>

            

        </div>
         <br />    <br /> 
        <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                <thead>
                 <tr>


                        <th>PayrollID</th>
                          <th>StaffID</th>
                        <th>Staff Code</th>
                        <th>Staff Types</th>
                        <th>Basic Pay</th>
                       <%-- <th>Allowances</th>
                           <th>Amount</th>
                          <th>Deduction</th>
                        <th>Amount</th>--%>
                        <th>Pension</th>
                           <th>Tax</th>
                          <th>Gross Pay</th>
                        <th>Net Pay</th>

                        <th>#</th>
                        <%-- <th>#</th>--%>
                    </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>














  
        
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="confirmationid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="taxformid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="stafftaxid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="netpayid" />
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="Bursaryid" />
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
           

   </div> 
    <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/CreatePayrollJS.js"></script>
    <script src="Scripts/jquery-1.10.2.js"></script>
    <script src="js/jquery-ui.js"></script>   
 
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


    <script type="text/javascript">
     
    


       
      
        function confirm_method()  
        {  
            var Result = confirm("You are about to Create Payroll?")
            if (Result==true) {
                document.getElementById("confirmationid").value = 'true';
               
                return true;
            }
            else
            {
                document.getElementById("confirmationid").value = 'false';
                return false;
            }
        }  

       
      

      

     
    </script>
    
</asp:Content>
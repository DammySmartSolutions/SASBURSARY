<%@ Page Title="Allowance Scale Setup" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="AllowanceScale.aspx.cs" Inherits="PayrollManager.AllowanceScale" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 

     <div class="content-wrapper" > 

    
        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


       

                     <div class="row" style="position:relative; margin-top:1%; left:1%">
        <div class="col-sm-2">
              <label for="ddlsalarygroup" style="float:right">Salary Group:</label>
        </div>
       <div class="col-sm-4">
           <asp:DropDownList ID="ddlsalarygroup" runat="server" CssClass="form-control" Width="77%"></asp:DropDownList>
       </div>

        <div class="col-sm-2">
           <label for="ddlstafftype" style="float:right">Staff Type:</label>
      </div>
      <div class="col-sm-4">
            <asp:DropDownList ID="ddlstafftype" runat="server"  CssClass ="form-control" Width="77%"  ></asp:DropDownList>
            
      </div>

         </div>

            

  <div class="row" style="position:relative; margin-top:1%; left:1%">
      <div class="col-sm-2">
           <label for="ddlGradeLevel" style="float:right">Grade Level:</label>
      </div>
      <div class="col-sm-4">
            <asp:DropDownList ID="ddlGradeLevel" runat="server"  CssClass ="form-control" OnSelectedIndexChanged="ddlGradeLevel_SelectedIndexChanged" Width="77%">
                           </asp:DropDownList>
      </div>

       <div class="col-sm-2">
           <label for="ddlstep" style="float:right">Step:</label>
      </div>


      <div class="col-sm-4">
            <asp:DropDownList ID="ddlstep" runat="server" AutoPostBack="true"  CssClass ="form-control" OnSelectedIndexChanged="ddlstep_SelectedIndexChanged" Width="77%"  >
                             </asp:DropDownList>
            
      </div>


     
  </div>
         
       <div class="row" style="position:relative; margin-top:1%; left:1%">
           
           <div class="col-sm-2">
           <label for="txtbasicpay" style="float:right">Basic Pay:</label>
      </div>


           <div class="col-sm-4">
            <input type="text" id="txtbasicpay" class="form-control" runat="server" readonly="readonly" />
            
      </div>

           <div class="col-sm-2">
           <label for="txtannual" style="float:right">Annual BasicPay:</label>
      </div>


      <div class="col-sm-4">
            <input type="text" id="txtannual" class="form-control" runat="server" readonly="readonly" />
            
      </div>

           

       </div>

        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-2">
           <label for="ddlallow" style="float:right">Allowance Name:</label>
      </div>
            <div class="col-sm-4">
            <asp:DropDownList ID="ddlallow" runat="server"  CssClass ="form-control"  Width="77%" >
                             </asp:DropDownList>
            
      </div>

            <div class="col-sm-2">
           <label for="txtpercentage" style="float:right">Percentage:</label>
      </div>
            <div class="col-sm-4">
            <input type="text" id="txtpercentage" class="form-control" runat="server"  />
            
      </div>

        </div>
     
        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-2">
           <label for="txtamount" style="float:right">Amount:</label>
      </div>
            <div class="col-sm-4">
            <input type="text" id="txtamount" class="form-control" onclick="GetAmount()" runat="server" readonly="readonly" />
            
      </div>
        </div>

        


      

      <div class="row" style="position:relative; margin-top:1%; left:1%">
          <div class="col-sm-6">
           
          <button  type="button" id="btnsave" onclick="SaveAllowanceScale()" runat="server" 
              class="btn  btn-primary" style="float:right">Save</button>
            
    

          </div>
       </div>
     
     



   




       <div class ="row" style="position:relative; margin-top:1%; left:5%">
      
                <table id="table"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                               <th>Staff Type</th>
                                                <th>Salary Group</th>
                                               <th>Grade Level</th>
                                                 <th>Step</th>
												 <th>Allowance</th>
                                                <th>Amount</th>
                                                <th>Percentage</th>
                                                <th >#</th>
                                            <th>#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         
          </div>


      
     
   
     
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="allowscaleid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
 

   </div> 

     <script type="text/javascript">

         function GetAmount() {

             var basic = parseFloat(document.getElementById("txtbasicpay").value);
             var Perc = parseFloat(document.getElementById("txtpercentage").value);
            // var highrisk = parseFloat(document.getElementById("txthighrisk").value);

             var amount = parseFloat(((basic * Perc)/ 100));

             document.getElementById("txtamount").value = amount;

            // var annualpay = parseFloat((basicpay * 12));

            // document.getElementById("txtannualbasic").value = annualpay;


         }
     </script>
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
    <script src="Scripts/AllowanceScale.js"></script>
    
   
    
</asp:Content>
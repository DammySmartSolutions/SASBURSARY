<%@ Page Language="C#" Title="Contractor Advance Invoice Registration" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContractorAdvanceInvoiceRegistration.aspx.cs" Inherits="PayrollManager.ContractorAdvanceInvoiceRegistration" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
  <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

         <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="ddlsuppliername" style="float:left" >Supplier Name:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                   <asp:DropDownList ID="ddlsuppliername" runat="server"  Width="77%" CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlsuppliername_SelectedIndexChanged"></asp:DropDownList>
        
                  </div>

         <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="txtinvoicedate" style="float:left" >Invoice Date:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                      <input type="date" class="form-control" runat="server" id="txtinvoicedate" />
                  </div>

                         
                  </div> 
                  

      
        
   

         <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3">
                       <label for="txtpurchaseInvoice" style="float:left" >Purchase Invoice:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                <input type="text" class="form-control" runat="server" id="txtpurchaseInvoice" />
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="txtregistrationdate" style="float:left" > Registered Date:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <input type="date" class="form-control" runat="server" id="txtregistrationdate" />
        
        
                  </div>

        </div>
      

         <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtremarks" style="float:left" >Remarks:</label>
                      
                  </div> 
                  <div class="col-sm-3"  style="float:left; left:-4% ">
                      <textarea  class="form-control" runat="server" id="txtremarks"></textarea>
             
            
        
                  </div>
            <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="ddlaccountingpnt" style="float:left" >Accounting Point:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlaccountingpnt" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
        
        
                  </div>

        </div>


        <br />


         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtinvoiceamt" style="float:left" >Invoice Amount:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                      <input type="text" class="form-control" runat="server" id="txtinvoiceamt" />
                 
             
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="ddlunit" style="float:left" >Unit:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlunit" runat="server"  CssClass ="form-control"  Width="77%"></asp:DropDownList>
        
        
                  </div>

          
                 

        </div>

          

         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="ddlfaculty" style="float:left" >Faculty:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
      <asp:DropDownList ID="ddlfaculty" runat="server" Width="77%"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged" ></asp:DropDownList>
                  </div>

             <%--<div class="col-sm-3" style="float:left; position:relative" >
                     <label for="ddlbanknamepayee" style="float:left" >Bank Name:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlbanknamepayee" runat="server"  CssClass ="form-control" ></asp:DropDownList>
        
        
                  </div>--%>

          
                 

        </div>


         <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="ddlDept" style="float:left" >Dept.:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
         <asp:DropDownList ID="ddlDept" runat="server" Width="77%"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDept_SelectedIndexChanged" ></asp:DropDownList>
        
        
                  </div>

             <%--<div class="col-sm-3" style="float:left; position:relative" >
                     <label for="txtaccountnopayee" style="float:left" >Account No:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <input type="text" class="form-control" runat="server" id="txtaccountnopayee" /> 
        
        
                  </div>--%>

          
                 

        </div>

        
        
        

        
        
          
        


       
        


        
       

   
        <div class="row"  style="position:relative; margin-top:1%; left:1%">
              <div class="col-sm-3" ></div>
              <div class="col-sm-3" >
                   <asp:CheckBox ID="chkboxSendforApproval" runat="server" Text="Send for Coding" CssClass="form-control; floatright" />
              </div>
            <div class="col-sm-3" style="position :relative">
        <asp:Button ID ="btnSave" Text="Save" runat="server"  CssClass="btn  btn-primary"   Width="30%" OnClick="btnSave_Click"  />
            </div>
            <div class="col-sm-3"></div>
        </div>

         

        
         
        <div class="row" style="position:relative; margin-top:1%; left:1%">
          
               <table id="table" class="table  table-hover  table-striped">
                        <thead>
                            <tr>


                                <th>Supplier Name</th>
                                <th>Purchase Invoice</th>
                                <th>Invoice Date</th>
                                <th>Registered Date</th>
                                 <th>Invoice Amount</th>
                                 <th>Remarks</th>
                                <th>Accounting Point</th>
                                 <th>Faculty</th>
                                 <th>Dept</th>
                                 <th>Unit</th>
                                <th>#</th>
                                <%--  <th >#</th>--%>
                            </tr>
                        </thead>
                        <tbody style="width: 100%"></tbody>

                    </table>

      

            
       </div>
            
      
        
         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="ContractorAdvID" />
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
   
    <script src="Scripts/ContractorAdvanceInvoiceRegistration.js"></script>

    
   
    
   
    
</asp:Content>
<%@ Page Language="C#" Title="Invoice Registration" ClientIDMode="Static" EnableEventValidation ="false"  MasterPageFile ="~/Site.Master"  AutoEventWireup="true" CodeBehind="InvoiceRegistration.aspx.cs" Inherits="PayrollManager.InvoiceRegistration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
      <div class="content-wrapper"> 

    <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
    
    
    
    
   
   
    
    
   
       
        
          <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                     <ContentTemplate>
         <div class="row" style="position:relative; margin-top:1%; left:0%">
           
            <div class="col-sm-3">
                         <label for="ddllpo" style="float:right" >L.P.O/RefNo.:</label>
                  </div> 
                  <div class="col-sm-3">
                   <asp:DropDownList ID="ddllpo" runat="server"  CssClass ="form-control" Width="77%" AutoPostBack="true" OnSelectedIndexChanged="ddllpo_SelectedIndexChanged" ></asp:DropDownList>
        
                  </div>


            <div class="col-sm-3">
                       <label for="txtsuppliername" style="float:right" >Supplier Name:</label>
                  </div> 
            <div class="col-sm-3">
         <input type="text" id="txtsuppliername" class="form-control" readonly="readonly"    runat ="server"  />



            </div>


        </div>
        
      

         <div class="row" style="position:relative; margin-top:1%; left:0%">
              
           <div class="col-sm-3">
                 <label for="ddllpo" style="float:left" ></label>
                    
                  </div> 
                  <div class="col-sm-3">
                  <a href="#" runat="server" id="btnSendBack" onserverclick="btnSendBack_ServerClick" style="display:none">Send Back to Originating Unit</a>

        
                  </div>

            

        </div>

         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="txtoriginalamt" style="float:right" >Original Amount:</label>
                  </div> 
                  <div class="col-sm-3">
                   <input type="text" id="txtoriginalamt" class="form-control" placeholder ="0.00" readonly="readonly"    runat ="server"  />
                  </div>

            <div class="col-sm-3" >
                       <label for="txtbalance" style="float:right" >Balance:</label>
                  </div> 
                  <div class="col-sm-3">
                   <input type="text" id="txtbalance" class="form-control"    runat ="server" placeholder ="0.00" readonly="readonly" />
                  </div>

        </div>


        
           
         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3">
                                      <label for="txtpurchaseinvoiceno" style="float:right" >Purchase Invoice No:</label>

                  </div> 
                  <div class="col-sm-3">
                           <input type="text" id="txtpurchaseinvoiceno" class="form-control"    runat ="server"  />

                  </div>

           <div class="col-sm-3">
                                             <label for="txtinvoiceamt1" style="float:right">Invoice Amount:</label>

                  </div> 
                 
                              <div class="col-sm-3">
                  <input type="text" id="txtinvoiceamt1" class="form-control"    runat ="server" placeholder="0.00"  required="required" />

                            </div>
        </div>

                        
        
         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
               <label for="txtinvoicedate" style="float:right">Invoice Date:</label>

                  </div> 
                  <div class="col-sm-3">
                   <input type="date" id="txtinvoicedate" class="form-control"    runat ="server" />

                  </div>

           <div class="col-sm-3">
                                             <label for="txtregistered" style="float:right">Registered Date:</label>

                  </div> 
                   <div class="col-sm-3">
                           <input type="date" id="txtregistered" class="form-control"    runat ="server" />

                  </div>
                    </div>

     
        

         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="txtdescription" style="float:right">Description:</label>
                  </div> 
                  <div class="col-sm-3">
                      <textarea id="txtdescription" class="form-control"    runat ="server" required="required"></textarea>
                  
                  </div>

            <div class="col-sm-3" >
                  </div> 
                  <div class="col-sm-3" >
                     
                  
                  </div>

            <div class="col-sm-3" >
                         
                  </div> 
                 

        </div>

         
        

        

        <div class="row" style="display:none; position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3"  >
                       <label for="txtregistered" style="float:right"></label>
                  </div> 
                  <div class="col-sm-3" >
                  <asp:CheckBox ID="chkprepayment" runat="server" CssClass="form-control" Text="Treat as Pre-Payment" />
        
                  </div>

            <div class="col-sm-3" >
                       <label for="#" style="float:left"></label>
                  </div> 
                  <div class="col-sm-3">
                
        
                  </div>
                 

        </div>


        <div class="row" style="display:none; position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="ddlcontractname" style="float:right" >Contract Name:</label>
                  </div> 
                  <div class="col-sm-3" >
                   <asp:DropDownList ID="ddlcontractname" runat="server"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlcontractname_SelectedIndexChanged" ></asp:DropDownList>
        
                  </div>

            <div class="col-sm-3" >
                      
                  </div> 
                  

        </div>

        <div class="row" style="display:none">
           <div class="col-sm-3"  >
                       <label for="txtcontractsum" style="float:right" >Contract Sum:</label>
                  </div> 
                  <div class="col-sm-3" >
                  <input type="text" id="txtcontractsum" class="form-control"    runat ="server" placeholder ="0.00" readonly="readonly" />
        
        
                  </div>

            <div class="col-sm-6" >
                      
                  </div> 
                  

        </div>

        <div class="row" style="display:none">
           <div class="col-sm-3" style="display:none" >
                       <label for="ddlcontractdeduction" style="float:right" >Contract Deduction:</label>
                  </div> 
                  <div class="col-sm-3" >
                   <asp:DropDownList ID="ddlcontractdeduction" runat="server"  CssClass ="form-control"  AutoPostBack="true" OnSelectedIndexChanged="ddlcontractdeduction_SelectedIndexChanged"></asp:DropDownList>
        
                  </div>

            <div class="col-sm-6">
                      
                  </div> 
                  

        </div>


        <div class="row" style="display:none">
           <div class="col-sm-3" >
                       <label for="txtamtaward" style="float:left" >Amount Award:</label>
                  </div> 
                  <div class="col-sm-3">
                  <input type="text" id="txtamtaward" class="form-control"    runat ="server" placeholder ="0.00" readonly="readonly" />
        
        
                  </div>

            <div class="col-sm-6" >
                      
                  </div> 
                  

        </div>

        <div class="row" style="display:none">
           <div class="col-sm-2" style="float:left; position:relative" >
                       <label for="txtcontractbalance" style="float:left" >Balance:</label>
                  </div> 
                  <div class="col-sm-4" style="float:left; left:-4% ">
                  <input type="text" id="txtcontractbalance" class="form-control"    runat ="server" placeholder ="0.00" readonly="readonly" />
        
        
                  </div>

         <div class="col-sm-2" style="float:left">
                       <label for="txtinvoiceamt2" style="float:left" ></label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                   
                  </div>
                  

        </div>
                           </ContentTemplate>
             
                            </asp:UpdatePanel>

        <div class="row" style="display:none">
           <div class="col-sm-32" >
                       <label for="#" style="float:right" ></label>
                  </div> 
                  <div class="col-sm-4" >
                  
        
        
                  </div>

         <div class="col-sm-3" >
                       <label for="#" style="float:left" ></label>
                  </div> 
                  <div class="col-sm-3"  >
             
                  </div>
                  

        </div>

         <div class="row" style="position:relative; margin-top:1%; left:0%">
               <div class="col-sm-3"></div>
            <div class="col-sm-3" style="position :relative">
                <asp:CheckBox ID="ChkSendforCoding" runat="server" CssClass="floatright" Text="Send for Coding" Checked="true" />

            </div>
            <div class="col-sm-3">
                <asp:Button ID="btnSave" Text="Save" runat="server" OnClick="btnSave_Click" CssClass=" btn btn-primary "   />


            </div>
        </div>
       
            
              
       <div class="row" style="position:relative; margin-top:1%; left:5%">

            <table id="table" class="table  table-hover  table-striped">
               <thead>
                                            <tr>
                        <th>Date</th>
                        <th>Supplier Name</th>
                        <th>LPO</th>
                        <th>Invoice No</th>
                        <th>Amount</th>
                        <th>Remarks</th>
                                        <th>#</th>
                                        </tr>
                </thead>
                <tbody style="width: 100%"></tbody>

            </table>

        </div>
         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="editLPO" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
   </div> 

    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/InvoiceReg.js"></script>
    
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
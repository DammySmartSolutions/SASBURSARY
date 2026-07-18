<%@ Page Language="C#" Title="Contract Registration Details" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContractRegistrationDetails.aspx.cs" Inherits="PayrollManager.ContractRegistrationDetails" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
    <div class="content-wrapper" > 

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

        <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-2">
                       <label for="ddlcontractnames" style="float:left" >Contract Name:</label>
                  </div> 
                  <div class="col-sm-4" style="float:left; left:-4% ">
                   <asp:DropDownList ID="ddlcontractnames" runat="server"  Width="77%" CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlcontractnames_SelectedIndexChanged" ></asp:DropDownList>
        
                  </div>

            <div class="col-sm-2">
                       <label for="ddlsuppliername2" style="float:left" >Supplier Name:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                   <asp:DropDownList ID="ddlsuppliername2" runat="server"   Width="77%" CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlsuppliername2_SelectedIndexChanged"></asp:DropDownList>
        
                  </div>

        </div>
        


        <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-2"  >
                       <label for="ddllpo" style="float:left" >Details:</label>
                  </div> 
                  <div class="col-sm-4" style="float:left; left:-4% ">
                  <textarea id="txtdetails" runat="server" class="form-control" readonly="readonly"></textarea>
        
                  </div>

            <div class="col-sm-2" >
                       <label for="txtsubcontract" style="float:left" >Sub Contract:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                <input type="text" id="txtsubcontract" class="form-control"    runat ="server" />    
                  </div>

        </div>
        

        <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-2" >
                       <label for="txtcode" style="float:left" >Code:</label>
                  </div> 
                  <div class="col-sm-4"   style="float:left; left:-4% ">
               <input type="text" id="txtcode" class="form-control"    runat ="server"  readonly="readonly" />    
        
                  </div>

            <div class="col-sm-2">
                       <label for="txtamtawarded" style="float:left" > Amt Awarded:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                  <input type="text" id="txtamtawarded" class="form-control"    runat ="server"  readonly="readonly" />    
                  </div>

        </div>


        <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-2" >
                       <label for="txtcontractsums" style="float:left" >Contract Sum:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                   <input type="text" id="txtcontractsums" class="form-control"    runat ="server"  readonly="readonly" />
        
                  </div>

            <div class="col-sm-2" >
                       <label for="txtproperty" style="float:left" >Property:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% ">
                  <textarea id="txtproperty" runat="server" class="form-control" ></textarea>
        
                  </div>

          
                 

        </div>

      
        <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-2" >
                       <label for="txtbalanceonP" style="float:left" >Balance on P.:</label>
                  </div> 
                  <div class="col-sm-4"  style="float:left; left:-4% " >
               <input type="text" id="txtbalanceonP" class="form-control"    runat ="server" readonly="readonly"   />    
        
                  </div>

           <div class="col-sm-2" >
                       <label for="txtregdate" style="float:left" >Reg. Date:</label>
                  </div> 
                  <div class="col-sm-4" style="float:left; left:-4% ">
               <input type="date" id="txtregdate" class="form-control"    runat ="server"   />    
        
                  </div>

            

        </div>
                            </ContentTemplate>
             
                            </asp:UpdatePanel>
      
        <div class="row" style="position:relative; margin-top:1%; left:1%">
               <div class="col-sm-4"></div>
            <div class="col-sm-6">
        <asp:Button ID ="btnSave" Text="Save" runat="server" OnClick="btnSave_Click" CssClass="btn btn-primary"   Width="30%"  />
            </div>
            <div class="col-sm-6"></div>
        </div>

      

        <div class="row" style="position:relative; margin-top:1%; left:1%">

            <table id="table" class="table  table-hover  table-striped">
                           <thead>
                               <tr>


                                   <th>Contract Name</th>
                                   <th>Code</th>
                                   <th>Contract Sum</th>
                                   <th>Balance</th>
                                   <th>Supplier Name</th>
                                    <th>Sub Contract</th>
                                   <th>Amt. Awarded</th>
                                    <th>Property</th>
                                    <th>Reg.Date</th>
                                   <th>#</th>
                                    <th>#</th>
                               </tr>
                           </thead>
                           <tbody style="width: 100%"></tbody>

                       </table>

        </div>
       
            
              

         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="ContractRegID" />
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
    <script src="Scripts/ContractReg.js"></script>

   
    
</asp:Content>
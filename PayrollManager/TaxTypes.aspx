<%@ Page Language="C#" Title="Tax Types" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TaxTypes.aspx.cs" Inherits="PayrollManager.TaxTypes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 

     

    
    
    
    
    <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
   
   
    
    
  
       
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3">
                <label for="txttaxtype" style="float:right">Deduction Type:</label>
            </div>

          <div class="col-sm-3">
                <input type="text" class="form-control" runat="server" id="txttaxtype" required="required" />
            </div>
        </div>
         
       
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3">
                <label for="txttaxtype" style="float:right"> Deduction Percent:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" class="form-control" runat="server" id="txttaxpercent" placeholder="%" required="required" />
            </div>
        </div>

     
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-3">

            </div>
            <div class="col-sm-3">
                <asp:Button ID="btnsave" runat="server" CssClass="btn btn-primary " Text="Save" OnClick="btnsave_Click" />
            </div>
        </div>
            

        <div class="row"  style="position:relative; margin-top:1%; left:5%">

           <table id="table" class="table  table-hover  table-striped" style="position: relative; width: 100%">
                           <thead>
                               <tr>


                                   <th>Deduction Type</th>
                                   <th>Deduction Percent</th>
                                  

                                   <th>#</th>
                                    <th>#</th>
                               </tr>
                           </thead>
                           <tbody style="width: 100%"></tbody>

                       </table>
        </div>
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="taxtypeid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
   </div> 
  
     <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/TaxTypes.js"></script>
  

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
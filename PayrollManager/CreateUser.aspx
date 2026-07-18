<%@ Page Title="Create Users" MasterPageFile="~/Site.Master" ClientIDMode="Static" EnableEventValidation="false" Language="C#" AutoEventWireup="true" CodeBehind="CreateUser.aspx.cs" Inherits="PayrollManager.CreateUser" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 

    
     
   <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
        
   
    

  <div class="row" style="position:relative; margin-top:1%; left:5%">
      <div class="col-sm-3" style="position:relative;left:-8%">
           <label for="txtusername" style="float:right" class="control-label">Username:</label>
      </div>
      <div class="col-sm-3" style="position:relative;left:-8.5%">
            <input type="email" id="txtusername" placeholder="email address"  runat="server" class="form-control" />
      </div>

       <div class="col-sm-2">
           <label for="txtfirstname" style="float:right">First Name:</label>
      </div>
    
      
      <div class="col-sm-4">
              <input type="text" id="txtfirstname" runat="server" class="form-control" />
            
      </div>


     
  </div>
         
       <div class="row" style="position:relative; margin-top:1%; left:5%">
           <div class="col-sm-2">
           <label for="txtlastname" style="float:right"> Last Name:</label>
      </div>
      <div class="col-sm-4">
          
              <input type="text" id="txtlastname" runat="server" class="form-control" />
      </div>

           <div class="col-sm-2">
           <label for="txtpassword" style="float:right">Password:</label>
      </div>


      <div class="col-sm-4">
            <input type="password" id="txtpassword" placeholder="*******" class="form-control" runat="server" />
            
      </div>

       </div>

             <div class="row" style="position:relative; margin-top:1%; left:5%">
                 <div class="col-sm-2">
                      <label for="ddluser" style="float:right">User Role:</label>

                 </div>
                 <div class="col-sm-4">
                     <asp:DropDownList ID="ddluser" runat="server" CssClass="form-control"></asp:DropDownList>
                 </div>


                  <div class="col-sm-2">
                      <label for="ddlaccountingpt" style="float:right">Accounting Point:</label>

                 </div>
                 <div class="col-sm-4">
                     <asp:DropDownList ID="ddlaccountingpt" runat="server" CssClass="form-control"></asp:DropDownList>
                 </div>

             </div>


       

      <div class="row" style="position:relative; margin-top:0%; left:8%">
          <div class="col-sm-5">
           
          <button  type="button" id="btnsave" onclick="SaveNewUser()" runat="server" 
              class="btn  btn-primary" style="float:right">Save</button>
            
    

          </div>
       </div>
     
  








       <div class ="row" style="position:relative; margin-top:2%; left:5%" >

      
                <table id="table"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                                <th>User Name</th>
                                               <th>First Name</th>
                                                 <th>Last Name</th>
                                                <th>User Role</th>
                                                 <th>Accounting Point</th>
												 <th>#</th>
                                            <th>#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         
          </div>


      
     
   
     
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="adminid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
 


   </div> 

    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/CreateUser.js"></script>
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

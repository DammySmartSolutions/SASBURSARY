<%@ Page Title="Employee List" ClientIDMode="Static" EnableEventValidation="true" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="EmployeeList.aspx.cs" Inherits="PayrollManager.EmployeeList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

 <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

               <div class="row" style="position:relative; margin-top:1%; left:1%">
      
      <a href="EmployeeTab.aspx" class="btn  btn-primary">Capture Employee</a>
      
  </div>
        
              


        <div class ="row"  style="position:relative; margin-top:1%; left:1%">
      
                <table id="table"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                            <th>StaffID</th>
                                                <th>Staff Code</th>
												  <th>First Name</th>
                                                 <th>Last Name</th>
                                                 <th>Gender</th>
                                                 <th>Phone</th>
                                                 <th>Faculty</th>
                                                 <th>Dept</th>
                                                 <th>StaffType</th>
                                                 <th>StaffStatus</th>
											<th>#</th>
                                           <th >#</th>                                         

                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         
          </div>
       
     
       </div>



    
              


        


       


      
     
   
     
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="facultyid" />

 

    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/Employeelist.js"></script>
   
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


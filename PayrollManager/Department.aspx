<%@ Page Title="Department Setup" Language="C#" AutoEventWireup="true" CodeBehind="Department.aspx.cs" EnableEventValidation="false" Inherits="PayrollManager.Department" ClientIDMode="Static" MasterPageFile="~/Site.Master"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
   
    
    
    
    
   <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
        
   
   
    
    
 
       <div class="row" style="position:relative; margin-top:1%; left:5%">

                 
                  <div class="col-sm-3" >
                       <label for="ddlfaculty" style="float:right" >Faculty/Colleges:</label>
                  </div> 
                  <div class="col-sm-3">
                   <asp:DropDownList ID="ddlfaculty" runat="server"  CssClass ="form-control" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged" AutoPostBack="true"   Width="77%"  ></asp:DropDownList>
        
                  </div>
      
        

                        </div>
 

     

            <div class="row" style="position:relative; margin-top:1%; left:5%">
                  <div class="col-sm-3" >
                       <label for="txtfacultytype" style="float:right" >Faculty Type:</label>
                  </div> 
                  <div class="col-sm-3">
                  <input type="text" runat="server" id="txtfacultytype" class="form-control" readonly="readonly"  />
        
                  </div>
      

                        </div>
              
                     <%--     </ContentTemplate>

                   
                            </asp:UpdatePanel>      --%>                                    
                      
         
             <div class="row" style="position:relative; margin-top:1%; left:5%">
      <div class="col-sm-3" >
           <label for="txtDept" style="float:right">Department:</label>
      </div>
      <div class="col-sm-3">
      <input type ="text" runat="server"  id="txtDept"   class ="form-control "   >
           
      </div>
      </div>

      

            <div class="row" style="position:relative; margin-top:1%; left:5%">
     <div class="col-sm-3"></div>
                <div class="col-sm-3">
           <%--   <button  type="button" id="btnsave" onclick="SaveDept()" runat="server" 
              class="btn btn-default btn-primary " style=" margin: 0 auto" >Save</button>--%>

                <asp:Button ID="btnAdd" CssClass="btn btn-primary floatleft" runat="server" Text="Save" OnClick="btnAdd_Click" />


        </div>
                  </div>

  
                
            
             


        

       
       <div class ="row" style="position:relative; margin-top:1%; left:1%">
        
                <table id="table"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                               
                                              <th>Dept ID</th>
                                               <th>Dept Name</th>
												 <th>Faculty</th>
                                                <th>Faculty Type</th>
											<th>#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>
    
          
                         
                   
   
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Deptid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
   </div> 

    <script src="Scripts/jquery-1.11.3.min.js"></script>
     <script src="Scripts/Dept.js"></script>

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

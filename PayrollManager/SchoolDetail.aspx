<%@ Page Title="Organization Detail" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="SchoolDetail.aspx.cs" Inherits="PayrollManager.SchoolDetail" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
     

     <div class="content-wrapper" > 
    
    
    
    
   <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
   
    
    

        <div class="row">
            <asp:label runat="server" visible="false" id="label1" ></asp:label>
        </div>
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            
            <div class="col-sm-2">
                <label for="myfile"  style="float:right">Select Image:</label>
             </div>
            <div class="col-sm-3">
                 <input type ="file" runat="server"  id="myfile"  name="myfile" >
            </div>

            <div class="col-sm-1">
                <asp:Button ID="btnupload" type="submit" runat="server" Text="Upload" OnClick="btnupload_Click" />
            </div>

              <div class="col-sm-2" style="display: none">
                <asp:Button ID="Button1" type="submit" runat="server" Text="Edit Logo" OnClick="Button1_Click" />
            </div>


            <div class="col-sm-6">
             

                <img alt="logo" runat="server" id="SchoolLogo" width="100" height="100" src="" />
             </div>
        </div>


        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-2">
                <label for="txtname"  style="float:right">Name:</label>
             </div>
            <div class="col-sm-4">
                 <input type ="text" runat="server"  id="txtname"   class ="form-control"   >
            </div>

            <div class="col-sm-2">
                <label for="txtaddress"  style="float:right">Address:</label>
             </div>
            <div class="col-sm-4">
                 <input type ="text" runat="server"  id="txtaddress"   class ="form-control"   >
            </div>

           
        </div>
         
        <div class="row"  style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-2">
                <label for="txtphone"  style="float:right">Phone:</label>
             </div>
            <div class="col-sm-4">
                 <input type="tel"  runat="server"  id="txtphone"   class ="form-control"   >
            </div>

            <div class="col-sm-2">
                <label for="txtemail"  style="float:right">Email:</label>
             </div>
            <div class="col-sm-4">
                 <input type="email"  runat="server"  id="txtemail"   class ="form-control"   >
            </div>

           
        </div>

        <div class="row"  style="position:relative; margin-top:1%; left:5%">
              <div class="col-sm-3" ></div>
                                               
            
            <div class="col-sm-6" style="position:relative">

                <asp:Button ID="btnSave" runat="server" CssClass="form-control; btn  btn-primary; floatright" Text="Save" OnClick="btnSave_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                          
            </div>

        </div>

             

  
        

        


        <div class ="row"  style="position:relative; margin-top:1%; left:5%">
      
                <table id="table"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                             
                                               <th> Name</th>
                                                 <th> Address</th>
												 <th> Phone</th>
                                                <th> Email</th>
											<th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         
          </div>
       
        
     
       </div>

     <asp:HiddenField runat="server" ClientIDMode="Static" ID="schid" />
       <asp:HiddenField runat="server" ClientIDMode="Static" ID="schlogo" />
     <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
 
    <script src="Scripts/SchoolDetail.js"></script>
    <script src="Scripts/jquery-1.11.3.min.js"></script>

    
              


        


       


      
     
   
     
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="facultyid" />



    <script src="Scripts/jquery-1.11.3.min.js"></script>

    <script src="Scripts/faculty.js"></script>
     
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
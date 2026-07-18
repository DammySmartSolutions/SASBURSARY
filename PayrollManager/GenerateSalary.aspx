<%@ Page Title="Generate Salary" ClientIDMode="Static" EnableEventValidation ="true" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="GenerateSalary.aspx.cs" Inherits="PayrollManager.GenerateSalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
     <style>
body {font-family: Arial, Helvetica, sans-serif; overflow:auto }
* {box-sizing: border-box;}

/*/* Button used to open the contact form - fixed at the bottom of the page */
/*.open-button {
  background-color: #555;
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  opacity: 0.8;
  position: fixed;
  bottom: 23px;
  right: 28px;
  width: 280px;
}*/

/* The popup form - hidden by default */
.form-popup {
  display: none;
  position: fixed;
  bottom: 0;
 
  border: 3px solid transparent;
  z-index: 9;
}

/* Add styles to the form container */
.form-container {
  max-width: 300px;
  padding: 10px;
  background-color: white;
 
}

/* Full-width input fields */
/*.form-container input[type=text], .form-container input[type=password] {
  width: 100%;
  padding: 15px;
  margin: 5px 0 22px 0;
  border: none;
  background: #f1f1f1;
}*/

/* When the inputs get focus, do something */
.form-container input[type=text]:focus, .form-container input[type=password]:focus {
  background-color: #ddd;
  outline: none;
}

/* Set a style for the submit/login button */
/*.form-container .btn {
  background-color: #4CAF50;
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  width: 100%;
  margin-bottom:10px;
  opacity: 0.8;
}*/

/* Add a red background color to the cancel button */
.form-container .cancel {
  background-color: red;
}

/* Add some hover effects to buttons */
.form-container .btn:hover, .open-button:hover {
  opacity: 1;
}
</style>

    
    <style type="text/css" >

        #ParentDIV{
            width:50%;
            height :100%;
            font-size:12px;
            font-family:Calibri;

        }
    </style>
    
    
    
   
   
    
    
    <div class="row" style=" height:600px;margin:0px 5em ">

      <div class="row">
          <h1 style ="text-align :center; margin-top :-40px "><%: Page.Title %></h1>
          </div>
   
       

        <div id="tabs" role="tabpanel" style="height:100%">
        <asp:HiddenField runat="server"  ID="tab_index" Value="0"  />
               <ul class="nav nav-tabs responsive" role="tablist" >
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Salary</a> </li>
                   <li><a runat="server" href ="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Allowances</a> </li>
                <li><a runat="server" href ="#tabs-3" aria-controls="tabs-3" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Deduction</a> </li>
                </ul>

                  <div class="tab-content" >
            <div id="tabs-1" role="tabpanel" class="tab-pane">
                <div class="row">
      <div class="col-md-2" >
           <label for="ddlstaffid" style="float:right">Staff ID:</label>
      </div> 
      <div class="col-md-2">
       <asp:DropDownList ID="ddlstaffid" runat="server"  CssClass ="form-control" OnSelectedIndexChanged="ddlstaffid_SelectedIndexChanged" AutoPostBack="true">
                 </asp:DropDownList>
        
      </div>

      <div class="col-md-2" >
           <label for="txtfirstname" style="float:right">First Name:</label>
      </div> 
      <div class="col-md-2">
       <input type="text" class="form-control" id="txtfirstname" runat="server" />
           </div>

            <div class="col-md-2" >
           <label for="txtlastname" style="float:right">Last Name:</label>
      </div> 
            <div class="col-md-2">
       <input type="text" class="form-control" id="txtlastname" runat="server" />
           </div>



            </div>

                

                <div class="row">
                    <div class="col-md-6">
                    <asp:Button ID="btnSaveSalary" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Save Salary"  OnClick="btnSaveSalary_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                                    </div>
                    </div>

                
                <div class ="row">
        
                <table id="table3"  class="table  table-hover  table-striped" >
                                     <thead>
                                            <tr>
                                               
                                             
                                               <th>Staff ID</th>
												 <th>First Name</th>
                                                <th>Last Name</th>
                                                <th>Gender</th>
                                                <th> Phone Number</th>
                                                <th>Staff Status</th>
                                                <th >#</th>
                                          <%--  <th >#</th>--%>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>


            </div>



            <div id="tabs-2"  role="tabpanel" class="tab-pane">

                <div class="row">
                    <div class="col-md-2">
                    <label for="txtallowstaffid" style="float:right">Staff ID:</label>
                      </div> 

                 <div class="col-md-4">
                 <input type="text" runat="server" id="txtallowstaffid" readonly="readonly" class="form-control" />
                   </div>

                    <div class="col-md-2">
                    <label for="ddlallowance" style="float:right">Allowance:</label>
                      </div> 

                 <div class="col-md-4">
               <asp:DropDownList ID="ddlallowance" runat="server" CssClass="form-control" ></asp:DropDownList>
                   </div>

                    </div>



                <div class="row">
                    <div class="col-md-2">
                    <label for="txtallowamount" style="float:right">Amount:</label>
                      </div> 

                 
                                          
     <%-- <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />--%>
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editlocalgovt" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editdept" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editunit" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editstafftypeclass" />
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffacadbackid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffbankid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffnextid" />

   </div> 
    <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/EmployeeTab.js"></script>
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
      //  this one is working
        //$(function () {
        // $("#tabs").tabs();
        //   $("#MyAccordion").accordion();

        //});

        $(document).ready(function () {
            $("#tabs").tabs();
            $('#tabs').bind('tabselect', function (event, ui) {
                var selectedTab = ui.index;
                $("#<%=tab_index.ClientID%>").val(selectedTab);
            })
            

        })



        //$(function () {

        //    var tabName = $("[id*=TabName]").val() != "" ? $("[id*=TabName]").val() : "personal";
        //    $('#Tabs a[href="#' + tabName + '"]').tab('show');
        //    $(".tabs").click(function () {
        //        $("[id*=TabName]").val($(this).attr("href").replace("#", ""));
        //    });
        //})




      


      

      

     
    </script>
    
</asp:Content>
<%@ Page Language="C#" Title="Capture Salary" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CaptureSalary.aspx.cs" Inherits="PayrollManager.CaptureSalary" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <div class="content-wrapper"> 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


       

                 
   
      

        <div id="tabs" role="tabpanel" style="height:100%">
        <asp:HiddenField runat="server"  ID="tab_index" Value="0"  />

               <ul class="nav nav-tabs responsive" role="tablist" >
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Allowance Form</a> </li>
                   <li><a runat="server" href ="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Deduction Form</a> </li>
                   <li><a runat="server" href ="#tabs-3" aria-controls="tabs-3" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Other Deduction Form</a> </li>

            </ul>
                  <div class="tab-content" >
           
                      
                       <div id="tabs-1" role="tabpanel" class="tab-pane">
                
                <div class="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtstaffcode" style="float:right">Staff Code:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtstaffcode" class="form-control" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="ddlallowname" style="float:right">Allowance:</label>
                    </div>

                    <div class="col-sm-4">
                          <asp:DropDownList ID="ddlallowname" runat="server"   CssClass="form-control" Width="77%" >
                    </asp:DropDownList>
                         
                    </div>


                </div>

                <div class="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtamount" style="float:right">Amount:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtamount" class="form-control" />
                         
                    </div>

                </div>


                <div class="row" style="position:relative; margin-top:1%; left:5%">
                     <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnAllowance" runat="server" CssClass=" btn  btn-primary" Text="Add Allowance"  OnClick="btnAllowance_Click"  />
                                   
                         </div>
                    </div>

                
                <div class ="row" style="position:relative; margin-top:1%; left:1%">
        
                <table id="tblAllow"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                             
                                               <th>Staff ID</th>
                                                 <th>Staff Code</th>
												 <th>Allowances</th>
                                                <th>Amount</th>
                                                 <th>#</th>
                                            <th>#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>


            </div>



            <div id="tabs-2"  role="tabpanel" class="tab-pane">
                
                  <div class ="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtdeductstaffcode" style="float:right">Staff Code:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtdeductstaffcode" class="form-control" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="ddldeduct" style="float:right">Deduction:</label>
                    </div>

                    <div class="col-sm-4">
                          <asp:DropDownList ID="ddldeduct" runat="server"   CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddldeduct_SelectedIndexChanged">
                    </asp:DropDownList>
                         
                    </div>


                </div>

                  <div class ="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtdeductamt" style="float:right">Amount:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtdeductamt" class="form-control" />
                         
                    </div>

                </div>


                <div class="row" style="position:relative; margin-top:1%; left:5%">
                     <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnDeduction" runat="server" CssClass="btn  btn-primary" Text="Add Deduction"  OnClick="btnDeduction_Click" />
                                   
                         </div>
                    </div>

                
                <div class ="row" style="position:relative; margin-top:1%; left:1%">
        
                    <table id="tblDeduct" class="table  table-hover  table-striped">
                        <thead>
                            <tr>


                                <th>Staff ID</th>
                                <th>Staff Code</th>
                                <th>Deductions</th>
                                <th>Amount</th>
                                <th>#</th>
                                  <th >#</th>
                            </tr>
                        </thead>
                        <tbody style="width: 100%"></tbody>

                    </table>
         

     </div>


            </div>


            
                      <div id="tabs-3"  role="tabpanel" class="tab-pane">
                
                  <div class ="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtotherdeductstaffcode" style="float:right">Staff Code:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtotherdeductstaffcode" class="form-control" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="ddlotherdeduct" style="float:right">Deduction:</label>
                    </div>

                    <div class="col-sm-4">
                          <asp:DropDownList ID="ddlotherdeduct" runat="server"   CssClass="form-control" >
                    </asp:DropDownList>
                         
                    </div>


                </div>

                  <div class ="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-2">
                          <label for="txtotherdeductamt" style="float:right">Amount:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtotherdeductamt" class="form-control" />
                         
                    </div>

                </div>


                 <div class="row" style="position:relative; margin-top:1%; left:5%">
                     <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="BtnOtherDeduct" runat="server" CssClass="btn  btn-primary" Text="Add Other Deduction"  OnClick="BtnOtherDeduct_Click"  />
                                   
                         </div>
                    </div>

                
                <div class ="row" style="position:relative; margin-top:1%; left:1%">
        
                    <table id="tblOtherDeduct" class="table  table-hover  table-striped">
                        <thead>
                            <tr>


                                <th>Staff ID</th>
                                <th>Staff Code</th>
                                <th>Deductions</th>
                                <th>Amount</th>
                                <th>#</th>
                                  <th >#</th>
                            </tr>
                        </thead>
                        <tbody style="width: 100%"></tbody>

                    </table>
         

     </div>


            </div>

                      
                      
            


                      </div>
            </div> 















  
                                          
    
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="allowanceid" />
         
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="deductionid" />
                  <asp:HiddenField runat="server" ClientIDMode="Static" ID="OtherDeductID" />

          <asp:HiddenField runat="server" ClientIDMode="Static" ID="Bursaryid" />
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
        <asp:HiddenField ID="selected_tab" runat="server" />
           

   </div> 
      <link href="js/jquery-ui.css" rel="stylesheet" />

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
    <script src="Scripts/jquery-1.11.3.js"></script>
   
    <script src="js/jquery-ui.js"></script>   
     <script src="Scripts/CaptureSalaryJS.js"></script>
    <script type="text/javascript">
        //this one is working
        var value = document.getElementById("selected_tab").value;
       
        $(function () {
            $("#tabs").tabs({
             
                active: value

            });
          

        });
        //var $activeTab = $('.tab-content .tab-pane.active');
        //var activeId = $activeTab.attr('id');
        //$(document).ready(function () {
        //    $("#tabs").tabs({
            
             
        //    }
                
                
        //        );
        //});
            

      

     
    </script>
   
</asp:Content>
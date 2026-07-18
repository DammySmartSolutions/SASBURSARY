<%@ Page Language="C#" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" Title="Pension and Tax Relief Setup" AutoEventWireup="true" CodeBehind="Pension_and_TaxRelief.aspx.cs" Inherits="PayrollManager.Pension_and_TaxRelief" %>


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
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Pension Form</a> </li>
                   <li><a runat="server" href ="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Tax Relief Setup Form</a> </li>
               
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
                          <label for="ddlsalarygrp" style="float:right">Salary Group:</label>
                    </div>

                    <div class="col-sm-4">
                          <asp:DropDownList ID="ddlsalarygrp" runat="server"   CssClass="form-control"  OnSelectedIndexChanged="ddlsalarygrp_SelectedIndexChanged">
                    </asp:DropDownList>
                         
                    </div>


                </div>

                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                               <div class="col-sm-2">
                                   <label for="ddlstafftype" style="float: right">Staff Type:</label>
                               </div>

                               <div class="col-sm-4">
                                   <asp:DropDownList ID="ddlstafftype" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlstafftype_SelectedIndexChanged">
                                   </asp:DropDownList>
                               </div>


                               <div class="col-sm-2">
                                   <label for="ddlgrade" style="float: right">Grade Level:</label>
                               </div>

                               <div class="col-sm-4">
                                   <asp:DropDownList ID="ddlgrade" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlgrade_SelectedIndexChanged">
                                   </asp:DropDownList>
                               </div>

                           </div>




                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                               <div class="col-sm-2">
                                   <label for="ddlstep" style="float: right">Step:</label>
                               </div>

                               <div class="col-sm-4">
                                   <asp:DropDownList ID="ddlstep" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlstep_SelectedIndexChanged">
                                   </asp:DropDownList>
                               </div>


                               <div class="col-sm-2">
                                   <label for="txtemployeepension" style="float: right">Employee Pension:</label>
                               </div>

                               <div class="col-sm-4">
                                        <input type="text" runat="server" id="txtemployeepension" class="form-control" readonly ="readonly" />
                               </div>

                           </div>



                             <div class="row" style="position:relative; margin-top:1%; left:1%">
                               <div class="col-sm-2">
                                   <label for="txtemployerpercent" style="float: right">Employer Percent:</label>
                               </div>

                               <div class="col-sm-4">
                                    <input type="text" runat="server" id="txtemployerpercent" class="form-control" placeholder="%" />
                               </div>


                               

                           </div>


                           

              
                <div class="row" style="position:relative; margin-top:1%; left:5%">
                     <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnPension" runat="server" CssClass=" btn  btn-primary" Text="Calculate Pension"  OnClick="btnPension_Click"  />
                                   
                         </div>
                    </div>

                
                <div class ="row"  style="position:relative; margin-top:1%; left:1%">
        
                <table id="tblPensionAmt"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                               
                                             <th>Staff Code</th>
                                               <th>Staff ID</th>
                                                 <th>Salary Group</th>
												 <th>Staff Type</th>
                                                <th>Grade Level</th>
                                                 <th>Step</th>
                                                <th>Employer Percentage</th>
                                                 <th>Monthly Pension</th>
                                                 <th>Annual Pension</th>
                                                  <th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>


            </div>



            <div id="tabs-2"  role="tabpanel" class="tab-pane" >
                  <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="ddlpensionoption" style="float:right">PENSION</label>
                    </div>

                    <div class="col-sm-4">
                <asp:DropDownList ID="ddlpensionoption" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlpensionoption_SelectedIndexChanged">
                                   </asp:DropDownList>
                    </div>

                    

                    </div>
                
                  <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="ddlnhf" style="float:right">NHF</label>
                    </div>

                    <div class="col-sm-4">
                <asp:DropDownList ID="ddlnhf" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlnhf_SelectedIndexChanged">
                                   </asp:DropDownList>
                    </div>

                       <div class="col-sm-4">
                          <label for="ddlnhf" style="float:left">[National Housing Fund]</label>
                    </div>

                    </div>
                

                  <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="ddlnhis" style="float:right">NHIS</label>
                    </div>

                    <div class="col-sm-4">
                <asp:DropDownList ID="ddlnhis" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlnhis_SelectedIndexChanged">
                                   </asp:DropDownList>
                    </div>

                      <div class="col-sm-4">
                          <label for="ddlnhis" style="float:left">[National Health Insurance Scheme]</label>
                    </div>

                    </div>


                  <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="ddlnsitf" style="float:right">NSITF</label>
                    </div>

                    <div class="col-sm-4">
                <asp:DropDownList ID="ddlnsitf" runat="server" CssClass="form-control"  OnSelectedIndexChanged="ddlnsitf_SelectedIndexChanged">
                                   </asp:DropDownList>
                    </div>

                      <div class="col-sm-4">
                          <label for="ddlnsitf" style="float:left">[Nigeria Social Insurance Trust Fund]</label>
                    </div>


                    </div>
                
               
                <div class="row" style="position:relative; margin-top:1%; left:5%">
                     <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                        <asp:Button ID="btnSave" runat="server" CssClass=" btn btn-primary" Text="Save_Tax_Relief_Items" OnClick="btnSave_Click" />
                             </div>

                    

                    

                    </div>


                <div class ="row" style="position:relative; margin-top:2%; left:5%">
        
                <table id="tbltaxitem"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                             
                                               <th>PENSION</th>
                                                  <th>NHF</th>
												<th>NHIS</th>
                                                <th>NSITF</th>
											<th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>


            


                      
                      
            


                      </div>
            </div> 















  
                                          
    
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="pensionformid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="taxformid" />
        
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="Bursaryid" />
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
            <asp:HiddenField ID="selected_tab" runat="server" />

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



      
    <script src="Scripts/PensionTaxRelief.js"></script>
   <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/jquery-1.11.3.js"></script>
   
    <script src="js/jquery-ui.js"></script>   
    
    <script type="text/javascript">
        //this one is working
        var value = document.getElementById("selected_tab").value;
       
        $(function () {
            $("#tabs").tabs({
             
                active: value

            });
          

        });
      
      

      

     
    </script>
    
</asp:Content>
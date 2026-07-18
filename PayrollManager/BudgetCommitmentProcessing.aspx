<%@ Page Language="C#" Title="Budget Commitment Processing" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BudgetCommitmentProcessing.aspx.cs" Inherits="PayrollManager.BudgetCommitmentProcessing" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

   
     <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


        <div id="tabs" role="tabpanel" style="height: 100%">
            <asp:HiddenField runat="server" ID="tab_index" Value="0" />
            <ul class="nav nav-tabs responsive" role="tablist">
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Voucher Entry</a> </li>
                <li><a runat="server" href="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Commitment Details </a> </li>

            </ul>
            <div class="tab-content">

                  
      

                <div id="tabs-1" role="tabpanel" class="tab-pane">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />

                      <asp:UpdatePanel runat="server" id="UpdatePanel" updatemode="Conditional">
       
            <ContentTemplate>
                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlrefno" style="float: right">Ref No.:</label>
                        </div>

                        <div class="col-sm-3">
                           <asp:DropDownList ID="ddlrefno" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlrefno_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3">
                            <label for="txtdescription" style="float: right">Description:</label>
                        </div>

                        <div class="col-sm-3">
                             <textarea id="txtdescription" runat="server" class="form-control" readonly="readonly"></textarea>
                            
                        </div>


                    </div>
            

                  
                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtbenefiary" style="float: right">Beneficiary:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtbenefiary" class="form-control" readonly="readonly" />
                            
                        </div>

                        <div class="col-sm-3">
                            <label for="txtestimate" style="float: right">Estimate:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtestimate" class="form-control" placeholder="0.00" readonly="readonly" />

                        </div>


                    </div>
                  
                   
                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlfaculty" style="float: right">Faculty:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlfaculty" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged" AutoPostBack="true" Enabled="false" Width="77%">
                            </asp:DropDownList>


                        </div>

                        <div class="col-sm-3">
                            <label for="ddldept" style="float: right">Dept:</label>

                        </div>

                        <div class="col-sm-3">

                            <asp:DropDownList ID="ddldept" runat="server" CssClass="form-control" Enabled="false" Width="77%">
                            </asp:DropDownList>
                        </div>


                    </div>


                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtdate" style="float: right">Date:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="date" runat="server" id="txtdate" class="form-control" />


                        </div>

                        <div class="col-sm-3">
                            <label for="txtremark" style="float: right">Remark:</label>

                        </div>

                        <div class="col-sm-3">
                         <textarea runat="server" id="txtremark" class="form-control"></textarea>
                         </div>


                    </div>

                    
               
                </ContentTemplate>
        </asp:UpdatePanel>
                     <div class="row" style="position:relative; margin-top:1%; left:5%">
                          <div class="col-sm-3"></div>
                        <div class="col-sm-3">
                            <asp:CheckBox runat="server" ID="chkreject" Text="Reject" OnCheckedChanged="chkreject_CheckedChanged" CssClass="floatright" />
                        </div>

                        <div class="col-sm-3">
                          <button type="button" class=" btn btn-link"  runat="server" id="btnreject" onserverclick="btnreject_ServerClick">Reject Back</button>
                        </div>

                        <div class="col-sm-3">
                        
                        </div>

                        <div class="col-sm-3">
                      
                         </div>


                    </div>

                    <%--<div class="row">
                        <div class="col-sm-6">
                            <asp:Button ID="btnAdditems" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Add Items" OnClick="btnAdditems_Click" BackColor="CornflowerBlue" Font-Bold="True" ForeColor="White" />

                        </div>
                    </div>--%>


                    <%--<div class="row">

                        <table id="table" class="table  table-hover  table-striped">
                            <thead>
                                <tr>

                                    <th>Items</th>
                                    <th>Description</th>
                                    <th>Quantity</th>
                                    <th>Rate</th>
                                    <th>Amount</th>
                                    <th>#</th>
                                    <th>#</th>
                                </tr>
                            </thead>
                            <tbody style="width: 100%"></tbody>

                        </table>


                    </div>--%>


                </div>

                 

                <div id="tabs-2" role="tabpanel" class="tab-pane">

           

                      <asp:UpdatePanel runat="server" id="UpdatePanel1" updatemode="Conditional">
       
            <ContentTemplate>

                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlaccount" style="float: right">Account:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlaccount" runat="server" CssClass="form-control" AutoPostBack="false" OnSelectedIndexChanged="ddlaccount_SelectedIndexChanged" Width="77%">
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-3">
                            <label for="txtcommdescription" style="float: right">Description:</label>
                        </div>

                        <div class="col-sm-3">
                            <textarea id="txtcommdescription" runat="server" class="form-control"></textarea>


                        </div>


                    </div>

                    <br />
                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtamtcharge" style="float: right">Amt to Charge:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtamtcharge" class="form-control" placeholder="0.00" />

                        </div>

                        <div class="col-sm-3">
                            <label for="ddlcharging" style="float: right">Charging:</label>
                        </div>

                        <div class="col-sm-3">
                               <asp:DropDownList ID="ddlcharging" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>


                    </div>


                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlfacultycommit" style="float: right">Faculty:</label>
                        </div>

                        <div class="col-sm-3">
                           <asp:DropDownList ID="ddlfacultycommit" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfacultycommit_SelectedIndexChanged" Width="77%">
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-3">
                              <label for="ddlDeptcommit" style="float: right">Dept:</label>
                        </div>

                        <div class="col-sm-3">
                             <asp:DropDownList ID="ddlDeptcommit" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>
                        </div>


                    </div>


                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtaccountname" style="float: right">Account Name:</label>
                        </div>

                        <div class="col-sm-3">
                          
                           <asp:DropDownList ID="ddlaccountname" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>  
                            

                        </div>

                        <div class="col-sm-3">
                        </div>

                        <div class="col-sm-3">

                        </div>


                    </div>

                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                           
                        </div>

                        <div class="col-sm-3">
                       

                        </div>

                        

                       


                    </div>

                   
                </ContentTemplate>
        </asp:UpdatePanel>
                   
                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                         <div class="col-sm-3"></div>
                        <div class="col-sm-3">
                            <asp:CheckBox ID="chkbox" runat="server" CssClass="form-control; floatright" Text="Send for Approval"  Checked="true" />
                        </div>


                        <div class="col-sm-3">
                            <asp:Button ID="btnSave" runat="server" CssClass=" btn  btn-primary" Text="Save" OnClick="btnSave_Click"  />
                        </div>





                    </div>


                     <div class="row" style="position:relative; margin-top:1%; left:10%">

                        <table id="table" class="table  table-hover  table-striped">
                            <thead>
                                <tr>
                                     <th>Date</th>
                                      <th>Ref.No</th>
                                    <th>Description</th>
                                    <th>Faculty</th>
                                    <th>Dept</th>
                                    <th>Estimated Amount</th>
                                     <th>#</th>
                                    <th>#</th>
                                </tr>
                            </thead>
                            <tbody style="width: 100%"></tbody>

                        </table>


                    </div>

                </div>




                
                     





            </div>
        </div>



















        <asp:HiddenField runat="server" ClientIDMode="Static" ID="BCPID" />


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


  
    <script src="Scripts/BudgetCommitmentProcessing.js"></script>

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
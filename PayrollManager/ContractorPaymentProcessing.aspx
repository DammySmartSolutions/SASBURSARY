<%@ Page Language="C#" Title="Contractor Payment Processing" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContractorPaymentProcessing.aspx.cs" Inherits="PayrollManager.ContractorPaymentProcessing" %>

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
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Add Items</a> </li>
                <li><a runat="server" href="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Contractor Pay Processing </a> </li>

            </ul>
            <div class="tab-content">


                <div id="tabs-1" role="tabpanel" class="tab-pane" style="position:relative; margin-top:1%; left:5%">

                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtcppno" style="float: right">CPP No:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtcppno" class="form-control" readonly="readonly" />

                        </div>

                        <div class="col-sm-3">
                            <label for="txtitem" style="float: right">Item Request:</label>
                        </div>

                        <div class="col-sm-3">
                             <textarea id="txtitem" runat="server" class="form-control"></textarea>
                            
                        </div>


                    </div>
               

                  
                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtdescription" style="float: right">Description:</label>
                        </div>

                        <div class="col-sm-3">
                         <textarea id="txtdescription" runat="server" class="form-control"></textarea>
                            
                        </div>

                        <div class="col-sm-3">
                            <label for="txtrate" style="float: right">Rate:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtrate" class="form-control" />

                        </div>


                    </div>
              
                   
                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtquantity" style="float: right">Quantity:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtquantity" class="form-control" />



                        </div>

                        <div class="col-sm-3">
                            <label for="txtamount" style="float: right">Amount:</label>

                        </div>

                        <div class="col-sm-3">

                            <input type="text" runat="server" id="txtamount" class="form-control"  onclick="GetValue()" readonly="readonly" />
                        </div>


                    </div>


                    

                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                              <div class="col-sm-3"></div>
                               <div class="col-sm-3"></div>
                        <div class="col-sm-3">
                            <asp:Button ID="btnAdditems" runat="server" CssClass="btn btn-primary" Text="Add Items" OnClick="btnAdditems_Click"  />

                        </div>
                    </div>


                          <div class="row" style="position:relative; margin-top:1%; left:10%">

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


                    </div>


                </div>



                <div id="tabs-2" role="tabpanel" class="tab-pane">

                               
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <asp:UpdatePanel runat="server" id="UpdatePanel" updatemode="Conditional">
       
            <ContentTemplate>

                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtcppno2" style="float: right">CPP No:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtcppno2" class="form-control" readonly="readonly" />

                        </div>

                        <div class="col-sm-3">
                            <label for="ddlrequisition" style="float: right">Requisition:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlrequisition" runat="server" CssClass="form-control">
                            </asp:DropDownList>

                        </div>


                    </div>


                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlstaffapplying" style="float: right">Staff Applying:</label>
                        </div>

                        <div class="col-sm-3">
                        <asp:DropDownList ID="ddlstaffapplying" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-3">
                            <label for="ddlbudget" style="float: right">Budget:</label>
                        </div>

                        <div class="col-sm-3">
                               <asp:DropDownList ID="ddlbudget" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>


                    </div>


                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlfaculty" style="float: right">Faculty:</label>
                        </div>

                        <div class="col-sm-3">
                           <asp:DropDownList ID="ddlfaculty" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged" Width="77%">
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-3">
                              <label for="ddlDept" style="float: right">Dept:</label>
                        </div>

                        <div class="col-sm-3">
                             <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-control" Width="77%">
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
                              <label for="ddldebitedacct" style="float: right">Debited Account:</label>
                        </div>

                        <div class="col-sm-3">
                             <asp:DropDownList ID="ddldebitedacct" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>


                    </div>

                          <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlsuppliername" style="float: right">Supplier Name:</label>
                        </div>

                        <div class="col-sm-3">
                          <asp:DropDownList ID="ddlsuppliername" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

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


                          <div class="row" style="position:relative; margin-top:1%; left:0%">

                        <table id="tblBank" class="table  table-hover  table-striped">
                            <thead>
                                <tr>
                                     <th>Date</th>
                                      <th>CPP No</th>
                                    <th>Requistion</th>
                                    <th>Staff Applying</th>
                                    <th>Budget</th>
                                    <th>Faculty</th>
                                    <th>Dept</th>
                                     <th>Debited Account</th>
                                     <th>Supplier</th>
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



















        <asp:HiddenField runat="server" ClientIDMode="Static" ID="ItemID" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="LPOID" />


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


    <script src="Scripts/ContractorPaymentProcessing.js"></script>
  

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
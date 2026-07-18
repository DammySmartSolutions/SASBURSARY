<%@ Page Language="C#"  Title="Local Purchase Order" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LocalPurchaseOrder.aspx.cs" Inherits="PayrollManager.LocalPurchaseOrder" %>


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
                <li><a runat="server" href="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary" role="tab" data-toggle="tab">LPO</a> </li>

            </ul>
            <div class="tab-content">


                <div id="tabs-1" role="tabpanel" class="tab-pane">

                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtlponum" style="float: right">LPO Number:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtlponum" class="form-control" readonly="readonly" />

                        </div>

                        <div class="col-sm-3">
                            <label for="txtitem" style="float: right">Item:</label>
                        </div>

                        <div class="col-sm-3">
                       
                              <input type="text" runat="server" id="txtitem" class="form-control" />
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
                            <label for="txtunit" style="float: right">Unit Price:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtunit" class="form-control" />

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

                            <input type="text" runat="server" id="txtamount" class="form-control"  onclick="GetValue()" />
                        </div>


                    </div>


                    

                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                          <div class="col-sm-6"></div>
                        <div class="col-sm-6">
                            <asp:Button ID="btnAdditems" runat="server" CssClass=" btn  btn-primary" Text="Add Items" OnClick="btnAdditems_Click"  />

                        </div>
                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:5%">

                        <table id="table" class="table  table-hover  table-striped">
                            <thead>
                                <tr>

                                    <th>Items</th>
                                    <th>Description</th>
                                    <th>Quantity</th>
                                    <th>Unit Price</th>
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

                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtlponotab2" style="float: right">LPO Number:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtlponotab2" class="form-control" readonly="readonly" />

                        </div>

                        <div class="col-sm-3">
                            <label for="ddlvendor" style="float: right">Vendor Name:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlvendor" runat="server" CssClass="form-control" Width="77%">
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
                            <label for="txtaccountno" style="float: right">Delivery Date:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="date" runat="server" id="txtdeliverydate" class="form-control" />

                        </div>


                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txttermpayment" style="float: right">Payment Terms:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txttermpayment" class="form-control" />

                        </div>

                        <div class="col-sm-3">
                              <label for="ddlpaymentmode" style="float: right">Payment Mode:</label>
                        </div>

                        <div class="col-sm-3">
                             <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlpaymentmode_SelectedIndexChanged" Width="77%">
                            </asp:DropDownList>
                        </div>


                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddltax" style="float: right">Tax:</label>
                        </div>

                        <div class="col-sm-3">
                          <asp:DropDownList ID="ddltax" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-3">
                              <label for="txtdiscount" style="float: right">Discount:</label>
                        </div>

                        <div class="col-sm-3">
                              <input type="text" runat="server" id="txtdiscount" class="form-control" />

                        </div>


                    </div>

                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtcomment" style="float: right">Comment:</label>
                        </div>

                        <div class="col-sm-3">
                          <textarea id="txtcomment" runat="server" class="form-control"></textarea>
                          

                        </div>

                        <div class="col-sm-3">
                              <label for="txtapprovedby" style="float: right">Approved By:</label>
                        </div>

                        <div class="col-sm-3">
                              <input type="text" runat="server" id="txtapprovedby" class="form-control" readonly />

                        </div>


                    </div>

                    <br />
                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                         <div class="col-sm-6"></div>
                        <div class="col-sm-6">
                            <asp:Button ID="btnSaveLPO" runat="server" CssClass="btn btn-primary" Text="Save LPO" OnClick="btnSaveLPO_Click"  />
                        </div>





                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:5%">

                        <table id="tblBank" class="table  table-hover  table-striped">
                            <thead>
                                <tr>

                                    <th>LPO number</th>
                                    <th>Vendor Name</th>
                                    <th>Date</th>
                                    <th>Delivery Date</th>
                                    <th>Payment Method</th>
                                     <th>ApprovedBy</th>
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





    <script src="Scripts/LPOScript.js"></script>
  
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
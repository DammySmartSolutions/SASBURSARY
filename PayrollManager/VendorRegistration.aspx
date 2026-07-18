<%@ Page Language="C#" Title="Vendor Registration" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"   AutoEventWireup="true" CodeBehind="VendorRegistration.aspx.cs" Inherits="PayrollManager.VendorRegistration" %>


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
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Vendor Register</a> </li>
                <li><a runat="server" href="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Vendor Bank</a> </li>

            </ul>
            <div class="tab-content">


                <div id="tabs-1" role="tabpanel" class="tab-pane">

                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtvendorcode" style="float: right">Vendor Code:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtvendorcode" class="form-control" />

                        </div>

                        <div class="col-sm-3">
                            <label for="txtcompanyname" style="float: right">Company Name:</label>
                        </div>

                        <div class="col-sm-3">
                            <textarea id="txtcompanyname" runat="server" class="form-control"></textarea>

                        </div>


                    </div>

            
                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtaddress" style="float: right">Address:</label>
                        </div>

                        <div class="col-sm-3">
                            <textarea id="txtaddress" runat="server" class="form-control"></textarea>



                        </div>

                        <div class="col-sm-3">
                            <label for="txtphone" style="float: right">Phone No.:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtphone" class="form-control" />

                        </div>


                    </div>

                 
                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtemail" style="float: right">Email:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtemail" class="form-control" />



                        </div>

                        <div class="col-sm-3">
                        </div>

                        <div class="col-sm-3">
                        </div>


                    </div>












                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-6"></div>
                        <div class="col-sm-6">
                            <asp:Button ID="btnVendorRegister" runat="server" CssClass=" btn btn-primary" Text="Save" OnClick="btnVendorRegister_Click"  />

                        </div>
                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:3%">

                        <table id="table" class="table  table-hover  table-striped">
                            <thead>
                                <tr>

                                    <th>Vendor Code</th>
                                    <th>Company Name</th>
                                    <th>Address</th>
                                    <th>Phone Number</th>
                                    <th>Email</th>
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
                            <label for="txtbankvendorcode" style="float: right">Vendor Code:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtbankvendorcode" class="form-control" readonly="readonly" />

                        </div>

                        <div class="col-sm-3">
                            <label for="ddlbankname" style="float: right">Bank Name:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlbankname" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>

                        </div>


                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtaccountname" style="float: right">Account Name:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtaccountname" class="form-control" />

                        </div>

                        <div class="col-sm-3">
                            <label for="txtaccountno" style="float: right">Account Number:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtaccountno" class="form-control" />

                        </div>


                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="txtsortcode" style="float: right">Sort Code:</label>
                        </div>

                        <div class="col-sm-3">
                            <input type="text" runat="server" id="txtsortcode" class="form-control" />

                        </div>

                        <div class="col-sm-3">
                        </div>

                        <div class="col-sm-3">
                        </div>


                    </div>







                    <div class="row" style="position:relative; margin-top:1%; left:0%">
                         <div class="col-sm-6"></div>
                        <div class="col-sm-6">
                            <asp:Button ID="btnSaveBank" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSaveBank_Click"  />
                        </div>





                    </div>


                    <div class="row" style="position:relative; margin-top:1%; left:10%">

                        <table id="tblBank" class="table  table-hover  table-striped">
                            <thead>
                                <tr>

                                    <th>Vendor Code</th>
                                    <th>Bank Name</th>
                                    <th>Account Name</th>
                                    <th>Account Number</th>
                                    <th>Sort Code</th>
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



















        <asp:HiddenField runat="server" ClientIDMode="Static" ID="VendorID" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="BankID" />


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

    <script src="Scripts/Vendor.js"></script>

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
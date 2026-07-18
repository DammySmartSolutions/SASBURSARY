<%@ Page Language="C#" Title="Contractor Payment Approval" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContractorPaymentApproval.aspx.cs" Inherits="PayrollManager.ContractorPaymentApproval" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

   
   <div class="content-wrapper"> 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />




         <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <asp:UpdatePanel runat="server" id="UpdatePanel" updatemode="Conditional">
       
            <ContentTemplate>

       <div class="row" style="position:relative; margin-top:1%; left:0%">
             
            <div class="col-sm-3">

                <asp:CheckBox runat="server" ID="Chkcheckall" Text="Check All" CssClass="floatleft" AutoPostBack="true" OnCheckedChanged="Chkcheckall_CheckedChanged" />

            </div>


            <div class="col-sm-3">
                <asp:RadioButton runat="server" ID="rdnApprove" Text="Approve" CssClass="floatleft"  GroupName="radio"/>

            </div>

            <div class="col-sm-3">
                <asp:RadioButton runat="server" ID="rdnDisapprove" Text="Disapprove" CssClass="floatleft"  GroupName="radio" />

            </div>

            <div class="col-sm-3">

                <asp:CheckBox runat="server" ID="chkDecommit" Text="De-Commit" CssClass="floatleft" />

            </div>
        </div>


       <div class="row" style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="20" OnPageIndexChanging="GridView1_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkboxAll" runat="server" />

                        </ItemTemplate>

                        <ItemStyle Width="20px"></ItemStyle>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CPPNumber" HeaderText="Requisition No" Visible="true">
                        <ItemStyle Width="200px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:dd/MMM/yyyy}">
                        <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                        <ItemStyle Width="200px" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                        <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                        <ItemStyle Width="400px" />
                    </asp:BoundField>

                  
                </Columns>


                <EditRowStyle BackColor="#999999"></EditRowStyle>

                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>

                <HeaderStyle HorizontalAlign="Left" BackColor="CornflowerBlue" Font-Bold="False" ForeColor="White"></HeaderStyle>

                <PagerStyle HorizontalAlign="Center" BackColor="maroon" ForeColor="White"></PagerStyle>

                <RowStyle BackColor="LemonChiffon" Font-Size="8pt" ForeColor="#333333" Font-Names="Arial" HorizontalAlign="Left"></RowStyle>

                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
            </asp:GridView>


        </div>

    

                
                       </ContentTemplate>
        </asp:UpdatePanel>

       <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="txtbudgetcategory" style="float: right">Remarks:</label>

            </div>

            <div class="col-sm-3" style="float: left">
                <textarea id="txtremarks" runat="server" class="form-control" style="float: left"></textarea>

            </div>
        </div>
       
       <div class="row" style="position:relative; margin-top:1%; left:0%">

            <div class="col-sm-3">
            </div>
            <div class="col-sm-3">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary " runat="server" OnClick="btnsave_Click" />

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
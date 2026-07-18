<%@ Page Language="C#" Title="Invoice Clearance" ClientIDMode="Static"  EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InvoiceClearance.aspx.cs" Inherits="PayrollManager.InvoiceClearance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

     <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

             
         <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                     <ContentTemplate>


    <div class="row" style="position:relative; margin-top:1%; left:0%">
                      <div class="col-sm-6">

            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView2_SelectedIndexChanged" OnRowDataBound="GridView2_RowDataBound"
                OnRowDeleting="GridView2_RowDeleting" AllowPaging="true" PageSize="10" OnPageIndexChanging="GridView2_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    
                    <asp:BoundField DataField="DeductionType" HeaderText="Deduction Type" Visible="true">
                       
                        <ItemStyle Width="100px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Deduction" HeaderText="Deduction">
                        <%--<HeaderStyle HorizontalAlign="center" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="100px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Amount" HeaderText="Amount">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="100px" HorizontalAlign="left" />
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

       </div>

                      

                          <div class="row" style="position:relative; margin-top:1%; left:0%">
           


 
                             <div class="col-sm-3">
                           <asp:RadioButton ID="rdnApprove" runat="server" Text="Approve"  GroupName="checkbtn" />

                             </div>

                              <div class="col-sm-3">
                         <asp:RadioButton ID="rdnReject" runat="server" Text="DisApprove" GroupName="checkbtn" />
                                  </div>
              <div class="col-sm-3">
                <asp:Button ID="btnProcess" Text="Process" CssClass="btn btn-primary " runat="server" OnClick="btnProcess_Click"/>

            </div>

        </div>


         <div class="row" style="position:relative; margin-top:1%; left:0%">

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GridView1_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSelect" runat="server" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="true"  />

                        </ItemTemplate>

                        <ItemStyle Width="20px"></ItemStyle>
                    </asp:TemplateField>
                    <asp:BoundField DataField="InvoiceCodeNumber" HeaderText="Coded No" Visible="true">
                        <ItemStyle Width="150px" HorizontalAlign="left" />
                    </asp:BoundField>


                    <asp:BoundField DataField="LPOnum" HeaderText="LPO No" Visible="true">
                        <ItemStyle Width="150px" HorizontalAlign="left" />
                    </asp:BoundField>


                    <asp:BoundField DataField="CodeDate" HeaderText="Date" DataFormatString="{0:dd/MMM/yyyy}">
                       <%-- <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                      <ItemStyle Width="100px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                       <%-- <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="250px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Amount" HeaderText="Inv.Amount">
                          <%--  <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                         <ItemStyle Width="150px" HorizontalAlign="left" />
                        </asp:BoundField>

                     <%--<asp:BoundField DataField="ContractSum" HeaderText="Ded.Amount">
                        <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                        <ItemStyle Width="100px" HorizontalAlign="left" />
                        </asp:BoundField>--%>
                    
                    <asp:BoundField DataField="NetPay" HeaderText="Amt Payable">
                          <%--  <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                          <ItemStyle Width="150px" HorizontalAlign="left" />
                        </asp:BoundField>


                     <asp:BoundField DataField="Description" HeaderText="Description">
                       <%--     <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                          <ItemStyle Width="200px" HorizontalAlign="left" />
                        </asp:BoundField>

                      
                       <asp:BoundField DataField="Status" HeaderText="Status">
                       <%--     <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                          <ItemStyle Width="200px" HorizontalAlign="left" />
                        </asp:BoundField>
                    
                      <asp:BoundField DataField="AuditedBy" HeaderText="Cleared BY">
                       <%--     <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                          <ItemStyle Width="150px" HorizontalAlign="left" />
                        </asp:BoundField>


                   <%-- <asp:CommandField ShowSelectButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>

                        <asp:CommandField ShowDeleteButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>--%>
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
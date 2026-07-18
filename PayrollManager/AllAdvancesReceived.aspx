<%@ Page Language="C#" Title="Staff Advance Detail Report" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AllAdvancesReceived.aspx.cs" Inherits="PayrollManager.AllAdvancesReceived" %>

<%--<%@ Register Assembly="Stimulsoft.Report.WebDesign" Namespace="Stimulsoft.Report.Web" TagPrefix="cc2" %>--%>

<%@ Register Assembly="Stimulsoft.Report.Web" Namespace="Stimulsoft.Report.Web" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

 <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>

        <br />



         <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">

                       <input type="date" runat="server" id="txtdatefrom" class="form-control" />

            </div>


            <div class="col-sm-3">
                <input type="date" runat="server" id="txtdateto" class="form-control" />

            </div>

            <div class="col-sm-3">
                <input type="text" runat="server" id="txtstaffname" class="form-control" placeholder="Staff Name" />

            </div>

            <div class="col-sm-3">

                <asp:Button ID="btnsearch" Text="Search" CssClass="btn btn-primary " runat="server" OnClick="btnsearch_Click" />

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
                    <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:dd/MMM/yyyy}">
                       <%-- <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="RefNumber" HeaderText="Ref.No" Visible="true">
                        <ItemStyle Width="150px" HorizontalAlign="Left" />
                    </asp:BoundField>
                    

                    <asp:BoundField DataField="StaffName" HeaderText="Staff Name">
                        <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                        <ItemStyle Width="200px" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Purpose" HeaderText="Narration">
                            <%--<HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                            <ItemStyle Width="250px" HorizontalAlign="left" />
                        </asp:BoundField>

                     <asp:BoundField DataField="AmtCollected" HeaderText="Amount Collected">
                            <%--<HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                            <ItemStyle Width="100px" HorizontalAlign="left" />
                        </asp:BoundField>


                     <asp:BoundField DataField="AmtReturned" HeaderText="Amount Returned">
                            <%--<HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                            <ItemStyle Width="100px" HorizontalAlign="left" />
                        </asp:BoundField>

                    <asp:CommandField ShowSelectButton="true" >
                            <ItemStyle Width="50px" />
                        </asp:CommandField>

                   <%--     <asp:CommandField ShowDeleteButton="true">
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

        <br /> 
        <div class ="row">
        
          <cc1:StiWebViewer  ID="StiWebViewer1" runat="server" Width="100%" Height="500px" RenderMode="AjaxWithCache"  ScrollBarsMode="true" ExcelUseOnePageHeaderAndFooter="true" BorderColor="White"  BackColor="White"  />
<%--          <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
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
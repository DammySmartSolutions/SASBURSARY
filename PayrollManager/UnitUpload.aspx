<%@ Page Language="C#" Title="Upload Units" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UnitUpload.aspx.cs" Inherits="PayrollManager.UnitUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

   <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


       

                     <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3">
               <label for="FileUpload1" style="float: right" >Select File:</label>
            </div>
            <div class="col-sm-3">
                   <input type ="file" runat="server"  id="FileUpload1"  name="FileUpload1"  >
               <%-- <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />--%>
            </div>

            <div class="col-sm-2">
                <asp:Button ID="btnupload" CssClass="btn btn-primary"  runat="server" Text="Upload" OnClick="btnupload_Click" />
            </div>
            <div class="col-sm-2" style="position:relative;left:-8%">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click" />
            </div>

        </div>
        

        <div class="row" style="position:relative; margin-top:1%; left:1%">
              <div class="col-sm-9">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GridView1_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                   


                    <asp:BoundField DataField="FacultyName" HeaderText="Faculty Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>
                                       
                    
                  
                     <asp:BoundField DataField="DeptName" HeaderText="Dept Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                     <asp:BoundField DataField="UnitName" HeaderText="Unit Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>


                    <%--<asp:CommandField ShowSelectButton="true">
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

        </div>
















        <asp:HiddenField runat="server" ClientIDMode="Static" ID="chartaccountID" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
    </div>





    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/ChartofAccount.js"></script>



</asp:Content>
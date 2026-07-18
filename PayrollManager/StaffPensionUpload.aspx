<%@ Page Language="C#"  Title="Staff Pension Upload" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StaffPensionUpload.aspx.cs" Inherits="PayrollManager.StaffPensionUpload" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    
      <div class="content-wrapper"> 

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
                   <input type ="file" runat="server"  id="FileUpload1"  name="FileUpload1">
             
            </div>

            <div class="col-sm-2">
                <asp:Button ID="btnupload" CssClass="btn btn-primary " runat="server" Text="Upload" OnClick="btnupload_Click" />
            </div>
            <div class="col-sm-2"  style="position:relative; left:-8%">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click" />
            </div>

        </div>




        <div class="row" style="position:relative; margin-top:1%; left:0%">

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GridView1_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                                
                  

                     <asp:BoundField DataField="StaffCode" HeaderText="StaffCode">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                     <asp:BoundField DataField="StaffID" HeaderText="StaffID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                    <asp:BoundField DataField="StaffType" HeaderText="StaffType">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                   
                     <asp:BoundField DataField="SalaryGroup" HeaderText="SalaryGroup">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                     <asp:BoundField DataField="GradeLevel" HeaderText="GL">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>


                      <asp:BoundField DataField="Step" HeaderText="Step">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                    <asp:BoundField DataField="EmpPercent" HeaderText="Employer(%)">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                     <asp:BoundField DataField="IndividualPenAmt" HeaderText="StaffValue">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                     <asp:BoundField DataField="EmpPensionValue" HeaderText="EmployerValue">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>


                    <asp:BoundField DataField="TotalPenAmt" HeaderText="MonthlyPension">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                      <asp:BoundField DataField="AnnualPensionAmt" HeaderText="AnnualPension">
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
















        <asp:HiddenField runat="server" ClientIDMode="Static" ID="chartaccountID" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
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



    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/ChartofAccount.js"></script>



</asp:Content>
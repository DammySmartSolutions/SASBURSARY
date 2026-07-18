<%@ Page Language="C#" Title="Upload Student Payment" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UploadStudentPayment.aspx.cs" Inherits="PayrollManager.UploadStudentPayment" %>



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
                <label for="ddltemplate" style="float: right">Template:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddltemplate" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

              <div class="col-sm-3">
                <label for="txtsheetname" style="float: right">Sheet Name:</label>
            </div>
            <div class="col-sm-3">
                <input type="text" runat="server" class="form-control" id="txtsheetname" readonly="readonly" />
            </div>

            

        </div>


         <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-3">
                <label for="ddlaccountingpoint" style="float: right">Accounting Point:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlaccountingpoint" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="col-sm-3">
                <label for="FileUpload1" style="float: right"> File Path:</label>
            </div>
            <div class="col-sm-3">

                 <input type ="file" runat="server"  id="FileUpload1"  name="FileUpload1" >
            </div>

          

        </div>

         <div class="row" style="position:relative; margin-top:1%; left:0%">

            <div class="col-sm-3">
                <label for="ddlaccountingunit" style="float: right">Accounting Unit:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddlaccountingunit" runat="server" Width="77%" CssClass="form-control"></asp:DropDownList>
            </div>
            
              <div class="col-sm-3" style="display:none">
                <label for="txttotalamount" style="float: right">Total Amount:</label>
            </div>
            <div class="col-sm-3" style="display:none">
                <input type="text" runat="server" class="form-control" id="txttotalamount" readonly="readonly" />
            </div>

        </div>

         <div class="row" style="position:relative; margin-top:1%; left:0%">
               <div class="col-sm-3"></div>
            <div class="col-sm-3">
                <asp:Button ID="btnupload" CssClass="btn btn-primary " runat="server" Text="Upload" OnClick="btnupload_Click" />
            </div>

            <div class="col-sm-3">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click"/>
            </div>
        </div>

        <div class="row" style="position:relative; margin-top:1%; left:0%">

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="100" OnPageIndexChanging="GridView1_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    <%--<asp:TemplateField>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkboxAll" runat="server" />

                        </ItemTemplate>

                        <ItemStyle Width="20px"></ItemStyle>
                    </asp:TemplateField>--%>
                    <asp:BoundField DataField="ID" HeaderText="S/N" Visible="true">
                        <HeaderStyle HorizontalAlign="Left" Width="20px"></HeaderStyle>
                        <%--   <ItemStyle Width="20px" />--%>
                    </asp:BoundField>
                    <asp:BoundField DataField="TransID" HeaderText="Trans ID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%--<ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    <asp:BoundField DataField="TransDate" HeaderText="Transaction Date" DataFormatString="{0:dd/MM/yyyy}">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>


                    <asp:BoundField DataField="Institution" HeaderText="Institution">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>


                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    <asp:BoundField DataField="TerminalID" HeaderText="Terminal ID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="MaskedCardPan" HeaderText="Masked Card Pan">
                        <HeaderStyle HorizontalAlign="Left" Width="80px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="Amount" HeaderText="Amount">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    <asp:BoundField DataField="TranxStatus" HeaderText="Tranx Status">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="PaymentMode" HeaderText="Payment Mode">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>


                     <asp:BoundField DataField="Channel" HeaderText="Channel">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="PaymentItem" HeaderText="Payment Item">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="PaymentNameDesc" HeaderText="Payment Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                       <asp:BoundField DataField="ApprovalCodeRecno" HeaderText="Approval Code">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    <asp:BoundField DataField="BankName" HeaderText="Bank Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="OtherInfo" HeaderText="Other Info.">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="Narration" HeaderText="Narration">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="MatricNumber" HeaderText="Matric No">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="StudentLevel" HeaderText="Level">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    
                    <asp:BoundField DataField="Dept" HeaderText="Dept">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="Session" HeaderText="Session">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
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





    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/ChartofAccount.js"></script>



</asp:Content>
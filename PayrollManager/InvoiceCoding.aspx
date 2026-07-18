<%@ Page Language="C#" Title="Invoice Coding" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InvoiceCoding.aspx.cs" Inherits="PayrollManager.InvoiceCoding" %>





<asp:content id="Content1" contentplaceholderid="MainContent" runat="server">
 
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
           <div class="col-sm-3" >
                       <label for="ddlLpo" style="float:right" >LPO.No:</label>
                  </div> 
                  <div class="col-sm-3">
                   <asp:DropDownList ID="ddlLpo" Width="77%" runat="server"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLpo_SelectedIndexChanged" ></asp:DropDownList>
        
                  </div>

            <div class="col-sm-3">
                       <label for="txtsuppliername" style="float:right" >Supplier Name:</label>
                  </div> 
                  <div class="col-sm-3">
                    <input type="text"  id="txtsuppliername"  runat="server" class="form-control" readonly="readonly"       />
                  </div>

        </div>
        

                         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="ddlaccountingpoint" style="float:right" >Accounting Point:</label>
                  </div> 
                  <div class="col-sm-3">
                   <asp:DropDownList ID="ddlaccountingpoint" runat="server"  CssClass ="form-control" Width="77%"> </asp:DropDownList>
        
                  </div>

            <div class="col-sm-3">
                       <label for="txtdescription" style="float:right" >Description:</label>
                  </div> 
                  <div class="col-sm-3">
                      <textarea id="txtdescription"  runat="server" class="form-control" readonly="readonly"></textarea>
                 
                  </div>

        </div>


                         

                         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="txtdescription2" style="float:right" >Description:</label>
                  </div> 
                  <div class="col-sm-3">
                      <textarea id="txtdescription2"  runat="server" class="form-control" readonly="readonly"></textarea>
        
                  </div>

            <div class="col-sm-3">
                       <label for="txtinvoiceamt" style="float:right" >Invoice Amount:</label>
                  </div> 
                  <div class="col-sm-3">
                    <input type="text"  id="txtinvoiceamt"  runat="server" class="form-control" readonly="readonly"       />
                  </div>

        </div>

                      
                         <div class="row" style="position:relative; margin-top:1%; left:0%">
           <div class="col-sm-3" >
                       <label for="txtdate" style="float:right" >Date:</label>
                  </div> 
                  <div class="col-sm-3">
                        <input type="date"  id="txtdate"  runat="server" class="form-control"   />
        
                  </div>

            <div class="col-sm-3">
                       <label for="txtinvoicedate" style="float:right" >Invoice Date:</label>
                  </div> 
                  <div class="col-sm-3">
                    <input type="date"  id="txtinvoicedate"  runat="server" class="form-control" readonly="readonly"       />
                  </div>

        </div>



                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="txtamount" style="float: right">Amount:</label>
                             </div>
                             <div class="col-sm-3">
                                 <input type="text" id="txtamount" runat="server" class="form-control" readonly="readonly" />

                             </div>

                             <div class="col-sm-3">
                                 <label for="txtdatecode" style="float: right">Date Code:</label>
                             </div>
                             <div class="col-sm-3">
                                 <input type="date" id="txtdatecode" runat="server" class="form-control" />
                             </div>

                         </div>



                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="ddldebitedaccount" style="float: right">Debited Account:</label>
                             </div>
                             <div class="col-sm-3">
                                   <asp:DropDownList ID="ddldebitedaccount" runat="server"  CssClass ="form-control" Width="77%"> </asp:DropDownList>

                             </div>

                             <div class="col-sm-3">
                                 <label for="txtinvoiceno" style="float: right">Invoice No:</label>
                             </div>
                             <div class="col-sm-3">
                                 <input type="text" id="txtinvoiceno" runat="server" class="form-control" readonly="readonly" />
                             </div>

                         </div>


                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="ddldeducttype" style="float: right">Deduction Type:</label>
                             </div>
                             <div class="col-sm-3">
                                   <asp:DropDownList ID="ddldeducttype" Width="77%"  runat="server"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddldeducttype_SelectedIndexChanged"> </asp:DropDownList>

                             </div>

                             <div class="col-sm-3">
                                 <label for="txtlpo" style="float: right">LPO.No:</label>
                             </div>
                             <div class="col-sm-3">
                                 <input type="text" id="txtlpo" runat="server" class="form-control" readonly="readonly" />
                             </div>

                         </div>


                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="txtdeduct" style="float: right">Deduction:</label>
                             </div>
                             <div class="col-sm-3">
                      <input type="text" id="txtdeduct" runat="server" class="form-control" readonly="readonly" />

                             </div>

                             <div class="col-sm-3">
                                 <label for="ddldept" style="float: right">Dept:</label>
                             </div>
                             <div class="col-sm-3">

                               <asp:DropDownList ID="ddldept" runat="server"  CssClass ="form-control" Width="77%"> </asp:DropDownList>

                             </div>

                         </div>
       

                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="ddlfaculty" style="float: right">Faculty</label>
                             </div>
                             <div class="col-sm-3">

                          <asp:DropDownList ID="ddlfaculty" runat="server" Width="77%"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged"> </asp:DropDownList>
                             </div>

                             <div class="col-sm-3">
                                 <label for="txtnetpay" style="float: right">NetPay:</label>
                             </div>
                             <div class="col-sm-3">

                           <input type="text" id="txtnetpay" runat="server" class="form-control" readonly="readonly" />

                             </div>

                         </div>

      

                           <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="txtdeductdetail" style="float: right"></label>
                             </div>
                             <div class="col-sm-3">
                       <a href="#" runat="server" id="btnDeduction" onserverclick="btnDeduction_ServerClick" class="btn btn-primary ">Add Deduction Charge</a>


                             </div>

                          
                               <div class="col-sm-6" style="position :relative">
        <asp:Button ID ="btnSave" Text="Save" runat="server" OnClick="btnSave_Click" CssClass="btn btn-primary"   Width="30%"  />
            </div>

                        </div>

                         


                         <br />
                  <div class="row" style="position:relative; margin-top:1%; left:5%">
                      <div class="col-sm-6">

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                OnRowDeleting="GridView1_RowDeleting" AllowPaging="true" PageSize="10" OnPageIndexChanging="GridView1_PageIndexChanging">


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

                      <asp:BoundField DataField="ID" HeaderText="ID" Visible="false">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="100px" HorizontalAlign="left"  />
                    </asp:BoundField>

                    


                    <%--<asp:CommandField ShowSelectButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>--%>

                        <asp:CommandField ShowDeleteButton="true"  ButtonType="Button">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>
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

                         <br />
                            
                            
                          


                         <div class="row" style="position:relative; margin-top:1%; left:0%">
                             <div class="col-sm-3">
                                 <label for="txtsearchlpo" style="float: right">LPO No.:</label>
                             </div>
                             <div class="col-sm-3">
                            <input type="text" id="txtsearchlpo" runat="server" class="form-control"  />


                             </div>

                              <div class="col-sm-3">
        <asp:Button ID ="btnSearch" Text="Search" runat="server" OnClick="btnSearch_Click" CssClass=" btn  btn-primary"  Width="30%"  />
            </div>

                        </div>

                         <div class="row" style="position:relative; margin-top:1%; left:5%">

           

           <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GridView2_SelectedIndexChanged" OnRowDataBound="GridView2_RowDataBound"
                OnRowDeleting="GridView2_RowDeleting" AllowPaging="true" PageSize="10" OnPageIndexChanging="GridView2_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    
                    <asp:BoundField DataField="CodeDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}"  Visible="true">
                       
                        <ItemStyle Width="100px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                        <%--<HeaderStyle HorizontalAlign="center" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="300px" HorizontalAlign="left" />
                    </asp:BoundField>

                    <asp:BoundField DataField="LPOnum" HeaderText="LPO">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="200px" HorizontalAlign="left" />
                    </asp:BoundField>

                      <asp:BoundField DataField="InvoiceCodeNumber" HeaderText="Code Number">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="200px" HorizontalAlign="left"  />
                    </asp:BoundField>


                         <asp:BoundField DataField="InvoiceAmount" HeaderText="Amount">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="200px" HorizontalAlign="left"  />
                    </asp:BoundField>

                    
                    
                         <asp:BoundField DataField="Description" HeaderText="Remark">
                     <%--   <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>--%>

                        <ItemStyle Width="300px" HorizontalAlign="left"  />
                    </asp:BoundField>

                    <asp:CommandField ShowSelectButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>

                        <%--<asp:CommandField ShowDeleteButton="true"  ButtonType="Button">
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

                           
        
       
            
              

         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Codeno" />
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
   
    <script src="Scripts/InvoiceCodingReg.js"></script>
   
    
</asp:content>
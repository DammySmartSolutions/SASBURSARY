<%@ Page Language="C#" Title="Remittance Processing" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmRemittanceProcessing.aspx.cs" Inherits="PayrollManager.FrmRemittanceProcessing" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
 <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

       <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="ddldeductiontype" style="float:left" >Deduction Type:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                   <asp:DropDownList ID="ddldeductiontype" Width="77%" runat="server"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddldeductiontype_SelectedIndexChanged"></asp:DropDownList>
        
                  </div>

         <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="txtdate" style="float:left" >Date:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                     <input type="date" id="txtdate" name="date" class="form-control"    runat ="server"    />  
                  </div>

                         
                  </div> 
                  

      
        
   

       <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="txtdatebetween" style="float:left" >Between:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                <input type="date" class="form-control" runat="server" id="txtdatebetween" />
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="ddlremittancehome" style="float:left" > Remittance Home:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlremittancehome" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

        </div>
      

       <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtanddate" style="float:left" >And:</label>
                      
                  </div> 
                  <div class="col-sm-3"  style="float:left; left:-4% ">
             
           <input type="date" class="form-control" runat="server" id="txtanddate" /> 
        
                  </div>
            <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="ddlaccountingpoint2" style="float:left" > Accounting Point:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlaccountingpoint2" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

        </div>


       <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >
               <asp:CheckBox ID="chkSupplierCategory" runat="server" Text="Use Supplier Category" />
                   
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
        <asp:DropDownList ID="ddlSupplierCategory" runat="server"  CssClass ="form-control" ></asp:DropDownList>
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="ddlaccountingunit" style="float:left" > Accounting Unit:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlaccountingunit" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

          
                 

        </div>

        
       <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3" style="float:left; position:relative" >
                       <asp:CheckBox ID="chkboxAccountingPoint" runat="server" Text="Use Accounting Point" />
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
               <asp:DropDownList ID="ddlAccountingPoint" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
                  </div>

          <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="txtremitamount" style="float:left" > Amount to Remit:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
            <input type="text" id="txtremitamount" class="form-control"    runat ="server"   />    
        
        
        
                  </div>

            

        </div>

        
        
            <br />
       <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3" style="float:left; position:relative" >
                       <asp:CheckBox ID="chkboxSuppliername" runat="server" Text="Use Supplier Name" />
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
               <asp:DropDownList ID="ddlsuppliername" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="txtremarks" style="float:left" > Remarks:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                      <textarea  id="txtremarks" class="form-control"    runat ="server"></textarea>
             
        
        
        
                  </div>

            

        </div>

             <br />
       
       <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-3" style="float:left; position:relative" >
                       <asp:CheckBox ID="chkboxPayingBank" runat="server" Text="Use Paying Bank" />
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
               <asp:DropDownList ID="ddlpayingbank" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
                  </div>

             <div class="col-sm-6" style="float:left">
                       
                  </div> 

            

        </div>


        
       

        <br />
        <div class="row" style=" position :relative">
              <div class="col-sm-6" style="position:relative" >
                   <asp:CheckBox ID="chkboxSendforApproval" runat="server" Text="Send for Approval" CssClass="form-control; floatright" />
              </div>
            <div class="col-sm-6" style="position :relative">
        <asp:Button ID ="btnSave" Text="Save" runat="server"  CssClass="btn  btn-primary"   Width="30%"  />
            </div>
            <div class="col-sm-6"></div>
        </div>

         

       <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="position: relative">
                <asp:CheckBox ID="chkselectall" runat="server" Text="Check All" CssClass="form-control; floatleft" />
            </div>
            <div class="col-sm-3" style="position: relative">
                <asp:LinkButton Text="Add the Checked Item to the List" ID="additemtolist" OnClick="additemtolist_Click" runat="server" CssClass="btn btn-primary " ></asp:LinkButton>
              
            </div>

        </div>
         
      <div class="row" style="position:relative; margin-top:1%; left:1%">
          
               <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                    Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                    Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                    Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                    OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound"
                    OnRowDeleting="GridView1_RowDeleting">


                    <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" />

                            </ItemTemplate>

                            <ItemStyle Width="20px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DeductionType" HeaderText="Deduction Type" Visible="true">
                            <ItemStyle Width="20px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DateBetween" HeaderText="Date Between">
                            <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                        </asp:BoundField>

                         <asp:BoundField DataField="DateAnd" HeaderText="Date And">
                            <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                        </asp:BoundField>

                        <asp:BoundField DataField="SupplierCategory" HeaderText="Supplier Category">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="AccountingPoint" HeaderText="Accounting Point">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                         <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>


                        <asp:BoundField DataField="PayingBank" HeaderText="Paying Bank">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="RemittanceHome" HeaderText="Remittance Home">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="AccountingUnit" HeaderText="Accounting Unit">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="RemitAmount" HeaderText="Remitted Amount">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:CommandField ShowSelectButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>
                        <asp:CommandField ShowDeleteButton="true">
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
            
        <br />
    
       <div class="row" style="position:relative; margin-top:1%; left:1%">


            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                    Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                    Style="z-index: 100; left: 0%; position: relative; top: 0px; width: 100%;" Width="100%"
                    Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                    OnSelectedIndexChanged="GridView2_SelectedIndexChanged" OnRowDataBound="GridView2_RowDataBound"
                    OnRowDeleting="GridView2_RowDeleting">


                    <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" />

                            </ItemTemplate>

                            <ItemStyle Width="20px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DeductionType" HeaderText="Deduction Type" Visible="true">
                            <ItemStyle Width="20px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="DateBetween" HeaderText="Date Between">
                            <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                        </asp:BoundField>

                         <asp:BoundField DataField="DateAnd" HeaderText="Date And">
                            <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                        </asp:BoundField>

                        <asp:BoundField DataField="SupplierCategory" HeaderText="Supplier Category">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="AccountingPoint" HeaderText="Accounting Point">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                         <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>


                        <asp:BoundField DataField="PayingBank" HeaderText="Paying Bank">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="RemittanceHome" HeaderText="Remittance Home">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="AccountingUnit" HeaderText="Accounting Unit">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>

                        <asp:BoundField DataField="RemitAmount" HeaderText="Remitted Amount">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:CommandField ShowSelectButton="true">
                            <ItemStyle Width="20px" />
                        </asp:CommandField>
                        <asp:CommandField ShowDeleteButton="true">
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
             
       <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="position: relative">
                <asp:LinkButton Text="Remove Selected Item" ID="RemoveSelectedItem" OnClick="RemoveSelectedItem_Click" runat="server" CssClass="btn btn-primary"   ></asp:LinkButton>
              
            </div>
            <div class="col-sm-3" style="position: relative">
                
            </div>

        </div>
         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="RemitanceProcessingid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
   </div> 
  
     <script src="Scripts/jquery-1.11.3.min.js"></script>
   
    <script src="Scripts/RemittanceProcessing.js"></script>

     <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.11.3/css/jquery.dataTables.min.css">
    <link href="https://cdn.datatables.net/select/1.3.3/css/select.dataTables.min.css" rel="stylesheet" />
   <%-- <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/select/1.3.1/css/select.dataTables.min.css">--%>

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


<script type="text/javascript" src="https://code.jquery.com/jquery-3.5.1.js"></script>
<script type="text/javascript" src="https://cdn.datatables.net/1.11.3/js/jquery.dataTables.min.js"></script>
<script type="text/javascript"  src="https://cdn.datatables.net/select/1.3.3/js/dataTables.select.min.js"></script>
    
   
    
   
    
</asp:Content>
<%@ Page Language="C#" Title="Creditor Payment Processing" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreditorPaymentProcessing.aspx.cs" Inherits="PayrollManager.CreditorPaymentProcessing" %>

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
                       <label for="ddlreference" style="float:left" >Reference:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                   <asp:DropDownList ID="ddlreference" runat="server"  Width="77%" CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlreference_SelectedIndexChanged"></asp:DropDownList>
        
                  </div>

         <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="ddlbankname" style="float:left" >Bank Name:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                      <asp:DropDownList ID="ddlbankname" runat="server" Width="77%"  CssClass ="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlbankname_SelectedIndexChanged"></asp:DropDownList>
          
                  </div>

                         
                  </div> 
                  

      
        
   

          <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >
                       <label for="txtamtpayable" style="float:left" >Amount Payable:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                <input type="text" class="form-control" runat="server" id="txtamtpayable" />
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="txtaccountno" style="float:left" > Account No:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <input type="text" class="form-control" runat="server" id="txtaccountno" />
        
        
                  </div>

        </div>
      

          <div class="row" style="position:relative; margin-top:1%; left:1%">
           <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtbalance" style="float:left" >Balance:</label>
                      
                  </div> 
                  <div class="col-sm-3"  style="float:left; left:-4% ">
             
           <input type="text" class="form-control" runat="server" id="txtbalance" /> 
        
                  </div>
            <div class="col-sm-3" style="float:left; position:relative" >
                      <label for="txtsortcode" style="float:left" >Sort Code:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
          <input type="text" class="form-control" runat="server" id="txtsortcode" /> 
        
        
                  </div>

        </div>


          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtpaymentdate" style="float:left" >Payment Date:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
       <input type="date" class="form-control" runat="server" id="txtpaymentdate" /> 
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="ddlmandateno" style="float:left" >Mandate No:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlmandateno" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

          
                 

        </div>


          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtdescription" style="float:left" >Description:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  <textarea class="form-control" runat="server" id="txtdescription"></textarea>
                      
             
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="ddlpayeename" style="float:left" >Payee  Name:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlpayeename" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

          
                 

        </div>

          <br />

          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtmanualpvno" style="float:left" >Manual PVno:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
       <input type="text" class="form-control" runat="server" id="txtmanualpvno" /> 
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="ddlbanknamepayee" style="float:left" >Bank Name:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <asp:DropDownList ID="ddlbanknamepayee" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

          
                 

        </div>


          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="ddlpaymentmode" style="float:left" >Payment Mode:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
         <asp:DropDownList ID="ddlpaymentmode" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="txtaccountnopayee" style="float:left" >Account No:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <input type="text" class="form-control" runat="server" id="txtaccountnopayee" /> 
        
        
                  </div>

          
                 

        </div>

          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="ddlaccountingpoints" style="float:left" >Accounting Point:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
         <asp:DropDownList ID="ddlaccountingpoints" runat="server"  CssClass ="form-control" Width="77%" ></asp:DropDownList>
        
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <label for="txtsortcodepayee" style="float:left" >Sort Code:</label>
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
           <input type="text" class="form-control" runat="server" id="txtsortcodepayee" /> 
        
        
                  </div>

          
                 

        </div>
        
          <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-3" style="float:left; position:relative" >

                <label for="txtamount" style="float:left" >Amount:</label>
                      
                  </div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
                  
           <input type="text" class="form-control" runat="server" id="txtamount" /> 
        
        
                  </div>

             <div class="col-sm-3" style="float:left; position:relative" >
                     <%--<label for="txtsortcodepayee" style="float:left" >Sort Code:</label>
                  --%></div> 
                  <div class="col-sm-3" style="float:left; left:-4% ">
         <%--  <input type="text" class="form-control" runat="server" id="Text1" /> --%>
        
        
                  </div>

          
                 

        </div>

        
        
          
        

          
       
        


        
       

        <br />
           <div class="row" style="position:relative; margin-top:1%; left:1%">
              <div class="col-sm-5" style="position:relative" >
                   <asp:CheckBox ID="chkboxSendforApproval" runat="server" Text="Send for Approval" />
              </div>
            <div class="col-sm-6" style="position :relative">
        <asp:Button ID ="btnSave" Text="Save" runat="server"  CssClass="btn btn-primary"   Width="30%" OnClick="btnSave_Click"  />
            </div>
            <div class="col-sm-6"></div>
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

                    <asp:BoundField DataField="ReferenceNo" HeaderText="Coded No" Visible="true">
                        <ItemStyle Width="60px" HorizontalAlign="Left" />
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="PayeeName" HeaderText="Supplier Name">
                        <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                        <ItemStyle Width="60px" HorizontalAlign="Center" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Description" HeaderText="Description">
                        <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                        <ItemStyle Width="60px" HorizontalAlign="Center" />
                    </asp:BoundField>

                    <asp:BoundField DataField="AmountPayable" HeaderText="Amount Payable">
                        <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                        <ItemStyle Width="60px" HorizontalAlign="Center" />
                    </asp:BoundField>

                    <asp:BoundField DataField="Balance" HeaderText="Balance">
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
                        
                        <asp:BoundField DataField="PayeeName" HeaderText="Payee Name" Visible="true">
                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                             <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                        </asp:BoundField>
                        <asp:BoundField DataField="PayeeBankName" HeaderText="Bank Name">
                            <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Left" />
                        </asp:BoundField>

                         <asp:BoundField DataField="PayeeAccountNo" HeaderText="Payee Account No">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="PayeeSortCode" HeaderText="Payee SortCode">
                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="Amount" HeaderText="Amount">
                            <HeaderStyle HorizontalAlign="Right" Width="100px"></HeaderStyle>

                            <ItemStyle Width="60px" HorizontalAlign="Right" />
                        </asp:BoundField>


                        <asp:BoundField DataField="PaymentMode" HeaderText="Payment Mode">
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
            <div class="col-sm-3" style="position: relative">
                <%--<asp:LinkButton Text="Remove Selected Item" ID="RemoveSelectedItem" OnClick="RemoveSelectedItem_Click" runat="server" CssClass="form-control;  floatleft " BackColor="#3333FF" Font-Bold="True" ForeColor="White"  ></asp:LinkButton>
              --%>
            </div>
            <div class="col-sm-3" style="position: relative">
                
            </div>

        </div>
         
       
             

     

            

  
                
            
             




       
       
    
          
     
   
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Creditorpaymentid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
   </div> 
  
     <script src="Scripts/jquery-1.11.3.min.js"></script>
   
    <script src="Scripts/RemittanceProcessing.js"></script>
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

    <script type="text/javascript">
        window.onload = function onloadTable() {

            var today = new Date();
            var dd = String(today.getDate()).padStart(2, '0');
            var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
            var yyyy = today.getFullYear();

            today = yyyy + '-' + mm + '-' + dd;


            document.getElementById("txtpaymentdate").value = today;

        }

        


    </script>
   
    
   
    
</asp:Content>
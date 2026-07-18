<%@ Page Language="C#" Title="Tax Calculator_and_NetPay" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TaxCalculator_and_NetPay.aspx.cs" Inherits="PayrollManager.TaxCalculator_and_NetPay" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


   <div class="content-wrapper"> 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />
       

        <div id="tabs" role="tabpanel" style="height:100%">
        <asp:HiddenField runat="server"  ID="tab_index" Value="0"  />
               <ul class="nav nav-tabs responsive" role="tablist" >
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Tax Form</a> </li>
                   <li><a runat="server" href ="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">NetPay Form</a> </li>
                
            </ul>
                  <div class="tab-content" >
           
                      
                       <div id="tabs-1" role="tabpanel" class="tab-pane">
                
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txttaxstaffcode" style="float:right">Staff Code:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txttaxstaffcode" class="form-control" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="txtgross" style="float:right">Gross Pay:</label>
                    </div>

                    <div class="col-sm-4">
                        <input type="text" runat="server" id="txtgross" readonly="readonly" class="form-control" />
                         
                         
                    </div>

                    </div>
                
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txtannualgross" style="float:right">Annual Gross:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtannualgross" class="form-control" readonly="readonly" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="txtmonthlytax" style="float:right">Monthly Tax:</label>
                    </div>

                    <div class="col-sm-4">
                        <input type="text" runat="server" id="txtmonthlytax" class="form-control" readonly="readonly" />
                         
                         
                    </div>

                    </div>
                
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txtannualtax" style="float:right">Tax_Per_Annum:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtannualtax" class="form-control" readonly="readonly" />
                         
                    </div>

                    
                    
                    </div>

               <div class="row" style="position:relative; margin-top:1%; left:5%">
                    <div class="col-sm-3">
                        <asp:Button ID="btnGetAnnGross" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Get Annual Income" OnClick="btnGetAnnGross_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                             </div>

                    <div class="col-sm-3">
                        <asp:Button ID="btnCalcTax" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Calculate Tax" OnClick="btnCalcTax_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                             </div>

                    <div class="col-sm-3">
                        <asp:Button ID="btnSaveTax" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Save Tax" OnClick="btnSaveTax_Click" BackColor  ="#3333FF" Font-Bold="True" ForeColor="White" />
                             </div>

                    </div>


                <div class ="row" style="position:relative; margin-top:2%; left:1%">
        
                <table id="tbltax"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                               
                                             <th>Staff Code</th>  	
                                               <th>Staff ID</th>  				
                                                <th>Monthly Tax</th>
                                                <th>Yearly Tax</th>
                                                <th>GrossPay</th>
                                                <th>Annual Gross Income</th>
											<th >#</th>
                                          <%--  <th >#</th>--%>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>


            </div>



            <div id="tabs-2"  role="tabpanel" class="tab-pane">
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txtnetstaffcode" style="float:right">Staff Code:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtnetstaffcode" class="form-control" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="txtgrossnet" style="float:right">Gross Pay:</label>
                    </div>

                    <div class="col-sm-4">
                        <input type="text" runat="server" id="txtgrossnet" readonly="readonly" class="form-control" />
                         
                         
                    </div>

                    </div>
                
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txttaxnet" style="float:right">Tax:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txttaxnet" class="form-control" readonly="readonly" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="txtpensionnet" style="float:right">Pension:</label>
                    </div>

                    <div class="col-sm-4">
                        <input type="text" runat="server" id="txtpensionnet" class="form-control" readonly="readonly" />
                         
                         
                    </div>

                    </div>
                
               <div class="row" style="position:relative; margin-top:1%; left:1%">
                
                <div class="col-sm-2">
                          <label for="txtdeductnet" style="float:right">Deduction:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtdeductnet" class="form-control" readonly="readonly" />
                         
                    </div>

                    <div class="col-sm-2">
                          <label for="txtnetpay" style="float:right">NetPay:</label>
                    </div>

                    <div class="col-sm-4">
                 <input type="text" runat="server" id="txtnetpay" class="form-control" readonly="readonly" />
                         
                    </div>
                    </div>

               <div class="row" style="position:relative; margin-top:1%; left:1%">
                    <div class="col-sm-3">
                        <%--<asp:Button ID="btnGetValue" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Get Value" OnClick="btnGetValue_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                            --%> </div>

                    <div class="col-sm-3">
                        <asp:Button ID="btnCalcNet" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Calculate NetPay" OnClick="btnCalcNet_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                             </div>

                    <div class="col-sm-3">
                        <asp:Button ID="btnSaveNetPay" runat="server" CssClass="form-control; btn btn-default btn-primary; floatright" Text="Save NetPay" OnClick="btnSaveNetPay_Click" BackColor="#3333FF" Font-Bold="True" ForeColor="White" />
                             </div>

                    </div>


                <div class ="row" style="position:relative; margin-top:2%; left:1%">
        
                <table id="tblNet"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                              <th>Staff Code</th>
                                               <th>Staff ID</th>
                                                 <th>Pension</th>
                                                <th>Tax</th>
                                                <th>Deduction</th>
                                                <th>GrossPay</th>
                                                <th>NetPay</th>
											<th >#</th>
                                          <%--  <th >#</th>--%>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>


            


                      
                      
            


                      </div>
            </div> 















  
                                          
    
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
       
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="taxformid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="stafftaxid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="netpayid" />
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="Bursaryid" />
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
                <asp:HiddenField ID="selected_tab" runat="server" />

   </div> 
      <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/jquery-1.11.3.js"></script>
   
    <script src="js/jquery-ui.js"></script>   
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

    <script src="Scripts/TaxCalculator_NetPay.js"></script>
    <script type="text/javascript">
      
        


        var value = document.getElementById("selected_tab").value;

        $(function () {
            $("#tabs").tabs({

                active: value

            });


        });






      


      

      

     
    </script>
    
</asp:Content>
<%@ Page Language="C#"  Title="Upload Employee Data" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EmployeeDataUpload.aspx.cs" Inherits="PayrollManager.EmployeeDataUpload" %>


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
                <label for="ddltemplate" style="float: right">Template:</label>
            </div>
            <div class="col-sm-3">
                <asp:DropDownList ID="ddltemplate" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

              <div class="col-sm-3">
              <label for="FileUpload1" style="float: right"> File Path:</label>
            </div>
            <div class="col-sm-3">
                   <input type ="file" runat="server"  id="FileUpload1"  name="FileUpload1"  >
            </div>

            

        </div>


        

        

        <div class="row" style="position:relative; margin-top:1%; left:1%">

            <div class="col-sm-6" style="position:relative; left:40%">
                <asp:Button ID="btnupload" CssClass="btn btn-primary " runat="server" Text="Upload" OnClick="btnupload_Click" />
            </div>

            <div class="col-sm-6">
                <asp:Button ID="btnsave" Text="Save" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click"/>
            </div>
        </div>

        <div class="row"  id="DivGrdEmpdata" runat="server" style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GrdEmpdata" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GrdEmpdata_SelectedIndexChanged" OnRowDataBound="GrdEmpdata_RowDataBound"
                OnRowDeleting="GrdEmpdata_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GrdEmpdata_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                
                    <asp:BoundField DataField="StaffID" HeaderText="Staff ID" Visible="true">
                        <HeaderStyle HorizontalAlign="Left" Width="20px"></HeaderStyle>
                   
                    </asp:BoundField>
                    <asp:BoundField DataField="BursaryID" HeaderText="Bursary ID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                    <asp:BoundField DataField="Title" HeaderText="Title">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                      
                    </asp:BoundField>


                    <asp:BoundField DataField="EmpFname" HeaderText="First Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                       
                    </asp:BoundField>


                    <asp:BoundField DataField="EmpMname" HeaderText="Middle Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                 
                    </asp:BoundField>

                    <asp:BoundField DataField="EmpLname" HeaderText="Last Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                                      </asp:BoundField>

                      <asp:BoundField DataField="EmpFullName" HeaderText="Full Name">
                        <HeaderStyle HorizontalAlign="Left" Width="80px"></HeaderStyle>

                          </asp:BoundField>

                      <asp:BoundField DataField="DateOfBirth" HeaderText="Date of Birth" DataFormatString="{0:dd/MM/yyyy}">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                    </asp:BoundField>

                    <asp:BoundField DataField="Gender" HeaderText="Gender">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     
                    </asp:BoundField>

                      <asp:BoundField DataField="MaritalStatus" HeaderText="Marital Status">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     
                    </asp:BoundField>


                     <asp:BoundField DataField="Age" HeaderText="Age">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                      
                    </asp:BoundField>

                     <asp:BoundField DataField="ContactAddress" HeaderText="Contact Address">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                   
                    </asp:BoundField>

                      <asp:BoundField DataField="PhoneNumber" HeaderText="Phone">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                      
                    </asp:BoundField>

                       <asp:BoundField DataField="EmailAddress" HeaderText="Email">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    <asp:BoundField DataField="StateofOrigin" HeaderText="State">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="LocalGovt" HeaderText="Local Govt">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="StaffType" HeaderText="Staff Type">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                      <asp:BoundField DataField="StaffTypeClass" HeaderText="Staff Class">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="StaffStatus" HeaderText="Status">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                    
                    <asp:BoundField DataField="Faculty" HeaderText="Faculty">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                        <%-- <ItemStyle Width="60px" />--%>
                    </asp:BoundField>

                     <asp:BoundField DataField="Dept" HeaderText="Dept">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                    <asp:BoundField DataField="Unit" HeaderText="Unit">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>


                    <asp:BoundField DataField="AppointmentDate" HeaderText="Appointment Date">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                    <asp:BoundField DataField="LastPromotionDate" HeaderText="Promotion Date">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                     <asp:BoundField DataField="Designation" HeaderText="Designation">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>


                     <asp:BoundField DataField="SalaryGroup" HeaderText="Salary Group">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                     <asp:BoundField DataField="GradeLevel" HeaderText="GL">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                     <asp:BoundField DataField="Step" HeaderText="Step">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                     <asp:BoundField DataField="JobStatus" HeaderText="Job Status">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>

                     <asp:BoundField DataField="Duration" HeaderText="Duration">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     </asp:BoundField>


                     <asp:BoundField DataField="TerminationDate" HeaderText="Termination Date">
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





        <div class="row" id="DivGrdAcad" runat="server" style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GrdAcad" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GrdAcad_SelectedIndexChanged" OnRowDataBound="GrdAcad_RowDataBound"
                OnRowDeleting="GrdAcad_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GrdAcad_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                
                    <asp:BoundField DataField="StaffID" HeaderText="StaffID" >
                        <HeaderStyle HorizontalAlign="Left" Width="20px"></HeaderStyle>
                      
                    </asp:BoundField>

                    <asp:BoundField DataField="BursaryID" HeaderText="BursaryID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                            
                    </asp:BoundField>

                    <asp:BoundField DataField="InstitutionName" HeaderText="Institution">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                    
                    </asp:BoundField>


                    <asp:BoundField DataField="Qualification" HeaderText="Qualification">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                       
                    </asp:BoundField>


                    <asp:BoundField DataField="AdmittedDate" HeaderText="Admitted Date" DataFormatString="{0:dd/MM/yyyy}">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                   
                    </asp:BoundField>

                    <asp:BoundField DataField="GraduatedDate" HeaderText="Graduated Date" DataFormatString="{0:dd/MM/yyyy}">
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



        <div class="row" id="DivGrdBank" runat="server" style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GrdBank" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GrdBank_SelectedIndexChanged" OnRowDataBound="GrdBank_RowDataBound"
                OnRowDeleting="GrdBank_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GrdBank_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                
                    <asp:BoundField DataField="StaffID" HeaderText="StaffID" >
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                                          </asp:BoundField>


                    <asp:BoundField DataField="BursaryID" HeaderText="BursaryID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                      
                    </asp:BoundField>

                    <asp:BoundField DataField="BankName" HeaderText="Bank">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                    
                    </asp:BoundField>


                    <asp:BoundField DataField="AccountName" HeaderText="Account Name">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                                         </asp:BoundField>


                    <asp:BoundField DataField="AccountNo" HeaderText="Account No">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                 
                    </asp:BoundField>

                    <asp:BoundField DataField="SortCode" HeaderText="Sort Code">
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



        <div class="row" id="DivGrdPension" runat="server"  style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GrdPension" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GrdPension_SelectedIndexChanged" OnRowDataBound="GrdPension_RowDataBound"
                OnRowDeleting="GrdPension_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GrdPension_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                
                    <asp:BoundField DataField="StaffID" HeaderText="StaffID" >
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>
                 
                    </asp:BoundField>
                    <asp:BoundField DataField="BursaryID" HeaderText="BursaryID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                    
                    </asp:BoundField>

                    <asp:BoundField DataField="PFA" HeaderText="PFA">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                      
                    </asp:BoundField>


                    <asp:BoundField DataField="PinNumber" HeaderText="Pin Number">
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


        <div class="row" id="DivGrdNextofKin" runat="server" style="position:relative; margin-top:1%; left:1%">

            <asp:GridView ID="GrdNextofKin" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="CornflowerBlue" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                Font-Names="Arial" Font-Size="10pt" ForeColor="#333333" GridLines="None"
                Style="z-index: 100; left: 2%; position: relative; top: 0px; width: 100%"  Width="100%"
                Font-Overline="False" HorizontalAlign="Left" ShowHeaderWhenEmpty="True" EmptyDataText="No records Found in the Table"
                OnSelectedIndexChanged="GrdNextofKin_SelectedIndexChanged" OnRowDataBound="GrdNextofKin_RowDataBound"
                OnRowDeleting="GrdNextofKin_RowDeleting" AllowPaging="true" PageSize="50" OnPageIndexChanging="GrdNextofKin_PageIndexChanging">


                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                
                    <asp:BoundField DataField="StaffID" HeaderText="StaffID" >
                        <HeaderStyle HorizontalAlign="Left" Width="20px"></HeaderStyle>
                      
                    </asp:BoundField>
                    <asp:BoundField DataField="BursaryID" HeaderText="BursaryID">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                      
                    </asp:BoundField>

                    <asp:BoundField DataField="NextofKinName" HeaderText="Next of Kin">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                       
                    </asp:BoundField>


                    <asp:BoundField DataField="Address" HeaderText="Address">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                     
                    </asp:BoundField>


                    <asp:BoundField DataField="PhoneNumber" HeaderText="Phone">
                        <HeaderStyle HorizontalAlign="Left" Width="100px"></HeaderStyle>

                       
                    </asp:BoundField>

                    <asp:BoundField DataField="Relationship" HeaderText="Relationship">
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

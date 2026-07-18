<%@ Page Title="Employee Tab" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"  Language="C#" AutoEventWireup="true" CodeBehind="EmployeeTab.aspx.cs" Inherits="PayrollManager.EmployeeTab" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

     <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

        <div id="tabs" role="tabpanel" style="height:100%">
        <asp:HiddenField runat="server"  ID="tab_index" Value="0"  />
               <ul class="nav nav-tabs responsive" role="tablist" >
                <li><a runat="server" href="#tabs-1" aria-controls="tabs-1" class="btn btn-default btn-primary" role="tab" data-toggle="tab">Employee Data</a> </li>
                   <li><a runat="server" href ="#tabs-2" aria-controls="tabs-2" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Academics Background</a> </li>
                <li><a runat="server" href ="#tabs-3" aria-controls="tabs-3" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Bank Detail</a> </li>
                    <li><a runat="server" href ="#tabs-4" aria-controls="tabs-4" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Pension Detail</a> </li>
                   <li><a runat="server" href ="#tabs-5" aria-controls="tabs-5" class="btn btn-default btn-primary"  role="tab" data-toggle="tab">Next of Kin</a> </li>
            </ul>
                  <div class="tab-content" >

               

            <div id="tabs-1" role="tabpanel" class="tab-pane">

                   <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                     <ContentTemplate>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="ddltitle" style="float:right">Title:</label>
      </div> 
      <div class="col-sm-2">
       <asp:DropDownList ID="ddltitle" runat="server"  CssClass ="form-control">
           <asp:ListItem Enabled ="true" Value="0" Text ="Select Title" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="1" Text ="Miss" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Mr" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Mrs" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Dr" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Prof" ></asp:ListItem>
       </asp:DropDownList>
        
      </div>

      <div class="col-sm-2" >
           <label for="txtstaffid" style="float:right">Staff ID:</label>
      </div> 
      <div class="col-sm-2">
       <input type="text" class="form-control" id="txtstaffid" runat="server" />
           </div>

            <div class="col-sm-2" >
           <label for="txtfirstname" style="float:right">First Name:</label>
      </div> 
            <div class="col-sm-2">
       <input type="text" class="form-control" id="txtfirstname" runat="server" />
           </div>



            </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="txtmiddlename" style="float:right">Middle Name:</label>
      </div> 
      <div class="col-sm-2">
        <input type="text" class="form-control" id="txtmiddlename" runat="server" />
        
      </div>

      <div class="col-sm-2" >
           <label for="txtlastname" style="float:right">Last Name:</label>
      </div> 
      <div class="col-sm-2">
       <input type="text" class="form-control" id="txtlastname" runat="server" />
           </div>

            <div class="col-sm-1" style="position:relative;   left:3%" >
           <label for="txtdateofbirth" style="float:right">D.O.B:</label>
      </div> 
            <div class="col-sm-3" style="position:relative;   left:3%">
       <input type="date" class="form-control" id="txtdateofbirth" runat="server" />
           </div>



            </div>


                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="txtage" style="float:right">Age:</label>
      </div> 
      <div class="col-sm-2">
          <input type="text" class="form-control" id="txtage" runat="server"  onclick="GetAge()" readonly="readonly" />
          
        
      </div>

      <div class="col-sm-2" >
           <label for="txtphonenumber" style="float:right">Phone Number:</label>
      </div> 
      <div class="col-sm-2">
       <input type="tel"  class="form-control" id="txtphonenumber" runat="server" />
           </div>

            <div class="col-sm-1" style="position:relative;   left:3%">
           <label for="txtemail" style="float:right">Email:</label>
      </div> 
            <div class="col-sm-3" style="position:relative;   left:3%">
       <input type="email" class="form-control" id="txtemail" runat="server" />
           </div>



            </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="txtcontact" style="float:right">Contact Address:</label>
      </div> 
      <div class="col-sm-2">
      <textarea class="form-control" id="txtcontact" runat="server"  ></textarea>
             </div>

      <div class="col-sm-2" >
           <label for="ddlgender" style="float:right">Gender:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlgender" runat="server"  CssClass ="form-control">
           <asp:ListItem Enabled ="true" Value="0" Text ="Select Gender" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="1" Text ="Male" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Female" ></asp:ListItem>
                  </asp:DropDownList>
           </div>

            <div class="col-sm-2" >
           <label for="ddlmaritalstatus" style="float:right">Marital Status:</label>
      </div> 
            <div class="col-sm-2">
        <asp:DropDownList ID="ddlmaritalstatus" runat="server"  CssClass ="form-control">
           <asp:ListItem Enabled ="true" Value="0" Text ="Select Status" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="1" Text ="Single" ></asp:ListItem>
           <asp:ListItem Enabled ="true" Value="2" Text ="Married" ></asp:ListItem>
            <asp:ListItem Enabled ="true" Value="3" Text ="Divorce" ></asp:ListItem>
                  </asp:DropDownList>
           </div>

            </div>


                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="ddlstateoforigin" style="float:right">State of Origin:</label>
      </div> 
      <div class="col-sm-2">
        <asp:DropDownList ID="ddlstateoforigin" runat="server"  AutoPostBack="true"     OnSelectedIndexChanged="ddlstateoforigin_SelectedIndexChanged"  CssClass="form-control">
                    </asp:DropDownList>
             </div>

      <div class="col-sm-2" >
           <label for="ddllocalgovt" style="float:right">Local Govt:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddllocalgovt" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

                         </div>


                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="ddlfaculty" style="float:right">Faculty:</label>
      </div> 
      <div class="col-sm-2">
        <asp:DropDownList ID="ddlfaculty" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged"  CssClass="form-control" Width="77%">
                    </asp:DropDownList>
        
      </div>

      <div class="col-sm-2" >
           <label for="ddlDept" style="float:right">Department:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlDept" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDept_SelectedIndexChanged"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

        <div class="col-sm-2" >
           <label for="ddlunit" style="float:right">Unit:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlunit" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

                         </div>


                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="ddlstafftype" style="float:right">Staff Type:</label>
      </div> 
      <div class="col-sm-2">
        <asp:DropDownList ID="ddlstafftype" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlstafftype_SelectedIndexChanged"  CssClass="form-control">
                    </asp:DropDownList>
        
      </div>

      <div class="col-sm-2" >
           <label for="ddlstafftypeclass" style="float:right">Staff Type Class:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlstafftypeclass" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlstafftypeclass_SelectedIndexChanged"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

        <div class="col-sm-2" >
           <label for="ddlstaffstatus" style="float:right">Staff Status:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlstaffstatus" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

                         </div>




                <div class="row" style="position:relative; margin-top:1%;  left:0%">
      <div class="col-sm-2" >
           <label for="ddldesg" style="float:right">Designation:</label>
      </div> 
      <div class="col-sm-2">
        <asp:DropDownList ID="ddldesg" runat="server"  CssClass="form-control">
                    </asp:DropDownList>
        
      </div>

      <div class="col-sm-2" >
           <label for="ddlsalary" style="float:right">Salary Group:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlsalary" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

        <div class="col-sm-2" >
           <label for="ddlgrade" style="float:right">Grade Level:</label>
      </div> 
      <div class="col-sm-2">
           <asp:DropDownList ID="ddlgrade" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
           </div>

                         </div>





                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                    <div class="col-sm-2" >
           <label for="ddlstep" style="float:right">Step:</label>
      </div> 
      <div class="col-sm-2">
        <asp:DropDownList ID="ddlstep" runat="server"  CssClass="form-control">
                    </asp:DropDownList>
        
      </div>


                    <div class="col-sm-2" >
                           <label for="ddlJobStatus" style="float:right">Employee Status:</label>
       
      </div> 
      <div class="col-sm-2">

           <asp:DropDownList ID="ddlJobStatus" runat="server"  CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlJobStatus_SelectedIndexChanged">
                    </asp:DropDownList>
                 
      </div>

      <div class="col-sm-2" >

          <label for="txtjobduration" style="float:right">Duration:</label>

        
      </div> 
      <div class="col-sm-2">
            <input type="text" id="txtjobduration" runat="server" class="form-control" placeholder="Months"  />
          
        
           </div>

                </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                    <div class="col-sm-1">

                          <label for="txtappointmentdate" style="float:right">Appointment Date:</label>
                  
                    </div>

                     <div class="col-sm-3">

                      <input type="date" id="txtappointmentdate" runat="server" class="form-control" />

                      
                         
                         </div>

                     <div class="col-sm-1">

                    <label for="txtterminationdate" style="float:right">Termination Date:</label>


                        
                   
                    </div>

                     <div class="col-sm-3">

                  
                            <input type="date" id="txtterminationdate" runat="server" class="form-control" />



                         
                         </div>


                    <div class="col-sm-1">

                                           
                      <label for="txtpromoteddate" style="float:right">Last Promoted Date:</label>
                    </div>

                     <div class="col-sm-3">

                        <input type="date" id="txtpromoteddate" runat="server" class="form-control" />
                         
                         </div>

                </div>


                            </ContentTemplate>
             
                            </asp:UpdatePanel>
              
                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                     <div class="col-sm-3"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnSaveEmployee" runat="server" CssClass=" btn  btn-primary " Text="Save Employee"  OnClick="btnSaveEmployee_Click"  />
                                   
                         </div>
                    </div>

                
                <div class ="row"  style="position:relative; margin-top:1%;  left:1%">
        
                <table id="table3"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                             
                                               <th>Staff ID</th>
                                                 <th>Staff Code</th>
												 <th>First Name</th>
                                                <th>Last Name</th>
                                                <th>Gender</th>
                                                <th> Phone Number</th>
                                                <th>Staff Status</th>
                                                <th >#</th>
                                          <%--  <th >#</th>--%>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>


            </div>



            <div id="tabs-2"  role="tabpanel" class="tab-pane">

                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                     <div class="col-sm-2">
                    <label for="txtacadstaffcode" style="float:right">Staff Code:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtacadstaffcode"  class="form-control" />
                   </div>


                    <div class="col-sm-2">
                    <label for="txtacadstaffid" style="float:right">Staff ID:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtacadstaffid"  class="form-control" />
                   </div>

                   
                    </div>



                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                     <div class="col-sm-2">
                    <label for="txtschoolname" style="float:right">School Name:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtschoolname" class="form-control" />
                   </div>


                    <div class="col-sm-2">
                    <label for="txtadmitteddate" style="float:right">Admitted Date:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="date" runat="server" id="txtadmitteddate" class="form-control" />
                   </div>

                    
                    </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                    <div class="col-sm-2">
                    <label for="txtgraduateddate" style="float:right">Graduated Date:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="date" runat="server" id="txtgraduateddate" class="form-control" />
                   </div>


                    <div class="col-sm-2">
                    <label for="txtqualification" style="float:right">Qualification:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtqualification" class="form-control" />
                   </div>
                </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                    <div class="col-sm-4"></div>
                     <div class="col-sm-6">
                    <asp:Button ID="btnSaveAcademics" runat="server" CssClass=" btn  btn-primary" Text="Save Academics"  OnClick="btnSaveAcademics_Click"      />
                                    </div>
                    </div>


                <div class ="row">
        
                <table id="table"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                             
                                               <th>Staff ID</th>
                                                  <th>Staff Code</th>
												 <th>Institution Name</th>
                                                <th>Qualification</th>
                                                <th>Admitted Date</th>
                                                <th>Graduated Date</th>
											<th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>


            <div id="tabs-3"  role="tabpanel" class="tab-pane">

                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                      <div class="col-sm-2">
                    <label for="txtbankstaffcode" style="float:right">Staff Code:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtbankstaffcode"  class="form-control" />
                   </div>


                    <div class="col-sm-2">
                    <label for="txtbankstaffid" style="float:right">Staff ID:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtbankstaffid"  class="form-control" />
                   </div>

                   

                    </div>



                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                     <div class="col-sm-2">
                    <label for="ddlbankname" style="float:right">Bank Name:</label>
                      </div> 

                 <div class="col-sm-4">
                <asp:DropDownList ID="ddlbankname" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
                   </div>


                    <div class="col-sm-2">
                    <label for="txtaccountname" style="float:right">Account Name:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtaccountname" class="form-control" />
                   </div>

                   

                    </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                     <div class="col-sm-2">
                    <label for="txtaccountno" style="float:right">Account No:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtaccountno" class="form-control" />
                   </div>

                    <div class="col-sm-2">
                    <label for="txtsortcode" style="float:right">Sort Code:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtsortcode" class="form-control" />
                   </div>
                </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                      <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnSaveBank" runat="server" CssClass=" btn  btn-primary" Text="Save Bank"  OnClick="btnSaveBank_Click"      />
                                    </div>
                    </div>


                <div class ="row">
        
                <table id="table1"  class="table  table-hover  table-striped" >
                                       <thead>
                                            <tr>
                                             
                                               <th>Staff ID</th>
                                                 <th>Staff Code</th>
												 <th>Bank Name</th>
                                                <th>Account Name</th>
                                                <th>Account No</th>
                                                <th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>


                      <div id="tabs-4"  role="tabpanel" class="tab-pane">

                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                      <div class="col-sm-2">
                    <label for="txtpensionstaffcode" style="float:right">Staff Code:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtpensionstaffcode"  class="form-control" />
                   </div>

                    <div class="col-sm-2">
                    <label for="txtpensionstaffid" style="float:right">Staff ID:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtpensionstaffid" class="form-control" />
                   </div>


                    </div>



                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                    
                    <div class="col-sm-2">
                    <label for="ddlpfa" style="float:right">PFA:</label>
                      </div> 

                 <div class="col-sm-4">
<%--                <input type="text" runat="server" id="txtpfa" class="form-control" />--%>
                        <asp:DropDownList ID="ddlpfa" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
        
                   </div>


                    <div class="col-sm-2">
                    <label for="txtpin" style="float:right">Pen. Number:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtpin" class="form-control" />
                   </div>

                     

                 

                    </div>

                

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                      <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnSavePension" runat="server" CssClass=" btn  btn-primary" Text="Save Pension"  OnClick="btnSavePension_Click"      />
                                    </div>
                    </div>


                <div class ="row" style="position:relative; margin-top:2%;  left:1%">
        
                <table id="tablePension"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                             
                                               <th>Staff ID</th>
                                                 <th>Staff Code</th>
												 <th>PFA</th>
                                                 <th>PIN</th>
                                                <th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>
                      
            <div id="tabs-5"  role="tabpanel" class="tab-pane">

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                      <div class="col-sm-2">
                    <label for="txtnextofkinstaffcode" style="float:right">Staff Code:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtnextofkinstaffcode"  class="form-control" />
                   </div>


                    <div class="col-sm-2">
                    <label for="txtnextofkinstaffid" style="float:right">Staff ID:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="text" runat="server" id="txtnextofkinstaffid"  class="form-control" />
                   </div>

                    

                    </div>



                <div class="row" style="position:relative; margin-top:1%;  left:0%">

                    <div class="col-sm-2">
                    <label for="txtnextofkinname" style="float:right"> Name:</label>
                      </div> 

                 <div class="col-sm-4">
                        <input type="text" runat="server" id="txtnextofkinname" class="form-control"  />
             
        
                   </div>
                    <div class="col-sm-2">
                    <label for="txtnextofkinphone" style="float:right">Phone Number:</label>
                      </div> 

                 <div class="col-sm-4">
                 <input type="tel" runat="server" id="txtnextofkinphone" class="form-control" />
                   </div>

                   
                    </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                    <div class="col-sm-2">
                    <label for="txtnextofkinaddress" style="float:right">Address:</label>
                      </div> 

                 <div class="col-sm-4">
                     <textarea runat="server" id="txtnextofkinaddress" class="form-control"></textarea>
                 
                   </div>

                     <div class="col-sm-2">
                    <label for="ddlrelationship" style="float:right">Relationship:</label>
                      </div> 

                 <div class="col-sm-4">
                 <asp:DropDownList ID="ddlrelationship" runat="server"   CssClass="form-control">
                    </asp:DropDownList>
                   </div>


                </div>

                <div class="row" style="position:relative; margin-top:1%;  left:0%">
                    <div class="col-sm-4"></div>
                    <div class="col-sm-6">
                    <asp:Button ID="btnSaveNextofKin" runat="server" CssClass="btn  btn-primary" Text="Save"  OnClick="btnSaveNextofKin_Click"    />
                                    </div>
                    </div>


                <div class ="row">
        
                <table id="table2"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                             
                                               <th>Staff ID</th>
                                                 <th>Staff Code</th>
												 <th> Name</th>
                                                <th> Phone Number</th>
                                                <th>Relationship</th>
                                                <th >#</th>
                                            <th >#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         

     </div>

            </div>


                      </div>
            </div> 















  
                                          
     <%-- <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />--%>
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="Staffid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editlocalgovt" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editdept" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editunit" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="editstafftypeclass" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="editdesg" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="editsalary" />
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffacadbackid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffbankid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffnextid" />
        <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffpensionid" />
          <asp:HiddenField runat="server" ClientIDMode="Static" ID="Bursaryid" />
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
            <asp:HiddenField runat="server" ClientIDMode="Static" ID="staffcodeid" />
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

     <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/jquery-1.11.3.js"></script>
   
    <script src="js/jquery-ui.js"></script> 
    <script src="Scripts/EmployeeTab.js"></script>

    <script type="text/javascript">
      //  this one is working
      



        var value = document.getElementById("selected_tab").value;

        $(function () {
            $("#tabs").tabs({

                active: value

            });


        });




      


      

      

     
    </script>
    
</asp:Content>
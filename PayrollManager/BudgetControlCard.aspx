<%@ Page Language="C#"  Title="Budget Control Card" MasterPageFile="~/Site.Master" EnableEventValidation="false" ClientIDMode="Static"  AutoEventWireup="true"  CodeBehind="BudgetControlCard.aspx.cs" Inherits="PayrollManager.BudgetControlCard" %>


<%--<%@ Register Assembly="Stimulsoft.Report.WebDesign" Namespace="Stimulsoft.Report.Web" TagPrefix="cc2" %>--%>

<%@ Register Assembly="Stimulsoft.Report.Web" Namespace="Stimulsoft.Report.Web" TagPrefix="cc1" %>


<asp:Content ContentPlaceHolderID ="MainContent"   runat ="server" >


    <style>
body {font-family: Arial, Helvetica, sans-serif; overflow:auto  }
* {box-sizing: border-box;}

/* Button used to open the contact form - fixed at the bottom of the page */
/*.open-button {
  background-color: #555;
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  opacity: 0.8;
  position: fixed;
  bottom: 23px;
  right: 28px;
  width: 280px;
}*/

/* The popup form - hidden by default */
.form-popup {
  display: none;
  position: fixed;
  bottom: 0;
 
  border: 3px solid transparent;
  z-index: 9;
}

/* Add styles to the form container */
.form-container {
  max-width: 700px;
  padding: 10px;
  background-color: white;
 
}

/* Full-width input fields 
/*.form-container input[type=text], .form-container input[type=password] {
  width: 100%;
  padding: 15px;
  margin: 5px 0 22px 0;
  border: none;
  background: #f1f1f1;
}*/

/* When the inputs get focus, do something */
.form-container input[type=text]:focus, .form-container input[type=password]:focus {
  background-color: #ddd;
  outline: none;
}

/*/* Set a style for the submit/login button */
/*.form-container .btn {
 
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  width: 100%;
  margin-bottom:10px;
  opacity: 0.8;}*/


/* Add a red background color to the cancel button */
.form-container .cancel {
  background-color: red;
}

/* Add some hover effects to buttons */
.form-container .btn:hover, .open-button:hover {
  opacity: 1;
}
</style>

       <div class="row" style=" height:600px;margin:0px 5em ">
    <div class="row">
          <h1 style ="text-align :center; margin-top :-40px "><%: Page.Title %></h1>
          </div>
           <asp:ScriptManager ID="scriptmanager1" runat="server" EnablePartialRendering="true">  
            </asp:ScriptManager> 
           <asp:UpdatePanel ID="updatepnl" runat="server" UpdateMode="Conditional">  
               <ContentTemplate>

            <div class ="row" id="ViewDiv" runat ="server" >
                <div class="col-md-3">
        <a class="btn btn-primary btn-block" style="position : relative;   color: white " onclick ="openForm()" >Budget Control Card</a>
           </div>
                     </div>


      <div class ="row">
        
          <cc1:StiWebViewer Style=" position:relative; left:2%;top:1px" ID="StiWebViewer1" runat="server" Width="100%" Height="500px" RenderMode="AjaxWithCache"  ScrollBarsMode="true" ExcelUseOnePageHeaderAndFooter="true" BorderColor="White"  BackColor="White"  />
<%--          <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
          </div> 

                 
      
           <div class="form-popup" id="myForm" style="position: relative; margin-top: 5px">
               <div class="row">
                   <div class="col-sm-3">
                       <label for="ddlbudgetyear" style="float: right">Budget Year :</label>
                   </div>

                   <div class="col-sm-3">
                       <asp:DropDownList ID="ddlbudgetyear" runat="server" CssClass="form-control">
                       </asp:DropDownList>
                   </div>


                   <div class="col-sm-3">
                       <label for="ddlbudgetoption" style="float: right">Budget Option:</label>
                   </div>

                   <div class="col-sm-3">
                       <asp:DropDownList ID="ddlbudgetoption" runat="server" CssClass="form-control">
                       </asp:DropDownList>
                   </div>

               </div>

               <div class="row">
                   <div class="col-sm-3">
                       <label for="ddlfaculty" style="float: right">Faculty :</label>
                   </div>
                   
                   <div class="col-sm-3">
                        
                       <asp:DropDownList ID="ddlfaculty" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged">
                       </asp:DropDownList>
                   </div>


                   <div class="col-sm-3">
                       <label for="ddlDept" style="float: right">Dept:</label>
                   </div>

                   <div class="col-sm-3">
                       <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-control">
                       </asp:DropDownList>
                   </div>

               </div>

               <div class="row">
                  
                   <div class="col-sm-3">
                       <label for="txtdatefrom" style="float: right">Date from:</label>
                   </div>

                   <div class="col-sm-3">
                       <input type="date" runat="server" id="txtdatefrom" class="form-control" />
 
                   </div>

                    <div class="col-sm-3">
                       <label for="txtdateto" style="float: right"> To Date:</label>
                   </div>

                   <div class="col-sm-3">
                       <input type="date" runat="server" id="txtdateto" class="form-control" />
 
                   </div>

               </div>

               <div class="row">
                    <div class="col-sm-3">
                       <label for="ddlacctcode" style="float: right">Account Code:</label>
                   </div>

                   <div class="col-sm-3">
                       <asp:DropDownList ID="ddlacctcode" runat="server" CssClass="form-control">
                       </asp:DropDownList>
                   </div>

               </div>
               <br />
               <div class="row">
                <div class="col-sm-6">
                    <asp:Button ID="btnPreview" runat="server" CssClass="btn btn-default btn-primary; floatright" Text="Preview" OnClick="btnPreview_Click" BackColor="CornflowerBlue" Font-Bold="True" ForeColor="White" />
                </div>
                <div class="col-sm-6">
                    <input type="button" class="btn btn-block btn-danger" value="Close" style="float: left; width: 70px" onclick="closeForm()" />
                </div>

            </div>


            </div>





           </div>

                </ContentTemplate>
               <Triggers>
                   <asp:AsyncPostBackTrigger ControlID="ddlfaculty" EventName="SelectedIndexChanged" />
               </Triggers>  
                </asp:UpdatePanel>  
           </div> 
       <script type="text/javascript">


           function openForm()
           {
              document.getElementById("myForm").style.display = "block";
          }

         function closeForm()
           {
              document.getElementById("myForm").style.display = "none";
          }
             
         function getvalues()
         {
             var mUrl = location.href;
             var params = new URL(mUrl).searchParams;
             var ReportName = params.get("ReportName");

         }

           </script>

</asp:Content>
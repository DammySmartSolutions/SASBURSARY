<%@ Page Language="C#"  Title="Employees List by Date" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile ="~/Site.Master" AutoEventWireup="true" CodeBehind="rptEmployeelistbyDate.aspx.cs" Inherits="PayrollManager.rptEmployeelistbyDate" %>

<%--<%@ Register Assembly="Stimulsoft.Report.WebDesign" Namespace="Stimulsoft.Report.Web" TagPrefix="cc2" %>--%>

<%@ Register Assembly="Stimulsoft.Report.Web" Namespace="Stimulsoft.Report.Web" TagPrefix="cc1" %>


<asp:Content ContentPlaceHolderID ="MainContent"   runat ="server" >

     <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />

               <div class="row" style="position:relative; margin-top:1%; left:1%">
  
          
            <div class="col-sm-2">
                <label for="txtstartdate" style="float: right">Start Date :</label>
            </div>

            <div class="col-sm-3">
                <input type="date" id="txtstartdate" runat="server" class="form-control" />

            </div>
                     </div>

         <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-2">
                <label for="txtenddate" style="float: right">End Date:</label>
            </div>
            <div class="col-md-3">
                <input type="date" id="txtenddate" runat="server" class="form-control" />

            </div>
        </div>

         <div class="row" style="position:relative; margin-top:1%; left:1%">
              <div class="col-sm-2"></div>
              <div class="col-sm-3">
            <asp:Button ID="btnPreview" Text="Preview" CssClass="btn btn-primary" runat="server" OnClick="btnPreview_Click" />
              

              
            </div>
              

        </div>



      <div class ="row">
        
          <cc1:StiWebViewer  ID="StiWebViewer1" runat="server" RenderMode="AjaxWithCache"   />
<%--          <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
          </div> 

                 
       

    <%--<div class="form-popup" id="myForm" style ="position:relative; margin-top:5px">
        <div class="row">
            <div class="col-sm-2">
                <label for="txtstartdate" style="float: right">Start Date :</label>
            </div>

            <div class="col-sm-3">
                <input type="date" id="txtstartdate" runat="server" class="form-control" />

            </div>


        </div>
        <div class="row">
             <div class="col-sm-2">
                <label for="txtstaffcode" style="float: right">End Date:</label>
            </div>
            <div class="col-md-3">
                <input type="date" id="txtenddate" runat="server" class="form-control" />

            </div>
        </div>
        <br /> 
        <%--<div class="row">
              <div class="col-sm-2">
            <asp:Button ID="btnPreview" Text="Preview" CssClass="btn btn-primary" runat="server" OnClick="btnPreview_Click" />
<%--         <input type="submit" class="btn btn-block  btn-primary" onclick="getvalues()" onserverclick="btnPreview_ServerClick"   value="Preview" style="float:right " runat ="server"  id="btnPreview" />--%>
              

              
         
            <%--  <div class="col-sm-2">
                   <input type="button" class="btn btn-block btn-danger" value="Close" onclick="closeForm()"  />
                  </div> --%>

     

      

     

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
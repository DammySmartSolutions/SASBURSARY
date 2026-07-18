<%@ Page Language="C#" Title="View Termination List" MasterPageFile="~/Site.Master" ClientIDMode="Static" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="rptTerminationList.aspx.cs" Inherits="PayrollManager.rptTerminationList" %>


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

            <div class ="row" id="ViewDiv" runat ="server" style="position:relative; margin-top:1%; left:1%" >
                <div class="col-sm-3">

      <input type="submit" class="btn btn-block  btn-primary" onclick="getvalues()" onserverclick="btnpreview_ServerClick"  value="View Terminated Appointment" runat ="server"  id="btnpreview" />
              

                </div>
                     </div>


      <div class ="row"  >
        
          <cc1:StiWebViewer  ID="StiWebViewer1" runat="server"  RenderMode="AjaxWithCache"   />
<%--          <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
          </div> 

                 
       

    <%--<div class="form-popup" id="myForm" style ="position:relative; margin-top:5px">
        <div class="row">
            <div class="col-md-2">
                <label for="txtmonth" style="float: right">Month and Year :</label>
            </div>

            <div class="col-md-3">
                <input type="month" id="txtmonth" runat="server" class="form-control" />

            </div>


        </div>
        
        <br /> 
        <div class="row">
              <div class="col-md-2">

        <%-- <input type="submit" class="btn btn-block  btn-primary" onclick="getvalues()" onserverclick="btnPreview_ServerClick"   value="Preview" style="float:right " runat ="server"  id="btnPreview" />
              --%>

              
           
              <%--<div class="col-md-2">
                   <input type="button" class="btn btn-block btn-danger" value="Close" onclick="closeForm()"  />
                  </div> 

        </div>--%>
     

      

     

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

           </div>
</asp:Content>
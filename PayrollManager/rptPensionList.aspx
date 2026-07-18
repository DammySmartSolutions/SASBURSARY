<%@ Page Language="C#" Title="Pension Report" MasterPageFile="~/Site.Master" ClientIDMode="Static" AutoEventWireup="true" CodeBehind="rptPensionList.aspx.cs" Inherits="PayrollManager.rptPensionList" %>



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
                <label for="txtmonth" style="float: right">Month and Year :</label>
            </div>

            <div class="col-sm-3">
                <input type="month" id="txtmonth" runat="server" class="form-control" />

            </div>


        </div>
        <div class="row" style="position:relative; margin-top:1%; left:1%">
             <div class="col-sm-2">
                <label for="ddlPension" style="float: right">Deductions:</label>
            </div>
            <div class="col-sm-3">
                   <asp:DropDownList ID="ddlPension" runat="server" CssClass="form-control">
                </asp:DropDownList>

            </div>
        </div>
       
        <div class="row" style="position:relative; margin-top:1%; left:1%">
            <div class="col-sm-2"></div>
              <div class="col-sm-3">

         <input type="submit" class="btn  btn-primary" onclick="getvalues()" onserverclick="btnPreview_ServerClick"  value="Preview"  runat ="server"  id="btnPreview" />
              

              
            </div>
              <div class="col-sm-2">
                  </div> 

     

      

     

      </div>



      <div class ="row">
        
          <cc1:StiWebViewer  ID="StiWebViewer1" runat="server" RenderMode="AjaxWithCache"    />
<%--          <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
          </div> 

                 
       

    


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
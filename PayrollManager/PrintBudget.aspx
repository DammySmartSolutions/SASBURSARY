<%@ Page Language="C#" Title="Print Budget" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile ="~/Site.Master"      AutoEventWireup="true" CodeBehind="PrintBudget.aspx.cs" Inherits="PayrollManager.PrintBudget" %>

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
                <label for="ddlYear" style="float: right">Year:</label>
            </div>

            <div class="col-sm-3">
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control"></asp:DropDownList>

            </div>


       
           
              <div class="col-sm-3"  style="position:relative; left:-7%">

         <input type="submit" class="btn  btn-primary" onclick="getvalues()" onserverclick="btnPreview_ServerClick"  value="Preview" style=" width:70%" runat ="server"  id="btnPreview" />
              

              
            </div>
               

    
     

      

     

      </div>

      <div class ="row" >
        
          <cc1:StiWebViewer ID="StiWebViewer1" runat="server"  RenderMode="AjaxWithCache"    />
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
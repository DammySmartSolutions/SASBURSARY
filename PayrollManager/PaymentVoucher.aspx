<%@ Page Language="C#"  Title="Payment Voucher" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile ="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentVoucher.aspx.cs" Inherits="PayrollManager.PaymentVoucher" %>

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

            
    
        <div class="row" style="position:relative; margin-top:1%; left:0%">
            <div class="col-sm-2">
                <label for="ddllpo" style="float: right">LPO Number:</label>
            </div>

            <div class="col-sm-3">
                   <asp:DropDownList ID="ddllpo" runat="server"  CssClass ="form-control"> </asp:DropDownList>

            </div>


        </div>
        
      
        <div class="row" style="position:relative; margin-top:1%; left:0%">
              <div class="col-sm-2"></div>
              <div class="col-sm-3">
            <asp:Button ID="btnPreview" Text="Print" CssClass="btn btn-primary " runat="server" OnClick="btnPreview_Click"/>
<%--         <input type="submit" class="btn btn-block  btn-primary" onclick="getvalues()" onserverclick="btnPreview_ServerClick"   value="Preview" style="float:right " runat ="server"  id="btnPreview" />--%>
              

              
            </div>
              

        </div>
     

      

     









      <div class ="row">
        
          <cc1:StiWebViewer  ID="StiWebViewer1" runat="server" RenderMode="AjaxWithCache"  ExcelUseOnePageHeaderAndFooter="true" BorderColor="White"  BackColor="White"   />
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
<%@ Page Language="C#" Title="Budget Details and Expenditure" MasterPageFile="~/Site.Master" EnableEventValidation="false" ClientIDMode="Static" AutoEventWireup="true" CodeBehind="BudgetDetailsExpenditure.aspx.cs" Inherits="PayrollManager.BudgetDetailsExpenditure" %>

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

                     <div class="row" style="position:relative; margin-top:1%; left:0%">
                        <div class="col-sm-3">
                            <label for="ddlfaculty" style="float: right">Faculty :</label>
                        </div>

                        <div class="col-sm-3">

                            <asp:DropDownList ID="ddlfaculty" Width="77%" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlfaculty_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>


                        <div class="col-sm-3">
                            <label for="ddlDept" style="float: right">Dept:</label>
                        </div>

                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-control" Width="77%">
                            </asp:DropDownList>
                        </div>

                    </div>


            <div class="row" style="position:relative; margin-top:1%; left:0%">

                <div class="col-sm-3">
                    <label for="txtdatefrom" style="float: right">Date from:</label>
                </div>

                <div class="col-sm-3">
                    <input type="date" runat="server" id="txtdatefrom" class="form-control" />

                </div>

                <div class="col-sm-3">
                    <label for="txtdateto" style="float: right">To Date:</label>
                </div>

                <div class="col-sm-3">
                    <input type="date" runat="server" id="txtdateto" class="form-control" />

                </div>

            </div>

            <div class="row" style="position:relative; margin-top:1%; left:0%">
                <div class="col-sm-3">
                </div>

                <div class="col-sm-3">

                    <asp:RadioButton ID="rdncharging" runat="server" Text="Charging Option" CssClass="floatright" GroupName="radio"  />
                </div>
                <div class="col-sm-3">
                    <asp:RadioButton ID="rdnconsolidate" runat="server" Text="Consolidated" CssClass="floatleft" GroupName="radio" />

                </div>

            </div>
            <br />
            <div class="row" style="position:relative; margin-top:1%; left:0%">
              
                  <div class="col-sm-3"></div>
                  <div class="col-sm-3">
                    <asp:Button ID="btnPreview" runat="server" CssClass="btn btn-primary" Text="Preview" OnClick="btnPreview_Click"  />
                </div>
               

            </div>






        </div>

        <div class="row"  style="position:relative; margin-top:-5%; left:20%" >

            <cc1:StiWebViewer  ID="StiWebViewer1" runat="server" Width="100%" Height="500px" RenderMode="AjaxWithCache" ScrollBarsMode="true" ExcelUseOnePageHeaderAndFooter="true" BorderColor="White" BackColor="White" />
<%--            <cc2:StiWebDesigner ID="StiWebDesigner1" runat="server" />--%>
        </div>


        

                    
                <%--</ContentTemplate>

            </asp:UpdatePanel>--%>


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
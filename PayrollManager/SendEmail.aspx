<%@ Page Language="C#"  AutoEventWireup="true" CodeBehind="SendEmail.aspx.cs" Inherits="PayrollManager.SendEmail" Title ="Send Mail" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"  %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
     <div class="content-wrapper"> 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


          <div class="row" style="position:relative; margin-top:1%; left:5%">
            <div class="col-sm-2">
                 <label for="txtsubject" style="float:right">Subject:</label>
            </div>

            <div class="col-sm-3">
                <input type="text" id="txtsubject" runat="server" class="form-control"  />
            </div>
           

            <div class="col-sm-2" style="position:relative;  left:-5%">
                <asp:Button ID="btnsendmail" runat="server" CssClass="btn  btn-primary" Text="Send Mail" OnClick="btnsendmail_Click" />
            </div>

             <div class ="col-sm-3">
                <asp:TextBox ID="txtbody" runat="server" Visible="false" Font-Size="Larger" Font-Bold="True" Font-Names="Times New Roman" ForeColor="White"></asp:TextBox>

            </div>
            </div>


        

      
             
            

    
        
        














  
                                          
    
        
      
           <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
           
        </div>
  
    <link href="js/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-1.11.3.min.js"></script>
 
    <script src="Scripts/jquery-1.10.2.js"></script>
    <script src="js/jquery-ui.js"></script>   
 


    <script type="text/javascript">
     

      
      


      

      

     
    </script>
    
</asp:Content>
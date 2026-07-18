<%@ Page Title="WELCOME PAGE" Language="C#" AutoEventWireup="true" CodeBehind="WelcomePage.aspx.cs" Inherits="PayrollManager.LoginPage" %>




<!DOCTYPE >


<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Login</title>

    <style>

        body 
        {
            background-image: url('../images/bookkeeping.jpg');
            background-repeat: no-repeat;
            background-size: cover;
          
        }


        .rounded-dropdown
        {
    border-radius: 7px; /* Adjust the radius to control the curve */
    border: 1px solid #e5e5e5; /* Specify the border color and style */
    padding: 7px; /* Add padding for better appearance */
   max-height:auto;
  max-width:auto;
        }


    </style>
    

</head>


<body>

    <link rel="stylesheet" type="text/css" href="styles.css" /> 
    <link href="Content/style.css" rel="stylesheet" />
<link href="Content/font-awesome.min.css" rel="stylesheet" />
    <section class="w3l-hotair-form">

      
        <div class="container"  style="align-content:center; left:50%">
            <!-- /form -->
            <div class="workinghny-form-grid" style="align-content:center; left:50%">
                <div class="main-hotair" style="align-content:center; left:10%">
                    <div class="content-wthree " style="align-content:center" >
                
                        <h1 style="color:blue">System Admin Login</h1>
                        <form action="#" runat="server" method="post">
                            <asp:ScriptManager runat="server" EnablePageMethods="true" ID="scriptmanager2"></asp:ScriptManager>

                         <asp:Label id="asplbl" runat="server"  BackColor="Blue" ForeColor="White" Font-Bold="true"  ></asp:Label> <br />
                            <br />
                            
                          <asp:DropDownList ID="ddlcomid" runat="server" CssClass="rounded-dropdown" OnSelectedIndexChanged="ddlcomid_SelectedIndexChanged" Width="80%" ></asp:DropDownList>
                              <br />   <br />
                            
                            <input type="email" runat="server" class="text" name="text" id="txtusername" placeholder="email address" required autofocus/>
                           

                            <input type="password" runat="server" class="password" name="password" id="txtpassword" placeholder="*****" required autofocus/>
                            <button class="btn" type="submit" runat="server" id="btnLoginNow" onserverclick="btnLoginNow_ServerClick">Log In</button>
                           

<%--                            <p class="account" ><a href="ForgotPassword.aspx" style="position:relative; left:-7%">Forgot Password</a></p>--%>

                        </form>


                    </div>
                    <div class="w3l_form align-self">
                        <div class="left_grid_info">
                        
                          
                            <img src="images/Bursary.png" alt="" class="img-fluid" width="200"  height="200"  style="align-content:center"  />
                        </div>
                    </div>
                </div>
            </div>
            <!-- //form -->
        </div>
        <!-- copyright-->
        <div class="copyright text-center">
            <p class="copy-footer-29" style="color:blue">
              &copy; <%=DateTime.Now.Year %> Bursary Management System All rights reserved  <a href="#" style="color:blue"></a>

                <%--  &copy; <%=DateTime.Now.Year %> Result Processing Management System All rights reserved | Developed by <a href="#">#</a>--%>
            </p>
        </div>
        <!-- //copyright-->
    </section>

</body>
</html>
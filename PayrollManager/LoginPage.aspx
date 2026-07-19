<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="LoginPage.aspx.cs"
    Inherits="PayrollManager.WelcomePage" %>

<!DOCTYPE html>

<html lang="en">

<head runat="server">

    <meta charset="utf-8" />

    <meta
        name="viewport"
        content="width=device-width, initial-scale=1" />

    <title>
        Bursary Management System | Login
    </title>

    <link href="Content/font-awesome.min.css" rel="stylesheet" />
    <link href="Content/login.css" rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

<asp:ScriptManager
    ID="scriptmanager2"
    runat="server"
    EnablePageMethods="true">
</asp:ScriptManager>

<div class="overlay">

<div class="login-card">

<!-- =================================== -->
<!-- LEFT PANEL -->
<!-- =================================== -->

<div class="login-panel">

<div class="system-title">

<h1>Welcome Back</h1>

<p>

Sign in to access the

<strong>SASBursary Financial Management Information System</strong>

</p>

</div>

<asp:Panel
    ID="pnlMessage"
    runat="server"
    CssClass="message-panel"
    Visible="false">

<asp:Label
    ID="asplbl"
    runat="server">
</asp:Label>

</asp:Panel>

<!-- EMAIL -->

<div class="input-group">

<i class="fa fa-envelope input-icon"></i>

<input
    runat="server"
    id="txtusername"
    type="email"
    class="form-control"
    placeholder="Email Address"
    autocomplete="username"
    required />

</div>

<!-- PASSWORD -->

<div class="input-group">

<i class="fa fa-lock input-icon"></i>

<input
    runat="server"
    id="txtpassword"
    type="password"
    class="form-control"
    placeholder="Password"
    autocomplete="current-password"
    required />

<span
    id="togglePassword"
    class="password-toggle">

<i
    id="passwordIcon"
    class="fa fa-eye">
</i>

</span>

</div>

<!-- REMEMBER -->

<div class="options-row">

<label>

<input
    type="checkbox"
    id="rememberMe" />

Remember Me

</label>

<a href="ForgotPassword.aspx">

Forgot Password?

</a>

</div>

<!-- LOGIN BUTTON -->

<button

    runat="server"

    id="btnLoginNow"

    type="submit"

    class="login-btn"

    onserverclick="btnLoginNow_ServerClick">

<span id="btnText">

<i class="fa fa-sign-in"></i>

Sign In

</span>

</button>

</div>

<!-- =================================== -->
<!-- RIGHT PANEL -->
<!-- =================================== -->

<div class="branding-panel">

<img

src="images/Bursary.png"

alt="Bursary Logo"

class="logo" />

<h2>

Payroll & Bursary

Management System

</h2>

<p>

Secure Payroll Processing

<br />

Employee Management

<br />

Financial Reporting

</p>

<div class="version">

Version 1.0.0

</div>

</div>

</div>

<footer>

<p>

© <%= DateTime.Now.Year %>

SASBursary Financial Management Information System

</p>

<p>

Designed & Developed by

<strong>OOU ICT </strong>

</p>

</footer>

</div>

</form>

<script>

    const password = document.getElementById("<%=txtpassword.ClientID%>");

    const toggle = document.getElementById("togglePassword");

    const icon = document.getElementById("passwordIcon");

    toggle.onclick = function () {

        if (password.type === "password") {

            password.type = "text";

            icon.classList.remove("fa-eye");

            icon.classList.add("fa-eye-slash");

        }

        else {

            password.type = "password";

            icon.classList.remove("fa-eye-slash");

            icon.classList.add("fa-eye");

        }

    };

    document.getElementById("form1").addEventListener("submit", function () {

        const button = document.getElementById("<%=btnLoginNow.ClientID%>");

    button.disabled = true;

    button.innerHTML = "<i class='fa fa-spinner fa-spin'></i> Signing In...";

});

</script>

</body>

</html>
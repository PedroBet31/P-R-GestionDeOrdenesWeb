<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InicioSesion.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.InicioSesion" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisInicioSesion.css?v=1.0" />
    <asp:Panel ID="PanelLogin" runat="server" CssClass="login-container">
        <div class="login-header">

            <img src="/Images/logo.png" class="login-logo" width="100%" />
            <h1>P & R Gestión</h1>
            <h2>Iniciar Sesión</h2>
        </div>
        <div class="login-form">

            <asp:Label ID="lblCedula" runat="server" Text="Ingrese su cédula:" CssClass="form-label"></asp:Label>
            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-input"></asp:TextBox>
            <br />

            <asp:Label ID="lblCedula2" runat="server" Text="Vuelva a ingresarla:" CssClass="form-label"></asp:Label>
            <asp:TextBox ID="txtCedula2" runat="server" CssClass="form-input"></asp:TextBox>
            <br />

            <asp:Button ID="btnLogin" runat="server" Text="Iniciar Sesión" CssClass="btn-login" OnClick="btnLogin_Click" />
            <br />

            <asp:Label ID="lblMessage" runat="server" CssClass="error-message"></asp:Label>
        </div>
    </asp:Panel>
</asp:Content>


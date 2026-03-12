<%@ Page Title="Buscar Órdenes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PagBuscarOrden.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.PagBuscarOrden" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisOrdenes.css?v=1.0" />

    <asp:Panel ID="PanelBusqueda" runat="server" CssClass="orden-formulario-container">
        <asp:Panel ID="PanelContenido" runat="server" CssClass="orden-formulario">
            <h1>Búsqueda de Órdenes</h1>

            <asp:Label ID="lblMensaje" runat="server" CssClass="error-message"></asp:Label>

            <asp:Panel ID="FilaBusqueda" runat="server" CssClass="form-row">
                <asp:Label ID="lblNumeroOrden" runat="server" Text="Número de Orden:" CssClass="orden-formulario-label"></asp:Label>
                <asp:TextBox ID="txtNumeroOrden" runat="server" CssClass="orden-formulario-input" placeholder="Ingrese el número de orden"></asp:TextBox>
            </asp:Panel>

            <asp:Button ID="btnBuscarOrden" runat="server" Text="Buscar" CssClass="login-button" OnClick="btnBuscarOrden_Click" />
        </asp:Panel>
    </asp:Panel>

    <asp:Panel ID="PanelResultados" runat="server" CssClass="orden-formulario-container" Visible="false">
        <asp:Panel ID="ResultadosContenido" runat="server" CssClass="orden-formulario">
            <h2>Detalles de la Orden</h2>

            <asp:Label ID="lblEstado" runat="server" CssClass="info-message"></asp:Label>
            <asp:Label ID="lblCliente" runat="server" CssClass="orden-formulario-label"></asp:Label>
            <asp:Label ID="lblTecnico" runat="server" CssClass="orden-formulario-label"></asp:Label>
            <asp:Label ID="lblDescripcion" runat="server" CssClass="orden-formulario-label"></asp:Label>

            <asp:Label ID="lblComentarios" runat="server" Text="Comentarios del Técnico:" CssClass="orden-formulario-label"></asp:Label>
            <asp:Panel ID="PanelComentarios" runat="server" CssClass="comentarios-panel">
            </asp:Panel>
        </asp:Panel>
    </asp:Panel>
</asp:Content>


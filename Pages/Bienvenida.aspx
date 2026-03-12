<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bienvenida.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.Bienvenida" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisBienvenida.css" />

    <asp:Panel ID="PanelBienvenida" runat="server" CssClass="bienvenida-container">

        <div class="bienvenida-header">
            <h1>Bienvenido, <asp:Label ID="lblTecnico" runat="server" CssClass="tecnico-nombre"></asp:Label></h1>
            <h2>Resumen de tus Órdenes</h2>
        </div>

        <asp:Panel ID="PanelFiltro" runat="server" CssClass="bienvenida-filtro">
            <asp:Label ID="lblBuscar" runat="server" Text="Buscar órdenes por tu nombre:" CssClass="filtro-label"></asp:Label>
            <asp:TextBox ID="txtNombreTecnico" runat="server" CssClass="filtro-input" placeholder="Nombre del técnico"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn-buscar" OnClick="btnBuscar_Click" />
        </asp:Panel>

        <asp:Panel ID="PanelResultados" runat="server" CssClass="bienvenida-resultados" Visible="false">
            <asp:GridView ID="gvOrdenes" runat="server" CssClass="table" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="NumeroOrden" HeaderText="Número de Orden" />
                    <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha de Creación" DataFormatString="{0:dd/MM/yyyy}" />
                </Columns>
            </asp:GridView>
        </asp:Panel>

        <asp:Label ID="lblMensaje" runat="server" CssClass="error-message"></asp:Label>
    </asp:Panel>
</asp:Content>

<%@ Page Title="Gestión de Órdenes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PagOrden.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.PagOrden" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisOrdenes.css?v=1.0" />

    <asp:Panel ID="PanelFormulario" runat="server" CssClass="orden-formulario-container">
        <asp:Panel ID="PanelContenido" runat="server" CssClass="orden-formulario">

            <asp:Label ID="lblCreado" runat="server" CssClass="success-message"></asp:Label>
            <asp:Label ID="lblEditado" runat="server" CssClass="info-message"></asp:Label>
            <asp:Label ID="lblError" runat="server" CssClass="error-message"></asp:Label>

            <asp:Panel ID="Fila1" runat="server" CssClass="form-row">
                <asp:Label ID="lblCliente" runat="server" Text="Cliente:" CssClass="orden-formulario-label"></asp:Label>
                <asp:DropDownList ID="ddlCliente" runat="server" CssClass="orden-formulario-select"></asp:DropDownList>

                <asp:Label ID="lblTecnico" runat="server" Text="Técnico:" CssClass="orden-formulario-label"></asp:Label>
                <asp:DropDownList ID="ddlTecnico" runat="server" CssClass="orden-formulario-select"></asp:DropDownList>
            </asp:Panel>

            <asp:Panel ID="Fila2" runat="server" CssClass="form-row">
                <asp:Label ID="lblDescripcion" runat="server" Text="Descripción del problema:" CssClass="orden-formulario-label"></asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="orden-formulario-input" TextMode="MultiLine" placeholder="Descripción"></asp:TextBox>
            </asp:Panel>

            <asp:Button ID="btnAgregarOrden" runat="server" Text="Agregar Orden" CssClass="login-button" OnClick="btnAgregarOrden_Click" />
        </asp:Panel>
    </asp:Panel>

    <asp:Panel ID="PanelGridView" runat="server" CssClass="orden-formulario-container">
        <asp:GridView ID="gvOrdenes" runat="server" CssClass="table" AutoGenerateColumns="False"
            OnRowCommand="gvOrdenes_RowCommand" OnRowEditing="gvOrdenes_RowEditing"
            OnRowUpdating="gvOrdenes_RowUpdating" OnRowCancelingEdit="gvOrdenes_RowCancelingEdit">
            <Columns>
                <asp:BoundField DataField="NumeroOrden" HeaderText="Número de Orden" ReadOnly="True" />
                <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha de Creación" ReadOnly="True" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <%# Eval("Estado") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="orden-formulario-select">
                            <asp:ListItem Text="Pendiente" Value="Pendiente"></asp:ListItem>
                            <asp:ListItem Text="En Progreso" Value="En Progreso"></asp:ListItem>
                            <asp:ListItem Text="Completada" Value="Completada"></asp:ListItem>
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Comentarios">
                    <ItemTemplate>
                        <asp:Button ID="btnComentarios" runat="server" CommandName="Comentarios"
                            CommandArgument="<%# Container.DataItemIndex %>" Text="Ver/Agregar" CssClass="btn-action" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="True" />
            </Columns>
        </asp:GridView>
    </asp:Panel>

    <asp:Panel ID="PanelComentarios" runat="server" CssClass="orden-formulario-container" Visible="false">
        <asp:Panel ID="ComentariosContenido" runat="server" CssClass="orden-formulario">
            <h2>Comentarios de la Orden</h2>
            <asp:Label ID="lblNumeroOrdenComentario" runat="server" CssClass="orden-formulario-label"></asp:Label>

            <asp:Panel ID="PanelListaComentarios" runat="server" CssClass="comentarios-panel"></asp:Panel>

            <asp:TextBox ID="txtNuevoComentario" runat="server" CssClass="orden-formulario-input"
                TextMode="MultiLine" placeholder="Ingrese un nuevo comentario"></asp:TextBox>
            <asp:Button ID="btnAgregarComentario" runat="server" Text="Agregar Comentario"
                CssClass="login-button" OnClick="btnAgregarComentario_Click" />
        </asp:Panel>
    </asp:Panel>
</asp:Content>



<%@ Page Title="Gestión de Técnicos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PagTecnico.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.PagTecnico" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisTecnicos.css" />

    <asp:Panel ID="PanelFormulario" runat="server" CssClass="tecnico-formulario-container">
        <asp:Panel ID="PanelContenido" runat="server" CssClass="tecnico-formulario">

            <asp:Label ID="lblCreado" runat="server" CssClass="success-message"></asp:Label>
            <asp:Label ID="lblEditado" runat="server" CssClass="info-message"></asp:Label>
            <asp:Label ID="lblEliminado" runat="server" CssClass="error-message"></asp:Label>

            <asp:Panel ID="Fila1" runat="server" CssClass="form-row">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre:" CssClass="tecnico-formulario-label"></asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="tecnico-formulario-input" placeholder="Nombre"></asp:TextBox>

                <asp:Label ID="lblApellido" runat="server" Text="Apellido:" CssClass="tecnico-formulario-label"></asp:Label>
                <asp:TextBox ID="txtApellido" runat="server" CssClass="tecnico-formulario-input" placeholder="Apellido"></asp:TextBox>

                <asp:Label ID="lblCedula" runat="server" Text="Cédula:" CssClass="tecnico-formulario-label"></asp:Label>
                <asp:TextBox ID="txtCedula" runat="server" CssClass="tecnico-formulario-input" placeholder="Cédula" TextMode="Number"></asp:TextBox>

                <asp:Label ID="lblEspecialidad" runat="server" Text="Especialidad:" CssClass="tecnico-formulario-label"></asp:Label>
                <asp:TextBox ID="txtEspecialidad" runat="server" CssClass="tecnico-formulario-input" placeholder="Especialidad"></asp:TextBox>
            </asp:Panel>

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar Técnico" CssClass="login-button" OnClick="Button2_Click" />
        </asp:Panel>
    </asp:Panel>

    <asp:Panel ID="PanelGridView" runat="server" CssClass="tecnico-formulario-container">
        <asp:GridView ID="gvTecnico" runat="server" CssClass="table"
            AutoGenerateColumns="False" OnRowEditing="gvTecnico_RowEditing"
            OnRowUpdating="gvTecnico_RowUpdating" OnRowCancelingEdit="gvTecnico_RowCancelingEdit"
            OnRowDeleting="gvTecnico_RowDeleting">
            <Columns>
                <asp:TemplateField HeaderText="Nombre" SortExpression="Nombre">
                    <ItemTemplate>
                        <%# Eval("Nombre") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("Nombre") %>' CssClass="tecnico-formulario-input" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Apellido" SortExpression="Apellido">
                    <ItemTemplate>
                        <%# Eval("Apellido") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtApellido" runat="server" Text='<%# Eval("Apellido") %>' CssClass="tecnico-formulario-input" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cédula" SortExpression="Cedula">
                    <ItemTemplate>
                        <%# Eval("Cedula") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Especialidad" SortExpression="Especialidad">
                    <ItemTemplate>
                        <%# Eval("Especialidad") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEspecialidad" runat="server" Text='<%# Eval("Especialidad") %>' CssClass="tecnico-formulario-input" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>

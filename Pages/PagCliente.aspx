<%@ Page Title="Gestión de Clientes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PagCliente.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.PagCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisClientes.css" />

    <asp:Panel ID="PanelFormulario" runat="server" CssClass="cliente-formulario-container">
        <asp:Panel ID="PanelContenido" runat="server" CssClass="cliente-formulario">

            <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false"></asp:Label>
            <asp:Label ID="lblCreado" runat="server" CssClass="success-message"></asp:Label>
            <asp:Label ID="lblEditado" runat="server" CssClass="info-message"></asp:Label>
            <asp:Label ID="lblEliminado" runat="server" CssClass="error-message"></asp:Label>


            <asp:Panel ID="Fila1" runat="server" CssClass="form-row">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="cliente-formulario-input" placeholder="Nombre"></asp:TextBox>

                <asp:Label ID="lblApellido" runat="server" Text="Apellido:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtApellido" runat="server" CssClass="cliente-formulario-input" placeholder="Apellido"></asp:TextBox>

                <asp:Label ID="lblCedula" runat="server" Text="Cédula:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtCedula" runat="server" CssClass="cliente-formulario-input" placeholder="Cédula"></asp:TextBox>
            </asp:Panel>

            <asp:Panel ID="Fila2" runat="server" CssClass="form-row">
                <asp:Label ID="lblDireccion" runat="server" Text="Dirección:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtDireccion" runat="server" CssClass="cliente-formulario-input" placeholder="Dirección"></asp:TextBox>

                <asp:Label ID="lblTelefono" runat="server" Text="Teléfono:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="cliente-formulario-input" placeholder="Teléfono" TextMode="Number"></asp:TextBox>

                <asp:Label ID="lblEmail" runat="server" Text="Email:" CssClass="cliente-formulario-label"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="cliente-formulario-input" placeholder="Email"></asp:TextBox>
            </asp:Panel>


            <asp:Button ID="btnAgregar" runat="server" Text="Agregar Cliente" CssClass="login-button" OnClick="Button1_Click" />
        </asp:Panel>
    </asp:Panel>


    <asp:Panel ID="PanelGridView" runat="server" CssClass="cliente-formulario-container">
        <asp:GridView ID="gvCliente" runat="server" CssClass="table"
            AutoGenerateColumns="False" OnRowEditing="gvCliente_RowEditing"
            OnRowUpdating="gvCliente_RowUpdating" OnRowCancelingEdit="gvCliente_RowCancelingEdit"
            OnRowDeleting="gvCliente_RowDeleting">
            <Columns>
                <asp:TemplateField HeaderText="Nombre" SortExpression="Nombre">
                    <ItemTemplate>
                        <%# Eval("Nombre") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("Nombre") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Apellido" SortExpression="Apellido">
                    <ItemTemplate>
                        <%# Eval("Apellido") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtApellido" runat="server" Text='<%# Eval("Apellido") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Cédula" SortExpression="Cedula">
                    <ItemTemplate>
                        <%# Eval("Cedula") %>
                    </ItemTemplate>

                </asp:TemplateField>


                <asp:TemplateField HeaderText="Dirección" SortExpression="Direccion">
                    <ItemTemplate>
                        <%# Eval("Direccion") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDireccion" runat="server" Text='<%# Eval("Direccion") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Teléfono" SortExpression="Telefono">
                    <ItemTemplate>
                        <%# Eval("Telefono") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtTelefono" runat="server" Text='<%# Eval("Telefono") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Email" SortExpression="Email">
                    <ItemTemplate>
                        <%# Eval("Email") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Eval("Email") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>


                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>

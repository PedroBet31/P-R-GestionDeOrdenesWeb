<%@ Page Title="Reporte de Actividad" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReporteActividad.aspx.cs" Inherits="P_R_OBLIGATORIO.Pages.ReporteActividad" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" type="text/css" href="/Styles/DisReporteActividad.css?v=1.0" />
    <asp:Panel ID="PanelReporte" runat="server" CssClass="reporte-container">
        <div class="reporte-header">
            <h1>Reporte de Actividad</h1>
        </div>

        <div class="reporte-form">
            <asp:Label ID="lblFechaInicio" runat="server" Text="Fecha Inicio:" CssClass="form-label"></asp:Label>
            <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-input" TextMode="Date"></asp:TextBox>
            <br />
            <asp:Label ID="lblFechaFin" runat="server" Text="Fecha Fin:" CssClass="form-label"></asp:Label>
            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-input" TextMode="Date"></asp:TextBox>
            <br />
            <asp:Button ID="btnGenerarReporte" runat="server" Text="Generar Reporte" CssClass="btn-reporte" OnClick="btnGenerarReporte_Click" />
        </div>

        <div class="reporte-seccion">
            <h2>Resumen por Técnico</h2>
            <asp:GridView ID="gvResumenTecnico" runat="server" CssClass="table" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="NombreTecnico" HeaderText="Técnico" />
                    <asp:BoundField DataField="Pendiente" HeaderText="Pendiente" />
                    <asp:BoundField DataField="EnProgreso" HeaderText="En Progreso" />
                    <asp:BoundField DataField="Completada" HeaderText="Completada" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="reporte-seccion">
            <h2>Órdenes Completadas (Último Mes)</h2>
            <asp:GridView ID="gvOrdenesCompletadas" runat="server" CssClass="table" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="NumeroOrden" HeaderText="Número de Orden" />
                    <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                    <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="FechaCompletada" HeaderText="Fecha Completada" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>

using P_R_OBLIGATORIO.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class Bienvenida : Page
    {
        private static readonly List<Orden> ordenes = PagOrden.ordenes;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string tecnicoAutenticado = (string)Session["NombreTecnico"];
                lblTecnico.Text = tecnicoAutenticado ?? "Técnico";

                if (!string.IsNullOrWhiteSpace(tecnicoAutenticado))
                {
                    CargarOrdenes(tecnicoAutenticado);
                }
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";   
            string nombreTecnico = txtNombreTecnico.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreTecnico))
            {
                lblMensaje.Text = "Por favor, ingrese un nombre para buscar.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            CargarOrdenes(nombreTecnico);
        }

        private void CargarOrdenes(string nombreTecnico)
        {
            try
            {
                var ordenesFiltradas = ordenes
                    .Where(orden => orden.Tecnico != null &&
                                orden.Tecnico.IndexOf(nombreTecnico, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Select(orden => new
                    {
                        orden.NumeroOrden,
                        orden.Cliente,
                        orden.Descripcion,
                        orden.Estado,
                        orden.FechaCreacion
                    }).ToList();

                if (ordenesFiltradas.Count == 0)
                {
                    lblMensaje.Text = "No se encontraron órdenes para el técnico " + nombreTecnico + ".";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    PanelResultados.Visible = false;
                    return;
                }

                gvOrdenes.DataSource = ordenesFiltradas;
                gvOrdenes.DataBind();

                PanelResultados.Visible = true;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Ocurrió un error al cargar las órdenes: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                PanelResultados.Visible = false;
            }
        }
    }
}

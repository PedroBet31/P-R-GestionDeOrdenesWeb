using P_R_OBLIGATORIO.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class PagBuscarOrden : Page
    {
        private static readonly List<Orden> ordenes = PagOrden.ordenes;

        protected void Page_Load(object sender, EventArgs e)
        {
        
        }

        protected void btnBuscarOrden_Click(object sender, EventArgs e)
        {
            LimpiarMensajes();

            try
            {
                if (string.IsNullOrWhiteSpace(txtNumeroOrden.Text))
                {
                    lblMensaje.Text = "Por favor, ingrese un número de orden.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                int numeroOrden;
                if (!int.TryParse(txtNumeroOrden.Text, out numeroOrden))
                {
                    lblMensaje.Text = "El número de orden debe ser un valor numérico.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                Orden ordenEncontrada = ordenes.FirstOrDefault(o => o.NumeroOrden == numeroOrden);

                if (ordenEncontrada == null)
                {
                    lblMensaje.Text = "No se encontró ninguna orden con ese número.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    PanelResultados.Visible = false;
                    return;
                }

                lblEstado.Text = "Estado: " + ordenEncontrada.Estado;
                lblCliente.Text = "Cliente: " + ordenEncontrada.Cliente;
                lblTecnico.Text = "Técnico: " + ordenEncontrada.Tecnico;
                lblDescripcion.Text = "Descripción: " + ordenEncontrada.Descripcion;

                PanelComentarios.Controls.Clear();
                foreach (string comentario in ordenEncontrada.Comentarios)
                {
                    Label lblComentario = new Label
                    {
                        Text = comentario,
                        CssClass = "comentario"
                    };
                    PanelComentarios.Controls.Add(lblComentario);
                    PanelComentarios.Controls.Add(new Literal { Text = "<br/>" });
                }

                PanelResultados.Visible = true;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Ocurrió un error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void LimpiarMensajes()
        {
            lblMensaje.Text = "";
            lblEstado.Text = "";
            lblCliente.Text = "";
            lblTecnico.Text = "";
            lblDescripcion.Text = "";
            PanelComentarios.Controls.Clear();
            PanelResultados.Visible = false;
        }
    }
}

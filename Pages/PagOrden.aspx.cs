using P_R_OBLIGATORIO.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class PagOrden : Page
    {
        public static List<Orden> ordenes = new List<Orden>();

        protected void Page_Load(object sender, EventArgs e)
        {
            LimpiarMensajes();

            if (!IsPostBack)
            {
                CargarClientes();
                CargarTecnicos();
                CargarOrdenes();
            }
        }

        private void CargarClientes()
        {
            LimpiarMensajes();

            ddlCliente.DataSource = Basededatos.misClientes;
            ddlCliente.DataTextField = "Nombre";
            ddlCliente.DataBind();
        }

        private void CargarTecnicos()
        {
            LimpiarMensajes();

            ddlTecnico.DataSource = Basededatos.misTecnicos;
            ddlTecnico.DataTextField = "Nombre";
            ddlTecnico.DataBind();
        }

        private void CargarOrdenes()
        {
            LimpiarMensajes();

            gvOrdenes.DataSource = ordenes;
            gvOrdenes.DataBind();
        }

        private void LimpiarMensajes()
        {
            lblCreado.Text = "";
            lblEditado.Text = "";
            lblError.Text = "";
        }

        protected void btnAgregarOrden_Click(object sender, EventArgs e)
        {
            LimpiarMensajes();

            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    lblError.Text = "La descripción del problema es obligatoria.";
                    lblError.ForeColor = Color.Red;
                    return;
                }

                Orden orden = new Orden
                {
                    NumeroOrden = ordenes.Count + 1, 
                    Cliente = ddlCliente.SelectedItem.Text,
                    Tecnico = ddlTecnico.SelectedItem.Text,
                    Descripcion = txtDescripcion.Text,
                    FechaCreacion = DateTime.Now,
                    Estado = "Pendiente",
                    Comentarios = new List<string>()
                };

                ordenes.Add(orden);
                CargarOrdenes();

                lblCreado.Text = "La orden se creó correctamente.";
                lblCreado.ForeColor = Color.Green;

                txtDescripcion.Text = "";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al crear la orden: " + ex.Message;
                lblError.ForeColor = Color.Red;
            }
        }

        protected void gvOrdenes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            LimpiarMensajes();

            gvOrdenes.EditIndex = e.NewEditIndex;
            CargarOrdenes();
        }

        protected void gvOrdenes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            LimpiarMensajes();

            int index = e.RowIndex;

            DropDownList ddlEstado = (DropDownList)gvOrdenes.Rows[index].FindControl("ddlEstado");

            ordenes[index].Estado = ddlEstado.SelectedValue;

            gvOrdenes.EditIndex = -1;
            CargarOrdenes();

            lblEditado.Text = "El estado de la orden se actualizó correctamente.";
            lblEditado.ForeColor = Color.Orange;
        }

        protected void gvOrdenes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            LimpiarMensajes();

            gvOrdenes.EditIndex = -1;
            CargarOrdenes();
        }


        protected void gvOrdenes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            LimpiarMensajes();

            if (e.CommandName == "Comentarios")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                if (index >= 0 && index < ordenes.Count)
                {
                    Orden ordenSeleccionada = ordenes[index];

                    lblNumeroOrdenComentario.Text = "Número de Orden: " + ordenSeleccionada.NumeroOrden;

                    PanelListaComentarios.Controls.Clear();
                    foreach (string comentario in ordenSeleccionada.Comentarios)
                    {
                        Label lblComentario = new Label
                        {
                            Text = "- " + comentario,
                            CssClass = "comentario"
                        };
                        PanelListaComentarios.Controls.Add(lblComentario);
                        PanelListaComentarios.Controls.Add(new Literal { Text = "<br/>" });
                    }

                    PanelComentarios.Visible = true;

                    ViewState["OrdenSeleccionada"] = index;
                }
                else
                {
                    lblError.Text = "La orden seleccionada no es válida.";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
        }



        protected void btnAgregarComentario_Click(object sender, EventArgs e)
        {
            LimpiarMensajes();

            try
            {
                if (ViewState["OrdenSeleccionada"] != null)
                {
                    int index = (int)ViewState["OrdenSeleccionada"];

                    if (index >= 0 && index < ordenes.Count)
                    {
                        Orden ordenSeleccionada = ordenes[index];

                        if (!string.IsNullOrWhiteSpace(txtNuevoComentario.Text))
                        {
                            ordenSeleccionada.Comentarios.Add(txtNuevoComentario.Text);

                            txtNuevoComentario.Text = "";

                            gvOrdenes_RowCommand(this, new GridViewCommandEventArgs("Comentarios", new CommandEventArgs("Comentarios", index)));

                            lblEditado.Text = "Comentario agregado correctamente.";
                            lblEditado.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            lblError.Text = "El comentario no puede estar vacío.";
                            lblError.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblError.Text = "La orden seleccionada no es válida.";
                        lblError.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    lblError.Text = "No se seleccionó ninguna orden para agregar comentarios.";
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"Ocurrió un error al agregar el comentario: {ex.Message}";
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }


}

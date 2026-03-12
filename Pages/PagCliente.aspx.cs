using Microsoft.Ajax.Utilities;
using P_R_OBLIGATORIO.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class PagCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvCliente.DataSource = Basededatos.misClientes;
                gvCliente.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            LimpiarMensajes();

            try
            {
                if (!EsCedulaValida(txtCedula.Text))
                {
                    lblCreado.Text = "La cédula ingresada no es válida.";
                    lblCreado.ForeColor = Color.Red;
                    return;
                }

                if (CedulaExiste(txtCedula.Text))
                {
                    lblCreado.Text = "La cédula ingresada ya está registrada como cliente o técnico.";
                    lblCreado.ForeColor = Color.Red;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtApellido.Text) ||
                    string.IsNullOrWhiteSpace(txtCedula.Text) ||
                    string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    lblCreado.Text = "Por favor, complete todos los campos antes de continuar.";
                    lblCreado.ForeColor = Color.Red;
                    return;
                }

                Cliente cliente = new Cliente()
                {
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Cedula = txtCedula.Text,
                    Direccion = txtDireccion.Text,
                    Telefono = int.Parse(txtTelefono.Text),
                    Email = txtEmail.Text
                };

                Basededatos.misClientes.Add(cliente);

                gvCliente.DataSource = Basededatos.misClientes;
                gvCliente.DataBind();

                lblCreado.Text = "El cliente se creó correctamente.";
                lblCreado.ForeColor = Color.Green;

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblCreado.Text = "Ocurrió un error al intentar crear el cliente. Inténtelo nuevamente.";
                lblCreado.ForeColor = Color.Red;
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCedula.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
        }

        private void LimpiarMensajes()
        {
            lblCreado.Text = "";
            lblEditado.Text = "";
            lblEliminado.Text = "";
        }

        private bool CedulaExiste(string cedula)
        {
            bool existeEnClientes = Basededatos.misClientes.Any(cliente => cliente.Cedula == cedula);

            bool existeEnTecnicos = Basededatos.misTecnicos.Any(tecnico => tecnico.Cedula == cedula);

            return existeEnClientes || existeEnTecnicos;
        }

        private bool EsCedulaValida(string cedula)
        {
            cedula = cedula.Replace(".", "").Replace("-", "");

            if (cedula.Length != 8 || !long.TryParse(cedula, out _))
                return false;

            string numeros = cedula.Substring(0, 7);
            int digitoVerificador = int.Parse(cedula[7].ToString());

            int[] ponderadores = { 2, 9, 8, 7, 6, 3, 4 };
            int suma = 0;

            for (int i = 0; i < numeros.Length; i++)
            {
                suma += int.Parse(numeros[i].ToString()) * ponderadores[i];
            }

            int modulo = suma % 10;
            int complemento = (modulo == 0) ? 0 : 10 - modulo;

            return complemento == digitoVerificador;
        }

        protected void gvCliente_RowEditing(object sender, GridViewEditEventArgs e)
        {
            LimpiarMensajes();

            gvCliente.EditIndex = e.NewEditIndex;
            gvCliente.DataSource = Basededatos.misClientes;
            gvCliente.DataBind();
        }

        protected void gvCliente_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            LimpiarMensajes();

            gvCliente.EditIndex = -1;
            gvCliente.DataSource = Basededatos.misClientes;
            gvCliente.DataBind();
        }

        protected void gvCliente_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblError.Visible = false;
            lblError.Text = "";

            LimpiarMensajes();

            int index = e.RowIndex;

            TextBox txtNombre = (TextBox)gvCliente.Rows[index].FindControl("txtNombre");
            TextBox txtApellido = (TextBox)gvCliente.Rows[index].FindControl("txtApellido");
            TextBox txtCedula = (TextBox)gvCliente.Rows[index].FindControl("txtCedula");
            TextBox txtDireccion = (TextBox)gvCliente.Rows[index].FindControl("txtDireccion");
            TextBox txtTelefono = (TextBox)gvCliente.Rows[index].FindControl("txtTelefono");
            TextBox txtEmail = (TextBox)gvCliente.Rows[index].FindControl("txtEmail");

            Cliente cliente = Basededatos.misClientes[index];
            cliente.Nombre = txtNombre.Text;
            cliente.Apellido = txtApellido.Text;
            cliente.Direccion = txtDireccion.Text;
            cliente.Email = txtEmail.Text;

            try
            {
                cliente.Telefono = int.Parse(txtTelefono.Text);
            }
            catch (OverflowException)
            {
                lblError.Text = "El valor ingresado para el teléfono es demasiado grande o pequeño. Por favor, verifica los datos.";
                lblError.Visible = true;
                lblError.ForeColor = Color.Red;

                return;
            }
            catch (FormatException)
            {
                lblError.Text = "El valor ingresado para el teléfono no es válido. Por favor, ingresa solo números.";
                lblError.Visible = true;
                lblError.ForeColor = Color.Red;
                return;

            }

            gvCliente.EditIndex = -1;
            gvCliente.DataSource = Basededatos.misClientes;
            gvCliente.DataBind();

            lblEditado.Text = "Cliente editado correctamente.";
            lblEditado.ForeColor = System.Drawing.Color.Orange;

            LimpiarFormulario();

        }

        protected void gvCliente_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            LimpiarMensajes();

            int index = e.RowIndex;
            Basededatos.misClientes.RemoveAt(index);
            gvCliente.DataSource = Basededatos.misClientes;
            gvCliente.DataBind();

            lblEliminado.Text = "Cliente eliminado correctamente.";
            lblEliminado.ForeColor = System.Drawing.Color.Red;
        }
    }
}


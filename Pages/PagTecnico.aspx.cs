using P_R_OBLIGATORIO.Clases;
using System;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class PagTecnico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvTecnico.DataSource = Basededatos.misTecnicos;
                gvTecnico.DataBind();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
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
                    string.IsNullOrWhiteSpace(txtEspecialidad.Text))
                {
                    lblCreado.Text = "Por favor, complete todos los campos antes de continuar.";
                    lblCreado.ForeColor = Color.Red;
                    return;
                }

                Tecnico tecnico = new Tecnico()
                {
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Cedula = txtCedula.Text,
                    Especialidad = txtEspecialidad.Text
                };

                Basededatos.misTecnicos.Add(tecnico);

                gvTecnico.DataSource = Basededatos.misTecnicos;
                gvTecnico.DataBind();

                lblCreado.Text = "El técnico se creó correctamente.";
                lblCreado.ForeColor = Color.Green;

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblCreado.Text = "Ocurrió un error al intentar crear el técnico. Inténtelo nuevamente.";
                lblCreado.ForeColor = Color.Red;
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCedula.Text = "";
            txtEspecialidad.Text = "";
        }

        private void LimpiarMensajes()
        {
            lblCreado.Text = "";
            lblEditado.Text = "";
            lblEliminado.Text = "";
        }

        private bool CedulaExiste(string cedula)
        {
            bool existeEnTecnicos = Basededatos.misTecnicos.Any(tecnico => tecnico.Cedula == cedula);
        
            bool existeEnClientes = Basededatos.misClientes.Any(cliente => cliente.Cedula == cedula);

            return existeEnTecnicos || existeEnClientes;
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

        protected void gvTecnico_RowEditing(object sender, GridViewEditEventArgs e)
        {
            LimpiarMensajes();  

            gvTecnico.EditIndex = e.NewEditIndex;
            gvTecnico.DataSource = Basededatos.misTecnicos;
            gvTecnico.DataBind();
        }

        protected void gvTecnico_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            LimpiarMensajes();  

            gvTecnico.EditIndex = -1;
            gvTecnico.DataSource = Basededatos.misTecnicos;
            gvTecnico.DataBind();
        }

        protected void gvTecnico_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            LimpiarMensajes();  

            int index = e.RowIndex;

            TextBox txtNombre = (TextBox)gvTecnico.Rows[index].FindControl("txtNombre");
            TextBox txtApellido = (TextBox)gvTecnico.Rows[index].FindControl("txtApellido");
            TextBox txtCedula = (TextBox)gvTecnico.Rows[index].FindControl("txtCedula");
            TextBox txtEspecialidad = (TextBox)gvTecnico.Rows[index].FindControl("txtEspecialidad");

            Tecnico tecnico = Basededatos.misTecnicos[index];
            tecnico.Nombre = txtNombre.Text;
            tecnico.Apellido = txtApellido.Text;
            tecnico.Especialidad = txtEspecialidad.Text;

            gvTecnico.EditIndex = -1;
            gvTecnico.DataSource = Basededatos.misTecnicos;
            gvTecnico.DataBind();

            lblEditado.Text = "Técnico editado correctamente.";
            lblEditado.ForeColor = Color.Orange;
        }

        protected void gvTecnico_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            LimpiarMensajes();  

            int index = e.RowIndex;
            Basededatos.misTecnicos.RemoveAt(index);
            gvTecnico.DataSource = Basededatos.misTecnicos;
            gvTecnico.DataBind();

            lblEliminado.Text = "Técnico eliminado correctamente.";
            lblEliminado.ForeColor = Color.Red;
        }
    }
}

using P_R_OBLIGATORIO.Clases;
using System;
using System.Web.UI;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class InicioSesion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var navbar = (Control)Master.FindControl("navbar");
            if (navbar != null)
            {
                navbar.Visible = false;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string cedula1 = txtCedula.Text.Trim();
            string cedula2 = txtCedula2.Text.Trim();

            if (string.IsNullOrWhiteSpace(cedula1) || string.IsNullOrWhiteSpace(cedula2))
            {
                lblMessage.Text = "Debe completar ambos campos.";
                return;
            }

            if (cedula1 != cedula2)
            {
                lblMessage.Text = "Las cédulas no coinciden.";
                return;
            }

            if (!EsCedulaValida(cedula1))
            {
                lblMessage.Text = "La cédula ingresada no es válida.";
                return;
            }

            if (Basededatos.ValidarTecnico(cedula1))
            {
                Response.Redirect("~/Pages/Bienvenida.aspx");
            }
            else
            {
                lblMessage.Text = "Técnico no registrado. Por favor, verifique los datos.";
            }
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
    }
}

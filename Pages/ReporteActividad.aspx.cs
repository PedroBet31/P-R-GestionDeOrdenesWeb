using P_R_OBLIGATORIO.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace P_R_OBLIGATORIO.Pages
{
    public partial class ReporteActividad : Page
    {
        private static List<Orden> ordenes = PagOrden.ordenes;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerarResumenUltimoMes();
            }
        }

        protected void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio, fechaFin;

            if (!DateTime.TryParse(txtFechaInicio.Text, out fechaInicio) || !DateTime.TryParse(txtFechaFin.Text, out fechaFin))
            {
                return;
            }

            GenerarResumenTecnico(fechaInicio, fechaFin);
            GenerarResumenUltimoMes();
        }

        private void GenerarResumenTecnico(DateTime fechaInicio, DateTime fechaFin)
        {
            var resumen = ordenes
                .Where(orden => orden.FechaCreacion >= fechaInicio && orden.FechaCreacion <= fechaFin)
                .GroupBy(orden => orden.Tecnico)
                .Select(grupo => new
                {
                    NombreTecnico = grupo.Key,
                    Pendiente = grupo.Count(orden => orden.Estado == "Pendiente"),
                    EnProgreso = grupo.Count(orden => orden.Estado == "En Progreso"),
                    Completada = grupo.Count(orden => orden.Estado == "Completada")
                }).ToList();

            gvResumenTecnico.DataSource = resumen;
            gvResumenTecnico.DataBind();
        }

        private void GenerarResumenUltimoMes()
        {
            DateTime hoy = DateTime.Now;
            DateTime haceUnMes = hoy.AddMonths(-1);

            var completadas = ordenes
                .Where(orden => orden.Estado == "Completada" && orden.FechaCreacion >= haceUnMes)
                .Select(orden => new
                {
                    orden.NumeroOrden,
                    orden.Cliente,
                    orden.Tecnico,
                    orden.Descripcion,
                    FechaCompletada = orden.FechaCreacion.ToString("dd/MM/yyyy")
                }).ToList();

            gvOrdenesCompletadas.DataSource = completadas;
            gvOrdenesCompletadas.DataBind();
        }
    }
}

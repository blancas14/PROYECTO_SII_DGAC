using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class RptResultadoAptoMedicoController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, 1, 1); 
            ViewBag.fecha2 = new DateTime(date.Year, date.Month, 1).AddMonths(1).AddDays(-1);

            return View();
        }
    
        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchAptoMedico(string APELLIDOS = "", string NOMBRES = "", string IN_FECHA_INICIO = "", string IN_FECHA_FIN = "", int NumPag = 0, int CantRegxPag = 10)
        {
            var lGenmAptoMedico = new T_GENM_RPT_RESULT_APTO_MEDICO_LN().prd_search_apto_medico(
                APELLIDOS,
                NOMBRES,
                IN_FECHA_INICIO,
                IN_FECHA_FIN,
                NumPag,
                CantRegxPag);

            var total = lGenmAptoMedico.Count == 0 ? 0 : lGenmAptoMedico[0].TotalVirtual;

            return Json(new { Rpta = true, AptoMedico = lGenmAptoMedico, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VisualizarReporte(string XID_RPT_RESULT_APTO_MEDICO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Evaluaciones_Medicas/RptResultadoEvaluacionMedica.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RPT_RESULT_APTO_MEDICO", Str_Value = CShrapEncryption.DecryptString(XID_RPT_RESULT_APTO_MEDICO, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }
        public ActionResult DescargarReporte(string XID_RPT_RESULT_APTO_MEDICO, string APELLIDOS = "", string NOMBRES = "", string FECHA = "")
        {
            try
            {
                if (FECHA != "")
                {
                    string[] segmentos = FECHA.Split('/');
                    FECHA = segmentos[2] + segmentos[1] + segmentos[0];
                }

                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Evaluaciones_Medicas/RptResultadoEvaluacionMedica.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RPT_RESULT_APTO_MEDICO", Str_Value = CShrapEncryption.DecryptString(XID_RPT_RESULT_APTO_MEDICO, VariablesWeb.AuthKey) });

                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);
                beReporte.NOMBRE_REPORTE = FECHA + " - " + APELLIDOS + " " + NOMBRES;

                return File(beReporte.REPORTE, "application/pdf", beReporte.NOMBRE_REPORTE + ".PDF");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }
    }
}

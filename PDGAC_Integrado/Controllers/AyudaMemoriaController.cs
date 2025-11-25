using Entidades;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class AyudaMemoriaController : Controller
    {
        //
        // GET: /AyudaMemoria/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteRegion()
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "DRP/RptAyudaMemoriaRegion.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_DEPARTAMENTO", Str_Value = "0" });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosStringCliente(lParameter, beReporte.NOMBRE_REPORTE, 1, 1, 1);

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

    }
}

using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class MovilQRController : Controller
    {
        //
        // GET: /MovilQR/
        public ActionResult Index()
        {
            return View();
        }
        
        public ActionResult DownloadQREvalMed(string XID_EVAL_MED)
        {
            XID_EVAL_MED = CShrapEncryption.DecryptText(XID_EVAL_MED);

            string ContentType = "application/pdf";

            return Download(XID_EVAL_MED, ContentType);
        }

        public ActionResult Download(string Key, string ContentType)
        {
            try
            {
                if (String.IsNullOrEmpty(Key))
                {
                    return HttpNotFound();
                }
                else
                {
                    byte[] ArrayPDF = ReportArray(Key);
                    return File(ArrayPDF, ContentType);
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        //OBTENER REPORTE DE PERMISO DE VUELO ONLINE
        public byte[] ReportArray(string XID_EVAL_MED)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedAsoc.rdl";
                beReporte.RUTA_REPORTE = "";
                //string _id_Permiso = CShrapEncryption.DecryptString(xid_PermisoVuelo, VariablesWeb.AuthKeyAccesoPV);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_EVAL_NUMERO_FICHA", Str_Value = XID_EVAL_MED });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {

                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }
        
    }
}

using Entidades;
using Entidades.Helpers;
using PDGAC_Integrado.Controllers.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class VisualizacionPDFController : baseController
    {
        public ActionResult Index(string Index)
        {
            ViewBag.NOMBRE_PDF = Index;
            return View();
        }

        public ActionResult ObtenerArchivoFisico(string Index)
        {
            string NOMBRE_PDF = Index;
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE_PDF));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvaluacion"];

            string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + NOMBRE_PDF;



            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE_PDF, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        public ActionResult Vista(string Index)
        {
            BEReporte beReporte = new BEReporte();
            byte[] ArrayReporte = ReportArrayLicencia(Index);


            beReporte.REPORTE = ArrayReporte;


            return View(beReporte);
        }
        

        private byte[] ReportArrayLicencia(string Index = "")
        {
            //bool flag = true;
            string message = "";
            int tipo = 0;
            string codigo = "0";
            char delimitador = '^';
            string[] valores = Index.Split(delimitador);
            int longitud = valores.Length;

            if (longitud == 2)
            {
                codigo = valores[0];
                tipo = DataUtil.ObjectToIntTryParse(valores[1]);
            }
            

            BEReporte beReporte = new BEReporte();
            try
            {
                
                if (tipo == (int)EnumEvalMedica.SinAsociar)
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedNoAsoc.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedAsoc.rdl";
                }
                                
                beReporte.RUTA_REPORTE = "";
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_EVAL_NUMERO_FICHA", Str_Value = codigo });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
                

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        public ActionResult IndexCert(string Index)
        {
            ViewBag.NOMBRE_PDF = Index;
            return View();
        }

        public ActionResult ObtenerCertificado(string Index)
        {
            string NOMBRE_PDF = Index;
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE_PDF));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFileInstructor"];

            string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + NOMBRE_PDF;



            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE_PDF, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

    }
}

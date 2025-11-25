using Entidades;
using LogicaNegocios;
using LogicaNegocios.Base;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class WMController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult EjecutarConsulta(string consulta)
        {
            var rpta = new BaseLN().EjecutarConsulta(consulta);

            return Json(new { rpta = rpta }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Migracion()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult EjecutarMigracion()
        {
            List<T_GENM_EXPEDIENTE_LICENCIA> ObjListaDocumento = new List<T_GENM_EXPEDIENTE_LICENCIA>();
            ObjListaDocumento = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_Lista_Documentos_Migracion();


            string nombre_nuevo = "";
            string rpta = "";
                        
            try
            {
                foreach (T_GENM_EXPEDIENTE_LICENCIA Documento in ObjListaDocumento)
                {
                    String url = @"http://pegaso.mtc.gob.pe:7778/upload/cntsample.download?p_file=" + Documento.OLD_NOMBRE_ARCHIVO.Replace("Á", @"%C1");

                    WebClient client = new WebClient();
                    nombre_nuevo = Documento.NOMBRE_ARCHIVO;

                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaLicencias"];
                    string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaExpedientesLic"];
                                        
                    string Ruta_Documento =
                          @"\\" + server
                        + @"\" + carpeta
                        + @"\" + Expediente;
                    
                    client.DownloadFile(new Uri(url), Ruta_Documento + @"\" + nombre_nuevo);
                    
                }
                rpta = "EJecucion Correcta";
            }
            catch (Exception e)
            {
                rpta = "Error: " + e.Message;
            }

            //var rpta = new BaseLN().EjecutarConsulta(consulta);

            return Json(new { rpta = rpta }, JsonRequestBehavior.AllowGet);
        }

    }
}

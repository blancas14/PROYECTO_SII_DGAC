using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class InvestigadorController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public JsonResult AjaxSearchInvestigador(string NOMBRE_COMPLETO = "", int NumPag = 0, int CantRegxPag = 10)
        {
            var lGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA_LN().prd_search_investigador_ciaa(
                NOMBRE_COMPLETO,
                NumPag,
                CantRegxPag);

            var total = lGenmInvestigadorCiaa.Count == 0 ? 0 : lGenmInvestigadorCiaa[0].TotalVirtual;

            return Json(new { Rpta = true, InvestigadoresCiaa = lGenmInvestigadorCiaa, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PartialViewInvestigador(string XID_INVESTIGADOR_CIAA)
        {
            T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa = null;

            ViewBag.SelTrabajador = new T_GENM_INVESTIGADOR_CIAA_LN().prd_select_trabajador();

            if (string.IsNullOrEmpty(XID_INVESTIGADOR_CIAA))
            {
                oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA();
            }
            else
            {
                oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA_LN().prd_get_investigador_ciaa(XID_INVESTIGADOR_CIAA);
            }

            return PartialView("_EditarInvestigador", oGenmInvestigadorCiaa);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGetInfoTrabajador(string XID_TRABAJADOR)
        {
            try
            {
                var oGenmTrabajador = new T_GENM_INVESTIGADOR_CIAA_LN().prd_get_trabajador(XID_TRABAJADOR);

                return Json(new { Rpta = (oGenmTrabajador != null), Trabajador = oGenmTrabajador }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Rpta = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AjaxSaveInvestigador(T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GENM_INVESTIGADOR_CIAA>(oGenmInvestigadorCiaa);

                if (valido)
                {
                    if (string.IsNullOrEmpty(oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA))
                    {
                        oGenmInvestigadorCiaa.ARCHIVO_FOTO = SaveArchivoFoto(oGenmInvestigadorCiaa.FILE_ARCHIVO_FOTO);
                        oGenmInvestigadorCiaa.ARCHIVO_FIRMA = SaveArchivoFirma(oGenmInvestigadorCiaa.FILE_ARCHIVO_FIRMA);
                        oGenmInvestigadorCiaa.FEC_REG = Variables.FechaHoy;
                        oGenmInvestigadorCiaa.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INVESTIGADOR_CIAA_LN().prd_insert_investigador_ciaa(oGenmInvestigadorCiaa);
                    }
                    else
                    {
                        oGenmInvestigadorCiaa.ARCHIVO_FOTO = SaveArchivoFoto(oGenmInvestigadorCiaa.FILE_ARCHIVO_FOTO, oGenmInvestigadorCiaa.ARCHIVO_FOTO);
                        oGenmInvestigadorCiaa.ARCHIVO_FIRMA = SaveArchivoFirma(oGenmInvestigadorCiaa.FILE_ARCHIVO_FIRMA, oGenmInvestigadorCiaa.ARCHIVO_FIRMA);
                        oGenmInvestigadorCiaa.FEC_ACT = Variables.FechaHoy;
                        oGenmInvestigadorCiaa.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INVESTIGADOR_CIAA_LN().prd_update_investigador_ciaa(oGenmInvestigadorCiaa);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = valido, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        private string SaveArchivoFoto(HttpPostedFileBase file, string defaultFilename = "")
        {
            string filename = "";

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    filename = DateTime.Now.ToString("yyyyMMddhhmmss") + "0" + Path.GetExtension(file.FileName);

                    var server = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var folder = ConfigurationManager.AppSettings["CarpetaFotosPersonalAeronautico"];

                    string path = @"\\" + server + @"\" + folder;

                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                    path = path + @"\" + filename;

                    file.SaveAs(path);
                }
                else
                {
                    filename = defaultFilename;
                }
            }
            catch (Exception)
            {
                filename = defaultFilename;
            }

            return filename;
        }

        private string SaveArchivoFirma(HttpPostedFileBase file, string defaultFilename = "")
        {
            string filename = "";

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    filename = DateTime.Now.ToString("yyyyMMddhhmmss") + "0" + Path.GetExtension(file.FileName);

                    var server = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var folder = ConfigurationManager.AppSettings["CarpetaFirmasPersonalAeronautico"];

                    string path = @"\\" + server + @"\" + folder;

                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                    path = path + @"\" + filename;

                    file.SaveAs(path);
                }
                else
                {
                    filename = defaultFilename;
                }
            }
            catch (Exception)
            {
                filename = defaultFilename;
            }

            return filename;
        }

        [HttpGet]
        public ActionResult ReporteCargos()
        {
            ViewBag.SelInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA_LN().prd_select_investigador_ciaa();

            return View();
        }

        [HttpPost]
        public ActionResult AjaxReportInvestigador(string XID_INVESTIGADOR_CIAA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CIAA/rptInvestigadores.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INVESTIGADOR_CIAA", Str_Value = CShrapEncryption.DecryptString(XID_INVESTIGADOR_CIAA, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return Json(new { Rpta = true, Reporte = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
        }
    }
}

using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class CertificacionOficialesController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            if (String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            ViewBag.SelRapCertiOfi = new T_MAE_RAP_CERTI_OFI_LN().prd_Select_Rap_Certi_Ofi();
            ViewBag.SelEstadoCertiOfi = new T_MAE_ESTADO_CERTI_OFI_LN().prd_Select_Estado_Certi_Ofi();
            ViewBag.SelCiudad = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_ciudad_aerodromo();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCertificacionOficiales(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales, int NumPag = 0, int CantRegxPag = 10)
        {
            if (String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            p_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            var l_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_search_certificacion_oficiales(p_Genm_Certificacion_Oficiales, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Certificacion_Oficiales);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult CertiOfi(string XID_CERTIFICACION_OFICIALES = "")
        {
            if (String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales = null;

            if (String.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES))
            {
                o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES 
                {
                    XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA,
                    RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL 
                };

                ViewBag.SelHabilitacionEPT = new List<T_MAE_HABILITACION_EPT>();
            }
            else
            {
                o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

                ViewBag.SelHabilitacionEPT = new T_MAE_HABILITACION_EPT_LN().prd_select_habilitacion_ept(o_Genm_Certificacion_Oficiales.XID_RAP_CERTI_OFI);
            }

            ViewBag.SelRapCertiOfi = new T_MAE_RAP_CERTI_OFI_LN().prd_Select_Rap_Certi_Ofi();
            ViewBag.SelTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();
            ViewBag.SelCiudad = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_ciudad_aerodromo();

            return PartialView("_CertiOfi", o_Genm_Certificacion_Oficiales);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectCertiOfiPersonalSeg(string XID_CERTIFICACION_OFICIALES = "")
        {
            var l_Genm_Certi_Ofi_Personal_Seg = new List<T_GEND_CERTI_OFI_PERSONAL_SEG>();

            if (!String.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) && !String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                l_Genm_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG_LN().prd_Select_Certi_Ofi_Personal_Seg(XID_CERTIFICACION_OFICIALES, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);
            }

            return JsonData(l_Genm_Certi_Ofi_Personal_Seg);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectHabilitacionEPT(string XID_RAP_CERTI_OFI = "")
        {
            var l_Mae_Habilitacion_EPT = new List<T_MAE_HABILITACION_EPT>();

            if (!String.IsNullOrEmpty(XID_RAP_CERTI_OFI))
            {
                l_Mae_Habilitacion_EPT = new T_MAE_HABILITACION_EPT_LN().prd_select_habilitacion_ept(XID_RAP_CERTI_OFI);
            }

            return JsonData(l_Mae_Habilitacion_EPT);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCertificacionOficiales(T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    foreach (var o_Gend_Certi_Ofi_Personal_Seg in o_Genm_Certificacion_Oficiales.List_Certi_Ofi_Personal_Seg)
                    {
                        var fileName = String.Empty;

                        if (!Utiles.SaveFileBase(o_Gend_Certi_Ofi_Personal_Seg.XURL_ADJUNTO_CERTI_OFI, "CarpetaCertificacionOficiales", out fileName))
                        {
                            lista.Add("*", "Se ha producido un error al subir los archivos.");

                            return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                        }

                        o_Gend_Certi_Ofi_Personal_Seg.URL_ADJUNTO_CERTI_OFI = fileName.OrDefault(o_Gend_Certi_Ofi_Personal_Seg.URL_ADJUNTO_CERTI_OFI);
                    }

                    if (string.IsNullOrEmpty(o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES))
                    {
                        o_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                        o_Genm_Certificacion_Oficiales.FEC_REG = Variables.FechaHoy;
                        o_Genm_Certificacion_Oficiales.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_insert_certificacion_oficiales(o_Genm_Certificacion_Oficiales);
                    }
                    else
                    {
                        o_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                        o_Genm_Certificacion_Oficiales.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_update_certificacion_oficiales(o_Genm_Certificacion_Oficiales);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_CERTIFICACION_OFICIALES = "")
        {
            if (String.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

            return PartialView("_Details", o_Genm_Certificacion_Oficiales);
        }

        [HttpPost]
        public ActionResult DownloadAdjuntoCertiOfiPersonalSeg(string URL_ADJUNTO_CERTI_OFI = "") 
        {
            if (String.IsNullOrEmpty(URL_ADJUNTO_CERTI_OFI) || String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaCertificacionOficiales"];

            var path = Path.Combine(@"\\" + serverName, dirName, URL_ADJUNTO_CERTI_OFI);
            var ext = Path.GetExtension(path);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
            
            return File(path, GetMimeType(ext), URL_ADJUNTO_CERTI_OFI);
        }

        [HttpGet]
        public ActionResult RptCertificacionOficiales(string XID_CERTIFICACION_OFICIALES)
        {
            if (String.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = CShrapEncryption.DecryptString(XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult DownloadCertificacionOficiales(string COD_CERTIFICACION_OFICIALES)
        {
            if (String.IsNullOrEmpty(COD_CERTIFICACION_OFICIALES))
            {
                return HttpNotFound();
            }

            var oGenmCertificacionOficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certi_ofi_x_codigo(COD_CERTIFICACION_OFICIALES);

            if (oGenmCertificacionOficiales == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = oGenmCertificacionOficiales.ID_PERSONA_JURIDICA.ToString() });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = oGenmCertificacionOficiales.ID_CERTIFICACION_OFICIALES.ToString() });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf", "RptCertificacionOficiales.PDF");
        }
    }
}

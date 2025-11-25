using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class CertificacionOficialesAdminController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelPersonaJuridica = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_persona_juridica();
            ViewBag.SelRapCertiOfi = new T_MAE_RAP_CERTI_OFI_LN().prd_Select_Rap_Certi_Ofi();
            ViewBag.SelEstadoCertiOfi = new T_MAE_ESTADO_CERTI_OFI_LN().prd_Select_Estado_Certi_Ofi();
            ViewBag.SelCiudad = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_ciudad_aerodromo();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCertificacionOficiales(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_search_certificacion_oficiales(p_Genm_Certificacion_Oficiales, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Certificacion_Oficiales);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_CERTIFICACION_OFICIALES = "", string XID_PERSONA_JURIDICA = "")
        {
            if (string.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || string.IsNullOrEmpty(XID_PERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, XID_PERSONA_JURIDICA);

            return PartialView("_Details", o_Genm_Certificacion_Oficiales);
        }

        [HttpPost]
        public ActionResult DownloadAdjuntoCertiOfiPersonalSeg(string URL_ADJUNTO_CERTI_OFI = "", string XID_PERSONA_JURIDICA = "")
        {
            if (string.IsNullOrEmpty(URL_ADJUNTO_CERTI_OFI) || string.IsNullOrEmpty(XID_PERSONA_JURIDICA))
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
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult CertiOfi(string XID_CERTIFICACION_OFICIALES = "", string XID_PERSONA_JURIDICA = "")
        {
            if (string.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || string.IsNullOrEmpty(XID_PERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, XID_PERSONA_JURIDICA);

            return PartialView("_CertiOfi", o_Genm_Certificacion_Oficiales);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCertificacionOficiales(V_SAVE_CERTIFICACION_OFICIALES v_Save_Certificacion_Oficiales)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();
                    o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES = v_Save_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES;
                    o_Genm_Certificacion_Oficiales.ID_ESTADO_CERTI_OFI = v_Save_Certificacion_Oficiales.ID_ESTADO_CERTI_OFI;
                    o_Genm_Certificacion_Oficiales.OBSERVACION = v_Save_Certificacion_Oficiales.OBSERVACION;
                    o_Genm_Certificacion_Oficiales.FEC_ACT = Variables.FechaHoy;
                    o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Save_Certificacion_Oficiales(o_Genm_Certificacion_Oficiales);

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
        public ActionResult RptCertificacionOficiales(string XID_CERTIFICACION_OFICIALES, string XID_PERSONA_JURIDICA)
        {
            if (string.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || string.IsNullOrEmpty(XID_PERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = CShrapEncryption.DecryptString(XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult DeleteCertificacionOficiales(string XID_CERTIFICACION_OFICIALES = "", string XID_PERSONA_JURIDICA = "")
        {
            if (string.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || string.IsNullOrEmpty(XID_PERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, XID_PERSONA_JURIDICA);

            return PartialView("_DeleteCertiOfi", o_Genm_Certificacion_Oficiales);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteCertificacionOficiales(V_DELETE_CERTIFICACION_OFICIALES v_Delete_Certificacion_Oficiales)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();
                    o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES = v_Delete_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES;
                    o_Genm_Certificacion_Oficiales.OBSERVACION = v_Delete_Certificacion_Oficiales.OBSERVACION;
                    o_Genm_Certificacion_Oficiales.FEC_ACT = Variables.FechaHoy;
                    o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Delete_Certificacion_Oficiales(o_Genm_Certificacion_Oficiales);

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
        public ActionResult RepoCertiOfi()
        {
            ViewBag.SelPersonaJuridica = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_persona_juridica();
            ViewBag.SelRapCertiOfi = new T_MAE_RAP_CERTI_OFI_LN().prd_Select_Rap_Certi_Ofi();
            ViewBag.SelCiudadCertiOfi = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Select_Ciudad_Certi_Ofi();
            ViewBag.SelAno = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Select_Ano();
            ViewBag.SelMes = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Select_Mes();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchRepoCertiOfi(T_AUX_REPO_CERTI_OFI p_Aux_Repo_Certi_Ofi)
        {
            var l_Be_Tree_View = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Search_Repo_Certi_Ofi(p_Aux_Repo_Certi_Ofi);

            return JsonData(l_Be_Tree_View);
        }

        public ActionResult DownloadRepoCertiOfi(string COD_CERTIFICACION_OFICIALES = "")
        {
            if (string.IsNullOrEmpty(COD_CERTIFICACION_OFICIALES))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certi_ofi_x_codigo(COD_CERTIFICACION_OFICIALES);

            if (o_Genm_Certificacion_Oficiales == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = o_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA.ToString() });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = o_Genm_Certificacion_Oficiales.ID_CERTIFICACION_OFICIALES.ToString() });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf", COD_CERTIFICACION_OFICIALES + ".pdf");
        }

        [HttpGet]
        public ActionResult DownloadZipRepoCertiOfi(BETreeView o_Be_Tree_View)
        {
            var p_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();

            string[] idParts = o_Be_Tree_View.id.Split('-');

            switch (o_Be_Tree_View.nivel)
            {
                case 1:
                    p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(idParts[1]);
                    break;
                case 2:
                    p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(idParts[2]);
                    p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt(idParts[1]);
                    break;
                case 3:
                    p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(idParts[3]);
                    p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt(idParts[2]);
                    p_Genm_Certificacion_Oficiales.ID_CIUDAD = DataUtil.ObjectToInt(idParts[1]);
                    break;
                case 4:
                    p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(idParts[4]);
                    p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt(idParts[3]);
                    p_Genm_Certificacion_Oficiales.ID_CIUDAD = DataUtil.ObjectToInt(idParts[2]);
                    p_Genm_Certificacion_Oficiales.DESC_ANO = idParts[1];
                    break;
                case 5:
                    p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(idParts[5]);
                    p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt(idParts[4]);
                    p_Genm_Certificacion_Oficiales.ID_CIUDAD = DataUtil.ObjectToInt(idParts[3]);
                    p_Genm_Certificacion_Oficiales.DESC_ANO = idParts[2];
                    p_Genm_Certificacion_Oficiales.DESC_MES = idParts[1];
                    break;
            }

            var l_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Zip_Repo_Certi_Ofi(p_Genm_Certificacion_Oficiales);

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var o_Genm_Certificacion_Oficiales in l_Genm_Certificacion_Oficiales)
                    {
                        BEReporte beReporte = new BEReporte();

                        beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
                        beReporte.RUTA_REPORTE = "";

                        List<BEParameter> lBeParameter = new List<BEParameter>();
                        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = o_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA.ToString() });
                        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = o_Genm_Certificacion_Oficiales.ID_CERTIFICACION_OFICIALES.ToString() });

                        byte[] pdfBytes = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

                        string fullPath = $"{o_Genm_Certificacion_Oficiales.RAZON_SOCIAL}/{o_Genm_Certificacion_Oficiales.DESC_RAP_CERTI_OFI}/{o_Genm_Certificacion_Oficiales.DESC_CIUDAD}/{o_Genm_Certificacion_Oficiales.DESC_ANO}/{o_Genm_Certificacion_Oficiales.DESC_MES}/{o_Genm_Certificacion_Oficiales.COD_CERTIFICACION_OFICIALES}.pdf";
                        var entry = archive.CreateEntry(fullPath, CompressionLevel.Optimal);
                        
                        using (var entryStream = entry.Open())
                        {
                            entryStream.Write(pdfBytes, 0, pdfBytes.Length);
                        }
                    }
                }

                Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                return File(memoryStream.ToArray(), "application/zip", "Certificados.zip");
            }
        }

        [HttpGet]
        public ActionResult DownloadZipSearchCertiOfi(T_AUX_REPO_CERTI_OFI p_Aux_Repo_Certi_Ofi)
        {
            var p_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();

            p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.StringToInt(CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
            p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.StringToInt(CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_RAP_CERTI_OFI, VariablesWeb.AuthKey));
            p_Genm_Certificacion_Oficiales.ID_CIUDAD = DataUtil.StringToInt(CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_CIUDAD, VariablesWeb.AuthKey));
            p_Genm_Certificacion_Oficiales.DESC_ANO = p_Aux_Repo_Certi_Ofi.DESC_ANO;
            p_Genm_Certificacion_Oficiales.DESC_MES = p_Aux_Repo_Certi_Ofi.DESC_MES;

            var l_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_Zip_Repo_Certi_Ofi(p_Genm_Certificacion_Oficiales);

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var o_Genm_Certificacion_Oficiales in l_Genm_Certificacion_Oficiales)
                    {
                        BEReporte beReporte = new BEReporte();

                        beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertificacionOficiales.rdl";
                        beReporte.RUTA_REPORTE = "";

                        List<BEParameter> lBeParameter = new List<BEParameter>();
                        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = o_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA.ToString() });
                        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION_OFICIALES", Str_Value = o_Genm_Certificacion_Oficiales.ID_CERTIFICACION_OFICIALES.ToString() });

                        byte[] pdfBytes = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

                        string fullPath = $"{o_Genm_Certificacion_Oficiales.RAZON_SOCIAL}/{o_Genm_Certificacion_Oficiales.DESC_RAP_CERTI_OFI} {o_Genm_Certificacion_Oficiales.DESC_CIUDAD} {o_Genm_Certificacion_Oficiales.XFECHA_EXPEDICION} {o_Genm_Certificacion_Oficiales.COD_CERTIFICACION_OFICIALES}.pdf";
                        var entry = archive.CreateEntry(fullPath, CompressionLevel.Optimal);

                        using (var entryStream = entry.Open())
                        {
                            entryStream.Write(pdfBytes, 0, pdfBytes.Length);
                        }
                    }
                }

                Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                return File(memoryStream.ToArray(), "application/zip", "Certificados.zip");
            }
        }
    }
}
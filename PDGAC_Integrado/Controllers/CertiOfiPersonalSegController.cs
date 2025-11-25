using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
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

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class CertiOfiPersonalSegController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCertiOfiPersonalSeg(T_GEND_CERTI_OFI_PERSONAL_SEG p_Gend_Certi_Ofi_Personal_Seg, int NumPag = 0, int CantRegxPag = 10)
        {
            p_Gend_Certi_Ofi_Personal_Seg.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            var l_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG_LN().prd_Search_Certi_Ofi_Personal_Seg(p_Gend_Certi_Ofi_Personal_Seg, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Gend_Certi_Ofi_Personal_Seg);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult CertiOfiPersonalSeg(string XID_CERTI_OFI_PERSONAL_SEG)
        {
            if (String.IsNullOrEmpty(XID_CERTI_OFI_PERSONAL_SEG) || String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG_LN().prd_Get_Certi_Ofi_Personal_Seg(XID_CERTI_OFI_PERSONAL_SEG, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

            return PartialView("_CertiOfiPersonalSeg", o_Gend_Certi_Ofi_Personal_Seg);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCertiOfiPersonalSeg(V_SAVE_CERTI_OFI_PERSONAL_SEG o_Save_Certi_Ofi_Personal_Seg)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG();
                    o_Gend_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG = o_Save_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG;
                    o_Gend_Certi_Ofi_Personal_Seg.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                    o_Gend_Certi_Ofi_Personal_Seg.OBSERVACION = o_Save_Certi_Ofi_Personal_Seg.OBSERVACION;
                    o_Gend_Certi_Ofi_Personal_Seg.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Certi_Ofi_Personal_Seg.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_CERTI_OFI_PERSONAL_SEG_LN().prd_Update_Certi_Ofi_Personal_Seg(o_Gend_Certi_Ofi_Personal_Seg);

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
        public ActionResult CertiOfi(string XID_CERTIFICACION_OFICIALES = "")
        {
            if (String.IsNullOrEmpty(XID_CERTIFICACION_OFICIALES) || String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                return HttpNotFound();
            }

            var o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

            return PartialView("_CertiOfi", o_Genm_Certificacion_Oficiales);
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
    }
}

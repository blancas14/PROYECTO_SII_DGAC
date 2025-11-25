using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class PveUsuarioController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();
            ViewBag.SelPais = new T_GENM_PAIS_LN().prd_select_pais();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPersonaNaturalPve(T_GENM_PERSONA_NATURAL_PVE p_Genm_Persona_Natural_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Persona_Natural_Pve = new T_GENM_USUARIO_PVE_LN().prd_Search_Persona_Natural_Pve(p_Genm_Persona_Natural_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Persona_Natural_Pve);
        }

        [HttpGet]
        public ActionResult PersonaNaturalPve(string XID_PERSONA_NATURAL_PVE = "")
        {
            T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve = null;

            if (String.IsNullOrEmpty(XID_PERSONA_NATURAL_PVE))
            {
                o_Genm_Persona_Natural_Pve = new T_GENM_PERSONA_NATURAL_PVE();
            }
            else
            {
                o_Genm_Persona_Natural_Pve = new T_GENM_USUARIO_PVE_LN().prd_Get_Persona_Natural_Pve(XID_PERSONA_NATURAL_PVE);
            }

            ViewBag.SelTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();
            ViewBag.SelPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.SelPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_list_juridicas();
            
            return PartialView("_PersonaNaturalPve", o_Genm_Persona_Natural_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSavePersonaNaturalPve(T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GENM_PERSONA_NATURAL_PVE>(o_Genm_Persona_Natural_Pve);

                if (valido)
                {
                    var fileNameImagenFigura = String.Empty;

                    if (!Utiles.SaveFileBase(o_Genm_Persona_Natural_Pve.XURL_FOTOGRAFIA, "CarpetaPve", out fileNameImagenFigura))
                    {
                        lista.Add("XURL_FOTOGRAFIA", "Se ha producido un error al subir el archivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (String.IsNullOrEmpty(o_Genm_Persona_Natural_Pve.XID_PERSONA_NATURAL_PVE))
                    {
                        o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA = fileNameImagenFigura;
                        o_Genm_Persona_Natural_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Persona_Natural_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_USUARIO_PVE_LN().prd_Insert_Persona_Natural_Pve(o_Genm_Persona_Natural_Pve);
                    }
                    else
                    {
                        if (o_Genm_Persona_Natural_Pve.FLG_REMOVER_FOTOGRAFIA)
                        {
                            Utiles.DeleteFileBase(o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA, "CarpetaPve");
                            o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA = String.Empty;
                        }
                        
                        if (!String.IsNullOrEmpty(fileNameImagenFigura))
                        {
                            o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA = fileNameImagenFigura;
                        }

                        o_Genm_Persona_Natural_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Persona_Natural_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_USUARIO_PVE_LN().prd_Update_Persona_Natural_Pve(o_Genm_Persona_Natural_Pve);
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

        [UserSystem]
        public ActionResult DownloadFotografia(string XID_PERSONA_NATURAL_PVE)
        {
            if (String.IsNullOrEmpty(XID_PERSONA_NATURAL_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Persona_Natural_Pve = new T_GENM_USUARIO_PVE_LN().prd_Get_Persona_Natural_Pve(XID_PERSONA_NATURAL_PVE);

            if (o_Genm_Persona_Natural_Pve == null)
            {
                return HttpNotFound();
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaPve"];

            var path = Path.Combine(@"\\" + serverName, dirName, o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO += Path.GetExtension(o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA);

            return File(path, "application/pdf", o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO);
        }
    }
}

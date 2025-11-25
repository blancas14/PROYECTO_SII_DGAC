using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveRolPreguntaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchRolPreguntaPve(T_MAE_ROL_PREGUNTA_PVE p_Mae_Rol_Pregunta_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Search_Rol_Pregunta_Pve(p_Mae_Rol_Pregunta_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Rol_Pregunta_Pve);
        }

        [HttpGet]
        public ActionResult RolPreguntaPve(string XID_ROL_PREGUNTA_PVE = "")
        {
            T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve = null;

            if (String.IsNullOrEmpty(XID_ROL_PREGUNTA_PVE))
            {
                o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE();
            }
            else
            {
                o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Get_Rol_Pregunta_Pve(XID_ROL_PREGUNTA_PVE);
            }

            return PartialView("_RolPreguntaPve", o_Mae_Rol_Pregunta_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveRolPreguntaPve(T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var fileName = String.Empty;

                    if (!Utiles.SaveFileBase(o_Mae_Rol_Pregunta_Pve.XURL_IMAGEN, "CarpetaPve", out fileName))
                    {
                        lista.Add("XURL_IMAGEN", "Se ha producido un error al subir el archivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (String.IsNullOrEmpty(o_Mae_Rol_Pregunta_Pve.XID_ROL_PREGUNTA_PVE))
                    {
                        o_Mae_Rol_Pregunta_Pve.URL_IMAGEN = fileName;
                        o_Mae_Rol_Pregunta_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Rol_Pregunta_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Insert_Rol_Pregunta_Pve(o_Mae_Rol_Pregunta_Pve);
                    }
                    else
                    {
                        o_Mae_Rol_Pregunta_Pve.URL_IMAGEN = fileName.OrDefault(o_Mae_Rol_Pregunta_Pve.URL_IMAGEN);
                        o_Mae_Rol_Pregunta_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Rol_Pregunta_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Update_Rol_Pregunta_Pve(o_Mae_Rol_Pregunta_Pve);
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
        public ActionResult DownloadImagen(string URL_IMAGEN)
        {
            if (String.IsNullOrEmpty(URL_IMAGEN))
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = String.Empty;

            if (!Utiles.ReadFileBase(URL_IMAGEN, "CarpetaPve", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            return File(fileContents, contentType, URL_IMAGEN);
        }
    }
}

using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveFileServerController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoArchivoPve = new T_MAE_TIPO_ARCHIVO_PVE_LN().prd_Select_Tipo_Archivo_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchArchivoExamenPve(T_MAE_ARCHIVO_EXAMEN_PVE p_Mae_Archivo_Examen_Pve)
        {
            var l_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Search_Archivo_Examen_Pve(p_Mae_Archivo_Examen_Pve);

            return JsonData(l_Mae_Archivo_Examen_Pve);
        }

        [HttpGet]
        public ActionResult FolderArchivoPve(string XID_ARCHIVO_EXAMEN_PVE = "", string XP_ID_ARCHIVO_EXAMEN_PVE = "")
        {
            T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve = null;

            if (String.IsNullOrEmpty(XID_ARCHIVO_EXAMEN_PVE))
            {
                o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE()
                {
                    ID_TIPO_ARCHIVO_PVE = (Int32)EnumTipoArchivoPve.Folder,
                    XP_ID_ARCHIVO_EXAMEN_PVE = XP_ID_ARCHIVO_EXAMEN_PVE
                };
            }
            else
            {
                o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Get_Archivo_Examen_Pve(XID_ARCHIVO_EXAMEN_PVE);
            }

            return PartialView("_FolderArchivoPve", o_Mae_Archivo_Examen_Pve);
        }

        [HttpGet]
        public ActionResult ArchivoExamenPve(string XID_ARCHIVO_EXAMEN_PVE = "", string XP_ID_ARCHIVO_EXAMEN_PVE = "")
        {
            T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve = null;

            if (String.IsNullOrEmpty(XID_ARCHIVO_EXAMEN_PVE))
            {
                o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE()
                {
                    XP_ID_ARCHIVO_EXAMEN_PVE = XP_ID_ARCHIVO_EXAMEN_PVE
                };
            }
            else
            {
                o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Get_Archivo_Examen_Pve(XID_ARCHIVO_EXAMEN_PVE);
            }

            return PartialView("_ArchivoExamenPve", o_Mae_Archivo_Examen_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveArchivoExamenPve(T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var fileName = String.Empty;

                    if (String.IsNullOrEmpty(o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE))
                    {
                        if (!Utiles.SaveFileBase(o_Mae_Archivo_Examen_Pve.XURL_ARCHIVO, "CarpetaRepoPve", out fileName))
                        {
                            lista.Add("*", "Se ha producido un error al subir el archivo.");

                            return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                        }

                        o_Mae_Archivo_Examen_Pve.URL_ARCHIVO = fileName;
                        o_Mae_Archivo_Examen_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Archivo_Examen_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Insert_Archivo_Examen_Pve(o_Mae_Archivo_Examen_Pve);
                    }
                    else
                    {
                        if (!Utiles.ReplaceFileBase(o_Mae_Archivo_Examen_Pve.XURL_ARCHIVO, "CarpetaRepoPve", o_Mae_Archivo_Examen_Pve.URL_ARCHIVO, out fileName))
                        {
                            lista.Add("*", "Se ha producido un error al subir el archivo.");

                            return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                        }

                        o_Mae_Archivo_Examen_Pve.URL_ARCHIVO = fileName;
                        o_Mae_Archivo_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Archivo_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Update_Archivo_Examen_Pve(o_Mae_Archivo_Examen_Pve);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"], Data = result["data"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteArchivoExamenPve(T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Mae_Archivo_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                o_Mae_Archivo_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Delete_Archivo_Examen_Pve(o_Mae_Archivo_Examen_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult DirectDownloadArchivoExamenPve(string URL_ARCHIVO)
        {
            if (String.IsNullOrEmpty(URL_ARCHIVO))
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = String.Empty;

            if (!Utiles.ReadFileBase(URL_ARCHIVO, "CarpetaRepoPve", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            return File(fileContents, contentType, URL_ARCHIVO);
        }

        [HttpPost]
        public ActionResult DownloadArchivoExamenPve(string XID_ARCHIVO_EXAMEN_PVE)
        {
            if (String.IsNullOrEmpty(XID_ARCHIVO_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            var o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE_LN().prd_Get_Archivo_Examen_Pve(XID_ARCHIVO_EXAMEN_PVE);

            if (o_Mae_Archivo_Examen_Pve == null)
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = String.Empty;

            if (!Utiles.ReadFileBase(o_Mae_Archivo_Examen_Pve.URL_ARCHIVO, "CarpetaRepoPve", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

            return File(fileContents, contentType, o_Mae_Archivo_Examen_Pve.DESCRIPCION);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult FileManager(T_MAE_ARCHIVO_EXAMEN_PVE p_Mae_Archivo_Examen_Pve)
        {
            return PartialView("_FileManager", p_Mae_Archivo_Examen_Pve);
        }
    }
}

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
    public class PveBancoPreguntaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTemaPve = new T_MAE_TEMA_PVE_LN().prd_Select_Tema_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchBancoPreguntaPve(T_GENM_BANCO_PREGUNTA_PVE p_Genm_Banco_Pregunta_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE_LN().prd_Search_Banco_Pregunta_Pve(p_Genm_Banco_Pregunta_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Banco_Pregunta_Pve);
        }

        [HttpGet]
        public ActionResult BancoPreguntaPve(string XID_BANCO_PREGUNTA_PVE = "")
        {
            T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve = null;

            if (String.IsNullOrEmpty(XID_BANCO_PREGUNTA_PVE))
            {
                o_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE();
            }
            else
            {
                o_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE_LN().prd_Get_Banco_Pregunta_Pve(XID_BANCO_PREGUNTA_PVE);
            }

            ViewBag.SelTemaPve = new T_MAE_TEMA_PVE_LN().prd_Select_Tema_Pve();

            return PartialView("_BancoPreguntaPve", o_Genm_Banco_Pregunta_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveBancoPreguntaPve(T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GENM_BANCO_PREGUNTA_PVE>(o_Genm_Banco_Pregunta_Pve);

                if (valido)
                {
                    var fileNameImagenFigura = String.Empty;

                    if (!Utiles.SaveFileBase(o_Genm_Banco_Pregunta_Pve.XURL_FOTOGRAFIA, "CarpetaBancoPregunta", out fileNameImagenFigura))
                    {
                        lista.Add("XURL_FOTOGRAFIA", "Se ha producido un error al subir el archivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (String.IsNullOrEmpty(o_Genm_Banco_Pregunta_Pve.XID_BANCO_PREGUNTA_PVE))
                    {
                        o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA = fileNameImagenFigura;
                        o_Genm_Banco_Pregunta_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Banco_Pregunta_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_BANCO_PREGUNTA_PVE_LN().prd_Insert_Banco_Pregunta_Pve(o_Genm_Banco_Pregunta_Pve);
                    }
                    else
                    {
                        if (o_Genm_Banco_Pregunta_Pve.FLG_REMOVER_FOTOGRAFIA)
                        {
                            Utiles.DeleteFileBase(o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA, "CarpetaBancoPregunta");
                            o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA = String.Empty;
                        }
                        else if (!String.IsNullOrEmpty(fileNameImagenFigura))
                        {
                            o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA = fileNameImagenFigura;
                        }

                        o_Genm_Banco_Pregunta_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Banco_Pregunta_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_BANCO_PREGUNTA_PVE_LN().prd_Update_Banco_Pregunta_Pve(o_Genm_Banco_Pregunta_Pve);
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
        public ActionResult DownloadFotografia(string XID_BANCO_PREGUNTA_PVE)
        {
            if (String.IsNullOrEmpty(XID_BANCO_PREGUNTA_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE_LN().prd_Get_Banco_Pregunta_Pve(XID_BANCO_PREGUNTA_PVE);

            if (o_Genm_Banco_Pregunta_Pve == null)
            {
                return HttpNotFound();
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaBancoPregunta"];

            var path = Path.Combine(@"\\" + serverName, dirName, o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            o_Genm_Banco_Pregunta_Pve.COD_PREGUNTA += Path.GetExtension(o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA);

            return File(path, "application/pdf", o_Genm_Banco_Pregunta_Pve.COD_PREGUNTA);
        }
    }
}

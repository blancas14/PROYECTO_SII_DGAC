using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PvePreguntaExamenController : baseController
    {
        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult PreguntaExamenPve(string XID_PREGUNTA_EXAMEN_PVE = "", string XID_VERSION_EXAMEN_PVE = "", string XID_ESTRUCTURA_PREGUNTA_PVE = "")
        {
            T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve = null;

            if (string.IsNullOrEmpty(XID_PREGUNTA_EXAMEN_PVE))
            {
                o_Genm_Pregunta_Examen_Pve = new T_GENM_PREGUNTA_EXAMEN_PVE()
                {
                    XID_VERSION_EXAMEN_PVE = XID_VERSION_EXAMEN_PVE,
                    XID_ESTRUCTURA_PREGUNTA_PVE = XID_ESTRUCTURA_PREGUNTA_PVE,
                    ID_TIPO_ARCHIVO_PVE = Convert.ToInt32(EnumTipoArchivoPve.Imagen)
                };
            }
            else
            {
                o_Genm_Pregunta_Examen_Pve = new T_GENM_PREGUNTA_EXAMEN_PVE_LN().prd_Get_Pregunta_Examen_Pve(XID_PREGUNTA_EXAMEN_PVE);
            }

            var o_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Get_Estructura_Pregunta_Pve(o_Genm_Pregunta_Examen_Pve.XID_ESTRUCTURA_PREGUNTA_PVE);

            if (o_Mae_Estructura_Pregunta_Pve != null)
            {
                o_Genm_Pregunta_Examen_Pve.ID_FORMATO_PREGUNTA_PVE = o_Mae_Estructura_Pregunta_Pve.ID_FORMATO_PREGUNTA_PVE;
                o_Genm_Pregunta_Examen_Pve.DESC_FORMATO_PREGUNTA = o_Mae_Estructura_Pregunta_Pve.DESC_FORMATO_PREGUNTA;

                ViewBag.SelRolPreguntaPve = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Select_Rol_Pregunta_Pve();

                switch ((EnumFormatoPreguntaPve)o_Genm_Pregunta_Examen_Pve.ID_FORMATO_PREGUNTA_PVE)
                {
                    case EnumFormatoPreguntaPve.WritingEditing:
                        return PartialView("_WritingEditing", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.ReadingComprehension:
                        return PartialView("_ReadingComprehension", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.MultipleOpenQuestions:
                        return PartialView("_MultipleOpenQuestions", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.CreateStoryFromPictures:
                        return PartialView("_CreateStoryFromPictures", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.DescribePictures:
                        return PartialView("_DescribePictures", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.MultipleChoice:
                        return PartialView("_MultipleChoice", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.RolePlay:
                        return PartialView("_RolePlay", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.ProvideSolution:
                        return PartialView("_ProvideSolution", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.OralReportAudioExchange:
                        return PartialView("_OralReportAudioExchange", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.OralReportAudioTable:
                        return PartialView("_OralReportAudioTable", o_Genm_Pregunta_Examen_Pve);
                    case EnumFormatoPreguntaPve.InformativeSlide:
                        return PartialView("_InformativeSlide", o_Genm_Pregunta_Examen_Pve);
                    default:
                        return HttpNotFound();
                }
            }

            return HttpNotFound();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPartePreguntaExamen(T_GEND_PARTE_PREGUNTA_EXAMEN p_Gend_Parte_Pregunta_Examen)
        {
            var l_Gend_Parte_Pregunta_Examen = new T_GEND_PARTE_PREGUNTA_EXAMEN_LN().prd_Search_Parte_Pregunta_Examen(p_Gend_Parte_Pregunta_Examen);

            return JsonData(l_Gend_Parte_Pregunta_Examen);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Preview(string XID_PREGUNTA_EXAMEN_PVE = "")
        {
            T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve = null;

            if (string.IsNullOrEmpty(XID_PREGUNTA_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            o_Genm_Pregunta_Examen_Pve = new T_GENM_PREGUNTA_EXAMEN_PVE_LN().prd_Get_Pregunta_Examen_Pve(XID_PREGUNTA_EXAMEN_PVE);

            ViewBag.SelRolPreguntaPve = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Select_Rol_Pregunta_Pve();
            ViewBag.SelRolPartePreguntaExamen = new T_GEND_PARTE_PREGUNTA_EXAMEN_LN().prd_Select_Parte_Pregunta_Examen(XID_PREGUNTA_EXAMEN_PVE);

            return PartialView("_PreguntaExamenPve", o_Genm_Pregunta_Examen_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateInput(false)]
        public ActionResult AjaxSavePreguntaExamenPve(T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (o_Genm_Pregunta_Examen_Pve.ID_FORMATO_PREGUNTA_PVE != Convert.ToInt32(EnumFormatoPreguntaPve.InformativeSlide) && o_Genm_Pregunta_Examen_Pve.List_Parte_Pregunta_Examen.Count() == 0)
                    {
                        lista.Add("*", "Ingrese los datos de Registro de Pregunta.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (string.IsNullOrEmpty(o_Genm_Pregunta_Examen_Pve.XID_PREGUNTA_EXAMEN_PVE))
                    {
                        o_Genm_Pregunta_Examen_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Pregunta_Examen_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_PREGUNTA_EXAMEN_PVE_LN().prd_Insert_Pregunta_Examen_Pve(o_Genm_Pregunta_Examen_Pve);
                    }
                    else
                    {
                        o_Genm_Pregunta_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Pregunta_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_PREGUNTA_EXAMEN_PVE_LN().prd_Update_Pregunta_Examen_Pve(o_Genm_Pregunta_Examen_Pve);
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
        public ActionResult DownloadImagen(string XID_ROL_PREGUNTA_PVE)
        {
            if (string.IsNullOrEmpty(XID_ROL_PREGUNTA_PVE))
            {
                return HttpNotFound();
            }

            var o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE_LN().prd_Get_Rol_Pregunta_Pve(XID_ROL_PREGUNTA_PVE);

            if (o_Mae_Rol_Pregunta_Pve == null)
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = string.Empty;

            if (!Utiles.ReadFileBase(o_Mae_Rol_Pregunta_Pve.URL_IMAGEN, "CarpetaPve", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            return File(fileContents, contentType, o_Mae_Rol_Pregunta_Pve.DESCRIPCION);
        }
    }
}


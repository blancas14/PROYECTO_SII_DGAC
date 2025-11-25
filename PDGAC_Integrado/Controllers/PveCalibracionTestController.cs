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

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveCalibracionTestController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_EVALUACION_COMLING_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE) || string.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Calibracion_Test_Pve = new T_GENM_CALIBRACION_TEST_PVE();
            o_Genm_Calibracion_Test_Pve.XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE;
            o_Genm_Calibracion_Test_Pve.XID_EVALUADOR_PVE = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
            o_Genm_Calibracion_Test_Pve.FEC_REG= Variables.FechaHoy;
            o_Genm_Calibracion_Test_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            var result = new T_GENM_CALIBRACION_TEST_PVE_LN().prd_Insert_Calibracion_Test_Pve(o_Genm_Calibracion_Test_Pve);

            if (!Convert.ToBoolean(result["flag"]))
            {
                TempData["mensaje"] = result["message"].ToString();

                return RedirectToAction("Index", "PveCalificacionComling");
            }

            o_Genm_Calibracion_Test_Pve = new T_GENM_CALIBRACION_TEST_PVE_LN().prd_Get_Calibracion_Test_Pve(result["XID_CALIBRACION_TEST_PVE"].ToString());

            return View(o_Genm_Calibracion_Test_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialPregExamCalibracion(string XID_CALIBRACION_TEST_PVE = "", int NRO_PREGUNTA = 0)
        {
            if (string.IsNullOrEmpty(XID_CALIBRACION_TEST_PVE))
            {
                return HttpNotFound();
            }

            var o_Gend_Preg_Exam_Calibracion = new T_GENM_CALIBRACION_TEST_PVE_LN().prd_Get_Preg_Exam_Calibracion(XID_CALIBRACION_TEST_PVE, NRO_PREGUNTA);

            if (o_Gend_Preg_Exam_Calibracion == null)
            {
                return HttpNotFound();
            }

            return PartialView("_PregExamCalibracion", o_Gend_Preg_Exam_Calibracion);
        }
        
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSavePregExamCalibracion(T_GEND_PREG_EXAM_CALIBRACION o_Gend_Preg_Exam_Calibracion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Gend_Preg_Exam_Calibracion.XID_EVALUADOR_PVE = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
                    o_Gend_Preg_Exam_Calibracion.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Preg_Exam_Calibracion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CALIBRACION_TEST_PVE_LN().prd_Update_Preg_Exam_Calibracion(o_Gend_Preg_Exam_Calibracion);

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

        public ActionResult PartialCalibracionTestPve(string XID_CALIBRACION_TEST_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_CALIBRACION_TEST_PVE))
            {
                return HttpNotFound();
            }

            var o_Gend_Preg_Exam_Calibracion = new T_GENM_CALIBRACION_TEST_PVE_LN().prd_Get_Calibracion_Test_Pve(XID_CALIBRACION_TEST_PVE);

            if (o_Gend_Preg_Exam_Calibracion == null)
            {
                return HttpNotFound();
            }

            return PartialView("_Index", o_Gend_Preg_Exam_Calibracion);
        }
    }
}

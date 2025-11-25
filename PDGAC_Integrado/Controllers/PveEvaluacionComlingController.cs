using Componentes;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveEvaluacionComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelExamenComlingPve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Select_Examen_Comling_Pve();
            ViewBag.SelEstadoExamenPve = new T_MAE_ESTADO_EXAMEN_PVE_LN().prd_Select_Estado_Examen_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEvaluacionComlingPve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Search_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve, NumPag, CantRegxPag);
            foreach(var item in l_Genm_Evaluacion_Comling_Pve)
            {
                
                var asignados = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(item.XID_EVALUACION_COMLING_PVE);

                //item.DESC_EVALUADOR = "<ul style='padding-left: 16px; margin: 0; font-size: 12px;'>" +
                //                    string.Join("", asignados.Select(x =>
                //                        $"<li>{x.NOMBRE_COMPLETO} ({x.DESC_TIPO_EVALUADOR_PVE})</li>")) +
                //                    "</ul>";
                if(asignados.Count>0)
                {
                    item.DESC_EVALUADOR = "Asignados: "+ asignados.Count().ToString();
                }
            }

            return JsonDataKendoGrid(l_Genm_Evaluacion_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectUsuarioPve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!String.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpGet]
        public ActionResult Details(string XID_EVALUACION_COMLING_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_Details", o_Genm_Evaluacion_Comling_Pve);
        }

        [HttpGet]
        public ActionResult EvaluatorDetails(string XID_EVALUACION_COMLING_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }
            ViewBag.XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE;
            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_EvaluatorDetails", o_Genm_Evaluacion_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEvaluatorsComlingPve(T_GENM_EVALUADOR_PVE p_Genm_Evaluador_Pve, int NumPag = 0, int CantRegxPag = 10, string XID_EVALUACION_COMLING_PVE = "")
        {

            var l_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE_LN().prd_Search_Evaluador_Pve(p_Genm_Evaluador_Pve, NumPag, CantRegxPag);
            var l_Genm_EvaluadorAsingdos_Pve = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);
           var evaluadoresDisponibles = l_Genm_Evaluador_Pve
                                                    .Where(e => !l_Genm_EvaluadorAsingdos_Pve.Any(a => a.ID_EVALUADOR_PVE == e.XID_EVALUADOR_PVE))
                                                    .ToList();

            return JsonData(evaluadoresDisponibles);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEvaluatorAsignadosPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            var l_Genm_Evaluador_Pve = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);


            return JsonData(l_Genm_Evaluador_Pve);
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxUpdateNroCalificador(string XID_EVALUACION_COMLING_PVE, int NRO_CALIFICADOR)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var asignados = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);

                    if (asignados.Count > NRO_CALIFICADOR)
                    {
                        return Json(new
                        {
                            Rpta = false,
                            Message = $"No puedes reducir el número de calificadores a {NRO_CALIFICADOR} porque ya hay {asignados.Count} calificadores asignados."
                        }, JsonRequestBehavior.AllowGet);
                    }
                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_updateNroCalificador(XID_EVALUACION_COMLING_PVE, NRO_CALIFICADOR);
                    return Json(new
                    {
                        Rpta = Convert.ToBoolean(result["flag"]),
                        Message = result["message"]
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveAsignacionEvaluatorComlingPve(string XID_EVALUACION_COMLING_PVE, string XID_EVALUADOR_PVE)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    // Obtener datos de evaluación y asignados actuales
                    var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);
                    var asignados = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);

                    // Validar máximo de calificadores permitidos
                    if (asignados.Count >= o_Genm_Evaluacion_Comling_Pve.NRO_CALIFICADOR)
                    {
                        return Json(new
                        {
                            Rpta = false,
                            Message = $"No se puede asignar más de {o_Genm_Evaluacion_Comling_Pve.NRO_CALIFICADOR} calificadores."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_RegistrarAsignacion(new T_GENM_CALIFICACION_USUARIO
                    {
                        ID_USUARIO_CALIFICADOR = XID_EVALUADOR_PVE,
                        ID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE,
                        USUARIO_ASIGNADOR = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE,
                        ESTADO = "ACTIVO"
                    });

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        return Json(new { Rpta = false, Errors = result["message"] }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteAsignacionEvaluatorComlingPve(string XID_EVALUACION_COMLING_PVE, string XID_EVALUADOR_PVE)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    // Validar si el evaluador ya inició calificación
                    var calificaciones = new T_GENM_CALIFICACION_COMLING_PVE_LN()
                        .prd_Get_Calificacion_Evaluador_Pve(XID_EVALUACION_COMLING_PVE, XID_EVALUADOR_PVE);

                    var haIniciadoCalificacion = calificaciones != null && (
                        (calificaciones.Respuestas != null && calificaciones.Respuestas.Any()) ||
                        (calificaciones.ScoreParcial != null && calificaciones.ScoreParcial.Any()) ||
                        !string.IsNullOrWhiteSpace(calificaciones.COMENTARIO)
                    );

                    if (haIniciadoCalificacion)
                    {
                        return Json(new
                        {
                            Rpta = false,
                            Message = "No se puede eliminar esta asignación porque el evaluador ya ha iniciado la calificación."
                        }, JsonRequestBehavior.AllowGet);
                    }


                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_EliminarAsignacion(new T_GENM_CALIFICACION_USUARIO
                    {
                        ID_USUARIO_CALIFICADOR = XID_EVALUADOR_PVE,
                        ID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE

                    });

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        return Json(new { Rpta = false, Errors = result["message"] }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = "No se pudo eliminar la asignación. Validación fallida." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = "Ocurrió un error al eliminar la asignación: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        public ActionResult SwitchEvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmEvaluacionComlingPve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_SwitchEvaluacionComlingPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSwitchEvaluacionComlingPve(V_SWITCH_EVALUACION_COMLING_PVE v_Switch_Evaluacion_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Eval_Comling = new T_GEND_MONITOREO_EXAM_COMLING();

                    o_Gend_Monitoreo_Eval_Comling.XID_EVALUACION_COMLING_PVE = v_Switch_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE;
                    o_Gend_Monitoreo_Eval_Comling.DESCRIPCION = v_Switch_Evaluacion_Comling_Pve.MOTIVO;
                    o_Gend_Monitoreo_Eval_Comling.FLG_ESTADO = v_Switch_Evaluacion_Comling_Pve.FLG_ESTADO;
                    o_Gend_Monitoreo_Eval_Comling.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Eval_Comling.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Switch_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Eval_Comling);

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

        //[HttpGet]
        //public ActionResult RatingEvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        //{
        //    if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
        //    {
        //        return HttpNotFound();
        //    }

        //    var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

        //    ViewBag.SelSeccion_Dimension = new T_GEND_EST_SECCION_DIMENSION_LN().prd_Search_Est_Seccion_Dimension(new T_GEND_EST_SECCION_DIMENSION { XID_ESTRUCTURA_EXAMEN_PVE = o_Genm_Evaluacion_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE, FLG_ESTADO = true });
        //    ViewBag.SelEstructuraPartePve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Select_Estructura_Parte_Pve(o_Genm_Evaluacion_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE);
        //    ViewBag.SelDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();
        //    ViewBag.ObjEvaluadorPve = new T_GENM_EVALUADOR_PVE_LN().prd_Get_Evaluador_Pve_Por_User(VariablesWeb.oT_Genm_Usuario.XUSUARIO);

        //    return View(o_Genm_Evaluacion_Comling_Pve);
        //}

        //[HttpPost]
        //[AjaxOnly]
        //public ActionResult AjaxSaveRatingFormComlingPve(V_RATING_FORM_COMLING_PVE v_Rating_Form_Comling_Pve)
        //{
        //    Dictionary<string, object> result = new Dictionary<string, object>();
        //    Dictionary<string, object> lista = new Dictionary<string, object>();

        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
        //            o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = v_Rating_Form_Comling_Pve.XID_EVALUACION_COMLING_PVE;
        //            o_Genm_Evaluacion_Comling_Pve.PRONUNCIACION = v_Rating_Form_Comling_Pve.PRONUNCIACION;
        //            o_Genm_Evaluacion_Comling_Pve.ESTRUCTURA = v_Rating_Form_Comling_Pve.ESTRUCTURA;
        //            o_Genm_Evaluacion_Comling_Pve.VOCABULARIO = v_Rating_Form_Comling_Pve.VOCABULARIO;
        //            o_Genm_Evaluacion_Comling_Pve.FLUIDEZ = v_Rating_Form_Comling_Pve.FLUIDEZ;
        //            o_Genm_Evaluacion_Comling_Pve.COMPRENSION = v_Rating_Form_Comling_Pve.COMPRENSION;
        //            o_Genm_Evaluacion_Comling_Pve.INTERACCIONES = v_Rating_Form_Comling_Pve.INTERACCIONES;
        //            o_Genm_Evaluacion_Comling_Pve.RESULTADO_FINAL = v_Rating_Form_Comling_Pve.RESULTADO_FINAL;
        //            o_Genm_Evaluacion_Comling_Pve.FEC_REG = Variables.FechaHoy;
        //            o_Genm_Evaluacion_Comling_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

        //            result = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Update_Evaluacion_Comling_Pve(o_Genm_Evaluacion_Comling_Pve);

        //            if (!Convert.ToBoolean(result["flag"]))
        //            {
        //                lista.Add("*", result["message"].ToString());

        //                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
        //            }

        //            return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
        //        }

        //        return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        lista.Add("*", ex.Message);

        //        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        public ActionResult DownloadFormatoReporte(string XID_EVALUACION_COMLING_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            if (o_Genm_Evaluacion_Comling_Pve == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptFormatoReporte.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EVALUACION_COMLING_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey) });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            var fileDownloadName = String.Format("{0}.pdf", o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO.Replace(" ", "_"));

            return File(beReporte.REPORTE, "application/pdf", fileDownloadName);
        }
    }
}

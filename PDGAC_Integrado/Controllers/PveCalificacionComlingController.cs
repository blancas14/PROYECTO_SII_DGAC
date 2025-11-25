using DocumentFormat.OpenXml.EMMA;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using Microsoft.AspNet.SignalR;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;


namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveCalificacionComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = date;
            ViewBag.fecha2 = new DateTime(date.Year, date.Month, 1).AddMonths(1).AddDays(-1);
            return View();
        }
        [HttpGet]
        public ActionResult InterRating(string XID_EVALUACION_COMLING_PVE = "", string XID_ESTRUCTURA_EXAMEN_PVE = "", string XID_VERSION_EXAMEN_PVE = "", string XID_RATING_FORM_PVE = "")
        {
            V_EvaluacionRespuestaViewModel outputModel = new V_EvaluacionRespuestaViewModel();
            var l_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Search_Dim_Evaluacion_Pve(new T_MAE_DIM_EVALUACION_PVE { FLG_ESTADO = true }, 1, 20);
            outputModel.dimenciones = l_Mae_Dim_Evaluacion_Pve;

            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
            o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

           

            List<T_GENM_RESULTA_INTRA_RATING> l_Mae_Result_Intra_Rating = new List<T_GENM_RESULTA_INTRA_RATING>();
            T_GENM_RE_INTRA_RATING l_Mae_Result_Inter_Rating = new T_GENM_RE_INTRA_RATING();
            l_Mae_Result_Intra_Rating = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Search_Resulta_Intra_Rating(XID_EVALUACION_COMLING_PVE, null);
            l_Mae_Result_Inter_Rating = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Search_Resulta_Inter_Rating(XID_EVALUACION_COMLING_PVE, VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);

            ViewBag.ResultIntraRating = l_Mae_Result_Intra_Rating;

            var xObjeto = l_Mae_Result_Intra_Rating.FirstOrDefault(obj => obj.ID_USUARIO_CALIFICADOR == VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);
            string dscTpEvaluador = "";
            int idTpEvaluador=-1;
            if (xObjeto != null)
            {
                dscTpEvaluador = xObjeto.DESC_TIPO_EVALUADOR_PVE.ToLower().Trim();
                idTpEvaluador = xObjeto.ID_TIPO_EVALUADOR_PVE;
            }

            outputModel.EVALUACION = new T_GEND_EVALUACION_COMLING()
            {
                XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE,
                XID_ESTRUCTURA_EXAMEN_PVE = XID_ESTRUCTURA_EXAMEN_PVE,
                XID_VERSION_EXAMEN_PVE = XID_VERSION_EXAMEN_PVE,
                XID_RATING_FORM_PVE = XID_RATING_FORM_PVE,
                CONFOR_CALIFI_LINGUISTICO = o_Genm_Evaluacion_Comling_Pve.CONFOR_CALIFI_LINGUISTICO,
                CONFOR_CALIFI_OPERACIONAL = o_Genm_Evaluacion_Comling_Pve.CONFOR_CALIFI_OPERACIONAL,
                DESC_TP_EVALUADOR = dscTpEvaluador,
                ID_TIPO_EVALUADOR_PVE= idTpEvaluador
            };



            ViewBag.ResultInterRating = l_Mae_Result_Inter_Rating.IntraRating;
            ViewBag.ResultInterComentarios = l_Mae_Result_Inter_Rating.comentarios;
            ViewBag.SelScoreComlingPve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Select_Score_Comling_Pve();
            ViewBag.NombreCompleto = VariablesWeb.oT_Genm_Usuario.NOMBRE_COMPLETO;
            return View(outputModel);
        }

        [HttpGet]
        public ActionResult Home(string XID_EVALUACION_COMLING_PVE = "", string XID_ESTRUCTURA_EXAMEN_PVE = "", string XID_VERSION_EXAMEN_PVE = "", string XID_RATING_FORM_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            V_CALIFICACION_MODEL result = new V_CALIFICACION_MODEL();

            var o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
            o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE;
            o_Genm_Evaluacion_Comling_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            var o_Genm_Version_Examen_Pve = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Get_Version_Examen_Pve(XID_VERSION_EXAMEN_PVE);

            var SelEstructuraExamenPve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Select_Estructura_Parte_Pve(XID_ESTRUCTURA_EXAMEN_PVE);
            List<T_GEND_EVALUACION_COMLING> O_Gend_evaluacion_end = new List<T_GEND_EVALUACION_COMLING>();
            O_Gend_evaluacion_end = new T_GEND_EVALUACION_COMLING_PREG_LN().prd_Get_Evaluacion_Comling(XID_EVALUACION_COMLING_PVE);
            var formatosCalificables = Enum.GetValues(typeof(EnumFormatoCalificatePve)).Cast<int>().ToList();
            // var evaluacionesCalificables = SelEstructuraExamenPve.Where(e => formatosCalificables.Contains(e.ID_FORMATO_PREGUNTA_PVE)).ToList();


            foreach (var partes in SelEstructuraExamenPve)
            {
                foreach (var seccion in partes.List_Estructura_Seccion_Pve)
                {
                    foreach (var pregunta in seccion.List_Estructura_Pregunta_Pve)
                    {
                        bool esCalificable = Enum.IsDefined(typeof(EnumFormatoCalificatePve), pregunta.ID_FORMATO_PREGUNTA_PVE);
                        var o_Genm_Pregunta_Examen_Pve = O_Gend_evaluacion_end.Where(o => o.DESC_ESTRUCTURA_PARTE == partes.DESCRIPCION && o.DESC_ESTRUCTURA_SECCION == seccion.DESCRIPCION && o.DESC_ESTRUCTURA_PREGUNTA == pregunta.DESCRIPCION).FirstOrDefault();
                        if (o_Genm_Pregunta_Examen_Pve != null)
                        {
                            pregunta.NRO_PREGUNTA = o_Genm_Pregunta_Examen_Pve.NRO_PREGUNTA;

                        }
                        pregunta.IS_CALIFICABLE = esCalificable;

                    }
                }

            }
            string resultado_comprension = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Resultados_Comling_Pve(XID_EVALUACION_COMLING_PVE);
            SelEstructuraExamenPve[2].DESCRIPCION = SelEstructuraExamenPve[2].DESCRIPCION +  " ( "+resultado_comprension+" puntos ) ";
            ViewBag.SelEstructuraExamenPve = SelEstructuraExamenPve;
            o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);
            result.version = o_Genm_Version_Examen_Pve;
            result.evaluacion = o_Genm_Evaluacion_Comling_Pve;

            result.XID_RATING_FORM_PVE = XID_RATING_FORM_PVE;

            return View(result);

        }
 
        [HttpGet]
        public ActionResult EvaluacionComlingPreg(string XID_EVALUACION_COMLING_PVE, int NRO_PREGUNTA, string XID_RATING_FORM_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
                return HttpNotFound();
            // ✅ Validar si el usuario está asignado como calificador
            var asignados = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);
            bool fueAsignado = asignados.Any(x => x.ID_EVALUADOR_PVE == VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);

            if (!fueAsignado)
            {
                return Json(new
                {
                    Rpta = false,
                    Message = "No estás asignado como calificador para esta evaluación."
                }, JsonRequestBehavior.AllowGet);
            }
            NRO_PREGUNTA = Math.Max(NRO_PREGUNTA, 1);
            var outputModel = new V_EvaluacionRespuestaViewModel();
            List<T_GENM_RESULTA_INTRA_RATING> l_Mae_Result_Rating = new List<T_GENM_RESULTA_INTRA_RATING>();


            ViewBag.SelScoreComlingPve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Select_Score_Comling_Pve();
            ViewBag.SelScoreDimencion = Enumerable.Range(1, 5).Select(i => new SelectListItem { Value = i.ToString(), Text = i.ToString() }).ToList();
            var l_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM_LN().prd_Search_Seccion_Rating_Form(new T_GEND_SECCION_RATING_FORM
            {
                XID_RATING_FORM_PVE = XID_RATING_FORM_PVE,
                FLG_ESTADO = true
            });
            var o_Gend_Evaluacion_Comling_Preg = new T_GEND_EVALUACION_COMLING_PREG_LN().prd_Get_Evaluacion_Comling_Preg_2(XID_EVALUACION_COMLING_PVE, NRO_PREGUNTA, 0);


            if (o_Gend_Evaluacion_Comling_Preg == null)
            {
                var l_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Search_Dim_Evaluacion_Pve(new T_MAE_DIM_EVALUACION_PVE { FLG_ESTADO = true }, 1, 20);
                l_Mae_Result_Rating = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Search_Resulta_Intra_Rating(XID_EVALUACION_COMLING_PVE, VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);
                List<T_MAE_DIM_EVALUACION_PVE> l_Dimenciones = new List<T_MAE_DIM_EVALUACION_PVE>();
                foreach (var item in l_Mae_Result_Rating)
                {
                    if (item.ID_DIM_RATING_FORM == "Final")
                    {
                        continue;
                    }
                    l_Dimenciones.Add(new T_MAE_DIM_EVALUACION_PVE()
                    {
                        DESCRIPCION = item.ID_DIM_RATING_FORM,
                        FLG_ESTADO= true,
                    });

                }
                if (l_Dimenciones.Count > 0)
                {
                    outputModel.dimenciones = l_Dimenciones;
                }
                else
                {
                    outputModel.dimenciones = l_Mae_Dim_Evaluacion_Pve;
                }

                outputModel.EVALUACION = new T_GEND_EVALUACION_COMLING
                {
                    XID_EVALUACION_COMLING_PREG = XID_EVALUACION_COMLING_PVE
                };
                ViewBag.ResultRating = l_Mae_Result_Rating;
                return PartialView("_EvaluacionComling", outputModel);
            }
            ViewBag.ResultRating = l_Mae_Result_Rating;
            o_Gend_Evaluacion_Comling_Preg.XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE;

            var RespuestaCalificacion = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Get_Calificacion_Comling_Pve(XID_EVALUACION_COMLING_PVE, NRO_PREGUNTA, VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);
            ViewBag.Respuestas = RespuestaCalificacion.Respuestas;
            ViewBag.ScoreParcial = RespuestaCalificacion.ScoreParcial;
            ViewBag.Estado = RespuestaCalificacion.ESTADO ?? "NUEVO";
            ViewBag.Comentario = RespuestaCalificacion.COMENTARIO;
            outputModel.EVALUACION = o_Gend_Evaluacion_Comling_Preg;
            outputModel.RESPUESTA = new T_GENM_PREGUNTA_EXAM_LNG();

            List<T_GEND_EVALUACION_COMLING> O_Gend_evaluacion_end = new List<T_GEND_EVALUACION_COMLING>();
            O_Gend_evaluacion_end = new T_GEND_EVALUACION_COMLING_PREG_LN().prd_Get_Evaluacion_Comling(XID_EVALUACION_COMLING_PVE);
            var formatosCalificables = Enum.GetValues(typeof(EnumFormatoCalificatePve)).Cast<int>().ToList();
            var ultimasPreguntasPorSeccion = O_Gend_evaluacion_end
                   .Where(e => formatosCalificables.Contains(e.ID_FORMATO_PREGUNTA_PVE))
                  .GroupBy(e => new { e.DESC_ESTRUCTURA_PARTE, e.DESC_ESTRUCTURA_SECCION })
                  .Select(g => new
                  {
                      Parte = g.Key.DESC_ESTRUCTURA_PARTE,
                      Seccion = g.Key.DESC_ESTRUCTURA_SECCION,
                      NroPreguntaFinal = g.Max(e => e.NRO_PREGUNTA)
                  })
                  .ToList();

            bool esUltimaPreguntaSeccion = ultimasPreguntasPorSeccion.Any(x =>
                                    x.Parte == o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PARTE &&
                                    x.Seccion == o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_SECCION &&
                                    x.NroPreguntaFinal == o_Gend_Evaluacion_Comling_Preg.NRO_PREGUNTA);
            ViewBag.esUltimaPreguntaSeccion = esUltimaPreguntaSeccion;
            var nroPrimeraPreguntaCalificable = O_Gend_evaluacion_end
                                                .Where(e => formatosCalificables.Contains(e.ID_FORMATO_PREGUNTA_PVE))
                                                .OrderBy(e => e.NRO_PREGUNTA)
                                                .Select(e => e.NRO_PREGUNTA)
                                                .FirstOrDefault();
            ViewBag.PrimeraPregunta = NRO_PREGUNTA == nroPrimeraPreguntaCalificable;

            outputModel.ratingform = l_Gend_Seccion_Rating_Form
                .Where(p => p.DESC_ESTRUCTURA_PARTE_PVE == o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_PARTE &&
                            p.DESC_ESTRUCTURA_SECCION_PVE == o_Gend_Evaluacion_Comling_Preg.DESC_ESTRUCTURA_SECCION)
                .ToList();

            // Asignar dimenciones si ya existen score parciales
            if (RespuestaCalificacion.ScoreParcial.Any() && outputModel.ratingform.Any())
            {
                outputModel.ratingform[0].List_Dim_Score_Rating = RespuestaCalificacion.ScoreParcial
                    .Select(item => new T_GEND_DIM_SCORE_RATING
                    {
                        DESC_DIM_EVALUACION_PVE = item.DESC_DIM_EVALUACION_PVE,
                        XID_DIM_SCORE_RATING = item.ID_DIM_EVALUACION_PVE
                    }).ToList();
            }

            switch ((EnumFormatoPreguntaPve)o_Gend_Evaluacion_Comling_Preg.ID_FORMATO_PREGUNTA_PVE)
            {
                //case EnumFormatoPreguntaPve.OpenQuestionWMCQ:
                //    return PartialView("_1_OpenQuestionMCQ", outputModel);
                case EnumFormatoPreguntaPve.WritingEditing:
                    return PartialView("_2_EscrituraRedaccion", outputModel);
                case EnumFormatoPreguntaPve.ReadingComprehension:
                    return PartialView("_3_ReadingComprehesion", outputModel);
                case EnumFormatoPreguntaPve.MultipleOpenQuestions:
                    return PartialView("_4_MultipleOpenQuestions", outputModel);
                case EnumFormatoPreguntaPve.CreateStoryFromPictures:
                    return PartialView("_5_CreateStoryFromPictures", outputModel);
                case EnumFormatoPreguntaPve.DescribePictures:
                    return PartialView("_6_DescribePictures", outputModel);
                case EnumFormatoPreguntaPve.MultipleChoice:
                    return PartialView("_7_MultipleChoice", outputModel);
                case EnumFormatoPreguntaPve.RolePlay:
                    return PartialView("_8_RolePlay", outputModel);
                case EnumFormatoPreguntaPve.ProvideSolution:
                    return PartialView("_9_ProvideSolution", outputModel);
                case EnumFormatoPreguntaPve.OralReportAudioExchange:
                    return PartialView("_10_OralReportAudioExchanges", outputModel);
                case EnumFormatoPreguntaPve.OralReportAudioTable:
                    return PartialView("_11_OralReportAudioTable", outputModel);
                case EnumFormatoPreguntaPve.InformativeSlide:
                    return PartialView("_12_SlideInformativoParte", outputModel);
                default:
                    return HttpNotFound();
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCalificacionComlingPve(T_GENM_CALIFICACION_COMLING_PVE p_Genm_Examen_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Examen_Comling_Pve = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Search_Calificacion_Comling_Pve(p_Genm_Examen_Comling_Pve, NumPag, CantRegxPag); var evaluadorActualId = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
            var evaluadoresDisponibles = new T_GENM_EVALUADOR_PVE_LN().prd_Search_Evaluador_Pve(new T_GENM_EVALUADOR_PVE
            {
                ID_TIPO_EVALUADOR_PVE = 0,
                FLG_ESTADO = true
            }, 1, 100);
            var evaluadorActual = evaluadoresDisponibles.FirstOrDefault(e => e.XID_EVALUADOR_PVE == evaluadorActualId);


            foreach (var evaluacion in l_Genm_Examen_Comling_Pve)
            {

                evaluacion.FUE_ASIGNADO = evaluacion.USUARIOS_ASIGNADOS
                    .Any(u => u.ID_EVALUADOR_PVE == DataUtil.ObjectToString(VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE));

                evaluacion.PUEDE_ASIGNARSE = evaluacion.USUARIOS_ASIGNADOS.Count <= evaluacion.NRO_CALIFICADOR &&
                                             !evaluacion.FUE_ASIGNADO;
                 if (evaluadorActual == null)
                {
                    evaluacion.PUEDE_ASIGNARSE = false;
                }
            } 
                return JsonDataKendoGrid(l_Genm_Examen_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ExamenComlingPve(string XID_EXAMEN_COMLING_PVE = "")
        {
            T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_EXAMEN_COMLING_PVE))
            {
                o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE();
            }
            else
            {
                o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Get_Examen_Comling_Pve(XID_EXAMEN_COMLING_PVE);
            }

            ViewBag.SelEstructuraExamenPve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Select_Estructura_Examen_Pve();
            ViewBag.SelTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();

            return PartialView("_ExamenComlingPve", o_Genm_Examen_Comling_Pve);
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveAsignacionUsuarioComlingPve(string XID_EVALUACION_COMLING_PVE)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var evaluadorActualId = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;

                    var evaluadoresAsignados = new T_GENM_CALIFICACION_COMLING_PVE_LN().GetCalificadoresPorEvaluacion(XID_EVALUACION_COMLING_PVE);

                    // Verificar si ya está asignado
                    if (evaluadoresAsignados.Any(e => e.ID_EVALUADOR_PVE == evaluadorActualId))
                    {
                        return Json(new { Rpta = false, Message = "Ya estás asignado como calificador para esta evaluación." }, JsonRequestBehavior.AllowGet);
                    }

                    var evaluadoresDisponibles = new T_GENM_EVALUADOR_PVE_LN().prd_Search_Evaluador_Pve(new T_GENM_EVALUADOR_PVE
                    {
                        ID_TIPO_EVALUADOR_PVE = 0,
                        FLG_ESTADO = true
                    }, 1, 100);

                    var evaluadorActual = evaluadoresDisponibles.FirstOrDefault(e => e.XID_EVALUADOR_PVE == evaluadorActualId);

                    if (evaluadorActual == null)
                    {
                        return Json(new { Rpta = false, Message = "No estás registrado como evaluador activo." }, JsonRequestBehavior.AllowGet);
                    }

                    // Validar que no haya otro evaluador con el mismo rol
                    var mismoRolAsignado = evaluadoresAsignados.Any(e => e.DESC_TIPO_EVALUADOR_PVE == evaluadorActual.DESC_TIPO_EVALUADOR_PVE);
                    if (mismoRolAsignado)
                    {
                        return Json(new { Rpta = false, Message = "Ya hay un evaluador asignado con el mismo rol." }, JsonRequestBehavior.AllowGet);
                    }

                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_RegistrarAsignacion(new T_GENM_CALIFICACION_USUARIO
                    {
                        ID_USUARIO_CALIFICADOR = evaluadorActualId,
                        ID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE,
                        USUARIO_ASIGNADOR = evaluadorActualId,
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
            catch (Exception)
            {
                return Json(new { Rpta = false, Errors = "Ocurrió un error interno. Contacte con el administrador." }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCalificacionIntraComlingPve(List<T_GENM_RESULTA_INTRA_RATING> o_Genm_Intra_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var dimensionesActivas = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Search_Dim_Evaluacion_Pve(new T_MAE_DIM_EVALUACION_PVE { FLG_ESTADO = true }, 1, 20);
                    var resultPartialScore = new T_GENM_CALIFICACION_COMLING_PVE_LN().prd_Get_Validar_PartialScore_Pve(o_Genm_Intra_Comling_Pve[0].ID_EVALUACION_COMLING_PVE, VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);
                    bool partialIncompleto = false;
                    //dimensionesActivas.Count != resultPartialScore.ScoreParcial.Count ||
                    //                            resultPartialScore?.ScoreParcial == null || !resultPartialScore.ScoreParcial.Any() ||
                    //                            resultPartialScore.ScoreParcial.Any(p => p.ID_SCORE_COMLING_PVE == null ||
                    //                            p.ID_SCORE_COMLING_PVE.ToString() == "0" || string.IsNullOrWhiteSpace(p.ID_SCORE_COMLING_PVE.ToString()));

                    if (partialIncompleto)
                    {
                        return Json(new { Rpta = false, Errors = "Para registrar la información de INTRA - RATING se requiere completar toda las Partial Score" }, JsonRequestBehavior.AllowGet);

                    }
                    o_Genm_Intra_Comling_Pve.ForEach(i => i.ID_USUARIO_CALIFICADOR = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE);

                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_Insertar_IntraRating(o_Genm_Intra_Comling_Pve);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true }, JsonRequestBehavior.AllowGet);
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
        public ActionResult AjaxSaveCalificacionInterComlingPve(V_INTER_RATING_MODEL o_Genm_Inter_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    
                    o_Genm_Inter_Comling_Pve.IntraRating?.ForEach(item =>
                    {
                        item.ID_USUARIO_CALIFICADOR = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
                    });

                    o_Genm_Inter_Comling_Pve.comentarios?.ForEach(item =>
                    {
                        item.ID_USUARIO_CALIFICADOR = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
                    });

                   


                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_Insertar_InterRating(o_Genm_Inter_Comling_Pve.IntraRating, o_Genm_Inter_Comling_Pve.comentarios);


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        if(result["message"].ToString().Trim()=="")
                            return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
                        else
                            return Json(new { Rpta = false, Errors = result["message"] }, JsonRequestBehavior.AllowGet);
                    }

                    // Signal
                    var IdEvaluacion = o_Genm_Inter_Comling_Pve.IntraRating?.FirstOrDefault(item => item.ID_EVALUACION_COMLING_PVE != null)?.ID_EVALUACION_COMLING_PVE;
                    var payload = new
                    {
                        type = "update",
                        id = IdEvaluacion
                    };

                    var hub = GlobalHost.ConnectionManager.GetHubContext<InteratingHub>();
                    string pageKey = $"item:{IdEvaluacion}";
                    //hub.Clients.Group(pageKey).dataChanged(payload);
                    hub.Clients.All.dataChanged(new { type = "update", id = IdEvaluacion });
                    //,actualizadoPor = User.Identity.Name

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCalificacionComlingPve(T_GENM_CALIFICACION_RFORM o_Genm_Calificacion_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {

                    o_Genm_Calificacion_Comling_Pve.ID_USUARIO_CALIFICADOR = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;

                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_Insertar_Calificacion(o_Genm_Calificacion_Comling_Pve);


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = "No se registró la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveExamenComlingPve(T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE))
                    {
                        o_Genm_Examen_Comling_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Examen_Comling_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Insert_Examen_Comling_Pve(o_Genm_Examen_Comling_Pve);
                    }
                    else
                    {
                        o_Genm_Examen_Comling_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Examen_Comling_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Update_Examen_Comling_Pve(o_Genm_Examen_Comling_Pve);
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

        [HttpPost]
        [AjaxOnly]        
        public ActionResult AjaxSaveConformidadCalificadorComlingPve(string XID_EVALUACION_COMLING_PVE, string XID_CONFORMIDAD_EVALUADOR)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var evaluadorActualId = VariablesWeb.oT_Genm_Usuario.XID_EVALUADOR_PVE;
                    result = new T_GENM_CALIFICACION_COMLING_PVE_LN().prod_update_Conformidad_Evaluador_Interating(XID_EVALUACION_COMLING_PVE, XID_CONFORMIDAD_EVALUADOR, evaluadorActualId);

                    return Json(new
                    {
                        Rpta = Convert.ToBoolean(result["flag"]),
                        Message = result["message"]
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Rpta = false, Errors = "No se actualizo la información, contactar con el administrador" }, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception)
            {
                return Json(new { Rpta = false, Errors = "Ocurrió un error interno. Contacte con el administrador." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

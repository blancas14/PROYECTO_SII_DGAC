using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanMedicoController : baseController
    {
        public int coordinacion_tecnica_id = (int)EnumCoordinacionTecnica.Operaciones;

        [UserSystem]
        public ActionResult Index()
        {
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            T_GENM_PLAN_MEDICO o_Plan = new T_GENM_PLAN_MEDICO();


            ViewData["ANIOACTUALPLAN"] = anio;
            o_Plan.DESCRIPCION_ANO = anio.ToString();
            o_Plan.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);


            //o_Plan = new T_GENM_PLAN_MEDICO_LN().prd_get_all_inspeccion_ps(o_Plan);

            return View(o_Plan);
        }

        [UserSystem]
        public ActionResult IndexMedico()
        {
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            T_GENM_PLAN_MEDICO o_Plan = new T_GENM_PLAN_MEDICO();


            ViewData["ANIOACTUALPLAN"] = anio;
            o_Plan.DESCRIPCION_ANO = anio.ToString();
            o_Plan.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);


            //o_Plan = new T_GENM_PLAN_MEDICO_LN().prd_get_all_inspeccion_ps(o_Plan);

            return View(o_Plan);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaPlanMedico(int page = 0, int pageSize = 10)
        {
            List<T_GENM_PLAN_MEDICO> l_T_Genm_Plan = new T_GENM_PLAN_MEDICO_LN().prd_pag_plan_medico(coordinacion_tecnica_id, page, pageSize);
            pageSize = l_T_Genm_Plan.Count == 0 ? 0 : l_T_Genm_Plan[0].TotalVirtual;

            return Json(new { l_T_Genm_Plan = l_T_Genm_Plan, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult NuevoPlan(string Index = "")
        {
            T_GENM_PLAN_MEDICO o_T_Genm_Plan_Pruebas = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_MEDICO();
                o_T_Genm_Plan_Pruebas.XID_PLAN_MEDICO = Index;
                o_T_Genm_Plan_Pruebas.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                o_T_Genm_Plan_Pruebas.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_pagina_Ano("").OrderByDescending(p => p.DESCRIPCION).ToList();
                o_T_Genm_Plan_Pruebas.l_T_Mae_Estado_Plan_Medico = new T_MAE_ESTADO_PLAN_MEDICO_LN().prd_get_estado_plan_medico();
            }
            else
            {
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_MEDICO();
                o_T_Genm_Plan_Pruebas.XID_PLAN_MEDICO = Index;
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_MEDICO_LN().prd_det_plan_medico(o_T_Genm_Plan_Pruebas);
                o_T_Genm_Plan_Pruebas.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_pagina_Ano("");
                o_T_Genm_Plan_Pruebas.l_T_Mae_Estado_Plan_Medico = new T_MAE_ESTADO_PLAN_MEDICO_LN().prd_get_estado_plan_medico();
            }

            return PartialView("NuevoPlan", o_T_Genm_Plan_Pruebas);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePlanMedico(T_GENM_PLAN_MEDICO objPlanMedico)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objPlanMedico.FEC_REG = DateTime.Now;
                objPlanMedico.FEC_ACT = DateTime.Now;
                objPlanMedico.FECHA_LIMITE_MODIFICACION = Convert.ToDateTime(objPlanMedico.XFECHA_LIMITE_MODIFICACION);


                if (DataUtil.NullString(objPlanMedico.XID_PLAN_MEDICO).Trim().Equals(string.Empty))
                {
                    objPlanMedico.FEC_REG = Variables.FechaHoy;
                    objPlanMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PLAN_MEDICO_LN().prd_inserta_plan_medico(objPlanMedico);
                }
                else
                {
                    objPlanMedico.FEC_ACT = Variables.FechaHoy;
                    objPlanMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PLAN_MEDICO_LN().prd_update_plan_medico(objPlanMedico);
                }


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {

                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult PlanAnualMedico(string Index = "")
        {
            T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            o_Plan_Anual.XID_PLAN_MEDICO = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_data_plan_anual(o_Plan_Anual);
                o_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_PorAprobar;
            }
            

            return View(o_Plan_Anual);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult PlanAnual(string Index = "")
        {
            T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            o_Plan_Anual.XID_PLAN_MEDICO = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_data_plan_anual(o_Plan_Anual);
                o_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_Aprobado;
            }


            return View(o_Plan_Anual);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult getPlanAnual(string PersonaJuridica, string Giro, string Aerodromo, string Plan, string Estado, int Persona = 0)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();

                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Anual.XID_GIRO = ArrayIndexGiro[0];
                o_T_Genm_Plan_Anual.XID_HABILITACION = ArrayIndexGiro[1];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA = PersonaJuridica;

                o_T_Genm_Plan_Anual.ID_AERODROMO = DataUtil.ObjectToStringTryParse(Aerodromo).Equals(string.Empty) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Aerodromo, VariablesWeb.AuthKey));

                o_T_Genm_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                o_T_Genm_Plan_Anual.XID_PLAN_MEDICO = Plan;
                o_T_Genm_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO = DataUtil.ObjectToIntTryParse(Estado);
                o_T_Genm_Plan_Anual.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(Persona);

                rpta = true;
                Str = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_plan_anual_medico(o_T_Genm_Plan_Anual);

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SaveMedicoCantidad(int Cantidad, T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico)
        {
            o_T_Genm_Plan_Anual_Medico.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Anual_Medico.FEC_REG = DateTime.Now;
            o_T_Genm_Plan_Anual_Medico.FLG_ESTADO = true;
            var valido = TryUpdateModel<T_GENM_PLAN_ANUAL_MEDICO>(o_T_Genm_Plan_Anual_Medico);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    T_GENM_PLAN_MEDICO o_T_Genm_Plan_Medico = new T_GENM_PLAN_MEDICO();
                    o_T_Genm_Plan_Medico.XID_PLAN_MEDICO = o_T_Genm_Plan_Anual_Medico.XID_PLAN_MEDICO;
                    o_T_Genm_Plan_Medico = new T_GENM_PLAN_MEDICO_LN().prd_det_plan_medico(o_T_Genm_Plan_Medico);

                    if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Medico.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                    {
                        o_T_Genm_Plan_Anual_Medico.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                        o_T_Genm_Plan_Anual_Medico.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Plan_Anual_Medico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Anual_Medico.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Plan_Anual_Medico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Anual_Medico.ID_TIPO_ACTIVIDAD_DS = (int)EnumTipoActividad.Id_Programada;
                        o_T_Genm_Plan_Anual_Medico.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_PorAprobar;
                        
                        o_T_Genm_Plan_Anual_Medico.XID_GIRO = o_T_Genm_Plan_Anual_Medico.XID_GIRO;
                        o_T_Genm_Plan_Anual_Medico.XID_HABILITACION = o_T_Genm_Plan_Anual_Medico.XID_HABILITACION;
                        o_T_Genm_Plan_Anual_Medico.XID_PERSONA_JURIDICA = o_T_Genm_Plan_Anual_Medico.XID_PERSONA_JURIDICA;
                        o_T_Genm_Plan_Anual_Medico.XID_TIPO_INSPECCION_MEDICO = o_T_Genm_Plan_Anual_Medico.XID_TIPO_INSPECCION_MEDICO;

                        result = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Anual_Medico, Cantidad);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = result["message"].ToString()
                            }, JsonRequestBehavior.AllowGet);
                        }
                        
                    }
                    else
                    {
                        return Json(new
                        {
                            rpta = false,
                            errores = "La fecha de modificación para este plan de vigilancia ya expiro"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {

                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult RegPlanAnual(string NomInspector = "", string Id_Giro = "")
        {

            T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            
            int Giro_Id = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim().Split('^')[0], VariablesWeb.AuthKey));

            o_T_Genm_Plan_Anual.l_T_Mae_Tipo_Inspeccion_Medico = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_get_tipo_insp_giro(Giro_Id);
            o_T_Genm_Plan_Anual.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            o_T_Genm_Plan_Anual.NOMBRE_MEDICO = DataUtil.ObjectToStringTryParse(NomInspector);


            if (Request.IsAjaxRequest())
            {
                return PartialView("RegPlanAnual", o_T_Genm_Plan_Anual);
            }

            return View(o_T_Genm_Plan_Anual);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SavePlanMedicoIndividual(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico)
        {
            o_T_Genm_Plan_Anual_Medico.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Anual_Medico.FEC_REG = DateTime.Now;
            o_T_Genm_Plan_Anual_Medico.FLG_ESTADO = true;
            var valido = TryUpdateModel<T_GENM_PLAN_ANUAL_MEDICO>(o_T_Genm_Plan_Anual_Medico);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    T_GENM_PLAN_MEDICO o_T_Genm_Plan_Medico = new T_GENM_PLAN_MEDICO();
                    o_T_Genm_Plan_Medico.XID_PLAN_MEDICO = o_T_Genm_Plan_Anual_Medico.XID_PLAN_MEDICO;
                    o_T_Genm_Plan_Medico = new T_GENM_PLAN_MEDICO_LN().prd_det_plan_medico(o_T_Genm_Plan_Medico);

                    if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Medico.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                    {
                        o_T_Genm_Plan_Anual_Medico.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                        o_T_Genm_Plan_Anual_Medico.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Plan_Anual_Medico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Anual_Medico.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Plan_Anual_Medico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Anual_Medico.ID_TIPO_ACTIVIDAD_DS = (int)EnumTipoActividad.Id_Programada;
                        o_T_Genm_Plan_Anual_Medico.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_PorAprobar;

                        string[] ArrayIndexGiro = o_T_Genm_Plan_Anual_Medico.XID_GIRO.Split('^');

                        o_T_Genm_Plan_Anual_Medico.XID_GIRO = ArrayIndexGiro[0];
                        o_T_Genm_Plan_Anual_Medico.XID_HABILITACION = ArrayIndexGiro[1];
                        o_T_Genm_Plan_Anual_Medico.XID_TIPO_INSPECCION_MEDICO = o_T_Genm_Plan_Anual_Medico.XID_TIPO_INSPECCION_MEDICO;
                        o_T_Genm_Plan_Anual_Medico.ID_AERODROMO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Anual_Medico.XID_AERODROMO).Equals(string.Empty) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_Medico.XID_AERODROMO, VariablesWeb.AuthKey));

                        result = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_reg_plan_anual_ds(o_T_Genm_Plan_Anual_Medico);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = result["message"].ToString()
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }
                    else
                    {
                        return Json(new
                        {
                            rpta = false,
                            errores = "La fecha de modificación para este plan de vigilancia ya expiro"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {

                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleMesPlanAnual(string Index = "")
        {
            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();

            
            o_T_Genm_Plan_Anual.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Anual.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Anual.XID_HABILITACION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            o_T_Genm_Plan_Anual.XID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[4]);            
            o_T_Genm_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO = DataUtil.ObjectToIntTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Anual.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(ArrayIndexGiro[6]);
            o_T_Genm_Plan_Anual.FLG_COORDINADOR = Convert.ToBoolean(Convert.ToInt16(ArrayIndexGiro[8].ToString().Trim()));
            o_T_Genm_Plan_Anual.ID_AERODROMO = DataUtil.ObjectToIntTryParse(ArrayIndexGiro[9]);

            ViewBag.Persona = o_T_Genm_Plan_Anual.ID_PERSONA_NATURAL == 0 ? "No ha seleccionado" : DataUtil.ObjectToStringTryParse(ArrayIndexGiro[7]);
            ViewBag.Mes = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_get_tipo_insp_med().Where(p => p.XID_TIPO_INSPECCION_MEDICO == o_T_Genm_Plan_Anual.XID_TIPO_INSPECCION_MEDICO).FirstOrDefault().DESCRIPCION.Trim();
            ViewBag.Mes = new T_MAE_MES_LN().prd_select_mes().Where(p => p.XMES == o_T_Genm_Plan_Anual.XID_MES).FirstOrDefault().DESCRIPCION.Trim();
            ViewBag.RazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Giro = new T_GENM_GIRO_LN().prd_get_giro(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_GIRO, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();
            ViewBag.Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_HABILITACION, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleMesPlanAnual", o_T_Genm_Plan_Anual);
            }

            return View(o_T_Genm_Plan_Anual);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaInspecionesMes(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico, int page = 0, int pageSize = 10)
        {
            
            o_T_Genm_Plan_Anual_Medico.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            List<T_GENM_PLAN_ANUAL_MEDICO> l_T_Genm_Plan_Anual_Medico = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_lista_plan_anual_mes_ds(o_T_Genm_Plan_Anual_Medico, page, pageSize);
            pageSize = l_T_Genm_Plan_Anual_Medico.Count == 0 ? 0 : l_T_Genm_Plan_Anual_Medico[0].TotalVirtual;

            return Json(new { l_T_Genm_Plan_Anual_Medico = l_T_Genm_Plan_Anual_Medico, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ReprogramacionMedico(string Index, int Id_Mes)
        {
            T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico = new T_GENM_PLAN_ANUAL_MEDICO();
            
            o_T_Genm_Plan_Anual_Medico.XID_PLAN_ANUAL_MEDICO = Index;
            o_T_Genm_Plan_Anual_Medico.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes().Where(p => p.ID_MES != Id_Mes).ToList();

            return PartialView("ReprogramacionMedico", o_T_Genm_Plan_Anual_Medico);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SaveEstadoPlanMedico(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {                
                o_T_Genm_Plan_Anual.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Anual.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_ReProgramado;
                result = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_act_estado_plan_anual(o_T_Genm_Plan_Anual);
                rpta = Convert.ToBoolean(result["flag"]);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                /*
                    else
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(result["Id"].ToString(), VariablesWeb.AuthKey);
                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                        CCorreo mail = new CCorreo();

                        int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                        {
                            StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_navaerea_inspec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                        }
                        else
                        {
                            StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_inspec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                        }
                    }
                */                
            }
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }

            return Json(new
            {
                rpta = rpta,
                errores = lista
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult AprobacionMasiva(string PersonaJuridica, string Giro, string Aerodromo, string Plan, string Persona, string Id_Plan_Anual)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                int Id_Cargo = (int)EnumCargoTrabajador.Id_Cargo_DSA;

                T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico = new T_GENM_PLAN_ANUAL_MEDICO();
                o_T_Genm_Plan_Anual_Medico.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Anual_Medico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;


                string[] ArrayIndexGiro = Giro.Split('^');

                o_T_Genm_Plan_Anual_Medico.XID_PLAN_MEDICO = Plan;
                o_T_Genm_Plan_Anual_Medico.XID_GIRO = ArrayIndexGiro[0];
                o_T_Genm_Plan_Anual_Medico.XID_HABILITACION = ArrayIndexGiro[1];
                o_T_Genm_Plan_Anual_Medico.XID_PERSONA_JURIDICA = PersonaJuridica;
                o_T_Genm_Plan_Anual_Medico.ID_EST_PLAN_ANUAL_MEDICO = (int)EnumEstadoPlanAnualMedico.Id_Aprobado;
                o_T_Genm_Plan_Anual_Medico.ID_ESTADO_PLAN = (int)EnumEstadoPlanAnualMedico.Id_PorAprobar;
                o_T_Genm_Plan_Anual_Medico.ID_PLAN_ANUAL_MEDICO = (Plan.Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Plan_Anual, VariablesWeb.AuthKey));
                o_T_Genm_Plan_Anual_Medico.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(Persona);
                o_T_Genm_Plan_Anual_Medico.ID_AERODROMO = DataUtil.ObjectToStringTryParse(Aerodromo).Equals(string.Empty) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Aerodromo, VariablesWeb.AuthKey));


                rpta = true;
                result = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_aprueba_plan_masivo(o_T_Genm_Plan_Anual_Medico);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_send_correo(o_T_Genm_Plan_Anual_Medico);

                    CCorreo mail = new CCorreo();

                    StringBuilder MailBody = new StringBuilder();
                    MailBody.Append("Buen Día  <br><br> ");
                    MailBody.Append("Se aprobaron las inspecciones planificadas en el sistema SII-DGAC <br><br> ");
                    MailBody.Append("Plan Anual:" + o_T_Genm_Plan_Anual_Medico.DESCRIPCION_ANO + "<br>");
                    MailBody.Append("Empresa:" + o_T_Genm_Plan_Anual_Medico.DESC_EMPRESA + "<br>");
                    MailBody.Append("Giro:" + o_T_Genm_Plan_Anual_Medico.DESC_GIRO + "<br>");
                    if (!DataUtil.NullString(o_T_Genm_Plan_Anual_Medico.DESC_AERODROMO).Equals(string.Empty))
                    {
                        MailBody.Append("Aeródromo:" + o_T_Genm_Plan_Anual_Medico.DESC_AERODROMO + "<br>");
                    }
                    
                    MailBody.Append("<br>");
                    MailBody.Append("Atte. <br>");
                    MailBody.Append("Director de Seguridad Aerónáutica<br>");

                    l_T_Genm_Usuario = l_T_Genm_Usuario.Where(p => p.ID_CARGO != Id_Cargo).ToList();

                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", MailBody, "", "", "");
                    
                }
                
            }
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }
            return Json(new
            {
                rpta = rpta,
                errores = lista
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridica(string Index)
        {
            try
            {
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();
                
                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_get_coord_x_giro_habil(coordinacion_tecnica_id, Index);

                foreach (var obj in new T_GENM_GIRO_LN().prd_get_autorizacion_giro(Index))
                {
                    l_T_Genm_Giro.Add(obj);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromos(string Index, string In_Giro)
        {
            try
            {
                int Id_Persona_Juridica = Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(In_Giro.Split('^')[0], VariablesWeb.AuthKey));

                List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                if (Id_Giro != (int)EnumGiro.Id_AerodromoAutorizacion)
                {
                    l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
                }
                else
                {
                    l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_aerodromo_medico(Id_Persona_Juridica);
                }

                return Json(new
                {
                    rpta = true,
                    l_T_Mae_Aerodromo = l_T_Mae_Aerodromo
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EnviarCorreo(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                o_T_Genm_Plan_Anual_Medico.ID_CARGO = (int)EnumCargoTrabajador.Id_Cargo_DSA;
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_send_correo(o_T_Genm_Plan_Anual_Medico);

                StringBuilder MailBody = new StringBuilder();
                MailBody.Append("Buen Día  <br><br> ");
                MailBody.Append("Se solicita la verificación y aprobación de la siguiente inspección planificada en el sistema SII-DGAC <br><br> ");
                MailBody.Append("Plan Anual:" + o_T_Genm_Plan_Anual_Medico.DESCRIPCION_ANO + "<br>");
                MailBody.Append("Empresa:" + o_T_Genm_Plan_Anual_Medico.DESC_EMPRESA + "<br>");
                MailBody.Append("Giro:" + o_T_Genm_Plan_Anual_Medico.DESC_GIRO + "<br>");
                if (!DataUtil.NullString(o_T_Genm_Plan_Anual_Medico.DESC_AERODROMO).Equals(string.Empty))
                {
                    MailBody.Append("Aeródromo:" + o_T_Genm_Plan_Anual_Medico.DESC_AERODROMO + "<br>");
                }
                
                
                MailBody.Append("<br>");
                MailBody.Append("Atte. <br>");
                MailBody.Append("Inspector Médico DGAC<br>");
                

                rpta = true;

                CCorreo mail = new CCorreo();

                l_T_Genm_Usuario = l_T_Genm_Usuario.Where(p => p.ID_PERSONA_NATURAL != o_T_Genm_Plan_Anual_Medico.ID_PERSONA_NATURAL).ToList();

                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "VERIFICAR Y APROBAR - INSPECCIONES", MailBody, "", "", "");


            }
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }
            return Json(new
            {
                rpta = rpta,
                errores = "Se procedió a enviar el correo"
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

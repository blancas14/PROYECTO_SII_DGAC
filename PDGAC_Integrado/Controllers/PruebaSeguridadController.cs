using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Novacode;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using Word = Microsoft.Office.Interop.Word;

namespace PDGAC_Integrado.Controllers
{
    public class PruebaSeguridadController : baseController
    {
        //
        public int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
        string Link = "https://siidgac.mtc.gob.pe";

        // GET: /PruebaSeguridad/
        [UserSystem]
        public ActionResult Index()
        {
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
            
            
            ViewData["ANIOACTUALPLAN"] = anio;
            o_Plan.DESCRIPCION_ANO = anio.ToString();
            o_Plan.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);


            o_Plan = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_get_all_inspeccion_ps(o_Plan);

            return View(o_Plan);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaPlanPrueba(int page = 0, int pageSize = 10)
        {            
            List<T_GENM_PLAN_PRUEBA_SEGURIDAD> l_T_Genm_Plan_Pruebas = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_pag_plan_prueba_seguridad(coordinacion_tecnica, page, pageSize);
            pageSize = l_T_Genm_Plan_Pruebas.Count == 0 ? 0 : l_T_Genm_Plan_Pruebas[0].TotalVirtual;

            return Json(new { l_T_Genm_Plan_Pruebas = l_T_Genm_Plan_Pruebas, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult NuevoPlan(string Index = "")
        {
            T_GENM_PLAN_PRUEBA_SEGURIDAD o_T_Genm_Plan_Pruebas = null;
            
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                o_T_Genm_Plan_Pruebas.XID_PLAN_PRUEBA_SEGURIDAD = Index;
                o_T_Genm_Plan_Pruebas.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                o_T_Genm_Plan_Pruebas.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_pagina_Ano("").OrderByDescending(p => p.DESCRIPCION).ToList();
                
            }
            else
            {
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                o_T_Genm_Plan_Pruebas.XID_PLAN_PRUEBA_SEGURIDAD = Index;
                o_T_Genm_Plan_Pruebas = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_det_plan_prueba_seguridad(o_T_Genm_Plan_Pruebas);
                o_T_Genm_Plan_Pruebas.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_pagina_Ano("");
            }

            return PartialView("NuevoPlan", o_T_Genm_Plan_Pruebas);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePlanPruebaSeguridad(T_GENM_PLAN_PRUEBA_SEGURIDAD objPruebaSeguridad)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objPruebaSeguridad.FEC_REG = DateTime.Now;
                objPruebaSeguridad.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objPruebaSeguridad.XID_PLAN_PRUEBA_SEGURIDAD).Trim().Equals(string.Empty))
                {
                    objPruebaSeguridad.FEC_REG = Variables.FechaHoy;
                    objPruebaSeguridad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_inserta_plan_prueba_seg(objPruebaSeguridad);
                }
                else
                {
                    objPruebaSeguridad.FEC_ACT = Variables.FechaHoy;
                    objPruebaSeguridad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_update_plan_prueba_seg(objPruebaSeguridad);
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
        public ActionResult PlanAnual(string Index = "")
        {
            T_GENM_PLAN_ANUAL_PS o_Plan_Anual = new T_GENM_PLAN_ANUAL_PS();
            o_Plan_Anual.XID_PLAN_PRUEBA_SEGURIDAD = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica;
            
            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_Plan_Anual = new T_GENM_PLAN_ANUAL_PS_LN().prd_get_data_plan_anual(o_Plan_Anual);
                o_Plan_Anual.ID_ESTADO_PRUEBA_SEGURIDAD = (int)EnumEstadoPruebaSeguridad.Id_Aprobado;
            }
            ViewBag.EstadoActivo = (int)EnumEstadoPlanVigiAnual.Id_Aprobado;

            return View(o_Plan_Anual);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult LugarEmpGiro(string XCIUDAD)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL)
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
        public JsonResult getPlanPruebasAnual(string Ciudad, string PersonaJuridica, string Plan, string Estado, int Inspector = 0)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split(',');
                string XID_GIRO = string.Empty;
                string XID_HABILITACION = string.Empty;
                string XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
               
                o_T_Genm_Plan_Anual_PS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD = Plan;
                o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA.TrimEnd(',');
                o_T_Genm_Plan_Anual_PS.XID_GIRO = XID_GIRO.TrimEnd(',');
                o_T_Genm_Plan_Anual_PS.XID_HABILITACION = XID_HABILITACION.TrimEnd(',');
                o_T_Genm_Plan_Anual_PS.XID_CIUDAD = Ciudad.Trim().Split('^')[1];
                o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(Estado);
                o_T_Genm_Plan_Anual_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(Inspector);

                rpta = true;
                Str = new T_GENM_PLAN_ANUAL_PS_LN().prd_get_plan_anual_ps(o_T_Genm_Plan_Anual_PS, PersonaJuridica);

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
        public JsonResult SavePlanPruebaxCantidad(int Cantidad, T_GENM_PLAN_ANUAL_PS o_T_GENM_PLAN_ANUAL_PS)
        {
            o_T_GENM_PLAN_ANUAL_PS.FEC_ACT = DateTime.Now;
            o_T_GENM_PLAN_ANUAL_PS.FEC_REG = DateTime.Now;
            //var valido = TryUpdateModel<T_GENM_PLAN_ANUAL_PS>(o_T_GENM_PLAN_ANUAL_PS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            
            try
            {                    
                o_T_GENM_PLAN_ANUAL_PS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_GENM_PLAN_ANUAL_PS.FEC_REG = Variables.FechaHoy;
                o_T_GENM_PLAN_ANUAL_PS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PLAN_ANUAL_PS.XID_ESTADO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPruebaSeguridad.Id_Aprobado), VariablesWeb.AuthKey);

                result = new T_GENM_PLAN_ANUAL_PS_LN().prd_reg_plan_ps_cont(o_T_GENM_PLAN_ANUAL_PS, Cantidad);
                   
                if (!Convert.ToBoolean(result["flag"]))
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = result["message"].ToString()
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
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult RegPlanAnual(string NomInspector = "")
        {

            T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();

            o_T_Genm_Plan_Anual_PS.l_T_Mae_Tipo_Prueba_Seguridad = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_get_tipo_prueba_seguridad();
            o_T_Genm_Plan_Anual_PS.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            o_T_Genm_Plan_Anual_PS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(NomInspector);
                        

            if (Request.IsAjaxRequest())
            {
                return PartialView("RegPlanAnual", o_T_Genm_Plan_Anual_PS);
            }

            return View(o_T_Genm_Plan_Anual_PS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public ActionResult SaveRegIndividualPlanPS(T_GENM_PLAN_ANUAL_PS o_T_GENM_PLAN_ANUAL_PS)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                

                //Empresa
                string[] ArrayIndexPersonaJuridica = o_T_GENM_PLAN_ANUAL_PS.XID_PERSONA_JURIDICA.Split(',');
                string XID_GIRO = string.Empty;
                string XID_HABILITACION = string.Empty;
                string XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
                

                //string XGIROMASIVO = GIROMASIVO.Trim().Equals(string.Empty) == true ? GIROMASIVO : CShrapEncryption.DecryptString(GIROMASIVO.Trim(), VariablesWeb.AuthKey);

                //PLAN DE VIGILANCIA
                o_T_GENM_PLAN_ANUAL_PS.ID_PLAN_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PLAN_ANUAL_PS.XID_PLAN_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey));

                //HACEMOS EL BUCLE DE INCERCION MASIVA                

                string[] ArrayEmpresas = XID_PERSONA_JURIDICA.Split(',');

                
                string[] ArrayTipoPrueba = o_T_GENM_PLAN_ANUAL_PS.XID_TIPO_PRUEBA_SEGURIDAD.Split(',');

                string[] ArrayGiro = XID_GIRO.Split(',');

                string[] ArrayHabilitacion = XID_HABILITACION.Split(',');

                var T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();

                var j = 0;

                foreach (var empresa in ArrayEmpresas)
                {
                    if (empresa.Length > 0)
                    {
                        for (int i = 0; i < ArrayTipoPrueba.Count(); i++)
                        {

                            //GENERAMOS EL OBJETO A TRABAJAR

                            T_Genm_Plan_Anual_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(empresa);
                            T_Genm_Plan_Anual_PS.ID_PLAN_PRUEBA_SEGURIDAD = o_T_GENM_PLAN_ANUAL_PS.ID_PLAN_PRUEBA_SEGURIDAD;
                            T_Genm_Plan_Anual_PS.ID_ANO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PLAN_ANUAL_PS.XID_ANO.Trim(), VariablesWeb.AuthKey));
                            T_Genm_Plan_Anual_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(o_T_GENM_PLAN_ANUAL_PS.ID_INSPECTOR);
                            T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                            T_Genm_Plan_Anual_PS.ID_MES = o_T_GENM_PLAN_ANUAL_PS.ID_MES;
                            T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD = (int)EnumEstadoPruebaSeguridad.Id_Aprobado;

                            T_Genm_Plan_Anual_PS.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(ArrayTipoPrueba[i]);

                            T_Genm_Plan_Anual_PS.ID_GIRO = DataUtil.ObjectToIntTryParse(ArrayGiro[j]);
                            T_Genm_Plan_Anual_PS.ID_HABILITACION = DataUtil.ObjectToIntTryParse(ArrayHabilitacion[j]);
                            T_Genm_Plan_Anual_PS.ID_CIUDAD = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PLAN_ANUAL_PS.XID_CIUDAD.Trim().Split('^')[1], VariablesWeb.AuthKey));
                            T_Genm_Plan_Anual_PS.FEC_REG = Variables.FechaHoy;
                            T_Genm_Plan_Anual_PS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            T_Genm_Plan_Anual_PS.CANT_INSPECCION = DataUtil.ObjectToIntTryParse(o_T_GENM_PLAN_ANUAL_PS.CANT_INSPECCION);

                            result = new T_GENM_PLAN_ANUAL_PS_LN().prd_insert_plan_masivo_ps(T_Genm_Plan_Anual_PS);


                        }
                    }
                    j = j + 1;
                }

                rpta = Convert.ToBoolean(result["flag"]);
                message = result["message"].ToString();

            }
            catch (Exception e)
            {
                message = e.Message;
            }

            return Json(new { rpta = rpta, message = message, Str = result.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleMesPlanAnual(string Index = "")
        {
            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();
                                   
            o_T_Genm_Plan_Anual_PS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);

            o_T_Genm_Plan_Anual_PS.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Anual_PS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Anual_PS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            o_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[4]);
            o_T_Genm_Plan_Anual_PS.XID_CIUDAD = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(ArrayIndexGiro[6]);
            o_T_Genm_Plan_Anual_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(ArrayIndexGiro[7]);

            ViewBag.Inspector = o_T_Genm_Plan_Anual_PS.ID_INSPECTOR == 0 ? "No ha seleccionado" : new T_GENM_INSPECTOR_LN().prd_select_inspectores().Where(p => p.ID_INSPECTOR == o_T_Genm_Plan_Anual_PS.ID_INSPECTOR).FirstOrDefault().XNOMBRECOMPLETO.Trim();
            ViewBag.Mes = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Prueba_Seguridad = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_get_tipo_prueba_seguridad().Where(p => p.XID_TIPO_PRUEBA_SEGURIDAD == o_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD).FirstOrDefault().DESCRIPCION.Trim();
            ViewBag.Mes = new T_MAE_MES_LN().prd_select_mes().Where(p => p.XMES == o_T_Genm_Plan_Anual_PS.XID_MES).FirstOrDefault().DESCRIPCION.Trim();
            ViewBag.RazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Giro = new T_GENM_GIRO_LN().prd_get_giro(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();
            ViewBag.Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleMesPlanAnual", o_T_Genm_Plan_Anual_PS);
            }

            return View(o_T_Genm_Plan_Anual_PS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaInspecionesMes(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_DS, int page = 0, int pageSize = 10)
        {
            o_T_Genm_Plan_Anual_DS.ID_COORDINACION_TECNICA = coordinacion_tecnica;

            List<T_GENM_PLAN_ANUAL_PS> l_T_Genm_Plan_Anual_DS = new T_GENM_PLAN_ANUAL_PS_LN().prd_lista_plan_mes_ps(o_T_Genm_Plan_Anual_DS, page, pageSize);
            pageSize = l_T_Genm_Plan_Anual_DS.Count == 0 ? 0 : l_T_Genm_Plan_Anual_DS[0].TotalVirtual;

            return Json(new { l_T_Genm_Plan_Anual_DS = l_T_Genm_Plan_Anual_DS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ReprogramacionPlanPS(string Index = "", int Id_Inspector = 0)
        {
            T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS  = new T_GENM_PLAN_ANUAL_PS();
            o_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_REPROGRAMADO = Index;
            o_T_Genm_Plan_Anual_PS.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            o_T_Genm_Plan_Anual_PS.l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(coordinacion_tecnica);
            o_T_Genm_Plan_Anual_PS.ID_INSPECTOR = o_T_Genm_Plan_Anual_PS.l_T_Genm_Inspector.Where(p => p.ID_INSPECTOR == Id_Inspector).FirstOrDefault().ID_INSPECTOR;
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("ReprogramacionPlanPS", o_T_Genm_Plan_Anual_PS);
            }

            return View(o_T_Genm_Plan_Anual_PS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SaveReprogramacion(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD = (int)EnumEstadoPruebaSeguridad.Id_ReProgramado;
                o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                o_T_Genm_Plan_Anual_PS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_PLAN_ANUAL_PS_LN().prd_inserta_reprogramacion_ps(o_T_Genm_Plan_Anual_PS);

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
                    rpta = Convert.ToBoolean(result["flag"]);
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
        public JsonResult DesaprobarPlanPS(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD = (int)EnumEstadoPruebaSeguridad.Id_Desaprobado;
                o_T_Genm_Plan_Anual_PS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_PLAN_ANUAL_PS_LN().prd_inserta_desaprobacion_ps(o_T_Genm_Plan_Anual_PS);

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
        public ActionResult PruebaSeguridad(string Index = "")
        {
            //Index = CShrapEncryption.EncryptString("62", VariablesWeb.AuthKey);

            T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
            o_Inspeccion.XID_PLAN_ANUAL_PS = Index;
            o_Inspeccion.ID_COORDINACION_TECNICA = coordinacion_tecnica;

            o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_get_data_inspeccion_ps(o_Inspeccion);

            if (o_Inspeccion.l_T_GENM_LISTA_PRUEBA_SEGURIDAD.Count() == 0)
            {
                return View("IndexDefault", o_Inspeccion);
            }
            

            return View(o_Inspeccion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SavePruebaSeguridad(T_GENM_INSPECCION_PS objInspeccion_PS, List<T_GEND_INSP_CONT_LISTA_PS> list_Contenido, T_GENM_EJECUTOR_PS objEjecutor)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            //string Link = "http://siidgac.mtc.gob.pe";
            string Id_Inspeccion_PS = "";
            //string error_mensaje = "";
            //string message = "";
            bool flag_Lista = false;

            try
            {
                //Datos Inspeccion

                objInspeccion_PS.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                objInspeccion_PS.FEC_REG = Variables.FechaHoy;
                objInspeccion_PS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                //Contenido
                List<T_GEND_INSP_CONT_LISTA_PS> l_Contenido = new List<T_GEND_INSP_CONT_LISTA_PS>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_INSP_CONT_LISTA_PS objContenido in list_Contenido)
                    {
                        T_GEND_INSP_CONT_LISTA_PS o_Contenido = new T_GEND_INSP_CONT_LISTA_PS();

                        if (DataUtil.NullString(objContenido.XID_INSP_CONT_LISTA_PS).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_INSP_CONT_LISTA_PS = 0;
                        }
                        else
                        {
                            o_Contenido.ID_INSP_CONT_LISTA_PS = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSP_CONT_LISTA_PS, VariablesWeb.AuthKey));
                        }
                        o_Contenido.ID_INSPECCION_PS = objContenido.XID_INSPECCION_PS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_PS, VariablesWeb.AuthKey));
                        o_Contenido.ID_CONTENIDO_LISTA_PS = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_PS, VariablesWeb.AuthKey));
                        o_Contenido.RESULTADO_LISTA_PS = DataUtil.ObjectToStringTryParse(objContenido.RESULTADO_LISTA_PS);
                        o_Contenido.ID_FACTOR_PS = DataUtil.ObjectToIntTryParse(objContenido.ID_FACTOR_PS);
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                        from emp in l_Contenido
                        select new XElement("T_GEND_INSP_CONT_LISTA_PS",
                                       new XElement("ID_INSP_CONT_LISTA_PS", emp.ID_INSP_CONT_LISTA_PS),
                                       new XElement("ID_INSPECCION_PS", emp.ID_INSPECCION_PS),
                                       new XElement("ID_CONTENIDO_LISTA_PS", emp.ID_CONTENIDO_LISTA_PS),
                                       new XElement("RESULTADO_LISTA_PS", emp.RESULTADO_LISTA_PS),
                                       new XElement("ID_FACTOR_PS", emp.ID_FACTOR_PS)
                                   ));

                //Ejecutor
                objEjecutor.ID_TIPO_DOCUMENTO = objEjecutor.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objEjecutor.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                objEjecutor.ID_PERSONA_NATURAL = objEjecutor.FLG_EJECUTOR == true ? objEjecutor.ID_PERSONA_NATURAL : 0;

                flag_Lista = objInspeccion_PS.FLG_SUCEESS;

                if (DataUtil.NullString(objInspeccion_PS.XID_INSPECCION_PS).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_PS_LN().prd_inserta_inspeccion_ps(objInspeccion_PS, xEleContenido, objEjecutor);
                    Id_Inspeccion_PS = CShrapEncryption.EncryptString(result["Id_Inspeccion_Prueba"].ToString().Trim(), VariablesWeb.AuthKey);
                }
                else
                {
                    result = new T_GENM_INSPECCION_PS_LN().prd_update_inspeccion_ps(objInspeccion_PS, xEleContenido, objEjecutor);
                    Id_Inspeccion_PS = objInspeccion_PS.XID_INSPECCION_PS;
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
                /*else
                {
                    if (SaveWordPS(Id_Inspeccion_PS, out message))
                    {
                        error_mensaje = "Exito al generar el Ofico";
                    }
                    else
                    {
                        error_mensaje = "Se genero la Prueba de Seguridad sin el Documento de Word " + message;
                        lista.Add("*", error_mensaje);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }

                    //if (SavePDF(Id_Inspeccion_PS))
                    //{
                    //    error_mensaje = "Exito al generar el PDF";
                    //}
                    //else
                    //{
                    //    error_mensaje = "No se genero el PDF " + message;
                    //    lista.Add("*", error_mensaje);
                    //    return Json(new
                    //    {
                    //        rpta = false,
                    //        errores = lista
                    //    }, JsonRequestBehavior.AllowGet);
                    //}
                }*/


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
                flag_Lista = flag_Lista,
                Id_Inspeccion_PS = Id_Inspeccion_PS,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveWordPS(string Id_Inspeccion_PS, out string message)
        {
            try
            {
                string fileName = "";

                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPruebaPS"];
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                
                string Ruta = @"\\" + server
                    + @"\" + carpeta
                    ;



                T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
                o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_rpt_inspeccion_ps(Id_Inspeccion_PS);
                
                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta + @"\" + o_Inspeccion.ANIO_GEN;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                fileName = Ruta + @"\PlantillaF-DSA-AVS-018.docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Prueba de Seguridad";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new CustomProperty("_Empresa", o_Inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new CustomProperty("_Tipo_Prueba", o_Inspeccion.DESC_TIPO_PRUEBA));
                    document.AddCustomProperty(new CustomProperty("_Lugar", o_Inspeccion.DESC_CIUDAD));
                    document.AddCustomProperty(new CustomProperty("_Fecha", o_Inspeccion.XFECHA_PRUEBA));
                    document.AddCustomProperty(new CustomProperty("_Hora_Inicio", o_Inspeccion.HORA_INICIO));
                    document.AddCustomProperty(new CustomProperty("_Hora_Fin", o_Inspeccion.HORA_FIN));
                    document.AddCustomProperty(new CustomProperty("_Observacion", o_Inspeccion.OBSERVACION));
                    document.AddCustomProperty(new CustomProperty("_Ejecutores", o_Inspeccion.NOMBRE_EJECUTOR));

                    foreach(var item in o_Inspeccion.l_T_GENM_CONTENIDO_LISTA_PS)
                    {
                        

                        if (item.FLG_RESULTADO)
                        {
                            document.AddCustomProperty(new CustomProperty("S_" + item.ORDEN_LISTA, "X"));
                            document.AddCustomProperty(new CustomProperty("I_" + item.ORDEN_LISTA, ""));
                        }
                        else
                        {
                            document.AddCustomProperty(new CustomProperty("S_" + item.ORDEN_LISTA, ""));
                            document.AddCustomProperty(new CustomProperty("I_" + item.ORDEN_LISTA, "X"));
                        }

                        

                    }

                    
                    Paragraph p = document.InsertParagraph();

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;                    
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    p.InsertPicture(pic1, 0); // Insert picture into paragraph.
                    

                    document.SaveAs(string.Format(Ruta_Documento + @"\{0}.docx", o_Inspeccion.ID_INSPECCION_PS + "_" + o_Inspeccion.NUMERO_GEN + "_" + o_Inspeccion.ANIO_GEN));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }
        public bool SavePDF(string Index)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPruebaPS"];
                string RutaDoc = "";
                string RutaPDF = "";
                string filename = "";

                T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
                o_Inspeccion.XID_INSPECCION_PS = Index;
                o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_sel_inspeccion_ps(Index);

                RutaPDF = @"\\" + server + @"\" + carpeta + @"\" + o_Inspeccion.ANIO_GEN
                                + @"\PDF";

                if (!System.IO.Directory.Exists(RutaPDF))
                {
                    System.IO.Directory.CreateDirectory(RutaPDF);
                }

                filename = o_Inspeccion.ID_INSPECCION_PS + "_" + o_Inspeccion.NUMERO_GEN + "_" + o_Inspeccion.ANIO_GEN;

                RutaPDF = RutaPDF + @"\" + filename + ".pdf";

                RutaDoc = @"\\" + server + @"\" + carpeta + @"\" + o_Inspeccion.ANIO_GEN
                                + @"\" + filename + ".docx";

                GenerateWordToPDF PDF = new GenerateWordToPDF();

                PDF.GenerarWordToPDF(RutaDoc, RutaPDF);

                return true;
            }
            catch
            {
                return false;
            }



        }

        [UserSystemAttribute]
        public ActionResult DescargarPS(string Index = "")
        {
            
            string Ruta_Documento = "";
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPruebaPS"];

            string type = "docx";
            string ContentType = GetMimeType(type);

            T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
            o_Inspeccion.XID_INSPECCION_PS = Index;
            o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_sel_inspeccion_ps(Index);

            Ruta_Documento = @"\\" + server + @"\" + carpeta + @"\" + o_Inspeccion.ANIO_GEN
                            + @"\" + o_Inspeccion.ID_INSPECCION_PS + "_" + o_Inspeccion.NUMERO_GEN + "_" + o_Inspeccion.ANIO_GEN + "." + type;

            //convertDOCtoPDF(o_Inspeccion);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = "F-DSA-AVS-018" , Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString() + ".docx");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }
            

        [UserSystemAttribute]
        public ActionResult DescargarPDFPS(string Index = "")
        {
            try
            {
                byte[] ArrayReporte = ReportArray(Index);

                if (ArrayReporte != null)
                {
                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
            
            
        }

        [UserSystemAttribute]
        public ActionResult DescargarPDFPSAnt(string Index = "")
        {

            string Ruta_Documento = "";
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPruebaPS"];

            string type = "pdf";
            string ContentType = GetMimeType(type);

            T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
            o_Inspeccion.XID_INSPECCION_PS = Index;
            o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_sel_inspeccion_ps(Index);

            Ruta_Documento = @"\\" + server + @"\" + carpeta + @"\" + o_Inspeccion.ANIO_GEN + @"\PDF"
                            + @"\" + o_Inspeccion.ID_INSPECCION_PS + "_" + o_Inspeccion.NUMERO_GEN + "_" + o_Inspeccion.ANIO_GEN + "." + type;

            //convertDOCtoPDF(o_Inspeccion);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = "F-DSA-AVS-018", Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString() + ".pdf");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystem]
        [HttpPost]        
        public JsonResult ListarPruebaSeguridad(string Id_Anio)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                //ViewData["ANIOACTUALPLAN"] = Id_Anio;
                o_Plan.DESCRIPCION_ANO = Id_Anio.ToString();
                o_Plan.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                rpta = true;
                Str = new T_GENM_INSPECCION_PS_LN().ListarPruebaSeguridad(o_Plan);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosEjecutor(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO)
        {
            bool valido = true;
            mResponse error;
            bool flg_conexion = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona_dni(t_document, NUMERO_DOCUMENTO);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    error = new mResponse();

                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);
                            break;                        
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error.Mensaje,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }

                }
            }
            catch (Exception)
            {
                o_T_GENM_PERSONA_NATURAL = null;
            }
            return Json(new
            {
                rpta = valido,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        private byte[] ReportArray(string In_Inspeccion_PS)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptPruebaSeguridad.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_PS = CShrapEncryption.DecryptString(In_Inspeccion_PS, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_PS", Str_Value = Id_Inspeccion_PS });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        #region CONSULTA RENIEC
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                var consultaDNI = new objConsultaDNI()
                {
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response.ListaConsulta.coResultado == "0000")
                {
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else if (response.ListaConsulta.coResultado == "1002")
                {
                    error = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";
                    flg_conexion = false;
                }
                else
                {
                    error = "DNI consultado no válido";
                }
            }
            catch
            {
                error = "El servicio con la reniec no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        #endregion

        
    }
}

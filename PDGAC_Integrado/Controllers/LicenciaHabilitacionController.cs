using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class LicenciaHabilitacionController : baseController
    {
        //
        // GET: /LicenciaHabilitacion/
        
        public ActionResult Index(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_LICENCIA T_GENM_LICENCIA = new T_GENM_LICENCIA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();

            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            T_GENM_LICENCIA.TITULO = "Licencias Y Habilitaciones: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";
            T_GENM_LICENCIA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            return View(T_GENM_LICENCIA);
        }

        public ActionResult IndexTecnico(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_LICENCIA T_GENM_LICENCIA = new T_GENM_LICENCIA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();

            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            T_GENM_LICENCIA.TITULO = "Licencias Y Habilitaciones: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";
            T_GENM_LICENCIA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            return View(T_GENM_LICENCIA);
        }

        
        public ActionResult EditarLicencia(string Id_Personal_Aeronautico = "", string Index = "")
        {
            T_GENM_LICENCIA o_TGENM_LICENCIA;
            ViewBag.listaTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();
            ViewBag.listaTipoRestriccion = new List<T_MAE_TIPO_RESTRICCION>(); //new T_MAE_TIPO_RESTRICCION_LN().prd_select_Tipo_Restriccion();
            ViewBag.listaEstadoCard = new T_MAE_ESTADO_CARD_LN().prd_select_estado_card();
            ViewBag.listaEmpresa = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();
            ViewBag.listaAccExtranjera = new T_MAE_ACC_EXTRANJERA_LN().prd_select_acc_extranjera();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_LICENCIA = new T_GENM_LICENCIA();
                ViewBag.listaTipoRestriccion = new List<T_MAE_TIPO_RESTRICCION>();
                o_TGENM_LICENCIA.FLG_ESTADO = true;
                o_TGENM_LICENCIA.XID_LICENCIA = Index;
                o_TGENM_LICENCIA.XID_PERSONAL_AERONAUTICO = Id_Personal_Aeronautico;
                return PartialView("_NuevaLicencia", o_TGENM_LICENCIA);
            }
            else
            {
                o_TGENM_LICENCIA = new T_GENM_LICENCIA();                
                o_TGENM_LICENCIA.XID_LICENCIA = Index;
                o_TGENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_det_Licencia(o_TGENM_LICENCIA);
                ViewBag.listaTipoRestriccion = new T_MAE_TIPO_RESTRICCION_LN().prd_select_Tipo_Restriccion_x_tipo_Licecnia(o_TGENM_LICENCIA.XID_TIPO_LICENCIA);
                return PartialView("_EditarLicencia", o_TGENM_LICENCIA);
            }
            
        }

        [HttpPost]
        public JsonResult AjaxGenerateNuevoNroLicencia(string XID_TIPO_LICENCIA = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_LICENCIA_LN().prd_Generate_Numero_Licencia(XID_TIPO_LICENCIA);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    return Json(new { Rpta = false, Errors = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Errors = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CargarTipoRestriccion(string Id_Licencia)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_RESTRICCION = new List<T_MAE_TIPO_RESTRICCION>();

            try
            {
                l_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION_LN().prd_select_Tipo_Restriccion_x_tipo_Licecnia(Id_Licencia);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_RESTRICCION = l_MAE_TIPO_RESTRICCION
            }, JsonRequestBehavior.AllowGet);
        }

        
        [HttpPost]
        public JsonResult SaveLicencia(T_GENM_LICENCIA objLicencia)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objLicencia.FEC_REG = DateTime.Now;
                objLicencia.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objLicencia.XID_LICENCIA).Trim().Equals(string.Empty))
                {
                    objLicencia.FEC_REG = Variables.FechaHoy;
                    objLicencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objLicencia.FLG_ESTADO = true;
                    result = new T_GENM_LICENCIA_LN().prd_inserta_licencia(objLicencia);
                }
                else
                {
                    objLicencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objLicencia.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_LICENCIA_LN().prd_act_Licencia(objLicencia);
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

        
        [HttpPost]
        public JsonResult ListarLicencia(string objId_Personal_Aeronautico)
        {
            List<T_GENM_LICENCIA> l_GENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_sel_pag_licencia(objId_Personal_Aeronautico);

            return Json(new { l_GENM_LICENCIA = l_GENM_LICENCIA });
        }

        
        [HttpPost]
        public JsonResult ListarHabilitacion(string objId_Licencia)
        {
            List<T_GENM_HABILITACION_LIC> l_GENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC_LN().prd_sel_pag_Habilitacion(objId_Licencia);
            return Json(new { l_GENM_HABILITACION_LIC = l_GENM_HABILITACION_LIC });
        }

        
        public ActionResult Suspender(string Id_Licencia = "")
        {
            T_GEND_SUSPENCION_LICENCIA o_Tgend_Suspencion_Licencia = new T_GEND_SUSPENCION_LICENCIA();
            o_Tgend_Suspencion_Licencia.XID_LICENCIA = Id_Licencia;
            o_Tgend_Suspencion_Licencia.XID_SUSPENCION_LICENCIA = "";
            return PartialView("_Suspender", o_Tgend_Suspencion_Licencia);

        }

        
        [HttpPost]
        public JsonResult EliminarLicencia(string Id_Licencia)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_LICENCIA objLicencia = new T_GENM_LICENCIA();
                                
                objLicencia.FEC_ACT = DateTime.Now;
                objLicencia.XID_LICENCIA = Id_Licencia;
                                
                objLicencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objLicencia.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_LICENCIA_LN().prd_Eliminar_Licencia(objLicencia);
                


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

        
        [HttpPost]
        public JsonResult EliminarHabilitacion(string Id_Habilitacion_lic)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_HABILITACION_LIC objHabilitacionLic = new T_GENM_HABILITACION_LIC();

                objHabilitacionLic.FEC_ACT = DateTime.Now;
                objHabilitacionLic.XID_HABILITACION_LIC = Id_Habilitacion_lic;

                objHabilitacionLic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objHabilitacionLic.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_HABILITACION_LIC_LN().prd_Eliminar_Habilitacion(objHabilitacionLic);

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

        
        [HttpPost]
        public JsonResult EliminarEvaluacionLic(string Id_Evaluacion, string Motivo_Eliminacion = null)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_EVALUACION_LIC objEvaluacion = new T_GENM_EVALUACION_LIC();

                objEvaluacion.FEC_ACT = DateTime.Now;
                objEvaluacion.XID_EVALUACION_LIC = Id_Evaluacion;
                objEvaluacion.MOTIVO_ELIMINACION = (Motivo_Eliminacion ?? "").Length > 500
                    ? Motivo_Eliminacion.Substring(0, 500)
                    : Motivo_Eliminacion;
                objEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objEvaluacion.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_LICENCIA_LN().prd_Eliminar_Evaluacion_Lic(objEvaluacion);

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

        
        [HttpPost]
        public JsonResult EliminarEvaluacionHab(string Id_Evaluacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_EVALUACION_HABILITACION objEvaluacion = new T_GENM_EVALUACION_HABILITACION();

                objEvaluacion.FEC_ACT = DateTime.Now;
                objEvaluacion.XID_EVALUACION_HABILITACION = Id_Evaluacion;

                objEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objEvaluacion.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_LICENCIA_LN().prd_Eliminar_Evaluacion_Hab(objEvaluacion);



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


        
        [HttpPost]
        public JsonResult SaveSuspencion(T_GEND_SUSPENCION_LICENCIA objSuspencion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objSuspencion.FEC_REG = DateTime.Now;

                if (DataUtil.NullString(objSuspencion.XID_SUSPENCION_LICENCIA).Trim().Equals(string.Empty))
                {
                    objSuspencion.FEC_REG = Variables.FechaHoy;
                    objSuspencion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuspencion.FLG_ESTADO = true;
                    result = new T_GENM_LICENCIA_LN().prd_inserta_suspencion(objSuspencion);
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

        
        [HttpPost]
        public JsonResult ActivarLicencia(string Id_Licencia)
        {
            T_GENM_LICENCIA objLicencia = new T_GENM_LICENCIA();

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objLicencia.FEC_ACT = DateTime.Now;
                objLicencia.FEC_ACT = Variables.FechaHoy;
                objLicencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objLicencia.XID_LICENCIA = Id_Licencia;
                result = new T_GENM_LICENCIA_LN().prd_activar_licencia(objLicencia);             
                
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

        
        public ActionResult EditarHabilitacion(string Id_Tipo_Licencia = "", string Index = "", string Id_Licencia = "")
        {
            T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC;
            ViewBag.listaTipoHabilitacion = new T_GEND_TIP_LICEN_TIP_HABIL_LN().prd_sel_tipo_habilitacion_Licencia(Id_Tipo_Licencia);
            ViewBag.listaEmpresa = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();

            T_GENM_LICENCIA   o_TGENM_LICENCIA = new T_GENM_LICENCIA();
            o_TGENM_LICENCIA.XID_LICENCIA = Id_Licencia;
            o_TGENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_det_Licencia(o_TGENM_LICENCIA);

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                o_TGENM_HABILITACION_LIC.FLG_ESTADO = true;
                o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC = Index;
                o_TGENM_HABILITACION_LIC.XID_LICENCIA = Id_Licencia;                
                o_TGENM_HABILITACION_LIC.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;
                o_TGENM_HABILITACION_LIC.NRO_ORDEN = 9;
                return PartialView("_NuevaHabilitacion", o_TGENM_HABILITACION_LIC);
            }
            else
            {
                o_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC = Index;
                o_TGENM_HABILITACION_LIC.XID_LICENCIA = Id_Licencia;
                o_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC_LN().prd_det_habilitacion(o_TGENM_HABILITACION_LIC);
                o_TGENM_HABILITACION_LIC.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;
                return PartialView("_EditarHabilitacion", o_TGENM_HABILITACION_LIC);
            }
        }

        
        [HttpPost]
        public JsonResult SaveHabilitacion(T_GENM_HABILITACION_LIC objHabilitacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objHabilitacion.FEC_REG = DateTime.Now;
                objHabilitacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objHabilitacion.XID_HABILITACION_LIC).Trim().Equals(string.Empty))
                {
                    objHabilitacion.FEC_REG = Variables.FechaHoy;
                    objHabilitacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objHabilitacion.FLG_ESTADO = true;
                    result = new T_GENM_HABILITACION_LIC_LN().prd_inserta_Habilitacion(objHabilitacion);
                }
                else
                {
                    objHabilitacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objHabilitacion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_HABILITACION_LIC_LN().prd_act_Habilitacion(objHabilitacion);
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

        
        public ActionResult SuspenderHabilitacion(string Id_Licencia = "", string Id_Habilitacion = "")
        {
            T_GEND_SUSPENCION_HABILITACION o_Tgend_Suspencion_Habilitacion = new T_GEND_SUSPENCION_HABILITACION();
            o_Tgend_Suspencion_Habilitacion.XID_HABILITACION_LIC = Id_Licencia;
            o_Tgend_Suspencion_Habilitacion.XID_SUSPENCION_HABILITACION = "";
            return PartialView("_SuspenderHabilitacion", o_Tgend_Suspencion_Habilitacion);

        }

        
        [HttpPost]
        public JsonResult SaveSuspencionhabilitacion(T_GEND_SUSPENCION_HABILITACION objSuspencion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objSuspencion.FEC_REG = DateTime.Now;

                if (DataUtil.NullString(objSuspencion.XID_SUSPENCION_HABILITACION).Trim().Equals(string.Empty))
                {
                    objSuspencion.FEC_REG = Variables.FechaHoy;
                    objSuspencion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuspencion.FLG_ESTADO = true;
                    result = new T_GENM_HABILITACION_LIC_LN().prd_inserta_suspencion(objSuspencion);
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

        
        [HttpPost]
        public JsonResult ActivarHabilitacion(string Id_Habilitacion)
        {
            T_GENM_HABILITACION_LIC objHabilitacion = new T_GENM_HABILITACION_LIC();

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objHabilitacion.FEC_ACT = DateTime.Now;
                objHabilitacion.FEC_ACT = Variables.FechaHoy;
                objHabilitacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objHabilitacion.XID_HABILITACION_LIC = Id_Habilitacion;
                result = new T_GENM_HABILITACION_LIC_LN().prd_activar_habilitacion(objHabilitacion);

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

        
        [HttpPost]
        public JsonResult ListarEvaluacion(string objId_Licencia)
        {
            List<T_GENM_EVALUACION_LIC> l_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC_LN().prd_sel_pag_Evaluacion(objId_Licencia);
            return Json(new { l_GENM_EVALUACION_LIC = l_GENM_EVALUACION_LIC });
        }

        
        [HttpPost]
        public JsonResult ListarEvaluacionHabilitacion(string objId_Habilitacion)
        {
            List<T_GENM_EVALUACION_HABILITACION> l_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION_LN().prd_sel_pag_Evaluacion_Hab(objId_Habilitacion);
            return Json(new { l_GENM_EVALUACION_HABILITACION = l_GENM_EVALUACION_LIC });
        }

        
        public ActionResult EditarEvaluacion(string Id_Tipo_Licencia = "", string Index = "", string Id_Licencia = "")
        {
            T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC;
            var listaTipoEvaluacion = new T_GEND_TIP_LICEN_TIP_EVALUAC_LN().prd_sel_tipo_Evaluacion_Licencia(Id_Tipo_Licencia);
            T_GENM_LICENCIA o_TGENM_LICENCIA = new T_GENM_LICENCIA();
            o_TGENM_LICENCIA.XID_LICENCIA = Id_Licencia;
            o_TGENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_det_Licencia(o_TGENM_LICENCIA);

            var VENCIMIENTO_EVALUACION = listaTipoEvaluacion.Where(e => e.ID_OLD_LIC == 2).FirstOrDefault();

            ViewBag.listaTipoEvaluacion = listaTipoEvaluacion;

            var periodos = (
                from p in listaTipoEvaluacion
                where p.PERIODO_VENCIMIENTO2 != 0
                select new
                {
                    key = p.XID_TIPO_EVALUACION_LIC,
                    label = p.PERIODO_VENCIMIENTO2
                }).ToArray();
            ViewBag.Periodos = new JavaScriptSerializer().Serialize(periodos);

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                o_TGENM_EVALUACION_LIC.FLG_ESTADO = true;
                o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC = Index;
                o_TGENM_EVALUACION_LIC.XID_LICENCIA = Id_Licencia;
                o_TGENM_EVALUACION_LIC.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;
                o_TGENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO = o_TGENM_LICENCIA.XID_PERSONAL_AERONAUTICO;
                o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION = DateTime.Now;
                
                o_TGENM_EVALUACION_LIC.FLG_PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.FLG_PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.XID_VENCIMIENTO_LICENCIA = (VENCIMIENTO_EVALUACION != null) ? CShrapEncryption.EncryptString(VENCIMIENTO_EVALUACION.ID_TIPO_EVALUACION_LIC.ToString(), VariablesWeb.AuthKey) : "";
                
                return PartialView("_NuevaEvaluacion", o_TGENM_EVALUACION_LIC);
            }
            else
            {
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC = Index;
                o_TGENM_EVALUACION_LIC.XID_LICENCIA = Id_Licencia;
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC_LN().prd_det_Evaluacion(o_TGENM_EVALUACION_LIC);
                o_TGENM_EVALUACION_LIC.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;

                o_TGENM_EVALUACION_LIC.FLG_PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.FLG_PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.XID_VENCIMIENTO_LICENCIA = (VENCIMIENTO_EVALUACION != null) ? CShrapEncryption.EncryptString(VENCIMIENTO_EVALUACION.ID_TIPO_EVALUACION_LIC.ToString(), VariablesWeb.AuthKey) : "";
                
                return PartialView("_EditarEvaluacion", o_TGENM_EVALUACION_LIC);
            }

        }

        
        [HttpPost]
        public JsonResult SaveEvaluacion(T_GENM_EVALUACION_LIC objEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objEvaluacion.FEC_REG = DateTime.Now;
                objEvaluacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEvaluacion.XID_EVALUACION_LIC).Trim().Equals(string.Empty))
                {
                    objEvaluacion.FEC_REG = Variables.FechaHoy;
                    objEvaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEvaluacion.FLG_ESTADO = true;
                    result = new T_GENM_EVALUACION_LIC_LN().prd_inserta_evaluacion(objEvaluacion);
                }
                else
                {
                    objEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEvaluacion.FEC_ACT = Variables.FechaHoy;
                    objEvaluacion.FECHA_EXPEDICION = (objEvaluacion.FECHA_EXPEDICION == null) ? Variables.FechaHoy : objEvaluacion.FECHA_EXPEDICION; 
                    //objEvaluacion.FECHA_EXPEDICION = Variables.FechaHoy;
                    result = new T_GENM_EVALUACION_LIC_LN().prd_act_Evaluacion(objEvaluacion);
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

        public ActionResult EncontrarProrroga(string objIdTipoEvaluacion)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string XFLG_PRORROGA;

            try {
                T_MAE_TIPO_EVALUACION_LIC T_MAE_TIPO_EVALUACION = new T_MAE_TIPO_EVALUACION_LIC();
                T_MAE_TIPO_EVALUACION.XID_TIPO_EVALUACION_LIC = objIdTipoEvaluacion;
                T_MAE_TIPO_EVALUACION = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_det_tipo_evaluacion(T_MAE_TIPO_EVALUACION);
                XFLG_PRORROGA = T_MAE_TIPO_EVALUACION.XFLG_PRORROGA;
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
                XFLG_PRORROGA = XFLG_PRORROGA          
            }, JsonRequestBehavior.AllowGet);
        } 
                
        
        public ActionResult EditarEvaluacionHabilitacion(string Id_Tipo_Habilitacion = "", string Index = "", string Id_Habilitacion = "")
        {
            T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_LIC;
            ViewBag.listaTipoEvaluacion = new T_GEND_TIP_HABIL_TIP_EVALU_LIC_LN().prd_select_tipo_Evaluacion_Hab(Id_Tipo_Habilitacion);
            T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
            o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC = Id_Habilitacion;
            o_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC_LN().prd_det_habilitacion(o_TGENM_HABILITACION_LIC);
            
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION();
                o_TGENM_EVALUACION_LIC.FLG_ESTADO = true;
                o_TGENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION = Index;
                o_TGENM_EVALUACION_LIC.XID_HABILITACION_LIC = Id_Habilitacion;
                o_TGENM_EVALUACION_LIC.TIPO_HABILITACION = o_TGENM_HABILITACION_LIC.TIPO_HABILITACION;
                o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION = DateTime.Now;
                return PartialView("_NuevaEvaluacionHabilitacion", o_TGENM_EVALUACION_LIC);
            }
            else
            {
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION();
                o_TGENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION = Index;
                o_TGENM_EVALUACION_LIC.XID_HABILITACION_LIC = Id_Habilitacion;
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION_LN().prd_det_Evaluacion_Hab(o_TGENM_EVALUACION_LIC);
                o_TGENM_EVALUACION_LIC.TIPO_HABILITACION = o_TGENM_HABILITACION_LIC.TIPO_HABILITACION;
                return PartialView("_EditarEvaluacionHabilitacion", o_TGENM_EVALUACION_LIC);
            }

        }

        
        [HttpPost]
        public JsonResult SaveEvaluacionHabilitacion(T_GENM_EVALUACION_HABILITACION objEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objEvaluacion.FEC_REG = DateTime.Now;
                objEvaluacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEvaluacion.XID_EVALUACION_HABILITACION).Trim().Equals(string.Empty))
                {
                    objEvaluacion.FEC_REG = Variables.FechaHoy;
                    objEvaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEvaluacion.FLG_ESTADO = true;
                    result = new T_GENM_EVALUACION_HABILITACION_LN().prd_inserta_evaluacion_Hab(objEvaluacion);
                }
                else
                {
                    objEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEvaluacion.FEC_ACT = Variables.FechaHoy;
                    objEvaluacion.FECHA_EXPEDICION = (objEvaluacion.FECHA_EXPEDICION == null) ? Variables.FechaHoy : objEvaluacion.FECHA_EXPEDICION; 
                    //objEvaluacion.FECHA_EXPEDICION = Variables.FechaHoy;
                    result = new T_GENM_EVALUACION_HABILITACION_LN().prd_act_Evaluacion_Hab(objEvaluacion);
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

        public ActionResult NuevaEvaluacion()
        {
            return PartialView();
        }

        //public ActionResult EditarEvaluacion()
        //{
        //    return PartialView();
        //}

        //public ActionResult IndexHabilitacion()
        //{
        //    return View();
        //}

        public ActionResult NuevaHabilitacion()
        {
            return PartialView();
        }

        public ActionResult AsociarEvaluacionMedica()
        {
            return PartialView();
        }

        
        [HttpGet]
        public ActionResult VerRptLicenciaCard(string XID_LICENCIA = "", int ID_PAGO_ONLINE = 0)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaCard.rdl";

            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_LICENCIA", Str_Value = CShrapEncryption.DecryptString(XID_LICENCIA, VariablesWeb.AuthKey) });

            beReporte.KEY1 = XID_LICENCIA;
            beReporte.ID_PAGO_ONLINE = ID_PAGO_ONLINE;

            //beReporte.KEY2 = ID_EMISION_CARD == 0 ? "" : Convert.ToString(ID_EMISION_CARD);

            //beReporte.CONTADOR = new T_GEND_EMISION_CARD_LN().prd_contador_emision_card(XID_LICENCIA);

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return PartialView("VerLicenciaCardReporte", beReporte);
        }

        
        [HttpGet]
        public ActionResult VerRptEvaluacionAsoc(string XID_NRO_EVAL_FICHA = "")
        {
                     
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedAsoc.rdl";

            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_EVAL_NUMERO_FICHA", Str_Value = CShrapEncryption.DecryptString(XID_NRO_EVAL_FICHA, VariablesWeb.AuthKey) });

            
            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return PartialView("VerReporteEvaluacionAsoc", beReporte);
        }


        
        [HttpPost]
        public JsonResult SaveEmisionCard(T_GEND_EMISION_CARD objEmisionCard)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objEmisionCard.XID_LICENCIA).Trim().Equals(string.Empty))
                {
                    objEmisionCard.FEC_REG = Variables.FechaHoy;
                    objEmisionCard.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEmisionCard.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEmisionCard.FEC_ACT = Variables.FechaHoy;

                    result = new T_GEND_EMISION_CARD_LN().prd_inserta_emision_card(objEmisionCard);

                    if (objEmisionCard.ID_PAGO_ONLINE != 0 && Convert.ToBoolean(result["flag"]))
                    {
                        T_GEND_CONCEPTO_PAGO_ONLINE o_Gend_Concepto_Pago_Online = new T_GEND_CONCEPTO_PAGO_ONLINE();
                        o_Gend_Concepto_Pago_Online.ID_PAGO_ONLINE = objEmisionCard.ID_PAGO_ONLINE;
                        o_Gend_Concepto_Pago_Online.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Gend_Concepto_Pago_Online.FEC_REG = Variables.FechaHoy;

                        var Id_Emision_Card = result["Id_Emision_Card"];

                        result = new T_GEND_CONCEPTO_PAGO_ONLINE_LN().prd_ins_apto_bandeja_online(o_Gend_Concepto_Pago_Online);

                        if (Convert.ToBoolean(result["flag"])) result.Add("Id_Emision_Card", Id_Emision_Card);
                    }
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
                Id_Emision_Card = result["Id_Emision_Card"].ToString().Trim()
            }, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult UltimoNumeroLicencia()
        {
            return PartialView();        
        }

        
        public ActionResult ListarUltimoNumeroLicencia(string NRO_LICENCIA, int page = 0, int pageSize = 10)
        {
            List<T_GENM_LICENCIA> l_GENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_sel_pag_ultimo_nro_lic(NRO_LICENCIA, page, pageSize);

            pageSize = l_GENM_LICENCIA.Count == 0 ? 0 : l_GENM_LICENCIA[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_LICENCIA }, JsonRequestBehavior.AllowGet);
        }

        
        [HttpPost]
        public JsonResult AtenderEmisionLic(List<T_GEND_EMISION_CARD> ListBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ListBandeja.Count() >0)
                {
                    List<T_GEND_CONCEPTO_PAGO_ONLINE> l_Gend_Concepto_Pago_Online = new List<T_GEND_CONCEPTO_PAGO_ONLINE>();
                    T_GEND_CONCEPTO_PAGO_ONLINE o_Gend_Concepto_Pago_Online = null;

                    foreach (T_GEND_EMISION_CARD item in ListBandeja)
                    {
                        o_Gend_Concepto_Pago_Online = new T_GEND_CONCEPTO_PAGO_ONLINE();
                        o_Gend_Concepto_Pago_Online.ID_PAGO_ONLINE = item.ID_PAGO_ONLINE;
                        o_Gend_Concepto_Pago_Online.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Gend_Concepto_Pago_Online.FEC_REG = Variables.FechaHoy;
                        l_Gend_Concepto_Pago_Online.Add(o_Gend_Concepto_Pago_Online);
                    }


                    var xEleBandeja = new XElement("ROW",
                                   from emp in l_Gend_Concepto_Pago_Online
                                   select new XElement("T_GEND_CONCEPTO_PAGO_ONLINE",
                                       new XElement("ID_PAGO_ONLINE", emp.ID_PAGO_ONLINE),
                                       new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG)
                                     ));

                    result = new T_GEND_CONCEPTO_PAGO_ONLINE_LN().prd_ins_apto_lbandeja_online(xEleBandeja);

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
                else
                {
                    lista.Add("*", "Debe seleccionar como minimo un registro!!!");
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
                errores = lista
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditarFechaProrroga(string Id_Tipo_Licencia = "", string Index = "", string Id_Licencia = "")
        {
            T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
            
            var listaTipoEvaluacion = new T_GEND_TIP_LICEN_TIP_EVALUAC_LN().prd_sel_tipo_Evaluacion_Licencia(Id_Tipo_Licencia);
            T_GENM_LICENCIA o_TGENM_LICENCIA = new T_GENM_LICENCIA();
            o_TGENM_LICENCIA.XID_LICENCIA = Id_Licencia;
            o_TGENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_det_Licencia(o_TGENM_LICENCIA);

            var VENCIMIENTO_EVALUACION = listaTipoEvaluacion.Where(e => e.ID_OLD_LIC == 2).FirstOrDefault();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                
                o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC = Index;
                o_TGENM_EVALUACION_LIC.XID_LICENCIA = Id_Licencia;
                o_TGENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC_LN().prd_det_Evaluacion(o_TGENM_EVALUACION_LIC);
                o_TGENM_EVALUACION_LIC.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;

                o_TGENM_EVALUACION_LIC.FLG_PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.FLG_PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.PERIODO_VENCIMIENTO = o_TGENM_LICENCIA.PERIODO_VENCIMIENTO;
                o_TGENM_EVALUACION_LIC.XID_VENCIMIENTO_LICENCIA = (VENCIMIENTO_EVALUACION != null) ? CShrapEncryption.EncryptString(VENCIMIENTO_EVALUACION.ID_TIPO_EVALUACION_LIC.ToString(), VariablesWeb.AuthKey) : "";
                o_TGENM_EVALUACION_LIC.FECHA_NEW_PRORROGA = (Convert.ToDateTime(o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO).AddDays(1)).ToString("dd'/'MM'/'yyyy");
                
            }

            return PartialView("_FechaProrrogaEvaluacion", o_TGENM_EVALUACION_LIC);

        }

        [HttpPost]
        public JsonResult SaveFechaProrroga(T_GENM_EVALUACION_LIC objEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objEvaluacion.FEC_REG = DateTime.Now;
                objEvaluacion.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objEvaluacion.XID_EVALUACION_LIC).Trim().Equals(string.Empty))
                {
                    objEvaluacion.FECHA_PRORROGA = objEvaluacion.FECHA_PRORROGA;
                    objEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEvaluacion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_EVALUACION_LIC_LN().prd_his_fecha_prorroga(objEvaluacion);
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

    }
}

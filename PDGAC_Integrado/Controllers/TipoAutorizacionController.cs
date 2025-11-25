using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using Entidades;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class TipoAutorizacionController : Controller
    {
        //
        // GET: /Trabajador/

        public ActionResult Index()
        {
            var o_TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION();
            
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetTipoAutorizaciones(string DESCRIPCION = "")
        {
            var TipoAutorizaciones = new T_MAE_TIPO_AUTORIZACION_LN().prd_pagina_tipo_autorizacion(DESCRIPCION);

            return Json(new { data = TipoAutorizaciones }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewTipoAutorizacion()
        {
            var o_TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION();
            o_TipoAutorizacion.T_MAE_TIPO_AUTORIZACIONES = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion_origen();
            ViewBag.listaTipoActividad = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_select_tipo_actividad();
            
            var o_TipoAutorizacionSinOrigen = new T_MAE_TIPO_AUTORIZACION();
            o_TipoAutorizacionSinOrigen.ID_TIPO_AUTORIZACION = 0;
            o_TipoAutorizacionSinOrigen.DESCRIPCION = "SIN TIPO DE AUTORIZACÓN ORIGEN";

            o_TipoAutorizacion.T_MAE_TIPO_AUTORIZACIONES.Insert(0, o_TipoAutorizacionSinOrigen);

            return PartialView(o_TipoAutorizacion);
        }

        [UserSystem]
        public ActionResult EditTipoAutorizacion(int ID_TIPO_AUTORIZACION)
        {
            var o_TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().prd_get_tipo_autorizacion(ID_TIPO_AUTORIZACION);
            o_TipoAutorizacion.T_MAE_TIPO_AUTORIZACIONES = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion_origen();
            ViewBag.listaTipoActividad = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_select_tipo_actividad();

            return PartialView(o_TipoAutorizacion);
        }

        [UserSystem]
        public ActionResult SaveTipoAutorizacion(T_MAE_TIPO_AUTORIZACION TipoAutorizacion)
        {
            var valido = TryUpdateModel<T_MAE_TIPO_AUTORIZACION>(TipoAutorizacion);
            string id_Tipo_Autorizacion = "";

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultTip = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (TipoAutorizacion.ID_TIPO_AUTORIZACION.ToString() == Variables.ValorFalso)
                    {
                        TipoAutorizacion.FEC_REG = Variables.FechaHoy;
                        TipoAutorizacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_AUTORIZACION_LN().prd_create_tipo_autorizacion(TipoAutorizacion);
                        id_Tipo_Autorizacion = Convert.ToString(result["Id_Tipo_Autorizacion"]);
                    }
                    else
                    {
                        TipoAutorizacion.FEC_ACT = Variables.FechaHoy;
                        TipoAutorizacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        id_Tipo_Autorizacion = CShrapEncryption.EncryptString(TipoAutorizacion.ID_TIPO_AUTORIZACION.ToString(),VariablesWeb.AuthKey);
                        result = new T_MAE_TIPO_AUTORIZACION_LN().prd_update_tipo_autorizacion(TipoAutorizacion);
                        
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
                    if (TipoAutorizacion.T_MAE_TIPO_ACTIVIDAD != null)
                    { 
                        foreach (string id_actividades in TipoAutorizacion.T_MAE_TIPO_ACTIVIDAD)
                        {
                            T_GEND_TIP_AUTO_TIP_ACTIV o_T_Gend_Tip_auto_tip_activ = new T_GEND_TIP_AUTO_TIP_ACTIV();
                            o_T_Gend_Tip_auto_tip_activ.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Tip_auto_tip_activ.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Tip_auto_tip_activ.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Tip_auto_tip_activ.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Tip_auto_tip_activ.FLG_ESTADO = true;
                            o_T_Gend_Tip_auto_tip_activ.XID_TIPO_ACTIVIDAD_AUTORIZAC = id_actividades;
                            o_T_Gend_Tip_auto_tip_activ.XID_TIPO_AUTORIZACION = id_Tipo_Autorizacion;
                            resultTip = new T_MAE_TIPO_AUTORIZACION_LN().prd_inserta_gend_tip_auto_tip_act(o_T_Gend_Tip_auto_tip_activ);
                        }

                        if (!Convert.ToBoolean(resultTip["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosMultiselec(string Id_Autorizacion)
        {
            Id_Autorizacion = CShrapEncryption.EncryptString(Id_Autorizacion, VariablesWeb.AuthKey);
            bool flag = true;
            string message = "";
            string varDatoActividad = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDatoActividad = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_gend_tip_auto_act(Id_Autorizacion);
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
                varDatoActividad = varDatoActividad
            }, JsonRequestBehavior.AllowGet);

        }
    }
}

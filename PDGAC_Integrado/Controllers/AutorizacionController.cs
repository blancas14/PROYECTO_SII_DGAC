using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;
namespace PDGAC_Integrado.Controllers
{
    public class AutorizacionController : Controller
    {


        [UserSystemAttribute]
        public ActionResult ListaAutorizacion(string Id_Persona_juridica = "", string tipo_empresa = "", string tipo_usuario = "")
        {
            List<T_GENM_AUTORIZACION> l_T_GENM_AUTORIZACION = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(Id_Persona_juridica, tipo_empresa, tipo_usuario);
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaAutorizacion", l_T_GENM_AUTORIZACION);
            }
            else
            {
                return View(l_T_GENM_AUTORIZACION);
            }
        }

        private void LlenarMaestras()
        {
            //ViewBag.ListaAutorizacionOrigen = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion_origen();
            //ViewBag.ListaTipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion("0");
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminaAutorizacion(string Autorizacion)
        {
            T_GENM_AUTORIZACION oAutorizacion = new T_GENM_AUTORIZACION();
            oAutorizacion.XAUTORIZACION = Autorizacion;
            
            oAutorizacion.FEC_ACT = DateTime.Now;
            oAutorizacion.FEC_REG = DateTime.Now;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                oAutorizacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oAutorizacion.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_AUTORIZACION_LN().prd_elimina_autorizacion(oAutorizacion);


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
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult TipoAutorizacionOrigen()
        {
            List<T_MAE_TIPO_AUTORIZACION> l_Tipo_Autorizacion_Origen = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion_origen();
            return Json(new { l_Tipo_Autorizacion_Origen = l_Tipo_Autorizacion_Origen }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult TipoAutorizacion(string Tipo_Autorizacion)
        {
            List<T_MAE_TIPO_AUTORIZACION> l_Tipo_Autorizacion = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion(Tipo_Autorizacion);
            string tipo = CShrapEncryption.DecryptString(Tipo_Autorizacion, VariablesWeb.AuthKey);
            return Json(new { l_Tipo_Autorizacion = l_Tipo_Autorizacion, tipo = tipo}, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult TipoEstadoAutorizacion()
        {
            string tipo = "AUTORIZACION";
            List<T_MAE_ESTADO_AUTO_CERT> l_Estado_Autorizacion = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);
            return Json(new { l_Estado_Autorizacion = l_Estado_Autorizacion }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystemAttribute]
        public ActionResult Autorizacion(string Autorizacion = "", string Id_Persona_juridica = "", string tipo_empresa = "", string tipo_usuario = "")
        {
            if(tipo_usuario.Trim().Equals(string.Empty))
                return RedirectToAction("Index", "Login");
            
            T_GENM_AUTORIZACION o_GenmAutorizacion = null;
            string tipo = "AUTORIZACION";
            ViewBag.listaAutorizacionOrigen = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion_origen();
            ViewBag.listaEstado = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);
            ViewData["XNACIONALIDAD_"] = tipo_empresa;
            ViewData["XTIPO_USUARIO_"] = tipo_usuario;
            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Autorizacion", VariablesWeb.AuthKey);
            tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey);
            tipo_empresa = CShrapEncryption.DecryptString(tipo_empresa, VariablesWeb.AuthKey);
            string filtro_Nombre = ""; string filtro_Apellidos = ""; int hdPag_otragrilla = 1; int hdRegxPag_otragrilla = 5;

            if (Autorizacion.Trim().Equals(string.Empty))
            {
                o_GenmAutorizacion = new T_GENM_AUTORIZACION();
                o_GenmAutorizacion.XAUTORIZACION = Autorizacion;
                o_GenmAutorizacion.XPERSONA_JURIDICA = Id_Persona_juridica;
                o_GenmAutorizacion.XNACIONALIDAD = tipo_empresa;
                o_GenmAutorizacion.XTIPO_USUARIO = tipo_usuario;
                o_GenmAutorizacion.ListaContactoAutorizacion = new List<T_GENM_CONTACTO_AUTORIZACION>();
                ViewBag.listaTipoAutorizacion = new List<T_MAE_TIPO_AUTORIZACION>();
                ViewBag.listaTipoActividad = new List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC>();

            }
            else
            {
                o_GenmAutorizacion = new T_GENM_AUTORIZACION();
                o_GenmAutorizacion.XAUTORIZACION = Autorizacion; 
                //o_GenmAutorizacion.XNACIONALIDAD = tipo_empresa;
                o_GenmAutorizacion = new T_GENM_AUTORIZACION_LN().prd_detalle_autorizacion(o_GenmAutorizacion);
                o_GenmAutorizacion.XNACIONALIDAD = tipo_empresa;
                o_GenmAutorizacion.XTIPO_USUARIO = tipo_usuario;
                o_GenmAutorizacion.ListaContactoAutorizacion = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_pagina_Contacto(o_GenmAutorizacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
                if (o_GenmAutorizacion.ListaContactoAutorizacion.Count > 0)
                {
                    o_GenmAutorizacion.ListaContactoAutorizacion[0].CantRegxPag = hdRegxPag_otragrilla;
                    o_GenmAutorizacion.ListaContactoAutorizacion[0].Pagina = hdPag_otragrilla;
                }
                ViewBag.listaTipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion(o_GenmAutorizacion.XTIPO_AUTORIZACION_ORIGEN);
                ViewBag.listaTipoActividad = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_select_Tipo_Actividad_Auto(o_GenmAutorizacion.XTIPO_AUTORIZACION);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_Autorizacion", o_GenmAutorizacion);
            }
            return View("_Autorizacion", o_GenmAutorizacion);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAutorizacion(T_GENM_AUTORIZACION oAutorizacion, List<T_GEND_AUTORIZAC_TIP_ACTIVIDAD> objTipoactividad)
        {
            oAutorizacion.FEC_ACT = DateTime.Now;
            oAutorizacion.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_AUTORIZACION>(oAutorizacion);
            oAutorizacion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oAutorizacion.NOMBRE_BASE_PRINCIPAL);
            oAutorizacion.RESOLUCION_DIRECTORIAL = DataUtil.NullString(oAutorizacion.RESOLUCION_DIRECTORIAL);
            oAutorizacion.DIRECCION_AUTORIZACION = DataUtil.NullString(oAutorizacion.DIRECCION_AUTORIZACION);
            //string cadena_actividad = "";
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultTipoActividad = new Dictionary<string, object>();

                try
                {
                    //if (objTipoactividad != null)
                    //{
                    //    foreach (T_GEND_AUTORIZAC_TIP_ACTIVIDAD o_T_Gend_Auto_Tip_Actividad in objTipoactividad)
                    //    {
                    //        cadena_actividad = cadena_actividad + "," + CShrapEncryption.DecryptString(o_T_Gend_Auto_Tip_Actividad.XID_TIPO_ACTIVIDAD_AUTORIZAC, VariablesWeb.AuthKey);

                    //    }
                    //    cadena_actividad = cadena_actividad.Substring(1, cadena_actividad.Length - 1);
                    //}
                   

                    if (oAutorizacion.XAUTORIZACION.Trim().Equals(string.Empty))
                    {
                        oAutorizacion.FEC_REG = Variables.FechaHoy;
                        oAutorizacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAutorizacion.FLG_ESTADO = true;
                        oAutorizacion.FLG_AMPLIACION = false;
                        //oAutorizacion.CADENA_TIPO_ACTIVIDAD = cadena_actividad;
                        result = new T_GENM_AUTORIZACION_LN().prd_inserta_autorizacion(oAutorizacion);
                        oAutorizacion.XAUTORIZACION = Convert.ToString(result["Id_Autorizacion"]);
                    }
                    else
                    {
                        oAutorizacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAutorizacion.FEC_ACT = Variables.FechaHoy;
                        oAutorizacion.FLG_ESTADO = true;
                        //oAutorizacion.CADENA_TIPO_ACTIVIDAD = cadena_actividad;
                        result = new T_GENM_AUTORIZACION_LN().prd_actualiza_autorizacion(oAutorizacion);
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

                    if (objTipoactividad != null)
                    {
                        foreach (T_GEND_AUTORIZAC_TIP_ACTIVIDAD o_T_Gend_Auto_Tip_Actividad in objTipoactividad)
                        {
                            o_T_Gend_Auto_Tip_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Auto_Tip_Actividad.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Auto_Tip_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Auto_Tip_Actividad.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Auto_Tip_Actividad.FLG_ESTADO = true;
                            o_T_Gend_Auto_Tip_Actividad.XID_AUTORIZACION = oAutorizacion.XAUTORIZACION;
                            resultTipoActividad = new T_GENM_AUTORIZACION_LN().prd_insrt_gend_auto_tip_activi(o_T_Gend_Auto_Tip_Actividad);
                        }


                        if (!Convert.ToBoolean(resultTipoActividad["flag"]))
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

                ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Autorizacion", VariablesWeb.AuthKey);
                ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oAutorizacion.XPERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] }) 
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAmpliacion(T_GEND_AUTORIZACION_AMPLIACION oAmpliacion)
        {
            oAmpliacion.FEC_ACT = DateTime.Now;
            oAmpliacion.FEC_REG = DateTime.Now;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
                try
                {
                    oAmpliacion.FEC_REG = Variables.FechaHoy;
                    oAmpliacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oAmpliacion.FLG_ESTADO = true;
                    result = new T_GEND_AUTORIZACION_AMPLIACION_LN().prd_inserta_auto_ampliacion(oAmpliacion);
                    
                    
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
                //url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oAutorizacion.XPERSONA_JURIDICA, tipo = "Autorizacion" })
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListadoAmpliacion(string autorizacion)
        {
            T_GEND_AUTORIZACION_AMPLIACION oAmpliacion = new T_GEND_AUTORIZACION_AMPLIACION();
            oAmpliacion.XAUTORIZACION = autorizacion;
            List<T_GEND_AUTORIZACION_AMPLIACION> l_Autorizacion_Ampliacion = new T_GEND_AUTORIZACION_AMPLIACION_LN().prd_select_auto_ampliacion(oAmpliacion);
            return Json(new { l_Autorizacion_Ampliacion = l_Autorizacion_Ampliacion }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VericarEnProceso(string estado)
        {
            string estado1 = CShrapEncryption.DecryptString(estado, VariablesWeb.AuthKey);

            return Json(new { estado = estado1 }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult ViewHistorico(string PersonaNatural = " ", string XAUTORIZACION="")
        {
            T_GENM_AUTORIZACION o_GenmAutorizacion = new T_GENM_AUTORIZACION();
            o_GenmAutorizacion.XAUTORIZACION = XAUTORIZACION;
            o_GenmAutorizacion.XPERSONA_JURIDICA = PersonaNatural;
            return PartialView("_ViewHistorico", o_GenmAutorizacion);
        }

        public ActionResult GetHistoricos(string id_persona, string xid_autorizacion)
        {
            var Historicos = new T_GENM_AUTORIZACION_LN().prd_pagina_historicobyAut(id_persona, xid_autorizacion);
            return Json(new { data = Historicos }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DetalleHistorico()
        {
            T_GENM_AUTORIZACION o_GenmDetHistorico = null;
            return PartialView("_DetHistorico", o_GenmDetHistorico);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult TipoActividad(String Id_TipoAutorizacion)
        {
            List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> l_TipoActividad = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_select_Tipo_Actividad_Auto(Id_TipoAutorizacion);
            return Json(new { l_TipoActividad = l_TipoActividad }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosMultiselec(string Id_Autorizacion)
        {
            
            bool flag = true;
            string message = "";
            string varDatoActividad = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDatoActividad = new T_GENM_AUTORIZACION_LN().prd_select_gend_auto_tip_act(Id_Autorizacion);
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

        public JsonResult NewFechaFin(string _fecha_inicio)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string _new_Fecha = "";
            try
            {
                
                DateTime fecha = Convert.ToDateTime(_fecha_inicio);
                fecha = fecha.AddYears(4);
                _new_Fecha = fecha.ToString("dd/MM/yyyy");
            }
            catch (Exception)
            {

                lista.Add("*", "Ingrese una Fecha Correcta");
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    new_fecha = ""
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                new_fecha =  _new_Fecha,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }



    }
}

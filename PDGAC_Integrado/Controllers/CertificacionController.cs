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
    public class CertificacionController : Controller
    {
        [UserSystemAttribute]
        public ActionResult ListaCertificacion(string Id_Persona_juridica = "", string tipo_usuario = "")
        {
            List<T_GENM_CERTIFICACION> l_T_GENM_CERTIFICACION = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(Id_Persona_juridica, tipo_usuario);

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaCertificacion", l_T_GENM_CERTIFICACION);
            }
            else
            {
                return View(l_T_GENM_CERTIFICACION);
            }
        }

        [UserSystemAttribute]
        public ActionResult AnularCertificacion(string Certificacion = "", string id_persona = "")
        {
            T_GENM_CERTIFICACION o_GenmCertificacion = new T_GENM_CERTIFICACION();
            o_GenmCertificacion.XCERTIFICACION = Certificacion;
            o_GenmCertificacion.XPERSONA_JURIDICA = id_persona;


            if (Request.IsAjaxRequest())
            {
                return PartialView("_EliminarCertificacion", o_GenmCertificacion);
            }
            return PartialView("_EliminarCertificacion", o_GenmCertificacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminaCertificacion(string Certificacion)
        {
            T_GENM_CERTIFICACION oCertificacion = new T_GENM_CERTIFICACION();
            oCertificacion.XCERTIFICACION = Certificacion;
            
            oCertificacion.FEC_ACT = DateTime.Now;
            oCertificacion.FEC_REG = DateTime.Now;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                oCertificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oCertificacion.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_CERTIFICACION_LN().prd_elimina_certificacion(oCertificacion);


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
        public ActionResult Certificacion(string Certificacion = "", string Id_Persona_juridica = "", string tipo_usuario = "")
        {
            if (tipo_usuario.Trim().Equals(string.Empty))
                return RedirectToAction("Index", "Login");

            T_GENM_CERTIFICACION o_GenmCertificacion = null;
            string tipo = "CERTIFICACION";
            ViewBag.listaGiro = new T_GENM_GIRO_LN().prd_select_giro();
            ViewBag.listaEstado = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);
            ViewData["XTIPO_USUARIO_"] = tipo_usuario;
            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Certificacion", VariablesWeb.AuthKey);
            tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey);
            string filtro_Nombre = ""; string filtro_Apellidos = ""; int hdPag_otragrilla = 1; int hdRegxPag_otragrilla = 5;

            if (Certificacion.Trim().Equals(string.Empty))
            {
                o_GenmCertificacion = new T_GENM_CERTIFICACION();
                o_GenmCertificacion.XCERTIFICACION = Certificacion;
                o_GenmCertificacion.XPERSONA_JURIDICA = Id_Persona_juridica;
                o_GenmCertificacion.XTIPO_USUARIO = tipo_usuario;
                ViewBag.listaRap = new List<T_GENM_RAP>();
                ViewBag.listaHabilitacion = new List<T_GENM_HABILITACION>();
                ViewBag.listaTipoCertificacion = new List<T_MAE_TIPO_AUTORIZACION>();
            }
            else
            {
                o_GenmCertificacion = new T_GENM_CERTIFICACION();
                o_GenmCertificacion.XCERTIFICACION = Certificacion;
                o_GenmCertificacion = new T_GENM_CERTIFICACION_LN().prd_detalle_certificacion(o_GenmCertificacion);
                ViewBag.listaRap = new T_GENM_RAP_LN().prd_select_rap(o_GenmCertificacion.XGIRO);
                ViewBag.listaHabilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(o_GenmCertificacion.XGIRO);
                o_GenmCertificacion.XTIPO_USUARIO = tipo_usuario;
                o_GenmCertificacion.ListaContactoCertificacion = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_pagina_Contacto(o_GenmCertificacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
                if (o_GenmCertificacion.ListaContactoCertificacion.Count > 0)
                {
                    o_GenmCertificacion.ListaContactoCertificacion[0].CantRegxPag = hdRegxPag_otragrilla;
                    o_GenmCertificacion.ListaContactoCertificacion[0].Pagina = hdPag_otragrilla;
                }
                // o_GenmContacto.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(PersonaNatural);
            }
            


            if (Request.IsAjaxRequest())
            {
                return PartialView("_Certificacion", o_GenmCertificacion);
            }
            return View("_Certificacion", o_GenmCertificacion);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult TipoEstadoCertificacion()
        {
            string tipo = "CERTIFICACION";
            List<T_MAE_ESTADO_AUTO_CERT> l_Estado_Certificacion = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);
            return Json(new { l_Estado_Certificacion = l_Estado_Certificacion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Giro()
        {
            List<T_GENM_GIRO> l_Giro = new T_GENM_GIRO_LN().prd_select_giro();
            return Json(new { l_Giro = l_Giro }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Subclasificacion(String giro)
        {
            List<T_MAE_SUBCLASIFICACION_CERT> l_Subclasificacion = new T_MAE_SUBCLASIFICACION_CERT_LN().prd_select_subclasificacion(giro);
            return Json(new { l_Subclasificacion = l_Subclasificacion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Rap(String giro)
        {
            List<T_GENM_RAP> l_Rap = new T_GENM_RAP_LN().prd_select_rap(giro);
            return Json(new { l_Rap = l_Rap }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Habilitacion(String giro)
        {
            List<T_GENM_HABILITACION> l_Habilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(giro);
            return Json(new { l_Habilitacion = l_Habilitacion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCertificacion(T_GENM_CERTIFICACION oCertificacion, List<T_GEND_RAP_CERTIFICACION> objDataRap, List<T_GEND_HABILIT_CERTIFICACION> objDatahabilitacion)
        {
            oCertificacion.FEC_ACT = DateTime.Now;
            oCertificacion.FEC_REG = DateTime.Now;
            oCertificacion.NRO_CERTIFICADO = DataUtil.NullString(oCertificacion.NRO_CERTIFICADO);
            oCertificacion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oCertificacion.NOMBRE_BASE_PRINCIPAL);
            oCertificacion.DIRECCION_CERTIFICACION = DataUtil.NullString(oCertificacion.DIRECCION_CERTIFICACION);

            var valido = TryUpdateModel<T_GENM_CERTIFICACION>(oCertificacion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> listaRap = new Dictionary<string, object>();
            Dictionary<string, object> listaHabilitacion = new Dictionary<string, object>();

            //if (valido)
            //{
                try
                {

                    if (oCertificacion.XCERTIFICACION.Trim().Equals(string.Empty))
                    {
                        oCertificacion.FEC_REG = Variables.FechaHoy;
                        oCertificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCertificacion.FLG_ESTADO = true;
                        result = new T_GENM_CERTIFICACION_LN().prd_inserta_certificacion(oCertificacion);
                        oCertificacion.XCERTIFICACION  = Convert.ToString(result["Id_Certificacion"]);
                    }
                    else
                    {
                        oCertificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCertificacion.FEC_ACT = Variables.FechaHoy;
                        oCertificacion.FLG_ESTADO = true;
                        result["Id_Certificacion"] = oCertificacion.XCERTIFICACION;
                        result = new T_GENM_CERTIFICACION_LN().prd_actualiza_certificacion(oCertificacion);
                        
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

                    foreach (T_GEND_RAP_CERTIFICACION o_T_Gend_Rap_Certificacion in objDataRap)
                    {
                        o_T_Gend_Rap_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Rap_Certificacion.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Rap_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Rap_Certificacion.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Rap_Certificacion.FLG_ESTADO = true;
                        o_T_Gend_Rap_Certificacion.XCERTIFICACION = oCertificacion.XCERTIFICACION;
                        listaRap = new T_GEND_RAP_CERTIFICACION_LN().prd_inserta_gend_rap_certificacion(o_T_Gend_Rap_Certificacion);
                    }


                    if (!Convert.ToBoolean(listaRap["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    if(objDatahabilitacion != null){
                        foreach (T_GEND_HABILIT_CERTIFICACION o_T_Gend_Habilit_Certificacion in objDatahabilitacion)
                        {
                            o_T_Gend_Habilit_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Habilit_Certificacion.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Habilit_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Habilit_Certificacion.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Habilit_Certificacion.FLG_ESTADO = true;
                            o_T_Gend_Habilit_Certificacion.XCERTIFICACION = oCertificacion.XCERTIFICACION;
                            listaHabilitacion = new T_GEND_HABILIT_CERTIFICACION_LN().prd_inserta_gend_habilit_certificacion(o_T_Gend_Habilit_Certificacion);
                        }

                        if (!Convert.ToBoolean(listaHabilitacion["flag"]))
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
            //}

            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Certificacion", VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oCertificacion.XPERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosRaps(string Id_Certificacion)
        {
            bool flag = true;
            string message = "";
            string varDato = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
            varDato = new T_GENM_CERTIFICACION_LN().prd_select_gend_rap_certificacion(Id_Certificacion);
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
                varDatoRap = varDato
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosHabilitacion(string Id_Certificacion)
        {
            bool flag = true;
            string message = "";
            string varDato = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDato = new T_GENM_CERTIFICACION_LN().prd_select_gend_Habilitacion_certificacion(Id_Certificacion);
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
                varDatoHabilitacion = varDato
            }, JsonRequestBehavior.AllowGet);

        }

    }
}

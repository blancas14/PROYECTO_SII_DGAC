using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class AutorizacionesController : Controller
    {
        //
        // GET: /Autorizaciones/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAutorizacion(string IDPERSONAJURIDICA, string tipo_empresa, string tipo_usuario)
        {
            List<T_GENM_AUTORIZACION> L_GENM_AUTORIZACION = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);

            return Json(new { L_GENM_AUTORIZACION = L_GENM_AUTORIZACION });
        }

        [UserSystemAttribute]
        public ActionResult Autorizacion(string tipo_empresa = "", string tipo_usuario = "", string Id_Persona_juridica = "", string Autorizacion = "")
        {
            if (tipo_usuario.Trim().Equals(string.Empty))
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

            
           
            return PartialView("_Autorizacion", o_GenmAutorizacion);
            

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


    }
}

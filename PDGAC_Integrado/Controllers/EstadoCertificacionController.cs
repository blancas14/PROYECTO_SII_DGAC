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
    public class EstadoCertificacionController : Controller
    {
        //
        // GET: /Trabajador/
        [UserSystem]
        public ActionResult Index()
        {
            var o_TipoAutorizacion = new T_MAE_ESTADO_AUTO_CERT();
            
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetEstadoAutoCert(string DESCRIPCION = "")
        {
            var EstadosAutoCert = new T_MAE_ESTADO_AUTO_CERT_LN().prd_pagina_estado_auto_cert(DESCRIPCION);

            return Json(new { data = EstadosAutoCert }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewEstadoAutoCert()
        {
            return PartialView();
        }

        [UserSystem]
        public ActionResult EditEstadoAutoCert(int ID_ESTADO_AUTO_CERT)
        {
            var o_EstadosAutoCert = new T_MAE_ESTADO_AUTO_CERT_LN().prd_get_estado_auto_cert(ID_ESTADO_AUTO_CERT);

            return PartialView(o_EstadosAutoCert);
        }

        [UserSystem]
        public ActionResult SaveEstadoAutoCert(T_MAE_ESTADO_AUTO_CERT EstadoAutoCert)
        {
            var valido = TryUpdateModel<T_MAE_ESTADO_AUTO_CERT>(EstadoAutoCert);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (EstadoAutoCert.ID_ESTADO_AUTO_CERT.ToString() == Variables.ValorFalso)
                    {
                        EstadoAutoCert.FEC_REG = Variables.FechaHoy;
                        EstadoAutoCert.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_ESTADO_AUTO_CERT_LN().prd_create_estado_auto_cert(EstadoAutoCert);
                    }
                    else
                    {
                        EstadoAutoCert.FEC_ACT = Variables.FechaHoy;
                        EstadoAutoCert.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_ESTADO_AUTO_CERT_LN().prd_update_estado_auto_cert(EstadoAutoCert);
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}

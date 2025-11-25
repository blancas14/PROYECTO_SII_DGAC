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
    public class HabilitacionController : Controller
    {
        //
        // GET: /Trabajador/

        public ActionResult Index()
        {
            var o_Habilitacion = new T_GENM_HABILITACION();
            
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetHabilitaciones(string DESCRIPCION = "")
        {
            var Habilitaciones = new T_GENM_HABILITACION_LN().prd_pagina_habilitacion(DESCRIPCION);

            return Json(new { data = Habilitaciones }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewHabilitacion()
        {
            var o_Habilitacion = new T_GENM_HABILITACION();
            o_Habilitacion.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();

            return PartialView(o_Habilitacion);
        }

        [UserSystem]
        public ActionResult EditHabilitacion(int ID_HABILITACION)
        {
            var o_Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion(ID_HABILITACION);
            o_Habilitacion.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();
            o_Habilitacion.T_GENM_COORDINACION_TECNICAS = new T_GENM_HABILITACION_LN().prd_select_coordinacion_x_giro(o_Habilitacion.ID_GIRO);
            o_Habilitacion.ID_COORDINACION_TECNICAS = new T_GENM_HABILITACION_LN().prd_select_coordinacion_x_habilitacion(ID_HABILITACION);

            return PartialView(o_Habilitacion);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboCoordinacionTecnicas(int ID_GIRO = 0)
        {
            List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new T_GENM_HABILITACION_LN().prd_select_coordinacion_x_giro(ID_GIRO);

            return Json(new { T_GENM_COORDINACION_TECNICAS = Coordinaciones }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SaveHabilitacion(T_GENM_HABILITACION Habilitacion)
        {
            var valido = TryUpdateModel<T_GENM_HABILITACION>(Habilitacion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Habilitacion.ID_HABILITACION.ToString() == Variables.ValorFalso)
                    {
                        Habilitacion.FEC_REG = Variables.FechaHoy;
                        Habilitacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_HABILITACION_LN().prd_create_habilitacion(Habilitacion);
                    }
                    else
                    {
                        Habilitacion.FEC_ACT = Variables.FechaHoy;
                        Habilitacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_HABILITACION_LN().prd_update_habilitacion(Habilitacion);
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

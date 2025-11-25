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
    public class RapController : Controller
    {
        //
        // GET: /Trabajador/
        [UserSystem]
        public ActionResult Index()
        {
            var o_Rap = new T_GENM_RAP();

            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetRaps(string DESCRIPCION = "")
        {
            var Raps = new T_GENM_RAP_LN().prd_pagina_rap(DESCRIPCION);

            return Json(new { data = Raps }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewRap()
        {
            var o_Rap = new T_GENM_RAP();
            o_Rap.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();

            return PartialView(o_Rap);
        }

        [UserSystem]
        public ActionResult EditRap(int ID_RAP)
        {
            var o_Rap = new T_GENM_RAP_LN().prd_get_rap(ID_RAP);
            o_Rap.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();
            o_Rap.ID_GIROS = new T_GENM_RAP_LN().prd_select_giro_x_rap(ID_RAP);

            return PartialView(o_Rap);
        }

        [UserSystem]
        public ActionResult SaveRap(T_GENM_RAP Rap)
        {
            var valido = TryUpdateModel<T_GENM_RAP>(Rap);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Rap.ID_RAP.ToString() == Variables.ValorFalso)
                    {
                        Rap.FEC_REG = Variables.FechaHoy;
                        Rap.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_RAP_LN().prd_create_rap(Rap);
                    }
                    else
                    {
                        Rap.FEC_ACT = Variables.FechaHoy;
                        Rap.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_RAP_LN().prd_update_rap(Rap);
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

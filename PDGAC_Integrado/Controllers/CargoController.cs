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
    public class CargoController : Controller
    {
        //
        // GET: /Cargo/

        public ActionResult Index()
        {
            var o_Cargo = new T_GENM_CARGO();
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetCargos(string DESCRIPCION = "")
        {
            var Cargos = new T_GENM_CARGO_LN().prd_pagina_cargo(DESCRIPCION);
            return Json(new { data = Cargos }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewCargo()
        {
            return PartialView();
        }

        [UserSystem]
        public ActionResult EditCargo(int ID_CARGO)
        {
            var o_Cargo = new T_GENM_CARGO_LN().prdget_cargo(ID_CARGO);
            return PartialView(o_Cargo);
        }

        [UserSystem]
        public ActionResult SaveCargo(T_GENM_CARGO Cargo)
        {
            var valido = TryUpdateModel<T_GENM_CARGO>(Cargo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Cargo.ID_CARGO.ToString() == Variables.ValorFalso)
                    {
                        Cargo.FEC_REG = Variables.FechaHoy;
                        Cargo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CARGO_LN().prd_create_cargo(Cargo);
                    }
                    else
                    {
                        Cargo.FEC_ACT = Variables.FechaHoy;
                        Cargo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CARGO_LN().prd_update_cargo(Cargo);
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

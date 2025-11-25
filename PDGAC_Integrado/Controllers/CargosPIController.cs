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
    [UserSystem]
    public class CargosPIController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ListarCargos(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {
            var lMaeCargoPI = new T_MAE_CARGO_PI_LN().prd_pagina_cargo_pi(new T_MAE_CARGO_PI 
            {
                DESCRIPCION = DESCRIPCION,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lMaeCargoPI.Count == 0 ? 0 : lMaeCargoPI[0].TotalVirtual;

            return Json(new { data = lMaeCargoPI, total = total });
        }

        public ActionResult CargoPI(int ID_CARGO_PI = 0)
        {
            var oMaeCargoPI = new T_MAE_CARGO_PI();

            if (ID_CARGO_PI != 0)
            {
                oMaeCargoPI = new T_MAE_CARGO_PI_LN().prd_obtener_cargo_pi(ID_CARGO_PI);

                if (oMaeCargoPI == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(oMaeCargoPI);
        }

        public ActionResult SaveCargoPI(T_MAE_CARGO_PI oMaeCargoPI)
        {
            var valido = TryUpdateModel<T_MAE_CARGO_PI>(oMaeCargoPI);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oMaeCargoPI.ID_CARGO_PI.ToString() == Variables.ValorFalso)
                    {
                        oMaeCargoPI.FEC_REG = Variables.FechaHoy;
                        oMaeCargoPI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_CARGO_PI_LN().prd_inserta_cargo_pi(oMaeCargoPI);
                    }
                    else
                    {
                        oMaeCargoPI.FEC_ACT = Variables.FechaHoy;
                        oMaeCargoPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_CARGO_PI_LN().prd_modificar_cargo_pi(oMaeCargoPI);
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

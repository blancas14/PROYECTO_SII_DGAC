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
    public class PrioridadesPIController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ListarPrioridades(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {
            var lMaePrioridadPI = new T_MAE_PRIORIDAD_PI_LN().prd_pagina_prioridad_pi(new T_MAE_PRIORIDAD_PI 
            {
                DESCRIPCION = DESCRIPCION,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lMaePrioridadPI.Count == 0 ? 0 : lMaePrioridadPI[0].TotalVirtual;

            return Json(new { data = lMaePrioridadPI, total = total });
        }

        public ActionResult PrioridadPI(int ID_PRIORIDAD_PI = 0)
        {
            var oMaePrioridadPI = new T_MAE_PRIORIDAD_PI();

            if (ID_PRIORIDAD_PI != 0)
            {
                oMaePrioridadPI = new T_MAE_PRIORIDAD_PI_LN().prd_obtener_prioridad_pi(ID_PRIORIDAD_PI);

                if (oMaePrioridadPI == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(oMaePrioridadPI);
        }

        public ActionResult SavePrioridadPI(T_MAE_PRIORIDAD_PI oMaePrioridadPI)
        {
            var valido = TryUpdateModel<T_MAE_PRIORIDAD_PI>(oMaePrioridadPI);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oMaePrioridadPI.ID_PRIORIDAD_PI.ToString() == Variables.ValorFalso)
                    {
                        oMaePrioridadPI.FEC_REG = Variables.FechaHoy;
                        oMaePrioridadPI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_PRIORIDAD_PI_LN().prd_inserta_prioridad_pi(oMaePrioridadPI);
                    }
                    else
                    {
                        oMaePrioridadPI.FEC_ACT = Variables.FechaHoy;
                        oMaePrioridadPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_PRIORIDAD_PI_LN().prd_modificar_prioridad_pi(oMaePrioridadPI);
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

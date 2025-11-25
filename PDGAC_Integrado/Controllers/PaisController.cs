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
    public class PaisController : Controller
    {
        //
        // GET: /Trabajador/

        public ActionResult Index()
        {
            var o_Pais = new T_GENM_PAIS();
            
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetPaises(string DESCRIPCION = "")
        {
            var Paises = new T_GENM_PAIS_LN().prd_pagina_pais(DESCRIPCION);

            return Json(new { data = Paises }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewPais()
        {
            return PartialView();
        }

        [UserSystem]
        public ActionResult EditPais(int ID_PAIS)
        {
            var o_Pais = new T_GENM_PAIS_LN().prd_get_pais(ID_PAIS);

            return PartialView(o_Pais);
        }

        [UserSystem]
        public ActionResult SavePais(T_GENM_PAIS Pais)
        {
            var valido = TryUpdateModel<T_GENM_PAIS>(Pais);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Pais.ID_PAIS.ToString() == Variables.ValorFalso)
                    {
                        Pais.FEC_REG = Variables.FechaHoy;
                        Pais.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PAIS_LN().prd_create_pais(Pais);
                    }
                    else
                    {
                        Pais.FEC_ACT = Variables.FechaHoy;
                        Pais.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PAIS_LN().prd_update_pais(Pais);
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

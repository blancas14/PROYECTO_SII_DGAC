using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class DeclaConformidadPAController : baseController
    {
        //
        // GET: /DeclaConformidadPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GENM_DECLA_CONFORMIDAD_PA> l_GENM_DECLA_CONFORMIDAD_PA = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_pagina_decla_conformidad_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_GENM_DECLA_CONFORMIDAD_PA.Count == 0)
            {
                l_GENM_DECLA_CONFORMIDAD_PA = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_pagina_decla_conformidad_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_GENM_DECLA_CONFORMIDAD_PA.Count > 0)
            {
                l_GENM_DECLA_CONFORMIDAD_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GENM_DECLA_CONFORMIDAD_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaDeclaConformidadPA", l_GENM_DECLA_CONFORMIDAD_PA);
            }
            else
            {
                return View(l_GENM_DECLA_CONFORMIDAD_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult DeclaConformidadPA(string IDDECLACONFORMIDADPA = "")
        {
            T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA = null;

            if (IDDECLACONFORMIDADPA.Trim().Equals(string.Empty))
            {
                o_TGENM_DECLACONFORMIDADPA = new T_GENM_DECLA_CONFORMIDAD_PA();
                o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA = IDDECLACONFORMIDADPA;
            }
            else
            {
                o_TGENM_DECLACONFORMIDADPA = new T_GENM_DECLA_CONFORMIDAD_PA();
                o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA = IDDECLACONFORMIDADPA;
                o_TGENM_DECLACONFORMIDADPA = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_detalle_decla_conformidad_pa(o_TGENM_DECLACONFORMIDADPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarDeclaConformidadPA", o_TGENM_DECLACONFORMIDADPA);
            }

            return View(o_TGENM_DECLACONFORMIDADPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDeclaConformidadPA(T_GENM_DECLA_CONFORMIDAD_PA oDECLACONFORMIDADPA)
        {
            oDECLACONFORMIDADPA.FEC_ACT = DateTime.Now;
            oDECLACONFORMIDADPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_DECLA_CONFORMIDAD_PA>(oDECLACONFORMIDADPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oDECLACONFORMIDADPA.XDECLACONFORMIDADPA.Trim().Equals(string.Empty))
                    {
                        oDECLACONFORMIDADPA.FEC_REG = Variables.FechaHoy;
                        oDECLACONFORMIDADPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_inserta_decla_conformidad_pa(oDECLACONFORMIDADPA);
                    }
                    else
                    {
                        oDECLACONFORMIDADPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oDECLACONFORMIDADPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_actualiza_decla_conformidad_pa(oDECLACONFORMIDADPA);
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

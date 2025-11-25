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
    public class PosicionHelicopteroPAController : baseController
    {
        //
        // GET: /PosicionHelicopteroPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GEND_POSICION_HELICOPTERO_PA> l_GEND_POSICION_HELICOPTERO_PA = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_pagina_posicion_helicoptero_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_GEND_POSICION_HELICOPTERO_PA.Count == 0)
            {
                l_GEND_POSICION_HELICOPTERO_PA = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_pagina_posicion_helicoptero_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_GEND_POSICION_HELICOPTERO_PA.Count > 0)
            {
                l_GEND_POSICION_HELICOPTERO_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GEND_POSICION_HELICOPTERO_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPosicionHelicopteroPA", l_GEND_POSICION_HELICOPTERO_PA);
            }
            else
            {
                return View(l_GEND_POSICION_HELICOPTERO_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult PosicionHelicopteroPA(string IDPOSICIONHELICOPTEROPA = "")
        {
            T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA = null;

            if (IDPOSICIONHELICOPTEROPA.Trim().Equals(string.Empty))
            {
                o_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA();
                o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA = IDPOSICIONHELICOPTEROPA;
            }
            else
            {
                o_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA();
                o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA = IDPOSICIONHELICOPTEROPA;
                o_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_detalle_posicion_helicoptero_pa(o_TGEND_POSICIONHELICOPTEROPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarPosicionHelicopteroPA", o_TGEND_POSICIONHELICOPTEROPA);
            }

            return View(o_TGEND_POSICIONHELICOPTEROPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePosicionHelicopteroPA(T_GEND_POSICION_HELICOPTERO_PA oPOSICIONHELICOPTEROPA)
        {
            oPOSICIONHELICOPTEROPA.FEC_ACT = DateTime.Now;
            oPOSICIONHELICOPTEROPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GEND_POSICION_HELICOPTERO_PA>(oPOSICIONHELICOPTEROPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oPOSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA.Trim().Equals(string.Empty))
                    {
                        oPOSICIONHELICOPTEROPA.FEC_REG = Variables.FechaHoy;
                        oPOSICIONHELICOPTEROPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_inserta_posicion_helicoptero_pa(oPOSICIONHELICOPTEROPA);
                    }
                    else
                    {
                        oPOSICIONHELICOPTEROPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPOSICIONHELICOPTEROPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_actualiza_posicion_helicoptero_pa(oPOSICIONHELICOPTEROPA);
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

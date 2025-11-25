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
    public class TipoHelicopteroPAController : baseController
    {
        //
        // GET: /TipoHelicopteroPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_HELICOPTERO_PA> l_MAE_TIPO_HELICOPTERO_PA = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_pagina_tip_helico_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_HELICOPTERO_PA.Count == 0)
            {
                l_MAE_TIPO_HELICOPTERO_PA = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_pagina_tip_helico_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_HELICOPTERO_PA.Count > 0)
            {
                l_MAE_TIPO_HELICOPTERO_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_HELICOPTERO_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoHelicopteroPA", l_MAE_TIPO_HELICOPTERO_PA);
            }
            else
            {
                return View(l_MAE_TIPO_HELICOPTERO_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoHelicopteroPA(string IDTIPOHELICOPTEROPA = "")
        {
            T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPO_HELICOPTEROPA = null;

            if (IDTIPOHELICOPTEROPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPO_HELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                o_TMAE_TIPO_HELICOPTEROPA.XTIPOHELICOPTEROPA = IDTIPOHELICOPTEROPA;
            }
            else
            {
                o_TMAE_TIPO_HELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                o_TMAE_TIPO_HELICOPTEROPA.XTIPOHELICOPTEROPA = IDTIPOHELICOPTEROPA;
                o_TMAE_TIPO_HELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_detalle_tip_helico_pa(o_TMAE_TIPO_HELICOPTEROPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoHelicopteroPA", o_TMAE_TIPO_HELICOPTEROPA);
            }

            return View(o_TMAE_TIPO_HELICOPTEROPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoHelicopteroPA(T_MAE_TIPO_HELICOPTERO_PA oTIPOHELICOPTEROPA)
        {
            oTIPOHELICOPTEROPA.FEC_ACT = DateTime.Now;
            oTIPOHELICOPTEROPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_HELICOPTERO_PA>(oTIPOHELICOPTEROPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oTIPOHELICOPTEROPA.XTIPOHELICOPTEROPA.Trim().Equals(string.Empty))
                    {
                        oTIPOHELICOPTEROPA.FEC_REG = Variables.FechaHoy;
                        oTIPOHELICOPTEROPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_inserta_tip_helico_pa(oTIPOHELICOPTEROPA);
                    }
                    else
                    {
                        oTIPOHELICOPTEROPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOHELICOPTEROPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_actualiza_tip_helico_pa(oTIPOHELICOPTEROPA);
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

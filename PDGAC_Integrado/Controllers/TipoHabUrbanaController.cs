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
    public class TipoHabUrbanaController : baseController
    {
        //
        // GET: /TipoHabUrbana/
        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_HAB_URBANA> l_MAE_TIPO_HAB_URBANA = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_HAB_URBANA.Count == 0)
            {
                l_MAE_TIPO_HAB_URBANA = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_HAB_URBANA.Count > 0)
            {
                l_MAE_TIPO_HAB_URBANA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_HAB_URBANA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoHabUrbana", l_MAE_TIPO_HAB_URBANA);
            }
            else
            {
                return View(l_MAE_TIPO_HAB_URBANA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoHabUrbana(string IDTIPOHABURBANA = "")
        {
            T_MAE_TIPO_HAB_URBANA o_TMAE_TIPOHABURBANA = null;

            if (IDTIPOHABURBANA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOHABURBANA = new T_MAE_TIPO_HAB_URBANA();
                o_TMAE_TIPOHABURBANA.XTIPOHABURBANA = IDTIPOHABURBANA;
            }
            else
            {
                o_TMAE_TIPOHABURBANA = new T_MAE_TIPO_HAB_URBANA();
                o_TMAE_TIPOHABURBANA.XTIPOHABURBANA = IDTIPOHABURBANA;
                o_TMAE_TIPOHABURBANA = new T_MAE_TIPO_HAB_URBANA_LN().prd_detalle_tipo_hab_urbana(o_TMAE_TIPOHABURBANA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoHabUrbana", o_TMAE_TIPOHABURBANA);
            }

            return View(o_TMAE_TIPOHABURBANA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoHabUrbana(T_MAE_TIPO_HAB_URBANA oTIPOHABURBANA)
        {
            oTIPOHABURBANA.FEC_ACT = DateTime.Now;
            oTIPOHABURBANA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_HAB_URBANA>(oTIPOHABURBANA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    
                    if (oTIPOHABURBANA.XTIPOHABURBANA.Trim().Equals(string.Empty))
                    {
                        oTIPOHABURBANA.FEC_REG = Variables.FechaHoy;
                        oTIPOHABURBANA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_HAB_URBANA_LN().prd_inserta_tipo_hab_urbana(oTIPOHABURBANA);
                    }
                    else
                    {
                        oTIPOHABURBANA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOHABURBANA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_HAB_URBANA_LN().prd_actualiza_tipo_hab_urbana(oTIPOHABURBANA);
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

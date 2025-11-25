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
    public class TipoViaController : baseController
    {
        //
        // GET: /TipoVia/
        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_VIA> l_MAE_TIPO_VIA = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_VIA.Count == 0)
            {
                l_MAE_TIPO_VIA = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_VIA.Count > 0)
            {
                l_MAE_TIPO_VIA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_VIA[0].Pagina = hdPag_otragrilla;
            }

            if(Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoVia", l_MAE_TIPO_VIA);
            }
            else
            {
                return View(l_MAE_TIPO_VIA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoVia(string IDTIPOVIA = "")
        {
            T_MAE_TIPO_VIA o_TMAE_TIPOVIA = null;

            if(IDTIPOVIA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOVIA = new T_MAE_TIPO_VIA();
                o_TMAE_TIPOVIA.XTIPOVIA = IDTIPOVIA;
            }
            else
            {
                o_TMAE_TIPOVIA = new T_MAE_TIPO_VIA();
                o_TMAE_TIPOVIA.XTIPOVIA = IDTIPOVIA;
                o_TMAE_TIPOVIA = new T_MAE_TIPO_VIA_LN().prd_detalle_tipo_via(o_TMAE_TIPOVIA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoVia", o_TMAE_TIPOVIA);
            }

            return View(o_TMAE_TIPOVIA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoVia(T_MAE_TIPO_VIA oTIPOVIA)
        {
            oTIPOVIA.FEC_ACT = DateTime.Now;
            oTIPOVIA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_VIA>(oTIPOVIA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                   
                    if(oTIPOVIA.XTIPOVIA.Trim().Equals(string.Empty))
                    {
                        oTIPOVIA.FEC_REG = Variables.FechaHoy;
                        oTIPOVIA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_VIA_LN().prd_inserta_tipo_via(oTIPOVIA);
                    }
                    else
                    {
                        oTIPOVIA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOVIA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_VIA_LN().prd_actualiza_tipo_via(oTIPOVIA);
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

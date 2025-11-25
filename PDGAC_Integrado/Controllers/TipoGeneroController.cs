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
    public class TipoGeneroController : baseController
    {
        //
        // GET: /TipoGenero/
        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_GENERO> l_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_GENERO.Count == 0)
            {
                l_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_GENERO.Count > 0)
            {
                l_MAE_TIPO_GENERO[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_GENERO[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoGenero", l_MAE_TIPO_GENERO);
            }
            else
            {
                return View(l_MAE_TIPO_GENERO);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoGenero(string IDTIPOGENERO = "")
        {
            T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO = null;

            if (IDTIPOGENERO.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOGENERO = new T_MAE_TIPO_GENERO();
                o_TMAE_TIPOGENERO.XTIPOGENERO = IDTIPOGENERO;
            }
            else
            {
                o_TMAE_TIPOGENERO = new T_MAE_TIPO_GENERO();
                o_TMAE_TIPOGENERO.XTIPOGENERO = IDTIPOGENERO;
                o_TMAE_TIPOGENERO = new T_MAE_TIPO_GENERO_LN().prd_detalle_tipo_genero(o_TMAE_TIPOGENERO);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoGenero", o_TMAE_TIPOGENERO);
            }

            return View(o_TMAE_TIPOGENERO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoGenero(T_MAE_TIPO_GENERO oTIPOGENERO)
        {
            oTIPOGENERO.FEC_ACT = DateTime.Now;
            oTIPOGENERO.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_GENERO>(oTIPOGENERO);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    
                    if (oTIPOGENERO.XTIPOGENERO.Trim().Equals(string.Empty))
                    {
                        oTIPOGENERO.FEC_REG = Variables.FechaHoy;
                        oTIPOGENERO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_GENERO_LN().prd_inserta_tipo_genero(oTIPOGENERO);
                    }
                    else
                    {
                        oTIPOGENERO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOGENERO.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_GENERO_LN().prd_actualiza_tipo_genero(oTIPOGENERO);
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

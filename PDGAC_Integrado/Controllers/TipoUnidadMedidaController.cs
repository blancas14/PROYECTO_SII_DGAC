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
    public class TipoUnidadMedidaController : baseController
    {
        //
        // GET: /TipoUnidadMedida/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_UNIDAD_MEDIDA> l_MAE_TIPO_UNIDAD_MEDIDA = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_pagina_tip_uni_med(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_UNIDAD_MEDIDA.Count == 0)
            {
                l_MAE_TIPO_UNIDAD_MEDIDA = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_pagina_tip_uni_med(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_UNIDAD_MEDIDA.Count > 0)
            {
                l_MAE_TIPO_UNIDAD_MEDIDA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_UNIDAD_MEDIDA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoUnidadMedida", l_MAE_TIPO_UNIDAD_MEDIDA);
            }
            else
            {
                return View(l_MAE_TIPO_UNIDAD_MEDIDA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoUnidadMedida(string IDTIPOUNIDADMEDIDA = "")
        {
            T_MAE_TIPO_UNIDAD_MEDIDA o_TMAE_TIPUNIDADMEDIDA = null;

            if (IDTIPOUNIDADMEDIDA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPUNIDADMEDIDA = new T_MAE_TIPO_UNIDAD_MEDIDA();
                o_TMAE_TIPUNIDADMEDIDA.XTIPOUNIDADMEDIDA = IDTIPOUNIDADMEDIDA;
            }
            else
            {
                o_TMAE_TIPUNIDADMEDIDA = new T_MAE_TIPO_UNIDAD_MEDIDA();
                o_TMAE_TIPUNIDADMEDIDA.XTIPOUNIDADMEDIDA = IDTIPOUNIDADMEDIDA;
                o_TMAE_TIPUNIDADMEDIDA = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_detalle_tip_uni_med(o_TMAE_TIPUNIDADMEDIDA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoUnidadMedida", o_TMAE_TIPUNIDADMEDIDA);
            }

            return View(o_TMAE_TIPUNIDADMEDIDA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoUnidadMedida(T_MAE_TIPO_UNIDAD_MEDIDA oTIPOUNIDADMEDIDA)
        {
            oTIPOUNIDADMEDIDA.FEC_ACT = DateTime.Now;
            oTIPOUNIDADMEDIDA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_UNIDAD_MEDIDA>(oTIPOUNIDADMEDIDA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oTIPOUNIDADMEDIDA.XTIPOUNIDADMEDIDA.Trim().Equals(string.Empty))
                    {
                        oTIPOUNIDADMEDIDA.FEC_REG = Variables.FechaHoy;
                        oTIPOUNIDADMEDIDA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_inserta_tip_uni_med(oTIPOUNIDADMEDIDA);
                    }
                    else
                    {
                        oTIPOUNIDADMEDIDA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOUNIDADMEDIDA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_actualiza_tip_uni_med(oTIPOUNIDADMEDIDA);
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

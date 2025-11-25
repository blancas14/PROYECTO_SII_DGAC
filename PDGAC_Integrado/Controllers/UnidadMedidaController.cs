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
    public class UnidadMedidaController : baseController
    {
        //
        // GET: /UnidadMedida/

        [UserSystemAttribute]
        public ActionResult Index(string filtro_Descripcion = "", string filtro_Tipo_Unidad_Medida = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_UNIDAD_MEDIDA> l_MAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA_LN().prd_pagina_unidad_medida(filtro_Descripcion, filtro_Tipo_Unidad_Medida, hdPag_otragrilla, hdRegxPag_otragrilla);

            ComboTipoUnidadMedida();

            if (l_MAE_UNIDADMEDIDA.Count == 0)
            {
                l_MAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA_LN().prd_pagina_unidad_medida(filtro_Descripcion, filtro_Tipo_Unidad_Medida, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_UNIDADMEDIDA.Count > 0)
            {
                l_MAE_UNIDADMEDIDA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_UNIDADMEDIDA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaUnidadMedida", l_MAE_UNIDADMEDIDA);
            }
            else
            {
                return View(l_MAE_UNIDADMEDIDA);
            }
        }

        [UserSystemAttribute]
        public ActionResult UnidadMedida(string IDUNIDADMEDIDA = "")
        {
            T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA = null;

            ComboTipoUnidadMedida();

            if (IDUNIDADMEDIDA.Trim().Equals(string.Empty))
            {
                o_TMAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA();
                o_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA = IDUNIDADMEDIDA;
            }
            else
            {
                o_TMAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA();
                o_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA = IDUNIDADMEDIDA;
                o_TMAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA_LN().prd_detalle_unidad_medida(o_TMAE_UNIDADMEDIDA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarUnidadMedida", o_TMAE_UNIDADMEDIDA);
            }

            return View(o_TMAE_UNIDADMEDIDA);
        }

        private void ComboTipoUnidadMedida()
        {
            List<T_MAE_TIPO_UNIDAD_MEDIDA> tipounidadmedida = new T_MAE_TIPO_UNIDAD_MEDIDA_LN().prd_select_tip_uni_med();
            ViewBag.Listatipounidadmedida = tipounidadmedida;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUnidadMedida(T_MAE_UNIDAD_MEDIDA oUNIDADMEDIDA)
        {
            oUNIDADMEDIDA.FEC_ACT = DateTime.Now;
            oUNIDADMEDIDA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_UNIDAD_MEDIDA>(oUNIDADMEDIDA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oUNIDADMEDIDA.XUNIDAD_MEDIDA.Trim().Equals(string.Empty))
                    {
                        oUNIDADMEDIDA.FEC_REG = Variables.FechaHoy;
                        oUNIDADMEDIDA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_UNIDAD_MEDIDA_LN().prd_inserta_unidad_medida(oUNIDADMEDIDA);
                    }
                    else
                    {
                        oUNIDADMEDIDA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oUNIDADMEDIDA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_UNIDAD_MEDIDA_LN().prd_actualiza_unidad_medida(oUNIDADMEDIDA);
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

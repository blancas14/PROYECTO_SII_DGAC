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
    public class TipoModeloPAController : baseController
    {
        //
        // GET: /TipoModeloPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_MODELO_PA> l_MAE_TIPO_MODELO_PA = new T_MAE_TIPO_MODELO_PA_LN().prd_pagina_tipo_modelo_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_MODELO_PA.Count == 0)
            {
                l_MAE_TIPO_MODELO_PA = new T_MAE_TIPO_MODELO_PA_LN().prd_pagina_tipo_modelo_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_MODELO_PA.Count > 0)
            {
                l_MAE_TIPO_MODELO_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_MODELO_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoModeloPA", l_MAE_TIPO_MODELO_PA);
            }
            else
            {
                return View(l_MAE_TIPO_MODELO_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoModeloPA(string IDTIPOMODELOPA = "")
        {
            T_MAE_TIPO_MODELO_PA o_TMAE_TIPOMODELOPA = null;

            if (IDTIPOMODELOPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA();
                o_TMAE_TIPOMODELOPA.XTIPOMODELOPA = IDTIPOMODELOPA;
            }
            else
            {
                o_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA();
                o_TMAE_TIPOMODELOPA.XTIPOMODELOPA = IDTIPOMODELOPA;
                o_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA_LN().prd_detalle_tipo_modelo_pa(o_TMAE_TIPOMODELOPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoModeloPA", o_TMAE_TIPOMODELOPA);
            }

            return View(o_TMAE_TIPOMODELOPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoModeloPA(T_MAE_TIPO_MODELO_PA oTIPOMODELOPA)
        {
            oTIPOMODELOPA.FEC_ACT = DateTime.Now;
            oTIPOMODELOPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_MODELO_PA>(oTIPOMODELOPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oTIPOMODELOPA.XTIPOMODELOPA.Trim().Equals(string.Empty))
                    {
                        oTIPOMODELOPA.FEC_REG = Variables.FechaHoy;
                        oTIPOMODELOPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_MODELO_PA_LN().prd_inserta_tipo_modelo_pa(oTIPOMODELOPA);
                    }
                    else
                    {
                        oTIPOMODELOPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOMODELOPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_MODELO_PA_LN().prd_actualiza_tipo_modelo_pa(oTIPOMODELOPA);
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

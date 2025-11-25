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
    public class SituacionBandejaController : baseController
    {
        //
        // GET: /SituacionBandeja/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_SITUACION_BANDEJA> l_MAE_SITUACION_BANDEJA = new T_MAE_SITUACION_BANDEJA_LN().prd_pagina_situacion_bandeja(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_SITUACION_BANDEJA.Count == 0)
            {
                l_MAE_SITUACION_BANDEJA = new T_MAE_SITUACION_BANDEJA_LN().prd_pagina_situacion_bandeja(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_SITUACION_BANDEJA.Count > 0)
            {
                l_MAE_SITUACION_BANDEJA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_SITUACION_BANDEJA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaSituacionBandeja", l_MAE_SITUACION_BANDEJA);
            }
            else
            {
                return View(l_MAE_SITUACION_BANDEJA);
            }
        }

        [UserSystemAttribute]
        public ActionResult SituacionBandeja(string IDSITUACIONBANDEJA = "")
        {
            T_MAE_SITUACION_BANDEJA o_TMAE_SITUACIONBANDEJA = null;

            if (IDSITUACIONBANDEJA.Trim().Equals(string.Empty))
            {
                o_TMAE_SITUACIONBANDEJA = new T_MAE_SITUACION_BANDEJA();
                o_TMAE_SITUACIONBANDEJA.XSITUACIONBANDEJA = IDSITUACIONBANDEJA;
            }
            else
            {
                o_TMAE_SITUACIONBANDEJA = new T_MAE_SITUACION_BANDEJA();
                o_TMAE_SITUACIONBANDEJA.XSITUACIONBANDEJA = IDSITUACIONBANDEJA;
                o_TMAE_SITUACIONBANDEJA = new T_MAE_SITUACION_BANDEJA_LN().prd_detalle_situacion_bandeja(o_TMAE_SITUACIONBANDEJA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarSituacionBandeja", o_TMAE_SITUACIONBANDEJA);
            }

            return View(o_TMAE_SITUACIONBANDEJA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveSituacionBandeja(T_MAE_SITUACION_BANDEJA oSITUACIONBANDEJA)
        {
            oSITUACIONBANDEJA.FEC_ACT = DateTime.Now;
            oSITUACIONBANDEJA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_SITUACION_BANDEJA>(oSITUACIONBANDEJA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oSITUACIONBANDEJA.XSITUACIONBANDEJA.Trim().Equals(string.Empty))
                    {
                        oSITUACIONBANDEJA.FEC_REG = Variables.FechaHoy;
                        oSITUACIONBANDEJA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_SITUACION_BANDEJA_LN().prd_inserta_situacion_bandeja(oSITUACIONBANDEJA);
                    }
                    else
                    {
                        oSITUACIONBANDEJA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oSITUACIONBANDEJA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_SITUACION_BANDEJA_LN().prd_actualiza_situacion_bandeja(oSITUACIONBANDEJA);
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

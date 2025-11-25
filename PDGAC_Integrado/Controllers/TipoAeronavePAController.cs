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
    public class TipoAeronavePAController : baseController
    {
        //
        // GET: /TipoAeronavePA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_AERONAVE_PA.Count == 0)
            {
                l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_AERONAVE_PA.Count > 0)
            {
                l_MAE_TIPO_AERONAVE_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_AERONAVE_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoAeronavePA", l_MAE_TIPO_AERONAVE_PA);
            }
            else
            {
                return View(l_MAE_TIPO_AERONAVE_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoAeronavePA(string IDTIPOAERONAVEPA = "")
        {
            T_MAE_TIPO_AERONAVE_PA o_TMAE_TIPOAERONAVEPA = null;

            if (IDTIPOAERONAVEPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOAERONAVEPA = new T_MAE_TIPO_AERONAVE_PA();
                o_TMAE_TIPOAERONAVEPA.XTIPOAERONAVEPA = IDTIPOAERONAVEPA;
            }
            else
            {
                o_TMAE_TIPOAERONAVEPA = new T_MAE_TIPO_AERONAVE_PA();
                o_TMAE_TIPOAERONAVEPA.XTIPOAERONAVEPA = IDTIPOAERONAVEPA;
                o_TMAE_TIPOAERONAVEPA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_detalle_tipo_aeronave_pa(o_TMAE_TIPOAERONAVEPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoAeronavePA", o_TMAE_TIPOAERONAVEPA);
            }

            return View(o_TMAE_TIPOAERONAVEPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoAeronavePA(T_MAE_TIPO_AERONAVE_PA oTIPOAERONAVEPA)
        {
            oTIPOAERONAVEPA.FEC_ACT = DateTime.Now;
            oTIPOAERONAVEPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_AERONAVE_PA>(oTIPOAERONAVEPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oTIPOAERONAVEPA.XTIPOAERONAVEPA.Trim().Equals(string.Empty))
                    {
                        oTIPOAERONAVEPA.FEC_REG = Variables.FechaHoy;
                        oTIPOAERONAVEPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_AERONAVE_PA_LN().prd_inserta_tipo_aeronave_pa(oTIPOAERONAVEPA);
                    }
                    else
                    {
                        oTIPOAERONAVEPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOAERONAVEPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_AERONAVE_PA_LN().prd_actualiza_tipo_aeronave_pa(oTIPOAERONAVEPA);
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

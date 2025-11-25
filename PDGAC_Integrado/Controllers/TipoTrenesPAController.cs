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
    public class TipoTrenesPAController : baseController
    {
        //
        // GET: /TipoTrenesPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_TRENES_PA> l_MAE_TIPO_TREN_PA = new T_MAE_TIPO_TRENES_PA_LN().prd_pagina_tipo_tren_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_TREN_PA.Count == 0)
            {
                l_MAE_TIPO_TREN_PA = new T_MAE_TIPO_TRENES_PA_LN().prd_pagina_tipo_tren_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_TREN_PA.Count > 0)
            {
                l_MAE_TIPO_TREN_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_TREN_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoTrenPA", l_MAE_TIPO_TREN_PA);
            }
            else
            {
                return View(l_MAE_TIPO_TREN_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoTrenPA(string IDTIPOTRENPA = "")
        {
            T_MAE_TIPO_TRENES_PA o_TMAE_TIPO_TRENPA = null;

            if (IDTIPOTRENPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPO_TRENPA = new T_MAE_TIPO_TRENES_PA();
                o_TMAE_TIPO_TRENPA.XTIPO_TRENES_PA = IDTIPOTRENPA;
            }
            else
            {
                o_TMAE_TIPO_TRENPA = new T_MAE_TIPO_TRENES_PA();
                o_TMAE_TIPO_TRENPA.XTIPO_TRENES_PA = IDTIPOTRENPA;
                o_TMAE_TIPO_TRENPA = new T_MAE_TIPO_TRENES_PA_LN().prd_detalle_tipo_tren_pa(o_TMAE_TIPO_TRENPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoTrenPA", o_TMAE_TIPO_TRENPA);
            }

            return View(o_TMAE_TIPO_TRENPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoTrenPA(T_MAE_TIPO_TRENES_PA oTIPOTRENPA)
        {
            oTIPOTRENPA.FEC_ACT = DateTime.Now;
            oTIPOTRENPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_TRENES_PA>(oTIPOTRENPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oTIPOTRENPA.XTIPO_TRENES_PA.Trim().Equals(string.Empty))
                    {
                        oTIPOTRENPA.FEC_REG = Variables.FechaHoy;
                        oTIPOTRENPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_TRENES_PA_LN().prd_inserta_tipo_tren_pa(oTIPOTRENPA);
                    }
                    else
                    {
                        oTIPOTRENPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOTRENPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_TRENES_PA_LN().prd_actualiza_tipo_tren_pa(oTIPOTRENPA);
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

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
    public class LugarInspeccionPAController : baseController
    {
        //
        // GET: /LugarInspeccionPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_LUGAR_INSPECCION_PA> l_MAE_LUGAR_INSPECCION_PA = new T_MAE_LUGAR_INSPECCION_PA_LN().prd_pagina_lugar_inspeccion_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_LUGAR_INSPECCION_PA.Count == 0)
            {
                l_MAE_LUGAR_INSPECCION_PA = new T_MAE_LUGAR_INSPECCION_PA_LN().prd_pagina_lugar_inspeccion_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_LUGAR_INSPECCION_PA.Count > 0)
            {
                l_MAE_LUGAR_INSPECCION_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_LUGAR_INSPECCION_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaLugarInspeccionPA", l_MAE_LUGAR_INSPECCION_PA);
            }
            else
            {
                return View(l_MAE_LUGAR_INSPECCION_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult LugarInspeccionPA(string IDLUGARINSPECCIONPA = "")
        {
            T_MAE_LUGAR_INSPECCION_PA o_TMAE_LUGARINSPECCIONPA = null;

            if (IDLUGARINSPECCIONPA.Trim().Equals(string.Empty))
            {
                o_TMAE_LUGARINSPECCIONPA = new T_MAE_LUGAR_INSPECCION_PA();
                o_TMAE_LUGARINSPECCIONPA.XLUGARINSPECCIONPA = IDLUGARINSPECCIONPA;
            }
            else
            {
                o_TMAE_LUGARINSPECCIONPA = new T_MAE_LUGAR_INSPECCION_PA();
                o_TMAE_LUGARINSPECCIONPA.XLUGARINSPECCIONPA = IDLUGARINSPECCIONPA;
                o_TMAE_LUGARINSPECCIONPA = new T_MAE_LUGAR_INSPECCION_PA_LN().prd_detalle_lugar_inspeccion_pa(o_TMAE_LUGARINSPECCIONPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarLugarInspeccionPA", o_TMAE_LUGARINSPECCIONPA);
            }

            return View(o_TMAE_LUGARINSPECCIONPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLugarInspeccionPA(T_MAE_LUGAR_INSPECCION_PA oLUGARINSPECCIONPA)
        {
            oLUGARINSPECCIONPA.FEC_ACT = DateTime.Now;
            oLUGARINSPECCIONPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_LUGAR_INSPECCION_PA>(oLUGARINSPECCIONPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oLUGARINSPECCIONPA.XLUGARINSPECCIONPA.Trim().Equals(string.Empty))
                    {
                        oLUGARINSPECCIONPA.FEC_REG = Variables.FechaHoy;
                        oLUGARINSPECCIONPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_LUGAR_INSPECCION_PA_LN().prd_inserta_lugar_inspeccion_pa(oLUGARINSPECCIONPA);
                    }
                    else
                    {
                        oLUGARINSPECCIONPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oLUGARINSPECCIONPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_LUGAR_INSPECCION_PA_LN().prd_actualiza_lugar_inspeccion_pa(oLUGARINSPECCIONPA);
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

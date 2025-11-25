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
    public class UtilAeronaveRapPAController : baseController
    {
        //
        // GET: /UtilAeronaveRapPA/

        [UserSystemAttribute]
        public ActionResult Index(string Filtro_Tipo_Rap = "", string filtro_Rap = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GEND_UTIL_AERONAVE_RAP_PA> l_GEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_pagina_util_aer_rap_pa(Filtro_Tipo_Rap, filtro_Rap, hdPag_otragrilla, hdRegxPag_otragrilla);

            ComboRapPA();

            if (l_GEND_UTILAERRAP.Count == 0)
            {
                l_GEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_pagina_util_aer_rap_pa(Filtro_Tipo_Rap, filtro_Rap, 1, hdRegxPag_otragrilla);
            }

            if (l_GEND_UTILAERRAP.Count > 0)
            {
                l_GEND_UTILAERRAP[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GEND_UTILAERRAP[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaUtilAeronaveRapPA", l_GEND_UTILAERRAP);
            }
            else
            {
                return View(l_GEND_UTILAERRAP);
            }
        }

        private void ComboRapPA()
        {
            List<T_GENM_RAP> tiporappa = new T_GENM_RAP_LN().prd_select_all_rap_pa();
            ViewBag.Listarap = tiporappa;
            ViewBag.ListaTipoPA = new T_MAE_TIPO_PARQUE_AEREO_LN().prd_select_tipo_pa();
        }

        [UserSystemAttribute]
        public ActionResult UtilAeronaveRapPA(string IDUTILAERONAVERAP = "")
        {
            T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP = null;

            //List<T_GENM_DIRECCION_MTC> direccionmtc = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();
            //ViewBag.Listadireccionmtc = direccionmtc; 
            ComboRapPA();

            if (IDUTILAERONAVERAP.Trim().Equals(string.Empty))
            {
                o_TGEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA();
                o_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA = IDUTILAERONAVERAP;
            }
            else
            {
                o_TGEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA();
                o_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA = IDUTILAERONAVERAP;
                o_TGEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_detalle_util_aer_rap_pa(o_TGEND_UTILAERRAP);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarUtilAeronaveRapPA", o_TGEND_UTILAERRAP);
            }

            return View(o_TGEND_UTILAERRAP);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUtilAeronaveRap(T_GEND_UTIL_AERONAVE_RAP_PA oUITLAERONAVERAPPA)
        {
            oUITLAERONAVERAPPA.FEC_ACT = DateTime.Now;
            oUITLAERONAVERAPPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GEND_UTIL_AERONAVE_RAP_PA>(oUITLAERONAVERAPPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oUITLAERONAVERAPPA.XUTIL_AERONAVE_RAP_PA.Trim().Equals(string.Empty))
                    {
                        oUITLAERONAVERAPPA.FEC_REG = Variables.FechaHoy;
                        oUITLAERONAVERAPPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_inserta_util_aer_rap_pa(oUITLAERONAVERAPPA);
                    }
                    else
                    {
                        oUITLAERONAVERAPPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oUITLAERONAVERAPPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_actualiza_util_aer_rap_pa(oUITLAERONAVERAPPA);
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

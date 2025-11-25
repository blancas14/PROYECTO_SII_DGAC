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
    public class TipoLeyendaPAController : baseController
    {
        //
        // GET: /TipoLeyendaPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_LEYENDA_PA> l_MAE_TIPO_LEYENDA_PA = new T_MAE_TIPO_LEYENDA_PA_LN().prd_pagina_tipo_leyenda_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_LEYENDA_PA.Count == 0)
            {
                l_MAE_TIPO_LEYENDA_PA = new T_MAE_TIPO_LEYENDA_PA_LN().prd_pagina_tipo_leyenda_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_LEYENDA_PA.Count > 0)
            {
                l_MAE_TIPO_LEYENDA_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_LEYENDA_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoLeyendaPA", l_MAE_TIPO_LEYENDA_PA);
            }
            else
            {
                return View(l_MAE_TIPO_LEYENDA_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult TipoLeyendaPA(string IDTIPOLEYENDAPA = "")
        {
            T_MAE_TIPO_LEYENDA_PA o_TMAE_TIPOLEYENDAPA = null;

            if (IDTIPOLEYENDAPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOLEYENDAPA = new T_MAE_TIPO_LEYENDA_PA();
                o_TMAE_TIPOLEYENDAPA.XTIPOLEYENDAPA = IDTIPOLEYENDAPA;
            }
            else
            {
                o_TMAE_TIPOLEYENDAPA = new T_MAE_TIPO_LEYENDA_PA();
                o_TMAE_TIPOLEYENDAPA.XTIPOLEYENDAPA = IDTIPOLEYENDAPA;
                o_TMAE_TIPOLEYENDAPA = new T_MAE_TIPO_LEYENDA_PA_LN().prd_detalle_tipo_leyenda_pa(o_TMAE_TIPOLEYENDAPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoLeyendaPA", o_TMAE_TIPOLEYENDAPA);
            }

            return View(o_TMAE_TIPOLEYENDAPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoLeyendaPA(T_MAE_TIPO_LEYENDA_PA oTIPOLEYENDAPA)
        {
            oTIPOLEYENDAPA.FEC_ACT = DateTime.Now;
            oTIPOLEYENDAPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_LEYENDA_PA>(oTIPOLEYENDAPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oTIPOLEYENDAPA.XTIPOLEYENDAPA.Trim().Equals(string.Empty))
                    {
                        oTIPOLEYENDAPA.FEC_REG = Variables.FechaHoy;
                        oTIPOLEYENDAPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_LEYENDA_PA_LN().prd_inserta_tipo_leyenda_pa(oTIPOLEYENDAPA);
                    }
                    else
                    {
                        oTIPOLEYENDAPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOLEYENDAPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_LEYENDA_PA_LN().prd_actualiza_tipo_leyenda_pa(oTIPOLEYENDAPA);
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

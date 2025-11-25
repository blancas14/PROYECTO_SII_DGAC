using Entidades;
using Entidades.Base;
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
    public class TipoServicioPAController : baseController
    {
        //
        // GET: /TipoServicioPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {

            T_MAE_TIPO_SERVICIO_PA o_T_MAE_TIPO_SERVICIO_PA = new T_MAE_TIPO_SERVICIO_PA();
            
            
                return View(o_T_MAE_TIPO_SERVICIO_PA);
            
        }

        [UserSystemAttribute]
        public ActionResult TipoServicioPA(string IDTIPOSERVICIOPA = "")
        {
            T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA = null;

            if (IDTIPOSERVICIOPA.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA();
                o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA = IDTIPOSERVICIOPA;
            }
            else
            {
                o_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA();
                o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA = IDTIPOSERVICIOPA;
                o_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA_LN().prd_detalle_tipo_servicio_pa(o_TMAE_TIPOSERVICIOPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoServicioPA", o_TMAE_TIPOSERVICIOPA);
            }

            return View(o_TMAE_TIPOSERVICIOPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoServicioPA(T_MAE_TIPO_SERVICIO_PA oTIPOSERVICIOPA)
        {
            oTIPOSERVICIOPA.FEC_ACT = DateTime.Now;
            oTIPOSERVICIOPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_SERVICIO_PA>(oTIPOSERVICIOPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oTIPOSERVICIOPA.XTIPOSERVICIOPA.Trim().Equals(string.Empty))
                    {
                        oTIPOSERVICIOPA.FEC_REG = Variables.FechaHoy;
                        oTIPOSERVICIOPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_SERVICIO_PA_LN().prd_inserta_tipo_servicio_pa(oTIPOSERVICIOPA);
                    }
                    else
                    {
                        oTIPOSERVICIOPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOSERVICIOPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_SERVICIO_PA_LN().prd_actualiza_tipo_servicio_pa(oTIPOSERVICIOPA);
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


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoServicioPA(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_SERVICIO_PA> l__MAE_TIPO_SERVICIO_PA = new T_MAE_TIPO_SERVICIO_PA_LN().prd_pagina_tipo_servicio_pa(objDescripcion, page, pageSize);

            pageSize = l__MAE_TIPO_SERVICIO_PA.Count == 0 ? 0 : l__MAE_TIPO_SERVICIO_PA[0].TotalVirtual;

            return Json(new { l__MAE_TIPO_SERVICIO_PA = l__MAE_TIPO_SERVICIO_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarTipoServicioPAA(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_MAE_TIPO_SERVICIO_PA_LN().prd_BuscaTipoServicio(Filtro);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

    }
}

using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class TipoPruebaPSController : baseController
    {
        //
        // GET: /TipoPruebaPS/

        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();

            return View(o_Tipo_Prueba);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetTipos(string DESCRIPCION = "", int page = 0, int pageSize = 10 )
        {

            List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_Lista_Dimension = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_pagina_tipo_prueba_ps(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Dimension.Count == 0 ? 0 : l_Lista_Dimension[0].TotalVirtual;

            return Json(new { l_Lista_Tipo_Prueba = l_Lista_Dimension, pageSize = pageSize }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult TipoPruebaSeguridad(string Index = "")
        {
            T_MAE_TIPO_PRUEBA_SEGURIDAD o_TipoPruebaSeguridad = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TipoPruebaSeguridad = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                o_TipoPruebaSeguridad.XID_TIPO_PRUEBA_SEGURIDAD = Index;
                o_TipoPruebaSeguridad.l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_select_giro(); 
                o_TipoPruebaSeguridad.FLG_ESTADO = true;
            }
            else
            {
                o_TipoPruebaSeguridad = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                o_TipoPruebaSeguridad.XID_TIPO_PRUEBA_SEGURIDAD = Index;
                o_TipoPruebaSeguridad = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_detalle_tipo_prueba(o_TipoPruebaSeguridad);
            }

            return PartialView(o_TipoPruebaSeguridad);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoPruebaSeguridad(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objTipoPrueba.FEC_REG = DateTime.Now;
                objTipoPrueba.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoPrueba.XID_TIPO_PRUEBA_SEGURIDAD).Trim().Equals(string.Empty))
                {
                    objTipoPrueba.FEC_REG = Variables.FechaHoy;
                    objTipoPrueba.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_inserta_tipo_prueba_ps(objTipoPrueba);
                }
                else
                {
                    objTipoPrueba.FEC_ACT = Variables.FechaHoy;
                    objTipoPrueba.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_PRUEBA_SEGURIDAD_LN().prd_update_tipo_prueba_ps(objTipoPrueba);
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

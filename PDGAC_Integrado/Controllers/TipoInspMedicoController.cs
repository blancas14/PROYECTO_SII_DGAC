using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TipoInspMedicoController : baseController
    {
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_INSPECCION_MEDICO o_Tipo = new T_MAE_TIPO_INSPECCION_MEDICO();

            return View(o_Tipo);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetTipos(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {

            List<T_MAE_TIPO_INSPECCION_MEDICO> l_Lista_Dimension = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_pagina_tipo_insp_med(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Dimension.Count == 0 ? 0 : l_Lista_Dimension[0].TotalVirtual;

            return Json(new { l_Lista_Tipo_Med = l_Lista_Dimension, pageSize = pageSize }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult TipoInspMedico(string Index = "")
        {
            T_MAE_TIPO_INSPECCION_MEDICO o_TipoInspMedico = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TipoInspMedico = new T_MAE_TIPO_INSPECCION_MEDICO();
                o_TipoInspMedico.XID_TIPO_INSPECCION_MEDICO = Index;
                o_TipoInspMedico.l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_select_giro();
                o_TipoInspMedico.FLG_ESTADO = true;
            }
            else
            {
                o_TipoInspMedico = new T_MAE_TIPO_INSPECCION_MEDICO();
                o_TipoInspMedico.XID_TIPO_INSPECCION_MEDICO = Index;
                o_TipoInspMedico = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_detalle_tipo_insp_med(o_TipoInspMedico);
            }

            return PartialView(o_TipoInspMedico);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoInspMedico(T_MAE_TIPO_INSPECCION_MEDICO objTipoInspMedico)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objTipoInspMedico.FEC_REG = DateTime.Now;
                objTipoInspMedico.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoInspMedico.XID_TIPO_INSPECCION_MEDICO).Trim().Equals(string.Empty))
                {
                    objTipoInspMedico.FEC_REG = Variables.FechaHoy;
                    objTipoInspMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_inserta_tipo_insp_med(objTipoInspMedico);
                }
                else
                {
                    objTipoInspMedico.FEC_ACT = Variables.FechaHoy;
                    objTipoInspMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_update_tipo_insp_med(objTipoInspMedico);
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

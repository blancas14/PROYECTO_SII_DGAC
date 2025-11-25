using Entidades;
using Entidades.Helpers;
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
    public class TipoActividadDSCoordTecnicaController : baseController
    {
        //
        // GET: /TipoActividadDSCoordTecnica/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_TIP_ACTI_DS_COORD_TEC o_T_GEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC();

            LlenarCombos();

            return View(o_T_GEND_TIP_ACTI_DS_COORD_TEC);
        }

        private void LlenarCombos()
        {
            ViewBag.ListaCoordinacionTecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();
            ViewBag.ListaTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS_LN().prd_select_tipo_actividad_ds();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoActividadDSCoordTecnica( string objCoordinacionTecnica, string objTipoActividadDS, int page = 0, int pageSize = 10)
        {
            List<T_GEND_TIP_ACTI_DS_COORD_TEC> l_GEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC_LN().prd_sel_pag_tip_act_ds_cor_tec( objCoordinacionTecnica, objTipoActividadDS, page, pageSize);

            pageSize = l_GEND_TIP_ACTI_DS_COORD_TEC.Count == 0 ? 0 : l_GEND_TIP_ACTI_DS_COORD_TEC[0].TotalVirtual;

            return Json(new { l_GEND_TIP_ACTI_DS_COORD_TEC = l_GEND_TIP_ACTI_DS_COORD_TEC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoActividadDSCoordTecnica(string Index = "")
        {
            T_GEND_TIP_ACTI_DS_COORD_TEC o_GEND_TIP_ACTI_DS_COORD_TEC = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC();
                o_GEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC = Index;
                o_GEND_TIP_ACTI_DS_COORD_TEC.l_T_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();
                o_GEND_TIP_ACTI_DS_COORD_TEC.l_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS_LN().prd_select_tipo_actividad_ds();
            }
            else
            {
                o_GEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC();
                o_GEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC = Index;
                o_GEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC_LN().prd_det_tip_act_ds_cor_tec(o_GEND_TIP_ACTI_DS_COORD_TEC);
                o_GEND_TIP_ACTI_DS_COORD_TEC.l_T_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();
                o_GEND_TIP_ACTI_DS_COORD_TEC.l_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS_LN().prd_select_tipo_actividad_ds();
            }

            return PartialView("_TipoActividadDSCoordTecnica", o_GEND_TIP_ACTI_DS_COORD_TEC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroTipoActividadDSCoordTecnica(T_GEND_TIP_ACTI_DS_COORD_TEC objTipoActividadDSCoordTecnica)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoActividadDSCoordTecnica.FEC_REG = DateTime.Now;
                objTipoActividadDSCoordTecnica.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoActividadDSCoordTecnica.XTIP_ACTI_DS_COORD_TEC).Trim().Equals(string.Empty))
                {
                    objTipoActividadDSCoordTecnica.FEC_REG = Variables.FechaHoy;
                    objTipoActividadDSCoordTecnica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_TIP_ACTI_DS_COORD_TEC_LN().prd_inserta_tip_act_ds_cor_tec(objTipoActividadDSCoordTecnica);
                }
                else
                {
                    objTipoActividadDSCoordTecnica.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoActividadDSCoordTecnica.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_TIP_ACTI_DS_COORD_TEC_LN().prd_act_tip_act_ds_cor_tec(objTipoActividadDSCoordTecnica);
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

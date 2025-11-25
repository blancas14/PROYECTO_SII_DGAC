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
    public class EstadoDiscrepanciaDSController : baseController
    {
        //
        // GET: /EstadoDiscrepanciaDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();

            return View(o_T_MAE_ESTADO_DISCREPANCIA_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarEstadoDiscrepanciaDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_DISCREPANCIA_DS> l_T_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_pag_est_discre_ds(objDescripcion, page, pageSize);
            pageSize = l_T_MAE_ESTADO_DISCREPANCIA_DS.Count == 0 ? 0 : l_T_MAE_ESTADO_DISCREPANCIA_DS[0].TotalVirtual;

            return Json(new { l_T_MAE_ESTADO_DISCREPANCIA_DS = l_T_MAE_ESTADO_DISCREPANCIA_DS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult EstadoDiscrepanciaDS(string Index = "")
        {
            T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();

            o_T_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS = Index;
            o_T_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_select_est_discre_ds(o_T_MAE_ESTADO_DISCREPANCIA_DS);

            if (Request.IsAjaxRequest())
            {
                return PartialView("EstadoDiscrepanciaDS", o_T_MAE_ESTADO_DISCREPANCIA_DS);
            }

            return View(o_T_MAE_ESTADO_DISCREPANCIA_DS);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEstadoDiscrepanciaDS(T_MAE_ESTADO_DISCREPANCIA_DS objEstadoDiscrepanciasDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoDiscrepanciasDS.FEC_REG = DateTime.Now;
                objEstadoDiscrepanciasDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoDiscrepanciasDS.XESTADO_DISCREPANCIA_DS).Trim().Equals(string.Empty))
                {
                    objEstadoDiscrepanciasDS.FEC_REG = Variables.FechaHoy;
                    objEstadoDiscrepanciasDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_inserta_est_discre_ds(objEstadoDiscrepanciasDS);
                }
                else
                {
                    objEstadoDiscrepanciasDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoDiscrepanciasDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_actua_est_discre_ds(objEstadoDiscrepanciasDS);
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

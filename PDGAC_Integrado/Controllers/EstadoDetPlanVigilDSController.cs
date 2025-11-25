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
    public class EstadoDetPlanVigilDSController : baseController
    {
        //
        // GET: /EstadoDetPlanVigilDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ESTADODPLANVIGILANCIA_DS o_T_MAE_ESTADODPLANVIGILANCIA_DS = new T_MAE_ESTADODPLANVIGILANCIA_DS();

            return View(o_T_MAE_ESTADODPLANVIGILANCIA_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoDetPlanVigilDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADODPLANVIGILANCIA_DS> l_MAE_ESTADODPLANVIGILANCIA_DS = new T_MAE_ESTADODPLANVIGILANCIA_DS_LN().prd_sel_pag_estdplan_vigil_ds(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADODPLANVIGILANCIA_DS.Count == 0 ? 0 : l_MAE_ESTADODPLANVIGILANCIA_DS[0].TotalVirtual;
            
            return Json(new { l_MAE_ESTADODPLANVIGILANCIA_DS = l_MAE_ESTADODPLANVIGILANCIA_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EstadoDetPlanVigilDS(string Index = "")
        {
            T_MAE_ESTADODPLANVIGILANCIA_DS o_T_MAE_ESTADODPLANVIGILANCIA_DS = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_T_MAE_ESTADODPLANVIGILANCIA_DS = new T_MAE_ESTADODPLANVIGILANCIA_DS();
                

            }
            else
            {
                o_T_MAE_ESTADODPLANVIGILANCIA_DS = new T_MAE_ESTADODPLANVIGILANCIA_DS();
                o_T_MAE_ESTADODPLANVIGILANCIA_DS.XESTADODPLANVIGILANCIA_DS = Index;
                o_T_MAE_ESTADODPLANVIGILANCIA_DS = new T_MAE_ESTADODPLANVIGILANCIA_DS_LN().prd_det_estdplan_vigil_ds(o_T_MAE_ESTADODPLANVIGILANCIA_DS);

                //ViewBag.HeliceAnterior = o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_ANTERIOR;

            }

            return PartialView("_EstadoDetPlanVigilDS", o_T_MAE_ESTADODPLANVIGILANCIA_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroEstadoDetPlanVigilDS(T_MAE_ESTADODPLANVIGILANCIA_DS objEstadoDetVigiDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoDetVigiDS.FEC_REG = DateTime.Now;
                objEstadoDetVigiDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoDetVigiDS.XESTADODPLANVIGILANCIA_DS).Trim().Equals(string.Empty))
                {
                    objEstadoDetVigiDS.FEC_REG = Variables.FechaHoy;
                    objEstadoDetVigiDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    
                    result = new T_MAE_ESTADODPLANVIGILANCIA_DS_LN().prd_inserta_estdplan_vigil_ds(objEstadoDetVigiDS);
                }
                else
                {
                    objEstadoDetVigiDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoDetVigiDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADODPLANVIGILANCIA_DS_LN().prd_actual_estdplan_vigil_ds(objEstadoDetVigiDS);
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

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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TipoResultadoExamenController : baseController
    {
        //
        // GET: /TipoResultadoExamen/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_RESULTADO_EXAMEN l_Tipo_Resultado_Examen = new T_MAE_TIPO_RESULTADO_EXAMEN();

            return View(l_Tipo_Resultado_Examen);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarTipoResultadoExamen(string objDescripcion, int page = 0, int pagesize = 10)
        {
            List<T_MAE_TIPO_RESULTADO_EXAMEN> l_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN_LN().prd_sel_pag_tip_result_exa(objDescripcion, page, pagesize);

            pagesize = l_MAE_TIPO_RESULTADO_EXAMEN.Count == 0 ? 0 : l_MAE_TIPO_RESULTADO_EXAMEN[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_RESULTADO_EXAMEN = l_MAE_TIPO_RESULTADO_EXAMEN, pageSize = pagesize });
        }
        
        [UserSystemAttribute]
        public ActionResult TipoResultadoExamen(string Index = "")
        {
            T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_T_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = Index;
            }
            else
            {
                o_T_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = Index;
                o_T_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN_LN().prd_det_tip_result_exa(o_T_MAE_TIPO_RESULTADO_EXAMEN);
            }

            return PartialView("TipoResultadoExamen", o_T_MAE_TIPO_RESULTADO_EXAMEN);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoResultadoExamen(T_MAE_TIPO_RESULTADO_EXAMEN objTipoResultadoExamen)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoResultadoExamen.FEC_REG = DateTime.Now;
                objTipoResultadoExamen.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoResultadoExamen.XID_TIPO_RESULTADO_EXAMEN).Trim().Equals(string.Empty))
                {
                    objTipoResultadoExamen.FEC_REG = Variables.FechaHoy;
                    objTipoResultadoExamen.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_TIPO_RESULTADO_EXAMEN_LN().prd_inserta_tip_result_exa(objTipoResultadoExamen);
                }
                else
                {
                    objTipoResultadoExamen.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoResultadoExamen.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_RESULTADO_EXAMEN_LN().prd_actualiza_tip_result_exa(objTipoResultadoExamen);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }
        
    }
}

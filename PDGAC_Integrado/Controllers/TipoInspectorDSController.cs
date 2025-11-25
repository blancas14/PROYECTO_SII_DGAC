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
    public class TipoInspectorDSController : baseController
    {
        //
        // GET: /TipoInspectorDS/

        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_INSPECTOR_DS o_T_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();

            ViewBag.Listacoordinaiontecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();

            return View(o_T_MAE_TIPO_INSPECTOR_DS);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTipoInspectorDS(string objDescripcion, string objCoordinacion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_pag_tip_inspec_ds(objDescripcion, objCoordinacion, page, pageSize);

            pageSize = l_MAE_TIPO_INSPECTOR_DS.Count == 0 ? 0 : l_MAE_TIPO_INSPECTOR_DS[0].TotalVirtual;
            
            return Json(new { l_MAE_TIPO_INSPECTOR_DS = l_MAE_TIPO_INSPECTOR_DS, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TipoInspectorDS(string Index = "")
        {
            T_MAE_TIPO_INSPECTOR_DS o_MAE_TIPO_INSPECTOR_DS = null;

            ViewBag.Listacoordinaiontecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                o_MAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = Index;
            }
            else
            {
                o_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                o_MAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = Index;
                o_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_det_tip_inspec_ds(o_MAE_TIPO_INSPECTOR_DS);

            }

            return PartialView("_TipoInspectorDS", o_MAE_TIPO_INSPECTOR_DS);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveRegistroTipoInspectorDS(T_MAE_TIPO_INSPECTOR_DS objTipoInspectorDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoInspectorDS.FEC_REG = DateTime.Now;
                objTipoInspectorDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoInspectorDS.XTIPO_INSPECTOR_DS).Trim().Equals(string.Empty))
                {
                    objTipoInspectorDS.FEC_REG = Variables.FechaHoy;
                    objTipoInspectorDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_inserta_tip_inspec_ds(objTipoInspectorDS);
                }
                else
                {
                    objTipoInspectorDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoInspectorDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_actualiza_tip_inspec_ds(objTipoInspectorDS);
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

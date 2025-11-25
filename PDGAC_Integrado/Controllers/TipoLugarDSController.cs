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
    public class TipoLugarDSController : baseController
    {
        //
        // GET: /TipoLugarDS/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_LUGAR_DS o_T_MAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();

            return View(o_T_MAE_TIPO_LUGAR_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoLugarDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_LUGAR_DS> l_MAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS_LN().prd_sel_pag_tipo_lugar_ds(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_LUGAR_DS.Count == 0 ? 0 : l_MAE_TIPO_LUGAR_DS[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_LUGAR_DS = l_MAE_TIPO_LUGAR_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoLugarDS(string Index = "")
        {
            T_MAE_TIPO_LUGAR_DS o_MAE_TIPO_LUGAR_DS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                o_MAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = Index;
            }
            else
            {
                o_MAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                o_MAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = Index;
                o_MAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS_LN().prd_det_tipo_lugar_ds(o_MAE_TIPO_LUGAR_DS);

            }

            return PartialView("_TipoLugarDS", o_MAE_TIPO_LUGAR_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoLugarDS(T_MAE_TIPO_LUGAR_DS objTipoLugarDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoLugarDS.FEC_REG = DateTime.Now;
                objTipoLugarDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoLugarDS.XTIPO_LUGAR_DS).Trim().Equals(string.Empty))
                {
                    objTipoLugarDS.FEC_REG = Variables.FechaHoy;
                    objTipoLugarDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_TIPO_LUGAR_DS_LN().prd_inserta_tipo_lugar_ds(objTipoLugarDS);
                }
                else
                {
                    objTipoLugarDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoLugarDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_LUGAR_DS_LN().prd_actualiza_tipo_lugar_ds(objTipoLugarDS);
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

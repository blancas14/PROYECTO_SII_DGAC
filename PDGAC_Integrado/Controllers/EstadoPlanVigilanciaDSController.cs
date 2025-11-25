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
    public class EstadoPlanVigilanciaDSController : baseController
    {
        //
        // GET: /EstadoPlanVigilanciaDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ESTADO_PLANVIGILANCIA_DS o_T_MAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();

            return View(o_T_MAE_ESTADO_PLANVIGILANCIA_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoPlanVigilanciaDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_PLANVIGILANCIA_DS> l_MAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS_LN().prd_sel_pag_est_planvigil_ds(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO_PLANVIGILANCIA_DS.Count == 0 ? 0 : l_MAE_ESTADO_PLANVIGILANCIA_DS[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO_PLANVIGILANCIA_DS = l_MAE_ESTADO_PLANVIGILANCIA_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EstadoPlanVigilanciaDS(string Index = "")
        {
            T_MAE_ESTADO_PLANVIGILANCIA_DS o_MAE_ESTADO_PLANVIGILANCIA_DS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();
                o_MAE_ESTADO_PLANVIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS = Index;
            }
            else
            {
                o_MAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();
                o_MAE_ESTADO_PLANVIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS = Index;
                o_MAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS_LN().prd_det_est_planvigil_ds(o_MAE_ESTADO_PLANVIGILANCIA_DS);

            }

            return PartialView("_EstadoPlanVigilanciaDS", o_MAE_ESTADO_PLANVIGILANCIA_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEstadoPlanVigilanciaDS(T_MAE_ESTADO_PLANVIGILANCIA_DS objEstadoPlanVigilanciaDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoPlanVigilanciaDS.FEC_REG = DateTime.Now;
                objEstadoPlanVigilanciaDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoPlanVigilanciaDS.XESTADO_PLANVIGILANCIA_DS).Trim().Equals(string.Empty))
                {
                    objEstadoPlanVigilanciaDS.FEC_REG = Variables.FechaHoy;
                    objEstadoPlanVigilanciaDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_ESTADO_PLANVIGILANCIA_DS_LN().prd_inserta_est_planvigil_ds(objEstadoPlanVigilanciaDS);
                }
                else
                {
                    objEstadoPlanVigilanciaDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoPlanVigilanciaDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_PLANVIGILANCIA_DS_LN().prd_actual_est_planvigil_ds(objEstadoPlanVigilanciaDS);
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

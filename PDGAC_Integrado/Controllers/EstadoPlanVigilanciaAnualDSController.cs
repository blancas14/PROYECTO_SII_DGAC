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
    public class EstadoPlanVigilanciaAnualDSController : baseController
    {
        //
        // GET: /EstadoPlanVigilanciaAnualDS/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_T_MAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();

            return View(o_T_MAE_ESTADO_PLAN_VIGI_ANUALDS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoPlanVigilanciaAnualDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_MAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO_PLAN_VIGI_ANUALDS.Count == 0 ? 0 : l_MAE_ESTADO_PLAN_VIGI_ANUALDS[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO_PLAN_VIGI_ANUALDS = l_MAE_ESTADO_PLAN_VIGI_ANUALDS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EstadoPlanVigilanciaAnualDS(string Index = "")
        {
            T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_MAE_ESTADO_PLAN_VIGI_ANUALDS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                o_MAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS = Index;
            }
            else
            {
                o_MAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                o_MAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS = Index;
                o_MAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_det_est_plaviganual_ds(o_MAE_ESTADO_PLAN_VIGI_ANUALDS);

            }

            return PartialView("_EstadoPlanVigilanciaAnualDS", o_MAE_ESTADO_PLAN_VIGI_ANUALDS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEstadoPlanVigilanciaAnualDS(T_MAE_ESTADO_PLAN_VIGI_ANUALDS objEstadoPlanVigilanciaAnualDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoPlanVigilanciaAnualDS.FEC_REG = DateTime.Now;
                objEstadoPlanVigilanciaAnualDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoPlanVigilanciaAnualDS.XESTADO_PLAN_VIGI_ANUALDS).Trim().Equals(string.Empty))
                {
                    objEstadoPlanVigilanciaAnualDS.FEC_REG = Variables.FechaHoy;
                    objEstadoPlanVigilanciaAnualDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_inserta_est_plaviganual_ds(objEstadoPlanVigilanciaAnualDS);
                }
                else
                {
                    objEstadoPlanVigilanciaAnualDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoPlanVigilanciaAnualDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_actual_est_plaviganual_ds(objEstadoPlanVigilanciaAnualDS);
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

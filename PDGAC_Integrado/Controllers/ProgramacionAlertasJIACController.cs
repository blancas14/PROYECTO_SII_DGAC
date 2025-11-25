using Entidades;
using Entidades.Base;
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
    public class ProgramacionAlertasJIACController : Controller
    {
        //
        // GET: /ProgramacionAlertaJIAC/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ACCION_CONTROL_DGAC o_TMAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC();
            return View(o_TMAE_ACCION_CONTROL_DGAC);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDisposicionAlerta(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ACCION_CONTROL_DGAC> l_MAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC_LN().Prd_sel_pag_AccionControlDGAC(objDescripcion, page, pageSize);

            pageSize = l_MAE_ACCION_CONTROL_DGAC.Count == 0 ? 0 : l_MAE_ACCION_CONTROL_DGAC[0].TotalVirtual;

            return Json(new { l_MAE_ACCION_CONTROL_DGAC = l_MAE_ACCION_CONTROL_DGAC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ProgramacionAlertasJIAC(string Index = "")
        {
            T_MAE_ACCION_CONTROL_DGAC MAE_ACCION_CONTROL_DGAC = null;

            MAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC();
            MAE_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = Index;
            MAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC_LN().prd_det_AlertasJIAC(MAE_ACCION_CONTROL_DGAC);

            return PartialView("_ProgramacionDisposicion", MAE_ACCION_CONTROL_DGAC);
        }

        public JsonResult SaveDisposicion(T_MAE_ACCION_CONTROL_DGAC objAccionControl)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
                try
                {
                    objAccionControl.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAccionControl.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ACCION_CONTROL_DGAC_LN().prd_actualiza_Disposicion(objAccionControl);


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

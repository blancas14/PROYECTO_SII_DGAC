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
    public class RestriccionMedicaController : baseController
    {
        //
        // GET: /RestriccionMedica/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_RESTRICCION_MEDICA l_T_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA();

            return View(l_T_MAE_RESTRICCION_MEDICA);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarRestriccionMedica(string objDescripcion, int page = 0, int pagesize = 10)
        {
            List<T_MAE_RESTRICCION_MEDICA> l_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA_LN().prd_sel_pag_restric_medica(objDescripcion, page, pagesize);

            pagesize = l_MAE_RESTRICCION_MEDICA.Count == 0 ? 0 : l_MAE_RESTRICCION_MEDICA[0].TotalVirtual;

            return Json(new { l_MAE_RESTRICCION_MEDICA = l_MAE_RESTRICCION_MEDICA, pageSize = pagesize });
        }

        [UserSystemAttribute]
        public ActionResult RestriccionMedica(string Index = "")
        {
            T_MAE_RESTRICCION_MEDICA o_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA();


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {                
                o_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = Index;
            }
            else
            {
                o_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = Index;
                o_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA_LN().prd_det_restric_medica(o_MAE_RESTRICCION_MEDICA);

            }

            return PartialView("RestriccionMedica", o_MAE_RESTRICCION_MEDICA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRestriccionMedica(T_MAE_RESTRICCION_MEDICA objRestriccionMedica)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objRestriccionMedica.FEC_REG = DateTime.Now;
                objRestriccionMedica.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objRestriccionMedica.XID_RESTRICCION_MEDICA).Trim().Equals(string.Empty))
                {
                    objRestriccionMedica.FEC_REG = Variables.FechaHoy;
                    objRestriccionMedica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_RESTRICCION_MEDICA_LN().prd_inserta_restric_medica(objRestriccionMedica);
                }
                else
                {
                    objRestriccionMedica.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objRestriccionMedica.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_RESTRICCION_MEDICA_LN().prd_actualiza_restric_medica(objRestriccionMedica);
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

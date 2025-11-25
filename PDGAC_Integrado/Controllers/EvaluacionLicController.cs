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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EvaluacionLicController : baseController
    {
        //
        // GET: /EvaluacionLic/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult EvaluacionLic(string XEVALUALIC = "")
        {
            T_GENM_EVALUACION_LIC o_GENM_EVALUACION_LIC = null;

            //XEVALUALIC = CShrapEncryption.EncryptString("11", VariablesWeb.AuthKey);

            if (DataUtil.NullString(XEVALUALIC).Trim().Equals(string.Empty) )
            {
                o_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                o_GENM_EVALUACION_LIC.XID_EVALUACION_LIC = XEVALUALIC;

            }else{

                o_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                o_GENM_EVALUACION_LIC.XID_EVALUACION_LIC = XEVALUALIC;
                o_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC_LN().prd_det_evaluacion_lic(o_GENM_EVALUACION_LIC);
            }

            return PartialView("EvaluacionLic", o_GENM_EVALUACION_LIC);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEvaluacionLic(T_GENM_EVALUACION_LIC objEvaluacionLic)
        {            
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objEvaluacionLic.XID_EVALUACION_LIC).Trim().Equals(string.Empty))
                {
                    objEvaluacionLic.FEC_ACT = DateTime.Now;
                    objEvaluacionLic.FEC_ACT = Variables.FechaHoy;                    
                    objEvaluacionLic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_EVALUACION_LIC_LN().prd_actualiza_eval_lic(objEvaluacionLic);                    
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
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

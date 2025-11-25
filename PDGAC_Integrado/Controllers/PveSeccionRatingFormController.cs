using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveSeccionRatingFormController : baseController
    {
        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult SeccionRatingForm(string XID_SECCION_RATING_FORM = "")
        {
            T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form = null;

            if (string.IsNullOrEmpty(XID_SECCION_RATING_FORM))
            {
                return HttpNotFound();
            }

            o_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM_LN().prd_Get_Seccion_Rating_Form(XID_SECCION_RATING_FORM);

            ViewBag.SelDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();

            return PartialView("_SeccionRatingForm", o_Gend_Seccion_Rating_Form);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveSeccionRatingForm(T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Gend_Seccion_Rating_Form.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Seccion_Rating_Form.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_SECCION_RATING_FORM_LN().prd_Update_Seccion_Rating_Form(o_Gend_Seccion_Rating_Form);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}


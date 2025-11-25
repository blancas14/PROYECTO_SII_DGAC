using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveRatingFormController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            T_GENM_RATING_FORM_PVE o_Genm_Rating_Form_Pve = new T_GENM_RATING_FORM_PVE();

            if (string.IsNullOrEmpty(XID_ESTRUCTURA_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            var o_Mae_Estructura_Examen_Pve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Get_Estructura_Examen_Pve(XID_ESTRUCTURA_EXAMEN_PVE);

            if (string.IsNullOrEmpty(o_Mae_Estructura_Examen_Pve.XID_RATING_FORM_PVE))
            {
                o_Genm_Rating_Form_Pve.XID_ESTRUCTURA_EXAMEN_PVE = o_Mae_Estructura_Examen_Pve.XID_ESTRUCTURA_EXAMEN_PVE;
                o_Genm_Rating_Form_Pve.DESCRIPCION = o_Mae_Estructura_Examen_Pve.DESCRIPCION;
                o_Genm_Rating_Form_Pve.FLG_ESTADO = true;
                o_Genm_Rating_Form_Pve.FEC_REG = Variables.FechaHoy;
                o_Genm_Rating_Form_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                var result = new T_GENM_RATING_FORM_PVE_LN().prd_Insert_Rating_Form_Pve(o_Genm_Rating_Form_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    return HttpNotFound();
                }

                o_Genm_Rating_Form_Pve.XID_RATING_FORM_PVE = Convert.ToString(result["XID_RATING_FORM_PVE"]);
            }
            else
            {
                o_Genm_Rating_Form_Pve.XID_RATING_FORM_PVE = o_Mae_Estructura_Examen_Pve.XID_RATING_FORM_PVE;
                o_Genm_Rating_Form_Pve.XID_ESTRUCTURA_EXAMEN_PVE = o_Mae_Estructura_Examen_Pve.XID_ESTRUCTURA_EXAMEN_PVE;
                o_Genm_Rating_Form_Pve.DESCRIPCION = o_Mae_Estructura_Examen_Pve.DESCRIPCION;
                o_Genm_Rating_Form_Pve.FLG_ESTADO = true;
                o_Genm_Rating_Form_Pve.FEC_ACT = Variables.FechaHoy;
                o_Genm_Rating_Form_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                new T_GENM_RATING_FORM_PVE_LN().prd_Update_Rating_Form_Pve(o_Genm_Rating_Form_Pve);
            }

            return View(o_Genm_Rating_Form_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialRatingFormPve(T_GEND_SECCION_RATING_FORM p_Gend_Seccion_Rating_Form)
        {
            var l_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM_LN().prd_Search_Seccion_Rating_Form(p_Gend_Seccion_Rating_Form);

            ViewBag.SelScoreComlingPve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Select_Score_Comling_Pve();

            return PartialView("_Index", l_Gend_Seccion_Rating_Form);
        }
    }
}


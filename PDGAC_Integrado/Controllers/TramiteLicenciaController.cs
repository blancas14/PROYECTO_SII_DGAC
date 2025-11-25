using Entidades;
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
    [UserAuthorize]
    public class TramiteLicenciaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoTramiteLicencia = new T_MAE_TIPO_TRAMITE_LICENCIA_LN().prd_Select_Tipo_Tramite_Licencia();
            ViewBag.SelTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();
            ViewBag.SelTipoHabilitacionLic = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_sel_tipo_habilitacion_Licencia();
            ViewBag.SelPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();
            ViewBag.SelGrupoTramiteLicencia = new T_MAE_GRUPO_TRAMITE_LICENCIA_LN().prd_Select_Grupo_Tramite_Licencia();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchTramiteLicencia(T_GENM_TRAMITE_LICENCIA p_Genm_Tramite_Licencia, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA_LN().prd_Search_Tramite_Licencia(p_Genm_Tramite_Licencia, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Tramite_Licencia);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectPersonalAeronautico(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Personal_Aeronautico = new List<T_GENM_PERSONAL_AERONAUTICO>();

            if (!String.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Personal_Aeronautico = new T_GENM_TRAMITE_LICENCIA_LN().prd_Select_Personal_Aeronautico(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Personal_Aeronautico);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult TramiteLicencia(string XID_TRAMITE_LICENCIA = "")
        {
            T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia = null;
            List<T_GENM_LICENCIA> l_Genm_Licencia = null;
            List<T_GENM_HABILITACION_LIC> l_Genm_Habilitacion_Lic = null;

            if (String.IsNullOrEmpty(XID_TRAMITE_LICENCIA))
            {
                o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA();
                l_Genm_Licencia = new List<T_GENM_LICENCIA>();
                l_Genm_Habilitacion_Lic = new List<T_GENM_HABILITACION_LIC>();
            }
            else
            {
                o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA_LN().prd_Get_Tramite_Licencia(XID_TRAMITE_LICENCIA);
                l_Genm_Licencia = new T_GENM_LICENCIA_LN().prd_select_Licencia(o_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO);
                l_Genm_Habilitacion_Lic = new T_GENM_HABILITACION_LIC_LN().prd_sel_pag_Habilitacion(o_Genm_Tramite_Licencia.XID_LICENCIA);
            }

            ViewBag.SelLicencia = l_Genm_Licencia;
            ViewBag.SelHabilitacionLic = l_Genm_Habilitacion_Lic;
            ViewBag.SelTipoTramiteLicencia = new T_MAE_TIPO_TRAMITE_LICENCIA_LN().prd_Select_Tipo_Tramite_Licencia();
            ViewBag.SelPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();
            ViewBag.SelGrupoTramiteLicencia = new T_MAE_GRUPO_TRAMITE_LICENCIA_LN().prd_Select_Grupo_Tramite_Licencia();

            return PartialView("_TramiteLicencia", o_Genm_Tramite_Licencia);
        }


        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectLicencia(string XID_PERSONAL_AERONAUTICO = "")
        {
            var l_Genm_Licencia = new List<T_GENM_LICENCIA>();

            if (!String.IsNullOrEmpty(XID_PERSONAL_AERONAUTICO))
            {
                l_Genm_Licencia = new T_GENM_LICENCIA_LN().prd_select_Licencia(XID_PERSONAL_AERONAUTICO);
            }

            return JsonData(l_Genm_Licencia);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectHabilitacionLic(string XID_LICENCIA = "")
        {
            var l_Genm_Habilitacion_Lic = new List<T_GENM_HABILITACION_LIC>();

            if (!String.IsNullOrEmpty(XID_LICENCIA))
            {
                l_Genm_Habilitacion_Lic = new T_GENM_HABILITACION_LIC_LN().prd_sel_pag_Habilitacion(XID_LICENCIA);
            }

            return JsonData(l_Genm_Habilitacion_Lic);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_TRAMITE_LICENCIA = "")
        {
            T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia = null;

            if (String.IsNullOrEmpty(XID_TRAMITE_LICENCIA))
            {
                o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA();
            }
            else
            {
                o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA_LN().prd_Get_Tramite_Licencia(XID_TRAMITE_LICENCIA);
            }
            return PartialView("_Details", o_Genm_Tramite_Licencia);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveTramiteLicencia(T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(o_Genm_Tramite_Licencia.XID_TRAMITE_LICENCIA))
                    {
                        o_Genm_Tramite_Licencia.FEC_REG = Variables.FechaHoy;
                        o_Genm_Tramite_Licencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_TRAMITE_LICENCIA_LN().prd_Insert_Tramite_Licencia(o_Genm_Tramite_Licencia);
                    }
                    else
                    {
                        o_Genm_Tramite_Licencia.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Tramite_Licencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_TRAMITE_LICENCIA_LN().prd_Update_Tramite_Licencia(o_Genm_Tramite_Licencia);
                    }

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

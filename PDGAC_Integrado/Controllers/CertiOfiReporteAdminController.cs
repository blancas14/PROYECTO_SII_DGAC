using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class CertiOfiReporteAdminController : baseController
    {
        [HttpGet]
        public ActionResult CertiOfiEmpresa()
        {
            ViewBag.SelPersonaJuridica = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_persona_juridica();
            ViewBag.SelRapCertiOfi = new T_MAE_RAP_CERTI_OFI_LN().prd_Select_Rap_Certi_Ofi();
            ViewBag.SelEstadoCertiOfi = new T_MAE_ESTADO_CERTI_OFI_LN().prd_Select_Estado_Certi_Ofi();
            ViewBag.SelCiudad = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_ciudad_aerodromo();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectHabilitacionEPT(string XID_RAP_CERTI_OFI = "")
        {
            var l_Mae_Habilitacion_EPT = new List<T_MAE_HABILITACION_EPT>();

            if (!String.IsNullOrEmpty(XID_RAP_CERTI_OFI))
            {
                l_Mae_Habilitacion_EPT = new T_MAE_HABILITACION_EPT_LN().prd_select_habilitacion_ept(XID_RAP_CERTI_OFI);
            }

            return JsonData(l_Mae_Habilitacion_EPT);
        }

        [HttpPost]
        public ActionResult RptCertiOfiEmpresa(V_RPT_CERTI_OFI_EMPRESA_ADMIN v_Rpt_Certi_Ofi_Empresa_Admin)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertiOfiEmpresa.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Certi_Ofi_Empresa_Admin.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RAP_CERTI_OFI", Str_Value = CShrapEncryption.DecryptStringReturnNull(v_Rpt_Certi_Ofi_Empresa_Admin.XID_RAP_CERTI_OFI, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CIUDAD", Str_Value = CShrapEncryption.DecryptStringReturnNull(v_Rpt_Certi_Ofi_Empresa_Admin.XID_CIUDAD, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_EXPEDICION_DESDE", Str_Value = v_Rpt_Certi_Ofi_Empresa_Admin.XFECHA_EXPEDICION_DESDE });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_EXPEDICION_HASTA", Str_Value = v_Rpt_Certi_Ofi_Empresa_Admin.XFECHA_EXPEDICION_HASTA });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FLG_VIGENTE", Str_Value = DataUtil.BoolToString(v_Rpt_Certi_Ofi_Empresa_Admin.FLG_VIGENTE) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult CertiOfiPersonalSeg()
        {
            ViewBag.SelPersonaJuridica = new T_GENM_CERTIFICACION_OFICIALES_LN().prd_select_persona_juridica();
            
            return View();
        }

        [HttpPost]
        public ActionResult RptCertiOfiPersonalSeg(V_RPT_CERTI_OFI_EMPRESA_ADMIN v_Rpt_Certi_Ofi_Empresa_Admin)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "CERTIFICACION_OFICIALES/RptCertiOfiPersonalSeg.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Certi_Ofi_Empresa_Admin.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FLG_VIGENTE", Str_Value = DataUtil.BoolToString(v_Rpt_Certi_Ofi_Empresa_Admin.FLG_VIGENTE) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }
    }
}

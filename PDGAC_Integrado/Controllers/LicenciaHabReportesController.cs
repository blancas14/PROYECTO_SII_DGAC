using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class LicenciaHabReportesController : Controller
    {
        /**
         * INTRANET
         */

        [HttpGet]
        public ActionResult PerAernauticoEmp()
        {
            List<T_GENM_PERSONA_JURIDICA> o_GENM_PERSONA_JURIDICA = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();
            
            ViewBag.TipoFunciones = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            return View(o_GENM_PERSONA_JURIDICA);
        }


        [HttpGet]
        public ActionResult RpttribuFiltros()
        {
            BEReporteLicenciaHabilitacion o_BEReporteLicenciaHabilitacion = new BEReporteLicenciaHabilitacion();

            List<T_MAE_MES> o_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            List<T_MAE_ANO> o_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
            List<T_GENM_PERSONA_JURIDICA> o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();
            List<T_MAE_TIPO_AERONAVE_MODELO> o_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_aeronave_modelo();
            List<T_MAE_FUNCION> o_MAE_FUNCION = new T_MAE_FUNCION_LN().prd_Tipo_funcion();

            o_BEReporteLicenciaHabilitacion.l_T_Genm_Persona_Juridica = o_GENM_PERSONA_JURIDICA;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Mes = o_MAE_MES;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Ano = o_MAE_ANO;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Tipo_Aeronave_Modelo = new List<T_MAE_TIPO_AERONAVE_MODELO>();//o_MAE_TIPO_AERONAVE_MODELO;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Funcion = o_MAE_FUNCION;


            return View(o_BEReporteLicenciaHabilitacion);
        }

        [UserSystem]
        public ActionResult ListaTipoAeronaveHoras(string XPERSONAJURIDICA)
        {
            int ID_PERSONA_JURIDICA = Convert.ToInt16(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
            List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new T_GENM_HORA_LN().prd_tipo_aeronave(ID_PERSONA_JURIDICA);

            return Json(l_MAE_TIPO_AERONAVE_MODELO, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rpt_param_RptTripuFiltros(string XID_PERSONA_JURIDICA, string XIDMES, string XID_ANIO, string XID_FUNCION, string XID_MODELO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Horas/rptHorasTripuFiltros.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_JURIDICA1", Str_Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES1", Str_Value = CShrapEncryption.DecryptString(XIDMES, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO1", Str_Value = CShrapEncryption.DecryptString(XID_ANIO, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_FUNCION1", Str_Value = CShrapEncryption.DecryptString(XID_FUNCION, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_AERONAVE_MODELO1", Str_Value = CShrapEncryption.DecryptString(XID_MODELO, VariablesWeb.AuthKey).ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult RptTripuEmpresaMes()
        {
            BEReporteLicenciaHabilitacion o_BEReporteLicenciaHabilitacion = new BEReporteLicenciaHabilitacion();

            List<T_MAE_MES> o_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            List<T_MAE_ANO> o_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
            List<T_GENM_PERSONA_JURIDICA> o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();

            o_BEReporteLicenciaHabilitacion.l_T_Genm_Persona_Juridica = o_GENM_PERSONA_JURIDICA;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Mes = o_MAE_MES;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Ano = o_MAE_ANO;

            return View(o_BEReporteLicenciaHabilitacion);
        }

        [HttpGet]
        public ActionResult RptTripHoraMes()
        {
            BEReporteLicenciaHabilitacion o_BEReporteLicenciaHabilitacion = new BEReporteLicenciaHabilitacion();

            List<T_MAE_MES> o_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            List<T_MAE_ANO> o_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();

            o_BEReporteLicenciaHabilitacion.l_T_Mae_Mes = o_MAE_MES;
            o_BEReporteLicenciaHabilitacion.l_T_Mae_Ano = o_MAE_ANO;

            return View(o_BEReporteLicenciaHabilitacion);
        }

        [HttpGet]
        public ActionResult rpt_param_RptTripHoraMes(string XIDMES, string XID_ANIO, string TXT_HORA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Horas/rptTripuAnioMeshv.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = CShrapEncryption.DecryptString(XIDMES, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = CShrapEncryption.DecryptString(XID_ANIO, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_NRO_RANGO", Str_Value = TXT_HORA });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptAeronavesHabLic()
        {
            BEReporteLicenciaHabilitacion o_BEReporteLicenciaHabilitacion = new BEReporteLicenciaHabilitacion();

            List<T_MAE_TIPO_AERONAVE_MODELO> o_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_aeronave_modelo();

            o_BEReporteLicenciaHabilitacion.l_T_Mae_Tipo_Aeronave_Modelo = o_MAE_TIPO_AERONAVE_MODELO;

            return View(o_BEReporteLicenciaHabilitacion);
        }

        [HttpGet]
        public ActionResult rpt_param_RptTripuEmpresaMes(string XID_PERSONA_JURIDICA, string XIDMES, string XID_ANIO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Horas/rptTripuJuridicaMes.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_JURIDICA", Str_Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = CShrapEncryption.DecryptString(XIDMES, VariablesWeb.AuthKey).ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = CShrapEncryption.DecryptString(XID_ANIO, VariablesWeb.AuthKey).ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }




        [HttpGet]
        public ActionResult rpt_param_RptAeronaveModelo(string XID_TIPO_AERONAVE_MODELO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Horas/rptAeronaveModelo.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MODELO", Str_Value = CShrapEncryption.DecryptString(XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey).ToString() });
            
            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult rpt_per(int ID_PERSONA_JURIDICA = 0, int ID_TIPO_FUNCION = 0, string FECHA_INICIO = "")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rpt_per.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            DateTime fechaInicio;

            if (!DateTime.TryParse(FECHA_INICIO, out fechaInicio))
            {
                FECHA_INICIO = "01/01/0001";
            }

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = ID_PERSONA_JURIDICA.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_FUNCION", Str_Value = ID_TIPO_FUNCION.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FECHA_INICIO });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult VctoAptoMedico()
        {
            return View();
        }

        
        [HttpGet]
        public ActionResult rptVctoAptoMedico(string FEC_VCTO, string FEC_VCTO_M)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVctoAptoMedico.rdl";
            
            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FEC_VCTO", Str_Value = FEC_VCTO });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult VctoEvaHab()
        {
            List<T_GENM_PERSONA_JURIDICA> o_GENM_PERSONA_JURIDICA = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();

            return View(o_GENM_PERSONA_JURIDICA);
        }

        [UserSystem]
        public ActionResult ListaTipoAeronave(int ID_PERSONA_JURIDICA = 0)
        {
            List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new T_GENM_HORA_LN().prd_tipo_aeronave(ID_PERSONA_JURIDICA);

            return Json(l_MAE_TIPO_AERONAVE_MODELO, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptVctoEvaHab(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVctoEvaHab.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = ID_PERSONA_JURIDICA.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_AERONAVE_MODELO", Str_Value = ID_TIPO_AERONAVE_MODELO.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EvaluacLic()
        {
            List<T_GENM_PERSONA_JURIDICA> o_GENM_PERSONA_JURIDICA = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();

            return View(o_GENM_PERSONA_JURIDICA);
        }

        [HttpGet]
        public ActionResult rptEvaluacLic(int ID_PERSONA_JURIDICA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEvaluacLic.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = ID_PERSONA_JURIDICA.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Tripu10000hv()
        {
            ViewBag.TipoFunciones = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            return View();
        }

        [HttpGet]
        public ActionResult RptTripu10000hv(int NRO_RANGO, int ID_TIPO_FUNCION, string FEC_DESDE, string FEC_HASTA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Horas/rptTripu10000hv.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_NRO_RANGO", Str_Value = NRO_RANGO.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_FUNCION", Str_Value = ID_TIPO_FUNCION.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FEC_DESDE", Str_Value = FEC_DESDE });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FEC_HASTA", Str_Value = FEC_HASTA });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        /*
         * EXTRANET
         */
        [HttpGet]
        public ActionResult rptSeguiInspeccion()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Planvigilancia/rptSeguiInspeccion.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "id_emp", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return View(beReporte);
        }

        [HttpGet]
        public ActionResult rptVencervallic()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVencervallic.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return View(beReporte);
        }

        [HttpGet]
        public ActionResult VenciHabEmpEquipo()
        {
            List<T_MAE_TIPO_AERONAVE_MODELO> l_TIPO_AERONAVE_MODELO = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_select_unidad_medida(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey)));

            return View(l_TIPO_AERONAVE_MODELO);
        }

        [HttpGet]
        public ActionResult rptVenciHabEmpEquipo(string idEquipo = "0")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVenciHabEmpEquipo.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });
            lParameter.Add(new BEParameter() { str_Nombre = "idEquipo", Str_Value = idEquipo });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptVencilicenperman()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVencilicenperman.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return View(beReporte);
        }

        [HttpGet]
        public ActionResult Vencihablitripu()
        {
            List<T_MAE_TIPO_AERONAVE_MODELO> l_TIPO_AERONAVE_MODELO = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_select_unidad_medida(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey)));

            return View(l_TIPO_AERONAVE_MODELO);
        }

        [HttpGet]
        public ActionResult rptVencihablitripu(string idEquipo = "0")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVencihablitripu.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });
            lParameter.Add(new BEParameter() { str_Nombre = "idEquipo", Str_Value = idEquipo });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DespachoVuelo()
        {
            List<T_MAE_TIPO_HABILITACION_LIC> l_TIPO_HABILITACION_LIC = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_select_habilitacion_lic(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey)));

            return View(l_TIPO_HABILITACION_LIC);
        }

        [HttpGet]
        public ActionResult rptDespachoVuelo(string idHabil = "0")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptDespachoVuelo.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });
            lParameter.Add(new BEParameter() { str_Nombre = "idHabil", Str_Value = idHabil });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult FechasContrato()
        {
            List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_select_tipo_funcion(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey)));

            return View(l_MAE_TIPO_FUNCION);
        }

        [HttpGet]
        public ActionResult rptFechasContrato(string idTipoFuncion = "0")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptFechasContrato.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "idEmpresa", Str_Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA_OLD, VariablesWeb.AuthKey) });
            lParameter.Add(new BEParameter() { str_Nombre = "idTipoFuncion", Str_Value = idTipoFuncion });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult CompetenciaCTA()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptCompetenciaCTA()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptCompetencia_CTA.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Consulta_CTA_OJT()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptConsultaCTA_OJT()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptConsulta_CTA_OJT.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult AutorizacionIde()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptAutorizacionIde()
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptAutorizacionIDE.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Contrato_Vencido_cias()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult rptContratoVencimientoCias(string Fecha_Inicio, string Fecha_Termino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptContrato_Vencidos_Cias.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "FECHA_INICIO", Str_Value = Fecha_Inicio });
            lParameter.Add(new BEParameter() { str_Nombre = "FECHA_TERMINO", Str_Value = Fecha_Termino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult HabTripulanteTecnico()
        {
            ViewBag.ListaEvaluacionHabilitacion = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_Habilitacion();
            return View();
        }

        [HttpGet]
        public ActionResult rptHabTripulanteTecnico(string Evaluacion, string Fecha, string Ordenado)
        {
            Evaluacion = CShrapEncryption.DecryptString(Evaluacion, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptHab_Tripulante_Tecnico.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_EVALUACION", Str_Value = Evaluacion });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ORDER_BY", Str_Value = Ordenado });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult LicTripulanteTecnico()
        {
            ViewBag.ListaEvaluacionLicencia = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_Licencia();
            return View();
        }

        [HttpGet]
        public ActionResult HabRefresco()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ReporteMaestroLicencias()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptLicTripulanteTecnico(string Evaluacion, string Fecha, string Ordenado)
        {
            Evaluacion = CShrapEncryption.DecryptString(Evaluacion, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptLic_Tripulante_Tecnico.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_EVALUACION", Str_Value = Evaluacion });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ORDER_BY", Str_Value = Ordenado });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptHabRefresco(string Fecha, string Ordenado)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptHabilitacion_Refresco.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ORDER_BY", Str_Value = Ordenado });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult rptMaestroLicencias(string XTIPO_REPORTE_MAESTRO)
        {
            if (String.IsNullOrEmpty(XTIPO_REPORTE_MAESTRO))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            switch (XTIPO_REPORTE_MAESTRO) {
                case "0": 
                    beReporte.NOMBRE_REPORTE = "Licencias/rptMaestraHabilitacion.rdl"; 
                    break;
                case "1": 
                    beReporte.NOMBRE_REPORTE = "Licencias/rptMaestraEvaluacion.rdl"; 
                    break;
            }

            List<BEParameter> lParameter = new List<BEParameter>();

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DownloadRptMaestroLicencias(string XTIPO_REPORTE_MAESTRO)
        {
            if (String.IsNullOrEmpty(XTIPO_REPORTE_MAESTRO))
            {
                return HttpNotFound();
            }

            using (var workbook = new XLWorkbook())
            {
                DataTable dt = new DataTable();

                switch (XTIPO_REPORTE_MAESTRO)
                {
                    case "2":
                        dt = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_Select_Vinculo_Laboral();
                        break;
                    case "3":
                        dt = new T_GEND_LICENCIA_HAB_REPORTES_LN().prd_Select_Vin_Lab_Habilita();
                        break;
                }

                workbook.Worksheets
                    .Add(dt, "Reporte Maestros")
                    .Columns()
                    .AdjustToContents();

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    memoryStream.Flush();

                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte Maestros - Vinculo Laboral.xlsx");
                }
            }
        }

        [HttpGet]
        public ActionResult AutorizacionesPilotosExtranjeros()
        {
            ViewBag.listaEmpresa = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_persona_juridica_todos();
            ViewBag.listaHabilitacion = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_sel_todos_tipo_habilitacion();
            return View();
        }

        [HttpGet]
        public ActionResult rptAutorizacionPilotoExtranjero(string RazonSocial, string Habilitacion, string Fecha)
        {
            RazonSocial = CShrapEncryption.DecryptString(RazonSocial, VariablesWeb.AuthKey);
            Habilitacion = CShrapEncryption.DecryptString(Habilitacion, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptAutorizacion_Piloto.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_HABILITACION", Str_Value = Habilitacion });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_RAZON_SOCIAL", Str_Value = RazonSocial });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EstadisticaLicencia()
        {
            ViewBag.listaTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();
            ViewBag.listaTipoEvaluacion = new T_GEND_TIP_LICEN_TIP_EVALUAC_LN().prd_sel_tipo_Evaluacion_Licencia_Venc_Apto_Lic();
            return View();
        }

        [HttpGet]
        public ActionResult rptEstadisticaLicencia(string TipoFecha, string Nacionalidad, string FechaVencimiento, string Licencia, string Evaluacion)
        {
            Licencia = CShrapEncryption.DecryptString(Licencia, VariablesWeb.AuthKey);
            Evaluacion = CShrapEncryption.DecryptString(Evaluacion, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEstadisticaLicencia.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_TIPO_FECHA", Str_Value = TipoFecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_VENCIMIENTO", Str_Value = FechaVencimiento });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_NACIONALIDAD", Str_Value = Nacionalidad });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_LICENCIA", Str_Value = Licencia });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_EVALUACION", Str_Value = Evaluacion });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExpedientesDigitales()
        {
            ViewBag.ListaUsuario = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_select_usuario_expediente();
            return View();
        }

        [HttpGet]
        public ActionResult EmisionLicenciasCard()
        {
            return View();
        }

        [HttpGet]
        public ActionResult EmisionAptoMedico()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptEmisionAptoMedico(string FechaInicio, string FechaTermino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEmisionAptoMedico.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptEmisionLicenciasCard(string FechaInicio, string FechaTermino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEmisionLic.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult rptExpedientesDigitales(string Usuario, string FechaInicio, string FechaTermino)
        {
            Usuario = CShrapEncryption.DecryptString(Usuario, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptexpedienteLic.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_USUARIO", Str_Value = Usuario });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ReporteCompetencia()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptCompetencia(string TipoFecha, string Fecha)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptCompetencia.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_TIPO_FECHA", Str_Value = TipoFecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        /*OTROS REPORTES*/
        [HttpGet]
        public ActionResult ReporteLicenciaFechaExpedicion()
        {
            var o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();

            return View(o_MAE_TIPO_LICENCIA);
        }

        [HttpGet]
        public ActionResult rptLicenciaFechaExpedicion(string ID_TIPO_LICENCIA, string FECHA_EXP_DESDE, string FECHA_EXP_HASTA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaFechaExpedicion.rdl";

            var IN_ID_TIPO_LICENCIA = CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey);

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_LICENCIA", Str_Value = IN_ID_TIPO_LICENCIA });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_EXP_DESDE", Str_Value = FECHA_EXP_DESDE });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_EXP_HASTA", Str_Value = FECHA_EXP_HASTA });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VerificacionDigitalizacion()
        {
            return View();
        }

        public ActionResult rptVerificacionDigitalizacion(string FechaInicio, string FechaTermino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVerificacionDigitalizacion.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_DESDE", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_HASTA", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult TramiteOnline()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptTramiteOnline(string FechaInicio, string FechaTermino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptTramiteOnline.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult VctoAptoMedicoRango()
        {
            return View();
        }


        [HttpGet]
        public ActionResult rptVctoAptoMedicoRango(string FEC_INICIO, string FEC_FIN)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVctoAptoMedicoRango.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FEC_INICIO", Str_Value = FEC_INICIO });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FEC_FIN", Str_Value = FEC_FIN });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DepuracionLegajo()
        {
            return View();
        }


        [HttpGet]
        public ActionResult rptDepuracionLegajo(string FechaInicio, string FechaTermino)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptDepuracionLegajo.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult MinisterioDefensa()
        {
            ViewBag.TipoFunciones = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            return View();
        }


        [HttpGet]
        public ActionResult rptMinisterioDefensa(string FechaInicio, string FechaTermino, int IdTipoFuncion = 0)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptMinisterioDefensa.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_FUNCION", Str_Value = IdTipoFuncion.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        /* Reporte Maya de datos */
        public ActionResult DataLicencia()
        {
            return View();
        }

        public ActionResult rptDataLicencia(int Id = 0)
        {
            List<T_GENM_REPORTE_LICENCIA> lista_T_Genm_Reporte_Licencia = new T_GENM_LICENCIA_LN().prd_reporte_data_licencia(Id);

            var libroTrabajo = new XLWorkbook();
            var hojaDataLicencia = libroTrabajo.Worksheets.Add("REGISTROS");

            hojaDataLicencia.Cell("A1").SetValue("ID_PERSONAL_AERONAUTICO");
            hojaDataLicencia.Cell("B1").SetValue("APELLIDO_PATERNO");
            hojaDataLicencia.Cell("C1").SetValue("APELLIDO_MATERNO");
            hojaDataLicencia.Cell("D1").SetValue("NOMBRES");
            hojaDataLicencia.Cell("E1").SetValue("CORREO");
            hojaDataLicencia.Cell("F1").SetValue("TIPO_DOCUMENTO");
            hojaDataLicencia.Cell("G1").SetValue("NUMERO_DOCUMENTO");
            hojaDataLicencia.Cell("H1").SetValue("NRO_LEGAJO");
            hojaDataLicencia.Cell("I1").SetValue("SEXO");
            hojaDataLicencia.Cell("J1").SetValue("ESTADO_CIVIL");
            hojaDataLicencia.Cell("K1").SetValue("TELEFONO");
            hojaDataLicencia.Cell("L1").SetValue("DIRECCION");
            hojaDataLicencia.Cell("M1").SetValue("PAIS");
            hojaDataLicencia.Cell("N1").SetValue("NACIONALIDAD");
            hojaDataLicencia.Cell("O1").SetValue("UBIGEO");
            hojaDataLicencia.Cell("P1").SetValue("NRO_LICENCIA");
            hojaDataLicencia.Cell("Q1").SetValue("LICENCIA");
            hojaDataLicencia.Cell("R1").SetValue("FECHA_EXPEDICION");
            hojaDataLicencia.Cell("S1").SetValue("FLG_CONVALIDACION_LICENCIA");
            hojaDataLicencia.Cell("T1").SetValue("NRO_LICENCIA_EXTRANJERA");
            hojaDataLicencia.Cell("U1").SetValue("ACC_EXTRANJERA");
            hojaDataLicencia.Cell("V1").SetValue("FLG_SUSPENCION");
            hojaDataLicencia.Cell("W1").SetValue("FLG_AUTORIZACION");
            hojaDataLicencia.Cell("X1").SetValue("TIPO_FUNCION");

            if (Id == 2)
            {
                hojaDataLicencia.Cell("Y1").SetValue("RAZON_SOCIAL");
                hojaDataLicencia.Cell("Z1").SetValue("FECHA_INICIO");
                hojaDataLicencia.Cell("AA1").SetValue("FECHA_TERMINO");
                hojaDataLicencia.Cell("AB1").SetValue("FLG_CONTRATO_INDETERMINADO");
                hojaDataLicencia.Cell("AC1").SetValue("TIPO_EVALUACION");
                hojaDataLicencia.Cell("AD1").SetValue("FECHA_VENCIMIENTO");
                hojaDataLicencia.Cell("AE1").SetValue("TIPO_HABILITACION");
            }

            var fila = 1;
            foreach (var t_genm_reporte_licencia in lista_T_Genm_Reporte_Licencia)
            {
                ++fila;
                hojaDataLicencia.Cell("A" + fila).SetValue(t_genm_reporte_licencia.ID_PERSONAL_AERONAUTICO);
                hojaDataLicencia.Cell("B" + fila).SetValue(t_genm_reporte_licencia.APELLIDO_PATERNO);
                hojaDataLicencia.Cell("C" + fila).SetValue(t_genm_reporte_licencia.APELLIDO_MATERNO);
                hojaDataLicencia.Cell("D" + fila).SetValue(t_genm_reporte_licencia.NOMBRES);
                hojaDataLicencia.Cell("E" + fila).SetValue(t_genm_reporte_licencia.CORREO);
                hojaDataLicencia.Cell("F" + fila).SetValue(t_genm_reporte_licencia.TIPO_DOCUMENTO);
                hojaDataLicencia.Cell("G" + fila).SetValue(t_genm_reporte_licencia.NUMERO_DOCUMENTO);
                hojaDataLicencia.Cell("H" + fila).SetValue(t_genm_reporte_licencia.NRO_LEGAJO);
                hojaDataLicencia.Cell("I" + fila).SetValue(t_genm_reporte_licencia.SEXO);
                hojaDataLicencia.Cell("J" + fila).SetValue(t_genm_reporte_licencia.ESTADO_CIVIL);
                hojaDataLicencia.Cell("K" + fila).SetValue(t_genm_reporte_licencia.TELEFONO);
                hojaDataLicencia.Cell("L" + fila).SetValue(t_genm_reporte_licencia.DIRECCION);
                hojaDataLicencia.Cell("M" + fila).SetValue(t_genm_reporte_licencia.PAIS);
                hojaDataLicencia.Cell("N" + fila).SetValue(t_genm_reporte_licencia.NACIONALIDAD);
                hojaDataLicencia.Cell("O" + fila).SetValue(t_genm_reporte_licencia.UBIGEO);
                hojaDataLicencia.Cell("P" + fila).SetValue(t_genm_reporte_licencia.NRO_LICENCIA);
                hojaDataLicencia.Cell("Q" + fila).SetValue(t_genm_reporte_licencia.LICENCIA);
                hojaDataLicencia.Cell("R" + fila).SetValue(t_genm_reporte_licencia.FECHA_EXPEDICION);
                hojaDataLicencia.Cell("S" + fila).SetValue(t_genm_reporte_licencia.FLG_CONVALIDACION_LICENCIA);
                hojaDataLicencia.Cell("T" + fila).SetValue(t_genm_reporte_licencia.NRO_LICENCIA_EXTRANJERA);
                hojaDataLicencia.Cell("U" + fila).SetValue(t_genm_reporte_licencia.ACC_EXTRANJERA);
                hojaDataLicencia.Cell("V" + fila).SetValue(t_genm_reporte_licencia.FLG_SUSPENCION);
                hojaDataLicencia.Cell("W" + fila).SetValue(t_genm_reporte_licencia.FLG_AUTORIZACION);
                hojaDataLicencia.Cell("X" + fila).SetValue(t_genm_reporte_licencia.TIPO_FUNCION);

                if (Id == 2)
                {
                    hojaDataLicencia.Cell("Y" + fila).SetValue(t_genm_reporte_licencia.RAZON_SOCIAL);
                    hojaDataLicencia.Cell("Z" + fila).SetValue(t_genm_reporte_licencia.FECHA_INICIO);
                    hojaDataLicencia.Cell("AA" + fila).SetValue(t_genm_reporte_licencia.FECHA_TERMINO);
                    hojaDataLicencia.Cell("AB" + fila).SetValue(t_genm_reporte_licencia.FLG_CONTRATO_INDETERMINADO);
                    hojaDataLicencia.Cell("AC" + fila).SetValue(t_genm_reporte_licencia.TIPO_EVALUACION);
                    hojaDataLicencia.Cell("AD" + fila).SetValue(t_genm_reporte_licencia.FECHA_VENCIMIENTO);
                    hojaDataLicencia.Cell("AE" + fila).SetValue(t_genm_reporte_licencia.TIPO_HABILITACION);
                }
            }

            using (System.IO.MemoryStream stream = new System.IO.MemoryStream())
            {
                libroTrabajo.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Grid.xlsx");
            }
        }

        [HttpGet]
        public ActionResult LicPersonalTierra()
        {
            ViewBag.ListaEvaluacionLicencia = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_Licencia();
            return View();
        }

        [HttpGet]
        public ActionResult rptVencLicPersonalTierra(string Evaluacion, string Fecha, string Ordenado)
        {
            Evaluacion = CShrapEncryption.DecryptString(Evaluacion, VariablesWeb.AuthKey);
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVenceLicPerTierra.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_EVALUACION", Str_Value = Evaluacion });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ORDER_BY", Str_Value = Ordenado });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult CompPersonalTierra()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptVencCompPersonalTierra(string TipoFecha, string Fecha)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVenceCompPerTierra.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_TIPO_FECHA", Str_Value = TipoFecha });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA", Str_Value = Fecha });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

    }
}



using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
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
    [UserSystem]
    public class PveReporteExamTeoricoController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();

            return View();
        }

        [HttpPost]
        public ActionResult RptConsultas2(V_RPT_CONSULTAS_2 v_Rpt_Consultas_2)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = v_Rpt_Consultas_2.FLG_RPT_CONSULTAS_2
                    ? "PVE_DGAC/RptConsultas2.rdl"
                    : "PVE_DGAC/RptConsultas3.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CATEGORIA_PVE", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Consultas_2.XID_CATEGORIA_PVE, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_DESDE", Str_Value = v_Rpt_Consultas_2.XFECHA_DESDE });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_HASTA", Str_Value = v_Rpt_Consultas_2.XFECHA_HASTA });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PreguntaYopcionesPorTema()
        {
            ViewBag.SelTemaPve = new T_MAE_TEMA_PVE_LN().prd_Select_Tema_Pve();

            return View();
        }

        [HttpPost]
        public ActionResult RptPreguntaYopcionesPorTema(V_RPT_PREG_OP_TEMA v_Rpt_Preg_Op_Tema)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = v_Rpt_Preg_Op_Tema.FLG_RPT_CON_RESPUESTA
                    ? "PVE_DGAC/RptPreguntaYopcionesPorTema.rdl"
                    : "PVE_DGAC/RptPreguntaYopcionesPorTemaSR.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TEMA_PVE", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Preg_Op_Tema.XID_TEMA_PVE, VariablesWeb.AuthKey) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PreguntaYopcionesPorCategoria()
        {
            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();

            return View();
        }

        [HttpPost]
        public ActionResult RptPreguntaYopcionesPorCategoria(V_RPT_PREG_OP_CATEGORIA v_Rpt_Preg_Op_Categoria)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = v_Rpt_Preg_Op_Categoria.FLG_RPT_CON_RESPUESTA
                    ? "PVE_DGAC/RptPreguntaYopcionesPorCategoria.rdl"
                    : "PVE_DGAC/RptPreguntaYopcionesPorCategoriaSR.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CATEGORIA_PVE", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Preg_Op_Categoria.XID_CATEGORIA_PVE, VariablesWeb.AuthKey) });
                
                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult TemasPorCategoria()
        {
            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();

            return View();
        }

        [HttpPost]
        public ActionResult RptTemasPorCategoria(V_RPT_TEMA_CATEGORIA v_Rpt_Preg_Op_Categoria)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptTemasPorCategoria.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CATEGORIA_PVE", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Preg_Op_Categoria.XID_CATEGORIA_PVE, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ESTADO", Str_Value = Convert.ToString(v_Rpt_Preg_Op_Categoria.ESTADO) });
                
                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Escuelas()
        {
            ViewBag.SelPersonaJuridica = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_CIAC_AOC();

            return View();
        }

        [HttpPost]
        public ActionResult RptEscuelas(V_RPT_ESCUELA v_Rpt_Escuela)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptEscuelas.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Escuela.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_DESDE", Str_Value = v_Rpt_Escuela.XFECHA_DESDE });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_HASTA", Str_Value = v_Rpt_Escuela.XFECHA_HASTA });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ESTADO", Str_Value = Convert.ToString(v_Rpt_Escuela.ESTADO) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EstadisticaAnual()
        {
            ViewBag.SelAno = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.SelMes = new T_MAE_MES_LN().prd_select_mes();

            return View();
        }

        [HttpPost]
        public ActionResult RptEstadisticaAnual(V_RPT_ESTADISTICA_ANUAL v_Rpt_Estadistica_Anual)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptEstadisticaAnual.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = v_Rpt_Estadistica_Anual.XID_ANO });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = CShrapEncryption.DecryptStringReturnNull(v_Rpt_Estadistica_Anual.XID_MES, VariablesWeb.AuthKey) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Administradores()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RptAdministradores(V_RPT_ADMINISTRADOR v_Rpt_Administrador)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptAdministradores.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_NOMBRE_COMPLETO", Str_Value = v_Rpt_Administrador.NOMBRE_COMPLETO });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_FLG_ESTADO", Str_Value = DataUtil.BoolToString(v_Rpt_Administrador.FLG_ESTADO) });
                
                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }
    }
}

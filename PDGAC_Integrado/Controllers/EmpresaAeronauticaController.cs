using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EmpresaAeronauticaController : baseController
    {
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();

            if (VariablesWeb.oT_Genm_Ea != null)
            {
                o_GENM_PERSONA_JURIDICA.RUC = VariablesWeb.oT_Genm_Ea.RUC;
                o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Ea.RAZON_SOCIAL;
            }

            return View(o_GENM_PERSONA_JURIDICA);
        }

        [UserSystem]
        public ActionResult ListarEmpresaAeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page = 0, int pageSize = 10)
        {
            Session["oT_Genm_Ea"] = o_GENM_PERSONA_JURIDICA;

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);

            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONA_JURIDICA }, JsonRequestBehavior.AllowGet);
        }

        private bool oT_Genm_Usuario(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA) 
        {
            if (!String.IsNullOrEmpty(o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA))
            {
                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

                oT_Genm_Usuario.XPERSONA_JURIDICA = o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA;
                oT_Genm_Usuario.RAZON_SOCIAL = o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL;

                Session["oT_Genm_Usuario"] = oT_Genm_Usuario;

                return true;
            }
            else
            {
                return false;
            }
        }

        [UserSystem]
        public ActionResult IndexHorasVuelo(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            if (oT_Genm_Usuario(o_GENM_PERSONA_JURIDICA))
            {
                return RedirectToAction("Index", "HorasVuelo");
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystem]
        public ActionResult CargaHorasVuelo(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            if (oT_Genm_Usuario(o_GENM_PERSONA_JURIDICA))
            {
                return RedirectToAction("CargaHorasVuelo", "HorasVuelo");
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystem]
        public ActionResult ReporteEmpresaAeronautica(string XPERSONAJURIDICA)
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_empresa_aeronautica(XPERSONAJURIDICA);

            var libroTrabajo = new XLWorkbook();
            // Hoja de horas vuelo
            var hojaHorasVuelo = libroTrabajo.Worksheets.Add("REGISTROS");
            var fechaHorasVuelo = Variables.FechaHoy;
            var titulo = o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL.ToUpper();
            var numPer = o_GENM_PERSONA_JURIDICA.l_PERSONAL_AERONAUTICO.Count();
            // Fila 2
            hojaHorasVuelo.Cell("A2").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("B2").SetValue("Empresa")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("C2").SetValue("Mes")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("D2").SetValue("Año")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            // Fila 03
            hojaHorasVuelo.Cell("A3").SetValue(o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("B3").SetValue(titulo)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("C3").SetValue(fechaHorasVuelo.Month)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("D3").SetValue(fechaHorasVuelo.Year)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            // Fila 6
            hojaHorasVuelo.Cell("A6").SetValue("Personal Aeronáutico");
            hojaHorasVuelo.Range("A6:B6").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("C6").SetValue("Fecha Registro");
            hojaHorasVuelo.Range("C6:C7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("D6").SetValue("Código Empresa");
            hojaHorasVuelo.Range("D6:D7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("E6").SetValue("Tipo de Aeronave");
            hojaHorasVuelo.Range("E6:F6").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("G6").SetValue("Función");
            hojaHorasVuelo.Range("G6:H6").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("I6").SetValue("# Horas");
            hojaHorasVuelo.Range("I6:I7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("J6").SetValue("IFR");
            hojaHorasVuelo.Range("J6:J7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("K6").SetValue("Nocturno");
            hojaHorasVuelo.Range("K6:K7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("L6").SetValue("Diurno");
            hojaHorasVuelo.Range("L6:L7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("M6").SetValue("Instructor");
            hojaHorasVuelo.Range("M6:M7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("N6").SetValue("Internacional");
            hojaHorasVuelo.Range("N6:N7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("O6").SetValue("Horas Reforzadas");
            hojaHorasVuelo.Range("O6:O7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("P6").SetValue("Total");
            hojaHorasVuelo.Range("P6:P7").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            // Fila 7
            hojaHorasVuelo.Cell("A7").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("B7").SetValue("Apellidos / Nombres")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("E7").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("F7").SetValue("Descripción")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("G7").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasVuelo.Cell("H7").SetValue("Descripción")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            // Fila 8
            hojaHorasVuelo.Cell("A8").SetValue("COD_PER")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("B8").SetValue("APE_NOM")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("C8").SetValue("F_REGIS")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("D8").SetValue("ID_EMP")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("E8").SetValue("ID_AERO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("F8").SetValue("AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("G8").SetValue("ID_TRIPU")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("H8").SetValue("DESC_TRIPU")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("I8").SetValue("HORAH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("J8").SetValue("IFRH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("K8").SetValue("NOCH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("L8").SetValue("DIUH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("M8").SetValue("INSTRUH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("N8").SetValue("INTERH")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("O8").SetValue("TRIP_REFOR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasVuelo.Cell("P8").SetValue("TOTAL")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasVuelo.Column(2).AdjustToContents();
            hojaHorasVuelo.Column(3).AdjustToContents();
            hojaHorasVuelo.Column(4).AdjustToContents();
            hojaHorasVuelo.Column(6).AdjustToContents();
            hojaHorasVuelo.Column(8).AdjustToContents();
            hojaHorasVuelo.Range("A8:P8").SetAutoFilter();

            hojaHorasVuelo.Cell("A2").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasVuelo.Cell("A7").Comment.AddText("DIGITAR EL CÓDIGO  CORRESPONDIENTE SEGÚN LA TABLA DE LA HOJA - PARAMETROS");
            hojaHorasVuelo.Cell("C6").Comment.AddText("FECHA DE REPORTE");
            hojaHorasVuelo.Cell("D6").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasVuelo.Cell("E7").Comment.AddText("DIGITAR EL CÓDIGO  CORRESPONDIENTE SEGÚN LA TABLA DE LA HOJA - PARAMETROS");
            hojaHorasVuelo.Cell("G7").Comment.AddText("DIGITAR EL CÓDIGO  CORRESPONDIENTE SEGÚN LA TABLA DE LA HOJA - PARAMETROS");

            hojaHorasVuelo.Range("C9:C" + numPer).SetDataType(XLCellValues.DateTime);
            hojaHorasVuelo.Range("I9:P" + numPer).SetDataType(XLCellValues.Text);

            int fila = 0;
            // Hoja de parametros
            var hojaParametros = libroTrabajo.Worksheets.Add("PARAMETROS"); 
            // Fila 1: Cabecera de parametros
            hojaParametros.Cell("A1").Value = "PERSONAL";
            hojaParametros.Range("A1:B1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("C1").Value = "AERONAVES";
            hojaParametros.Range("C1:D1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Orange)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("E1").Value = "FUNCIONES";
            hojaParametros.Range("E1:F1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Green)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("G1").Value = "MESES";
            hojaParametros.Range("G1:H1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.SkyBlue)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            // Fila 2: Cabecera de parametros
            hojaParametros.Cell("A2").SetValue("Código")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("B2").SetValue("Nombre").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("C2").SetValue("Código").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("D2").SetValue("Descripción")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("E2").SetValue("Código").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("F2").SetValue("Descripción")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("G2").SetValue("Código").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("H2").SetValue("Nombre")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            // Columna 1: Código de personal
            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_PERSONAL_AERONAUTICO)
            {
                ++fila;
                hojaParametros.Cell("A" + fila).SetValue(item.ID_PERSONAL_AERONAUTICO)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("B" + fila).SetValue(item.NOMBRE_COMPLETO)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_TIPO_AERONAVE_MODELO)
            {
                ++fila;
                hojaParametros.Cell("C" + fila).SetValue(item.ID_TIPO_AERONAVE_MODELO)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("D" + fila).SetValue(item.DESCRIPCION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_TIPO_TRIPULACION)
            {
                ++fila;
                hojaParametros.Cell("E" + fila).SetValue(item.ID_TRIPULACION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("F" + fila).SetValue(item.DESCRIPCION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_MES)
            {
                ++fila;
                hojaParametros.Cell("G" + fila).SetValue(item.ID_MES)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("H" + fila).SetValue(item.DESCRIPCION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            hojaParametros.Column(2).AdjustToContents();
            hojaParametros.Column(4).AdjustToContents();
            hojaParametros.Column(6).AdjustToContents();
            hojaParametros.Column(8).AdjustToContents();

            using (MemoryStream stream = new MemoryStream())
            {
                libroTrabajo.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL + ".xlsx");
            }
        }

        [UserSystem]
        public ActionResult ModeloTipoAeronave(string XPERSONAJURIDICA)
        {
            T_GEND_TP_AERO_PERSONA_JUR o_T_GEND_TP_AERO_PERSONA_JUR = new T_GEND_TP_AERO_PERSONA_JUR();
            o_T_GEND_TP_AERO_PERSONA_JUR.XID_PERSONA_JURIDICA = XPERSONAJURIDICA;
            ViewBag.ListarTipoModelo = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_aeronave_modelo();
            return PartialView("AgregarModeloAeronave", o_T_GEND_TP_AERO_PERSONA_JUR);
        }

        [UserSystem]
        public ActionResult ListarTipoModelo(string objPersonaJuridica, int page = 0, int pageSize = 10)
        {
            List<T_GEND_TP_AERO_PERSONA_JUR> l_GENM_TP_AERO_PERSONA_JUR = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_pag_tipo_aeronave_pj(objPersonaJuridica, page, pageSize);

            pageSize = l_GENM_TP_AERO_PERSONA_JUR.Count == 0 ? 0 : l_GENM_TP_AERO_PERSONA_JUR[0].TotalVirtual;

            return Json(new { pageSize = pageSize, l_GENM_TP_AERO_PERSONA_JUR = l_GENM_TP_AERO_PERSONA_JUR }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveAddModeloAeronave(T_GEND_TP_AERO_PERSONA_JUR objModelo )
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objModelo.FEC_REG = DateTime.Now;

                if (DataUtil.NullString(objModelo.XID_TP_AERO_PERSONA_JUR).Trim().Equals(string.Empty))
                {
                    objModelo.FEC_REG = Variables.FechaHoy;
                    objModelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objModelo.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_inserta_Tipo_Modelo_PJ(objModelo);
                    
                }
                else
                {
                    objModelo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objModelo.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_Eliminar_Tipo_Modelo_PJ(objModelo);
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

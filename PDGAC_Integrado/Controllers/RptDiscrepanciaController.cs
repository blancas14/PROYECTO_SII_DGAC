using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class RptDiscrepanciaController : baseController
    {

        [HttpGet]
        public ActionResult Index()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();
            var nav = (int)EnumCoordinacionTecnica.NavegacionAerea;
            string coord_nav = CShrapEncryption.EncryptString(nav.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_nav).ToList();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_nav;
            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();            
            return View(o_BEReporteVigilancia);
        }

        public ActionResult VerDiscrepancia(T_GENM_PLAN_VIGILANCIA_DS o_Datos)
        {

            T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Datos);

            return PartialView("_VerDiscrepancia", o_Vigilancia);
        }

        [HttpGet]
        public ActionResult IndexAga()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();
            var aga = (int)EnumCoordinacionTecnica.Aerodromos;
            string coord_aga = CShrapEncryption.EncryptString(aga.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_aga).ToList();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_aga;
            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();
            return View(o_BEReporteVigilancia);
        }

        public ActionResult VerDiscrepanciaAga(T_GENM_PLAN_VIGILANCIA_DS o_Datos)
        {

            T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Datos);

            return PartialView("_VerDiscrepanciaAga", o_Vigilancia);
        }

        [HttpGet]
        public ActionResult IndexAvsec()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();
            var avsec = (int)EnumCoordinacionTecnica.AVSEC;
            string coord_avsec = CShrapEncryption.EncryptString(avsec.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_avsec).ToList();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_avsec;
            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();
            return View(o_BEReporteVigilancia);
        }

        public ActionResult VerDiscrepanciaAvsec(T_GENM_PLAN_VIGILANCIA_DS o_Datos)
        {

            T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Datos);

            return PartialView("_VerDiscrepanciaAvsec", o_Vigilancia);
        }

        public ActionResult DescargarNotificacionNav(string Id_Plan_Vigilancia_DS, string Id_Estado)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Discrepancias NAV";

            try
            {
                T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS();
                o_Vigilancia.XID_PLAN_VIGILANCIA_DS = Id_Plan_Vigilancia_DS;
                o_Vigilancia.XID_ESTADO_PLANVIGILANCIA_DS = Id_Estado;
                o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Vigilancia);

               
                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Discrepancia NAV");

                var fila = 3;

                HojaData.Row(fila).Height = 30;

                HojaData.Cell("A" + fila).SetValue("Plan de Vigilancia - " + o_Vigilancia.l_Plan_Vigilancia[0].XID_DIRECCION_COORDINACION + " " + o_Vigilancia.l_Plan_Vigilancia[0].DESCRIPCION_ANO);
                HojaData.Range("A" + fila + ":R" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)                                  
                                  .Font.SetBold(true)
                                  ;

                

                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("Nº INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("B" + fila).SetValue("PLAN DE VIGILANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("C" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("TIPO ACTIVIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("GIRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("AERÓDROMO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("CIUDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("I" + fila).SetValue("OACI").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("J" + fila).SetValue("TIPO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("K" + fila).SetValue("FECHA INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("ESTADO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("M" + fila).SetValue("USUARIO REGISTRÓ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("N" + fila).SetValue("NÚMERO OFICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                
                HojaData.Cell("O" + fila).SetValue("DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("P" + fila).SetValue("CRITICIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("FECHA VENCIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("R" + fila).SetValue("ESTADO DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                string color = "";
                foreach (var item in o_Vigilancia.l_T_Genm_Inspeccion)
                {
                    ++fila;
                    HojaData.Row(fila).Height = 25;

                    color = (item.ITEM % 2 == 0) ? "#F1EED8" : "#FFFFFF";

                    HojaData.Cell("A" + fila).SetValue(item.ID_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.DES_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.DES_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.XTIPO_ACTIVIDAD_DS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DES_RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.XGIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.DES_AER_NAV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.XCIUDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("I" + fila).SetValue(item.DES_OACI_NAV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.DES_TIPO_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    
                    HojaData.Cell("K" + fila).SetValue(item.XFECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("L" + fila).SetValue(item.DESC_SATISFACTORIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.USUARIO_REGISTRA_INSP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("N" + fila).SetValue(item.NUM_OFI_PV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    
                    HojaData.Cell("O" + fila).SetValue(item.OBSERVACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("P" + fila).SetValue(item.DESC_CRITICIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Q" + fila).SetValue(item.FECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("R" + fila).SetValue(item.DESC_ESTADO_DIS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    

                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();
                HojaData.Column(21).AdjustToContents();
                HojaData.Column(22).AdjustToContents();
                HojaData.Column(23).AdjustToContents();
                HojaData.Column(24).AdjustToContents();
                HojaData.Column(25).AdjustToContents();
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();
                HojaData.Column(32).AdjustToContents();
                HojaData.Column(33).AdjustToContents();
                HojaData.Column(34).AdjustToContents();
                HojaData.Column(35).AdjustToContents();
                HojaData.Column(36).AdjustToContents();
                HojaData.Column(37).AdjustToContents();
                HojaData.Column(38).AdjustToContents();
                HojaData.Column(39).AdjustToContents();

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        public ActionResult DescargarDiscrepanciaAga(string Id_Plan_Vigilancia_DS, string Id_Estado)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Discrepancias AGA";

            try
            {
                T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS();
                o_Vigilancia.XID_PLAN_VIGILANCIA_DS = Id_Plan_Vigilancia_DS;
                o_Vigilancia.XID_ESTADO_PLANVIGILANCIA_DS = Id_Estado;
                o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Vigilancia);


                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Discrepancia AGA");

                var fila = 3;

                HojaData.Row(fila).Height = 30;

                HojaData.Cell("A" + fila).SetValue("Plan de Vigilancia - " + o_Vigilancia.l_Plan_Vigilancia[0].XID_DIRECCION_COORDINACION + " " + o_Vigilancia.l_Plan_Vigilancia[0].DESCRIPCION_ANO);
                HojaData.Range("A" + fila + ":R" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true)
                                  ;



                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("Nº INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("B" + fila).SetValue("PLAN DE VIGILANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("C" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("TIPO ACTIVIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("GIRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("HABILITACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("AERÓDROMO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("I" + fila).SetValue("CIUDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("J" + fila).SetValue("OACI").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("K" + fila).SetValue("TIPO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("FECHA INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("M" + fila).SetValue("ESTADO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("N" + fila).SetValue("USUARIO REGISTRÓ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("O" + fila).SetValue("NÚMERO OFICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaData.Cell("P" + fila).SetValue("DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("CRITICIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("R" + fila).SetValue("FECHA VENCIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("S" + fila).SetValue("ESTADO DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                string color = "";
                foreach (var item in o_Vigilancia.l_T_Genm_Inspeccion)
                {
                    ++fila;
                    HojaData.Row(fila).Height = 25;

                    color = (item.ITEM % 2 == 0) ? "#F1EED8" : "#FFFFFF";

                    HojaData.Cell("A" + fila).SetValue(item.ID_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.DES_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.DES_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.XTIPO_ACTIVIDAD_DS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DES_RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.XGIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.XHABILITACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.DES_AER_NAV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("I" + fila).SetValue(item.XCIUDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.DES_OACI_NAV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("K" + fila).SetValue(item.DES_TIPO_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("L" + fila).SetValue(item.XFECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.DESC_SATISFACTORIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("N" + fila).SetValue(item.USUARIO_REGISTRA_INSP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("O" + fila).SetValue(item.NUM_OFI_PV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("P" + fila).SetValue(item.OBSERVACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Q" + fila).SetValue(item.DESC_CRITICIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("R" + fila).SetValue(item.FECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("S" + fila).SetValue(item.DESC_ESTADO_DIS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();
                HojaData.Column(21).AdjustToContents();
                HojaData.Column(22).AdjustToContents();
                HojaData.Column(23).AdjustToContents();
                HojaData.Column(24).AdjustToContents();
                HojaData.Column(25).AdjustToContents();
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();
                HojaData.Column(32).AdjustToContents();
                HojaData.Column(33).AdjustToContents();
                HojaData.Column(34).AdjustToContents();
                HojaData.Column(35).AdjustToContents();
                HojaData.Column(36).AdjustToContents();
                HojaData.Column(37).AdjustToContents();
                HojaData.Column(38).AdjustToContents();
                HojaData.Column(39).AdjustToContents();

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        public ActionResult DescargarDiscrepanciaAvsec(string Id_Plan_Vigilancia_DS, string Id_Estado)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Discrepancias AVSEC";

            try
            {
                T_GENM_PLAN_VIGILANCIA_DS o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS();
                o_Vigilancia.XID_PLAN_VIGILANCIA_DS = Id_Plan_Vigilancia_DS;
                o_Vigilancia.XID_ESTADO_PLANVIGILANCIA_DS = Id_Estado;
                o_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_discrepancia_nav(o_Vigilancia);


                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Discrepancia AVSEC");

                var fila = 3;

                HojaData.Row(fila).Height = 30;

                HojaData.Cell("A" + fila).SetValue("Plan de Vigilancia - " + o_Vigilancia.l_Plan_Vigilancia[0].XID_DIRECCION_COORDINACION + " " + o_Vigilancia.l_Plan_Vigilancia[0].DESCRIPCION_ANO);
                HojaData.Range("A" + fila + ":Q" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true)
                                  ;



                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("Nº INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("B" + fila).SetValue("PLAN DE VIGILANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("C" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("TIPO ACTIVIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("CIUDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("GIRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("HABILITACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                HojaData.Cell("I" + fila).SetValue("TIPO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("J" + fila).SetValue("FECHA INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("K" + fila).SetValue("ESTADO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("USUARIO REGISTRÓ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("M" + fila).SetValue("NÚMERO OFICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaData.Cell("N" + fila).SetValue("DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("O" + fila).SetValue("CRITICIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("P" + fila).SetValue("FECHA VENCIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("ESTADO DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                string color = "";
                foreach (var item in o_Vigilancia.l_T_Genm_Inspeccion)
                {
                    ++fila;
                    HojaData.Row(fila).Height = 25;

                    color = (item.ITEM % 2 == 0) ? "#F1EED8" : "#FFFFFF";

                    HojaData.Cell("A" + fila).SetValue(item.ID_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.DES_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.DES_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.XTIPO_ACTIVIDAD_DS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DESC_CIUDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.DES_RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.XGIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.XHABILITACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);                    

                    HojaData.Cell("I" + fila).SetValue(item.DES_TIPO_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.XFECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("K" + fila).SetValue(item.DESC_SATISFACTORIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("L" + fila).SetValue(item.USUARIO_REGISTRA_INSP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.NUM_OFI_PV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("N" + fila).SetValue(item.OBSERVACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("O" + fila).SetValue(item.DESC_CRITICIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("P" + fila).SetValue(item.FECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Q" + fila).SetValue(item.DESC_ESTADO_DIS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();
                HojaData.Column(21).AdjustToContents();
                HojaData.Column(22).AdjustToContents();
                HojaData.Column(23).AdjustToContents();
                HojaData.Column(24).AdjustToContents();
                HojaData.Column(25).AdjustToContents();
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();
                HojaData.Column(32).AdjustToContents();
                HojaData.Column(33).AdjustToContents();
                HojaData.Column(34).AdjustToContents();
                HojaData.Column(35).AdjustToContents();
                HojaData.Column(36).AdjustToContents();
                HojaData.Column(37).AdjustToContents();
                HojaData.Column(38).AdjustToContents();
                HojaData.Column(39).AdjustToContents();

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

    }
}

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
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    
    public class GraficoController : baseController
    {
        [UserSystem]
        public ActionResult Index()
        {
            
            return View();
        }

        [UserSystem]
        public ActionResult GraficoPV()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            
            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            T_MAE_MES o_mes = new T_MAE_MES();
            o_mes.ID_MES = 0;
            o_mes.DESCRIPCION = "TODOS";
            o_BEReporteVigilancia.l_T_Mae_Mes.Add(o_mes);

            o_BEReporteVigilancia.l_T_Mae_Mes = o_BEReporteVigilancia.l_T_Mae_Mes.OrderBy(p => p.ID_MES).ToList();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        public ActionResult GraficoPVUser()
        {
            int coordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();

            int count = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.ID_COORDINACION_TECNICA == coordinacion_tecnica).Count();

            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = count == 0 ? t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica : t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.ID_COORDINACION_TECNICA == coordinacion_tecnica).ToList();

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            T_MAE_MES o_mes = new T_MAE_MES();
            o_mes.ID_MES = 0;
            o_mes.DESCRIPCION = "TODOS";
            o_BEReporteVigilancia.l_T_Mae_Mes.Add(o_mes);

            o_BEReporteVigilancia.l_T_Mae_Mes = o_BEReporteVigilancia.l_T_Mae_Mes.OrderBy(p => p.ID_MES).ToList();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        public ActionResult Reporte(string Id_CT, string In_Id_Plan_Vigilancia, string In_Id_Mes)
        {
            T_GENM_PLAN_VIGILANCIA_DS o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS();
            
            int Id_Coordinacion = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_CT, VariablesWeb.AuthKey));

            if (Id_Coordinacion == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion == (int)EnumCoordinacionTecnica.Aerodromos)
            {
                o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_air_ope_pv(Id_CT, In_Id_Plan_Vigilancia, In_Id_Mes);
            }            
            else
            {
                o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_nav_avsec_pv(Id_CT, In_Id_Plan_Vigilancia, In_Id_Mes);
            }

            o_Grafico.XFECHA_LIMITE_MODIFICACION = Variables.FechaHoy.ToString("dd/MM/yyyy");

            return PartialView("_Reporte1", o_Grafico);
        }


        [UserSystem]
        public ActionResult ExportarPV(string Id_CT, string Id_Pla_Vigilancia_DS, string Id_Mes)
        {
            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Plan Vigilancia";

            try
            {
                T_GENM_PLAN_VIGILANCIA_DS o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS();

                int Id_Coordinacion = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_CT, VariablesWeb.AuthKey));

                if (Id_Coordinacion == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_air_ope_pv(Id_CT, Id_Pla_Vigilancia_DS, Id_Mes);
                }
                else
                {
                    o_Grafico = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_nav_avsec_pv(Id_CT, Id_Pla_Vigilancia_DS, Id_Mes);
                }
                
                var HojaData = HojaExcel.Worksheets.Add("Gráfico");

                var fila = 3;

                HojaData.Cell("A" + fila).SetValue(o_Grafico.DES_CT);
                HojaData.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  //.Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontSize(14)
                                  .Font.SetBold(true);
                                  //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Row(fila).Height = 33;

                HojaData.Cell("A" + fila).SetValue("DIM_ADMINISTRADO.NOMBRE_COMPLETO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue("Planificadas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("C" + fila).SetValue("Insp. Cumplidas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("Insp. Por Cumplir").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("% Cumplida").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("%por cumplir").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("Insp. No Programadas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("Plan.+No prog").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                int Total_Planficado = 0;
                int Total_Cumplido = 0;
                int Total_Por_Cumplir = 0;
                string Total_Porcentaje_Cumplir = "";
                string Total_Porcentaje_Por_Cumplir = "";
                int Total_No_Programado = 0;
                int Total_Planficado_No_Programado = 0;

                string color_fila = "";

                foreach (var item in o_Grafico.l_BEGrafico)
                {
                    ++fila;

                    color_fila = (fila % 2) == 0 ? "#DCE6F1" : "#B8CCE4";
                    Total_Planficado += item.PLANIFICADA;
                    Total_Cumplido += item.CUMPLIDO;
                    Total_Por_Cumplir += item.POR_CUMPLIR;
                    Total_No_Programado += item.NO_PROGRAMADO;
                    Total_Planficado_No_Programado += item.PLANIFI_NO_PROGRAMADO;

                    HojaData.Cell("A" + fila).SetValue(item.NOMBRE_INSPECTOR).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.PLANIFICADA).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.CUMPLIDO).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.POR_CUMPLIR).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.PORCENTAJE_CUMPLIDO).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.PORCENTAJE_POR_CUMPLIR).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.NO_PROGRAMADO).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.PLANIFI_NO_PROGRAMADO).Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_fila))
                                      .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                      .Font.SetFontSize(12)
                                      .Font.SetBold(true)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                double porcentaje_cumplido = ((Total_Cumplido > 0) ? ((double)Total_Cumplido / (double)Total_Planficado) : 0);
                double porcentaje_no_cumplido = ((Total_Cumplido > 0) ? ((double)Total_Por_Cumplir / (double)Total_Planficado) : 0);


                Total_Porcentaje_Cumplir = (porcentaje_cumplido > 0) ? (Math.Truncate(porcentaje_cumplido * 100).ToString() + "%") : "0%";
                Total_Porcentaje_Por_Cumplir = (porcentaje_no_cumplido > 0) ? (Math.Truncate(porcentaje_no_cumplido * 100).ToString() + "%") : "100%";
                
                ++fila;

                HojaData.Cell("A" + fila).SetValue("TOTAL").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Planficado).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("C" + fila).SetValue(Total_Cumplido).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue(Total_Por_Cumplir).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue(Total_Porcentaje_Cumplir).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue(Total_Porcentaje_Por_Cumplir).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue(Total_No_Programado).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue(Total_Planficado_No_Programado).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                ++fila;
                ++fila;

                string Total_Porcentaje_Insp_Dis_Cumplido = "";
                string Total_Porcentaje_Insp_Dis_No_Cumplido = "";

                double porcentaje_insp_dis_cumplido = ((o_Grafico.TOTAL_INSP_CON_DIS > 0) ? ((double)o_Grafico.TOTAL_INSP_CON_DIS / (double)(o_Grafico.TOTAL_INSP_CON_DIS + o_Grafico.TOTAL_INSP_SIN_DIS)) : 0);
                double porcentaje_insp_dis_no_cumplido = ((o_Grafico.TOTAL_INSP_SIN_DIS > 0) ? ((double)o_Grafico.TOTAL_INSP_SIN_DIS / (double)(o_Grafico.TOTAL_INSP_CON_DIS + o_Grafico.TOTAL_INSP_SIN_DIS)) : 0);


                Total_Porcentaje_Insp_Dis_Cumplido = (porcentaje_insp_dis_cumplido > 0) ? (Math.Round(porcentaje_insp_dis_cumplido * 100).ToString() + "%") : "0%";
                Total_Porcentaje_Insp_Dis_No_Cumplido = (porcentaje_insp_dis_no_cumplido > 0) ? (Math.Round(porcentaje_insp_dis_no_cumplido * 100).ToString() + "%") : "0%";


                HojaData.Cell("A" + fila).SetValue("# Inspec. con disccrepancias").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(o_Grafico.TOTAL_INSP_CON_DIS).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("# Inspec. sin disccrepancias").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(o_Grafico.TOTAL_INSP_SIN_DIS).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("% Inspec. con disccrepancias").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Porcentaje_Insp_Dis_Cumplido).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("% Inspec. sin disccrepancias").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Porcentaje_Insp_Dis_No_Cumplido).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Insp. Cumplidas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Cumplido).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("Insp. Por Cumplir").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Por_Cumplir).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("Insp. No Programadas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_No_Programado).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Cell("A" + fila).SetValue("Plan.+No prog").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#4F81BD"))
                                  .Font.SetFontColor(XLColor.FromHtml("#FFFFFF"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("B" + fila).SetValue(Total_Planficado_No_Programado).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#000000"))
                                  .Font.SetFontSize(12)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaData.Range("D23:E23").Merge();
                HojaData.Range("D24:E24").Merge();

                HojaData.Range("D23:E23").SetValue("# Inspecciones Planificadas").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D24:E24").SetValue(o_Grafico.PLANIFICADO_TOTAL).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G23:H23").Merge();
                HojaData.Range("G24:H24").Merge();

                HojaData.Range("G23:H23").SetValue("# Inspecciones Planif. cumplidas").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#77933C"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G24:H24").SetValue(o_Grafico.CUMPLIDO_TOTAL).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#77933C"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D26:E26").Merge();
                HojaData.Range("D27:E27").Merge();

                HojaData.Range("D26:E26").SetValue("# Inspecciones por cumplir").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#CC9900"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D27:E27").SetValue(o_Grafico.POR_CUMPLIR_TOTAL).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#CC9900"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G26:H26").Merge();
                HojaData.Range("G27:H27").Merge();

                HojaData.Range("G26:H26").SetValue("# Inspecciones No programadas").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G27:H27").SetValue(o_Grafico.NO_PROGRAMADAS_TOTAL).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D29:E29").Merge();
                HojaData.Range("D30:E30").Merge();

                HojaData.Range("D29:E29").SetValue("% Inspec. planificadas por cumplir").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#C0504D"));

                HojaData.Range("D30:E30").SetValue(o_Grafico.PORC_PLANIFICADA_POR_CUMPLIR).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#C0504D"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#C0504D"));

                HojaData.Range("G29:H29").Merge();
                HojaData.Range("G30:H30").Merge();

                HojaData.Range("G29:H29").SetValue("% Inspec. Planif. cumplidas").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G30:H30").SetValue(o_Grafico.PORC_PLANIFICADA_CUMPLIDO).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D32:E32").Merge();
                HojaData.Range("D33:E33").Merge();

                HojaData.Range("D32:E32").SetValue("# Inspec. Planificadas Cumplidas + No program").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#604A7B"));

                HojaData.Range("D33:E33").SetValue(o_Grafico.CUMPLIDO_NO_PROGRAMADAS_TOTAL).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#604A7B"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#604A7B")); ;

                HojaData.Range("G32:H32").Merge();
                HojaData.Range("G33:H33").Merge();

                HojaData.Range("G32:H32").SetValue("# Inspecciones con discrepancias / sin discrepancias").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("G33:H33").SetValue(o_Grafico.TOTAL_INSP_CON_DIS).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));

                HojaData.Range("D35:E35").Merge();
                HojaData.Range("D36:E36").Merge();

                HojaData.Range("D35:E35").SetValue("% Inspecciones con discrepancias / sin discrepancias").Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetTopBorder(XLBorderStyleValues.Thick)
                                        .Border.SetTopBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));


                HojaData.Range("D36:E36").SetValue(o_Grafico.PORC_INSP_SIN_DIS).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Font.SetFontSize(12)
                                        .Font.SetBold(true)
                                        .Font.SetFontColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thick)
                                        .Border.SetBottomBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thick)
                                        .Border.SetLeftBorderColor(XLColor.FromHtml("#4F81BD"))
                                        .Border.SetRightBorder(XLBorderStyleValues.Thick)
                                        .Border.SetRightBorderColor(XLColor.FromHtml("#4F81BD"));


                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();

            }
            catch { }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }
    }
}

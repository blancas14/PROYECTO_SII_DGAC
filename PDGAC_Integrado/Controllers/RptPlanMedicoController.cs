using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class RptPlanMedicoController : baseController
    {
        
        public ActionResult Index()
        {
            int coordinacion_tecnica = (int)EnumCoordinacionTecnica.Operaciones;
            T_GENM_PLAN_MEDICO o_Plan = new T_GENM_PLAN_MEDICO();
            o_Plan.l_T_Plan_Medico = new T_GENM_PLAN_MEDICO_LN().prd_pag_plan_medico(coordinacion_tecnica, 1, 100);
            
            return View(o_Plan);
        }

        [UserSystem]
        public ActionResult rptExcelPlanMedico(string Index)
        {
           var HojaExcel = new XLWorkbook();
            var name_excel = "Plan Anual Médico";


            string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
           string[] Celda_Excel = new string[100];

           int fila = 0;
           int columna = 0;
           int puntero_alfabeth = 0;

            #region Generamos_Celdas_Alfabeto - EXCEL
            /*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            int cont_vector = 0;
           int pos = 0;
           for (int i = 0; i <= Alfabeto.Length; i++)
           {
               if (cont_vector >= Alfabeto.Length)
               {
                   if (i == Alfabeto.Length)
                   {
                       i = 0;
                       Celda_Excel[cont_vector] = Celda_Excel[pos].ToString() + Alfabeto.Substring(i, 1);
                       pos++;
                   }
                   else
                       Celda_Excel[cont_vector] = Celda_Excel[pos - 1].ToString() + Alfabeto.Substring(i, 1);
               }
               else
                   Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

               if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
               else break;
           }

           #endregion           

            try
            {
                T_GENM_PLAN_MEDICO o_Plan = new T_GENM_PLAN_MEDICO();
                o_Plan.XID_PLAN_MEDICO = Index;

                o_Plan = new T_GENM_PLAN_MEDICO_LN().prd_rpt_plan_medico(o_Plan);

                var HojaData = HojaExcel.Worksheets.Add("Plan Anual " + o_Plan.DESCRIPCION_ANO);

                //Imagen
                AddImage(HojaExcel, HojaData.Name, 1, 1);

                HojaData.Cell("A5").SetValue("PLANIFICACIÓN ANUAL MÉDICO - " + o_Plan.DESCRIPCION_ANO);
                HojaData.Range("A5:AB6").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Font.SetFontColor(XLColor.FromHtml("#244062"))
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("A7").SetValue("Empresa");
                HojaData.Column(1).AdjustToContents();
                HojaData.Range("A7:A8").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("B7").SetValue("Tipo de Inspección");
                HojaData.Column(2).AdjustToContents();
                HojaData.Range("B7:B8").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                
                columna = 7;
                puntero_alfabeth = 1;

                foreach (T_MAE_MES o_Mes in o_Plan.l_T_Mae_Mes)
                {
                    HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue(o_Mes.DESCRIPCION);

                    HojaData.Range(Celda_Excel[puntero_alfabeth + 1] + columna.ToString() + ":" + Celda_Excel[puntero_alfabeth + 2] + columna.ToString()).Merge()
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                        .Font.SetBold(true)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    puntero_alfabeth = puntero_alfabeth + 2;
                }
                HojaData.Cell("AA7").SetValue("TOTAL");
                HojaData.Range("AA7:AB7").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                   .Font.SetBold(true)
                                   .Font.SetFontColor(XLColor.FromHtml("#0000FF"))
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                   .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                columna = 8;
                puntero_alfabeth = 1;
                foreach (T_MAE_MES o_Mes in o_Plan.l_T_Mae_Mes)
                {
                    HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue("P")
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                        .Font.SetBold(true)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    
                    puntero_alfabeth = puntero_alfabeth + 1;

                    HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue("C")
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                        .Font.SetBold(true)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    puntero_alfabeth = puntero_alfabeth + 1;

                }

                HojaData.Cell("AA8").SetValue("P").Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                   .Font.SetBold(true)
                                   .Font.SetFontColor(XLColor.FromHtml("#FF0000"))
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                   .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("AB8").SetValue("C").Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                   .Font.SetBold(true)
                                   .Font.SetFontColor(XLColor.FromHtml("#008000"))
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                   .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                fila = 9;
                columna = 1;
                foreach (BEPlanMeses item in o_Plan.l_BE_Plan_Meses)
                {
                    var properties = item.GetType().GetProperties();

                    foreach (var property in properties)
                    {
                        string cellAddress = GetCellAddress(columna, fila);
                        object value = property.GetValue(item);

                        var cell = HojaData.Cell(cellAddress);
                        cell.Value = value;

                        if (property.PropertyType == typeof(int))
                        {
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }

                        if (property.Name == "TOTAL_P")
                        {
                            cell.Style.Font.FontColor = XLColor.FromHtml("#FF0000"); 
                        }

                        if (property.Name == "TOTAL_C")
                        {
                            cell.Style.Font.FontColor = XLColor.FromHtml("#008000");
                        }

                        cell.Style
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                        

                        // Avanza a la siguiente columna
                        columna++;
                    }

                    // Reinicia la columna y avanza a la siguiente fila
                    columna = 1;
                    fila++;
                }

                var sumaFila = fila; 
                var sumaColumna = 3; 

                HojaData.Cell("B" + fila).SetValue("TOTAL")
                    .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                        .Font.SetBold(true)
                        .Font.SetFontColor(XLColor.FromHtml("#0000FF"))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                foreach (var property in o_Plan.l_BE_Plan_Meses.First().GetType().GetProperties())
                {
                    if (property.PropertyType == typeof(int))
                    {
                        var suma = o_Plan.l_BE_Plan_Meses.Sum(item => (int)property.GetValue(item));
                        var cellAddress = GetCellAddress(sumaColumna, sumaFila);

                        var cell = HojaData.Cell(cellAddress);
                        cell.Value = suma;

                        if (property.Name == "TOTAL_P")
                        {
                            cell.Style.Font.FontColor = XLColor.FromHtml("#FF0000");
                        }

                        if (property.Name == "TOTAL_C")
                        {
                            cell.Style.Font.FontColor = XLColor.FromHtml("#008000");
                        }

                        cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                        
                        sumaColumna++;
                    }
                }



                HojaData.Range("A1:AB300").Style.Font.FontName = "Arial";
                HojaData.Range("A4:AB6").Style.Font.FontSize = 14;
                HojaData.Range("A7:AC300").Style.Font.FontSize = 10;

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();

                HojaData.SheetView.FreezeRows(8);
                HojaData.SheetView.FreezeColumns(2);

            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }



            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult rptExcelInspeccion(string Index)
        {
            var HojaExcel = new XLWorkbook();
            var name_excel = "Inspecciones Plan Médico";

            
            int fila = 0;

           
            try
            {
                T_GENM_PLAN_MEDICO o_Plan = new T_GENM_PLAN_MEDICO();
                o_Plan.XID_PLAN_MEDICO = Index;

                o_Plan = new T_GENM_PLAN_MEDICO_LN().prd_rpt_discrepancia_medico(o_Plan);

                var HojaData = HojaExcel.Worksheets.Add("Plan Anual " + o_Plan.DESCRIPCION_ANO);

                //Imagen
                AddImage(HojaExcel, HojaData.Name, 1, 1);

                fila = 4;

                HojaData.Cell("A" + fila).SetValue("REGISTRO DE INSPECCIONES DEL AÑO " + o_Plan.DESCRIPCION_ANO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                
                                  .Font.SetBold(true);

                HojaData.Range("A" + fila + ":Q" + fila).Merge();

                ++fila;
                ++fila;
                
                HojaData.Cell("A" + fila).SetValue("AÑO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("B" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("C" + fila).SetValue("TIPO ACTIVIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                
                HojaData.Cell("E" + fila).SetValue("TIPO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

               
                HojaData.Cell("F" + fila).SetValue("AERÓDORMO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("G" + fila).SetValue("FECHA INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("H" + fila).SetValue("ESTADO INSPECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("I" + fila).SetValue("NÚMERO OFICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("J" + fila).SetValue("FECHA OFICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("K" + fila).SetValue("FECHA VENCIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("L" + fila).SetValue("OBSERVACIÓN DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("M" + fila).SetValue("ESTADO DISCREPANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("N" + fila).SetValue("DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("O" + fila).SetValue("FECHA DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("P" + fila).SetValue("TIPO DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("Q" + fila).SetValue("NRO DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                string color = "";
                foreach (var item in o_Plan.l_T_Genm_Inspeccion_Medico)
                {
                    ++fila;
                    color = (item.ROWN % 2 == 0) ? "#F1EED8" : "#FFFFFF";

                    HojaData.Cell("A" + fila).SetValue(item.DESC_ANO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("B" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(item.DESC_TIPO_ACTIVIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("D" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("E" + fila).SetValue(item.DESC_TIPO_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                                        
                    HojaData.Cell("F" + fila).SetValue(item.DESC_AERODROMO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("G" + fila).SetValue(item.DES_FECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("H" + fila).SetValue(item.ESTADO_ISNPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("I" + fila).SetValue(item.NUMERO_OFICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("J" + fila).SetValue(item.FECHA_OFICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("K" + fila).SetValue(item.FECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("L" + fila).SetValue(item.OBSERVACION_DISC)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("M" + fila).SetValue(item.DESC_ESTADO_DISCREPANCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("N" + fila).SetValue(item.o_T_GENM_DOC_DISC_MEDICO.DESC_DOCUMENTO_DISCREPANCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("O" + fila).SetValue(item.o_T_GENM_DOC_DISC_MEDICO.XFECHA_DOCUMENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("P" + fila).SetValue(item.o_T_GENM_DOC_DISC_MEDICO.DESC_TIPO_DOCUMENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("Q" + fila).SetValue(item.o_T_GENM_DOC_DISC_MEDICO.NRO_DOC)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                }


                
                HojaData.Range("A1:AB300").Style.Font.FontName = "Arial";
                HojaData.Range("A4:AB6").Style.Font.FontSize = 14;
                HojaData.Range("A7:AC300").Style.Font.FontSize = 10;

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

            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }



            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        public void AddImage(XLWorkbook wb, string sheetName, int col, int row)
        {
            /*Imagen*/
            WebClient wc = new WebClient();
            byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
            MemoryStream ms_image = new MemoryStream(bytes);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosPS"];

            string Carpeta_Imagen = @"\\" + server
                    + @"\" + carpeta;

            if (!System.IO.Directory.Exists(Carpeta_Imagen))
            {
                System.IO.Directory.CreateDirectory(Carpeta_Imagen);
            }

            string Ruta_Imagen = @"\\" + server
                    + @"\" + carpeta + @"\LogoMTC.xlsx";

            var ws = wb.Worksheet(sheetName);
            var image = ws.AddPicture(ms_image);
            image.MoveTo(ws.Cell(row, col).Address);
            image.Scale(0.7); // optional: resize picture
            wb.SaveAs(Ruta_Imagen);

            

        }

        private string GetCellAddress(int column, int row)
        {
            int dividend = column;
            string columnName = "";

            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }

            return columnName + row.ToString();
        }
        


    }
}

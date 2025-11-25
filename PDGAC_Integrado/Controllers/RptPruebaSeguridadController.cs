using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RptPruebaSeguridadController : baseController
    {
        //
        // GET: /RptPruebaSeguridad/
        
        [UserSystem]
        public ActionResult Index()
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            string anio_actual = DateTime.Now.Year.ToString();
            T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
            o_Inspeccion.l_T_GENM_PLAN_PRUEBA_SEGURIDAD = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_pag_plan_prueba_seguridad(coordinacion_tecnica,1,100);
            o_Inspeccion.XID_PLAN_PRUEBA_SEGURIDAD = o_Inspeccion.l_T_GENM_PLAN_PRUEBA_SEGURIDAD.Where(P => P.DESCRIPCION_ANO == anio_actual).First().XID_PLAN_PRUEBA_SEGURIDAD;

            return View(o_Inspeccion);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult rptRegistroPS(string Id_Plan_Prueba_PS)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {                    
                rpta = true;
                Str = new T_GENM_INSPECCION_PS_LN().rptRegistroPS(Id_Plan_Prueba_PS);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult rptExcelRegistroPS(string Id_Plan_Prueba_PS)
        {            

            var HojaExcel = new XLWorkbook();

            var name_excel = "Pruebas Realizadas";
            string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string[] Celda_Excel = new string[100];

            #region Generamos_Celdas_Alfabeto - EXCEL
            /*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            int cont_vector = 0;
            int p = 0;
            for (int i = 0; i <= Alfabeto.Length; i++)
            {
                if (cont_vector >= Alfabeto.Length)
                {
                    if (i == Alfabeto.Length)
                    {
                        i = 0;
                        Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
                        p++;
                    }
                    else
                        Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
                }
                else
                    Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

                if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
                else break;
            }

            #endregion

            try
            {
                List<T_GENM_INSPECCION_PS> l_Inspeccion = new List<T_GENM_INSPECCION_PS>();
                l_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_rpt_inspeccion_cumpl_ps(Id_Plan_Prueba_PS);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Control de Pruebas de Seguridad");

                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("REGISTRO DE PRUEBAS DE SEGURIDAD DE LA AVIACIÓN DEL AÑO " + l_Inspeccion[0].DESC_ANIO.ToString())
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    //.Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true);
                                  //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila + ":J" + fila).Merge();

                //
                
                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("B" + fila).SetValue("Lugar").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("C" + fila).SetValue("Empresa").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("D" + fila).SetValue("Tipo de Prueba").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("E" + fila).SetValue("Nombre del Tipo de Prueba OACI").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("F" + fila).SetValue("Prueba Realizada").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("G" + fila).SetValue("Fecha").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                //HojaData.Cell("H" + fila).SetValue("Fecha de Envío").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                //                  .Font.SetBold(true)
                //                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                //                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("H" + fila).SetValue("Inspector").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("I" + fila).SetValue("Ejecutor").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("J" + fila).SetValue("Tiene Respuesta de Empresa?").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                
                
                foreach (var item in l_Inspeccion)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("B" + fila).SetValue(item.DESC_CIUDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("D" + fila).SetValue(item.ORDEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("E" + fila).SetValue(item.DESC_TIPO_PRUEBA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("F" + fila).SetValue(item.DESC_TIPO_PRUEBA_ADI)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("G" + fila).SetValue(item.XFECHA_PRUEBA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    //HojaData.Cell("H" + fila).SetValue(item.XFECHA_OFICIO)
                    //              .Style
                    //              .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                                  
                    //              .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    //              .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("H" + fila).SetValue(item.NOMBRE_INSPECTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("I" + fila).SetValue(item.NOMBRE_EJECUTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("J" + fila).SetValue(item.RESPUESTA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                        
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    
                }

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("TOTAL DE PRUEBAS REALIZADAS");
                HojaData.Range("A" + fila +":" +"D" + fila).Merge().Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Font.SetBold(true);

                HojaData.Cell("E" + fila).SetValue(l_Inspeccion.Count).Style
                                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                .Font.SetBold(true);

                HojaData.Range("A" + fila + ":" + "J" + fila).Style
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                 .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                HojaData.Range("A" + fila + ":" + "J" + fila).Style.Font.FontSize = 12;

                fila = 6;

                HojaData.Range("A" + fila + ":" + "J" + fila).SetAutoFilter();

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
                //HojaData.Column(11).AdjustToContents();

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

        [UserSystem]
        public ActionResult rptExcelPlanPS(string Id_Plan_Prueba_PS)
        {
            var HojaExcel = new XLWorkbook();
            var name_excel = "Plan de Pruebas de Seguridad";
            var HojaData = HojaExcel.Worksheets.Add("Plan de Pruebas de Seguridad");

            string color = "#FFFFFF";
            string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string[] Celda_Excel = new string[100];

            string Fecha = DateTime.Now.ToString("dd.MM.yyyy");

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
                T_GENM_PLAN_PRUEBA_SEGURIDAD o_Pruebas_PS = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                o_Pruebas_PS.XID_PLAN_PRUEBA_SEGURIDAD = Id_Plan_Prueba_PS;

                o_Pruebas_PS = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_rpt_plan_ps(o_Pruebas_PS);

                //Imagen
                AddImage(HojaExcel, HojaData.Name, 1, 1);



                HojaData.Cell("A4").SetValue("DIRECCION GENERAL DE AERONAUTICA CIVIL DEL PERU (DGAC)");
                HojaData.Range("A4:AB4").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("A5").SetValue("Código: F-DSA-AVS-007");
                HojaData.Range("A5:D5").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("E5").SetValue("Revisión: 0riginal");
                HojaData.Range("E5:X5").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("Y5").SetValue("Fecha: " + Fecha);
                HojaData.Range("Y5:AB5").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("A6").SetValue("Plan Anual 2019 - Pruebas de Seguridad");
                HojaData.Range("A6:AB6").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("A7").SetValue("PLANIFICACIÓN ANUAL - PRUEBAS DE SEGURIDAD - " + o_Pruebas_PS.DESCRIPCION_ANO);
                HojaData.Range("A7:AB8").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Font.SetFontColor(XLColor.FromHtml("#244062"))
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));



                HojaData.Cell("A9").SetValue("Entidad Regulada");
                HojaData.Column(1).AdjustToContents();
                HojaData.Range("A9:A10").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));



                HojaData.Cell("B9").SetValue("Tipo de Prueba");
                HojaData.Column(2).AdjustToContents();
                HojaData.Range("B9:B10").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#C0C0C0"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                    .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));



                int fila = 9;
                int columna = 9;
                int puntero_alfabeth = 1;

                foreach (T_MAE_MES o_Mes in o_Pruebas_PS.l_T_Mae_Mes)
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
                HojaData.Cell("AA9").SetValue("Total");
                HojaData.Range("AA9:AB9").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                   .Font.SetBold(true)
                                   .Font.SetFontColor(XLColor.FromHtml("#0000FF"))
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                   .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                fila = 10;
                columna = 10;
                puntero_alfabeth = 1;
                foreach (T_MAE_MES o_Mes in o_Pruebas_PS.l_T_Mae_Mes)
                {
                    HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue("");
                    HojaData.Range(Celda_Excel[puntero_alfabeth + 1] + columna.ToString() + ":" + Celda_Excel[puntero_alfabeth + 2] + columna.ToString()).Merge()
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                        .Font.SetBold(true)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B")); ;

                    HojaData.Column(columna).AdjustToContents();
                    puntero_alfabeth = puntero_alfabeth + 2;

                }

                HojaData.Cell("AA10").SetValue("");
                HojaData.Range("AA10:AB10").Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#D9D9D9"))
                                   .Font.SetBold(true)
                                   .Font.SetFontColor(XLColor.FromHtml("#0000FF"))
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                   .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                //CIUDADES
                fila = 11;
                columna = 1;
                foreach (T_GENM_CIUDAD o_Ciudad in o_Pruebas_PS.l_T_Genm_Ciudad)
                {
                    HojaData.Cell(fila, columna).SetValue(o_Ciudad.DESCRIPCION);
                    HojaData.Column(1).AdjustToContents();
                    HojaData.Range("A" + fila + ":AB" + fila).Merge().Style
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                            .Fill.SetBackgroundColor(XLColor.FromHtml("#92D050"))
                            .Font.SetBold(true)
                            .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                            .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                    foreach (T_GENM_GIRO o_Giro in o_Pruebas_PS.l_T_Genm_Giro)
                    {
                        int cant_tp = -1;
                        if (o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD).Count() > 0)
                        {
                            ++fila;
                            HojaData.Cell(fila, columna).SetValue(o_Giro.DESCRIPCION);

                            foreach (T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba in o_Pruebas_PS.l_T_Mae_Tipo_Prueba)
                            {
                                if (o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                              && p.ID_GIRO == o_Giro.ID_GIRO
                                                                              && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD).Count() > 0)
                                {

                                    ++cant_tp;
                                }
                            }

                        }
                        HojaData.Column(1).AdjustToContents();

                        HojaData.Range("A" + fila + ":A" + (cant_tp + fila)).Merge().Style
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                            .Font.SetBold(true)
                            .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                            .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        fila = fila + cant_tp;
                    }
                    ++fila;
                }

                //Tipo de Pruebas
                fila = 11;

                foreach (T_GENM_CIUDAD o_Ciudad in o_Pruebas_PS.l_T_Genm_Ciudad)
                {
                    ++fila;

                    foreach (T_GENM_GIRO o_Giro in o_Pruebas_PS.l_T_Genm_Giro)
                    {
                        if (o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD).Count() > 0)
                        {
                            foreach (T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba in o_Pruebas_PS.l_T_Mae_Tipo_Prueba)
                            {
                                if (o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                              && p.ID_GIRO == o_Giro.ID_GIRO
                                                                              && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD).Count() > 0)
                                {
                                    columna = 2;
                                    HojaData.Cell(fila, columna).SetValue(o_Tipo_Prueba.DESCRIPCION).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Font.SetBold(true)
                                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                                    foreach (T_MAE_MES o_Mes in o_Pruebas_PS.l_T_Mae_Mes)
                                    {

                                        int planificado = o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.ID_MES == o_Mes.ID_MES
                                                                                                 && p.FLG_PLANIFICADO == true).Count();

                                        color = planificado > 0 ? "#00B0F0" : "#FFFFFF";
                                        ++columna;
                                        HojaData.Cell(fila, columna).SetValue(planificado).Style
                                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                            .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                            .Font.SetBold(true)
                                            .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                            .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                                        if (planificado > 0)
                                        {
                                            foreach (var itemUsuario in o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.ID_MES == o_Mes.ID_MES
                                                                                                 && p.FLG_PLANIFICADO == true).ToList())
                                            {
                                                HojaData.Cell(fila, columna).Comment
                                                    .AddText(itemUsuario.NOMBRE_INSPECTOR_PLANIFICA).SetBold().AddNewLine();
                                            }
                                        }




                                        int cumplido = o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.ID_MES == o_Mes.ID_MES
                                                                                                 && p.FLG_CUMPLIDO == true).Count();

                                        color = planificado == 0 ? "#FFFFFF" : (cumplido == planificado ? "#00B050" : "#FB4347");
                                        ++columna;
                                        HojaData.Cell(fila, columna).SetValue(cumplido).Style
                                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                            .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                            .Font.SetBold(true)
                                            .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                            .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                                        if (cumplido > 0)
                                        {
                                            foreach (var itemUsuario in o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.ID_MES == o_Mes.ID_MES
                                                                                                 && p.FLG_CUMPLIDO == true).ToList())
                                            {
                                                HojaData.Cell(fila, columna).Comment
                                                    .AddText(itemUsuario.NOMBRE_INSPECTOR_EJECUTA).SetBold().AddNewLine();
                                            }
                                        }

                                    }

                                    int TotalPlanificado = o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.FLG_PLANIFICADO == true).Count();

                                    color = TotalPlanificado > 0 ? "#00B0F0" : "#FFFFFF";
                                    ++columna;
                                    HojaData.Cell(fila, columna).SetValue(TotalPlanificado).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                        .Font.SetBold(true)
                                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                                    int TotalCumplido = o_Pruebas_PS.l_T_Plan_Anual_PS.Where(p => p.ID_CIUDAD == o_Ciudad.ID_CIUDAD
                                                                                                 && p.ID_GIRO == o_Giro.ID_GIRO
                                                                                                 && p.ID_TIPO_PRUEBA_SEGURIDAD == o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD
                                                                                                 && p.FLG_CUMPLIDO == true).Count();

                                    color = TotalPlanificado == 0 ? "#FFFFFF" : (TotalCumplido == TotalPlanificado ? "#00B050" : "#FB4347");
                                    ++columna;
                                    HojaData.Cell(fila, columna).SetValue(TotalCumplido).Style
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                        .Font.SetBold(true)
                                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                        .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));


                                    ++fila;
                                }
                            }

                        }

                    }
                }


                HojaData.Range("A1:AB300").Style.Font.FontName = "Arial";
                HojaData.Range("A4:AB6").Style.Font.FontSize = 14;
                HojaData.Range("A7:AC300").Style.Font.FontSize = 10;

                HojaData.SheetView.FreezeRows(10);
                HojaData.SheetView.FreezeColumns(2);
                                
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

        public void AddImage(XLWorkbook wb, string sheetName, int col, int row)
        {           
            /*Imagen*/
            WebClient wc = new WebClient();
            byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
            MemoryStream ms_image = new MemoryStream(bytes);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosPS"];

            string Carpeta_Imagen = @"\\" + server
                    + @"\" + carpeta ;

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
            
            // wb.Save(); // System.InvalidOperationException: 'This is a new file. Please use one of the 'SaveAs' methods.'

        }

    }
}

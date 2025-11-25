using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class RptRaiController : Controller
    {
        //
        // GET: /RptRai/

        public ActionResult Index()
        {
            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
            o_Rai = new T_GENM_DATOS_RAI_LN().prd_get_filtro_rai();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Rai);
        }

        public ActionResult ReporteRai(string str_fec_ini = "", string str_fec_fin = "", string Id_Area = "0", string Id_Situacion = "0", string Id_Estado = "0")
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_RAI";


            try
            {
                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                o_Rai = new T_GENM_DATOS_RAI_LN().prd_rpt_rai(str_fec_ini, str_fec_fin, Id_Area, Id_Situacion, Id_Estado);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Reporte RAI");
                //                string color = "";
                var fila = 2;

                HojaData.Cell("A" + fila).SetValue("SUCESOS CON AFECTACIÓN AL ATS")
                                  .Style
                                  .Font.SetBold(true);

                
                //
                ++fila;
                ++fila;

                HojaData.Row(fila).Height = 30;

                HojaData.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true); ;
                
                

                HojaData.Cell("B" + fila).SetValue("Fecha").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                HojaData.Cell("C" + fila).SetValue("Dependencia ATS\nque notifica").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                HojaData.Cell("D" + fila).SetValue("Aeronave").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                HojaData.Cell("E" + fila).SetValue("Compañía").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                HojaData.Cell("F" + fila).SetValue("Descripción Suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#8EAADB"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                

                int contador = 1;
                foreach (var item in o_Rai.l_T_GENM_DATOS_RAI)
                {
                    ++fila;

                   
                    HojaData.Row(fila).Height = 60;

                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);
                    HojaData.Cell("B" + fila).SetValue(item.FECHA_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);
                    HojaData.Cell("C" + fila).SetValue(item.DEPENDENCIA_OCURRENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);
                    HojaData.Cell("D" + fila).SetValue(item.MATRICULA_RAI.Replace(",", "\n"))
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);
                    HojaData.Cell("E" + fila).SetValue(item.RAZON_SOCIAL.Replace(",", "\n"))
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);
                    HojaData.Cell("F" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Alignment.SetWrapText(true);

                    contador++;
                }

                HojaData.Column("A").Width = 5;
                HojaData.Column("B").Width = 18;
                HojaData.Column("C").Width = 18;
                HojaData.Column("D").Width = 18;
                HojaData.Column("E").Width = 40;
                HojaData.Column("F").Width = 60;

                /*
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
                */
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error al general el archivo Excel." + ex.Message);
            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }



    }
}

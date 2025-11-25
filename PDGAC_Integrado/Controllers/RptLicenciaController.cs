using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RptLicenciaController : Controller
    {
        //
        // GET: /RptLicencia/
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_LICENCIA o_Licencia = new T_GENM_LICENCIA();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);

            ViewBag.Anio = date.Year.ToString();

            ViewBag.Mes = DateTime.Now.Month.ToString();
            
            List<int> l_Id_TipoLicencia = new List<int>();
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Controlador_Aereo);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Mecanico_Abordo);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Navegante_Vuelo);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Operador_Afis);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Pilot_Comercial_Avion);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Pilot_Comercial_Helicop);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Pilot_TLA_Avion);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Pilot_TLA_Helicop);
            l_Id_TipoLicencia.Add((int)EnumTipoLicenciaRpt.Id_Tripulante_Cabina);

            o_Licencia.l_T_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().prd_get_tipo_licencia().Where(p => l_Id_TipoLicencia.Any(lic => lic == p.ID_TIPO_LICENCIA)).ToList();

            return View(o_Licencia);
        }

        [UserSystem]
        public ActionResult RptLicencia(string Id_Tipo_Licencia, string str_fec_ini)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Pilotos Vigentes y Suspendidos";

            try
            {
                foreach (var wsNum in Enumerable.Range(1, 2))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Pilotos Vigentes" : "Pilotos Suspendidos";

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //Datos Pilotos Vigentes
                var HojaVigente = HojaExcel.Worksheets.Worksheet(1);

                var fila = 6;
                HojaVigente.Row(fila).Height = 35;
                HojaVigente.Cell("A" + fila).SetValue("RELACION DE PILOTOS VIGENTES")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Range("A" + fila + ":J" + fila).Merge();

                fila = 7;
                HojaVigente.Row(fila).Height = 20;
                HojaVigente.Column("A").Width = 10;
                HojaVigente.Column("B").Width = 20;
                HojaVigente.Column("C").Width = 20;
                HojaVigente.Column("D").Width = 25;
                HojaVigente.Column("E").Width = 40;
                HojaVigente.Column("F").Width = 15;
                HojaVigente.Column("G").Width = 20;
                HojaVigente.Column("H").Width = 35;
                HojaVigente.Column("I").Width = 25;
                HojaVigente.Column("J").Width = 30;

                HojaVigente.Column("L").Width = 10;
                HojaVigente.Column("M").Width = 50;

                HojaVigente.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("B" + fila).SetValue("APELLIDO PATERNO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("C" + fila).SetValue("APELLIDO MATERNO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("D" + fila).SetValue("NOMBRES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("E" + fila).SetValue("DESCRIPCION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("F" + fila).SetValue("NRO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("G" + fila).SetValue("SUSPENCION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("H" + fila).SetValue("DESCRIPCION EVALUACION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("I" + fila).SetValue("FECHA VENCIMIENTO ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("J" + fila).SetValue("FECHA VENCIMIENTO PRORROGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("L8").SetValue("").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FFC000"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("M8").SetValue("Apto vencidos").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("L9").SetValue("").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FFFF00"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("M9").SetValue("Prorroga vigente deacuerdo a  RD Nº 218-2020-MTC_12").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                
                HojaVigente.Cell("L10").SetValue("").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#C6E0B4"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("M10").SetValue("Prorroga vencida deacuerdo a RD Nº 218-2020-MTC_12").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaVigente.Cell("H3").SetValue("Fecha del Reporte").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaVigente.Cell("H4").SetValue("Fecha de Evaluación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaVigente.Cell("I3").SetValue(Variables.FechaHoy).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                HojaVigente.Cell("I4").SetValue(str_fec_ini).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                
                List<T_GENM_REPORTE_LICENCIA> l_Licencia = new List<T_GENM_REPORTE_LICENCIA>();

                l_Licencia = new T_GENM_LICENCIA_LN().prd_rpt_pilotos(Id_Tipo_Licencia, str_fec_ini);

                string colorVencimiento = "";
                string colorProrroga = "";

                int contador = 0;
                foreach (var item in l_Licencia.Where(p => p.FLG_SUSPENCION == false).ToList())
                {
                    ++fila;
                    ++contador;

                    colorVencimiento = item.ESTADO_VENCIDO == "1" ? "#FFC000" : "#FFFFFF";
                    colorProrroga = DataUtil.NullString(item.ESTADO_PRORROGA).Equals(string.Empty) ? "#FFFFFF" : (item.ESTADO_VENCIDO == "1" ? "#C6E0B4" : "#FFFF00");
                    
                    HojaVigente.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("B" + fila).SetValue(item.APELLIDO_PATERNO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("C" + fila).SetValue(item.APELLIDO_MATERNO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("D" + fila).SetValue(item.NOMBRES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("E" + fila).SetValue(item.TIPO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("F" + fila).SetValue(item.NRO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("G" + fila).SetValue(item.DESC_SUSPENSION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("H" + fila).SetValue(item.TIPO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("I" + fila).SetValue(item.XFECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(colorVencimiento))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaVigente.Cell("J" + fila).SetValue(item.XFECHA_PRORROGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(colorProrroga))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }


                //Datos Pilotos Suspendidos
                var HojaSuspendido = HojaExcel.Worksheets.Worksheet(2);

                fila = 6;
                HojaSuspendido.Row(fila).Height = 35;
                HojaSuspendido.Cell("A" + fila).SetValue("RELACION DE PILOTOS SUSPENDIDOS")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Range("A" + fila + ":L" + fila).Merge();


                fila = 7;
                HojaSuspendido.Row(fila).Height = 20;
                HojaSuspendido.Column("A").Width = 10;
                HojaSuspendido.Column("B").Width = 20;
                HojaSuspendido.Column("C").Width = 20;
                HojaSuspendido.Column("D").Width = 25;
                HojaSuspendido.Column("E").Width = 40;
                HojaSuspendido.Column("F").Width = 15;
                HojaSuspendido.Column("G").Width = 20;
                HojaSuspendido.Column("H").Width = 40;
                HojaSuspendido.Column("I").Width = 25;
                HojaSuspendido.Column("J").Width = 35;
                HojaSuspendido.Column("K").Width = 25;
                HojaSuspendido.Column("L").Width = 30;

                HojaSuspendido.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("B" + fila).SetValue("APELLIDO PATERNO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("C" + fila).SetValue("APELLIDO MATERNO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("D" + fila).SetValue("NOMBRES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("E" + fila).SetValue("DESCRIPCION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("F" + fila).SetValue("NRO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("G" + fila).SetValue("SUSPENCION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("H" + fila).SetValue("MOTIVO SUSPENCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("I" + fila).SetValue("FECHA SUSPENCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("J" + fila).SetValue("DESCRIPCION EVALUACION LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("K" + fila).SetValue("FECHA VENCIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("L" + fila).SetValue("FECHA VENCIMIENTO PRORROGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#337AB7"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaSuspendido.Cell("H3").SetValue("Fecha del Reporte").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaSuspendido.Cell("H4").SetValue("Fecha Evaluada").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaSuspendido.Cell("I3").SetValue(Variables.FechaHoy).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                HojaSuspendido.Cell("I4").SetValue(str_fec_ini).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                

                contador = 0;
                foreach (var item in l_Licencia.Where(p => p.FLG_SUSPENCION == true).ToList())
                {
                    ++fila;
                    ++contador;

                    HojaSuspendido.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("B" + fila).SetValue(item.APELLIDO_PATERNO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("C" + fila).SetValue(item.APELLIDO_MATERNO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("D" + fila).SetValue(item.NOMBRES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("E" + fila).SetValue(item.TIPO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("F" + fila).SetValue(item.NRO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("G" + fila).SetValue(item.DESC_SUSPENSION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("H" + fila).SetValue(item.MOTIVO_SUSPENSION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("I" + fila).SetValue(item.XFECHA_SUSPENSION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("J" + fila).SetValue(item.TIPO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("K" + fila).SetValue(item.XFECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaSuspendido.Cell("L" + fila).SetValue(item.XFECHA_PRORROGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }
                
                //Filtros
                fila = 7;
                HojaVigente.Range("A" + fila + ":" + "J" + fila).SetAutoFilter();
                HojaSuspendido.Range("A" + fila + ":" + "L" + fila).SetAutoFilter();

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaVigente.AddPicture(ms_image)
                    .MoveTo(HojaVigente.Cell("A1").Address)
                    .Scale(0.7);

                HojaSuspendido.AddPicture(ms_image)
                    .MoveTo(HojaSuspendido.Cell("A1").Address)
                    .Scale(0.7);

                IXLRange contents = HojaVigente.Range("A14:K100");
                contents.Style.Alignment.WrapText = true;

                contents = HojaSuspendido.Range("A14:K100");
                contents.Style.Alignment.WrapText = true;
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
                HojaData.Column(10).AdjustToContents();*/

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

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
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadAgaController : baseController
    {
        //
        // GET: /UploadAga/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            o_Suceso.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
            o_Suceso.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            return View(o_Suceso);
        }

        private void ValidarCargaNO(HttpPostedFileBase TXT_NO, T_GENM_SUCESO_NO o_Suceso)
        {
            ModelState.Clear();

            if (TXT_NO == null || TXT_NO.ContentLength <= 0)
            {
                ModelState.AddModelError("TXT_NO", "El campo Archivo es obligatorio.");
            }
            if (TXT_NO.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" & TXT_NO.ContentType != "application/vnd.ms-excel")
            {
                ModelState.AddModelError("TXT_NO", "Solo se permite adjntar archivos .XLSX, .XLS");
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetContactoPJ(int Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_GENM_USUARIO = new List<T_GENM_USUARIO>();
                l_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_listar_usuario_no(Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_USUARIO = l_T_GENM_USUARIO
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        private bool GuardarDocumento(HttpPostedFileBase Archivo, DateTime FEC_REG, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaNO"];
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                string extension = Path.GetExtension(Archivo.FileName);
                string new_codigo = Guid.NewGuid() + extension;

                RutaDocumento = RutaDocumento + @"\" + FEC_REG.ToString("dd-MM-yyyy") + "_" + new_codigo;

                Archivo.SaveAs(RutaDocumento);

                message = RutaDocumento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return false;
        }

        [UserSystem]
        public ActionResult DownloadExcel()
        {
            var HojaExcel = new XLWorkbook();

            var name_excel = "Archivo para cargar Formulario AGA";

            try
            {
                foreach (var wsNum in Enumerable.Range(1, 4))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Aeronave"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Vehiculo" : "Tablas"));

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }
                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);

                var fila = 3;

                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar un codigo \r\nunico por cada suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("B" + fila).SetValue("TITULO DEL SUCESO \r\nDato Obligatorio \r\nProviene de la tabla TBL_TITULO_SUCESO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("B" + fila).RichText.Substring(20, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("C" + fila).SetValue("RAP \r\nDato Obligatorio \r\nProviene de la tabla TBL_RAP \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("C" + fila).RichText.Substring(6, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("D" + fila).SetValue("FECHA SUCESO \r\nDato Obligatorio \r\nFormato de fecha dd/mm/yyyy").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("D" + fila).RichText.Substring(15, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("E" + fila).SetValue("HORA SUCESO \r\nDato Obligatorio \r\nFormato de 24 horas 00:00").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("E" + fila).RichText.Substring(14, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("F" + fila).SetValue("LOC / POS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("LUGAR \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("G" + fila).RichText.Substring(8, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("H" + fila).SetValue("OBSERVACION SUCESO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("H" + fila).RichText.Substring(21, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();
                HojaSuceso.Column(8).AdjustToContents();

                //Aeronave
                var HojaAeronave = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaAeronave.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor de la columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("B" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();
                                
                HojaAeronave.Cell("C" + fila).SetValue("FASE VUELO \r\nDato Obligatorio \r\nProviene de la tabla TBL_FASE_VUELO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("C" + fila).RichText.Substring(13, 16).SetFontColor(XLColor.Red).SetBold();

                


                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();

                //Motor
                var HojaAmbiental = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaAmbiental.Cell("A" + fila).SetValue("DATOS VEHICULO");
                HojaAmbiental.Range("A" + fila + ":O" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAmbiental.Row(fila).Height = 60;

                HojaAmbiental.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAmbiental.Cell("B" + fila).SetValue("VEHICULO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("B" + fila).RichText.Substring(8, 17).SetFontColor(XLColor.Red).SetBold();

                HojaAmbiental.Cell("C" + fila).SetValue("PLACA RODAJE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("C" + fila).RichText.Substring(12, 21).SetFontColor(XLColor.Red).SetBold();

                HojaAmbiental.Cell("D" + fila).SetValue("CODIGO AD \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("D" + fila).RichText.Substring(9, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAmbiental.Cell("E" + fila).SetValue("PROPIETARIO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("E" + fila).RichText.Substring(11, 21).SetFontColor(XLColor.Red).SetBold();
                
                HojaAmbiental.Column(1).AdjustToContents();
                HojaAmbiental.Column(2).AdjustToContents();
                HojaAmbiental.Column(3).AdjustToContents();
                HojaAmbiental.Column(4).AdjustToContents();
                HojaAmbiental.Column(5).AdjustToContents();
                

                //Tablas
                var HojaTablas = HojaExcel.Worksheets.Worksheet(4);

                int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey));
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_III;

                var o_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_data_archivo(Id_Persona_Juridica, Id_Tipo_Suceso);

                fila = 3;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TITULO_SUCESO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TITULO_SUCESO_NO item in o_Suceso.l_T_MAE_TITULO_SUCESO_NO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TITULO_SUCESO_NO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_RAP:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_GENM_HABILITACION item in o_Suceso.l_T_GENM_HABILITACION)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_HABILITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_LUGAR:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_AERODROMO item in o_Suceso.l_T_MAE_AERODROMO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_AERODROMO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_MATRICULA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_GENM_AERONAVE_PA item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.MATRICULA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaTablas.Cell("D" + fila).SetValue(item.RAZON_SOCIAL).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_FASE_VUELO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_FASE_VUELO item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_FASE_VUELO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_NUBE:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NUBE item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_NUBE).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_PRECIPITACION:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_PRECIPITACION item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_PRECIPITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_INTENSIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_INTENSIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_INTENSIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_ESTADO_PISTA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_ESTADO_PISTA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_ESTADO_PISTA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_CATEGORIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_CATEGORIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_CATEGORIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_VISIBILIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_VISIBILIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_VISIBILIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_NIEBLA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NIEBLA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_NIEBLA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_HELADA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_HELADA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_HELADA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_TURBULENCIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_TURBULENCIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_TURBULENCIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                HojaTablas.Column(1).AdjustToContents();
                HojaTablas.Column(2).AdjustToContents();
                HojaTablas.Column(3).AdjustToContents();
                HojaTablas.Column(4).AdjustToContents();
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

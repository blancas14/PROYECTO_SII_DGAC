using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Novacode;
using System.Diagnostics;
using System.Configuration;
using System.IO;
using System.Drawing;
using Entidades;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.Controllers.Base;
using LogicaNegocios;
using System.Xml.Linq;
using System.Data;
using Microsoft.Office.Interop.Word;
using UtilFactoria;
using UtilesWeb;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Entidades.Helpers;




namespace PDGAC_Integrado.Controllers
{
    public class OficioWordController : baseController
    {
        //
        // GET: /OficioWord/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        
        [UserSystemAttribute]
        public void GenerarWord(string XID_OFICIO_INSPECCION)
        {

            T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

            string fileName = @"D:\AAA\OFICIO_PLANTILLA_2017.docx";

            string Tipo_Letra = "Frutiger-Light";


            var document = DocX.Load(fileName);

            document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
            document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
            document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
            document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
            document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
            document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
            document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
            document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
            document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
            document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
            document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
            document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));

            Novacode.Table t = document.Tables[0];

            int contador = oficio_inspeccion.l_GENM_DISCREPANCIA.Count();

            Novacode.Table table = t.InsertTableAfterSelf(contador, 2);

            table.Design = t.Design;

            table.AutoFit = AutoFit.ColumnWidth; 
            
            table.SetColumnWidth(0,426.0);
            table.SetColumnWidth(1,8505.0);
                
            for (int row = 0; row < table.RowCount; row++)
            {
                //for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                //{
                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => Convert.ToInt32(p.NUM_ORDEN) == row+1).ToList())
                    {
                        table.Rows[row].Cells[0].Paragraphs.First().Append(objDiscrepancia.NUM_ORDEN + ".").Font(new FontFamily(Tipo_Letra)).FontSize(11);
                        table.Rows[row].Cells[0].Width = 28.4;
                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                        //table.Rows[row].Cells[1].Paragraphs.First().Append(objDiscrepancia.OBSERVACION_DISC).Font(new FontFamily("Frutiger-Light")).FontSize(11).AppendLine(objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO).Font(new FontFamily("Frutiger-Light")).FontSize(11).AppendLine("Fecha de Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO + ".").Font(new FontFamily("Frutiger-Light")).FontSize(11);
                        table.Rows[row].Cells[1].Paragraphs.First().Append(objDiscrepancia.OBSERVACION_DISC).Alignment = Alignment.both;
                        table.Rows[row].Cells[1].Paragraphs.First().AppendLine(objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO).Alignment = Alignment.both;
                        table.Rows[row].Cells[1].Paragraphs.First().AppendLine("Fecha de Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO + ".").Alignment = Alignment.both; ;
                        table.Rows[row].Cells[1].Paragraphs.First().Font(new FontFamily(Tipo_Letra)).FontSize(11);
                        table.Rows[row].Cells[1].Width = 567.0;
                        //table.Rows[row].Paragraphs[1].Alignment = Alignment.both;

                       // table.ColumnWidths = ColumnWidths.Clmwidth;
                    }
                //}
            }
            t.Remove();
            /*
            int contador = oficio_inspeccion.l_GENM_DISCREPANCIA.Count();

            Table t = document.Tables[0];

            Row myRow = t.InsertRow();

            for (int row = 0; row < contador; row++)
            {
                myRow.Cells[0].Paragraphs.First();
                myRow.Cells[1].Paragraphs.First();
            }
            */
            document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
            document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
            document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
            document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
            document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));
            
            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
            document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
            document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

            document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5));

            
            string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5;
            string docxPath = Ruta_Documento + ".docx";
            string pdfPath = Ruta_Documento + ".pdf";

            var wordApp = new Microsoft.Office.Interop.Word.Application();

            var wordDocument = wordApp.Documents.Open(docxPath);

            wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

            wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                        Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

            wordApp.Quit();

            
            // Save to the output directory:
            //document.Save();

            // Open in Word:
            //Process.Start("WINWORD.EXE", fileName);
        }

        [UserSystem]
        public ActionResult VerOficioReporte(string RUTA_REPORTE)
        {
            BEReporte beReporte = new BEReporte();

            string contentType = MimeMapping.GetMimeMapping(RUTA_REPORTE);
            byte[] pdf_bytes = System.IO.File.ReadAllBytes(RUTA_REPORTE);
            beReporte.REPORTE = pdf_bytes;
            return PartialView("VerOficioReporte", beReporte);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerDocumentoOficio(string XID_OFICIO_INSPECCION = "", int TIPO_REPORTE = 0, string XID_TIPO_INSPECCION = "",string XID_TIPO_ACTIVIDAD_DS = "")
        {

            bool flag = true;
            string error_mensaje = "";
            BEReporte beReporte = new BEReporte();

            try
            {
                string message = "";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (SaveWordFisico(XID_OFICIO_INSPECCION, TIPO_REPORTE, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                {
                    beReporte.RUTA_REPORTE = message;                    
                }
                else
                {
                    error_mensaje = "No se guardo el documento del archivo";
                    flag = false;
                }
                

            }
            catch (Exception ex)
            {
                error_mensaje = ex.Message;
                flag = false;
            }
            return Json(new
            {
                beReporte = beReporte.RUTA_REPORTE,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

            
        }
        
        [UserSystem]
        public string Carpeta_Coordinacion(int Id_Coordinacion_Tecnica, string XID_TIPO_INSPECCION ,string XID_TIPO_ACTIVIDAD_DS, out string carpeta)
        {
            
            carpeta = "";

            int Id_Tipo_Inspeccion = 0;

            if( Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_Complementaria || Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_NoProgramada)
            {
                Id_Tipo_Inspeccion = Convert.ToInt32(XID_TIPO_INSPECCION);
            }
            else
            {
                var valida_ti = DataUtil.ObjectToInt32(XID_TIPO_INSPECCION);

                if (Convert.ToInt32(valida_ti) == 0)
                {
                    Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                }
                else
                {
                    Id_Tipo_Inspeccion = Convert.ToInt32(XID_TIPO_INSPECCION);
                }

                
            }
                
            
            int Id_Inspec_Base = (int)EnumTipoInspeccion.IdInspeccionBase;
            int Id_Inspec_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int Id_Inspec_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int Id_Inspec_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int Id_Inspec_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int Id_Inspec_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int Id_Inspec_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

            if (Id_Tipo_Inspeccion == Id_Inspec_Base || Id_Tipo_Inspeccion == Id_Inspec_CIAC || Id_Tipo_Inspeccion == Id_Inspec_OMA || Id_Tipo_Inspeccion == Id_Inspec_OMAE || Id_Tipo_Inspeccion == Id_Inspec_CITM || Id_Tipo_Inspeccion == Id_Inspec_CIAC1 || Id_Tipo_Inspeccion == Id_Inspec_CIAC2)
            {
                carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosBASE"];
            }
            else
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAir"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAVS"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAGA"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosNAV"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Financiera)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosFIN"];
                }
                else
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosOPE"];
                }
                

            }

            
            return carpeta; 
        }

        [UserSystem]
        public bool SaveWordFisico(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                
                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;
                


                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";

                /*
                if (TIPO_REPORTE == 1)
                {
                    fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";
                    fileName =  @"D:\AAA\OFICIO_PLANTILLA_2017_ARCHIVO.docx";
                }
                else
                {
                    fileName = Ruta_Documento_Carga + @"\" + Plantilla_Operador + ".docx";
                    fileName = @"D:\AAA\OFICIO_PLANTILLA_2017_OPERADOR.docx";
                }
            */


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {
                    
                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));

                    
                    
                    System.Data.DataTable datatable = new System.Data.DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {

                        datatable.Rows.Add
                        (
                            objDiscrepancia.NUM_ORDEN + ".",
                            objDiscrepancia.OBSERVACION_DISC

                        );
                        datatable.Rows.Add
                        (
                            "",
                            objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                        );
                        datatable.Rows.Add
                        (
                            "",
                            "Fecha de Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO + "."

                        );
                    }

                    Novacode.Table t = document.Tables[0];


                    Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count , datatable.Columns.Count);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 425.0);
                    table.SetColumnWidth(1, 8477.0);

                    for (int row = 0; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 28.4;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 577.0;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);
                         
                        }
                    }

                    t.Remove();
                    
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));
                    
                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }


                    //document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    document.SaveAs(string.Format(Ruta_Documento_Carga + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        
                           
                        var wordApp = new Microsoft.Office.Interop.Word.Application();

                        var wordDocument = wordApp.Documents.Open(docxPath);

                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();

                        message = pdfPath;
                         

                    }
                     * */
                    message = "";

                }
                                
                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpGet]
        public ActionResult VerOficioReportePV(string XID_OFICIO_INSPECCION = "", string XID_TIPO_INSPECCION = "", int TIPO_REPORTE = 0, string XID_TIPO_ACTIVIDAD_DS = "")
        {
            BEReporte beReporte = new BEReporte();


            string carpeta = "";

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION.Trim(), VariablesWeb.AuthKey));

            int Id_Inspec_Base = (int)EnumTipoInspeccion.IdInspeccionBase;
            int Id_Inspec_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int Id_Inspec_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int Id_Inspec_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int Id_Inspec_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int Id_Inspec_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int Id_Inspec_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

            Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

            string carpeta_coord = carpeta;

           
            string Ruta_Documento_Carga = @"\\" + server
                + @"\" + carpeta_coord
                ;



            string name_reporte = "";
            if (TIPO_REPORTE == 1)
            {
                name_reporte = "_ARCHIVO";
            }
            else
            {
                name_reporte = "_OPERADOR";
            }



            if (Id_Tipo_Inspeccion == Id_Inspec_Base || Id_Tipo_Inspeccion == Id_Inspec_CIAC || Id_Tipo_Inspeccion == Id_Inspec_OMA || Id_Tipo_Inspeccion == Id_Inspec_OMAE || Id_Tipo_Inspeccion == Id_Inspec_CITM || Id_Tipo_Inspeccion == Id_Inspec_CIAC1 || Id_Tipo_Inspeccion == Id_Inspec_CIAC2)
            {
                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(XID_OFICIO_INSPECCION);

                //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5;
                string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5;
                string pdfPath = Ruta_Documento + name_reporte + ".pdf";

                string contentType = MimeMapping.GetMimeMapping(pdfPath);
                byte[] pdf_bytes = System.IO.File.ReadAllBytes(pdfPath);
                beReporte.REPORTE = pdf_bytes;

                return PartialView("VerOficioReporte", beReporte);
            }
            else{
                if (Id_Coordinacion_Tecnica == 49 || Id_Coordinacion_Tecnica == 51 || Id_Coordinacion_Tecnica == 52 || Id_Coordinacion_Tecnica == 50 || Id_Coordinacion_Tecnica == 48)
                {
                    T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5;
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5;
                    string pdfPath = Ruta_Documento + name_reporte + ".pdf";

                    string contentType = MimeMapping.GetMimeMapping(pdfPath);
                    byte[] pdf_bytes = System.IO.File.ReadAllBytes(pdfPath);
                    beReporte.REPORTE = pdf_bytes;

                    return PartialView("VerOficioReporte", beReporte);
                    
                }
                else
                {
                    return RedirectToAction("VerOficioReporte", "OficioInspeccion", new { XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION });
                    
                }
                

            }


        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerDocumentoOficioBase(string XID_OFICIO_INSPECCION = "", int TIPO_REPORTE = 0, string XID_TIPO_INSPECCION = "", string XID_TIPO_ACTIVIDAD_DS = "")
        {

            bool flag = true;
            string error_mensaje = "";
            BEReporte beReporte = new BEReporte();

            try
            {
                string message = "";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (SaveWordFisicoBase(XID_OFICIO_INSPECCION, TIPO_REPORTE, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                {
                    beReporte.RUTA_REPORTE = message;
                }
                else
                {
                    error_mensaje = "No se guardo el documento del archivo";
                    flag = false;
                }


            }
            catch (Exception ex)
            {
                error_mensaje = ex.Message;
                flag = false;
            }
            return Json(new
            {
                beReporte = beReporte.RUTA_REPORTE,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveWordFisicoBase(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Base = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];


                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;

                //Ruta_Documento_Carga = @"D:\AAA";

                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(XID_OFICIO_INSPECCION);

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Base + ".docx";

                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));

                    if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {

                        int cont_tabla = -1;
                        
                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {
                            cont_tabla = cont_tabla + 1;

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                            
                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {
                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }                                
                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );                                
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);
                            table.Design = t.Design;
                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 425.0);
                            table.SetColumnWidth(1, 8477.0);

                            table.Rows[0].Cells[0].Paragraphs.First().Append(objCoordTecnica.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11);
                            table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                            table.Rows[0].Cells[0].Width = 593.4666666666667;
                            table.Rows[0].Height = 21.333333333333332;
                            table.Rows[0].MinHeight = 21.333333333333332;
                            table.Rows[0].MergeCells(0, 1);
                        
                        
                        

                            for (int row = 1; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 28.333333333333332;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 565.13333333333333;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }
                            if (cont_tabla == 0)
                            { 
                                t.Remove();

                            }

                        }


                    }
                    else{

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {
                            
                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });
                                                        
                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {

                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }

                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 425.0);
                            table.SetColumnWidth(1, 8477.0);

                            for (int row = 0; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 28.4;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 567.0;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }


                            t.Remove();


                        }

                    }

                    


                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    
                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {

                        if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {                            
                            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_CTO", "DSA/CTO/CTA"));
                            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_CTA", "DSA/CTO/CTA"));
                            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", "DSA/CTO/CTA"));
                            
                        }
                        else
                        {
                            document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", "DSA/CTA"));
                        }
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.l_GENM_TIPO_INSPECCION[0].XID_COORDITECGIRO_TIPINSPEC));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }


                    //document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    document.SaveAs(string.Format(Ruta_Documento_Carga + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        var wordApp = new Microsoft.Office.Interop.Word.Application();

                        var wordDocument = wordApp.Documents.Open(docxPath);

                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();

                        message = pdfPath;
                    }
                    */
                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }
                
        [UserSystem]
        public bool SaveWordFisicoAVSEC(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Base = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];


                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;

                //Ruta_Documento_Carga = @"D:\AAA";

                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;                
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio ;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Base + ".docx";
                

                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int Id_Tipo_Inspeccion = 0;

                    if (Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_Complementaria || Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_NoProgramada)
                    {
                        Id_Tipo_Inspeccion = Convert.ToInt32(XID_TIPO_INSPECCION);
                    }
                    else
                    {
                        Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                    }

                    //int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));


                    int cont_tabla = -1;

                    foreach (var objTipoInspeccion in oficio_inspeccion.l_GENM_TIPO_INSPECCION)
                    {
                        cont_tabla = cont_tabla + 1;

                        System.Data.DataTable datatable = new System.Data.DataTable();

                        datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                        foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_TIPO_INSP_AVSEC == objTipoInspeccion.ID_TIPO_INSPECCION).ToList())
                        {
                            int splitcant = 0;
                            foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                            {
                                splitcant = splitcant + 1;
                                if (splitcant == 1)
                                {
                                    datatable.Rows.Add
                                    (
                                        objDiscrepancia.NUM_ORDEN + ".",
                                        obj

                                    );
                                }
                                else
                                {
                                    datatable.Rows.Add
                                    (
                                        "",
                                        obj

                                    );
                                }
                                

                            }
                            /*
                            datatable.Rows.Add
                            (
                                objDiscrepancia.NUM_ORDEN + ".",
                                objDiscrepancia.OBSERVACION_DISC

                            );
                             * */
                            datatable.Rows.Add
                            (
                                "",
                                objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                            );
                            /*datatable.Rows.Add
                            (
                                "",
                                "Fecha Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO + "."

                            );*/
                            datatable.Rows.Add
                            (
                                "",
                                ""

                            );

                        }

                        Novacode.Table t = document.Tables[0];

                        Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);
                        table.Design = t.Design;
                        table.AutoFit = AutoFit.ColumnWidth;

                        table.SetColumnWidth(0, 422.0);
                        table.SetColumnWidth(1, 8362.0);

                        table.SetTableCellMargin(TableCellMarginType.left, 0);
                        table.SetTableCellMargin(TableCellMarginType.right, 0);

                        table.Rows[0].Cells[0].Paragraphs.First().Append(objTipoInspeccion.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                        table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                        table.Rows[0].Cells[0].Width = 585.6;
                        table.Rows[0].Height = 21.333333333333332;
                        table.Rows[0].MinHeight = 21.333333333333332;
                        table.Rows[0].MergeCells(0, 1);



                        for (int row = 1; row < table.RowCount; row++)
                        {
                            for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                            {
                                if (cell == 0)
                                {

                                    table.Rows[row].Cells[cell].Width = 28.133333333333333;
                                    table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                }
                                else
                                {

                                    table.Rows[row].Cells[cell].Width = 557.4666666666667;
                                    table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                }

                                table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                            }
                        }
                        if (cont_tabla == 0)
                        {
                            t.Remove();

                        }

                    }

                    //Novacode.List Lista = document.Lists[0];


                    //var list = document.AddList(listType: ListItemType.Numbered);

                    //foreach (var objTipoInspeccion in oficio_inspeccion.l_GENM_TIPO_INSPECCION)
                    //{
                    //    var contalis = -1;
                    //    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_TIPO_INSP_AVSEC == objTipoInspeccion.ID_TIPO_INSPECCION).ToList())
                    //    {
                    //        contalis = contalis + 1;

                    //        document.AddListItem(list, objDiscrepancia.OBSERVACION_DISC, 0, ListItemType.Numbered);

                    //        var itemParagraph = list.Items[contalis];

                    //        itemParagraph.Alignment = Alignment.both;
                    //        itemParagraph.Append("\n");
                    //        itemParagraph.Append("Rap " + contalis).Append("\n");

                    //    }

                    //    document.InsertList(list);
                    //}





                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));
                        
                        

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }


                    //document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        var wordApp = new Microsoft.Office.Interop.Word.Application();

                        var wordDocument = wordApp.Documents.Open(docxPath);

                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();

                        message = pdfPath;
                    }
                    */
                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerDocumentoOficioReiterativo(string XID_OFICIO_INSPECCION = "", string TIPO_REPORTE = "0", string XID_TIPO_INSPECCION = "", string XID_TIPO_ACTIVIDAD_DS = "0")
        {

            bool flag = true;
            string error_mensaje = "";
            try
            {
                string message = "";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    foreach (string objTipoReporte in TIPO_REPORTE.Split(','))
                    {
                        if (SaveWordFisicoNavAerea(XID_OFICIO_INSPECCION, Convert.ToInt32(objTipoReporte), XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            flag = false;
                        }
                    }
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    foreach (string objTipoReporte in TIPO_REPORTE.Split(','))
                    {
                        if (SaveWordFisicoAVSEC(XID_OFICIO_INSPECCION, Convert.ToInt32(objTipoReporte), XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            flag = false;
                        }
                    }
                }
                else
                {
                    foreach (string objTipoReporte in TIPO_REPORTE.Split(','))
                    {
                        if (SaveWordFisicoReiterativo(XID_OFICIO_INSPECCION, Convert.ToInt32(objTipoReporte), XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            flag = false;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                error_mensaje = ex.Message;
                flag = false;
            }
            return Json(new
            {
                error_mensaje = error_mensaje,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);


        }

        [UserSystem]
        public bool SaveWordFisicoReiterativo(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";

                
                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));



                    System.Data.DataTable datatable = new System.Data.DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });
                                        
                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN + ".",
                                    obj

                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    obj

                                );
                            }


                        }

                        datatable.Rows.Add
                        (
                            "",
                            objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                        );
                    }

                    Novacode.Table t = document.Tables[0];


                    Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 425.0);
                    table.SetColumnWidth(1, 8477.0);

                    for (int row = 0; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 28.4;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 577.0;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                        }
                    }

                    t.Remove();

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {                        
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            if ( oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPM )
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            
                        }
                        else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPO)
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            
                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);                            
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }
                        
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new Novacode.CustomProperty("_DES_CARGO_INS_FIRMA", oficio_inspeccion.DES_CARG_INSPEC));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_DES_CARGO_INS_FIRMA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }


                    //document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        
                        var wordApp = new Microsoft.Office.Interop.Word.Application();
                        
                        var wordDocument = wordApp.Documents.Open(docxPath);
                        
                        
                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);
                            
                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();
                        
                        message = pdfPath;
                        
                    }
                    */
                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerDocumentoOficioReiterativoBase(string XID_OFICIO_INSPECCION = "", string TIPO_REPORTE = "0", string XID_TIPO_INSPECCION = "", string XID_TIPO_ACTIVIDAD_DS = "")
        {

            bool flag = true;
            string error_mensaje = "";
            BEReporte beReporte = new BEReporte();

            try
            {
                string message = "";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


                foreach (string objTipoReporte in TIPO_REPORTE.Split(','))
                {
                    if (SaveWordFisicoBaseReiterativo(XID_OFICIO_INSPECCION, Convert.ToInt32(objTipoReporte), XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out message))
                    {
                        error_mensaje = "Se guardo con exito!";
                    }
                    else
                    {
                        error_mensaje = "No se pudo guardar el documento";
                        flag = false;
                    }
                }

            }
            catch (Exception ex)
            {
                error_mensaje = ex.Message;
                flag = false;
            }
            return Json(new
            {
                error_mensaje = error_mensaje,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveWordFisicoBaseReiterativo(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Base = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];


                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;

                //Ruta_Documento_Carga = @"D:\AAA";

                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(XID_OFICIO_INSPECCION);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Base + ".docx";

                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));

                    if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {

                        int cont_tabla = -1;

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {
                            cont_tabla = cont_tabla + 1;

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });
                                                        
                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {

                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }

                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);
                            table.Design = t.Design;
                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 562.0);
                            table.SetColumnWidth(1, 8222.0);

                            table.SetTableCellMargin(TableCellMarginType.left, 0);
                            table.SetTableCellMargin(TableCellMarginType.right, 0);

                            table.Rows[0].Cells[0].Paragraphs.First().Append(objCoordTecnica.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).UnderlineStyle(UnderlineStyle.singleLine).Bold();
                            table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                            table.Rows[0].Cells[0].Width = 585.6;
                            table.Rows[0].Height = 21.333333333333332;
                            table.Rows[0].MinHeight = 21.333333333333332;
                            table.Rows[0].MergeCells(0, 1);
                           


                            for (int row = 1; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {

                                        table.Rows[row].Cells[cell].Width = 37.466666666666669;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {

                                        table.Rows[row].Cells[cell].Width = 548.13333333333333;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }
                            if (cont_tabla == 0)
                            {
                                t.Remove();

                            }

                        }


                    }
                    else
                    {

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });
                                                        
                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {
                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }

                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 425.0);
                            table.SetColumnWidth(1, 8477.0);

                            for (int row = 0; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 28.4;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 567.0;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }


                            t.Remove();


                        }

                    }




                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.l_GENM_TIPO_INSPECCION[0].XID_COORDITECGIRO_TIPINSPEC));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {

                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }

                    /*string nombre_oficios = oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    nombre_oficios = nombre_oficios.Replace("0x02", "");*/

                    //string rutax = Ruta_Documento_Carga_Oficio + @"\Hola.docx";
                    //document.SaveAs(string.Format(@"D:\AAA\{0}.doc", "Odfico"));
                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    //document.SaveAs(rutax);

                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        var wordApp = new Microsoft.Office.Interop.Word.Application();

                        var wordDocument = wordApp.Documents.Open(docxPath);

                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();

                        message = pdfPath;
                    }
                    */
                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToWord(string XID_OFICIO_INSPECCION, string XID_TIPO_INSPECCION, int TIPO_REPORTE = 0, string XID_TIPO_ACTIVIDAD_DS = "0")
        {

            //string fileName = @"D:\AAA\OFICIO_PLANTILLA_2017_OPERADOR.docx";
            string carpeta = "";
            string cod_oficio = "";

            cod_oficio = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            //int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION.Trim(), VariablesWeb.AuthKey));

            int Id_Tipo_Inspeccion = 0;

            if (Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_Complementaria || Convert.ToInt32(XID_TIPO_ACTIVIDAD_DS) == (int)EnumTipoActividad.Id_NoProgramada)
            {
                Id_Tipo_Inspeccion = Convert.ToInt32(XID_TIPO_INSPECCION);
            }
            else
            {
                var valida_ti = DataUtil.ObjectToInt32(XID_TIPO_INSPECCION);

                if (Convert.ToInt32(valida_ti) == 0)
                {
                    Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                }
                else
                {
                    Id_Tipo_Inspeccion = Convert.ToInt32(XID_TIPO_INSPECCION);    
                }

                
            }

            int Id_Inspec_Base = (int)EnumTipoInspeccion.IdInspeccionBase;
            int Id_Inspec_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int Id_Inspec_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int Id_Inspec_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int Id_Inspec_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int Id_Inspec_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int Id_Inspec_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

            Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS,out carpeta);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

            string carpeta_coord = carpeta;


            string Ruta_Documento_Carga = @"\\" + server
                + @"\" + carpeta_coord
                ;


            string name_reporte = "";

            if (TIPO_REPORTE == 1)
            {
                name_reporte = "_ARCHIVO";
            }
            else
            {
                name_reporte = "_OPERADOR";
            }

            string anio_pv = "";
            int tam_var = 0;
            string anio = "";
            string Ruta_Documento_Carga_Oficio = "";

            

            if (Id_Tipo_Inspeccion == Id_Inspec_Base || Id_Tipo_Inspeccion == Id_Inspec_CIAC || Id_Tipo_Inspeccion == Id_Inspec_OMA || Id_Tipo_Inspeccion == Id_Inspec_OMAE || Id_Tipo_Inspeccion == Id_Inspec_CITM || Id_Tipo_Inspeccion == Id_Inspec_CIAC1 || Id_Tipo_Inspeccion == Id_Inspec_CIAC2)
            {
                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(XID_OFICIO_INSPECCION);

                anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                tam_var = anio_pv.Length;
                anio = anio_pv.Substring((tam_var - 4), 4);

                Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                string Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + oficio_inspeccion.REFERENCIA_5;
                string pdfPath = Ruta_Documento + name_reporte + ".docx";

                FileStream fileStream = new FileStream(pdfPath, FileMode.Open);

                MemoryStream memStream = new MemoryStream();
                memStream.SetLength(fileStream.Length);
                fileStream.Read(memStream.GetBuffer(), 0, (int)fileStream.Length);

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                //Response.AddHeader("Content-Disposition", "attachment; filename=myfile.docx");
                Response.AddHeader("Content-Disposition", "attachment; filename=" + oficio_inspeccion.REFERENCIA_5 + name_reporte + ".docx");
                Response.BinaryWrite(memStream.ToArray());
                memStream.Close();
                Response.End();
                fileStream.Close();
               
            }
            else
            {
                
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);

                    anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                    tam_var = anio_pv.Length;
                    anio = anio_pv.Substring((tam_var - 4), 4);

                    Ruta_Documento_Carga_Oficio = @"\\" + server
                        + @"\" + carpeta_coord + @"\" + anio;


                    string Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + oficio_inspeccion.REFERENCIA_5;
                    string pdfPath = Ruta_Documento + name_reporte + ".docx";
                    FileStream fileStream = new FileStream(pdfPath, FileMode.Open);

                    MemoryStream memStream = new MemoryStream();
                    memStream.SetLength(fileStream.Length);
                    fileStream.Read(memStream.GetBuffer(), 0, (int)fileStream.Length);

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    //Response.AddHeader("Content-Disposition", "attachment; filename=myfile.docx");
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + oficio_inspeccion.REFERENCIA_5 + name_reporte + ".docx");
                    Response.BinaryWrite(memStream.ToArray());
                    memStream.Close();
                    Response.End();
                    fileStream.Close();

                }
                else
                {
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        string Ruta_Documento = "";
                        T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                        anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                        tam_var = anio_pv.Length;
                        anio = anio_pv.Substring((tam_var - 4), 4);

                        Ruta_Documento_Carga_Oficio = @"\\" + server
                        + @"\" + carpeta_coord + @"\" + anio;

                        if (anio == "2017")
                        {
                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + oficio_inspeccion.REFERENCIA_5;                                                        
                        }
                        else
                        {
                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + cod_oficio + "_" + oficio_inspeccion.REFERENCIA_5; 
                        }

                        string pdfPath = Ruta_Documento + name_reporte + ".docx";
                        FileStream fileStream = new FileStream(pdfPath, FileMode.Open);

                        MemoryStream memStream = new MemoryStream();
                        memStream.SetLength(fileStream.Length);
                        fileStream.Read(memStream.GetBuffer(), 0, (int)fileStream.Length);

                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        //Response.AddHeader("Content-Disposition", "attachment; filename=myfile.docx");
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + oficio_inspeccion.REFERENCIA_5 + name_reporte + ".docx");
                        Response.BinaryWrite(memStream.ToArray());
                        memStream.Close();
                        Response.End();
                        fileStream.Close();

                    }
                    else
                    {
                        T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                        anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                        tam_var = anio_pv.Length;
                        anio = anio_pv.Substring((tam_var - 4), 4);

                        Ruta_Documento_Carga_Oficio = @"\\" + server
                            + @"\" + carpeta_coord + @"\" + anio;


                        string Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + oficio_inspeccion.REFERENCIA_5;
                        string pdfPath = Ruta_Documento + name_reporte + ".docx";
                        FileStream fileStream = new FileStream(pdfPath, FileMode.Open);

                        MemoryStream memStream = new MemoryStream();
                        memStream.SetLength(fileStream.Length);
                        fileStream.Read(memStream.GetBuffer(), 0, (int)fileStream.Length);

                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        //Response.AddHeader("Content-Disposition", "attachment; filename=myfile.docx");
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + oficio_inspeccion.REFERENCIA_5 + name_reporte + ".docx");
                        Response.BinaryWrite(memStream.ToArray());
                        memStream.Close();
                        Response.End();
                        fileStream.Close();
                    }
                    
                    
                }
                
                

                

            }


            
            
            return View();
        }

        [UserSystem]
        public bool SaveWordFisicoNavAerea(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, string XID_TIPO_ACTIVIDAD_DS, out string message)
        {
            try
            {
                string cod_oficio = "";
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, XID_TIPO_INSPECCION, XID_TIPO_ACTIVIDAD_DS, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

                cod_oficio = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION.Trim(),VariablesWeb.AuthKey);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Programa de Vigilancia – Navegación Aérea"));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DEPENDENCIA", oficio_inspeccion.DEPENDENCIA));


                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_PARRAFO_1", oficio_inspeccion.PARRAFO_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    System.Data.DataTable datatable = new System.Data.DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });
                                        
                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN + ".",
                                    obj

                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    obj

                                );
                            }


                        }

                        datatable.Rows.Add
                        (
                            "",
                            objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO
                        );
                        datatable.Rows.Add
                        (
                            "",
                            ""
                        );
                    }

                    Novacode.Table t = document.Tables[0];


                    Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 422.0);
                    table.SetColumnWidth(1, 8362.0);

                    table.SetTableCellMargin(TableCellMarginType.left, 0);
                    table.SetTableCellMargin(TableCellMarginType.right, 0);

                    table.Rows[0].Cells[0].Paragraphs.First().Append(oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                    table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                    table.Rows[0].Cells[0].Width = 585.6;
                    table.Rows[0].Height = 21.333333333333332;
                    table.Rows[0].MinHeight = 21.333333333333332;
                    table.Rows[0].MergeCells(0, 1);

                    for (int row = 1; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 28.133333333333333;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 557.4666666666667;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                        }
                    }


                    t.Remove();

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        
                        copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("CTNAV").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        
                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }
                                        
                    //document.SaveAs(string.Format(@"D:\AAA\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));
                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", cod_oficio + "_" + oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    //string Ruta_Documento = @"D:\AAA" + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;
                    /*
                    string Ruta_Documento = Ruta_Documento_Carga + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte;

                    string docxPath = Ruta_Documento + ".docx";
                    string pdfPath = Ruta_Documento + ".pdf";


                    if (!System.IO.File.Exists(fileName))
                    {
                        message = "No se genero el documento de Oficio";
                        return false;
                    }
                    else
                    {
                        
                        var wordApp = new Microsoft.Office.Interop.Word.Application();
                        
                        var wordDocument = wordApp.Documents.Open(docxPath);
                        
                        
                        wordDocument.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);
                            
                        wordDocument.Close(Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges,
                                    Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat, false);

                        wordApp.Quit();
                        
                        message = pdfPath;
                        
                    }
                    */
                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }


    }
}


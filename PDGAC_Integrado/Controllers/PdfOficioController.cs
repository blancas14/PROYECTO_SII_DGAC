using Entidades;
using iTextSharp.text;
using iTextSharp.text.pdf;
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
    public class PdfOficioController : baseController
    {
        //
        // GET: /PdfOficio/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerDocumentoOficioReiterativo(string XID_OFICIO_INSPECCION = "", string TIPO_REPORTE = "0", string XID_TIPO_INSPECCION = "")
        {

            bool flag = true;
            string error_mensaje = "";
            try
            {
                string message = "";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                foreach (string objTipoReporte in TIPO_REPORTE.Split(','))
                {
                    if (SaveWordFisicoReiterativo(XID_OFICIO_INSPECCION, Convert.ToInt32(objTipoReporte), XID_TIPO_INSPECCION, out message))
                    {
                        error_mensaje = "Exito al generar el Ofico" + message;
                    }
                    else
                    {
                        error_mensaje = "Se genero el Oficio sin el Word" + message;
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
        public bool SaveWordFisicoReiterativo(string XID_OFICIO_INSPECCION, int TIPO_REPORTE, string XID_TIPO_INSPECCION, out string message)
        {
            string fileName = "";
            string carpeta = "";
            string Tipo_Letra = "Arial";

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            message = "";

            T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);
            /*
            fileName = @"D:\AAA\NEW_PDF.pdf";
            
            Document doc = new Document();

            PdfWriter writer = PdfWriter.GetInstance(doc,
                    new FileStream(fileName, FileMode.Create));

            doc.Open();

            doc.SetPageSize(iTextSharp.text.PageSize.A4);

            FontFactory.RegisterDirectories();
            Font tipo_letra = new Font(FontFactory.GetFont("Frutiger-Light",11, Font.NORMAL));

            Paragraph parrafo = new Paragraph();

            parrafo.Add("Lima Lima ehdheyh de hdyedhyedhe hyhd");
            parrafo.Font = tipo_letra;
            doc.Add(parrafo);

            doc.Close();
            writer.Close();
            */

            string oldFile = @"D:\AAA\OLD_PDF.pdf"; ;
            string newFile = @"D:\AAA\NEW_PDF.pdf"; ;

            PdfReader reader = new PdfReader(oldFile);
            Rectangle size = reader.GetPageSizeWithRotation(1);
            Document document = new Document(size);

            // open the writer
            FileStream fs = new FileStream(newFile, FileMode.Create, FileAccess.Write);
            PdfWriter writer = PdfWriter.GetInstance(document, fs);
            document.Open();

            // the pdf content
            PdfContentByte cb = writer.DirectContent;

            // select the font properties
            BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            cb.SetColorFill(BaseColor.DARK_GRAY);
            cb.SetFontAndSize(bf, 8);

            cb.BeginText();
            string text = "Some random blablablabla...";
            // put the alignment and coordinates here
            cb.ShowTextAligned(1, text, 520, 640, 0);
            cb.EndText();
            cb.BeginText();
            text = "Other random blabla...";
            // put the alignment and coordinates here
            cb.ShowTextAligned(2, text, 100, 200, 0);
            cb.EndText();

            document.Close();
            fs.Close();
            writer.Close();
            reader.Close();

            //Document doc = new Document(iTextSharp.text.PageSize.A4);
            ///*
            //System.IO.FileStream file =
            //    new System.IO.FileStream(Server.MapPath("~/Pdf/PdfSample") +
            //    DateTime.Now.ToString("ddMMyyHHmmss") + ".pdf",
            //    System.IO.FileMode.OpenOrCreate);
            //*/
            //PdfWriter writer = PdfWriter.GetInstance(doc,
            //        new FileStream(fileName, FileMode.Create));
           
            //PdfWriter writer = PdfWriter.GetInstance(doc, file);
            // calling PDFFooter class to Include in document
            //writer.PageEvent = new PDFFooter();
            //doc.Open();
            //PdfPTable tab = new PdfPTable(3);
                        
            //PdfPCell cell = new PdfPCell(new Phrase("HeaderSSSS",
            //                    new Font(Font.FontFamily.HELVETICA, 24F)));
            //cell.Colspan = 3;
            //cell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
            //Style
            //cell.BorderColor = new BaseColor(System.Drawing.Color.Red);
            //cell.Border = Rectangle.BOTTOM_BORDER; // | Rectangle.TOP_BORDER;
            //cell.BorderWidthBottom = 3f;
            //tab.AddCell(cell);
            //row 1
            //tab.AddCell("R1C1");
            //tab.AddCell("R1C2");
            //tab.AddCell("R1C3");
            //row 2
            //tab.AddCell("R2C1");
            //tab.AddCell("R2C2");
            //tab.AddCell("R2C3");
            //cell = new PdfPCell();
            //cell.Colspan = 3;
            //iTextSharp.text.List pdfList = new List(List.UNORDERED);
            //pdfList.Add(new iTextSharp.text.ListItem(new Phrase("Unorder List 1")));
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //pdfList.Add("Unorder List 2");
            //pdfList.Add("Unorder List 3");
            //pdfList.Add("Unorder List 4");
            //cell.AddElement(pdfList);
            //tab.AddCell(cell);
            //doc.Add(tab);
            //doc.Close();
            //file.Close();    

            //iTextSharp.text.Font tipo_letra = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA)

            
            

            return true;
        }

    }


    public class PDFFooter : PdfPageEventHelper
    {
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            base.OnOpenDocument(writer, document);
            PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);
        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document document)
        {
            base.OnStartPage(writer, document);
        }

        // write on end of each page
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);
            PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Footer"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Bottom, writer.DirectContent);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);
        } 
    }

}

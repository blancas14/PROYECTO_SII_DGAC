using Entidades;
using Entidades.Helpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class ContenidoListaDSAController : Controller
    {
        public T_GENM_INSPECCION_LISTA_DSA o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

        [HttpGet]
        public ActionResult Index(string Index = "")
        {
            T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
            o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = Index;
            o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica(o_Lista_Verificacion);

            T_GENM_CONTENIDO_LISTA_DSA o_Contenido = new T_GENM_CONTENIDO_LISTA_DSA();
            o_Contenido.XID_LISTA_VERIFICACION_DSA = o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA;
            o_Contenido.DESC_LISTA = o_Lista_Verificacion.DESCRIPCION_LISTA;
            o_Contenido.ID_TIPO_CONFIGURACION = o_Lista_Verificacion.ID_TIPO_CONFIGURACION;
            o_Contenido.l_T_Contenido_Lista_DSA = new List<T_GENM_CONTENIDO_LISTA_DSA>();

            return View(o_Contenido);
        }

        public JsonResult ListarTree(string Index)
        {
            List<T_GENM_CONTENIDO_LISTA_DSA> listaOpcion = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_sel_contenido_lista_veri(Index);



            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_CONTENIDO_LISTA_DSA menu in
                (from o in listaOpcion where o.ID_CONTENIDO_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        public BETreeView ConstruirNodos(T_GENM_CONTENIDO_LISTA_DSA nodo, List<T_GENM_CONTENIDO_LISTA_DSA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_CONTENIDO_LISTA_DSA> listaOpciones = (from o in listaOpcion
                                                              where o.ID_CONTENIDO_ORIGEN == nodo.ID_CONTENIDO_LISTA_DSA
                                                              orderby Convert.ToInt32(o.ORDEN) ascending
                                                              select o).ToList<T_GENM_CONTENIDO_LISTA_DSA>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_CONTENIDO_LISTA_DSA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.REFERENCIA + ' ' + nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GENM_CONTENIDO_LISTA_DSA n in listaOpciones)
            {
                lista.Add(ConstruirNodos(n, listaOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }

        [HttpPost]
        public JsonResult MoverOpcionGrupo(string Id_Opcion_Source, string Id_Opcion_Target, string Posicion)
        {
            try
            {
                new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_actualizar_movimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
                VariablesWeb.oT_Genm_Usuario.ID_USUARIO, DateTime.Now);
            }
            catch (Exception ex)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", ex.Message);

                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true
            }, JsonRequestBehavior.AllowGet);


        }

        public ActionResult Contenido(string Index = "")
        {
            T_GENM_CONTENIDO_LISTA_DSA o_GENM_CONTENIDO_LISTA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_DSA();
                o_GENM_CONTENIDO_LISTA.XID_CONTENIDO_LISTA_DSA = Index;
                o_GENM_CONTENIDO_LISTA.T_GENM_RAP_LISTA_DSA = new T_GENM_RAP_LISTA_DSA_LN().prd_sel_rap_lista_dsa();
            }
            else
            {

                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_DSA();
                o_GENM_CONTENIDO_LISTA.XID_CONTENIDO_LISTA_DSA = Index;
                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_get_contenido_lista(o_GENM_CONTENIDO_LISTA);
                o_GENM_CONTENIDO_LISTA.T_GENM_RAP_LISTA_DSA = new T_GENM_RAP_LISTA_DSA_LN().prd_sel_rap_lista_dsa();
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("Contenido", o_GENM_CONTENIDO_LISTA);
            }

            return View(o_GENM_CONTENIDO_LISTA);
        }

        public JsonResult SaveContenido(T_GENM_CONTENIDO_LISTA_DSA objContenidoLista)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objContenidoLista.FEC_REG = DateTime.Now;
                objContenidoLista.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objContenidoLista.XID_CONTENIDO_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    objContenidoLista.FEC_REG = Variables.FechaHoy;
                    objContenidoLista.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenidoLista.FLG_ESTADO = true;
                    objContenidoLista.ORDEN = 0;
                    //objContenidoLista.XID_CONTENEDOR_DSA = objContenidoLista.ID_CONTENEDORES_DSA == null ? "0" : String.Join(",", objContenidoLista.ID_CONTENEDORES_DSA.ToArray());
                    result = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_inserta_contenido(objContenidoLista);
                }
                else
                {
                    objContenidoLista.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenidoLista.FEC_ACT = Variables.FechaHoy;
                    //objContenidoLista.XID_CONTENEDOR_DSA = objContenidoLista.ID_CONTENEDORES_DSA == null ? "0" : String.Join(",", objContenidoLista.ID_CONTENEDORES_DSA.ToArray());
                    result = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_actualiza_contenido(objContenidoLista);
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
                listaverificacion = objContenidoLista.XID_LISTA_VERIFICACION_DSA.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DetalleContenido(string Index = "")
        {
            T_GEND_DET_CONTENEDOR_DSA o_GEND_DET_CONTENIDO_LISTA = null;


            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GEND_DET_CONTENIDO_LISTA = new T_GEND_DET_CONTENEDOR_DSA();
                o_GEND_DET_CONTENIDO_LISTA.XID_CONTENIDO_LISTA_DSA = Index;
                o_GEND_DET_CONTENIDO_LISTA = new T_GEND_DET_CONTENEDOR_DSA_LN().prd_get_det_contenido_lista(o_GEND_DET_CONTENIDO_LISTA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleContenido", o_GEND_DET_CONTENIDO_LISTA);
            }

            return View(o_GEND_DET_CONTENIDO_LISTA);
        }

        public JsonResult SaveDetContenido(T_GEND_DET_CONTENEDOR_DSA objContenidoLista)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objContenidoLista.FEC_REG = DateTime.Now;
                objContenidoLista.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objContenidoLista.XID_CONTENIDO_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    objContenidoLista.FEC_REG = Variables.FechaHoy;
                    objContenidoLista.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenidoLista.XID_CONTENEDOR_DSA = objContenidoLista.ID_CONTENEDORES_DSA == null ? "0" : String.Join(",", objContenidoLista.ID_CONTENEDORES_DSA.ToArray());
                    result = new T_GEND_DET_CONTENEDOR_DSA_LN().prd_inserta_det_contenido(objContenidoLista);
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
                //listaverificacion = objContenidoLista.XID_LISTA_VERIFICACION_DSA.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PartialViewVistaPrevia(string XID_LISTA_VERIFICACION_DSA, int ID_TIPO_CONFIGURACION = 0)
        {
            var lGenmContenidoListaDSA = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_recursividad_lista(XID_LISTA_VERIFICACION_DSA);
            ViewData["V_ID_TIPO_CONFIGURACION"] = ID_TIPO_CONFIGURACION;

            return PartialView("_VistaPrevia", lGenmContenidoListaDSA);
        }

        [HttpPost]
        // ¨PREGUNTAR COMO ESTA LA VARIABLE
        public JsonResult VistaPrevia(string XID_LISTA_VERIFICACION_DSA)
        {
            string resultado = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_ver_lista_dsa(XID_LISTA_VERIFICACION_DSA).ToString();

            return Json(new { resultado = resultado });
        }

        public ActionResult DescargarListaVerificacion(string Index = "", int Id_Tipo_Configuracion = 0)
        {
            try
            {
                string Name_Reporte = "";

                if (Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoSMS)
                {
                    // Name_Reporte = "PlanVigilancia/rptPlantillaSMS.rdl"; 

                    byte[] buffer = CreatePDFSMS(Index);

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(buffer);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=rptPlantillaSMS.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    return new FileStreamResult(Response.OutputStream, "application/pdf");

                }
                else if (Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoAga_01)
                {
                    Name_Reporte = "PlanVigilancia/rptPlantillaAga_01.rdl";
                }
                else if (Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoNav)
                {
                    Name_Reporte = "PlanVigilancia/rptPlantillaLVNav.rdl";
                }
                else if (Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoUmbral)
                {
                    Name_Reporte = "PlanVigilancia/rptPlantillaLVUmbral.rdl";
                }
                else
                {
                    //Name_Reporte = "PlanVigilancia/rptPlantillaLV.rdl";

                    byte[] buffer = CreatePDFRBS(Index);

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(buffer);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=rptPlantillaLV.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }


                byte[] ArrayReporte = ReportArray(Index, Name_Reporte);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }

            }
            catch (Exception)
            {
                return HttpNotFound();
            }


        }


        private byte[] ReportArray(string In_Lista_Verificacion, string Name_Reporte)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = Name_Reporte;
                beReporte.RUTA_REPORTE = "";
                string Id_Lista_Verificacion = CShrapEncryption.DecryptString(In_Lista_Verificacion, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_LISTA_VERIFICACION", Str_Value = Id_Lista_Verificacion });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        // Método para agregar encabezados de tabla
        private void AddTableHeader(iTextSharp.text.pdf.PdfPTable table, string text, int colspan, int rowspan = 1)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD)))
            {
                BackgroundColor = new iTextSharp.text.BaseColor(192, 192, 192), // Gris claro
                HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Colspan = colspan,
                Rowspan = rowspan,
            };
            table.AddCell(cell);
        }

        private void AddTableHeaderRotacion(iTextSharp.text.pdf.PdfPTable table, string text, int colspan, int rowspan = 1, int rotation = 0)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD)))
            {
                BackgroundColor = new iTextSharp.text.BaseColor(192, 192, 192), // Gris claro
                HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Colspan = colspan,
                Rowspan = rowspan,
                Rotation = rotation
            };
            
            table.AddCell(cell);
        }


        private static void AddLeyendaRow(iTextSharp.text.pdf.PdfPTable table, string text, BaseColor backgroundColor)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD)))
            {
                BackgroundColor = backgroundColor,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
            };
            table.AddCell(cell);
        }

        public string RemoveHtmlTags(string input)
        {
            //return Regex.Replace(input, "<.*?>|&nbsp;", string.Empty);
            return Regex.Replace(input, @"<p[^>]*>|</p>|<br>|<.*?>", string.Empty, RegexOptions.IgnoreCase)
                .Replace("&nbsp;", " ");
        }

        public class ManejadorEncabezado : PdfPageEventHelper
        {
            private readonly T_GENM_INSPECCION_LISTA_DSA _objInspeccion;

            // Constructor para inicializar los datos dinámicos
            public ManejadorEncabezado(T_GENM_INSPECCION_LISTA_DSA objInspeccion)
            {
                _objInspeccion = objInspeccion;
            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                PdfContentByte cb = writer.DirectContent;
                iTextSharp.text.Rectangle pageSize = document.PageSize;

                // Agregar el encabezado
                AgregarEncabezado(cb, pageSize);
            }

            private void AgregarEncabezado(PdfContentByte cb, iTextSharp.text.Rectangle pageSize)
            {
                try
                {
                    // Ruta de la imagen (cambia esto por la ruta de tu logo)
                    string rutaImagen = AppDomain.CurrentDomain.BaseDirectory + "/Images/logo_mtc.jpg";
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaImagen);

                    // Ajustar tamaño y posición de la imagen
                    logo.ScaleToFit(200f, 150f); // Cambia el tamaño de la imagen
                    logo.SetAbsolutePosition(pageSize.GetLeft(25), pageSize.GetTop(10) - logo.ScaledHeight); // Posición

                    cb.AddImage(logo); // Añadir la imagen al contenido

                    // Agregar texto al encabezado
                    BaseFont fuenteBase = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb.BeginText();
                    cb.SetFontAndSize(fuenteBase, 8);

                    // Texto dinámico (hora, fecha, etc.)
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Hora: {System.DateTime.Now.ToString("HH:mm")}", pageSize.GetRight(40), pageSize.GetTop(10), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Fecha: {System.DateTime.Now.ToString("dd/MM/yyyy")}", pageSize.GetRight(40), pageSize.GetTop(25), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, _objInspeccion.NUMERO_GEN + " - " + _objInspeccion.ANIO_GEN, pageSize.GetRight(40), pageSize.GetTop(40), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, "O.I. : " + _objInspeccion.NUMERO_OI, pageSize.GetRight(40), pageSize.GetTop(55), 0);

                    cb.EndText();
                }
                catch
                {
                    Console.WriteLine("Error al agregar el encabezado.");
                }
            }
        }

        private byte[] CreatePDFSMS(string Index = "")
        {
            T_GENM_INSPECCION_LISTA_DSA listado = new T_GENM_INSPECCION_LISTA_DSA();
            listado.XID_ACTIVIDAD_DS = Index;
            
            MemoryStream memStream = new MemoryStream();
            byte[] pdfBytes;

            Document document = new Document(iTextSharp.text.PageSize.A4, 20, 20, 60, 25);
            PdfWriter wri = PdfWriter.GetInstance(document, memStream);

            // Asignar el manejador de eventos personalizado para el encabezado
            wri.PageEvent = new ManejadorEncabezado(listado);

            document.Open();

            try
            {
                // Fuente con tamaño reducido 

                listado.o_T_GENM_LISTA_VERIFICACION_DSA = new T_GENM_LISTA_VERIFICACION_DSA();
                listado.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA = Index;

                var datolista = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica(listado.o_T_GENM_LISTA_VERIFICACION_DSA); 

                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 7); // Tamaño reducido

                int cantidad = 0;
                decimal puntos = 0;

                var table = new iTextSharp.text.pdf.PdfPTable(4);
                table.WidthPercentage = 100;
                AddTableHeader(table, $"MODELO DE {datolista.DESCRIPCION_LISTA} - {datolista.NOMBRE_LISTA}", 4);
                //AddTableHeader(table, "MODELO DE LV SMS-OMA", 4);
                AddTableHeader(table, "1. Nombre del PSA:", 2);
                AddTableHeader(table, "2. Lugar:", 2);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                AddTableHeader(table, "3. Representante del PSA:", 2);
                AddTableHeader(table, "4. Teléfono:", 1);
                AddTableHeader(table, "5. Email:", 1);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                AddTableHeader(table, "6. Fecha:", 1);
                AddTableHeader(table, "7. Inspector(es) DGAC:", 3);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                });

                document.Add(table);

                document.Add(new iTextSharp.text.Paragraph(" "));

                List<T_GENM_CONTENIDO_LISTA_DSA> listaOpcion = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_sel_contenido_lista_veri(listado.XID_ACTIVIDAD_DS);
        

                var listaContenido1 = listaOpcion.Where(o => o.ID_CONTENIDO_ORIGEN == 0).OrderBy(o => o.ORDEN).ToList();
                var listaContenido2 = listaOpcion.Where(o => o.ID_CONTENIDO_ORIGEN != 0).OrderBy(o => o.ORDEN).ToList();

                foreach (var item1 in listaContenido1)
                {
                    // Tabla principal
                    var table1 = new iTextSharp.text.pdf.PdfPTable(1);
                    table1.WidthPercentage = 100;

                    AddTableHeader(table1, RemoveHtmlTags(item1.REFERENCIA), 2);

                    document.Add(table1);

                    foreach (var item2 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item1.ID_CONTENIDO_LISTA_DSA).ToList())
                    {
                        // Tabla secundaria
                        var table2 = new iTextSharp.text.pdf.PdfPTable(1);
                        table2.WidthPercentage = 100;

                        AddTableHeader(table2, RemoveHtmlTags(item2.REFERENCIA), 2);

                        document.Add(table2);

                        // Tabla de evaluación 
                        foreach (var item3 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA).ToList()) //&& p.FLG_ORIENTACION == true
                        {
                            int rowspan = listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item3.ID_CONTENIDO_LISTA_DSA).Count() + 1;

                            var table3 = new iTextSharp.text.pdf.PdfPTable(9); // Número de columnas según sea necesario
                            float[] columnWidths = { 0.7f, 0.2f, 0.5f, 1.7f, 0.47f, 0.38f, 0.38f, 1f, 1f }; // Ajusta las proporciones de las columnas
                            table3.SetWidths(columnWidths);

                            table3.WidthPercentage = 100;

                            // Añadir celdas de encabezado con color de fondo gris
                            //AddTableHeaderRotacion(table3, "Evaluación", 1, rowspan, 90);
                            AddTableHeader(table3, "Evaluación", 1, rowspan);
                            AddTableHeader(table3, "Indicadores de cumplimiento y rendimiento", 3);
                            AddTableHeader(table3, "Eficacia", 1);
                            AddTableHeader(table3, "Peso", 1);
                            AddTableHeader(table3, "Puntos", 1);
                            AddTableHeader(table3, "¿Cómo se logra?", 1);
                            AddTableHeader(table3, "Comentarios", 1);

                            // Agregar filas con los datos
                            foreach (var item4 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item3.ID_CONTENIDO_LISTA_DSA).ToList())
                            {
                                cantidad = cantidad + 1;
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(cantidad.ToString(), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                var phrase = new iTextSharp.text.Phrase();
                                if (!string.IsNullOrWhiteSpace(item4.INDICE))
                                {
                                    phrase.Add(new iTextSharp.text.Chunk(item4.INDICE + "\n", fontNormal));
                                }
                                phrase.Add(new iTextSharp.text.Chunk(item4.DESC_RAP_LISTA, fontNormal));
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(phrase)
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                //table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.REFERENCIA), fontNormal))
                                //{
                                //    HorizontalAlignment = Element.ALIGN_CENTER
                                //});

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.DESCRIPCION), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                });

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("", fontNormal))
                                {
                                    //BackgroundColor = colorCelda,
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("", fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("", fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("", fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                });
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("", fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                });
                            }

                            document.Add(table3);

                            T_MAE_BUSQUEDA_LV o_Busqueda = null;
                            string _index = CShrapEncryption.EncryptString(Convert.ToString(item3.ID_CONTENIDO_LISTA_DSA), VariablesWeb.AuthKey);
                            o_Busqueda = new T_MAE_BUSQUEDA_LV_LN().prd_get_busqueda(_index);

                            // Buscar el texto de la búsqueda 
                            var texto_busqueda = o_Busqueda.DESCRIPCION;

                            var table4 = new iTextSharp.text.pdf.PdfPTable(9);
                            table4.WidthPercentage = 100;

                            // Fila de Orientación y Subencabezados
                            //AddTableHeaderRotacion(table4, "Orientación", 1, 4, 90);
                            AddTableHeader(table4, "Orientación", 1, 4);
                            AddTableHeader(table4, "¿Qué buscar?", 8);

                            // Dividir el texto en base al carácter '-'
                            string removedHtml = RemoveHtmlTags(texto_busqueda);
                            string[] items = removedHtml.Split('-');
                            items = items.Skip(1).ToArray();
                            string resultado = string.Join(Environment.NewLine, items.Select(item => "- " + item));

                            // Mostrar la lista
                            table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                            {
                                Colspan = 8
                            });

                            string[] subHeaders = { "Presente (P)", "Adecuado (S)", "Operativo (O)", "Eficaz (E)" };
                            foreach (var header in subHeaders)
                            {
                                AddTableHeader(table4, header, 2);
                            }

                            /*
                            table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                            {
                                Colspan = 2,
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            }
                            );

                            table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                            {
                                Colspan = 2,
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            }
                            );

                            table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                            {
                                Colspan = 2,
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            }
                            );

                            table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                            {
                                Colspan = 2,
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            }
                            );
                            */
                            List<T_GENM_ORIENTACION_LV> l_Orientacion = null;
                            l_Orientacion = new T_GENM_ORIENTACION_LV_LN().prd_get_orientacion(_index);
                            foreach (var orientacion in l_Orientacion.Where(o => o.ID_CONTENIDO_LISTA_DSA == item3.ID_CONTENIDO_LISTA_DSA).ToList())
                            {
                                table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(orientacion.DESCRIPCION), fontNormal))
                                {
                                    Colspan = 2,
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                }
                                );
                            }

                            document.Add(table4);
                        }
                    }
                }


                var table5 = new iTextSharp.text.pdf.PdfPTable(3);
                table5.WidthPercentage = 40;

                AddTableHeader(table5, "TOTALES", 1);
                AddTableHeader(table5, cantidad.ToString(), 1);
                AddTableHeader(table5, puntos.ToString(), 1);
                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(table5);



                var tableLeyenda = new iTextSharp.text.pdf.PdfPTable(2);
                AddTableHeader(tableLeyenda, "Nivel de madurez de los procesos de sistema de gestión de seguridad operacional (SMS)", 2);
                List<(string Col1, string Col2, BaseColor Color)> filas = new List<(string, string, BaseColor)>
                {
                    ("<= 184.5 Puntos", "Nivel 3 (Menos deseable)", new BaseColor(255, 102, 102)), // Rojo
                    ("> 184.5 <= 369 Puntos", "Nivel 2 (Promedio)", new BaseColor(173, 216, 230)), // Azul
                    ("> 369 Puntos", "Nivel 1 (Más deseable)", new BaseColor(144, 238, 144))  // Verde
                };
                foreach (var fila in filas)
                {
                    AddLeyendaRow(tableLeyenda, fila.Col1, fila.Color);
                    AddLeyendaRow(tableLeyenda, fila.Col2, fila.Color);
                }
                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(tableLeyenda);

                

                var table6 = new iTextSharp.text.pdf.PdfPTable(3);
                table6.WidthPercentage = 100;

                AddTableHeader(table6, "FECHA", 1);
                AddTableHeader(table6, "NOMBRE DEL INSPECTOR", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                //string inspector = listado.T_GENM_INSPECTOR.Where(x => x.ID_INSPECTOR_USUARIO == listado.ID_INSPECTOR_REGISTRA).Select(y => y.XNOMBRECOMPLETO).FirstOrDefault();
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });


                document.Add(new iTextSharp.text.Paragraph(" "));

                AddTableHeader(table6, "NOMBRE DEL AUDITADO RESPONSABLE", 1);
                AddTableHeader(table6, "OBSERVACIÓN", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });

                document.Add(table6);




                document.Close(); //Close 
                wri.Close();
                pdfBytes = memStream.ToArray();

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private byte[] CreatePDFRBS(string Index = "")
        {
            T_GENM_INSPECCION_LISTA_DSA listado = new T_GENM_INSPECCION_LISTA_DSA();
            listado.XID_ACTIVIDAD_DS = Index;
            T_GENM_LISTA_VERIFICACION_DSA contenido = new T_GENM_LISTA_VERIFICACION_DSA();
            contenido.XID_LISTA_VERIFICACION_DSA = Index;

            MemoryStream memStream = new MemoryStream();
            byte[] pdfBytes;

            Document document = new Document(iTextSharp.text.PageSize.A4, 20, 20, 60, 25);
            PdfWriter wri = PdfWriter.GetInstance(document, memStream);

            // Asignar el manejador de eventos personalizado para el encabezado
            wri.PageEvent = new ManejadorEncabezado(listado);

            document.Open();

            try
            {
                // Fuente con tamaño reducido 
                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 7); // Tamaño reducido 
                var table = new iTextSharp.text.pdf.PdfPTable(4);
                table.WidthPercentage = 100;

                T_GENM_LISTA_VERIFICACION_DSA listaVerificacion = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica(contenido);

                AddTableHeader(table, $"MODELO DE {listaVerificacion.DESCRIPCION_LISTA } - {listaVerificacion.NOMBRE_LISTA}", 4); 
                AddTableHeader(table, "1. Nombre del PSA:", 2);
                AddTableHeader(table, "2. Lugar:", 2);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                AddTableHeader(table, "3. Representante del PSA:", 2);
                AddTableHeader(table, "4. Teléfono:", 1);
                AddTableHeader(table, "5. Email:", 1);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                AddTableHeader(table, "6. Fecha:", 1);
                AddTableHeader(table, "7. Inspector(es) DGAC:", 3);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                });

                document.Add(table);

                document.Add(new iTextSharp.text.Paragraph(" "));
                 
                var table3 = new iTextSharp.text.pdf.PdfPTable(7); // Número de columnas según sea necesario
                float[] columnWidths = { 0.5f, 2f, 0.5f, 2f, 1f, 1f, 1f }; // Ajusta las proporciones de las columnas
                table3.SetWidths(columnWidths);

                table3.WidthPercentage = 100;

                // Añadir celdas de encabezado con color de fondo gris 
                AddTableHeader(table3, "Referencia", 1);
                AddTableHeader(table3, "Pregunta del requisito", 1);
                AddTableHeader(table3, "Estado de cumplimiento del requisito", 1);
                AddTableHeader(table3, "Orientación para el examen de pruebas o evidencias", 1);
                AddTableHeader(table3, "Codificación /Código de peligro", 1);
                AddTableHeader(table3, "Estado de implementación / IdR", 1);
                AddTableHeader(table3, "Pruebas / Notas / Comentarios", 1);
                  
                List<T_GENM_CONTENIDO_LISTA_DSA> listaOpcion = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_sel_contenido_lista_veri(Index);

                var listaContenido1 = listaOpcion.Where(o => o.ID_CONTENIDO_ORIGEN == 0).OrderBy(o => o.ORDEN).ToList();
                var listaContenido2 = listaOpcion.Where(o => o.ID_CONTENIDO_ORIGEN != 0).OrderBy(o => o.ORDEN).ToList();

                foreach (var item in listaContenido1)
                {
                    if (item.FLG_TITULO)
                    {
                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item.REFERENCIA), fontNormal))
                        {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Colspan = 7
                        });
                    }

                    // Obtener los hijos de este item (item1)
                    var hijosNivel2 = listaOpcion
                        .Where(o => o.ID_CONTENIDO_ORIGEN == item.ID_CONTENIDO_LISTA_DSA)
                        .OrderBy(o => o.ORDEN)
                        .ToList();

                    foreach (var item2 in hijosNivel2)
                    {
                        var cant_rowspan = listaOpcion
                                            .Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA)
                                            .Count();

                        var hijosNivel3 = listaOpcion
                            .Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA)
                            .OrderBy(o => o.ORDEN)
                            .ToList();

                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item2.REFERENCIA), fontNormal))
                        {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Rowspan = cant_rowspan
                        });

                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item2.DESCRIPCION), fontNormal))
                        {
                            HorizontalAlignment = Element.ALIGN_JUSTIFIED,
                            Rowspan = cant_rowspan
                        });

                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(string.Empty, fontNormal))
                        {
                            HorizontalAlignment = Element.ALIGN_JUSTIFIED,
                            Rowspan = cant_rowspan
                        });

                        if (hijosNivel3.Any())
                        {
                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().DESCRIPCION), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            });

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().CODIFICACION_PELIGRO), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(string.Empty), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });


                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(string.Empty), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });

                        }

                        foreach (var item3 in hijosNivel3.Skip(1))
                        {
                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.DESCRIPCION), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED
                            });

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.CODIFICACION_PELIGRO), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(string.Empty), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });
                             
                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(string.Empty), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });
                        }
                    } 
                }
                document.Add(table3);

                var table6 = new iTextSharp.text.pdf.PdfPTable(3);
                table6.WidthPercentage = 100;

                AddTableHeader(table6, "FECHA", 1);
                AddTableHeader(table6, "NOMBRE DEL INSPECTOR", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                //string inspector = listado.T_GENM_INSPECTOR.Where(x => x.ID_INSPECTOR_USUARIO == listado.ID_INSPECTOR_REGISTRA).Select(y => y.XNOMBRECOMPLETO).FirstOrDefault();
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });


                document.Add(new iTextSharp.text.Paragraph(" "));

                AddTableHeader(table6, "NOMBRE DEL AUDITADO RESPONSABLE", 1);
                AddTableHeader(table6, "OBSERVACIÓN", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph("  ", fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });

                document.Add(table6);

                document.Close(); //Close 
                wri.Close();
                pdfBytes = memStream.ToArray();

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public ActionResult Revision(string Index = "")
        {
            T_GENM_LISTA_VERIFICACION_DSA oGenmListaVerificacionDSA = new T_GENM_LISTA_VERIFICACION_DSA();
            oGenmListaVerificacionDSA.XID_LISTA_VERIFICACION_DSA = Index;

            oGenmListaVerificacionDSA = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica(oGenmListaVerificacionDSA);

            return View(oGenmListaVerificacionDSA);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchRevision(string XID_LISTA_VERIFICACION_DSA = "", int NumPag = 0, int CantRegxPag = 10)
        {
            var lGenmListaVerificacionDSA = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_search_revision_lv_dsa(XID_LISTA_VERIFICACION_DSA, NumPag, CantRegxPag);

            var total = lGenmListaVerificacionDSA.Count == 0 ? 0 : lGenmListaVerificacionDSA[0].TotalVirtual;

            return Json(new { Rpta = true, Revisiones = lGenmListaVerificacionDSA, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Busqueda(string Index = "")
        {
            T_MAE_BUSQUEDA_LV o_Busqueda = null;

            o_Busqueda = new T_MAE_BUSQUEDA_LV_LN().prd_get_busqueda(Index);

            if (o_Busqueda == null)
            {
                o_Busqueda = new T_MAE_BUSQUEDA_LV();
                o_Busqueda.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                o_Busqueda.FLG_ESTADO = true;
            }


            return PartialView("Busqueda", o_Busqueda);
        }

        public JsonResult SaveBusqueda(T_MAE_BUSQUEDA_LV objBusqueda)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objBusqueda.FEC_REG = DateTime.Now;
                objBusqueda.FEC_ACT = DateTime.Now;


                objBusqueda.FEC_REG = Variables.FechaHoy;
                objBusqueda.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_MAE_BUSQUEDA_LV_LN().prd_inserta_busqueda(objBusqueda);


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
                listaverificacion = objBusqueda.XID_LISTA_VERIFICACION_DSA.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Orientacion(string Index = "")
        {
            T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();

            List<T_GENM_ORIENTACION_LV> l_Lista = new T_GENM_ORIENTACION_LV_LN().prd_get_orientacion(Index);
            ViewBag.l_Orientacion = l_Lista;

            o_Orientacion.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));


            return PartialView("Orientacion", o_Orientacion);
        }

        public JsonResult SaveOrientacion(List<T_GENM_ORIENTACION_LV> l_Contenido, string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                foreach (var objOrientacion in l_Contenido)
                {
                    objOrientacion.FEC_REG = DateTime.Now;
                    objOrientacion.FEC_ACT = DateTime.Now;


                    objOrientacion.FEC_REG = Variables.FechaHoy;
                    objOrientacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_ORIENTACION_LV_LN().prd_inserta_orientacion(objOrientacion);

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
                listaverificacion = Index,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Umbral(string Index = "")
        {
            T_MAE_UMBRAL_LV o_Umbral = null;

            o_Umbral = new T_MAE_UMBRAL_LV_LN().prd_get_umbral(Index);

            if (o_Umbral == null)
            {
                o_Umbral = new T_MAE_UMBRAL_LV();
                o_Umbral.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                o_Umbral.FLG_ESTADO = true;
            }


            return PartialView("Umbral", o_Umbral);
        }

        public JsonResult SaveUmbral(T_MAE_UMBRAL_LV objUmbral)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objUmbral.FEC_REG = DateTime.Now;
                objUmbral.FEC_ACT = DateTime.Now;


                objUmbral.FEC_REG = Variables.FechaHoy;
                objUmbral.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_MAE_UMBRAL_LV_LN().prd_inserta_umbral(objUmbral);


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
                listaverificacion = objUmbral.XID_LISTA_VERIFICACION_DSA.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Peligro(string Index = "")
        {
            T_GENM_CODIGO_PELIGRO_RBS o_Peligro = new T_GENM_CODIGO_PELIGRO_RBS();

            o_Peligro.XID_CONTENIDO_LISTA_DSA = Index;
            o_Peligro = new T_GENM_CODIGO_PELIGRO_RBS_LN().prd_detalle_peligro_rbs(o_Peligro);

            o_Peligro.l_T_GENM_PELIGRO_RBS = new T_GENM_PELIGRO_RBS_LN().prd_get_peligro_rbs();
            o_Peligro.l_T_MAE_ESTADO_RBS = new T_MAE_ESTADO_RBS_LN().prd_get_estado_rbs();
            o_Peligro.XID_CONTENIDO_LISTA_DSA = Index;

            return PartialView("Peligro", o_Peligro);
        }

        public JsonResult SavePeligro(T_GENM_CODIGO_PELIGRO_RBS objDatos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDatos.FEC_REG = DateTime.Now;
                objDatos.FEC_ACT = DateTime.Now;


                objDatos.FEC_REG = Variables.FechaHoy;
                objDatos.FEC_ACT = Variables.FechaHoy;
                objDatos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objDatos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                if (DataUtil.NullString(objDatos.XID_CODIGO_PELIGRO_RBS).Trim().Equals(string.Empty))
                {
                    objDatos.FLG_ESTADO = true;
                    result = new T_GENM_CODIGO_PELIGRO_RBS_LN().prd_inserta_peligro_rbs(objDatos);
                }
                else
                {
                    result = new T_GENM_CODIGO_PELIGRO_RBS_LN().prd_update_peligro_rbs(objDatos);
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
                listaverificacion = objDatos.XID_LISTA_VERIFICACION_DSA.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

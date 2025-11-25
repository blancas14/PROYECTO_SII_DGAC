using Entidades.Helpers;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;
using UtilesMVC;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Globalization;
using ClosedXML.Excel;
using PDGAC_Integrado.Helper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using UtilFactoria.MyExtensions;
using System.Text.RegularExpressions;
using System.Text;
using Microsoft.Ajax.Utilities;

namespace PDGAC_Integrado.Controllers
{
    public class OrdenInspeccionController : Controller
    {
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult UploadExcel(HttpPostedFileBase DocumentoAdjunto)
        {
            ValidarCargaNO(DocumentoAdjunto);
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultEstructura = new Dictionary<string, object>();
            string RutaDocumento = "";

            DateTime FEC_REGIS = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Today.Day);
            bool ok = GuardarDocumento(DocumentoAdjunto, FEC_REGIS, out RutaDocumento);
            if (ModelState.IsValid)
            {
                if (ok)
                {
                    var l_T_GENM_ORDEN_INSPECCION = new List<T_GENM_ORDEN_INSPECCION>();
                    var l_Items = new List<int>();

                    //Data listado
                    BEOrdenInspeccion o_BEOrdenInspeccion = new BEOrdenInspeccion();
                    o_BEOrdenInspeccion = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_parametros_orden_inspeccion();
                    var diccionarios = new Dictionary<string, Dictionary<string, string>>
                            {
                                { "Actividad", o_BEOrdenInspeccion.T_Genm_Actividad.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Estado", o_BEOrdenInspeccion.T_Genm_Estado.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Moneda", o_BEOrdenInspeccion.T_Genm_Moneda.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Viatico", o_BEOrdenInspeccion.T_Genm_Viatico.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "PsjTerrestre", o_BEOrdenInspeccion.T_Genm_PsjTerrestre.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "PsjAereo", o_BEOrdenInspeccion.T_Genm_PsjAereo.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Movilidad", o_BEOrdenInspeccion.T_Genm_Movilidad.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "TipoInspeccion", o_BEOrdenInspeccion.T_Genm_Tipo_Inspeccion.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Compania", o_BEOrdenInspeccion.T_Genm_Compania.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "CoordinadorTecnico", o_BEOrdenInspeccion.T_Genm_Coordinador_Tecnico.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) },
                                { "Inspector", o_BEOrdenInspeccion.T_Genm_Inspector.ToDictionary(e => e.DESCRIPCION.Trim(), e => e.ID.ToString(), StringComparer.OrdinalIgnoreCase) }
                            };

                    try
                    {
                        string fileName = RutaDocumento;
                        using (var excelWorkbook = new XLWorkbook(fileName))
                        {
                            var nonEmptyDataRows = excelWorkbook.Worksheet(1).RowsUsed();
                            foreach (var dataRow in nonEmptyDataRows)
                            {
                                if (dataRow.RowNumber() >= 2)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    T_GENM_ORDEN_INSPECCION o_Orden_Inspeccion = new T_GENM_ORDEN_INSPECCION();
                                    o_Orden_Inspeccion.XCORRELATIVO = DataUtil.ObjectToString(dataRow.Cell("A").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XFECHAREGISTRO = DataUtil.DateToStrDMY(dataRow.Cell("B").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XTIPO_ACTIVIDAD = DataUtil.ObjectToString(dataRow.Cell("C").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XINSPECTOR = DataUtil.ObjectToString(dataRow.Cell("D").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XCOORDINACION_TECNICA = DataUtil.ObjectToString(dataRow.Cell("E").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XEVALUADO = DataUtil.ObjectToString(dataRow.Cell("F").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XCOMPANIA = DataUtil.ObjectToString(dataRow.Cell("G").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XMOTIVO = DataUtil.ObjectToString(dataRow.Cell("H").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XFECHAINICIO = DataUtil.DateToStrDMY(dataRow.Cell("I").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XFECHAFIN = DataUtil.DateToStrDMY(dataRow.Cell("J").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XLUGAR = DataUtil.ObjectToString(dataRow.Cell("K").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XCOMPROBANTE = DataUtil.ObjectToString(dataRow.Cell("L").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XMONEDA = DataUtil.ObjectToString(dataRow.Cell("M").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XVIATICO = DataUtil.ObjectToDouble(dataRow.Cell("N").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XPSJTERRESTRE = DataUtil.ObjectToDouble(dataRow.Cell("O").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XPSJAEREO = DataUtil.ObjectToDouble(dataRow.Cell("P").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XMOVILIDAD = DataUtil.ObjectToDouble(dataRow.Cell("Q").Value.ToString().Trim());
                                    o_Orden_Inspeccion.X_VIATICO = dataRow.Cell("N").Value.ToString();
                                    o_Orden_Inspeccion.X_PSJTERRESTRE = dataRow.Cell("O").Value.ToString();
                                    o_Orden_Inspeccion.X_PSJAEREO = dataRow.Cell("P").Value.ToString();
                                    o_Orden_Inspeccion.X_MOVILIDAD = dataRow.Cell("Q").Value.ToString();
                                    o_Orden_Inspeccion.XESTADO = DataUtil.ObjectToString(dataRow.Cell("R").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XCNTDIAS = dataRow.Cell("S").Value.ToString();
                                    o_Orden_Inspeccion.XCOORDINADOR_TECNICO = DataUtil.ObjectToString(dataRow.Cell("T").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XTIPOINSPECCION = DataUtil.ObjectToString(dataRow.Cell("V").Value.ToString().Trim());
                                    o_Orden_Inspeccion.XID_TIPO_ACTIVIDAD = ObtenerID(diccionarios["Actividad"], o_Orden_Inspeccion.XTIPO_ACTIVIDAD);
                                    o_Orden_Inspeccion.XID_ESTADO = ObtenerID(diccionarios["Estado"], o_Orden_Inspeccion.XESTADO);
                                    o_Orden_Inspeccion.XID_MONEDA = ObtenerID(diccionarios["Moneda"], o_Orden_Inspeccion.XMONEDA);
                                    o_Orden_Inspeccion.XID_VIATICO = ObtenerID(diccionarios["Viatico"], o_Orden_Inspeccion.XVIATICO.ToString("0.00", CultureInfo.InvariantCulture));
                                    o_Orden_Inspeccion.XID_PSJTERRESTRE = ObtenerID(diccionarios["PsjTerrestre"], o_Orden_Inspeccion.XPSJTERRESTRE.ToString("0.00", CultureInfo.InvariantCulture));
                                    o_Orden_Inspeccion.XID_PSJAEREO = ObtenerID(diccionarios["PsjAereo"], o_Orden_Inspeccion.XPSJAEREO.ToString("0.00", CultureInfo.InvariantCulture));
                                    o_Orden_Inspeccion.XID_MOVILIDAD = ObtenerID(diccionarios["Movilidad"], o_Orden_Inspeccion.XMOVILIDAD.ToString("0.00", CultureInfo.InvariantCulture));
                                    o_Orden_Inspeccion.XID_TIPOINSPECCION = ObtenerID(diccionarios["TipoInspeccion"], o_Orden_Inspeccion.XTIPOINSPECCION);
                                    o_Orden_Inspeccion.XID_COMPANIA = ObtenerID(diccionarios["Compania"], o_Orden_Inspeccion.XCOMPANIA);
                                    o_Orden_Inspeccion.XID_INSPECTOR = ObtenerID(diccionarios["Inspector"], o_Orden_Inspeccion.XINSPECTOR);
                                    o_Orden_Inspeccion.XID_COORDINADOR_TECNICO = ObtenerID(diccionarios["CoordinadorTecnico"], QuitarTildesYComas(o_Orden_Inspeccion.XCOORDINADOR_TECNICO));

                                    result = ValidaRegistrosExcel(o_Orden_Inspeccion);

                                    if (!Convert.ToBoolean(result["flag"]))
                                    {
                                        ModelState.AddModelError(NumFil.ToString(), "Correlativo " + o_Orden_Inspeccion.XCORRELATIVO + ": <br/>" + result["message"].ToString());
                                    }
                                    else
                                    {
                                        l_T_GENM_ORDEN_INSPECCION.Add(o_Orden_Inspeccion);
                                    }
                                }
                            }
                        }

                        // VALIDAR CORRELATIVO
                        var duplicados = l_T_GENM_ORDEN_INSPECCION
                            .GroupBy(x => x.XCORRELATIVO)
                            .Where(g => g.Count() > 1)
                            .Select(g => new { XCORRELATIVO = g.Key, Cantidad = g.Count() })
                            .ToList();


                        foreach (var item in duplicados)
                        {
                            ModelState.AddModelError("Duplicado" + item.XCORRELATIVO.ToString(), "Correlativo " + item.XCORRELATIVO + ": <br/> Cantidad duplicados: " + item.Cantidad);
                        }

                        if (!ModelState.IsValid)
                        {
                            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState) }, JsonRequestBehavior.AllowGet);
                        }

                        if (l_T_GENM_ORDEN_INSPECCION.Count > 0)
                        {
                            var xEleOrdenInspeccion = new XElement("ROW",
                            from ordenInsp in l_T_GENM_ORDEN_INSPECCION
                            select new XElement("T_GENM_ORDEN_INSPECCION",
                                   new XElement("XCORRELATIVO", DataUtil.ObjectToString(ordenInsp.XCORRELATIVO)),
                                   new XElement("XFECHAREGISTRO", DataUtil.ObjectToString(ordenInsp.XFECHAREGISTRO)),
                                   new XElement("XID_TIPO_ACTIVIDAD", DataUtil.ObjectToString(ordenInsp.XID_TIPO_ACTIVIDAD)),
                                   new XElement("XID_INSPECTOR", DataUtil.ObjectToString(ordenInsp.XID_INSPECTOR)),
                                   new XElement("XINSPECTOR", DataUtil.ObjectToString(ordenInsp.XINSPECTOR)),
                                   new XElement("XID_COORDINACION_TECNICA", DataUtil.ObjectToString(ordenInsp.XID_COORDINACION_TECNICA)),
                                   new XElement("XCOORDINACION_TECNICA", DataUtil.ObjectToString(ordenInsp.XCOORDINACION_TECNICA)),
                                   new XElement("XID_COORDINADOR_TECNICO", DataUtil.ObjectToString(ordenInsp.XID_COORDINADOR_TECNICO)),
                                   new XElement("XCOORDINADOR_TECNICO", DataUtil.ObjectToString(ordenInsp.XCOORDINADOR_TECNICO)),
                                   new XElement("XEVALUADO", DataUtil.ObjectToString(ordenInsp.XEVALUADO)),
                                   new XElement("XID_COMPANIA", DataUtil.ObjectToString(ordenInsp.XID_COMPANIA)),
                                   new XElement("XMOTIVO", DataUtil.ObjectToString(ordenInsp.XMOTIVO)),
                                   new XElement("XFECHAINICIO", DataUtil.ObjectToString(ordenInsp.XFECHAINICIO)),
                                   new XElement("XFECHAFIN", DataUtil.ObjectToString(ordenInsp.XFECHAFIN)),
                                   new XElement("XLUGAR", DataUtil.ObjectToString(ordenInsp.XLUGAR)),
                                   new XElement("XCOMPROBANTE", DataUtil.ObjectToString(ordenInsp.XCOMPROBANTE)),
                                   new XElement("XID_MONEDA", DataUtil.ObjectToString(ordenInsp.XID_MONEDA)),
                                   new XElement("XID_VIATICO", DataUtil.ObjectToString(ordenInsp.XID_VIATICO)),
                                   new XElement("XID_PSJTERRESTRE", DataUtil.ObjectToString(ordenInsp.XID_PSJTERRESTRE)),
                                   new XElement("XID_PSJAEREO", DataUtil.ObjectToString(ordenInsp.XID_PSJAEREO)),
                                   new XElement("XID_MOVILIDAD", DataUtil.ObjectToString(ordenInsp.XID_MOVILIDAD)),
                                   new XElement("XID_ESTADO", DataUtil.ObjectToString(ordenInsp.XID_ESTADO)),
                                   new XElement("XID_TIPOINSPECCION", DataUtil.ObjectToString(ordenInsp.XID_TIPOINSPECCION))
                            ));


                            result = new T_GENM_ORDEN_INSPECCION_LN().prd_inserta_orden_inspeccion_xml(xEleOrdenInspeccion);

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                ModelState.AddModelError("Error BD", result["message"].ToString());
                                return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState) }, JsonRequestBehavior.AllowGet);
                            }

                            return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            ModelState.AddModelError("Excel", "El archivo no contiene datos.");
                            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState) }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("Error", "El Formato del Archivo es Incorrecto.");
                        return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState) }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState), }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState), }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index()
        {
            var fechaActual = Variables.FechaHoy;
            ViewData["fechaActual"] = fechaActual;

            BEOrdenInspeccion o_BEOrdenInspeccion = new BEOrdenInspeccion();
            o_BEOrdenInspeccion = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_parametros_orden_inspeccion();

            return View(o_BEOrdenInspeccion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarOrdenInspeccion(T_GENM_ORDEN_INSPECCION objOrdenInspeccion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ORDEN_INSPECCION> l_GENM_ORDEN_INSPECCION_DS = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_pag_orden_inspeccion(objOrdenInspeccion, page, pageSize);

            pageSize = l_GENM_ORDEN_INSPECCION_DS.Count == 0 ? 0 : l_GENM_ORDEN_INSPECCION_DS[0].TotalVirtual;

            return Json(new { l_GENM_ORDEN_INSPECCION = l_GENM_ORDEN_INSPECCION_DS, pageSize = pageSize });

        }

        [UserSystemAttribute]
        public ActionResult GetOrdenInspeccionEdit(string Index = "")
        {
            
            BEOrdenInspeccion o_BEOrdenInspeccion = new BEOrdenInspeccion();
            o_BEOrdenInspeccion = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_parametros_orden_inspeccion();
            ViewBag.Listas = o_BEOrdenInspeccion;

            T_GENM_ORDEN_INSPECCION l_GENM_ORDEN_INSPECCION_DS = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_orden_inspeccion_xid(Convert.ToInt32(Index));
            ViewData["XCORRELATIVO"] = l_GENM_ORDEN_INSPECCION_DS.XCORRELATIVO;

            return PartialView("EditarOrdenInspeccion", l_GENM_ORDEN_INSPECCION_DS);
        }

        [UserSystemAttribute]
        public ActionResult GetOrdenInspeccionNew(string Index = "")
        {
            BEOrdenInspeccion o_BEOrdenInspeccion = new BEOrdenInspeccion();
            o_BEOrdenInspeccion = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_parametros_orden_inspeccion();
            ViewBag.Listas = o_BEOrdenInspeccion;

            return PartialView("RegistrarOrdenInspeccion");
        }

        [UserSystemAttribute]
        public ActionResult CargaHistoricaOrdenInspeccion()
        {

            return PartialView("CargaHistorica");
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoCoordinacionTecnicaInspector(string XID_INSPECTOR)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_coordinacion_tecnica_inspector(Convert.ToInt32(XID_INSPECTOR));

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                result = result
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoCoordinacionTecnicaCoordinador(string XID_COORDINADOR)
        {
            bool flag = true;
            string message = "";
            string Coordinacion_Tecnica = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                Coordinacion_Tecnica = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_coordinacion_tecnica_coordinador(Convert.ToInt32(XID_COORDINADOR));

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                Coordinacion_Tecnica = Coordinacion_Tecnica
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult NewOrdenInspeccion(T_GENM_ORDEN_INSPECCION objOrdenInspeccionDS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
             
            this.ValidaOrdenInspeccion(objOrdenInspeccionDS);

            if (ModelState.IsValid)
            {
                try
                {  
                    result = new T_GENM_ORDEN_INSPECCION_LN().prd_inserta_orden_inspeccion(objOrdenInspeccionDS);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState), }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult UpdateOrdenInspeccion(T_GENM_ORDEN_INSPECCION objOrdenInspeccionDS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            this.ValidaOrdenInspeccion(objOrdenInspeccionDS);

            if (ModelState.IsValid)
            {
                try
                {
                    result = new T_GENM_ORDEN_INSPECCION_LN().prd_actualiza_orden_inspeccion(objOrdenInspeccionDS);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModel(ModelState), }, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [HttpPost]
        public JsonResult DeleteOrdenInspeccion(string XID_ORDEN_INSPECCION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (XID_ORDEN_INSPECCION != "")
                { 
                    result = new T_GENM_ORDEN_INSPECCION_LN().prd_elimina_orden_inspeccion(Convert.ToInt32(XID_ORDEN_INSPECCION)); 
                }

                if (!(bool)result["flag"])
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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        public ActionResult PrintOrdenInspeccion(string Index = "")
        {
            try
            {
                T_GENM_ORDEN_INSPECCION l_GENM_ORDEN_INSPECCION_DS = new T_GENM_ORDEN_INSPECCION_LN().prd_sel_orden_inspeccion_xid(Convert.ToInt32(Index));

                byte[] buffer = CreatePDFRBS(l_GENM_ORDEN_INSPECCION_DS);

                Response.Clear();
                MemoryStream ms = new MemoryStream(buffer);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=OrdenInspeccion" + Index + ".pdf");
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

                return new FileStreamResult(Response.OutputStream, "application/pdf");
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                return HttpNotFound();
            }
        }

        public byte[] CreatePDFRBS(T_GENM_ORDEN_INSPECCION objOrdenInspeccion)
        {
            using (MemoryStream memStream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4, 40, 40, 60, 50);
                PdfWriter writer = PdfWriter.GetInstance(document, memStream);
                document.Open();

                // Fuente
                Font fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                Font fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                Font fontBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

                // Tabla Encabezado
                PdfPTable headerTable = new PdfPTable(3) { WidthPercentage = 100 };
                headerTable.SetWidths(new float[] { 3, 4, 3 });

                headerTable.AddCell(GetCellTable("DIRECCIÓN GENERAL DE AERONÁUTICA CIVIL DEL PERÚ (DGAC)", fontTitle, 3, Element.ALIGN_CENTER));
                headerTable.AddCell(GetCellTable("Código: F-DSA-P&C-003", fontNormal, 1, Element.ALIGN_LEFT));
                headerTable.AddCell(GetCellTable("Revisión: Original", fontNormal, 1, Element.ALIGN_CENTER));
                headerTable.AddCell(GetCellTable("Fecha: 30.08.10", fontNormal, 1, Element.ALIGN_RIGHT));

                document.Add(headerTable);
                document.Add(new Paragraph("\nOrden de Inspección", fontTitle) { Alignment = Element.ALIGN_CENTER });

                DateTime fechaRegistro = DataUtil.ObjectToDateTimeTryParse(objOrdenInspeccion.XFECHAINICIO);
                string fechaRegistroFormateada = $"{fechaRegistro.Day} de {fechaRegistro.ToString("MMMM", new CultureInfo("es-ES"))} del {fechaRegistro.Year}";

                document.Add(new Paragraph($"\nLima, {fechaRegistroFormateada}", fontNormal) { Alignment = Element.ALIGN_RIGHT });

                // Tabla Información General
                PdfPTable infoTable = new PdfPTable(2) { WidthPercentage = 100 };
                infoTable.SetWidths(new float[] { 2, 5 });

                infoTable.AddCell(GetCell("Orden de Inspección:", fontBold));
                infoTable.AddCell(GetCell(objOrdenInspeccion.XCORRELATIVO + "-2025-MTC/12.04", fontNormal));
                infoTable.AddCell(GetCell("A:", fontBold));
                infoTable.AddCell(GetCell(objOrdenInspeccion.XINSPECTOR, fontNormal));
                infoTable.AddCell(GetCell("Ref.:", fontBold));
                infoTable.AddCell(GetCell("R.D. N° 0025-2025-MTC/12", fontNormal));

                document.Add(infoTable);
                document.Add(new Paragraph("\n1. De conformidad con lo dispuesto en la Resolución de la referencia, ha sido designado para realizar la siguiente inspección técnica y/o chequeo del siguiente personal aeronáutico:", fontNormal));

                // Tabla Detalles
                PdfPTable detailsTable = new PdfPTable(2) { WidthPercentage = 100 };
                detailsTable.SetWidths(new float[] { 2, 5 });

                detailsTable.AddCell(GetCell("COMPAÑÍA:", fontBold));
                detailsTable.AddCell(GetCell(objOrdenInspeccion.XCOMPANIA, fontNormal));
                detailsTable.AddCell(GetCell("CHEQUEO:", fontBold));
                detailsTable.AddCell(GetCell(objOrdenInspeccion.XMOTIVO, fontNormal));
                detailsTable.AddCell(GetCell("FECHA - LUGAR:", fontBold));


                DateTime fechaInicio = DataUtil.ObjectToDateTimeTryParse(objOrdenInspeccion.XFECHAINICIO);
                DateTime fechaFin = DataUtil.ObjectToDateTimeTryParse(objOrdenInspeccion.XFECHAFIN);

                string fechaInicioFormateada = $"{fechaInicio.Day} de {fechaInicio.ToString("MMMM", new CultureInfo("es-ES"))} del {fechaInicio.Year}";
                string fechaFinFormateada = $"{fechaFin.Day} de {fechaFin.ToString("MMMM", new CultureInfo("es-ES"))} del {fechaFin.Year}";

                if (DataUtil.ObjectToInt32(objOrdenInspeccion.XCNTDIAS) == 1)
                {

                    detailsTable.AddCell(GetCell($"{fechaInicioFormateada}\n" + objOrdenInspeccion.XLUGAR, fontNormal));
                }
                else
                {

                    detailsTable.AddCell(GetCell($"DEL {fechaInicioFormateada} AL {fechaFinFormateada}\n" + objOrdenInspeccion.XLUGAR, fontNormal));
                }

                document.Add(detailsTable);
                document.Add(new Paragraph("\n2. Al término de la inspección técnica y/o chequeo, deberá presentar a esta Dirección el informe correspondiente en un plazo máximo de 48 horas.", fontNormal));

                // Firma
                document.Add(new Paragraph("\n\n" + objOrdenInspeccion.XCOORDINADOR_TECNICO, fontBold) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph(objOrdenInspeccion.XCOORDINACION_TECNICA, fontNormal) { Alignment = Element.ALIGN_CENTER });

                // Tabla Viáticos
                PdfPTable costTable = new PdfPTable(2) { WidthPercentage = 50, HorizontalAlignment = Element.ALIGN_RIGHT };
                costTable.AddCell(GetCell("Viáticos", fontBold));
                costTable.AddCell(GetCell($"{(objOrdenInspeccion.XID_MONEDA == "1" ? "S/." : "$")}" + objOrdenInspeccion.XVIATICO, fontNormal));
                costTable.AddCell(GetCell("Pasaje Terrestre", fontBold));
                costTable.AddCell(GetCell($"{(objOrdenInspeccion.XID_MONEDA == "1" ? "S/." : "$")}" + objOrdenInspeccion.XPSJTERRESTRE, fontNormal));
                costTable.AddCell(GetCell("Pasaje Aereo", fontBold));
                costTable.AddCell(GetCell($"{(objOrdenInspeccion.XID_MONEDA == "1" ? "S/." : "$")}" + objOrdenInspeccion.XPSJAEREO, fontNormal));
                costTable.AddCell(GetCell("Movilidad", fontBold));
                costTable.AddCell(GetCell($"{(objOrdenInspeccion.XID_MONEDA == "1" ? "S/." : "$")}" + objOrdenInspeccion.XMOVILIDAD, fontNormal));

                document.Add(costTable);

                document.Close();
                writer.Close();
                return memStream.ToArray();
            }
        }

        private PdfPCell GetCell(string text, Font font, int colspan = 1, int alignment = Element.ALIGN_LEFT)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font))
            {
                Colspan = colspan,
                Border = PdfPCell.NO_BORDER,
                HorizontalAlignment = alignment,
                Padding = 5
            };
            return cell;
        }

        private PdfPCell GetCellTable(string text, Font font, int colspan, int alignment)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Colspan = colspan;
            cell.HorizontalAlignment = alignment;
            cell.Border = Rectangle.BOX; // Aplica borde completo
            cell.Padding = 5f; // Opcional, para mejorar apariencia

            return cell;
        }

        [UserSystem]
        private bool GuardarDocumento(HttpPostedFileBase Archivo, DateTime FEC_REG, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOrdenesInspeccion"];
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

        private void ValidarCargaNO(HttpPostedFileBase TXT_NO)
        {
            ModelState.Clear();

            if (TXT_NO == null || TXT_NO.ContentLength <= 0)
            {
                ModelState.AddModelError("Error", "El campo Archivo es obligatorio.");
            }
            if (TXT_NO.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" & TXT_NO.ContentType != "application/vnd.ms-excel")
            {
                ModelState.AddModelError("Error", "Solo se permite adjntar archivos .XLSX, .XLS");
            }
        }

        public static string QuitarTildesYComas(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            // Quitar tildes
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
            Regex reg = new Regex("\\p{Mn}");
            string sinTildes = reg.Replace(textoNormalizado, "").Normalize(NormalizationForm.FormC);

            // Quitar comas
            return sinTildes.Replace(",", "");
        }


        string ObtenerID(Dictionary<string, string> diccionario, string valor)
        {
            return diccionario.TryGetValue(valor?.Trim() ?? "", out string id) ? id : null;
        }

        private Dictionary<string, object> ValidaRegistrosExcel(T_GENM_ORDEN_INSPECCION o)
        {
            var result = new Dictionary<string, object>
            {
                ["flag"] = true,
                ["message"] = ""
            };

            void AddError(string msg)
            {
                result["flag"] = false;
                result["message"] += $"{msg}<br/>";
            }

            // Validaciones
            if (!int.TryParse(o.XCORRELATIVO, out _))
                AddError("Debe ingresar un correlativo válido.");

            DateTime fecha_reg;
            if (!DateTime.TryParse(o.XFECHAREGISTRO, out fecha_reg))
                AddError("Debe ingresar una fecha de registro válido.");

            if (string.IsNullOrWhiteSpace(o.XID_TIPO_ACTIVIDAD))
                AddError("El nombre de la actividad ingresada no se encuentra en la base de datos.");

            if (o.XTIPO_ACTIVIDAD.Length > 200)
                AddError("Debe ingresar una actividad válida (1-200 caracteres).");
             
            if (string.IsNullOrWhiteSpace(o.XID_INSPECTOR))
                AddError("El nombre del inspector ingresado no se encuentra en la base de datos.");

            if (o.XINSPECTOR.Length > 600)
                AddError("Debe ingresar un inspector válido (1-600 caracteres).");
             
            if (!string.IsNullOrWhiteSpace(o.XEVALUADO))
            {
                if (o.XEVALUADO.Length > 250 ||
                    !Regex.IsMatch(o.XEVALUADO, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$"))
                {
                    AddError("Debe ingresar un evaluado válido (hasta 250 caracteres, sin caracteres especiales no permitidos).");
                }
            }

            if (string.IsNullOrWhiteSpace(o.XID_COMPANIA))
                AddError("El nombre de la compañia ingresada no se encuentra en la base de datos.");

            if (o.XCOMPANIA.Length > 200)
                AddError("Debe ingresar una compañía válida (1-200 caracteres).");

            if (string.IsNullOrWhiteSpace(o.XMOTIVO) ||
                 o.XMOTIVO.Length > 1200 ||
                 !Regex.IsMatch(o.XMOTIVO, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$"))
            {
                AddError("Debe ingresar un motivo válido (1-1200 caracteres, sin caracteres especiales no permitidos).");
            }

            DateTime fecha_inicio;
            if (!DateTime.TryParse(o.XFECHAINICIO, out fecha_inicio))
            {
                AddError("Debe ingresar una fecha de inicio válido.");
            }

            DateTime fecha_fin;
            if (!DateTime.TryParse(o.XFECHAFIN, out fecha_fin))
            {
                AddError("Debe ingresar una fecha de fin válido.");
            }

            if (fecha_inicio > fecha_fin)
            {
                AddError("La fecha de inicio no puede ser mayor que la fecha de fin.");
            }
             
            if (string.IsNullOrWhiteSpace(o.XLUGAR) || o.XLUGAR.Length > 200 ||
                !Regex.IsMatch(o.XLUGAR, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$"))
                AddError("Debe ingresar un lugar válido (1-200 caracteres, sin caracteres no permitidos).");
             
            if (!string.IsNullOrWhiteSpace(o.XCOMPROBANTE))
            {
                if (o.XCOMPROBANTE.Length > 250 ||
                    !Regex.IsMatch(o.XCOMPROBANTE, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$"))
                {
                    AddError("Debe ingresar un comprobante válido (hasta 250 caracteres, sin caracteres especiales no permitidos).");
                }
            }
             
            if (string.IsNullOrWhiteSpace(o.X_VIATICO) &&
                string.IsNullOrWhiteSpace(o.X_PSJTERRESTRE) &&
                string.IsNullOrWhiteSpace(o.X_PSJAEREO) &&
                string.IsNullOrWhiteSpace(o.X_MOVILIDAD)
                )
            {
                //SI TODOS SON NULOS
                if (!string.IsNullOrWhiteSpace(o.XMONEDA))
                {
                    AddError("No debe ingresar un tipo de moneda si no se ingresan valores de viático, pasajes o movilidad.");
                }
            }
            else
            {
                //NO SON TODOS NULOS
                if (string.IsNullOrWhiteSpace(o.XID_MONEDA))
                {
                    AddError("El nombre de la moneda ingresada no se encuentra en la base de datos.");
                }

                if ((!string.IsNullOrWhiteSpace(o.X_VIATICO) && !Regex.IsMatch(o.X_VIATICO, @"^\d+(\.\d{1,2})?$")) || string.IsNullOrWhiteSpace(o.XID_VIATICO))
                    AddError("Debe ingresar un viático válido.");

                if ((!string.IsNullOrWhiteSpace(o.X_PSJTERRESTRE) && !Regex.IsMatch(o.X_PSJTERRESTRE, @"^\d+(\.\d{1,2})?$")) || string.IsNullOrWhiteSpace(o.XID_PSJTERRESTRE))
                    AddError("Debe ingresar un  pasaje terrestre válido.");

                if ((!string.IsNullOrWhiteSpace(o.X_PSJAEREO) && !Regex.IsMatch(o.X_PSJAEREO, @"^\d+(\.\d{1,2})?$")) || string.IsNullOrWhiteSpace(o.XID_PSJAEREO))
                    AddError("Debe ingresar un  pasaje aéreo válido.");

                if ((!string.IsNullOrWhiteSpace(o.X_MOVILIDAD) && !Regex.IsMatch(o.X_MOVILIDAD, @"^\d+(\.\d{1,2})?$")) || string.IsNullOrWhiteSpace(o.XID_MOVILIDAD))
                    AddError("Debe ingresar un  movilidad válido.");
            }

            if (string.IsNullOrWhiteSpace(o.XID_ESTADO))
                AddError("El nombre del tipo estado ingresado no se encuentra en la base de datos.");

            if (o.XESTADO.Length > 200)
                AddError("Debe ingresar un estado válido (1-200 caracteres).");

            if (string.IsNullOrWhiteSpace(o.XID_TIPOINSPECCION))
                AddError("El nombre del tipo inspección ingresado no se encuentra en la base de datos.");

            if ( o.XTIPOINSPECCION.Length > 200)
                AddError("Debe ingresar un tipo de inspección válido (1-200 caracteres).");

            return result;
        }

        private void ValidaOrdenInspeccion(T_GENM_ORDEN_INSPECCION o)
        {  
            if (string.IsNullOrWhiteSpace(o.XID_TIPO_ACTIVIDAD))
                ModelState.AddModelError("XID_TIPO_ACTIVIDAD", "Debe ingresar una actividad.");
             
            if (string.IsNullOrWhiteSpace(o.XID_INSPECTOR))
                ModelState.AddModelError("XID_INSPECTOR", "Debe ingresar un inspector.");
              
            if (!string.IsNullOrWhiteSpace(o.XEVALUADO))
            {
                if (o.XEVALUADO.Length > 250 ||
                    !Regex.IsMatch(o.XEVALUADO, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$"))
                {
                    ModelState.AddModelError("XEVALUADO", "Debe ingresar un evaluado válido (hasta 250 caracteres, sin caracteres especiales no permitidos).");
                }
            }

            if (string.IsNullOrWhiteSpace(o.XID_COMPANIA))
                ModelState.AddModelError("XID_COMPANIA", "Debe ingresar una compañia."); 

            if (string.IsNullOrWhiteSpace(o.XMOTIVO) ||
                 o.XMOTIVO.Length > 1200 ||
                 !Regex.IsMatch(o.XMOTIVO, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$"))
            {
                ModelState.AddModelError("XMOTIVO", "Debe ingresar un motivo válido (1-1200 caracteres, sin caracteres especiales no permitidos).");
            }

            DateTime fecha_inicio;
            if (!DateTime.TryParse(o.XFECHAINICIO, out fecha_inicio))
            {
                ModelState.AddModelError("XFECHAINICIO", "Debe ingresar una fecha de inicio válido.");
            }

            DateTime fecha_fin;
            if (!DateTime.TryParse(o.XFECHAFIN, out fecha_fin))
            {
                ModelState.AddModelError("XFECHAFIN", "Debe ingresar una fecha de fin válido.");
            }

            if (fecha_inicio > fecha_fin)
            {
                ModelState.AddModelError("XFECHAINICIO_FIN", "La fecha de inicio no puede ser mayor que la fecha de fin.");
            }

            if (string.IsNullOrWhiteSpace(o.XLUGAR) || o.XLUGAR.Length > 200 ||
                !Regex.IsMatch(o.XLUGAR, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$"))
                ModelState.AddModelError("XLUGAR", "Debe ingresar un lugar válido (1-200 caracteres, sin caracteres no permitidos).");

            if (!string.IsNullOrWhiteSpace(o.XCOMPROBANTE))
            {
                if (o.XCOMPROBANTE.Length > 250 ||
                    !Regex.IsMatch(o.XCOMPROBANTE, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$"))
                {
                    ModelState.AddModelError("XCOMPROBANTE", "Debe ingresar un comprobante válido (hasta 250 caracteres, sin caracteres especiales no permitidos).");
                }
            }

            if ((string.IsNullOrWhiteSpace(o.XID_VIATICO) || o.XID_VIATICO == "1") &&
                (string.IsNullOrWhiteSpace(o.XID_PSJTERRESTRE) || o.XID_PSJTERRESTRE == "1") &&
                (string.IsNullOrWhiteSpace(o.XID_PSJAEREO) || o.XID_PSJAEREO == "1") &&
                (string.IsNullOrWhiteSpace(o.XID_MOVILIDAD) || o.XID_MOVILIDAD == "1")
                )
            {
                //SI TODOS SON NULOS
                if (!string.IsNullOrWhiteSpace(o.XID_MONEDA))
                {
                    ModelState.AddModelError("XMONEDA", "No debe ingresar un tipo de moneda si no se ingresan valores de viático, pasajes o movilidad.");
                }
            }
            else
            {
                //NO SON TODOS NULOS
                if (string.IsNullOrWhiteSpace(o.XID_MONEDA))
                {
                    ModelState.AddModelError("XID_MONEDA", "Debe ingresar una moneda.");
                } 
            }

            if (string.IsNullOrWhiteSpace(o.XID_ESTADO))
                ModelState.AddModelError("XID_ESTADO", "Debe ingresar un estado.");
              
            if (string.IsNullOrWhiteSpace(o.XID_TIPOINSPECCION))
                ModelState.AddModelError("XID_TIPOINSPECCION", "Debe ingresar un tipo inspección.");
               
        }

    }
}

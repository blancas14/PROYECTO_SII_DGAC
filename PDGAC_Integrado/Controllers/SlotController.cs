using Entidades.Helpers;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using System.Globalization;
using UtilFactoria;
using PDGAC_Integrado.Helper;
using ClosedXML.Excel;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using PDGAC_Integrado.pe.gob.wsCE.wwss;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class SlotController : Controller
    {
        //
        // GET: /Slot/

        public ActionResult Index()
        {
            T_GENM_ASIGNA_SLOT o_Slot = new T_GENM_ASIGNA_SLOT();
            o_Slot.l_T_Mae_Temporada_Slot = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_asig_slot();
            o_Slot.l_T_Mae_Temporada_Slot_Inicial = new T_MAE_TEMPORADA_SLOT_LN().prd_select_temporada_slot();

            o_Slot.l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
            o_Slot.l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
            o_Slot.l_T_Mae_Tipo_Operacion_Slot = new List<T_MAE_TIPO_OPERA_SLOT>();
            o_Slot.l_T_Genm_Numero_Vuelo = new List<T_GENM_DISCUSION_SLOT>();
            o_Slot.l_T_Mae_Etiqueta_Slot = new T_MAE_ETIQUETA_SLOT_LN().prd_select_etiqueta_slot();
            o_Slot.l_T_Genm_Numero_Vuelo = new List<T_GENM_DISCUSION_SLOT>();
            

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Slot);
        }

        [HttpPost]
        public JsonResult ListarSlot(int Id_Temporada_Slot = 0, int Id_Aerolinea = 0, int Id_Aeropuerto = 0, int Id_Tipo_Operacion = 0, string Flight = "", string Aircraft = "", int Id_Etiqueta_Slot = 0 , string str_fec_ini = "" , string str_fec_fin = "", string str_fec_ini_LT = "", string str_fec_fin_LT = "", bool usarFechaLT = false, int page = 1, int pageSize = 10)
        {
            List<T_GENM_ASIGNA_SLOT> l_GENM_ASIGNA = new T_GENM_ASIGNA_SLOT_LN().prd_pag_asigna_slot(Id_Temporada_Slot, Id_Aerolinea, Id_Aeropuerto, Id_Tipo_Operacion, Flight, Aircraft, Id_Etiqueta_Slot, str_fec_ini, str_fec_fin, str_fec_ini_LT, str_fec_fin_LT, usarFechaLT, page, pageSize);

            pageSize = l_GENM_ASIGNA.Count == 0 ? 0 : l_GENM_ASIGNA[0].TotalVirtual;

            return Json(new { pageSize = pageSize, l_Lista = l_GENM_ASIGNA }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetEmpresaFechaTemporada(int Id_Temporada = 0)
        {
            try
            {
                var o_Datos = new T_GENM_ASIGNA_SLOT_LN().prd_get_psa_season_asig_slot(Id_Temporada);

                return Json(new
                {
                    rpta = true,
                    data = o_Datos.l_T_Genm_Persona_Juridica,
                    fecha_inicio_utc = o_Datos.S_FECHA_INICIO_UTC,
                    fecha_fin_utc = o_Datos.S_FECHA_FIN_UTC,
                    fecha_inicio_lt = o_Datos.S_FECHA_INICIO_LT,
                    fecha_fin_lt = o_Datos.S_FECHA_FIN_LT
                }, JsonRequestBehavior.AllowGet);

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

        [HttpPost]
        public JsonResult ValidarFileData(int In_Temporada_Slot, HttpPostedFileBase Documento_Adjunto)
        {
            var listaErrores = new Dictionary<string, object>();
            var registros = new List<T_GENM_ASIGNA_SLOT>();
            var maxErroresMostrar = 100;

            try
            {
                if (Documento_Adjunto == null || Documento_Adjunto.ContentLength == 0)
                    return Json(new { rpta = false, errores = new { Archivo = "Archivo vacío o no adjuntado." } }, JsonRequestBehavior.AllowGet);

                string ruta, messagearchivo, nombreArchivo;
                if (!SaveArchivoFisico(Documento_Adjunto, out ruta, out messagearchivo, out nombreArchivo))
                    return Json(new { rpta = false, errores = new { Archivo = messagearchivo } }, JsonRequestBehavior.AllowGet);

                
                var aeropuertosValidos = new T_MAE_AERODROMO_LN().prd_select_aeropuerto().Select(a => a.IATA.ToUpper()).ToHashSet();
                var tiposerviciosValidos = new T_MAE_TIPO_SERVICIO_SERV_LN().prd_select_tipo_servicio_serv().Select(a => a.CODIGO.ToUpper()).ToHashSet();
                var tipooperacionValidos = new T_MAE_TIPO_OPERA_SLOT_LN().prd_select_tipo_opera_slot().Select(a => a.ABREVIATURA.ToUpper()).ToHashSet();
                var aerolineas = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_portal().Select(a => a.CODIGO_OACI.ToUpper()).ToHashSet();
                var o_Temporada = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_slot(In_Temporada_Slot);

                int fila = 2;
                using (var reader = new StreamReader(ruta))
                {
                    string line;
                    bool isHeader = true;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (isHeader)
                        {
                            isHeader = false;
                            continue;
                        }

                        var fields = line.Split(',');

                        if (fields.Length < 17)
                        {
                            listaErrores[$"Fila {fila}"] = "Número incorrecto de columnas.";
                            if (listaErrores.Count >= maxErroresMostrar) break;
                            fila++;
                            continue;
                        }

                        var erroresFila = new List<string>();

                        string codigoOaci = fields[0].Trim().ToUpper();
                        string prefijo = codigoOaci.Length >= 3 ? codigoOaci.Substring(0, 3) : "";

                        // Validaciones
                        if (string.IsNullOrWhiteSpace(fields[0]))
                            erroresFila.Add("FLIGHT obligatorio.");
                        else if (!aerolineas.Contains(prefijo))
                            erroresFila.Add($"Código OACI '{prefijo}' no registrado.");

                        if (string.IsNullOrWhiteSpace(fields[1]) || !aeropuertosValidos.Contains(fields[1].Trim().ToUpper()))
                            erroresFila.Add("AIRPORT inválido o no existe.");

                        if (string.IsNullOrWhiteSpace(fields[2]) || !fields[2].Equals(o_Temporada.ABREVIATURA, StringComparison.OrdinalIgnoreCase))
                            erroresFila.Add("SEASON inválido o no coincide.");

                        if (string.IsNullOrWhiteSpace(fields[3]) || !tipooperacionValidos.Contains(fields[3].Trim().ToUpper()))
                            erroresFila.Add("A/D inválido o no existe.");

                        if (string.IsNullOrWhiteSpace(fields[4])) erroresFila.Add("SEATS obligatorio.");
                        if (string.IsNullOrWhiteSpace(fields[5])) erroresFila.Add("AIRCRAFT obligatorio.");

                        if (string.IsNullOrWhiteSpace(fields[6]) || !aeropuertosValidos.Contains(fields[6].Trim().ToUpper()))
                            erroresFila.Add("OD inválido o no existe.");

                        if (string.IsNullOrWhiteSpace(fields[7])) erroresFila.Add("VIA obligatorio.");
                        if (string.IsNullOrWhiteSpace(fields[14])) erroresFila.Add("RSN obligatorio.");
                        if (string.IsNullOrWhiteSpace(fields[15]) || !tiposerviciosValidos.Contains(fields[15].Trim().ToUpper()))
                            erroresFila.Add("SERV inválido o no existe.");
                        if (string.IsNullOrWhiteSpace(fields[16])) erroresFila.Add("TERMINAL obligatorio.");

                        // Fechas y horas
                        if (!DateTime.TryParseExact(fields[8], "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaUtc))
                            erroresFila.Add("S_DATE_UTC inválido.");
                        else if (fechaUtc < o_Temporada.FECHA_INICIO || fechaUtc > o_Temporada.FECHA_FIN)
                            erroresFila.Add("S_DATE_UTC fuera de rango temporada.");

                        if (!DateTime.TryParseExact(fields[11], "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaLt))
                            erroresFila.Add("S_DATE_LT inválido.");

                        string[] camposHora = { fields[9], fields[10], fields[12], fields[13] };
                        foreach (var hora in camposHora)
                        {
                            if (!DateTime.TryParseExact(hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                                erroresFila.Add($"Hora inválida: {hora}");
                        }
                                                
                        if (erroresFila.Any())
                        {
                            listaErrores[$"Fila {fila}"] = string.Join(" | ", erroresFila);
                            if (listaErrores.Count >= maxErroresMostrar) break;
                        }
                        else
                        {
                            registros.Add(new T_GENM_ASIGNA_SLOT
                            {
                                FLIGHT = codigoOaci,
                                AIRPORT = fields[1].Trim().ToUpper(),
                                SEASON = fields[2].Trim().ToUpper(),
                                AD = fields[3].Trim().ToUpper(),
                                SEATS = fields[4].Trim().ToUpper(),
                                AIRCRAFT = fields[5].Trim().ToUpper(),
                                OD = fields[6].Trim().ToUpper(),
                                VIA = fields[7].Trim().ToUpper(),
                                S_DATE_UTC = fechaUtc,
                                S_TIME_UTC = fields[9].Trim(),
                                R_TIME_UTC = fields[10].Trim(),
                                S_DATE_LT = fechaLt,
                                S_TIME_LT = fields[12].Trim(),
                                R_TIME_LT = fields[13].Trim(),
                                RSN = fields[14].Trim().ToUpper(),
                                SERV = fields[15].Trim().ToUpper(),
                                TERMINAL = fields[16].Trim().ToUpper(),
                                CODIGO_OACI = prefijo
                            });
                        }

                        fila++;
                    }
                }

                
                if (listaErrores.Any())
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = listaErrores,
                        totalErrores = listaErrores.Count,
                        mensaje = $"Se encontraron errores. Se muestran máximo {maxErroresMostrar}."
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    rpta = true,
                    mensaje = "Archivo validado exitosamente.",
                    totalRegistros = registros.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { rpta = false, errores = new { Error = ex.Message } }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveData(int In_Etiqueta_Slot, int In_Temporada_Slot, HttpPostedFileBase Documento_Adjunto)
        {
            var listaErrores = new Dictionary<string, object>();
            var registros = new List<T_GENM_ASIGNA_SLOT>();
            var maxErroresMostrar = 100;

            try
            {
                if (Documento_Adjunto == null || Documento_Adjunto.ContentLength == 0)
                    return Json(new { rpta = false, errores = new { Archivo = "Archivo vacío o no adjuntado." } }, JsonRequestBehavior.AllowGet);

                string ruta, messagearchivo, nombreArchivo;
                if (!SaveArchivoFisico(Documento_Adjunto, out ruta, out messagearchivo, out nombreArchivo))
                    return Json(new { rpta = false, errores = new { Archivo = messagearchivo } }, JsonRequestBehavior.AllowGet);
                                
                int fila = 2; 
                using (var reader = new StreamReader(ruta))
                {
                    string line;
                    bool isHeader = true;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (isHeader)
                        {
                            isHeader = false;
                            continue;
                        }

                        var fields = line.Split(',');

                        if (fields.Length < 17)
                        {
                            listaErrores[$"Fila {fila}"] = "Número incorrecto de columnas.";
                            if (listaErrores.Count >= maxErroresMostrar) break;
                            fila++;
                            continue;
                        }

                        string codigoOaci = fields[0].Trim().ToUpper();
                        string prefijo = codigoOaci.Length >= 3 ? codigoOaci.Substring(0, 3) : "";


                        var slot = new T_GENM_ASIGNA_SLOT
                        {
                            FLIGHT = codigoOaci,
                            AIRPORT = fields[1].Trim().ToUpper(),
                            SEASON = fields[2].Trim().ToUpper(),
                            AD = fields[3].Trim().ToUpper(),
                            SEATS = fields[4].Trim().ToUpper(),
                            AIRCRAFT = fields[5].Trim().ToUpper(),
                            OD = fields[6].Trim().ToUpper(),
                            VIA = fields[7].Trim().ToUpper(),
                            S_DATE_UTC = DateTime.ParseExact(fields[8], "dd-MM-yyyy", CultureInfo.InvariantCulture),
                            S_TIME_UTC = fields[9].Trim(),
                            R_TIME_UTC = fields[10].Trim(),
                            S_DATE_LT = DateTime.ParseExact(fields[11], "dd-MM-yyyy", CultureInfo.InvariantCulture),
                            S_TIME_LT = fields[12].Trim(),
                            R_TIME_LT = fields[13].Trim(),
                            RSN = fields[14].Trim().ToUpper(),
                            SERV = fields[15].Trim().ToUpper(),
                            TERMINAL = fields[16].Trim().ToUpper(),
                            CODIGO_OACI = prefijo
                        };
                        registros.Add(slot);
                    }
                }

                if (registros.Any())
                {

                    var fechasHoras = registros
                        .Select(r => new { S_DATE_UTC = r.S_DATE_UTC.ToString("yyyy-MM-dd"), S_TIME_UTC = r.S_TIME_UTC })
                        .Distinct()
                        .ToList();

                    var xFechasHoras = new XElement("FECHAS_HORAS",
                        from fh in fechasHoras
                        select new XElement("FECHA_HORA",
                            new XElement("S_DATE_UTC", fh.S_DATE_UTC),
                            new XElement("S_TIME_UTC", fh.S_TIME_UTC)
                        )
                    );

                    var xDatosSlot = new XElement("ROW",
                        from emp in registros
                        select new XElement("T_GENM_ASIGNA_SLOT",
                            new XElement("FLIGHT", emp.FLIGHT),
                            new XElement("AIRPORT", emp.AIRPORT),
                            new XElement("SEASON", emp.SEASON),
                            new XElement("AD", emp.AD),
                            new XElement("SEATS", emp.SEATS),
                            new XElement("AIRCRAFT", emp.AIRCRAFT),
                            new XElement("OD", emp.OD),
                            new XElement("VIA", emp.VIA),
                            new XElement("S_DATE_UTC", emp.S_DATE_UTC),
                            new XElement("S_TIME_UTC", emp.S_TIME_UTC),
                            new XElement("R_TIME_UTC", emp.R_TIME_UTC),
                            new XElement("S_DATE_LT", emp.S_DATE_LT),
                            new XElement("S_TIME_LT", emp.S_TIME_LT),
                            new XElement("R_TIME_LT", emp.R_TIME_LT),
                            new XElement("RSN", emp.RSN),
                            new XElement("SERV", emp.SERV),
                            new XElement("TERMINAL", emp.TERMINAL),
                            new XElement("CODIGO_OACI", emp.CODIGO_OACI)
                        )
                    );

                    T_GENM_ASIGNA_SLOT o_Slot = new T_GENM_ASIGNA_SLOT
                    {
                        DESCRIPCION = nombreArchivo,
                        ARCHIVO = messagearchivo,
                        FEC_REG = Variables.FechaHoy,
                        ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO,
                        FLG_ESTADO = true,
                        ID_ETIQUETA_SLOT = In_Etiqueta_Slot,
                        ID_TEMPORADA_SLOT = In_Temporada_Slot
                    };

                    var result = new T_GENM_ASIGNA_SLOT_LN().prd_inserta_slot(o_Slot, xFechasHoras, xDatosSlot);
                }
                

                return Json(new
                {
                    rpta = true,
                    mensaje = "Archivo procesado exitosamente.",
                    totalRegistros = registros.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { rpta = false, errores = new { Error = ex.Message } }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ExportarExcel(
            int Id_Temporada_Slot = 0,
            int Id_Aerolinea = 0,
            int Id_Aeropuerto = 0,
            int Id_Tipo_Operacion = 0,
            string Flight = "",
            string Aircraft = "",
            int Id_Etiqueta_Slot = 0,
            string str_fec_ini = "",
            string str_fec_fin = "",
            string str_fec_ini_LT = "",
            string str_fec_fin_LT = "",
            bool usarFechaLT = false
        )
        {
            var workbook = new XLWorkbook();
            var sheetName = "SLOT";
            var name_excel = usarFechaLT
                ? $"Reporte_ASIGNACIÓN_SLOT_S_DATE_LT_{str_fec_ini_LT}_{str_fec_fin_LT}"
                : $"Reporte_ASIGNACIÓN_SLOT_S_DATE_UTC_{str_fec_ini}_{str_fec_fin}";

            try
            {
                var l_Datos = new T_GENM_ASIGNA_SLOT_LN().prd_rpt_asigna_slot(
                    Id_Temporada_Slot,
                    Id_Aerolinea,
                    Id_Aeropuerto,
                    Id_Tipo_Operacion,
                    Flight,
                    Aircraft,
                    Id_Etiqueta_Slot,
                    str_fec_ini,
                    str_fec_fin,
                    str_fec_ini_LT,
                    str_fec_fin_LT,
                    usarFechaLT
                );

                var ws = workbook.Worksheets.Add(sheetName);

                int fila = 4;
                ws.Cell($"A{fila}").Value = name_excel;
                ws.Range($"A{fila}:T{fila}").Merge().Style
                    .Font.SetBold(true)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                fila += 2; // Saltar dos filas
                ws.Row(fila).Height = 25;

                var headers = new string[]
                {
                    "N°", "AIRLINE", "FLIGHT", "AIRPORT", "SEASON", "AD", "SEATS", "AIRCRAFT", "OD", "VIA",
                    "S_FECHA_UTC", "S_TIME_UTC", "R_TIME_UTC", "S_FECHA_LT", "S_TIME_LT", "R_TIME_LT",
                    "RSN", "SERV", "TERMINAL", "DESC_ETIQUETA"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var col = i + 1;
                    ws.Cell(fila, col).Value = headers[i];
                    ws.Cell(fila, col).Style
                        .Font.SetBold(true)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                }

                int contador = 0;
                foreach (var item in l_Datos)
                {
                    fila++;
                    contador++;

                    ws.Row(fila).Height = 25;

                    var valores = new object[]
                    {
                        contador, item.CODIGO_OACI, item.FLIGHT, item.AIRPORT, item.SEASON,
                        item.AD, item.SEATS, item.AIRCRAFT, item.OD, item.VIA,
                        item.S_FECHA_UTC, item.S_TIME_UTC, item.R_TIME_UTC,
                        item.S_FECHA_LT, item.S_TIME_LT, item.R_TIME_LT,
                        item.RSN, item.SERV, item.TERMINAL, item.DESC_ETIQUETA
                    };

                    for (int i = 0; i < valores.Length; i++)
                    {
                        var col = i + 1;
                        var celda = ws.Cell(fila, col);
                        celda.Value = valores[i];
                        celda.Style
                            .Font.SetBold(true)
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                            .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                        if (headers[i] == "DESC_ETIQUETA")
                        {
                            var colorEtiqueta = GetColorByEtiqueta(item.ID_ETIQUETA_SLOT);
                            celda.Style.Fill.SetBackgroundColor(colorEtiqueta);
                        }
                    }
                }

                var wc = new WebClient();
                byte[] imgBytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                using (var msImg = new MemoryStream(imgBytes))
                {
                    ws.AddPicture(msImg)
                      .MoveTo(ws.Cell("A1").Address)
                      .Scale(0.7);
                }


                for (int i = 1; i <= headers.Length; i++)
                {
                    ws.Column(i).AdjustToContents();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{name_excel}.xlsx");
            }
        }

        private XLColor GetColorByEtiqueta(int idEtiqueta)
        {
            switch (idEtiqueta)
            {
                case 1: return XLColor.FromHtml("#d3d3d3");
                case 2: return XLColor.FromHtml("#d4edda");
                default: return XLColor.White; 
            }
        }


        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string ruta, out string message, out string nombreArchivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSlot"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;

                //string Ruta_Documento = @"D:\FILE_SLOT";

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string nameArchivo = Guid.NewGuid() + ".csv";

                Ruta_Documento = Path.Combine(Ruta_Documento, nameArchivo);

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }

                message = nameArchivo;
                nombreArchivo = Archivo.FileName;
                ruta = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombreArchivo = ex.Message;
                ruta = ex.Message;
            }
            return false;
        }

        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

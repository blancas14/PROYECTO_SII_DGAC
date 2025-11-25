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
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class FDPController : baseController
    {
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_FDP o_T_GENM_FDP = new T_GENM_FDP();

            return View(o_T_GENM_FDP);
        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ListarArchivos(int page = 1, int pageSize = 10)
        {
            List<T_GENM_FDP> l_GENM_FDP = new T_GENM_FDP_LN().prd_sel_pag_fdp(page, pageSize);

            pageSize = l_GENM_FDP.Count == 0 ? 0 : l_GENM_FDP[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_FDP }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult FileData(List<HttpPostedFileBase> Documento_Adjunto)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            
            string ruta = "";
            string messagearchivo = "";
            string nombreArchivo = "";

            try
            {
                int count = 0;
                int countAssume = 0;
                int countSector = 0;
                foreach (var archivo in Documento_Adjunto)
                {
                    count = new T_GENM_FDP_LN().prd_lista_fdp(0).Where(p => p.DESCRIPCION.ToUpper() == archivo.FileName.ToUpper()).Count();

                    if (count != 0)
                    {
                        lista.Add("*", "Ya existe un documento con el mismo nombre." + archivo.FileName);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }



                foreach (var archivo in Documento_Adjunto)
                {
                    if (SaveArchivoFisico(archivo, out ruta, out messagearchivo, out nombreArchivo))
                    {

                        List<T_GENM_DATOS_FDP> flightDataList = new List<T_GENM_DATOS_FDP>();
                        T_GENM_DATOS_FDP currentFlightData = null;

                        using (StreamReader reader = new StreamReader(ruta))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                line = line.Trim();
                                if (line.StartsWith("*********"))
                                {
                                    countAssume = 0;
                                    countSector = 0;
                                    if (currentFlightData != null)
                                    {
                                        flightDataList.Add(currentFlightData);
                                    }
                                    string codigoTramo = line.Substring(9); // Obtener el código del tramo
                                    currentFlightData = new T_GENM_DATOS_FDP
                                    {
                                        CODIGO = codigoTramo.Trim(),
                                        l_T_GEND_TRANSFER_FDP = new List<T_GEND_TRANSFER_FDP>()
                                    };
                                }
                                else if (currentFlightData != null)
                                {
                                    if (line.StartsWith("TRANSFER. SECT"))
                                    {
                                        T_GEND_TRANSFER_FDP transferData = new T_GEND_TRANSFER_FDP
                                        {
                                            DESCRIPCION = line,
                                            SECTOR_TRANSFER = DataUtil.ExtractDescripcion(line),
                                            SECTOR_TRANSFER_I = DataUtil.ExtractDescripcionInicial(line),
                                            CODIGO = currentFlightData.CODIGO
                                        };

                                        DateTime? transferDateTime = DataUtil.ExtractDateTimeFromLine(line);
                                        if (transferDateTime.HasValue)
                                        {
                                            transferData.FECHA = transferDateTime.Value.ToString("dd/MM/yyyy");
                                            transferData.HORA = transferDateTime.Value.ToString("HH:mm:ss");
                                        }

                                        currentFlightData.l_T_GEND_TRANSFER_FDP.Add(transferData);
                                    }
                                    else if (line.StartsWith("RECEIVED AOC"))
                                    {
                                        currentFlightData.RECIEVED = line;

                                        DateTime? transferDateTime = DataUtil.ExtractDateTimeFromLine(line);
                                        if (transferDateTime.HasValue)
                                        {
                                            currentFlightData.FECHA_RECEIVED = transferDateTime.Value.ToString("dd/MM/yyyy");
                                            currentFlightData.HORA_RECEIVED = transferDateTime.Value.ToString("HH:mm:ss");
                                        }
                                    }
                                    else if (line.StartsWith("AUTOMATIC ASSUME"))
                                    {
                                        countAssume = countAssume + 1;
                                        DateTime? transferDateTime = null;
                                        if (countAssume > 1)
                                        {
                                            currentFlightData.ASSUME += " ^ " + line; // Concatenar la línea actual
                                            // Concatenar FECHA_ASSUME y HORA_ASSUME
                                            transferDateTime = DataUtil.ExtractDateTimeFromLine(line);
                                            if (transferDateTime.HasValue)
                                            {
                                                currentFlightData.FECHA_ASSUME += " ^ " + transferDateTime.Value.ToString("dd/MM/yyyy");
                                                currentFlightData.HORA_ASSUME += " ^ " + transferDateTime.Value.ToString("HH:mm:ss");
                                            }
                                        }
                                        else
                                        {
                                            currentFlightData.ASSUME = line;
                                            transferDateTime = DataUtil.ExtractDateTimeFromLine(line);
                                            if (transferDateTime.HasValue)
                                            {
                                                currentFlightData.FECHA_ASSUME = transferDateTime.Value.ToString("dd/MM/yyyy");
                                                currentFlightData.HORA_ASSUME = transferDateTime.Value.ToString("HH:mm:ss");
                                            }
                                        }
                                        
                                    }
                                    else if (line.StartsWith("SECTOR"))
                                    {
                                        countSector = countSector + 1;
                                        //currentFlightData.SECTOR = line.Substring("SECTOR:".Length).Trim();
                                        if (countSector > 1)
                                        {
                                            currentFlightData.SECTOR += " ^ " + line.Substring("SECTOR:".Length).Trim();
                                        }
                                        else
                                        {
                                            currentFlightData.SECTOR = line.Substring("SECTOR:".Length).Trim();
                                        }
                                    }
                                }
                            }


                            if (currentFlightData != null)
                            {

                                flightDataList.Add(currentFlightData);
                            }

                        }

                        List<T_GENM_DATOS_FDP> l_Datos_Fdp = new List<T_GENM_DATOS_FDP>();


                        foreach (var item in flightDataList)
                        {
                            if (!string.IsNullOrEmpty(item.RECIEVED) ||
                                !string.IsNullOrEmpty(item.ASSUME) ||
                                !string.IsNullOrEmpty(item.SECTOR) ||
                                item.l_T_GEND_TRANSFER_FDP.Count > 0)
                            {
                                item.l_T_GEND_TRANSFER_FDP = item.l_T_GEND_TRANSFER_FDP.OrderBy(detail => detail.FECHA_HORA).ToList();
                                l_Datos_Fdp.Add(item);
                            }
                        }



                        T_GENM_FDP o_Data = new T_GENM_FDP();
                        o_Data.DESCRIPCION = nombreArchivo;
                        o_Data.ARCHIVO = messagearchivo;
                        o_Data.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Data.FEC_REG = Variables.FechaHoy;



                        var xDatosFdp = new XElement("ROW",
                        from emp in l_Datos_Fdp
                        select new XElement("T_GENM_DATOS_FDP",
                                new XElement("RECIEVED", emp.RECIEVED),
                                new XElement("FECHA_RECEIVED", emp.FECHA_RECEIVED),
                                new XElement("HORA_RECEIVED", emp.HORA_RECEIVED),
                                new XElement("ASSUME", emp.ASSUME),
                                new XElement("FECHA_ASSUME", emp.FECHA_ASSUME),
                                new XElement("HORA_ASSUME", emp.HORA_ASSUME),
                                new XElement("SECTOR", emp.SECTOR),
                                new XElement("CODIGO", emp.CODIGO),
                                new XElement("DETALLES",
                                    from detalle in emp.l_T_GEND_TRANSFER_FDP
                                    select new XElement("T_GEND_TRANSFER_FDP",
                                        new XElement("DESCRIPCION", detalle.DESCRIPCION.Replace("&gt;", ">")),
                                        new XElement("SECTOR_TRANSFER", detalle.SECTOR_TRANSFER),
                                        new XElement("SECTOR_TRANSFER_I", detalle.SECTOR_TRANSFER_I),
                                        new XElement("FECHA_HORA", detalle.FECHA_HORA),
                                        new XElement("FECHA", detalle.FECHA),
                                        new XElement("HORA", detalle.HORA)
                                    )
                                )
                            )
                        );

                        result = new T_GENM_FDP_LN().prd_inserta_fdp(o_Data, xDatosFdp);

                    }
                    else
                    {
                        lista.Add("*", messagearchivo);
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
                rpta = true/*,
                Str = Str.ToString().Trim()*/
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string ruta, out string message, out string nombreArchivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFDP"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string nameArchivo = Guid.NewGuid() + ".txt";

                Ruta_Documento = Ruta_Documento + @"\" + nameArchivo;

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

        
        [UserSystem]
        public ActionResult VisualizarFDP(string Index = "", string Flg_Conforme = "0")
        {
            int Id_Fdp = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            var datos = new T_GENM_FDP_LN().prd_detalle_fdp(Id_Fdp);
            T_GENM_DATOS_FDP o_Data = new T_GENM_DATOS_FDP();
            o_Data.XID_FDP = datos.XID_FDP;
            o_Data.NOMBRE = datos.DESCRIPCION;
            o_Data.FLG_CONFORME = Flg_Conforme;

            return View("VisualizarFDP", o_Data);
        }

        [UserSystem]
        public ActionResult CorregirFDP(string Index = "")
        {
            int Id_Fdp = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            var datos = new T_GENM_FDP_LN().prd_detalle_fdp(Id_Fdp);
            T_GENM_DATOS_FDP o_Data = new T_GENM_DATOS_FDP();
            o_Data.XID_FDP = datos.XID_FDP;
            o_Data.NOMBRE = datos.DESCRIPCION;

            return View("CorregirFDP", o_Data);
        }

        [UserSystem]
        public ActionResult FDPConforme(string Index = "", string Flg_Conforme = "0")
        {
            int Id_Fdp = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            var datos = new T_GENM_FDP_LN().prd_detalle_fdp(Id_Fdp);
            T_GENM_DATOS_FDP o_Data = new T_GENM_DATOS_FDP();
            o_Data.XID_FDP = datos.XID_FDP;
            o_Data.NOMBRE = datos.DESCRIPCION;
            o_Data.FLG_CONFORME = Flg_Conforme;

            return View("FDPConforme", o_Data);
        }

        [UserSystem]
        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarFDP(string Id_Fdp, string Descripcion, string Flg_Conforme, int page = 1, int pageSize = 10)
        {
            List<T_GENM_DATOS_FDP> l_Datos = new T_GENM_FDP_LN().prd_lista_datos_fdp(Id_Fdp, Descripcion, Flg_Conforme, page, pageSize);

            var total = l_Datos.Count == 0 ? 0 : l_Datos[0].TotalVirtual;

            return Json(new { TotalVirtual = total, l_Datos = l_Datos }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveResultado(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            

            try
            {
                objT_GENM_DATOS_FDP.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objT_GENM_DATOS_FDP.FEC_REG = Variables.FechaHoy;

                var xDatosFdp = new XElement("ROW",
                    from emp in objT_GENM_DATOS_FDP.l_T_GEND_FDP_FINAL
                    select new XElement("T_GEND_FDP_FINAL",
                            new XElement("SECTOR_TRANSFER", emp.SECTOR_TRANSFER.ToUpper()),
                            new XElement("FECHA_TRANSFER", emp.FECHA_TRANSFER),
                            new XElement("NUMERO_HORA", emp.NUMERO_HORA)
                        )
                    );

                result = new T_GENM_FDP_LN().prd_inserta_fdp_final(objT_GENM_DATOS_FDP, xDatosFdp);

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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveExclusion(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();


            try
            {
                objT_GENM_DATOS_FDP.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objT_GENM_DATOS_FDP.FEC_REG = Variables.FechaHoy;


                result = new T_GENM_FDP_LN().prd_excluir_fdp_final(objT_GENM_DATOS_FDP);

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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ExportarExcel(string Index)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_FDP";
            

            try
            {
                List<T_GENM_DATOS_FDP> l_Datos = new List<T_GENM_DATOS_FDP>();
                l_Datos = new T_GENM_FDP_LN().prd_rpt_fdp(Index);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("FDP");
                
                var fila = 4;

                //HojaData.Cell("A" + fila).SetValue("LISTADO DE EVALUACIONES REALIZADAS")
                //                  .Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                //                  .Font.SetBold(true)
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //HojaData.Range("A" + fila + ":Q" + fila).Merge();

                //
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("SECTOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("FECHA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("HORA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                foreach (var item in l_Datos)
                {
                    ++fila;

                    HojaData.Row(fila).Height = 25;

                    HojaData.Cell("A" + fila).SetValue(item.VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                                  
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)                                  
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.SECTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.FECHA_TRANSFER)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.HORA_TRANSFER)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    


                }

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
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();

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
        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarCorregidoFDP(string Id_Fdp, string Descripcion, int page = 1, int pageSize = 10)
        {
            List<T_GENM_DATOS_FDP> l_Datos = new T_GENM_FDP_LN().prd_lista_corregido_fdp(Id_Fdp, Descripcion, page, pageSize);

            var total = l_Datos.Count == 0 ? 0 : l_Datos[0].TotalVirtual;

            return Json(new { TotalVirtual = total, l_Datos = l_Datos }, JsonRequestBehavior.AllowGet);
        }

    }
}

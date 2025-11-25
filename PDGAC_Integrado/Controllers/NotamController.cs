using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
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
    [UserSystem]
    public class NotamController : baseController
    {
        //
        // GET: /Notam/

        public ActionResult Index()
        {
            T_GENM_NOTAM o_Datos = new T_GENM_NOTAM();
            o_Datos.l_T_Mae_Aerodromo = new T_MAE_AERODROMO_LN().prd_select_aeropuerto();
            o_Datos.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            var primerAno = o_Datos.l_T_Mae_Ano.FirstOrDefault();
            int idAno = primerAno.ID_ANO;

            o_Datos.l_T_Genm_Notam = new T_GENM_NOTAM_LN().prd_get_nro_notam(idAno);

            int anioSeleccionado = 0;
            if (!string.IsNullOrEmpty(primerAno.DESCRIPCION))
            {
                int.TryParse(primerAno.DESCRIPCION, out anioSeleccionado);
            }

            if (anioSeleccionado == 0)
            {
                anioSeleccionado = DateTime.Now.Year;
            }

            ViewBag.AnioSeleccionado = anioSeleccionado;
            ViewBag.fecha1 = new DateTime(anioSeleccionado, 1, 1);
            ViewBag.fecha2 = new DateTime(anioSeleccionado, 12, 31);

            return View(o_Datos);
        }
        
        [HttpPost]
        public JsonResult ListaNotam(int Id_Aerodromo = 0, int Id_Ano = 0, int Id_Numero = 0, string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {
            List<T_GENM_NOTAM> l_Lista_Notam = new List<T_GENM_NOTAM>();

            l_Lista_Notam = new T_GENM_NOTAM_LN().prd_pag_notam(Id_Aerodromo, Id_Ano, Id_Numero, str_fec_ini, str_fec_fin, page, pageSize);

            pageSize = l_Lista_Notam.Count == 0 ? 0 : l_Lista_Notam[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Notam, pageSize = pageSize });
        }

        [HttpPost]
        [AjaxOnly]
        public ContentResult GetNumero(int Id_Ano = 0)
        {
            try
            {
                var numeros = new T_GENM_NOTAM_LN().prd_get_nro_notam(Id_Ano);

                var json = JsonConvert.SerializeObject(new
                {
                    rpta = true,
                    data = numeros
                });

                return Content(json, "application/json");
            }
            catch (Exception e)
            {
                var json = JsonConvert.SerializeObject(new
                {
                    rpta = false,
                    data = e.Message
                });

                return Content(json, "application/json");
            }
        }

        public ActionResult addNotam(string Index = "")
        {

            T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();

            if (Index.Trim().Equals(string.Empty))
            {
                o_Notam.l_T_Gend_Archivo_Notam = new List<T_GEND_ARCHIVO_NOTAM>();
                o_Notam.l_T_Mae_Aerodromo = new T_MAE_AERODROMO_LN().prd_select_aeropuerto();
            }
            else
            {
                o_Notam = new T_GENM_NOTAM_LN().prd_get_notam(Index);
                o_Notam.l_T_Mae_Aerodromo = new T_MAE_AERODROMO_LN().prd_select_aeropuerto();
            }

            o_Notam.XID_NOTAM = Index;

            return PartialView("addNotam", o_Notam);
        }

        [HttpPost]
        public JsonResult SaveNotam(string o_Datos_Notam, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();

            string Numero = "";
            int Condicion = 0;

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_NOTAM o_T_GENM_NOTAM = JsonConvert.DeserializeObject<T_GENM_NOTAM>(o_Datos_Notam, settings);

                o_Notam.XID_NOTAM = o_T_GENM_NOTAM.XID_NOTAM;
                o_Notam.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_NOTAM.ID_AERODROMO);
                o_Notam.FECHA_INICIO = o_T_GENM_NOTAM.FECHA_INICIO;
                o_Notam.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTAM.HORA_INICIO);
                o_Notam.FECHA_FIN = o_T_GENM_NOTAM.FECHA_FIN;
                o_Notam.HORA_FIN = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTAM.HORA_FIN);
                o_Notam.COMENTARIO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTAM.COMENTARIO);
                o_Notam.ARCHIVO_LISTA = o_T_GENM_NOTAM.ARCHIVO_LISTA;
                o_Notam.FEC_REG = Variables.FechaHoy;
                o_Notam.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Notam.FEC_ACT = Variables.FechaHoy;
                o_Notam.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Notam.FLG_ESTADO = true;

                
                result = new T_GENM_NOTAM_LN().prd_insertar_notam(o_Notam);

                Numero = DataUtil.ObjectToStringTryParse(result["Numero"]);
                Condicion = DataUtil.ObjectToIntTryParse(result["Condicion"]);

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_NOTAM o_T_Gend_Archivo = new T_GEND_ARCHIVO_NOTAM();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_MONITOREO_NOTAM = DataUtil.ObjectToIntTryParse(result["Id_Monitoreo_Notam"]);

                                resultArchivo = new T_GEND_ARCHIVO_NOTAM_LN().prd_inserta_archivo_notam(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


                        }
                    }
                    if (!string.IsNullOrWhiteSpace(o_Notam.ARCHIVO_LISTA))
                    {
                        foreach (var item in o_Notam.ARCHIVO_LISTA.Split(','))
                        {

                            T_GEND_ARCHIVO_NOTAM o_Gend_Archivo = new T_GEND_ARCHIVO_NOTAM_LN().prd_det_file_notam(item);
                            o_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                            o_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Gend_Archivo.FLG_ESTADO = true;
                            o_Gend_Archivo.ID_MONITOREO_NOTAM = DataUtil.ObjectToIntTryParse(result["Id_Monitoreo_Notam"]);

                            resultArchivo = new T_GEND_ARCHIVO_NOTAM_LN().prd_inserta_archivo_notam(o_Gend_Archivo);

                            if (!Convert.ToBoolean(resultArchivo["flag"]))
                            {
                                lista.Add("*", resultArchivo["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

                        }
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
                dataNumero = Numero,
                dataCondicion = Condicion,
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadAdjuntos(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaNotam"];

            T_GEND_ARCHIVO_NOTAM o_Gend_Archivo = new T_GEND_ARCHIVO_NOTAM_LN().prd_det_file_notam(Index);


            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        public ActionResult ExportarExcel(int Id_Aerodromo = 0, int Id_Ano = 0, int Id_Numero = 0, string str_fec_ini = "", string str_fec_fin = "")
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_NOTAM";


            try
            {
                List<T_GENM_NOTAM> l_Datos = new List<T_GENM_NOTAM>();
                l_Datos = new T_GENM_NOTAM_LN().prd_rpt_notam(Id_Aerodromo, Id_Ano, Id_Numero, str_fec_ini, str_fec_fin);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("NOTAM");

                var fila = 4;


                HojaData.Cell("A" + fila).SetValue("LISTADO DE NOTAMS")
                                  .Style
                                  .Font.SetBold(true);

                HojaData.Range("A" + fila + ":I" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true);


                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("CÓDIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("AEROPUERTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("FECHA INICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("HORA INICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("FECHA FIN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("HORA FIN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("COMENTARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("USUARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("FECHA REGISTRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                int contador = 0;
                foreach (var item in l_Datos)
                {
                    ++fila;
                    ++contador;

                    HojaData.Row(fila).Height = 25;

                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.IATA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.FECHA_HORA_INICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.HORA_INICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.FECHA_HORA_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("G" + fila).SetValue(item.HORA_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("H" + fila).SetValue(item.COMENTARIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("I" + fila).SetValue(item.LOGIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("J" + fila).SetValue(item.FECHA_REGISTRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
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

        public ActionResult addSeguimiento(string Index = "")
        {

            T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();
            o_Notam.l_T_Genm_Monitoreo = new T_GENM_NOTAM_LN().prd_get_monitoreo_notam(Index);            
            o_Notam.XID_NOTAM = Index;

            return PartialView("addSeguimiento", o_Notam);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaNotam"];

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;

                //string Ruta_Documento = @"D:\FILE_NOTAM";

                string namefiles = Archivo.FileName;
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileName = Path.GetFileName(namefiles);
                
                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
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

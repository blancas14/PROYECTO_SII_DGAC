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
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class AsistenciaController : baseController
    {
        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAsistencia"];

                string RutaDocumento = @"\\" + server + @"\" + carpeta;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                RutaDocumento = RutaDocumento + @"\" + Guid.NewGuid() + Path.GetExtension(Archivo.FileName).ToLower();

                Archivo.SaveAs(RutaDocumento);

                message = RutaDocumento;

                return true;
            }
            catch (Exception)
            {
                message = "No se puede guardar el archivo vuelva a intentarlo.";
            }

            return false;
        }

        public ActionResult RegistrarAsistencia()
        {
            return View();
        }

        public JsonResult FileData(HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultAsistencia = new Dictionary<string, object>();
            
            //bool rpta = false;
            StringBuilder StrHtml = new StringBuilder();

            try
            {
                string messagearchivo = "";

                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out messagearchivo))
                {
                    int delimeter = 9;
                    int num_registro = 0;
                    //string nombreLocal = "";
                    //string XLOCAL = "";
                    string mensajeErrorTemporal = "";
                    //int num_procesados = 0;
                    int num_errados = 0;

                    char _delimeter = Convert.ToChar(delimeter);

                    string fileName = messagearchivo;

                    FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                    StreamReader streamReader = new StreamReader(stream, System.Text.Encoding.UTF8);

                    string line = "";

                    while ((line = streamReader.ReadLine()) != null)
                    {
                        int contador = line.ToString().Trim().Count();

                        if (contador == 0)
                        {
                            break;
                        }

                        string[] tablaSplit = line.Split(_delimeter);

                        num_registro = num_registro + 1;

                        if (num_registro == 1)
                        {
                            continue; // cabecera
                        }

                        mensajeErrorTemporal = (validandoTemporal(tablaSplit));

                        if (mensajeErrorTemporal == "")
                        {
                            T_GENM_ASISTENCIA o_Genm_Asistencia = new T_GENM_ASISTENCIA();

                            o_Genm_Asistencia.ID_MARCA_TRABAJADOR = DataUtil.ObjectToInt32(tablaSplit[0].ToString().Trim());
                            o_Genm_Asistencia.EMP_NO = tablaSplit[1].ToString().Trim();
                            o_Genm_Asistencia.AC_NO = tablaSplit[2].ToString().Trim();
                            o_Genm_Asistencia.XDIA = tablaSplit[5].ToString().Trim();
                            o_Genm_Asistencia.HORARIO = tablaSplit[6].ToString().Trim();
                            o_Genm_Asistencia.HORA_ENT = tablaSplit[7].ToString().Trim();
                            o_Genm_Asistencia.HORA_SAL = tablaSplit[8].ToString().Trim();
                            o_Genm_Asistencia.MARC_ENT = tablaSplit[9].ToString().Trim();
                            o_Genm_Asistencia.MARC_SAL = tablaSplit[10].ToString().Trim();
                            o_Genm_Asistencia.NORMAL = DataUtil.ObjectStringToBoolean(tablaSplit[11].ToString().Trim());
                            o_Genm_Asistencia.TIEM_REAL = DataUtil.ObjectStringToBoolean(tablaSplit[12].ToString().Trim());
                            o_Genm_Asistencia.NO_CENT = tablaSplit[13].ToString().Trim();
                            o_Genm_Asistencia.SALIO_TEMPR = tablaSplit[14].ToString().Trim();
                            o_Genm_Asistencia.FALTA = (tablaSplit[15].ToString().Trim() == "True");
                            o_Genm_Asistencia.HORA_EXTRA = tablaSplit[16].ToString().Trim();
                            o_Genm_Asistencia.TIEM_TRABAJADO = tablaSplit[17].ToString().Trim();
                            o_Genm_Asistencia.FEC_REG = Variables.FechaHoy;
                            o_Genm_Asistencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Genm_Asistencia.NOM_ARCHIVOTXT = fileName;

                            resultAsistencia = new T_GENM_ASISTENCIA_LN().prd_inserta_asistencia(o_Genm_Asistencia);

                            if (!Convert.ToBoolean(resultAsistencia["flag"]))
                            {
                                lista.Add(num_registro.ToString(), resultAsistencia["flag"].ToString());
                            }
                        }
                        else
                        {
                            lista.Add(num_registro.ToString(), mensajeErrorTemporal);
                        }
                    }

                    if (lista.Count > 0)
                    {
                        StrHtml = new StringBuilder();
                        StrHtml.Append("<div class='table-responsive' >");
                        StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                        StrHtml.Append("<thead>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th colspan='4'>RESULTADOS DEL PROCESO</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th>#</th>");
                        StrHtml.Append("<th>Mensaje</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("</thead>");
                        StrHtml.Append("<tbody>");

                        foreach (var error in lista)
                        {
                            StrHtml.Append("<tr>");
                            StrHtml.Append("<td>" + error.Key + "</td>");
                            StrHtml.Append("<td>" + error.Value + "</td>");
                            StrHtml.Append("</tr>");
                            if (num_errados == 1000)
                            {
                                StrHtml.Append("<tr>");
                                StrHtml.Append("<td>" + error.Key + "</td>");
                                StrHtml.Append("<td>El numero de errores supero los 1000 registros, corregir el archivo.</td>");
                                StrHtml.Append("</tr>");
                                break;
                            }
                            num_errados += 1;
                        }

                        StrHtml.Append("</tbody>");
                        StrHtml.Append("</table>");
                        StrHtml.Append("</div>");
                    }
                    else
                    {
                        StrHtml = new StringBuilder();
                        StrHtml.Append("<div class='alert alert-success alert-dismissible'>");
                        StrHtml.Append("<button type='button' class='close' data-dismiss='alert'><span>×</span></button>");
                        StrHtml.Append("<strong>Se grabo con exito (" + (num_registro - 1) + ") registros</strong>");
                        StrHtml.Append("</div>");
                    }

                    return Json(new
                    {
                        rpta = true,
                        Str = StrHtml.ToString().Trim()
                    }, JsonRequestBehavior.AllowGet);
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

        public string validandoTemporal(string[] tablaSplit)
        {
            string message = "";

            if (tablaSplit.Length != 29)
            {
                message = "La línea presenta " + (tablaSplit.Length + 1) + " datos y debe contener 29 incluyendo datos nulos o vacíos";
                return message;
            }
            if (tablaSplit[0].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del marcador";
                return message;
            }
            if (tablaSplit[1].ToString().Trim() == "" && tablaSplit[2].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del trabajador";
                return message;
            }
            if (DataUtil.DateToStrDMY(tablaSplit[5].ToString().Trim()) == "")
            {
                message = "Falta ingresar el Dia de la asistencia";
                return message;

            }
            if (ValidandoTrabajador(tablaSplit[1].ToString().Trim(), tablaSplit[2].ToString().Trim()) == null)
            {
                message = "El código " + tablaSplit[1].ToString().Trim() + " del trabajador (DNI: " + tablaSplit[2].ToString().Trim() + ") ingresado no está registrado";
                return message;
            }

            return message;
        }

        [UserSystem]
        public T_GENM_TRABAJADOR ValidandoTrabajador(string EMP_NO, string AC_NO)
        {
            T_GENM_TRABAJADOR o_Genm_Trabajador = null;

            try
            {
                o_Genm_Trabajador = new T_GENM_ASISTENCIA_LN().prd_validando_trabajador(EMP_NO, AC_NO);
            }
            catch (Exception)
            {
                o_Genm_Trabajador = null;
            }

            return o_Genm_Trabajador;
        }

        public ActionResult Index(string XID_TRABAJADOR = "")
        {
            ViewBag.Anos = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.Meses = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(XID_TRABAJADOR);

            return PartialView(new T_GENM_ASISTENCIA() { XID_TRABAJADOR = XID_TRABAJADOR });
        }

        [HttpPost]
        public JsonResult ListarAsistencia(T_GENM_ASISTENCIA s_Genm_Asistencia, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ASISTENCIA> l_REGISTRO = new T_GENM_ASISTENCIA_LN().prd_pagina_asistencia(s_Genm_Asistencia, page, pageSize);

            pageSize = l_REGISTRO.Count == 0 ? 0 : l_REGISTRO[0].TotalVirtual;

            return Json(new { l_REGISTRO = l_REGISTRO, pageSize = pageSize });
        }

        public ActionResult ReporteAsistencia()
        {
            ViewBag.Direcciones = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc().OrderBy(o => o.DESCRIPCION);
            ViewBag.Coordinaciones = new List<T_GENM_COORDINACION_TECNICA>();
            ViewBag.Trabajadores = new List<T_GENM_TRABAJADOR>();

            return View();
        }

        public ActionResult ReporteAsistenciaDG()
        {
            var Direccion = new T_GENM_TRABAJADOR_LN().prd_detalle_direccion_mtc(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            var Coordinaciones = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(Direccion.ID_DIRECCION_MTC).OrderBy(o => o.DESCRIPCION);
            ViewBag.Direccion = Direccion;
            ViewBag.Direcciones = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc().OrderBy(o => o.DESCRIPCION);
            ViewBag.Coordinaciones = Coordinaciones
                .Select(o => new T_GENM_COORDINACION_TECNICA(o.ID_COORDINACION_TECNICA, o.DESCRIPCION))
                .Distinct(new TGenmCoordinacionTecnicaComparer());
            ViewBag.Trabajadores = new List<T_GENM_TRABAJADOR>();

            var SinCoordinacion = Coordinaciones.Where(o => o.DESCRIPCION == Entidades.Helpers.ConfigSettings.ReadConfigValue("SinCoordinacion", "-")).FirstOrDefault();
            if (SinCoordinacion != null)
            {
                ViewBag.IdSinCoordinacion = SinCoordinacion.ID_COORDINACION_TECNICA;
                ViewBag.Trabajadores = new T_GENM_TRABAJADOR_LN().prd_get_trabajadores_coordinacion(SinCoordinacion.ID_COORDINACION_TECNICA);
            }

            return View();
        }

        public ActionResult ReporteAsistenciaDL()
        {
            var Direccion = new T_GENM_TRABAJADOR_LN().prd_detalle_direccion_mtc(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            var Coordinaciones = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(Direccion.ID_DIRECCION_MTC).OrderBy(o => o.DESCRIPCION);

            ViewBag.Direccion = Direccion;
            ViewBag.Coordinaciones = Coordinaciones
                .Select(o => new T_GENM_COORDINACION_TECNICA(o.ID_COORDINACION_TECNICA, o.DESCRIPCION))
                .Distinct(new TGenmCoordinacionTecnicaComparer());
            ViewBag.Trabajadores = new List<T_GENM_TRABAJADOR>();

            var SinCoordinacion = Coordinaciones.Where(o => o.DESCRIPCION == Entidades.Helpers.ConfigSettings.ReadConfigValue("SinCoordinacion", "-")).FirstOrDefault();
            if (SinCoordinacion != null)
            {
                ViewBag.IdSinCoordinacion = SinCoordinacion.ID_COORDINACION_TECNICA;
                ViewBag.Trabajadores = new T_GENM_TRABAJADOR_LN().prd_get_trabajadores_coordinacion(SinCoordinacion.ID_COORDINACION_TECNICA);
            }

            return View();
        }

        public JsonResult ListarCoordinaciones(int ID_DIRECCION_MTC = 0)
        {
            try
            {
                var Coordinaciones = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC).OrderBy(o => o.DESCRIPCION);
                var SinCoordinacion = Coordinaciones.Where(o => o.DESCRIPCION == Entidades.Helpers.ConfigSettings.ReadConfigValue("SinCoordinacion", "-")).FirstOrDefault();

                return Json(new
                {
                    rpta = true,
                    IdSinCoordinacion = (SinCoordinacion == null ? 0 : SinCoordinacion.ID_COORDINACION_TECNICA),
                    coordinaciones = Coordinaciones.Select(o => new T_GENM_COORDINACION_TECNICA(o.ID_COORDINACION_TECNICA, o.DESCRIPCION))
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    IdSinCoordinacion = 0,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ListarTrabajadores(int ID_COORDINACION_TECNICA = 0)
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    trabajadores = new T_GENM_TRABAJADOR_LN().prd_get_trabajadores_coordinacion(ID_COORDINACION_TECNICA)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult rptReporteAsistencia(string FechaInicio, string FechaTermino, int IdDireccionMTC = 0, int IdCoordinacionTecnica = 0, int IdTrabajador = 0, bool Desagrupar = false)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = Desagrupar 
                ? "Licencias/rptReporteAsistencia.rdl"
                : IdTrabajador == 0
                    ? "Licencias/rptReporteAsistencia2.rdl"
                    : "Licencias/rptReporteAsistenciaTrabajador.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_FIN", Str_Value = FechaTermino });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_DIRECCION_MTC", Str_Value = IdDireccionMTC.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_COORDINACION_TECNICA", Str_Value = IdCoordinacionTecnica.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TRABAJADOR", Str_Value = IdTrabajador.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }
    }
}

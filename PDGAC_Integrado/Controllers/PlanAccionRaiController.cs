using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PlanAccionRaiController : baseController
    {
        //
        // GET: /PlanAccionRai/
        bool flg_envio_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));


        public ActionResult Index(string Index)
        {
            T_GENM_NOTIFICACION_RAI o_Notificacion = new T_GENM_NOTIFICACION_RAI();            
            o_Notificacion = new T_GENM_NOTIFICACION_RAI_LN().prd_get_reporte_rai(Index);
            o_Notificacion.XID_NOTIFICACION_RAI = Index;
            return View(o_Notificacion);
        }

        [HttpPost]
        public JsonResult ListarBandeja(string Index)
        {
            List<T_GEND_ENVIOS_RAI> l_Bandeja = new List<T_GEND_ENVIOS_RAI>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Bandeja = new T_GEND_ENVIOS_RAI_LN().prd_select_bandeja_rai(Index);

            }

            return Json(new { l_Observacion = l_Bandeja });
        }

        public ActionResult addMensaje()
        {
            T_GEND_ENVIOS_RAI o_Mensaje = new T_GEND_ENVIOS_RAI();
            o_Mensaje.l_T_MAE_SITUACION_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();

            return PartialView("addMensaje", o_Mensaje);

        }

        [HttpPost]
        public ActionResult SaveMensaje(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultFile = new Dictionary<string, object>();


            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];
            string message = "";
            string ruta = "";
            string nombre = "";

            try
            {
                List<T_GEND_FILE_NOTIFICA_RAI> l_Archivo = new List<T_GEND_FILE_NOTIFICA_RAI>();



                if (o_T_Genm_Bandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Bandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out message, out nombre, out ruta))
                        {
                            T_GEND_FILE_NOTIFICA_RAI o_Archivo = new T_GEND_FILE_NOTIFICA_RAI();
                            o_Archivo.ARCHIVO = message;
                            o_Archivo.DESCRIPCION = nombre;
                            l_Archivo.Add(o_Archivo);
                        }
                        else
                        {
                            lista.Add("*", message);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }
                }

                var xEleArchivo = new XElement("ROW",
                        from emp in l_Archivo
                        select new XElement("T_GEND_FILE_NOTIFICA_RAI",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Bandeja.FEC_ACT = DateTime.Now;
                o_T_Genm_Bandeja.FEC_REG = DateTime.Now;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;

                result = new T_GEND_ENVIOS_RAI_LN().prd_registrar_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);

                

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }                
                else
                {
                    
                    if (flg_envio_correo)
                    {
                        EnviarMensajeCorreoRai(o_T_Genm_Bandeja, result);
                    }
                        
                }

                if (o_T_Genm_Bandeja.ID_SITUACION_FO == 4)
                {
                    result = new T_GENM_PLAN_ACCION_RAI_LN().prd_generar_plan_accion_rai(o_T_Genm_Bandeja);

                    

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


                return Json(new
                {
                    rpta = true,
                    errores = "Enviado exitosamente.",
                    flg_situacion = DataUtil.ObjectToIntTryParse(o_T_Genm_Bandeja.ID_SITUACION_FO),
                    flg_enviado = "1"
                }, JsonRequestBehavior.AllowGet);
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
        }

        private void EnviarMensajeCorreoRai(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja, Dictionary<string, object> result)
        {
            int Id_Notificacion = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_NOTIFICACION_RAI, VariablesWeb.AuthKey));
            string CorreoMain = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
            string CorreoCC = new T_GEND_ENVIOS_RAI_LN().prd_get_correo_respuesta_rai(Id_Notificacion);
            string UrlSoftware = "https://siidgac.mtc.gob.pe";

            CCorreo mail = new CCorreo();
            StringBuilder MailBody = new StringBuilder();

            MailBody.Append("Buen Día Estimad@<br/><br/>");
            MailBody.Append(o_T_Genm_Bandeja.DESCRIPCION + "<br/><br/>");
            MailBody.Append("El código del notificación es: <b>" + DataUtil.ObjectToStringTryParse(result["codigoNotificacion"]) + "</b>.<br/><br/>");
            MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
            MailBody.Append("Saludos.");
            mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Respuesta del Plan de Acción RAI", MailBody, "", "", "", null, o_T_Genm_Bandeja.file_solicitud);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName;
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileNamex = Path.GetFileName(namefiles);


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
                nombre_archivo = namefiles;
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

        public ActionResult IndexUser(string Index)
        {
            bool flg = new T_GEND_ENVIOS_RAI_LN().prd_recepcion_rai(Index);

            T_GENM_NOTIFICACION_RAI o_Notificacion = new T_GENM_NOTIFICACION_RAI();
            o_Notificacion = new T_GENM_NOTIFICACION_RAI_LN().prd_get_reporte_rai(Index);
            o_Notificacion.XID_NOTIFICACION_RAI = Index;
            return View(o_Notificacion);
        }

        public ActionResult addRespuesta()
        {
            T_GEND_ENVIOS_RAI o_Respuesta = new T_GEND_ENVIOS_RAI();


            return PartialView("addRespuesta", o_Respuesta);

        }

        [HttpPost]
        public ActionResult SaveRespuesta(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_RAI> l_Archivo = new List<T_GEND_FILE_NOTIFICA_RAI>();

                string message = "";
                string nombre = "";
                string ruta = "";



                if (o_T_Genm_Bandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Bandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out message, out nombre, out ruta))
                        {
                            T_GEND_FILE_NOTIFICA_RAI o_Archivo = new T_GEND_FILE_NOTIFICA_RAI();
                            o_Archivo.ARCHIVO = message;
                            o_Archivo.DESCRIPCION = nombre;
                            l_Archivo.Add(o_Archivo);
                        }
                        else
                        {
                            lista.Add("*", message);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }
                }

                var xEleArchivo = new XElement("ROW",
                        from emp in l_Archivo
                        select new XElement("T_GEND_FILE_NOTIFICA_RAI",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Bandeja.FEC_ACT = DateTime.Now;
                o_T_Genm_Bandeja.FEC_REG = DateTime.Now;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.LOGIN_F = VariablesWeb.oT_Genm_Usuario.LOGIN;


                result = new T_GEND_ENVIOS_RAI_LN().prd_update_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (flg_envio_correo)
                    {
                        EnviarRespuestaCorreoRai(o_T_Genm_Bandeja, result);
                    }
                        

                }
                return Json(new
                {
                    rpta = true,
                    errores = "Enviado exitosamente.",
                    flg_situacion = DataUtil.ObjectToIntTryParse(o_T_Genm_Bandeja.ID_SITUACION_FO),
                    flg_enviado = "1"
                }, JsonRequestBehavior.AllowGet);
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
        }

        private void EnviarRespuestaCorreoRai(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja, Dictionary<string, object> result)
        {
            int Id_Usuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            int Id_Notificacion = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_NOTIFICACION_RAI, VariablesWeb.AuthKey));
            string CorreoMain = new T_GEND_ENVIOS_RAI_LN().prd_get_email_psa_rai(Id_Usuario);
            string CorreoCC = new T_GEND_ENVIOS_RAI_LN().prd_get_correo_respuesta_rai(Id_Notificacion);
            CCorreo mail = new CCorreo();
            StringBuilder MailBody = new StringBuilder();

            MailBody.Append("Buen Día Estimad@<br/><br/>");
            MailBody.Append(o_T_Genm_Bandeja.RESPUESTA + "<br/><br/>");
            MailBody.Append("El código del notificación es: <b>" + DataUtil.ObjectToStringTryParse(result["codigoNotificacion"]) + "</b>.<br/><br/>");
            MailBody.Append("Saludos.");
            mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Respuesta del Plan de Acción RAI", MailBody, "", "", "", null, o_T_Genm_Bandeja.file_solicitud);
        }

        public ActionResult DescargarRai(string Index)
        {
            
            try
            {
                int Id_Datos_Rai = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));


                //var o_ARCHIVO = new T_GEND_FILE_RPT_RAI_LN().prd_get_rpt_rai(Id_Datos_Rai);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpetaPrincipal = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPdfRai"];
                string rutaArchivo = Path.Combine(@"\\",server, carpetaPrincipal);

                
                
                if (!System.IO.Directory.Exists(rutaArchivo))
                {
                    System.IO.Directory.CreateDirectory(rutaArchivo);
                }

                string rutaCompleta = Path.Combine(rutaArchivo, $"{Id_Datos_Rai}.pdf");


                if (System.IO.File.Exists(rutaCompleta))
                {
                    // Descargar el archivo existente
                    byte[] archivoBytes = System.IO.File.ReadAllBytes(rutaCompleta);
                    return File(archivoBytes, "application/pdf", $"{Id_Datos_Rai}.pdf");
                }
                else
                {
                    // Generar un nuevo PDF
                    byte[] ArrayReporte = ReportArray(Index);

                    // Guardar el archivo generado en el servidor
                    System.IO.File.WriteAllBytes(rutaCompleta, ArrayReporte);

                    // Descargar el archivo recién generado
                    return File(ArrayReporte, "application/pdf", $"{Id_Datos_Rai}.pdf");
                }




            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        private byte[] ReportArray(string Index)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "RAI/rptSucesoRai.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Reporte_Rai = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);

                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_DATOS_RAI", Str_Value = Id_Reporte_Rai });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        public ActionResult _DownloadFileMain(string Index)
        {
            string fileName = "";
            string contentType = "";

            var o_Archivo = new T_GEND_FILE_NOTIFICA_RAI_LN().prd_get_archivo_rai(Index);

            if (o_Archivo == null)
            {
                var o_Pdf_PA = new T_GEND_FILE_PLAN_ACCION_RAI_LN().prd_pdf_plan_accion_rai(DataUtil.ObjectToIntTryParse(Index));

                byte[] ArrayReport = ReportArrayPlanAccion(Index);

                fileName = o_Pdf_PA.DESCRIPCION + ".pdf";

                contentType = MimeMapping.GetMimeMapping(o_Pdf_PA.ARCHIVO);

                return File(ArrayReport, contentType, fileName);
            }

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

            string Ruta_Documento = @"\\" + server + @"\" + archivo;

            Ruta_Documento = Ruta_Documento + @"\" + o_Archivo.ARCHIVO;
            contentType = MimeMapping.GetMimeMapping(o_Archivo.ARCHIVO);

            Response.AddHeader("Content-Disposition", "inline; filename=" + o_Archivo.DESCRIPCION);

            return File(Ruta_Documento, contentType);
        }

        [AjaxOnly]
        public JsonResult ConsultarMensaje(string Id_Notificacion)
        {

            string message = "";
            bool valido = true;
            int flg_envio = 0;

            try
            {
                if (!DataUtil.NullString(Id_Notificacion).Trim().Equals(string.Empty))
                {
                    flg_envio = new T_GEND_ENVIOS_RAI_LN().prd_get_envio_rai(Id_Notificacion);
                }


            }
            catch (Exception ex)
            {
                valido = false;
                message = ex.Message;
            }

            return Json(new
            {
                flg_envio = flg_envio,
                valido = valido,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [AjaxOnly]
        public JsonResult ConsultarRecepcion(string Id_Notificacion)
        {

            string message = "";
            bool valido = true;


            try
            {
                if (!DataUtil.NullString(Id_Notificacion).Trim().Equals(string.Empty))
                {
                    valido = new T_GEND_ENVIOS_RAI_LN().prd_recepcion_plan_rai(Id_Notificacion);

                }


            }
            catch (Exception ex)
            {
                valido = false;
                message = ex.Message;
            }

            return Json(new
            {
                valido = valido,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult SavePlanAccionUser(T_GENM_PLAN_ACCION_RAI cabecera, List<T_GEND_PLAN_ACCION_RAI> detalle, Dictionary<string, List<HttpPostedFileBase>> archivos, string nombresArchivosGlobal)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultFile = new Dictionary<string, object>();

            string message = "";
            string nombre_archivo = "";
            string ruta = "";
            string Id_Plan_Accion = "";
            string Codigo = "";
            byte[] ArrayReport = null;


            try
            {
                cabecera.FIRMA = Convert.FromBase64String(cabecera.CADENA_FIRMA);
                cabecera.FECHA_PLAN_ACCION = Convert.ToDateTime(cabecera.FECHA_PLAN_ACCION).Date;
                cabecera.FEC_REG = Variables.FechaHoy;
                cabecera.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                cabecera.FLG_ESTADO = true;
                cabecera.ID_PERSONA_JRUIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                cabecera.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

                var nombresArchivosLista = JsonConvert.DeserializeObject<List<dynamic>>(nombresArchivosGlobal);



                List<T_GEND_ARCHIVO_PLAN_ACCION_RAI> l_Archivo = new List<T_GEND_ARCHIVO_PLAN_ACCION_RAI>();
                foreach (var det in detalle)
                {

                    foreach (var par in archivos)
                    {
                        string identificador = par.Key;
                        List<HttpPostedFileBase> archivosLista = par.Value;

                        if (archivosLista != null && archivosLista.Count > 0)
                        {

                            if (det.IDENTIFICADOR == Convert.ToInt32(identificador))
                            {
                                foreach (var archivo in archivosLista)
                                {
                                    if (SaveArchivoFisico(archivo, out message, out nombre_archivo, out ruta))
                                    {
                                        T_GEND_ARCHIVO_PLAN_ACCION_RAI o_Archivo = new T_GEND_ARCHIVO_PLAN_ACCION_RAI();
                                        o_Archivo.ID_ARCHIVO_PLAN_ACCION_RAI = 0;
                                        o_Archivo.DESCRIPCION = archivo.FileName;
                                        o_Archivo.IDENTIFICADOR = det.IDENTIFICADOR;
                                        o_Archivo.ARCHIVO = message;
                                        l_Archivo.Add(o_Archivo);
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
                        }

                    }
                }

                foreach (var item in nombresArchivosLista)
                {
                    string archivo = item.archivo;
                    string identificador = item.identificador;
                    string idx = item.idx;

                    T_GEND_ARCHIVO_PLAN_ACCION_RAI o_Archivo = new T_GEND_ARCHIVO_PLAN_ACCION_RAI();
                    o_Archivo.ID_ARCHIVO_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(idx);
                    o_Archivo.DESCRIPCION = archivo;
                    o_Archivo.IDENTIFICADOR = DataUtil.ObjectToIntTryParse(identificador);
                    o_Archivo.ARCHIVO = "";
                    l_Archivo.Add(o_Archivo);
                }

                var xEleDetalle = new XElement("ROW",
                            from emp in detalle
                            select new XElement("T_GEND_PLAN_ACCION_RAI",
                                           new XElement("ID_DET_PLAN_ACCION_RAI", emp.ID_DET_PLAN_ACCION_RAI),
                                           new XElement("IDENTIFICADOR", emp.IDENTIFICADOR),
                                           new XElement("MEDIDAS", DataUtil.ObjectToStringTryParse(emp.MEDIDAS)),
                                           new XElement("CAUSAS", DataUtil.ObjectToStringTryParse(emp.CAUSAS)),
                                           new XElement("FECHA_INICIO", Convert.ToDateTime(emp.FECHA_INICIO).ToString("dd/MM/yyyy")),
                                           new XElement("FECHA_TERMINO", Convert.ToDateTime(emp.FECHA_TERMINO).ToString("dd/MM/yyyy")),
                                           new XElement("RESPONSABLE", DataUtil.ObjectToStringTryParse(emp.RESPONSABLE))
                                       ));

                var xEleArchivo = new XElement("ROW",
                            from emp in l_Archivo
                            select new XElement("T_GEND_ARCHIVO_PLAN_ACCION_RAI",
                                           new XElement("ID_ARCHIVO_PLAN_ACCION_RAI", emp.ID_ARCHIVO_PLAN_ACCION_RAI),
                                           new XElement("IDENTIFICADOR", emp.IDENTIFICADOR),
                                           new XElement("DESCRIPCION", emp.DESCRIPCION),
                                           new XElement("ARCHIVO", emp.ARCHIVO)
                                       ));

                if (DataUtil.NullString(cabecera.XID_PLAN_ACCION_RAI).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PLAN_ACCION_RAI_LN().prd_insertar_plan_accion_rai(cabecera, xEleDetalle, xEleArchivo);

                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    Id_Plan_Accion = DataUtil.ObjectToStringTryParse(result["Id_Plan_Accion"].ToString());
                    Codigo = DataUtil.ObjectToStringTryParse(result["Codigo"].ToString());

                    ArrayReport = ReportArrayPlanAccion(Id_Plan_Accion);

                    if (SaveArchivoPA(ArrayReport, out message, out nombre_archivo, out ruta))
                    {
                        T_GEND_FILE_PLAN_ACCION_RAI o_File = new T_GEND_FILE_PLAN_ACCION_RAI();
                        o_File.DESCRIPCION = "Plan Acción - Revisión N° " + Codigo;
                        o_File.ARCHIVO = nombre_archivo;
                        o_File.ID_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(Id_Plan_Accion);
                        o_File.FEC_REG = Variables.FechaHoy;
                        o_File.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        resultFile = new T_GEND_FILE_PLAN_ACCION_RAI_LN().prd_insertar_file_plan_rai(o_File);

                        if (!Convert.ToBoolean(resultFile["flag"]))
                        {
                            lista.Add("*", resultFile["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }


                    }
                    else
                    {
                        lista.Add("*", message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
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
                errores = "Enviado exitosamente.",
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);




        }

        private byte[] ReportArrayPlanAccion(string Index)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanAccionSSP/rptPlanAccionRai.rdl";
                beReporte.RUTA_REPORTE = "";
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_ACCION_RAI", Str_Value = Index });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al generar el Plan de Acción" + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarPlanAccion(string Index = "", int NumPag = 0, int CantRegxPag = 10)
        {

            var lPlanAccion = new T_GENM_PLAN_ACCION_RAI_LN().prd_pag_plan_accion_rai(Index, NumPag, CantRegxPag);

            var total = lPlanAccion.Count == 0 ? 0 : lPlanAccion[0].TotalVirtual;

            return Json(new { Rpta = true, l_Data = lPlanAccion, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult _DownloadPdfPA(int Index)
        {

            var o_Archivo = new T_GEND_FILE_PLAN_ACCION_RAI_LN().prd_get_pdf_plan_accion_rai(Index);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccionRai"];

            string Ruta_Documento = @"\\" + server + @"\" + archivo;

            Ruta_Documento = Ruta_Documento + @"\" + o_Archivo.ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Archivo.ARCHIVO);

            Response.AddHeader("Content-Disposition", "inline; filename=" + o_Archivo.DESCRIPCION);

            return File(Ruta_Documento, contentType);
        }

        public bool SaveArchivoPA(byte[] REPORTE, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpetaPrincipal = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccionRai"];
                string carpetaSecundaria = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

                string rutaPrincipal = Path.Combine(@"\\", server, carpetaPrincipal);
                string rutaSecundaria = Path.Combine(@"\\", server, carpetaSecundaria);

                if (!System.IO.Directory.Exists(rutaPrincipal))
                {
                    System.IO.Directory.CreateDirectory(rutaPrincipal);
                }

                if (!System.IO.Directory.Exists(rutaSecundaria))
                {
                    System.IO.Directory.CreateDirectory(rutaSecundaria);
                }

                if (REPORTE != null)
                {
                    nombre_archivo = GuardarReportePdf(REPORTE, new List<string> { rutaPrincipal, rutaSecundaria });
                }
                else
                {
                    message = "No se proporcionó ni Archivo";
                    ruta = "";
                    nombre_archivo = "";
                    return false;
                }

                message = nombre_archivo;
                ruta = Path.Combine(rutaPrincipal, nombre_archivo);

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


        private string GuardarReportePdf(byte[] REPORTE, List<string> rutas)
        {
            string baseNombre = Guid.NewGuid().ToString();
            string nombreArchivo = baseNombre + ".pdf";
            bool existe;

            do
            {
                existe = rutas.Any(ruta => System.IO.File.Exists(Path.Combine(ruta, nombreArchivo)));

                if (existe)
                {
                    baseNombre = Guid.NewGuid().ToString();
                    nombreArchivo = baseNombre + ".pdf";
                }
            } while (existe);

            // Guardar el archivo en todas las rutas
            foreach (string ruta in rutas)
            {
                string rutaCompleta = Path.Combine(ruta, nombreArchivo);
                System.IO.File.WriteAllBytes(rutaCompleta, REPORTE);
            }

            return nombreArchivo;
        }

        [HttpGet]
        public JsonResult GetPlanAccionRai(string XID_NOTIFICACION_RAI)
        {
            T_GENM_PLAN_ACCION_RAI o_Data = new T_GENM_PLAN_ACCION_RAI();
            try
            {
                o_Data = new T_GENM_PLAN_ACCION_RAI_LN().prd_get_plan_accion_rai(XID_NOTIFICACION_RAI);
            }
            catch (Exception)
            {
                o_Data = null;
            }
            return Json(new
            {
                dato = o_Data
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class BandejaCIAAController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            T_GENM_SUCESO_AEREO o_Suceso = new T_GENM_SUCESO_AEREO();
            o_Suceso.DESC_RAZON_SOCIAL = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL).Equals(string.Empty) ? "" : VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            
            return View(o_Suceso);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchSucesoAereo(string CODIGO_CIAA = "", string MATRICULA = "", string PROPIETARIO_AERONAVE = "", string FABRICANTE = "", string MODELO = "", string FECHA_LOCAL = "", string UBICACION = "", string XID_CLASIFICACION_SUCESO = "", string FATALIDADES = "", string XID_ESTADO_SUCESO = "", string XID_FASE_VUELO_SUCESO = "", string XID_TIPO_OPERACION_SUCESO = "", int NumPag = 0, int CantRegxPag = 10)
        {
            int Id_PJ = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            var lGenmSucesoAereo = new T_GENM_BANDEJA_CIAA_LN().prd_pag_suceso_aereo(
                Id_PJ,
                CODIGO_CIAA,                
                NumPag,
                CantRegxPag);

            var total = lGenmSucesoAereo.Count == 0 ? 0 : lGenmSucesoAereo[0].TotalVirtual;

            return Json(new { Rpta = true, SucesoAereos = lGenmSucesoAereo, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Registrar(string Index)
        {
            T_GENM_SUCESO_AEREO o_Suceso = new T_GENM_SUCESO_AEREO();
            o_Suceso = new T_GENM_BANDEJA_CIAA_LN().prd_get_suceso_aereo(Index);

            return View(o_Suceso);

        }
        public ActionResult RegistrarUser(string Index)
        {
            T_GENM_SUCESO_AEREO o_Suceso = new T_GENM_SUCESO_AEREO();
            
            bool flg = new T_GENM_OBSERVACION_CIAA_LN().prd_recepcion_obs_ciaa(Index);

            o_Suceso = new T_GENM_BANDEJA_CIAA_LN().prd_get_suceso_aereo(Index);
            

            return View(o_Suceso);

        }

        public ActionResult Archivo(string Index)
        {
            T_GENM_OBSERVACION_CIAA o_Observacion = new T_GENM_OBSERVACION_CIAA();
            o_Observacion.l_T_MAE_SITUACION_CIAA = new T_MAE_SITUACION_CIAA_LN().prd_select_situacion_ciaa().Where(p => p.ID_SITUACION_CIAA == 1 || p.ID_SITUACION_CIAA == 4).ToList();
            o_Observacion.l_T_GENM_PERSONA_JURIDICA = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_persona_juridica();
            o_Observacion.FLG_PASO = new T_GENM_OBSERVACION_CIAA_LN().prd_get_paso(Index);

            if (!o_Observacion.FLG_PASO)
            {
                var suceso = new T_GENM_BANDEJA_CIAA_LN().prd_get_suceso_aereo(Index);
                o_Observacion.XID_PERSONA_JURIDICA = o_Observacion.l_T_GENM_PERSONA_JURIDICA.Where(p => p.RAZON_SOCIAL == suceso.PROPIETARIO_AERONAVE).FirstOrDefault().XPERSONAJURIDICA;
            }


            return PartialView("Archivo", o_Observacion);

        }
        
        [HttpPost]
        public ActionResult SaveArchivo(T_GENM_OBSERVACION_CIAA o_T_Genm_Archivo)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string mensaje = "";
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCiaa"];
            
            try
            {
                bool flg_email = DataUtil.IsValidEmail(o_T_Genm_Archivo.CORREO);

                if (!o_T_Genm_Archivo.FLG_PASO)
                {
                    if (!flg_email)
                    {
                        lista.Add("*", "El email no tiene el formato correcto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                

                List<T_GEND_ARCHIVO_OBS_CIAA> l_Archivo = new List<T_GEND_ARCHIVO_OBS_CIAA>();

                string message = "";
                string nombre = "";
                string ruta = "";

                byte[] ArrayReport = null;

                if (o_T_Genm_Archivo.FLG_ARCHIVO)
                {
                    ArrayReport = ReportArray(o_T_Genm_Archivo.XID_SUCESO_AEREO);

                    if (SaveArchivoFisico(null, carpeta, ArrayReport, out message, out nombre, out ruta))
                    {
                        T_GEND_ARCHIVO_OBS_CIAA o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA();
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

                    
                if (o_T_Genm_Archivo.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Archivo.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
                        {
                            T_GEND_ARCHIVO_OBS_CIAA o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA();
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
                        select new XElement("T_GEND_ARCHIVO_OBS_CIAA",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Archivo.FEC_ACT = DateTime.Now;
                o_T_Genm_Archivo.FEC_REG = DateTime.Now;
                o_T_Genm_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Archivo.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;
                o_T_Genm_Archivo.ID_PERSONA_JURIDICA = DataUtil.NullString(o_T_Genm_Archivo.XID_PERSONA_JURIDICA).Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Archivo.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));

                result = new T_GENM_OBSERVACION_CIAA_LN().prd_inserta_obs_ciaa(o_T_Genm_Archivo, xEleArchivo);

                mensaje = DataUtil.ObjectToIntTryParse(o_T_Genm_Archivo.ID_SITUACION_CIAA) == (int)EnumSituacionCiaa.Id_Finalizado ? "Proceso Finalizado" : "Enviado exitosamente.";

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
                    string CorreoCia = ConfigurationManager.AppSettings["CorreoCIAA"].ToString();
                    string CorreoPSA = new T_GENM_OBSERVACION_CIAA_LN().prd_get_email(o_T_Genm_Archivo.XID_SUCESO_AEREO);
                    string UrlSoftware = "https://siidgac.mtc.gob.pe"; 
                    CCorreo mail = new CCorreo();
                    StringBuilder MailBody = new StringBuilder();
                    
                    MailBody.Append("Buen Día Estimad@<br/><br/>");
                    MailBody.Append(o_T_Genm_Archivo.DESCRIPCION + "<br/><br/>");
                    MailBody.Append("El código del suceso es: <b>" + DataUtil.ObjectToStringTryParse(o_T_Genm_Archivo.CODIGO_CIAA) + "</b>.<br/><br/>");
                    MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                    MailBody.Append("Saludos.");

                    mail.EnviarArchivoAdjuntoCiaa(CorreoPSA, CorreoCia, "Información del Accidente Ocurrido", MailBody, "Formato de Formalizacion", "","", ArrayReport, o_T_Genm_Archivo.file_solicitud);
                        
                }
                return Json(new
                {
                    rpta = true,
                    errores = mensaje,
                    flg_situacion = DataUtil.ObjectToIntTryParse(o_T_Genm_Archivo.ID_SITUACION_CIAA),
                    flg_enviado = DataUtil.ObjectToIntTryParse(result["flg_enviado"].ToString())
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
                
        [HttpPost]
        public JsonResult ListarObservacion(string Index)
        {
            List<T_GENM_OBSERVACION_CIAA> l_Observacion = new List<T_GENM_OBSERVACION_CIAA>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Observacion = new T_GENM_OBSERVACION_CIAA_LN().prd_select_obs_ciaa(Index);

            }

            return Json(new { l_Observacion = l_Observacion });
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string carpeta, byte[] REPORTE, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {

                string nameFile = "";
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];   
                string Ruta_Documento = @"\\" + server + @"\" + carpeta;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }
                

                if (Archivo != null)
                {
                    nombre_archivo = GuardarArchivo(Archivo, Ruta_Documento);
                    nameFile = Path.GetFileName(Archivo.FileName);
                }
                else if (REPORTE != null)
                {
                    nombre_archivo = GuardarReportePdf(REPORTE, Ruta_Documento);
                    nameFile = "Formato de Formalizacion.pdf";
                }
                else
                {
                    message = "No se proporcionó ni Archivo";
                    ruta = "";
                    nameFile = "";
                    nombre_archivo = "";
                    return false;
                }

                message = nombre_archivo;
                ruta = Path.Combine(Ruta_Documento, nombre_archivo);
                nombre_archivo = nameFile;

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

        public ActionResult Respuesta(string Index)
        {
            T_GENM_OBSERVACION_CIAA o_Respuesta = new T_GENM_OBSERVACION_CIAA();
            o_Respuesta.XID_OBSERVACION_CIAA = Index;
            
            return PartialView("Respuesta", o_Respuesta);

        }
                
        [HttpPost]        
        public ActionResult SaveRespuesta(T_GENM_OBSERVACION_CIAA o_T_Genm_Archivo)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCiaa"];

            try
            {
                List<T_GEND_ARCHIVO_OBS_CIAA> l_Archivo = new List<T_GEND_ARCHIVO_OBS_CIAA>();

                string message = "";
                string nombre = "";
                string ruta = "";

                byte[] ArrayReport = null;

                
                if (o_T_Genm_Archivo.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Archivo.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
                        {
                            T_GEND_ARCHIVO_OBS_CIAA o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA();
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
                        select new XElement("T_GEND_ARCHIVO_OBS_CIAA",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Archivo.FEC_ACT = DateTime.Now;
                o_T_Genm_Archivo.FEC_REG = DateTime.Now;
                o_T_Genm_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Archivo.LOGIN_F = VariablesWeb.oT_Genm_Usuario.LOGIN;

                result = new T_GENM_OBSERVACION_CIAA_LN().prd_update_obs_ciaa(o_T_Genm_Archivo, xEleArchivo);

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
                    string CorreoCia = ConfigurationManager.AppSettings["CorreoCIAA"].ToString();
                    string CorreoPSA = new T_GENM_OBSERVACION_CIAA_LN().prd_get_email(o_T_Genm_Archivo.XID_SUCESO_AEREO);
                    CCorreo mail = new CCorreo();
                    StringBuilder MailBody = new StringBuilder();                    
                    MailBody.Append("Buen Día Estimad@<br/><br/>");
                    MailBody.Append(o_T_Genm_Archivo.RESPUESTA + "<br/><br/>");
                    MailBody.Append("El código del suceso es: <b>" + DataUtil.ObjectToStringTryParse(o_T_Genm_Archivo.CODIGO_CIAA) + "</b>.<br/><br/>");                    
                    MailBody.Append("Saludos.");
                    mail.EnviarArchivoAdjuntoCiaa(CorreoCia, CorreoPSA, "Respuesta del Accidente Ocurrido", MailBody, "Formato de Formalizacion", "", "", ArrayReport, o_T_Genm_Archivo.file_solicitud);

                }
                return Json(new
                {
                    rpta = true,
                    errores = "Enviado exitosamente."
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarRespuesta(string Index)
        {
            List<T_GEND_RESPUESTA_CIAA> l_Respuesta = new List<T_GEND_RESPUESTA_CIAA>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Respuesta = new T_GEND_RESPUESTA_CIAA_LN().prd_select_res_ciaa(Index);

            }

            return Json(new { l_Respuesta = l_Respuesta });
        }

        private string GuardarArchivo(HttpPostedFileBase Archivo, string ruta)
        {
            string nombreArchivo = Path.GetFileName(Archivo.FileName);
            string extension = Path.GetExtension(nombreArchivo).ToLower(); 
            string nameArchivo = Guid.NewGuid() + extension;

            Archivo.SaveAs(Path.Combine(ruta, nameArchivo));
            return nameArchivo;
        }

        private string GuardarReportePdf(byte[] REPORTE, string ruta)
        {
            string nombreArchivo = Guid.NewGuid() + ".pdf"; // Nombre por defecto si no se proporciona un nombre
            System.IO.File.WriteAllBytes(Path.Combine(ruta, nombreArchivo), REPORTE);
            return nombreArchivo;
        }

        private byte[] ReportArray(string XID_SUCESO_AEREO)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "CIAA/RptRegistroSucesoAereo.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Suceso_Aereo = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = Id_Suceso_Aereo });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al subir el Formato de Formalizacion." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystem]
        public ActionResult _DownloadFile(string Index)
        {
            T_GEND_ARCHIVO_OBS_CIAA o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA();
            o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA_LN().prd_get_archivo(Index);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCiaa"];
            
            string Ruta_Documento = @"\\" + server + @"\" + archivo;

            Ruta_Documento = Ruta_Documento + @"\" + o_Archivo.ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Archivo.ARCHIVO);
            
            Response.AddHeader("Content-Disposition", "inline; filename=" + o_Archivo.DESCRIPCION);

            return File(Ruta_Documento, contentType);
        }

        [AjaxOnly]
        public JsonResult ListarCorreo(string Index)
        {
            List<T_GENM_USUARIO> l_Usuario = new List<T_GENM_USUARIO>();
            
            string message = "";
            bool valid = true;
            int Id_Perfil = (int)EnumPerfil.Bandeja_Ciaa;

            try
            {
                if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                {
                    l_Usuario = new T_GENM_USUARIO_LN().prd_get_correo(Index, Id_Perfil);
                }
                
                
            }
            catch (Exception )
            {
                l_Usuario = null;
                valid = false;
            }

            return Json(new
            {
                dato = l_Usuario,
                valid = valid,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [AjaxOnly]
        public JsonResult ConsultarMensaje(string Id_Suceso_Aereo)
        {
            
            string message = "";
            bool valido = true;
            int paso = 0;

            try
            {
                if (!DataUtil.NullString(Id_Suceso_Aereo).Trim().Equals(string.Empty))
                {
                    paso = new T_GENM_OBSERVACION_CIAA_LN().prd_get_envio(Id_Suceso_Aereo);
                }
                    

            }
            catch (Exception ex)
            {                
                valido = false;
                message = ex.Message;
            }

            return Json(new
            {
                paso = paso,
                valido = valido,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [AjaxOnly]
        public JsonResult ConsultarRecepcion(string Id_Suceso_Aereo)
        {

            string message = "";
            bool valido = true;
            

            try
            {
                if (!DataUtil.NullString(Id_Suceso_Aereo).Trim().Equals(string.Empty))
                {
                    valido = new T_GENM_OBSERVACION_CIAA_LN().prd_recepcion_obs_ciaa(Id_Suceso_Aereo);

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

    }
}

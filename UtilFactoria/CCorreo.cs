using Entidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace UtilFactoria
{
    public class CCorreo
    {
        public bool EnviarCorreo(string CorreoDestino, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato)
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), "alerta_itinerario@mtc.gob.pe");

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                foreach (var address in ConfigurationManager.AppSettings["CorreoDestino"].ToString().Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool EnviarCorreoDS(string CorreoDestino, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato)
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); 

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public string CorreoSerializado(List<T_GENM_USUARIO> l_T_Genm_Usuario)
        {
            StringBuilder strCorreo = new StringBuilder();
            foreach (T_GENM_USUARIO o_T_Genm_Usuario in l_T_Genm_Usuario)
            {
                strCorreo.Append(o_T_Genm_Usuario.LOGIN.ToLower() + ConfigurationManager.AppSettings["DomainMail"].ToString() + ";");
            }

            return strCorreo.ToString().TrimEnd(';');
        }

        public string ContactoSerializado(List<T_GENM_CONTACTO> l_T_Genm_Contacto)
        {
            StringBuilder strCorreo = new StringBuilder();
            foreach (T_GENM_CONTACTO o_T_Genm_Contacto in l_T_Genm_Contacto)
            {
                strCorreo.Append(o_T_Genm_Contacto.CORREO + ";");
            }

            return strCorreo.ToString().TrimEnd(';');



        }

        public bool EnviarCorreo_Recover(string CorreoDestino, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato)
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), "alerta_itinerario@mtc.gob.pe");

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;
                mensaje.To.Add(CorreoDestino);

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool EnviarCorreoCopiaDS(string CorreoDestino, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, List<T_GENM_PERSONA_NATURAL> T_Genm_Persona_Natural,int tipo )
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (tipo == 0)
                {
                    mensaje.To.Add(CorreoDestino);
                }
                else
                {
                    foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        mensaje.To.Add(address);
                    }

                    foreach (var addresscopia in T_Genm_Persona_Natural)
                    {
                        mensaje.CC.Add(addresscopia.CORREO);
                    }
                }

                

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim());

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                return true;
            }
            catch
            {
                return false;
            }
        }
                
        public Dictionary<string, object> EnviarArchivoAdjunto(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {

                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), CorreoDestino);

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment);
                }
                
                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public Dictionary<string, object> EnviarArchivoAdjuntoMultiplesDestinatarios(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }

                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment);
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        //Send Mail Autorizaciones PV
        public Dictionary<string, object> EnviarArchivoAdjunto_Aut(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array, bool flg_AMHS, T_GEND_FILE_EMISION_PV o_GEND_FILE_AMHS, bool flg_ConstanciaPV, T_GEND_FILE_EMISION_PV o_GEND_FILE_CONSTANCIA_PV)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                var ArrayTO = CorreoDestino.Split(';');

                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ArrayTO[0].ToString());
                if (ArrayTO.Count()>1)
                { 
                    for (int i=1; i< ArrayTO.Count();i++)
	                {
                        mensaje.To.Add(ArrayTO[i]);
	                }
                }

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                //SOLICITUD DE PERIMSO DE VUELO
                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment_Solicitud = new Attachment(memStream, contentType);
                    reportAttachment_Solicitud.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment_Solicitud);
                }
                //CONSTANCIA TRANSMISION AMHS
                if (flg_AMHS)
                {
                    FileStream file_AMHS = new FileStream(o_GEND_FILE_AMHS.DESC_FILE, FileMode.Open, FileAccess.Read);
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment_AMHS = new Attachment(file_AMHS, contentType);
                    reportAttachment_AMHS.ContentDisposition.FileName = o_GEND_FILE_AMHS.NOMBRE;
                    mensaje.Attachments.Add(reportAttachment_AMHS);
                }
                //CONTANCIA DE PERMISO DE VUELO
                if (flg_ConstanciaPV)
                {
                    FileStream file_Constancia_PV = new FileStream(o_GEND_FILE_CONSTANCIA_PV.DESC_FILE, FileMode.Open, FileAccess.Read);
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment_Constancia_PV = new Attachment(file_Constancia_PV, contentType);
                    reportAttachment_Constancia_PV.ContentDisposition.FileName = o_GEND_FILE_CONSTANCIA_PV.NOMBRE;
                    mensaje.Attachments.Add(reportAttachment_Constancia_PV);
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }
                mensaje.CC.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());
                mensaje.CC.Add(ConfigurationManager.AppSettings["CorreoDestinoPVI"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public bool EnviarCorreoCopia(string CorreoDestino, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, List<T_GENM_USUARIO> Usuario_Copia)
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                
                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }

                foreach (var addresscopia in Usuario_Copia)
                {
                    mensaje.CC.Add(addresscopia.CORREO);
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim());

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public Dictionary<string, object> EnviarConArchivosAdjuntos(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array, List<string> l_Archivos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvalComplementaria"];

                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }

                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment);
                }
                

                if (l_Archivos != null)
                {
                    
                    //agregado de archivo
                    foreach (string archivo in l_Archivos)
                    {
                        string Ruta_Documento = @"\\" + server + @"\" + carpeta + @"\" + archivo;
                        //comprobamos si existe el archivo y lo agregamos a los adjuntos
                        if (System.IO.File.Exists(Ruta_Documento))
                        {
                            mensaje.Attachments.Add(new Attachment(Ruta_Documento));
                        }
                    }
                }


                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }
                //mensaje.CC.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public Dictionary<string, object> EnviarAdjunto(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string RutaDocumento, List<string> l_Archivos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                
                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.To.Add(address);
                }


                if (l_Archivos != null)
                {

                    //agregado de archivo
                    foreach (string archivo in l_Archivos)
                    {
                        string Ruta_Documento = RutaDocumento + archivo;
                        //comprobamos si existe el archivo y lo agregamos a los adjuntos
                        if (System.IO.File.Exists(Ruta_Documento))
                        {
                            mensaje.Attachments.Add(new Attachment(Ruta_Documento));
                        }
                    }
                }


                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }
                //mensaje.CC.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public Dictionary<string, object> EnviarArchivoAdjuntoRPAS(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array, byte[] ArrayOficio, byte[] ArrayTarjeta)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {

                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), CorreoDestino);

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment);
                }
                if (ArrayOficio != null)
                {
                    var memStream = new MemoryStream(ArrayOficio);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = "OficioRPAS.pdf";
                    mensaje.Attachments.Add(reportAttachment);
                }
                if (ArrayTarjeta!=null)
                {
                    var memStream = new MemoryStream(ArrayTarjeta);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = "TarjetaRPAS.pdf";
                    mensaje.Attachments.Add(reportAttachment);
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }
                mensaje.CC.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public string CorreoSerial(List<T_GEND_CORREO_PROCESO_DGAC> l_T_GEND_CORREO_PROCESO_DGAC)
        {
            StringBuilder strCorreo = new StringBuilder();
            foreach (T_GEND_CORREO_PROCESO_DGAC o_T_Correo in l_T_GEND_CORREO_PROCESO_DGAC)
            {
                strCorreo.Append(o_T_Correo.CORREO.ToLower() + ";");
            }

            return strCorreo.ToString().TrimEnd(';');
        }

        public Dictionary<string, object> EnviarArchivoAdjuntoCiaa(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array, HttpPostedFileBase[] archivosAdjuntos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {

                MailMessage mensaje = new MailMessage(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), CorreoDestino);

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {
                    var memStream = new MemoryStream(Array);
                    memStream.Position = 0;
                    var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                    var reportAttachment = new Attachment(memStream, contentType);
                    reportAttachment.ContentDisposition.FileName = NombreReporte;
                    mensaje.Attachments.Add(reportAttachment);
                }

                if (archivosAdjuntos != null && archivosAdjuntos.Length > 0)
                {
                    foreach (HttpPostedFileBase archivo in archivosAdjuntos)
                    {
                        if (archivo != null && archivo.ContentLength > 0)
                        {
                            
                            string nombre = archivo.FileName;
                                                        
                            mensaje.Attachments.Add(new Attachment(archivo.InputStream, nombre));
                        }
                    }
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public Dictionary<string, object> EnviarCorreoNO(List<string> CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                MailMessage mensaje = new MailMessage();
                mensaje.From = new MailAddress(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString());

                // Agregar destinatarios de la lista
                foreach (var address in CorreoDestino)
                {
                    mensaje.To.Add(address);
                }

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {
                    
                    using (var memStream = new MemoryStream(Array))
                    {
                        memStream.Position = 0;
                        var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                        var reportAttachment = new Attachment(memStream, contentType);
                        reportAttachment.ContentDisposition.FileName = NombreReporte;
                        mensaje.Attachments.Add(reportAttachment);
                    }
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address);
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

        public Dictionary<string, object> EnviarCorreoPAC(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                MailMessage mensaje = new MailMessage();
                mensaje.From = new MailAddress(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString());

                // Agregar destinatarios de la lista
                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string correo = address.Trim();

                    if (!correo.Contains("@"))
                    {
                        correo += ConfigurationManager.AppSettings["DomainMail"].ToString();
                    }

                    mensaje.To.Add(correo.ToLower());
                }

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {

                    using (var memStream = new MemoryStream(Array))
                    {
                        memStream.Position = 0;
                        var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                        var reportAttachment = new Attachment(memStream, contentType);
                        reportAttachment.ContentDisposition.FileName = NombreReporte;
                        mensaje.Attachments.Add(reportAttachment);
                    }
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mensaje.CC.Add(address.ToLower() + ConfigurationManager.AppSettings["DomainMail"].ToString());
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }
        public Dictionary<string, object> EnviarCorreoPortal(string CorreoDestino, string EmailCC, string AsuntoMensaje, StringBuilder AsuntoCorreo, string NombreReporte, string NombreArchivo, string Formato, byte[] Array)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                MailMessage mensaje = new MailMessage();
                mensaje.From = new MailAddress(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString());

                // Agregar destinatarios de la lista
                foreach (var address in CorreoDestino.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string correo = address.Trim();

                    if (!correo.Contains("@"))
                    {
                        correo += ConfigurationManager.AppSettings["DomainMail"].ToString();
                    }

                    mensaje.To.Add(correo.ToLower());
                }

                mensaje.Subject = AsuntoMensaje;
                mensaje.Body = AsuntoCorreo.ToString();
                mensaje.IsBodyHtml = true;

                if (Array != null)
                {

                    using (var memStream = new MemoryStream(Array))
                    {
                        memStream.Position = 0;
                        var contentType = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                        var reportAttachment = new Attachment(memStream, contentType);
                        reportAttachment.ContentDisposition.FileName = NombreReporte;
                        mensaje.Attachments.Add(reportAttachment);
                    }
                }

                foreach (var address in EmailCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string correo = address.Trim();

                    if (!correo.Contains("@"))
                    {
                        correo += ConfigurationManager.AppSettings["DomainMail"].ToString();
                    }

                    mensaje.CC.Add(correo.ToLower());
                }

                mensaje.Bcc.Add(ConfigurationManager.AppSettings["CorreoDestino"].ToString());

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["ServidorSMTP"].ToString();
                smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SmtpPuerto"].ToString().Trim()); // 2;

                smtp.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserCorreoEnvio"].ToString(), ConfigurationManager.AppSettings["UserCorreoPass"].ToString());
                smtp.Send(mensaje);

                result.Add("flag", true);
                result.Add("message", "Se envio el correo exitosamente");
                return result;
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message);
                return result;
            }
        }

    }
}

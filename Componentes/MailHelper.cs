using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using UtilFactoria;
using UtilFactoria.Log;

namespace Componentes
{
    public static class MailHelper
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(MailHelper));

        public static bool EnvioCorreo(string asunto, string destinatario, string cuerpo)
        {
            return EnvioCorreo(asunto, destinatario, cuerpo, Array.Empty<byte>(), "");
        }

        public static bool EnvioCorreo(string asunto, string destinatario, string cuerpo, byte[] adjunto, string contentType)
        {
            try
            {
                MailMessage mensaje = new MailMessage(ConfigHelper.GetSetting("UserCorreoEnvio"), destinatario, asunto, cuerpo);
                mensaje.IsBodyHtml = true;
                mensaje.Priority = MailPriority.Normal;

                if (adjunto != null && adjunto.Length > 0)
                {
                    var contentStream = new MemoryStream(adjunto);
                    mensaje.Attachments.Add(new Attachment(contentStream, new ContentType(contentType)));
                }

                SmtpClient correo = new SmtpClient();
                correo.Credentials = new NetworkCredential(ConfigHelper.GetSetting("UserCorreoEnvio"), ConfigHelper.GetSetting("UserCorreoPass"));
                correo.Host = ConfigHelper.GetSetting("ServidorSMTP");
                correo.Port = ConfigHelper.GetSetting<int>("SmtpPuerto");
                correo.EnableSsl = false;
                correo.Send(mensaje);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
                return false;
            }
        }

        //public static string EnvioCorreo(string asunto, string destinatario,
        //    string cuerpo, string rutaImagen = "", string CIDImagen = "")
        //{
        //    try
        //    {
        //        MailMessage Mail = new MailMessage(ConfigurationManager.AppSettings["mail.Correo"], destinatario, asunto, cuerpo);
        //        //Mail.IsBodyHtml = false;
        //        Mail.IsBodyHtml = true;
        //        Mail.Priority = MailPriority.Normal;
        //        SmtpClient correo = new SmtpClient();
        //        correo.Credentials = new System.Net.NetworkCredential(ConfigurationManager.AppSettings["mail.Usuario"], ConfigurationManager.AppSettings["mail.Clave"]);
        //        correo.Host = ConfigurationManager.AppSettings["mail.Host"];
        //        correo.EnableSsl = false;

        //        //if (rutaImagen != string.Empty && CIDImagen != string.Empty)
        //        //{
        //        //    AlternateView aview = AlternateView.CreateAlternateViewFromString(cuerpo, null, MediaTypeNames.Text.Html);
        //        //    string ruta = Environment.CurrentDirectory.ToString();
        //        //    LinkedResource lresource = new LinkedResource(rutaImagen);
        //        //    lresource.ContentId = CIDImagen;
        //        //    lresource.TransferEncoding = System.Net.Mime.TransferEncoding.Base64;
        //        //    aview.LinkedResources.Add(lresource);

        //        //    Mail.AlternateViews.Add(aview);
        //        //}


        //        correo.Send(Mail);
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //    return "";
        //}

    }
}

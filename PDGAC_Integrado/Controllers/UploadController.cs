using Entidades;
using Entidades.Helpers;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadController : Controller
    {
        //[UserSystem]
        public ActionResult Download(string Server, string Filename, string ContentType, string defaultFilename = "")
        {
            string Path = @"\\" + Server + @"\" + Filename;

            if (System.IO.File.Exists(Path))
            {
                return File(Path, ContentType);
            }
            else
            {
                if (String.IsNullOrEmpty(defaultFilename))
                {
                    return HttpNotFound();
                }
                else
                {
                    return File(@"\\" + Server + @"\" + defaultFilename, ContentType);
                }
            }
        }

        public ActionResult foto_percard(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFotosPersonalAeronautico"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult firma_lic(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFirmaLic"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult firma_percard(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFirmasPersonalAeronautico"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        [UserSystem]
        public ActionResult centromedico(string txt = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaCentroMedico"];

            string ContentType = "text/plain";

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=" + txt);

            return Download(Path, txt, ContentType);
        }

        public ActionResult foto_doc_card(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult panel_carrusel(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaImagenPanelCarrusel"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult firma_Jefatura(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFirmasResponsablesDGAC"];
            string ContentType = "image/jpeg";
            return Download(Path, img, ContentType);
        }

        public ActionResult foto_persona_natural(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFotoPN"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult GetFotoInstitucional(string login = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = null;
            try
            {
                o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                o_GENM_TRABAJADOR.LOGIN = DataUtil.NullStringUpper(login);
                DirectoryEntry DomainUser = ValidDirectory.UserEntry(o_GENM_TRABAJADOR.LOGIN);

                if (DomainUser != null)
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                }
                else
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                }
            }
            catch (Exception)
            {
                o_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
            }

            byte[] bytes_foto = Convert.FromBase64String(o_GENM_TRABAJADOR.ARCHIVO_FOTO);
            string ContentType = "image/jpeg";

            Response.Cache.SetCacheability(HttpCacheability.Public);
            Response.Cache.SetMaxAge(TimeSpan.FromDays(1));
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(1));
            Response.Cache.SetLastModified(DateTime.UtcNow);
            Response.Cache.SetValidUntilExpires(true);

            return File(bytes_foto, ContentType); 
        }

        public ActionResult foto_Aerodromo(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaAerodromoImage"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult File_Aerodromo(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaAerodromoRD"];

            string ContentType = "application/pdf";

            return Download(Path, FILE, ContentType);
        }

        public ActionResult foto_cert_avsec(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFotoInstructor"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        public ActionResult File_Certificado_Instructor(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFileInstructor"];

            string ContentType = "application/pdf";

            return Download(Path, FILE, ContentType);
        }

        public ActionResult foto_firma_exa_esp(string img = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];

            string ContentType = "image/jpeg";

            return Download(Path, img, ContentType);
        }

        [UserSystem]
        public ActionResult fdp(string txt = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFDP"];

            string ContentType = "text/plain";

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=" + txt);

            return Download(Path, txt, ContentType);
        }

        public ActionResult File_Imagen_Rpas(string FILENAME = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaTramiteRPAS"];

            string ContentType = "image/png";

            return Download(Path, FILENAME, ContentType);
        }

        public ActionResult File_Registro_Rpas(string FILENAME = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaTramiteRPAS"];

            string ContentType = "application/pdf";

            //Response.ContentType = "application/force-download";
            //Response.AddHeader("content-disposition", "attachment; filename=" + FILENAME);

            return Download(Path, FILENAME, ContentType);
        }
        public ActionResult File_Rpt_Rai(string FILE = "")
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];

            string Path = Server + @"\" + WebConfigurationManager.AppSettings["CarpetaPdfRai"];

            string ContentType = "application/pdf";

            return Download(Path, FILE, ContentType);
        }

    }
}

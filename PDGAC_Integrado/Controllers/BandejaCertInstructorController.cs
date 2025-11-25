using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandejaCertInstructorController : baseController
    {
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_CERTIFICADO_INSTRUCTOR o_Certificado = new T_GENM_CERTIFICADO_INSTRUCTOR();

            
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            
            return View(o_Certificado);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaCertificado(string In_Nombre = "", string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            List<T_GENM_CERTIFICADO_INSTRUCTOR> l_Lista_Certificado = new List<T_GENM_CERTIFICADO_INSTRUCTOR>();

            l_Lista_Certificado = new T_GENM_CERTIFICADO_INSTRUCTOR_LN().prd_pag_certificado(In_Nombre, str_fec_ini, str_fec_fin, page, pageSize);
            
            pageSize = l_Lista_Certificado.Count == 0 ? 0 : l_Lista_Certificado[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Certificado, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFileInstructor"];
            
            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + Index + ".pdf";

            string ContentType = "application/pdf";

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Index.ToString() + ".pdf");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }


    }
}

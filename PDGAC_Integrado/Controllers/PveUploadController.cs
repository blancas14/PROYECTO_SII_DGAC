using Entidades;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class PveUploadController : baseController
    {
        [HttpPost]
        [AjaxOnly]
        public ActionResult UploadSaveFile(V_SAVE_FILE o_Save_File)
        {
            var filename = String.Empty;

            try
            {
                if (o_Save_File.XURL_SAVE_FILE != null && o_Save_File.XURL_SAVE_FILE.ContentLength > 0)
                {
                    var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var dirName = ConfigurationManager.AppSettings["CarpetaRepoPve"];

                    var path = Path.Combine(@"\\" + serverName, dirName);

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    filename = Guid.NewGuid() + Path.GetExtension(o_Save_File.XURL_SAVE_FILE.FileName);

                    var fullPath = Path.Combine(path, filename);

                    o_Save_File.XURL_SAVE_FILE.SaveAs(fullPath);
                }

                return Json(new { Rpta = true, Message = filename }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception) 
            {
                return Json(new { Rpta = false, ErrorMessage = "Se ha producido un error al subir el archivo." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult DownloadSaveFile(string URL_SAVE_FILE = "")
        {
            if (String.IsNullOrEmpty(URL_SAVE_FILE))
            {
                return HttpNotFound(); 
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaRepoPve"];

            var path = Path.Combine(@"\\" + serverName, dirName, URL_SAVE_FILE);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            var contentType = GetMimeType(Path.GetExtension(URL_SAVE_FILE));

            return File(path, contentType, URL_SAVE_FILE);
        }

        [HttpGet]
        public ActionResult InsertImagen(V_SAVE_FILE v_Save_File)
        {
            return PartialView("_InsertImagen", v_Save_File);
        }
    }
}

using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    public class LogsController : Controller
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(LogsController));

        //
        // GET: /Logs/

        [UserSystem]
        public ActionResult Index()
        {
            _logger.Info("Probando el modulo de log de la DGAC");

            DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/files"));
            var pre_archivos = dir.GetFiles();
            List<string> archivos = new List<string>();
            foreach (FileInfo f in pre_archivos)
            {
                archivos.Add(f.Name.ToString());
            }

            return View(archivos);
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string row)
        {
            string path = Server.MapPath("~/files/" + row);

            byte[] readText = System.IO.File.ReadAllBytes(path);

            return File(readText, "text/plain", row);
        }
    }
}

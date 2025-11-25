using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria.Log;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class ConsultameController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(ConsultameController));

        public ActionResult Index()
        {
            ViewBag.SelObjectType = new T_GENM_CONSULTA_LN().prd_select_object_type();
            ViewBag.StrGlobalName = new T_GENM_CONSULTA_LN().prd_select_global_name();

            return View();
        }

        public ActionResult SearchObjetosUsuario(string OBJECT_TYPE = "TABLE", string OBJECT_NAME = "")
        {
            var lGenmUserObject = new T_GENM_CONSULTA_LN().prd_search_user_object(OBJECT_TYPE, OBJECT_NAME);

            return Json(new { Rpta = true, ObjetosUsuario = lGenmUserObject, TotalVirtual = lGenmUserObject.Count }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly(DataType = "html")]
        public ActionResult ResultadoTabla(string OBJECT_NAME = "", string OBJECT_TYPE = "")
        {
            DataTable oResultado = new T_GENM_CONSULTA_LN().prd_get_script_object(OBJECT_NAME, OBJECT_TYPE);

            ViewBag.ObjectName = OBJECT_NAME;
            ViewBag.ObjectType = OBJECT_TYPE;

            return PartialView("_ResultadoTabla", oResultado);
        }

        public ActionResult Editor()
        {
            return View();
        }

        [HttpPost]
        [AjaxOnly(DataType = "html")]
        public ActionResult ResultadoConsulta(string CONSULTA = "", string INDEX = "")
        {
            DataTable oResultado = new T_GENM_CONSULTA_LN().prd_get_resultado_consulta(CONSULTA, false);

            ViewBag.Index = INDEX;
            ViewBag.Consulta = CONSULTA;

            if (CONSULTA.Contains("INSERT ", StringComparison.OrdinalIgnoreCase) || CONSULTA.Contains("UPDATE ", StringComparison.OrdinalIgnoreCase) || CONSULTA.Contains("DELETE ", StringComparison.OrdinalIgnoreCase))
                _logger.Info(CONSULTA);

            return PartialView("_ResultadoConsulta", oResultado);
        }

        public ActionResult Dictionary()
        {
            ViewBag.SelUserObject = new T_GENM_CONSULTA_LN().prd_search_user_object("TABLE", "");

            return View();
        }

        [AjaxOnly(DataType = "html")]
        public ActionResult ResultadoDiccionario(string OBJECT_NAME = "")
        {
            DataTable oResultado = new T_GENM_CONSULTA_LN().prd_data_dictionary_object(OBJECT_NAME);

            ViewBag.ObjectName = OBJECT_NAME;

            return PartialView("_ResultadoDiccionario", oResultado);
        }

        [HttpGet]
        public ActionResult DescargarDiccionario(string OBJECT_NAME = "")
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Data Dictionary Dump");

                var items = OBJECT_NAME.Split(',');
                var rows = 1;

                foreach (var item in items)
                {
                    rows++;
                    DataTable oResultado = new T_GENM_CONSULTA_LN().prd_data_dictionary_object(item);
                    ws.Cell(rows, 1).Value = "TABLE: " + item;
                    ws.Range(rows, 1, rows, 7).Merge().AddToNamed("Titles");
                    rows++;
                    ws.Cell(rows, 1).InsertTable(oResultado.AsEnumerable());
                    rows += oResultado.Rows.Count;
                    rows++;
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    ws.Columns().AdjustToContents();

                    workbook.SaveAs(memoryStream);
                    memoryStream.Flush();

                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Data Dictionary Dump.xlsx");
                }
            }
        }

        [HttpPost]
        public ActionResult DescargarConsulta(string CONSULTAS = "")
        {
            using (var workbook = new XLWorkbook())
            {
                var queries = CONSULTAS.Split(';').Where(o => !string.IsNullOrEmpty(o)).ToArray();

                for (int i = 0; i < queries.Length; i++)
                {
                    DataTable dt = new T_GENM_CONSULTA_LN().prd_get_resultado_consulta(queries[i], true);

                    workbook.Worksheets
                        .Add(dt, "Data Grid " + (i + 1))
                        .Columns()
                        .AdjustToContents();
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    memoryStream.Flush();

                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Data Grid.xlsx");
                }
            }
        }

        [HttpGet]
        public ActionResult Upload()
        {
            return View();
        }

        public ActionResult SearchUserFile(string dirName = "")
        {
            var l_Genm_User_File = new List<T_GENM_USER_FILE>();
            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var diskName = ConfigurationManager.AppSettings["CarpetaDocumentos"].Split('\\')[0];

            var path = Path.Combine(@"\\" + serverName, diskName, dirName);

            var o_Genm_User_File = new T_GENM_USER_FILE();

            o_Genm_User_File.FILE_PATH = path;
            o_Genm_User_File.FILE_NAME = "..";
            o_Genm_User_File.FILE_TYPE = "Carpeta de archivos";
            o_Genm_User_File.IS_DIRECTORY = true;
            o_Genm_User_File.PARENT = Directory.GetParent(path)?.FullName;

            l_Genm_User_File.Add(o_Genm_User_File);

            try
            {
                foreach (var f in Directory.GetFiles(path))
                {
                    o_Genm_User_File = new T_GENM_USER_FILE();
                    o_Genm_User_File.FILE_PATH = f;
                    o_Genm_User_File.FILE_NAME = new FileInfo(f).Name;
                    o_Genm_User_File.FILE_TYPE = MimeMapping.GetMimeMapping(f);
                    o_Genm_User_File.LENGTH = new FileInfo(f).Length.ToString();
                    o_Genm_User_File.LAST_WRITE_TIME = new FileInfo(f).LastWriteTime.ToString("dd/MM/yyyy HH:mm");
                    l_Genm_User_File.Add(o_Genm_User_File);
                }

                foreach (var d in Directory.GetDirectories(path))
                {
                    o_Genm_User_File = new T_GENM_USER_FILE();
                    o_Genm_User_File.FILE_PATH = d;
                    o_Genm_User_File.FILE_NAME = new DirectoryInfo(d).Name;
                    o_Genm_User_File.FILE_TYPE = "Carpeta de archivos";
                    o_Genm_User_File.LENGTH = "";
                    o_Genm_User_File.LAST_WRITE_TIME = new DirectoryInfo(d).LastWriteTime.ToString("dd/MM/yyyy HH:mm");
                    o_Genm_User_File.IS_DIRECTORY = true;
                    o_Genm_User_File.PARENT = Directory.GetParent(path)?.FullName;
                    o_Genm_User_File.IS_UNAUTHORIZED = !HasWriteAccessToFolder(d);
                    l_Genm_User_File.Add(o_Genm_User_File);
                }
            }
            catch (Exception ex)
            {
                o_Genm_User_File = new T_GENM_USER_FILE();
                o_Genm_User_File.FILE_PATH = "";
                o_Genm_User_File.FILE_NAME = ex.Message;
                o_Genm_User_File.FILE_TYPE = "";
                o_Genm_User_File.PARENT = "";
                o_Genm_User_File.IS_UNAUTHORIZED = (ex is UnauthorizedAccessException);

                l_Genm_User_File.Add(o_Genm_User_File);
            }
            return Json(l_Genm_User_File, JsonRequestBehavior.AllowGet);
        }

        private bool HasWriteAccessToFolder(string path)
        {
            try
            {
                Directory.GetFiles(path);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [HttpPost]
        public ActionResult SaveUserFile(T_GENM_USER_FILE o_Genm_User_File)
        {
            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var uri = new Uri(o_Genm_User_File.FILE_PATH);

            try
            {
                if (uri.Host.StartsWith(serverName, StringComparison.OrdinalIgnoreCase))
                {
                    if (o_Genm_User_File.FILES != null && o_Genm_User_File.FILES.Length > 0)
                    {
                        foreach (var file in o_Genm_User_File.FILES)
                        {
                            if (file != null && file.ContentLength > 0)
                            {
                                var filename = Path.GetFileName(file.FileName);
                                var path = Path.Combine(o_Genm_User_File.FILE_PATH, filename);
                                file.SaveAs(path);
                            }
                        }
                    }
                    return Json(new { Rpta = true, Message = o_Genm_User_File.FILE_PATH }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { Rpta = false, Message = "La URL de destino no pertenece al servidor esperado." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Rpta = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult DownloadUserFile(string fileName = "")
        {
            if (!System.IO.File.Exists(fileName))
            {
                return HttpNotFound();
            }

            var fileDownloadName = Path.GetFileName(fileName);

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

            return File(fileName, "application/octet-stream", fileDownloadName);
        }

        [HttpGet]
        public ActionResult DownloadZip(string dirName = "")
        {
            if (!Directory.Exists(dirName) || !HasWriteAccessToFolder(dirName))
            {
                return HttpNotFound();
            }

            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (ZipArchive archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    string[] files = Directory.GetFiles(dirName, "*.*", SearchOption.AllDirectories);
                    foreach (string file in files)
                    {
                        string relativePath = file.Substring(dirName.Length + 1);
                        archive.CreateEntryFromFile(file, relativePath, CompressionLevel.Optimal);
                    }
                }

                var fileDownloadName = new DirectoryInfo(dirName).Name + ".zip";

                Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                return File(memoryStream.ToArray(), "application/zip", fileDownloadName);
            }
        }
    }
}

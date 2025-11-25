using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class RepositorioDGController : baseController
    {
        //
        string strHtml = string.Empty;
        StringBuilder strListaTotal = new StringBuilder();

        // GET: /RepositorioDG/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            //string str_fecha = "01/01/2019";

            //ViewBag.fecha1 = Convert.ToDateTime(str_fecha);
            //ViewBag.fecha2 = DateTime.Now;


            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View();
        }

        [UserSystemAttribute]
        public ActionResult IndexAdmin()
        {
            //string str_fecha = "01/01/2019";

            //ViewBag.fecha1 = Convert.ToDateTime(str_fecha);
            //ViewBag.fecha2 = DateTime.Now;
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View();
        }

        [UserSystemAttribute]
        public ActionResult CargarArchivo()
        {
            T_GENM_REPOSITORIO_DG o_Archivo_Extranet = new T_GENM_REPOSITORIO_DG();

            return PartialView("CargarArchivo", o_Archivo_Extranet);
        }

        [UserSystemAttribute]
        public ActionResult CargarArchivoAdmin()
        {
            T_GENM_REPOSITORIO_DG o_Archivo_Extranet = new T_GENM_REPOSITORIO_DG();

            return PartialView("CargarArchivoAdmin", o_Archivo_Extranet);
        }

        [UserSystemAttribute]
        public ActionResult ListaCarpetas(int ID_DIRECTORIO = 0)
        {
            List<T_MAE_CARPETA_DG> l_Genm_Archivo = new T_MAE_CARPETA_DG_LN().prd_sel_carpeta_x_colaborador(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL, ID_DIRECTORIO);

            return PartialView(l_Genm_Archivo);
        }

        [UserSystemAttribute]
        public ActionResult ListaCarpetasAdmin(int ID_DIRECTORIO = 0)
        {
            List<T_MAE_CARPETA_DG> l_Genm_Archivo = new T_MAE_CARPETA_DG_LN().prd_sel_carpeta_x_colaborador(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL, ID_DIRECTORIO);

            return PartialView(l_Genm_Archivo);
        }

        public bool ValidarArchivo(T_GENM_REPOSITORIO_DG o_T_Genm_Repositorio)
        {
            ModelState.Clear();

            int conta = 0;

            if (o_T_Genm_Repositorio.ID_CARPETA_DGAC == 0)
            {

                ModelState.AddModelError("ID_CARPETA_DGAC", "Debe seleccionar la carpeta de destino");

            }
            if (o_T_Genm_Repositorio.DocumentoAdjunto.Count() == 0)
            {

                ModelState.AddModelError("file_solicitud", "Debe adjuntar al menos un documento");

            }
            else
            {
                conta = o_T_Genm_Repositorio.DocumentoAdjunto.Count();

                if (conta > 3)
                {
                    ModelState.AddModelError("file_solicitud", "Debe adjuntar un máximo de 3 archivos");
                }
            }

            return ModelState.IsValid;

        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult FileArchivo(T_GENM_REPOSITORIO_DG o_T_Genm_Repositorio)
        {
            o_T_Genm_Repositorio.FEC_ACT = DateTime.Now;
            o_T_Genm_Repositorio.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            var valido = ValidarArchivo(o_T_Genm_Repositorio);

            if (valido)
            {
                try
                {
                    string message = "";
                    string nombre = "";
                    string ruta = "";
                    string nombre_archivo = "";

                    string nombre_carpeta = o_T_Genm_Repositorio.ID_CARPETA_DGAC.ToString();


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Repositorio.DocumentoAdjunto)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, nombre_carpeta, out message, out nombre, out ruta, out nombre_archivo))
                        {

                            o_T_Genm_Repositorio.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Repositorio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Repositorio.NOMBRE = nombre_archivo;
                            o_T_Genm_Repositorio.ID_PERSONA_NATURAL = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;
                            o_T_Genm_Repositorio.ARCHIVO = nombre;
                            o_T_Genm_Repositorio.RUTA = message;

                            result = new T_GENM_REPOSITORIO_DG_LN().prd_inserta_repositorio(o_T_Genm_Repositorio);

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(ruta);

                                lista.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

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


            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string nombre_carpeta, out string message, out string nombre, out string ruta, out string nombre_archivo)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRepositorioDG"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + nombre_carpeta;



                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string FileName = Path.GetFileName(Archivo.FileName);
                //string FileName =  FileNamex.Substring(0, FileNamex.Length - 4) + extension;

                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;

                string sub_ruta = nombre_carpeta
                                    + @"\" + NombreArchivopdf;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = sub_ruta;
                nombre = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre = "";
                ruta = "";
                nombre_archivo = "";
            }
            return false;
        }

        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystemAttribute]
        public JsonResult ListarArchivoDGAC(string In_Texto, string str_fec_ini, string str_fec_fin)
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;


            List<T_GENM_REPOSITORIO_DG> o_Genm_Archivo = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_carpetas(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);

            string htmlCarpetas = CrearListaCarpetasColaborador(o_Genm_Archivo, 0);

            return Json(new { resultado = htmlCarpetas });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarArchivoDGACULTI()
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;


            List<T_GENM_REPOSITORIO_DG> o_Genm_Archivo = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_colaborador(Id_Persona_Natural);

            string htmlCarpetas = CrearListaCarpetasTotales(o_Genm_Archivo, 0);

            //return PartialView(o_Genm_Archivo);
            return Json(new { resultado = htmlCarpetas });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarArchivoDGACAdmin2()
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;


            List<T_GENM_REPOSITORIO_DG> o_Genm_Archivo = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_dgac(Id_Persona_Natural, "", "", "");

            string htmlCarpetas = CrearListaCarpetasTotales(o_Genm_Archivo, 0);

            //return PartialView(o_Genm_Archivo);
            return Json(new { resultado = htmlCarpetas });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarArchivoDGACAdmin(string In_Texto, string str_fec_ini, string str_fec_fin)
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            List<T_GENM_REPOSITORIO_DG> o_Genm_Archivo = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_dgac(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);

            string htmlCarpetas = CrearListaCarpetasTotales(o_Genm_Archivo, 0);


            return Json(new { resultado = htmlCarpetas.ToString() });
        }

        public StringBuilder CrearListaCarpetasTotalesANT(List<T_GENM_REPOSITORIO_DG> oList, int idCarpeta)
        {

            List<T_GENM_REPOSITORIO_DG> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).ToList();

            if (oFil.Any())
            {

                foreach (T_GENM_REPOSITORIO_DG carpeta in oFil)
                {
                    strListaTotal.Append("<li>");


                    if (carpeta.FLG_DIRECTORIO == 0)
                    {
                        strListaTotal.Append("<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                            "<i class='fa fa-file-pdf-o'></i> " +
                            carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG +
                            "<i class='fa fa-download' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i> " +
                        "</a>");


                    }
                    else
                    {
                        strListaTotal.Append(carpeta.NOMBRE);
                    }

                    strListaTotal.Append("<ul>");
                    CrearListaCarpetasTotalesANT(oList, carpeta.ID_CARPETA_DGAC);
                    strListaTotal.Append("</ul>");
                    strListaTotal.Append("</li>");
                }

            }

            return strListaTotal;
        }

        public string CrearListaCarpetasTotales(List<T_GENM_REPOSITORIO_DG> oList, int idCarpeta)
        {

            List<T_GENM_REPOSITORIO_DG> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).ToList();

            if (oFil.Any())
            {
                strHtml += "<ul style='list-style-type: none;'>";

                foreach (T_GENM_REPOSITORIO_DG carpeta in oFil)
                {
                    strHtml += "<li>";

                    if (carpeta.FLG_DIRECTORIO == 0)
                    {

                        strHtml += "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                        "<i class='fa fa-file-pdf-o'></i>" +
                                        carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                        "<i class='fa fa-download' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" + "&nbsp" +
                                        "<i class='fa fa-close' onclick=eliminarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                    "</a>";

                    }
                    else
                    {
                        strHtml += "<i class='fa fa-fw fa-folder'></i>" + carpeta.NOMBRE;
                    }

                    strHtml += "</li>";

                    CrearListaCarpetasTotales(oList, carpeta.ID_CARPETA_DGAC);
                }

                strHtml += "</ul>";
            }

            return strHtml;
        }

        public string CrearListaCarpetasColaborador(List<T_GENM_REPOSITORIO_DG> oList, int idCarpeta)
        {

            List<T_GENM_REPOSITORIO_DG> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).ToList();

            if (oFil.Any())
            {
                strHtml += "<ul style='list-style-type: none;'>";

                foreach (T_GENM_REPOSITORIO_DG carpeta in oFil)
                {
                    strHtml += "<li>";

                    if (carpeta.FLG_DIRECTORIO == 0)
                    {
                        if (carpeta.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL)
                        {
                            strHtml += "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                            "<i class='fa fa-file-pdf-o'></i>" +
                                            carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                            "<i class='fa fa-download' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                        "</a>";
                        }

                    }
                    else
                    {
                        if (carpeta.ID_PERSONA_NATURAL == 0)
                        {
                            strHtml += "<i class='fa fa-fw fa-folder-o'></i>" + carpeta.NOMBRE;
                        }
                        else
                        {
                            strHtml += "<i class='fa fa-fw fa-folder'></i>" + carpeta.NOMBRE;
                        }

                    }

                    strHtml += "</li>";

                    CrearListaCarpetasColaborador(oList, carpeta.ID_CARPETA_DGAC);
                }

                strHtml += "</ul>";
            }

            return strHtml;
        }


        public ActionResult ObtenerArchivoFisico(string Index)
        {
            if (!string.IsNullOrWhiteSpace(Index))
            {
                T_GENM_REPOSITORIO_DG archivo = new T_GENM_REPOSITORIO_DG_LN().prd_obtener_archivo(Index);

                if (archivo != null)
                {
                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRepositorioDG"];
                    string carpetaarchivo = archivo.ID_CARPETA_ORIGEN.ToString();
                    string extension = Path.GetExtension(archivo.NOMBRE);

                    string Ruta_Documento = @"\\"
                                        + server
                                        + @"\"
                                        + carpeta
                                        + @"\"
                                        + carpetaarchivo
                                        + @"\"
                                        + archivo.ARCHIVO;

                    if (System.IO.File.Exists(Ruta_Documento))
                    {
                        var cd = new System.Net.Mime.ContentDisposition { FileName = archivo.NOMBRE, Inline = false };

                        Response.AppendHeader("Content-Disposition", cd.ToString());

                        return File(Ruta_Documento, GetMimeType(extension));
                    }

                }
            }

            return HttpNotFound();
        }

        [HttpPost]
        public JsonResult EliminarArchivo(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_REPOSITORIO_DG objArchivo = new T_GENM_REPOSITORIO_DG();

                objArchivo.XID_CARPETA_DGAC = Index;

                objArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objArchivo.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_REPOSITORIO_DG_LN().prd_eliminar_archivo(objArchivo);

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

        [UserSystemAttribute]
        public ActionResult IndexMain()
        {
            //string str_fecha = "01/01/2019";

            //ViewBag.fecha1 = Convert.ToDateTime(str_fecha);
            //ViewBag.fecha2 = DateTime.Now;
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View();
        }

        [UserSystemAttribute]
        public ActionResult IndexUser()
        {
            //string str_fecha = "01/01/2019";

            //ViewBag.fecha1 = Convert.ToDateTime(str_fecha);
            //ViewBag.fecha2 = DateTime.Now;
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarArchivos(string In_Texto, string str_fec_ini, string str_fec_fin)
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            List<T_GENM_REPOSITORIO_DG> listaOpcion = new List<T_GENM_REPOSITORIO_DG>();

            listaOpcion = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_dgac(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);
            
            List<T_GENM_REPOSITORIO_DG> menu = (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 /*orderby o.ORDEN*/ select o).ToList<T_GENM_REPOSITORIO_DG>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasTotales(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }

        public string CrearListaCarpetasTotales(List<T_GENM_REPOSITORIO_DG> menu, List<T_GENM_REPOSITORIO_DG> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_REPOSITORIO_DG carpeta in menu)
                {

                    sb.Append("{");
                    string pid = carpeta.ID_CARPETA_DGAC.ToString();
                    sb.Append(String.Format(@" ""id"": ""{0}"",", pid));
                    string nombre = carpeta.NOMBRE.ToString();
                    sb.Append(String.Format(@" ""name"": ""{0}"",", nombre));
                    string texto = "";
                    //string icono ="";
                    if (carpeta.FLG_DIRECTORIO == 1)
                    {
                        texto = "<strong>" + carpeta.NOMBRE.ToString() + "</strong>";
                        //icono = "glyphicon glyphicon-folder-open";

                    }
                    else
                    {
                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                        "<i class='fa fa-file-pdf-o'></i>" +
                                        carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                        "<i class='fa fa-download' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" + "&nbsp" +
                                        "<i class='fa fa-close' onclick=eliminarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                    "</a>";
                        //icono = "";
                    }

                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    //sb.Append(String.Format(@" ""emptyIcon"": ""{0}"",", icono));
                    //string url = dr["url"].ToString();
                    //sb.Append(String.Format(@" ""href"": ""{1}"",", url));
                    string parentId = carpeta.ID_CARPETA_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    //DataRow[] subMenu = table.Select(String.Format("ParentId = '{0}'", pid));
                    List<T_GENM_REPOSITORIO_DG> submenu = (from o in listaOpcion
                                                           where o.ID_CARPETA_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                           /*orderby Convert.ToInt32(o.ORDEN) ascending*/
                                                           select o).ToList<T_GENM_REPOSITORIO_DG>();

                    if (submenu.Count() > 0 && !pid.Equals(parentId))
                    {
                        var subMenuBuilder = new StringBuilder();
                        sb.Append(String.Format(@", ""nodes"": ["));
                        sb.Append(CrearListaCarpetasTotales(submenu, listaOpcion, subMenuBuilder));
                        sb.Append("]");
                    }



                    sb.Append("},");


                }

                sb.Remove(sb.Length - 1, 1);
            }

            return sb.ToString();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarArchivosUser(string In_Texto, string str_fec_ini, string str_fec_fin)
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            List<T_GENM_REPOSITORIO_DG> listaOpcion = new List<T_GENM_REPOSITORIO_DG>();

            listaOpcion = new T_GENM_REPOSITORIO_DG_LN().prd_listar_archivo_carpetas(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);            

            List<T_GENM_REPOSITORIO_DG> menu = (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 /*orderby o.ORDEN*/ select o).ToList<T_GENM_REPOSITORIO_DG>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasUser(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }

        public string CrearListaCarpetasUser(List<T_GENM_REPOSITORIO_DG> menu, List<T_GENM_REPOSITORIO_DG> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_REPOSITORIO_DG carpeta in menu)
                {

                    sb.Append("{");
                    string pid = carpeta.ID_CARPETA_DGAC.ToString();
                    sb.Append(String.Format(@" ""id"": ""{0}"",", pid));
                    string nombre = carpeta.NOMBRE.ToString();
                    sb.Append(String.Format(@" ""name"": ""{0}"",", nombre));
                    string texto = "";
                    //string icono ="";
                    if (carpeta.FLG_DIRECTORIO == 1)
                    {
                        texto = "<strong>" + carpeta.NOMBRE.ToString() + "</strong>";
                        //icono = "glyphicon glyphicon-folder-open";

                    }
                    else
                    {
                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                        "<i class='fa fa-file-pdf-o'></i>" +
                                        carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                        "<i class='fa fa-download' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                    "</a>";
                        //icono = "";
                    }

                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    //sb.Append(String.Format(@" ""emptyIcon"": ""{0}"",", icono));
                    //string url = dr["url"].ToString();
                    //sb.Append(String.Format(@" ""href"": ""{1}"",", url));
                    string parentId = carpeta.ID_CARPETA_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    //DataRow[] subMenu = table.Select(String.Format("ParentId = '{0}'", pid));
                    List<T_GENM_REPOSITORIO_DG> submenu = (from o in listaOpcion
                                                           where o.ID_CARPETA_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                           /*orderby Convert.ToInt32(o.ORDEN) ascending*/
                                                           select o).ToList<T_GENM_REPOSITORIO_DG>();

                    if (submenu.Count() > 0 && !pid.Equals(parentId))
                    {
                        var subMenuBuilder = new StringBuilder();
                        sb.Append(String.Format(@", ""nodes"": ["));
                        sb.Append(CrearListaCarpetasUser(submenu, listaOpcion, subMenuBuilder));
                        sb.Append("]");
                    }



                    sb.Append("},");


                }

                sb.Remove(sb.Length - 1, 1);
            }

            return sb.ToString();
        }

    }
}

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
    public class RepositorioCalidadController : baseController
    {
        //
        // GET: /RepositorioCalidad/

        [UserSystemAttribute]
        public ActionResult IndexMain()
        {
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

            List<T_GENM_REPOSITORIO> listaOpcion = new List<T_GENM_REPOSITORIO>();

            listaOpcion = new T_GENM_REPOSITORIO_CALIDAD_LN().prd_listar_archivo_dgac(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);

            List<T_GENM_REPOSITORIO> menu = (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 orderby o.ORDEN select o).ToList<T_GENM_REPOSITORIO>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasTotales(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }

        public string CrearListaCarpetasTotales(List<T_GENM_REPOSITORIO> menu, List<T_GENM_REPOSITORIO> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_REPOSITORIO carpeta in menu)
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

                        texto = "<strong>" + carpeta.NOMBRE.ToString() + "</strong> &nbsp;&nbsp;" +
                                "<a href='javascript:void(0)' onclick=registerArchivo('" + carpeta.ID_CARPETA_DGAC + "') > " +
                            //"<a href='javascript:void(0)'> " +
                            //"<i class='glyphicon glyphicon-pencil'></i>" +
                                "<i class='fa fa-pencil fa-lg text-success' ></i>" +
                                "</a> ";

                        //<a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='bottom' title='Registrar'><span class='glyphicon glyphicon-pencil'></span></a>
                        //icono = "glyphicon glyphicon-folder-open";

                    }
                    else
                    {

                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                       "<i class='fa fa-file-pdf-o fa-lg'></i>" +
                                       carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                       "<i class='fa fa-download fa-lg' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" + "&nbsp" +
                                       "<i class='fa fa-close fa-lg text-danger' onclick=eliminarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" +
                                   "</a>";
                    }

                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    //sb.Append(String.Format(@" ""icon"": ""{0}"",", icono));
                    //string url = dr["url"].ToString();
                    //sb.Append(String.Format(@" ""href"": ""{1}"",", url));
                    string parentId = carpeta.ID_CARPETA_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    //DataRow[] subMenu = table.Select(String.Format("ParentId = '{0}'", pid));
                    List<T_GENM_REPOSITORIO> submenu = (from o in listaOpcion
                                                        where o.ID_CARPETA_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                        orderby Convert.ToInt32(o.FLG_DIRECTORIO) ascending, o.ORDEN ascending
                                                        select o).ToList<T_GENM_REPOSITORIO>();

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

        public ActionResult ObtenerArchivoFisico(string Index)
        {
            if (!string.IsNullOrWhiteSpace(Index))
            {
                T_GENM_REPOSITORIO archivo = new T_GENM_REPOSITORIO_CALIDAD_LN().prd_obtener_archivo(Index);

                if (archivo != null)
                {
                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRepositorioCalidad"];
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
                T_GENM_REPOSITORIO objArchivo = new T_GENM_REPOSITORIO();

                objArchivo.XID_CARPETA_DGAC = Index;

                objArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objArchivo.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_REPOSITORIO_CALIDAD_LN().prd_eliminar_archivo(objArchivo);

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
        [HttpPost]
        public JsonResult ListarArchivosUser(string In_Texto, string str_fec_ini, string str_fec_fin)
        {

            int Id_Persona_Natural = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            List<T_GENM_REPOSITORIO> listaOpcion = new List<T_GENM_REPOSITORIO>();

            listaOpcion = new T_GENM_REPOSITORIO_CALIDAD_LN().prd_listar_archivo_carpetas(Id_Persona_Natural, In_Texto, str_fec_ini, str_fec_fin);

            List<T_GENM_REPOSITORIO> menu = (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 orderby o.ORDEN select o).ToList<T_GENM_REPOSITORIO>();

            var sb = new StringBuilder();
            sb.Append("[");
            string unorderedList = CrearListaCarpetasUser(menu, listaOpcion, sb);

            unorderedList = unorderedList + "]";
            //return PartialView(o_Genm_Archivo);
            return Json(new { data = unorderedList });


        }
        public string CrearListaCarpetasUser(List<T_GENM_REPOSITORIO> menu, List<T_GENM_REPOSITORIO> listaOpcion, StringBuilder sb)
        {

            if (menu.Any())
            {

                foreach (T_GENM_REPOSITORIO carpeta in menu)
                {

                    sb.Append("{");
                    string pid = carpeta.ID_CARPETA_DGAC.ToString();
                    sb.Append(String.Format(@" ""id"": ""{0}"",", pid));
                    string nombre = carpeta.NOMBRE.ToString();
                    sb.Append(String.Format(@" ""name"": ""{0}"",", nombre));
                    string texto = "";
                    string registrar = carpeta.FLG_REGISTRAR ? "<a href='javascript:void(0)' onclick=registerArchivo('" + carpeta.ID_CARPETA_DGAC + "')><i class='fa fa-pencil fa-lg text-success'></i></a>" : "";
                    string borrar = carpeta.FLG_BORRAR ? "<i class='fa fa-close fa-lg text-danger' onclick=eliminarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>" : "";
                    string descargar = carpeta.FLG_DESCARGAR ? "<i class='fa fa-download fa-lg' onclick=descargarArchivo('" + carpeta.XID_CARPETA_DGAC + "')></i>&nbsp" : "";

                    if (carpeta.FLG_DIRECTORIO == 1)
                    {

                        texto = "<strong>" + carpeta.NOMBRE.ToString() + "</strong> &nbsp;&nbsp;" +
                        registrar;

                    }
                    else
                    {
                        texto = "<a href='javascript:void(0)' onclick=abrirArchivo('" + carpeta.XID_CARPETA_DGAC + "') >" +
                                    "<i class='fa fa-file-pdf-o fa-lg'></i>" +
                                    carpeta.NOMBRE + " - " + carpeta.user_load + " - " + carpeta.XFEC_REG + "&nbsp;&nbsp;" +
                                    descargar +
                                    borrar +
                                "</a>";
                    }

                    sb.Append(String.Format(@" ""text"": ""{0}"",", texto));
                    //sb.Append(String.Format(@" ""emptyIcon"": ""{0}"",", icono));
                    //string url = dr["url"].ToString();
                    //sb.Append(String.Format(@" ""href"": ""{1}"",", url));
                    string parentId = carpeta.ID_CARPETA_ORIGEN.ToString();
                    sb.Append(String.Format(@" ""parent_id"": ""{0}""", parentId));

                    //DataRow[] subMenu = table.Select(String.Format("ParentId = '{0}'", pid));
                    List<T_GENM_REPOSITORIO> submenu = (from o in listaOpcion
                                                        where o.ID_CARPETA_ORIGEN == DataUtil.ObjectToInt32(pid)
                                                        orderby Convert.ToInt32(o.FLG_DIRECTORIO) ascending, o.ORDEN ascending
                                                        select o).ToList<T_GENM_REPOSITORIO>();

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

        [UserSystemAttribute]
        public ActionResult CargarArchivoAdmin(string Index)
        {
            T_GENM_REPOSITORIO o_Archivo_Extranet = new T_GENM_REPOSITORIO();

            var Carpeta = new T_MAE_CARPETA_CALIDAD_LN().prd_lista_carpeta_dgac().Where(p => p.ID_CARPETA_DGAC == DataUtil.ObjectToIntTryParse(Index)).FirstOrDefault();
            o_Archivo_Extranet.ID_CARPETA_DGAC = Carpeta.ID_CARPETA_DGAC;
            o_Archivo_Extranet.DESCRIPCION = Carpeta.DESCRIPCION;

            return PartialView("CargarArchivoAdmin", o_Archivo_Extranet);
        }

        [UserSystemAttribute]
        public ActionResult CargarArchivo(string Index)
        {
            T_GENM_REPOSITORIO o_Archivo_Extranet = new T_GENM_REPOSITORIO();

            var Carpeta = new T_MAE_CARPETA_CALIDAD_LN().prd_lista_carpeta_dgac().Where(p => p.ID_CARPETA_DGAC == DataUtil.ObjectToIntTryParse(Index)).FirstOrDefault();
            o_Archivo_Extranet.ID_CARPETA_DGAC = Carpeta.ID_CARPETA_DGAC;
            o_Archivo_Extranet.DESCRIPCION = Carpeta.DESCRIPCION;

            return PartialView("CargarArchivo", o_Archivo_Extranet);
        }
        public bool Validar(T_GENM_REPOSITORIO o_T_Genm_Repositorio)
        {
            ModelState.Clear();

            int conta = 0;

            if (o_T_Genm_Repositorio.ID_CARPETA_DGAC == 0)
            {

                ModelState.AddModelError("ID_CARPETA_DGAC", "Debe seleccionar la carpeta de destino");

            }
            if (o_T_Genm_Repositorio.DocumentoAdjunto.Count() == 0 || o_T_Genm_Repositorio.DocumentoAdjunto[0] == null)
            {

                ModelState.AddModelError("file_solicitud", "Debe adjuntar al menos un documento");

            }
            else
            {
                conta = o_T_Genm_Repositorio.DocumentoAdjunto.Count();

                if (conta > 15)
                {
                    ModelState.AddModelError("file_solicitud", "Debe adjuntar un máximo de 15 archivos");
                }
            }

            return ModelState.IsValid;

        }
        public bool ValidarArchivo(T_GENM_REPOSITORIO o_T_Genm_Repositorio)
        {
            ModelState.Clear();

            int cant = 0;
            int size_file = 0;


            foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Repositorio.DocumentoAdjunto)
            {
                size_file = DOCUMENTO_ADJUNTO.ContentLength;
                if (size_file > 26214400) //25MB
                {
                    cant = cant + 1;

                }
            }

            if (cant > 0)
            {
                ModelState.AddModelError("file_solicitud", "El tamaño maximo del archivo debe ser de 25MB");
            }

            return ModelState.IsValid;

        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult FileArchivo(T_GENM_REPOSITORIO o_T_Genm_Repositorio)
        {
            o_T_Genm_Repositorio.FEC_ACT = DateTime.Now;
            o_T_Genm_Repositorio.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            var valido = Validar(o_T_Genm_Repositorio);
            

            if (valido)
            {
                var validarchivo = ValidarArchivo(o_T_Genm_Repositorio);
                if (validarchivo)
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

                                result = new T_GENM_REPOSITORIO_CALIDAD_LN().prd_inserta_repositorio(o_T_Genm_Repositorio);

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
                else
                {
                    valido = false;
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
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRepositorioCalidad"];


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

    }
}

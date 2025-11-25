using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class CursoSegOperacionalController : baseController
    {
        public ActionResult Index()
        {
            T_GENM_ARCHIVO o_Genm_Archivo = new T_GENM_ARCHIVO_LN().prd_sel_archivo();

            return View(o_Genm_Archivo);
        }

        public ActionResult CrearCarpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (ModelState.IsValid)
            {
                try
                {
                    o_Genm_Archivo.FEC_REG = Variables.FechaHoy;
                    o_Genm_Archivo.FLG_ESTADO = true;
                    o_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_ARCHIVO_LN().prd_crear_carpeta(o_Genm_Archivo);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Genm_Archivo.ID_ARCHIVO = Convert.ToInt32(result["message"].ToString());

                    return Json(new { rpta = true, @object = o_Genm_Archivo }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModelState(ModelState), }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RenombrarCarpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (ModelState.IsValid)
            {
                try
                {
                    o_Genm_Archivo.FEC_REG = Variables.FechaHoy;
                    o_Genm_Archivo.FLG_ESTADO = true;
                    o_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_ARCHIVO_LN().prd_editar_carpeta(o_Genm_Archivo);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModelState(ModelState), }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult NuevoArchivo()
        {
            return PartialView();
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string nombre, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCSO"];

                string carpetaUsuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString(); 
                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento = @"\\" 
                                    + server 
                                    + @"\" 
                                    + carpeta
                                    + @"\"
                                    + carpetaUsuario;

                string FileName = Path.GetFileName(Archivo.FileName);

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }
                var x = string.Format(@"{0}/{1}{2}", Ruta_Documento, nombre, extension);
                Archivo.SaveAs(x);

                message = "El documento se guardo con exito";

                return true;
            }
            catch (Exception ex)
            {
                message = string.Format("No se puede guardar el archivo vuelva a intentarlo. {0}", ex.Message);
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

        public ActionResult GuardarArchivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (o_Genm_Archivo.DocumentoAdjunto == null)
            {
                ModelState.Clear();

                ModelState.AddModelError("DocumentoAdjunto", "Debe Adjuntar el documento");
            }
            else
            {
                try
                {
                    string message = "";

                    o_Genm_Archivo.FEC_REG = Variables.FechaHoy;
                    o_Genm_Archivo.FLG_ESTADO = true;
                    o_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Genm_Archivo.NOMBRE = Path.GetFileName(o_Genm_Archivo.DocumentoAdjunto.FileName);
                    o_Genm_Archivo.ID_DIRECTORIO = o_Genm_Archivo.ID_DIRECTORIO;

                    result = new T_GENM_ARCHIVO_LN().prd_inserta_archivo(o_Genm_Archivo);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (!SaveArchivoFisico(o_Genm_Archivo.DocumentoAdjunto, result["message"].ToString(), out message))
                    {
                        lista.Add("*", message);

                        return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                    };

                    return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { rpta = false, errores = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListarArchivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            List<T_GENM_ARCHIVO> l_Genm_Archivo = new T_GENM_ARCHIVO_LN().prd_lista_archivo(o_Genm_Archivo);

            ViewBag.ID_DIRECTORIO_ANTERIOR = o_Genm_Archivo.ID_DIRECTORIO;
            ViewBag.ID_DIRECTORIO = o_Genm_Archivo.ID_ARCHIVO;
            ViewBag.ID_USUARIO_REG = o_Genm_Archivo.ID_USUARIO_REG;

            if (o_Genm_Archivo.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO)
            {
                return PartialView("ListarArchivoUsuario", l_Genm_Archivo);
            }

            return PartialView(l_Genm_Archivo);
        }

        public ActionResult ListaCarpetas(int ID_DIRECTORIO = 0)
        {
            List<T_GENM_ARCHIVO> l_Genm_Archivo = new T_GENM_ARCHIVO_LN().prd_sel_carpetas(VariablesWeb.oT_Genm_Usuario.ID_USUARIO, ID_DIRECTORIO);

            return PartialView(l_Genm_Archivo);
        }

        public ActionResult ObtenerArchivoFisico(string IDENTIFICADOR)
        {
            if (!string.IsNullOrWhiteSpace(IDENTIFICADOR))
            {
                T_GENM_ARCHIVO archivo = new T_GENM_ARCHIVO_LN().prd_obtener_archivo(IDENTIFICADOR);

                if (archivo != null)
                {
                    string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                    string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCSO"];
                    string carpetaUsuario = archivo.ID_USUARIO_REG.ToString();
                    string extension = Path.GetExtension(archivo.NOMBRE);
                    
                    string Ruta_Documento = @"\\"
                                            + server
                                            + @"\"
                                            + carpeta
                                            + @"\"
                                            + carpetaUsuario
                                            + @"\"
                                            + string.Format("{0}{1}", archivo.SYS_GUID, extension);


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

        public JsonResult EliminarArchivo(int Id_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ARCHIVO o_Genm_Archivo = new T_GENM_ARCHIVO();

                o_Genm_Archivo.ID_ARCHIVO = Id_Archivo;
                o_Genm_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Genm_Archivo.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_ARCHIVO_LN().prd_eliminar_archivo(o_Genm_Archivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult EliminarCarpeta(int Id_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ARCHIVO o_Genm_Archivo = new T_GENM_ARCHIVO();

                o_Genm_Archivo.ID_ARCHIVO = Id_Archivo;
                o_Genm_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Genm_Archivo.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_ARCHIVO_LN().prd_eliminar_carpeta(o_Genm_Archivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { rpta = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

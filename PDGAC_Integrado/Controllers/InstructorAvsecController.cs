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
    public class InstructorAvsecController : baseController
    {
        //
        // GET: /InstructorAvsec/
        [UserSystem]
        public ActionResult IndexPrueba()
        {
            //T_GENM_AULA o_aula = new T_GENM_AULA();

            //o_aula = new T_GENM_AULA_LN().prd_get_aula_instructor();

            return View();
        }

        [UserSystem]
        public ActionResult Index()
        {
            //T_GENM_AULA o_aula = new T_GENM_AULA();

            //o_aula = new T_GENM_AULA_LN().prd_get_aula_instructor();

            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarAula()
        {
            List<T_GENM_AULA> listaOpcion = new T_GENM_AULA_LN().prd_listar_aula();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_AULA nodo in listaOpcion)
            {
                BETreeView Nodos = new BETreeView();
                Nodos.id = nodo.XID_AULA.Trim();
                Nodos.expanded = true;
                Nodos.text = nodo.DESCRIPCION;
                Nodos.hasChildren = true;
                Nodos.selected = false;
                TreeviewNodes.Add(Nodos);
            }
            
            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirAula(T_GENM_AULA nodo, List<T_GENM_AULA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_AULA> listaOpciones = (from o in listaOpcion                                               
                                               orderby o.DESCRIPCION ascending
                                               select o).ToList<T_GENM_AULA>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_AULA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GENM_AULA n in listaOpciones)
            {
                lista.Add(ConstruirAula(n, listaOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult GuardarPublicacion(T_GENM_PUBLICACION o_Genm_Publicacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            var valido = ValidarForo(o_Genm_Publicacion);

            if (valido)
            {
                try
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (SaveArchivoFisico(o_Genm_Publicacion.FilePublicacion, out message, out nombre_archivo, out ruta))
                    {

                        o_Genm_Publicacion.FEC_REG = Variables.FechaHoy;
                        o_Genm_Publicacion.FLG_ESTADO = true;
                        o_Genm_Publicacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Genm_Publicacion.ID_AULA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Genm_Publicacion.XID_AULA, VariablesWeb.AuthKey));
                        o_Genm_Publicacion.ID_PERSONA_NATURAL = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

                        result = new T_GENM_PUBLICACION_LN().prd_inserta_publicacion(o_Genm_Publicacion);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());

                            return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            T_GENM_ARCHIVO_PUBLICACION o_Archivo = new T_GENM_ARCHIVO_PUBLICACION();
                            o_Archivo.ID_PUBLICACION = DataUtil.ObjectToIntTryParse(result["Id_Publicacion"].ToString());
                            o_Archivo.DESCRIPCION = message;
                            o_Archivo.ARCHIVO = nombre_archivo;
                            o_Archivo.FEC_REG = Variables.FechaHoy;
                            o_Archivo.FLG_ESTADO = true;
                            o_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            result = new T_GENM_ARCHIVO_PUBLICACION_LN().prd_inserta_archivo_publica(o_Archivo);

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

        [UserSystem]
        public ActionResult Contenido(string Id_Aula)
        {
            T_GENM_PUBLICACION o_Publicacion = new T_GENM_PUBLICACION();
            o_Publicacion.XID_AULA = Id_Aula;
            o_Publicacion = new T_GENM_PUBLICACION_LN().prd_get_publicacion(o_Publicacion);

            ViewBag.Foto = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL + ".jpg";

            return PartialView("_Contenido", o_Publicacion);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveComentario(T_GENM_MENSAJE_PUBLICACION o_T_GENM_MENSAJE_PUBLICACION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_T_GENM_MENSAJE_PUBLICACION.FEC_REG = Variables.FechaHoy;
                o_T_GENM_MENSAJE_PUBLICACION.FLG_ESTADO = true;
                o_T_GENM_MENSAJE_PUBLICACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;                
                o_T_GENM_MENSAJE_PUBLICACION.ID_PERSONA_NATURAL = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

                result = new T_GENM_MENSAJE_PUBLICACION_LN().prd_inserta_comentario(o_T_GENM_MENSAJE_PUBLICACION);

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
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                @object = o_T_GENM_MENSAJE_PUBLICACION,
                data = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetContenido(string Id_Aula)
        {
            try
            {
                List<string> l_resultado_final = new List<string>();

                T_GENM_PUBLICACION o_Publicacion = new T_GENM_PUBLICACION();
                o_Publicacion.XID_AULA = Id_Aula;
                                
                                
                string resultado = "";

                resultado = new T_GENM_PUBLICACION_LN().prd_get_contenido(o_Publicacion).ToString();

                foreach (var item in resultado.Split('|'))
                {
                    if (item.ToString() != "")
                    {
                        l_resultado_final.Add(item.ToString());
                    }
                    
                }

                return Json(new
                {

                    rpta = true,
                    resultado = l_resultado_final
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        public ActionResult DownloadArchivo(string Index, string Nombre)
        {            
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPublicacion"];

            string nombre_archivo = Index;

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + nombre_archivo;

            string ContentType = GetMimeType(nombre_archivo);

         
            if (System.IO.File.Exists(Ruta_Documento))
            {

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Nombre);

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPublicacion"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName;
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileNamex = Path.GetFileName(namefiles);
                string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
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

        public bool ValidarForo(T_GENM_PUBLICACION o_Genm_Publicacion)
        {
            ModelState.Clear();

            if (o_Genm_Publicacion.TITULO == null)
            {
                ModelState.AddModelError("TITULO", "Debe ingresar un titulo");
            }
            if (o_Genm_Publicacion.MENSAJE == null)
            {
                ModelState.AddModelError("MENSAJE", "Debe ingresar un mensaje");
            }

            if (o_Genm_Publicacion.FilePublicacion == null)
            {
                ModelState.AddModelError("FilePublicacion", "Debe adjuntar un archivo");
            }
            
            return ModelState.IsValid;
        }

    }
}

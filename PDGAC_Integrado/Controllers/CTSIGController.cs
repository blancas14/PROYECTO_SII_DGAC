using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class CTSIGController : baseController
    {
        public ActionResult Index()
        {
            if (VariablesWeb.oT_Genm_Trabajador == null) Session["oT_Genm_Trabajador"] = new T_GENM_ARCHIVO_LN().prd_obtener_trabajador(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            List<T_GENM_BANDEJA_ARCHIVO> lBandejaArchivo = new T_GENM_ARCHIVO_LN().prd_sel_inbox(VariablesWeb.oT_Genm_Trabajador.ID_TRABAJADOR);

            ViewBag.NumInbox = lBandejaArchivo.Count;
            ViewBag.lGenmMovitoEnvioArchivo = new T_GENM_ARCHIVO_LN().prd_sel_motivos_envio_archivo();

            return View();
        }

        public ActionResult ListarArchivo(T_GENM_ARCHIVO oGenmArchivo, int page = 0, int pageSize = 10)
        {
            int total = 0;

            oGenmArchivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            List<T_GENM_ARCHIVO> lGenmArchivo = new T_GENM_ARCHIVO_LN().prd_pagina_archivo(oGenmArchivo, page, pageSize);
            
            if (lGenmArchivo.Count > 0) total = lGenmArchivo[0].TotalVirtual;

            return Json(new { total = total, data = lGenmArchivo }, JsonRequestBehavior.AllowGet);
        }

        private bool GuardarArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCTSIG"];

                string carpetaUsuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString();
                
                string RutaDocumento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + carpetaUsuario;

                string FileName = Path.GetFileName(Archivo.FileName);

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                RutaDocumento = RutaDocumento + @"\" + FileName;

                Archivo.SaveAs(RutaDocumento);

                message = "El documento se guardo con exito";
                nombre = FileName;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre = "";
            }

            return false;
        }

        private bool BackupArchivoFisico(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCTSIG"];

                string carpetaUsuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString();
                string extension = Path.GetExtension(oGenmBandejaArchivo.NOMBRE_ARCHIVO).ToLower();

                string RutaDocumentoActual = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + carpetaUsuario;

                string RutaDocumentoDestino = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + "BANDEJA_ARCHIVO";

                if (!System.IO.Directory.Exists(RutaDocumentoDestino))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumentoDestino);
                }

                string sourceFileName = RutaDocumentoActual + @"\" + oGenmBandejaArchivo.NOMBRE_ARCHIVO;
                string destFileName = RutaDocumentoDestino + @"\" + oGenmBandejaArchivo.ID_BANDEJA_ARCHIVO + extension;

                System.IO.File.Copy(sourceFileName, destFileName, true);

                return true;
            }
            catch (Exception)
            {
            }

            return false;
        }

        private bool CopiarArchivoFisico(string carpetaActual, string carpetaDestino, string fileName)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCTSIG"];

                string RutaDocumentoActual = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + carpetaActual;

                string RutaDocumentoDestino = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + carpetaDestino;

                if (!System.IO.Directory.Exists(RutaDocumentoDestino))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumentoDestino);
                }

                string sourceFileName = RutaDocumentoActual + @"\" + fileName;
                string destFileName = RutaDocumentoDestino + @"\" + fileName;

                System.IO.File.Copy(sourceFileName, destFileName, true);

                return true;
            }
            catch (Exception)
            {
            }

            return false;
        }

        private bool EliminarArchivoFisico(string fileName)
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

        public ActionResult ObtenerArchivoFisico(string CARPETA_USUARIO, string NOMBRE_ARCHIVO)
        {
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE_ARCHIVO));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCTSIG"];
            
            string RutaDocumento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + CARPETA_USUARIO
                                    + @"\"
                                    + NOMBRE_ARCHIVO;


            if (System.IO.File.Exists(RutaDocumento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE_ARCHIVO, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(RutaDocumento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        public ActionResult ObtenerVersionArchivoFisico(int VERSION, string NOMBRE_ARCHIVO)
        {
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE_ARCHIVO));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoCTSIG"];
            string extension = Path.GetExtension(NOMBRE_ARCHIVO).ToLower();

            string RutaDocumento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + "BANDEJA_ARCHIVO"
                                    + @"\"
                                    + VERSION + extension; 


            if (System.IO.File.Exists(RutaDocumento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE_ARCHIVO, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(RutaDocumento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        public ActionResult GuardarArchivo(HttpPostedFileBase DocumentoAdjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            var valido = true;
            var oGenmArchivo = new T_GENM_ARCHIVO();

            if (DocumentoAdjunto == null)
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Debe Adjuntar el documento");
            }
            else
            {
                try
                {
                    string message = "";
                    string nombre = "";

                    if (GuardarArchivoFisico(DocumentoAdjunto, out message, out nombre))
                    {
                        oGenmArchivo.FEC_REG = Variables.FechaHoy;
                        oGenmArchivo.FLG_CTSIG = true;
                        oGenmArchivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oGenmArchivo.NOMBRE = nombre;

                        result = new T_GENM_ARCHIVO_LN().prd_inserta_archivo(oGenmArchivo);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        EliminarArchivoFisico(nombre);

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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EliminarArchivo(int Id_Archivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ARCHIVO oGenmArchivo = new T_GENM_ARCHIVO();

                oGenmArchivo.ID_ARCHIVO = Id_Archivo;

                oGenmArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oGenmArchivo.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_ARCHIVO_LN().prd_eliminar_archivo(oGenmArchivo);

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

        [HttpPost]
        public ActionResult CompartirArchivo(T_GENM_ARCHIVO oGenmArchivo)
        {
            ViewBag.lGenmTrabajador = new T_GENM_ARCHIVO_LN().prd_sel_trabajadores();
            ViewBag.lGenmMovitoEnvioArchivo = new T_GENM_ARCHIVO_LN().prd_sel_motivos_envio_archivo();

            T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo = new T_GENM_BANDEJA_ARCHIVO();
            oGenmBandejaArchivo.ID_ARCHIVO = oGenmArchivo.ID_ARCHIVO;
            oGenmBandejaArchivo.NOMBRE_ARCHIVO = oGenmArchivo.NOMBRE;
            oGenmBandejaArchivo.FEC_ACT_ARCHIVO = oGenmArchivo.XFEC_ACT ?? oGenmArchivo.XFEC_REG;

            return PartialView(oGenmBandejaArchivo);
        }

        [HttpPost]
        public ActionResult CompartirArchivoMultiple(string strArchivos)
        {
            ViewBag.lGenmTrabajador = new T_GENM_ARCHIVO_LN().prd_sel_trabajadores();
            ViewBag.lGenmMovitoEnvioArchivo = new T_GENM_ARCHIVO_LN().prd_sel_motivos_envio_archivo();

            T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo = new T_GENM_BANDEJA_ARCHIVO();

            foreach (var item in strArchivos.Split('|'))
            {
                var strArchivo = item.Split('*');

                T_GENM_ARCHIVO oGenmArchivo = new T_GENM_ARCHIVO();
                oGenmArchivo.ID_ARCHIVO = Convert.ToInt32(strArchivo[0]);
                oGenmArchivo.NOMBRE = strArchivo[1];
                oGenmArchivo.SELECTED = true;

                oGenmBandejaArchivo.lGenmArchivo.Add(oGenmArchivo);
            }

            return PartialView(oGenmBandejaArchivo);
        }

        public ActionResult GuardarBandejaArchivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            var valido = TryUpdateModel<T_GENM_BANDEJA_ARCHIVO>(oGenmBandejaArchivo);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oGenmBandejaArchivo.FEC_REG = Variables.FechaHoy;
                    oGenmBandejaArchivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oGenmBandejaArchivo.FLG_ESTADO = false;
                    result = new T_GENM_ARCHIVO_LN().prd_inserta_bandeja_archivo(oGenmBandejaArchivo);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    oGenmBandejaArchivo.ID_BANDEJA_ARCHIVO = Convert.ToInt32(result["Id_Bandeja_Archivo"]);
                    BackupArchivoFisico(oGenmBandejaArchivo);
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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult InboxArchivo(bool badge = false)
        {
            List<T_GENM_BANDEJA_ARCHIVO> lBandejaArchivo = new T_GENM_ARCHIVO_LN().prd_sel_inbox(VariablesWeb.oT_Genm_Trabajador.ID_TRABAJADOR);

            if (badge) return Json(new { total = lBandejaArchivo.Count }, JsonRequestBehavior.AllowGet);

            return PartialView(lBandejaArchivo);
        }

        public JsonResult ReplaceArchivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            var carpetaActual = oGenmBandejaArchivo.ID_USUARIO_REG.ToString();

            try
            {
                oGenmBandejaArchivo.MENSAJE = "DOCUMENTO ACEPTADO";
                oGenmBandejaArchivo.ID_TRABAJADOR = VariablesWeb.oT_Genm_Trabajador.ID_TRABAJADOR;
                oGenmBandejaArchivo.FEC_REG = Variables.FechaHoy;
                oGenmBandejaArchivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oGenmBandejaArchivo.FLG_ESTADO = false;
                result = new T_GENM_ARCHIVO_LN().prd_inserta_bandeja_archivo(oGenmBandejaArchivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                CopiarArchivoFisico(carpetaActual, oGenmBandejaArchivo.ID_USUARIO_REG.ToString(), oGenmBandejaArchivo.NOMBRE_ARCHIVO);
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

        public ActionResult HistorialArchivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            ViewBag.lGenmMovitoEnvioArchivo = new T_GENM_ARCHIVO_LN().prd_sel_motivos_envio_archivo();
            
            return PartialView(oGenmBandejaArchivo);
        }

        public ActionResult ListarHistorialArchivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo, int page = 0, int pageSize = 10)
        {
            int total = 0;

            List<T_GENM_BANDEJA_ARCHIVO> lBandejaArchivo = new T_GENM_ARCHIVO_LN().prd_pagina_historial_archivo(oGenmBandejaArchivo, page, pageSize);

            if (lBandejaArchivo.Count > 0) total = lBandejaArchivo[0].TotalVirtual;

            return Json(new { total = total, data = lBandejaArchivo }, JsonRequestBehavior.AllowGet);
        }
    }
}

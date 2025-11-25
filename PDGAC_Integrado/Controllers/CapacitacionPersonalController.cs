using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class CapacitacionPersonalController : baseController
    {
        //
        // GET: /CapacitacionPersonal/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult Cursos(string Index)
        {
            T_GENM_CAPACITACION_PERSONAL o_Capacitacion = new T_GENM_CAPACITACION_PERSONAL();
            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(Index);

            o_Capacitacion.XID_TRABAJADOR = Index;
            o_Capacitacion.NOMBRE_PERSONAL = o_Trabajador.FULLNAME_PERSONA_NATURAL;
            o_Capacitacion.T_MAE_ESFERA_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION_LN().prd_lista_esfera().Where(p => p.FLG_ESTADO == true).ToList();
            o_Capacitacion.T_MAE_CURSO = new T_MAE_CURSO_LN().prd_lista_curso().Where(p => p.FLG_ESTADO == true).ToList();
            o_Capacitacion.T_MAE_INSTITUCION = new T_MAE_INSTITUCION_LN().prd_lista_institucion().Where(p => p.FLG_ESTADO == true).ToList();
            o_Capacitacion.T_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Capacitacion.T_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            o_Capacitacion.T_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();

            return PartialView("Cursos", o_Capacitacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCursosAnt(string Index = "", int page = 0, int pageSize = 5)
        {
            List<T_GENM_CAPACITACION_PERSONAL> l_T_GENM_CURSOS = new List<T_GENM_CAPACITACION_PERSONAL>();

            l_T_GENM_CURSOS = new T_GENM_CAPACITACION_PERSONAL_LN().prd_pagina_cursos_personal(Index, page, pageSize);

            pageSize = l_T_GENM_CURSOS.Count == 0 ? 0 : l_T_GENM_CURSOS[0].TotalVirtual;

            return Json(new { l_T_GENM_CURSOS = l_T_GENM_CURSOS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCursos(string Index = "")
        {
            List<T_GENM_CAPACITACION_PERSONAL> l_T_GENM_CURSOS = new List<T_GENM_CAPACITACION_PERSONAL>();

            l_T_GENM_CURSOS = new T_GENM_CAPACITACION_PERSONAL_LN().prd_lista_cursos_personal(Index);

            var pageSize = l_T_GENM_CURSOS.Count();

            return Json(new { l_T_GENM_CURSOS = l_T_GENM_CURSOS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCursos(T_GENM_CAPACITACION_PERSONAL objCursos, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            bool valido = true;
            string message = "";
            string Nombre_Archivo = "";

            try
            {

                if(Documento_Adjunto!=null)
                    if(Documento_Adjunto.ContentType!="application/pdf")
                    {
                        ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Solo se permiten archivos .pdf");
                        valido = !valido;
                    }

                if(valido)
                {
                    if (DataUtil.NullString(objCursos.XID_CAPACITACION_PERSONAL).Trim().Equals(string.Empty))
                    {
                        objCursos.FEC_REG = Variables.FechaHoy;
                        objCursos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCursos.XID_PAIS = objCursos.XID_CIUDAD.Split('^')[0].ToString();
                        objCursos.XID_CIUDAD = objCursos.XID_CIUDAD.Split('^')[1].ToString();

                        result = new T_GENM_CAPACITACION_PERSONAL_LN().prd_inserta_curso_personal(objCursos);
                    }
                    else
                    {
                        objCursos.FEC_ACT = Variables.FechaHoy;
                        objCursos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCursos.XID_PAIS = objCursos.XID_CIUDAD.Split('^')[0].ToString();
                        objCursos.XID_CIUDAD = objCursos.XID_CIUDAD.Split('^')[1].ToString();

                        result = new T_GENM_CAPACITACION_PERSONAL_LN().prd_update_curso_personal(objCursos);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        if (Documento_Adjunto != null)
                        {
                            if (SaveArchivoCapacitacion(Documento_Adjunto, out message, out Nombre_Archivo))
                            {
                                T_GENM_CAPACITACION_FILE obj_CapacitacionFile = new T_GENM_CAPACITACION_FILE();
                                obj_CapacitacionFile.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(result["Id_Capacitacion"].ToString(), VariablesWeb.AuthKey);
                                obj_CapacitacionFile.FLG_ESTADO = true;
                                obj_CapacitacionFile.FLG_ACTIVO = true;
                                obj_CapacitacionFile.NOM_FILE = Documento_Adjunto.FileName;
                                obj_CapacitacionFile.DESC_FILE = Nombre_Archivo;

                                result = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_INSERTA_FILE(obj_CapacitacionFile);

                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    _DeleteArchivoFisicos(message);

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
                                lista.Add("*", message);
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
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
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoCapacitacion(HttpPostedFileBase Archivo, out string message, out string Nombre_Archivo)
        {
            try
            {
                string Server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Path_FIles = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesINSTRUCCION"];

                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento = @"\\" + Server
                                        + @"\" + Path_FIles;

                string FileName = DateTime.Now.ToString("yyyy") + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    Nombre_Archivo = "";
                    return false;
                }

                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;//Nombre_Archivo_Lic;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
            }

            return false;
        }

        [UserSystem]
        public bool _DeleteArchivoFisicos(string fileName)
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
        [HttpPost]
        public JsonResult EliminarCursos(T_GENM_CAPACITACION_PERSONAL objCursos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objCursos.FEC_ACT = Variables.FechaHoy;
                objCursos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                   
                result = new T_GENM_CAPACITACION_PERSONAL_LN().prd_elimina_cursos(objCursos);
                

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarCursos(string Index)
        {
            List<T_GENM_CAPACITACION_PERSONAL> l_CargarPersonal = new T_GENM_CAPACITACION_PERSONAL_LN().prd_detalle_personal(Index);

            return Json(new { rpta = true, l_CargarPersonal = l_CargarPersonal }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult _DownloadDocumento(string XID_CAPACITACION_FILE)
        {
            T_GENM_CAPACITACION_FILE o_Expediente = new T_GENM_CAPACITACION_FILE();
            o_Expediente = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_DETALLE_CAP_DIGITAL(XID_CAPACITACION_FILE);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesINSTRUCCION"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + Expediente;

            Ruta_Documento = Ruta_Documento + @"\" + o_Expediente.DESC_FILE;
            string contentType = MimeMapping.GetMimeMapping(o_Expediente.DESC_FILE);
            return File(Ruta_Documento, contentType);
        }

    }
}

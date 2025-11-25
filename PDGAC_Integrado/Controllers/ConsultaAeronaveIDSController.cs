using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaAeronaveIDSController : baseController
    {
        //
        // GET: /ConsultaAeronaveIDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();

            
            ViewBag.ListaRazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();

            return View(o_T_GENM_AERONAVE_IDS);
        }

        [UserSystemAttribute]
        public JsonResult ListarAeronaveIDS(string objPersonaJuridica, string objMatricula, int page = 1, int pageSize = 10)
        {
            List<T_GENM_AERONAVE_IDS> l_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS_LN().prd_pagina_aeronave_IDS(objPersonaJuridica, objMatricula, page, pageSize);
            pageSize = l_T_GENM_AERONAVE_IDS.Count == 0 ? 0 : l_T_GENM_AERONAVE_IDS[0].TotalVirtual;
            return Json(new { l_T_GENM_AERONAVE_IDS = l_T_GENM_AERONAVE_IDS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public JsonResult ListarDetalleAeronaveIDS(string objMatricula)
        {
            List<T_GENM_AERONAVE_IDS> l_T_GENM_DET_AERONAVE_IDS = new T_GENM_AERONAVE_IDS_LN().prd_pagina_det_aeronave_IDS(objMatricula);

            return Json(new { l_T_GENM_DET_AERONAVE_IDS = l_T_GENM_DET_AERONAVE_IDS });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMatricula(string Index)
        {
            bool flag = true;
            List<T_GENM_AERONAVE_IDS> l_Matricula_Ids = new List<T_GENM_AERONAVE_IDS>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                l_Matricula_Ids = new T_GENM_AERONAVE_IDS_LN().prd_lista_matricula_ids(Index);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                l_Matricula_Ids = l_Matricula_Ids
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult Expediente(string Index = "")
        {
                        
            T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();
            o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS_LN().prd_get_expediente_ids(Index);
            

            return PartialView("Expediente", o_T_GENM_AERONAVE_IDS);
        }

        [UserSystemAttribute]
        public JsonResult ListaArchivos(string Index)
        {
            List<T_GEND_ARCHIVO_IDS> l_T_Gend_Archivo_IDS = new List<T_GEND_ARCHIVO_IDS>();
            if (!Index.Trim().Equals(string.Empty))
            {
               l_T_Gend_Archivo_IDS = new T_GEND_ARCHIVO_IDS_LN().prd_lista_files_ids(Index);
            }

            return Json(new { lista = l_T_Gend_Archivo_IDS });
        }

        [UserSystem]        
        public ActionResult ArchivoIDS()
        {

            T_GEND_ARCHIVO_IDS o_T_Gend_Archivo_IDS = null;

            o_T_Gend_Archivo_IDS = new T_GEND_ARCHIVO_IDS();

            return PartialView("ArchivoIDS", o_T_Gend_Archivo_IDS);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult UploadIDS(HttpPostedFileBase DOCUMENTO_ADJUNTO, T_GEND_ARCHIVO_IDS o_T_Gend_Archivo )
        {
            
            string valido = "";
            string message = "";

            valido = ValidarFileIDS(DOCUMENTO_ADJUNTO, o_T_Gend_Archivo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido == "")
            {
                try
                {
                    
                    if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out message))
                    {
                        if (DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo.XID_ARCHIVO_IDS).Trim().Equals(string.Empty))
                        {
                            o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Archivo.FLG_ESTADO = true;
                            o_T_Gend_Archivo.ARCHIVO = DOCUMENTO_ADJUNTO.FileName;
                            result = new T_GEND_ARCHIVO_IDS_LN().prd_insert_file_ids(o_T_Gend_Archivo);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(message);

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
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    DeleteArchivoFisico(message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {

                    lista.Add("*", valido.ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                
            }
            
            return Json(new
            {
                rpta = true
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        private bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaIDS"];
                
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                //string extension = Path.GetExtension(Archivo.FileName);

                RutaDocumento = RutaDocumento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(RutaDocumento))
                {
                    Archivo.SaveAs(RutaDocumento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    return false;
                }

                
                message = RutaDocumento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return false;
        }

        [UserSystem]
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

        
        public string ValidarFileIDS(HttpPostedFileBase FILE_IDS, T_GEND_ARCHIVO_IDS o_GENM_AERONAVE_IDS)
        {
            int size_file = 0;
                        
            string message = "";

            if (FILE_IDS == null || FILE_IDS.ContentLength <= 0)
            {
                message = "Debe adjuntar un Archivo";
                return message;
            }
            else
            {
                size_file = FILE_IDS.ContentLength;
                if (size_file > 5242880) //5MB
                {
                    message = "El Tamaño máximo del archivo debe ser de 5MB";
                    return message;

                }
            }
            
            return message;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult DeleteArchivo(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaIDS"];

                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta;

                result = new T_GEND_ARCHIVO_IDS_LN().prd_delete_file_ids(Index);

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
                    RutaDocumento = RutaDocumento + @"\" + result["ruta"].ToString();
                    System.IO.File.Delete(RutaDocumento);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult UpdateExpediente(T_GENM_AERONAVE_IDS objAeronaveIDS)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
                        
            try
            {

                objAeronaveIDS.FEC_REG = Variables.FechaHoy;
                objAeronaveIDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_AERONAVE_IDS_LN().prd_update_expediente_ids(objAeronaveIDS);
               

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
                rpta = true
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaIDS"];

            var o_Documento = new T_GEND_ARCHIVO_IDS();
            o_Documento.XID_ARCHIVO_IDS = Index;
            o_Documento = new T_GEND_ARCHIVO_IDS_LN().prd_get_files_ids(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Documento.ARCHIVO;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            string path_file = Path.GetExtension(o_Documento.ARCHIVO);
            string aplication_path = "";
            if (path_file.ToString().Equals(".jpg"))
            {
                aplication_path = "image/jpeg";
            }
            if (path_file.ToString().Equals(".pdf"))
            {
                aplication_path = "application/pdf";
            }
            if (path_file.ToString().Equals(".docx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            if (path_file.ToString().Equals(".doc"))
            {
                aplication_path = "application/msword";
            }
            if (path_file.ToString().Equals(".mp3"))
            {
                aplication_path = "audio/mp3";
            }
            if (path_file.ToString().Equals(".xlsx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            if (path_file.ToString().Equals(".xls"))
            {
                aplication_path = "application/vnd.ms-excel";
            }
            if (path_file.ToString().Equals(".mp4"))
            {
                aplication_path = "video/mp4";
            }

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=" + o_Documento.ARCHIVO);

            return File(Ruta_Documento, aplication_path);

        }

    }
}

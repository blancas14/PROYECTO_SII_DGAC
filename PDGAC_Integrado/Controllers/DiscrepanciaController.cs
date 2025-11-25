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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class DiscrepanciaController : Controller
    {
        //
        // GET: /Discrepancia/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult Discrepancia(string Discrepancia = "", string cord_tec = "")
        {

            T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = null;

            int Tipo_Sustento = (int)EnumTipoSustentoDS.Norma_Afectada;
            int Tipo_Criticidad = (int)EnumTipoCriticidad.Uno;
            ViewData["X_TIPO_SUSTENTO"] = CShrapEncryption.EncryptString(Tipo_Sustento.ToString(),VariablesWeb.AuthKey);
            ViewData["X_NIVEL_GRAVEDAD"] = CShrapEncryption.EncryptString(Tipo_Criticidad.ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaEstadoDiscrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrepancia();
            int num_cord = 0;

            if (cord_tec.Equals("aeronavegavilidad")){
                num_cord = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            }
            else if (cord_tec.Equals("operaciones"))
            {
                num_cord = (int)EnumCoordinacionTecnica.Operaciones;
            }
            else if (cord_tec.Equals("financiera"))
            {
                num_cord = (int)EnumCoordinacionTecnica.Financiera;
            }

            if (cord_tec.Equals("aeronavegavilidad") || cord_tec.Equals("operaciones") || cord_tec.Equals("financiera"))
            {
                ViewBag.Listacripticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discep_criticidad(CShrapEncryption.EncryptString(num_cord.ToString(), VariablesWeb.AuthKey));
            }
            else
            {
                ViewBag.Listacripticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discep_criticidad(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            }

            ViewBag.ListaTipoSustento = new T_MAE_TIPO_SUSTENTO_LN().prd_select_tipo_sustento_ds();

            if (Discrepancia.Trim().Equals(string.Empty))
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                o_GENM_DISCREPANCIA.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(((int)EnumEstadoDiscrepancia.Id_Pendiente).ToString().Trim(), VariablesWeb.AuthKey);
                
            }
            else
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_det_discr_sel(Discrepancia);
            }
            return PartialView("_EditarDiscrepancia", o_GENM_DISCREPANCIA);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult FileDiscrepancia(string file = "")
        {

            T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia = null;

            if (file.Trim().Equals(string.Empty))
            {
                o_T_Gend_Archivo_Discrepancia = new T_GEND_ARCHIVO_DISCREPANCIA_DS();

            }

            return PartialView("_NuevoFileDiscrepancia", o_T_Gend_Archivo_Discrepancia);
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Id_file)
        {
            T_GEND_ARCHIVO_DISCREPANCIA_DS o_Genm_Documento = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_det_files(Id_file);

            string contentType = MimeMapping.GetMimeMapping(o_Genm_Documento.ARCHIVO);
            byte[] pdf_bytes = System.IO.File.ReadAllBytes(o_Genm_Documento.ARCHIVO);
            o_Genm_Documento.REPORTE_PDF = pdf_bytes;
            return PartialView(o_Genm_Documento);

            /*
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];

            
            string Ruta_DocumentoS =
                  @"\\" + server
                + @"\" + carpeta;

            string Ruta_Documento = o_Genm_Documento.ARCHIVO;

            string contentType = MimeMapping.GetMimeMapping(o_Genm_Documento.ARCHIVO);
           // byte[] pdf_bytes = System.IO.File.ReadAllBytes(o_Genm_Documento.ARCHIVO);
           // o_Genm_Documento.REPORTE_PDF = pdf_bytes;
            //return PartialView(o_Genm_Documento);
            return File(Ruta_Documento, contentType);
            */
            
            
            
            //return File(o_Genm_Documento.ARCHIVO, contentType);


            //FilePathResult download = new FilePathResult(
            //    o_Genm_Documento.ARCHIVO,
            //    "application/vnd.ms-excel"
            //    );

            //download.FileDownloadName = "Reporte_2016.xls";

            //return download;


        }

        

        [UserSystem]
        [HttpPost]
        public JsonResult FileDiscrepancia(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo, HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            o_T_Gend_Archivo.FEC_ACT = DateTime.Now;
            o_T_Gend_Archivo.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                string message = "";

                //o_T_Gend_Archivo.ID_ARCHIVO_DISCREPANCIA_DS = Convert.ToInt32(result["IdArchivo"].ToString());

                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, o_T_Gend_Archivo, out message))
                {
                    if (DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo.XID_ARCHIVO_DISCREPANCIA_DS).Trim().Equals(string.Empty))
                    {
                        o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = message;
                        result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_insert_file_discr(o_T_Gend_Archivo);
                    }
                    else
                    {
                        o_T_Gend_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = message;
                        result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_act_file_discr(o_T_Gend_Archivo);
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
        public JsonResult DeleteArchivo(string fileName)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_del_file_discr(fileName);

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
                    System.IO.File.Delete(result["ruta"].ToString());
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
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_ARCHIVO_DISCREPANCIA_DS o_Genm_Documento, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    return false;
                }

                message = Ruta_Documento;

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

        [UserSystem]
        public ActionResult DownloadArchivo(int ID_DOCUMENTO)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                ;


            var o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.ID_DOCUMENTO = ID_DOCUMENTO;
            o_Documento = new T_GENM_DOCUMENTO_LN().prd_detalle_documento(o_Documento);
            byte[] bytes = System.IO.File.ReadAllBytes(o_Documento.RUTA_DOCUMENTO);
            return File(o_Documento.RUTA_DOCUMENTO, "application/pdf");
        }


        [UserSystem]
        [HttpPost]
        public ActionResult SaveDiscrepancia(T_GENM_DISCREPANCIA Discrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            //Discrepancia.XTIPO_SUSTENTO = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
            Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_REG = Variables.FechaHoy;
            Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_ACT = Variables.FechaHoy;
            Discrepancia.FLG_ESTADO = true;

            if (DataUtil.ObjectToStringTryParse(Discrepancia.XDISCREPANCIA).Trim().Equals(string.Empty))
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_inserta_Discrepancia(Discrepancia);
            }
            else
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_actualiza_discrepancia(Discrepancia);
            }

            if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
            {
                lista.Add("*", resultDiscrepancia["message"].ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                discrepancia = resultDiscrepancia["Id_Discrepancia"]
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ConsultaArchivos(string Discrepancia)
        {
            T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
            o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA = Discrepancia;
            o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

            List<T_GEND_ARCHIVO_DISCREPANCIA_DS> l_T_Gend_Archivo_Discrepancia_DS = new List<T_GEND_ARCHIVO_DISCREPANCIA_DS>();

            if (!Discrepancia.Trim().Equals(string.Empty))
            {
                l_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_sel_files_discr(o_T_Gend_Archivo_Discrepancia_DS);
            }

            return Json(new { lista = l_T_Gend_Archivo_Discrepancia_DS });
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveEstadoDiscrepancia(T_GENM_DISCREPANCIA objDiscrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objDiscrepancia.XDISCREPANCIA).Trim().Equals(string.Empty))
                {
                    objDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDiscrepancia.FEC_ACT = Variables.FechaHoy;

                    resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_actual_estado_discrepancia(objDiscrepancia);
                }    
                if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
                {
                    lista.Add("*", resultDiscrepancia["message"].ToString());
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
    }
}

using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class MedicoController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarMedico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_MEDICO> l_MAE_MEDICO = new T_MAE_MEDICO_LN().Prd_Sel_Pag_Medico(objDescripcion, page, pageSize);
            pageSize = l_MAE_MEDICO.Count == 0 ? 0 : l_MAE_MEDICO[0].TotalVirtual;
            return Json(new { l_MAE_MEDICO = l_MAE_MEDICO, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Medico(string Index = "")
        {
            T_MAE_MEDICO o_MAE_MEDICO = new T_MAE_MEDICO();
            o_MAE_MEDICO.XID_MEDICO = Index;
            ViewBag.listaEspecialidadMedico = new T_MAE_ESPECIALIDAD_MEDICO_LN().Prd_Select_Especialidad_Medico();
            
            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_MAE_MEDICO = new T_MAE_MEDICO_LN().Prd_Det_Medico(o_MAE_MEDICO);

            return PartialView("_EditarMedico", o_MAE_MEDICO);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveMedico(T_MAE_MEDICO objMedico, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            byte[] Firma;

            if (Documento_Adjunto == null)
            {
                Firma = null;
            }
            else
            {
                MemoryStream target = new MemoryStream();
                Documento_Adjunto.InputStream.CopyTo(target);
                Firma = target.ToArray();
            }

            string message = "";
            string Nombre_Archivo_Firma = "";
            string Ruta_Firma = "";

            try
            {
                if (DataUtil.NullString(objMedico.XID_MEDICO).Trim().Equals(string.Empty))
                {
                   if (!SaveArchivoFisico(Documento_Adjunto, out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                   {
                        lista.Add("*", "No se guardo la imagen de la firma");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        objMedico.FEC_REG = Variables.FechaHoy;
                        objMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objMedico.FIRMA = Firma;
                        objMedico.NOMBRE_FILE = Nombre_Archivo_Firma;
                        objMedico.RUTA_FILE = Ruta_Firma;
                        result = new T_MAE_MEDICO_LN().Prd_Inserta_Medico(objMedico);
                    }
                }
                else
                {
                    if (!DataUtil.NullString(objMedico.RUTA_FILE).Trim().Equals(string.Empty)) 
                        DeleteArchivoFisico(objMedico.RUTA_FILE);

                    if (!SaveArchivoFisico(Documento_Adjunto, out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                    {
                        lista.Add("*", "No se guardo la imagen de la firma");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        objMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objMedico.FEC_ACT = Variables.FechaHoy;
                        objMedico.FIRMA = Firma;
                        objMedico.NOMBRE_FILE = Nombre_Archivo_Firma;
                        objMedico.RUTA_FILE = Ruta_Firma;
                        result = new T_MAE_MEDICO_LN().Prd_Actualiza_Medico(objMedico);

                        if (Convert.ToBoolean(result["EsMedicoEvaluador"]))
                            SaveArchivoFisico(Documento_Adjunto, (List<T_MAE_MEDICO_EVALUADOR>)result["ListaIdMedEval"]);                          
                    }                 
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
            }
            catch (Exception ex)
            {
                DeleteArchivoFisico(Ruta_Firma);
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
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_firmas_medicos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];

                if (Documento_Adjunto == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string RutaDocumento = @"\\" + server + @"\" + carpeta_firmas_medicos;
                    string ExtensionDocumento = Path.GetExtension(Documento_Adjunto.FileName);
                    string NombreArchivo = DateTime.Now.ToString("yyyyMMddTHHmmss") + ExtensionDocumento;

                    if (!System.IO.Directory.Exists(RutaDocumento))
                    {
                        System.IO.Directory.CreateDirectory(RutaDocumento);
                    }

                    RutaDocumento = RutaDocumento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(RutaDocumento))
                    {
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }
                    else
                    {
                        DeleteArchivoFisico(RutaDocumento);
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }

                    Ruta_Firma = RutaDocumento;
                    Nombre_Archivo_Firma = NombreArchivo;
                }
                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Firma = "";
                Ruta_Firma = "";
            }
            return false;
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_firmas_medicos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];
                string RutaDocumento = @"\\" + server + @"\" + carpeta_firmas_medicos;
                string ExtensionDocumento = Path.GetExtension(Documento_Adjunto.FileName);

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                foreach (var obj in l_MAE_MEDICO_EVALUADOR)
                {
                    string NombreArchivo = obj.ID_MEDICO_EVALUADOR.ToString() + ExtensionDocumento;
                    RutaDocumento = RutaDocumento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(RutaDocumento))
                    {
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }
                    else
                    {
                        DeleteArchivoFisico(RutaDocumento);
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }    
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
    }
}

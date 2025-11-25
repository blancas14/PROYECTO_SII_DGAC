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
    public class MedicoEvaluadorController : Controller
    {
        //
        // GET: /MedicoEvaluador/
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarMedicoEvaluador(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR_LN().prd_sel_pag_medico_evaluador(objDescripcion, page, pageSize);

            pageSize = l_MAE_MEDICO_EVALUADOR.Count == 0 ? 0 : l_MAE_MEDICO_EVALUADOR[0].TotalVirtual;

            return Json(new { l_MAE_MEDICO_EVALUADOR = l_MAE_MEDICO_EVALUADOR, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult MedicoEvaluador(string Index = "")
        {
            T_MAE_MEDICO_EVALUADOR o_MAE_MEDICO_EVALUADOR = null;
            ViewBag.listaCentroMedico = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_select_centro_medico();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                o_MAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR = Index;
                o_MAE_MEDICO_EVALUADOR.FLG_ESTADO = true;
                o_MAE_MEDICO_EVALUADOR.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                o_MAE_MEDICO_EVALUADOR.XID_MEDICO_EVALUADOR = Index;
                o_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR_LN().prd_det_medico_evaluador(o_MAE_MEDICO_EVALUADOR);

            }

            return PartialView("_EditarMedicoEvaluador", o_MAE_MEDICO_EVALUADOR);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveMedicoEvaluador(T_MAE_MEDICO_EVALUADOR objMedicoEvaluador, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            byte[] Firma;

            if (Documento_Adjunto == null)
            {
                Firma = null;
            } else {
                MemoryStream target = new MemoryStream();
                Documento_Adjunto.InputStream.CopyTo(target);
                Firma = target.ToArray();
            }


            string message = "";
            string Nombre_Archivo_Firma = "";
            string Ruta_Firma = "";


            try
            {
                objMedicoEvaluador.FEC_REG = DateTime.Now;
                objMedicoEvaluador.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objMedicoEvaluador.XID_MEDICO_EVALUADOR).Trim().Equals(string.Empty))
                {
                    objMedicoEvaluador.FEC_REG = Variables.FechaHoy;
                    objMedicoEvaluador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objMedicoEvaluador.FLG_ESTADO = true;
                    objMedicoEvaluador.FIRMA = Firma;
                    result = new T_MAE_MEDICO_EVALUADOR_LN().prd_inserta_medico_evaluador(objMedicoEvaluador);
                    objMedicoEvaluador.ID_MEDICO_EVALUADOR = Convert.ToInt32(result["Id_Medico_Evaluador"]);

                    

                    if (!SaveArchivoFisico(Documento_Adjunto, Convert.ToString(objMedicoEvaluador.ID_MEDICO_EVALUADOR), out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                    {
                        lista.Add("*", "No se guardo la imagen de la firma");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                }
                else
                {


                    objMedicoEvaluador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objMedicoEvaluador.FEC_ACT = Variables.FechaHoy;
                    objMedicoEvaluador.FIRMA = Firma;

                    if (!SaveArchivoFisico(Documento_Adjunto, Convert.ToString(CShrapEncryption.DecryptString(objMedicoEvaluador.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey)), out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                    {
                        lista.Add("*", "No se guardo la imagen de la firma");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }


                    result = new T_MAE_MEDICO_EVALUADOR_LN().prd_actualiza_medico_evaluador(objMedicoEvaluador);

                    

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
        public bool SaveArchivoFisico(HttpPostedFileBase Foto_Adjunto, string Id_Medico_Evualdor, out string Nombre_Archivo_Firma, out string Ruta_Firma,out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos_doc = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];

                if (Foto_Adjunto == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string Ruta_Documento_Foto = @"\\" + server + @"\" + carpeta_fotos_doc;

                    string extension_Foto = Path.GetExtension(Foto_Adjunto.FileName);
                    string NombreArchivoFoto = Id_Medico_Evualdor + extension_Foto;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Foto))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;

                    if (!System.IO.File.Exists(Ruta_Documento_Foto))
                    {
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }
                    else
                    {
                        DeleteArchivoFisico(Ruta_Documento_Foto);
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;


                    Ruta_Firma = Ruta_Documento_Foto;
                    Nombre_Archivo_Firma = NombreArchivoFoto;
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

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
    public class MedXTipoCentroMedController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            T_GEND_MED_X_TIPO_CENTRO_MED O_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED();
            O_GEND_MED_X_TIPO_CENTRO_MED.l_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_select_centro_medico();
            O_GEND_MED_X_TIPO_CENTRO_MED.l_MAE_TIPO_MEDICO = new T_MAE_TIPO_MEDICO_LN().Prd_Select_Tipo_Medico();
            return View(O_GEND_MED_X_TIPO_CENTRO_MED);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarMedicoXTipoCentroMedico(string objDescripcion, string xidTipoCentroMedico, string xidTipoMedico, int page = 0, int pageSize = 10)
        {
            int idTipoCentroMedico = DataUtil.NullString(xidTipoCentroMedico).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(xidTipoCentroMedico.Trim(), VariablesWeb.AuthKey));
            int idTipoMedico = DataUtil.NullString(xidTipoMedico).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(xidTipoMedico.Trim(), VariablesWeb.AuthKey));
            List<T_GEND_MED_X_TIPO_CENTRO_MED> l_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED_LN().Prd_Pag_Medico_X_Tipo_Centro_Medico(objDescripcion, idTipoCentroMedico, idTipoMedico, page, pageSize);
            pageSize = l_GEND_MED_X_TIPO_CENTRO_MED.Count == 0 ? 0 : l_GEND_MED_X_TIPO_CENTRO_MED[0].TotalVirtual;
            return Json(new { l_GEND_MED_X_TIPO_CENTRO_MED = l_GEND_MED_X_TIPO_CENTRO_MED, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult MedicoXTipoCentroMedico(string Index = "")
        {
            T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED();
            o_GEND_MED_X_TIPO_CENTRO_MED.XID_MED_X_TIPO_CENTRO_MED = Index;

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_GEND_MED_X_TIPO_CENTRO_MED = new T_GEND_MED_X_TIPO_CENTRO_MED_LN().Prd_Det_Medico_X_Tipo_Centro_Medico(o_GEND_MED_X_TIPO_CENTRO_MED);

            o_GEND_MED_X_TIPO_CENTRO_MED.l_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_select_centro_medico();
            o_GEND_MED_X_TIPO_CENTRO_MED.l_MAE_MEDICO = new T_MAE_MEDICO_LN().Prd_Select_Medico();
            o_GEND_MED_X_TIPO_CENTRO_MED.l_MAE_TIPO_MEDICO = new T_MAE_TIPO_MEDICO_LN().Prd_Select_Tipo_Medico();
            o_GEND_MED_X_TIPO_CENTRO_MED.l_GENM_USUARIO = new T_GENM_FICHA_EXAMEN_LN().Prd_Lista_Usuarios_Medicos();

            return PartialView("_EditarMedicoXTipoCentroMedico", o_GEND_MED_X_TIPO_CENTRO_MED);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveMedicoXTipoCentroMedico(T_GEND_MED_X_TIPO_CENTRO_MED objMedicoXTipoCentroMedico)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(objMedicoXTipoCentroMedico.XID_MED_X_TIPO_CENTRO_MED).Trim().Equals(string.Empty))
                {
                    objMedicoXTipoCentroMedico.FEC_REG = Variables.FechaHoy;
                    objMedicoXTipoCentroMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_MED_X_TIPO_CENTRO_MED_LN().Prd_Insertar_Medico_X_Tipo_Centro_Medico(objMedicoXTipoCentroMedico);

                    if (Convert.ToInt32(result["Id_Medico_Evaluador"]) != 0)
                        SaveArchivoFisico((byte[])result["Firma"], Convert.ToString(result["Id_Medico_Evaluador"]), out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message);
                }
                else
                {
                    objMedicoXTipoCentroMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objMedicoXTipoCentroMedico.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_MED_X_TIPO_CENTRO_MED_LN().Prd_Actualizar_Medico_X_Tipo_Centro_Medico(objMedicoXTipoCentroMedico);

                    if (Convert.ToInt32(result["Id_Medico_Evaluador"]) != 0)
                        SaveArchivoFisico((byte[])result["Firma"], Convert.ToString(result["Id_Medico_Evaluador"]), out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message);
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
        public bool SaveArchivoFisico(byte[] Firma, string Id_Medico_Evaluador, out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_firmas_medicos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaDoctor"];

                if (Firma == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string RutaDocumento = @"\\" + server + @"\" + carpeta_firmas_medicos;
                    string ExtensionDocumento = ".jpg";
                    string NombreArchivo = Id_Medico_Evaluador + ExtensionDocumento;

                    if (!System.IO.Directory.Exists(RutaDocumento))
                        System.IO.Directory.CreateDirectory(RutaDocumento);

                    RutaDocumento = Path.Combine(RutaDocumento, NombreArchivo);

                    if (!System.IO.File.Exists(RutaDocumento))
                        System.IO.File.WriteAllBytes(RutaDocumento, Firma);
                    else
                    {
                        System.IO.File.Delete(RutaDocumento);
                        System.IO.File.WriteAllBytes(RutaDocumento, Firma);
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
                return false;
            }
        }
    }
}

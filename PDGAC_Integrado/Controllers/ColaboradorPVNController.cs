using Entidades;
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
    public class ColaboradorPVNController : Controller
    {
        //
        // GET: /ColaboradorPVN/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult ListarConceptoPagoOnline(string RAZON_SOCIAL, int page = 0, int pageSize = 10)
        {
            int id_usuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_PERMISO_VUELO_AUT_LN().prd_pag_bandeja_colaboradorPVN(id_usuario,RAZON_SOCIAL, page, pageSize);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AtenderPVN(string XID_PERMISO_VUELO = "", string XID_DERIVACION_PERMISO_AUT="")
        {
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = XID_PERMISO_VUELO;
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_DERIVACION_PERMISO_AUT = XID_DERIVACION_PERMISO_AUT;

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_MSELECT_DERIVACION_PERMISO_AUT(o_GENM_DERIVACION_PERMISO_AUT_FINAL);


            ViewBag.OBSERVACION = o_GENM_DERIVACION_PERMISO_AUT_FINAL.OBSERVACION.ToString();
            ViewBag.Fecha_Deriva = o_GENM_DERIVACION_PERMISO_AUT_FINAL.FEC_REG.ToString("dd/MM/yyyy hh:mm:ss tt");
            ViewBag.USUARIO_SOLICITA = o_GENM_DERIVACION_PERMISO_AUT_FINAL.USUARIO_SOLICITA.ToString();

            ViewBag.Fecha_Respuesta = Variables.FechaHoy.ToString("dd/MM/yyyy");

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.OBSERVACION = "";

            return PartialView("_AtenderPVN", o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }

        [UserSystemAttribute]
        public JsonResult SaveEvaluacion(T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion, HttpPostedFileBase Documento_Adjunto)
        {
            o_Genm_Atencion.FEC_ACT = DateTime.Now;
            o_Genm_Atencion.FEC_REG = DateTime.Now;

            T_GENM_ARCHIVO_EVALUACION_AUT o_GENM_ARCHIVO_EVALUACION_AUT = null;

            var valido = TryUpdateModel<T_GEND_HDERIVACION_PERMISO_AUT>(o_Genm_Atencion);
            var archivo = Documento_Adjunto == null? false : true;

            Dictionary<string, object> result_archivo = new Dictionary<string, object>();
            Dictionary<string, object> lista_archivo = new Dictionary<string, object>();

            Dictionary<string, object> result_colaboracion = new Dictionary<string, object>();
            Dictionary<string, object> lista_colaboracion = new Dictionary<string, object>();

            if (!archivo)
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Debe Adjuntar el documento");
            }
            
            if (valido)
            {
                try
                {
                    string message = "";
                    string Nombre_Archivo = "";

                    //GRADAR EVALUACION

                    o_Genm_Atencion.FEC_REG = Variables.FechaHoy;
                    o_Genm_Atencion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Genm_Atencion.FLG_ESTADO = true;
                    result_colaboracion = new T_GEND_HDERIVACION_PERMISO_AUT_LN().PRD_INSERTA_COLABORACION(o_Genm_Atencion);

                    if (!Convert.ToBoolean(result_colaboracion["flag"]))
                    {
                        lista_colaboracion.Add("*", result_colaboracion["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista_colaboracion
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //OBTENEMOS LA CABECERA DEL ARCHIVO
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = o_Genm_Atencion.XID_PERMISO_VUELO;
                        o_BETramitePVN = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_BETramitePVN);

                        //ADJUNTAR ARCHIVO
                        if (archivo)
                        {
                            if (_SaveArchivoFisico(Documento_Adjunto, o_Genm_Atencion, o_BETramitePVN, out message, out Nombre_Archivo))
                            {
                                o_GENM_ARCHIVO_EVALUACION_AUT = new T_GENM_ARCHIVO_EVALUACION_AUT();
                                o_GENM_ARCHIVO_EVALUACION_AUT.FEC_REG = Variables.FechaHoy;
                                o_GENM_ARCHIVO_EVALUACION_AUT.FLG_ESTADO = true;
                                o_GENM_ARCHIVO_EVALUACION_AUT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_GENM_ARCHIVO_EVALUACION_AUT.DESC_FILE = Nombre_Archivo;
                                o_GENM_ARCHIVO_EVALUACION_AUT.NOMBRE_ARCHIVO = Documento_Adjunto.FileName;
                                o_GENM_ARCHIVO_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT = result_colaboracion["Id_hderivacion_Permiso_AUT"].ToString();

                                result_archivo = new T_GENM_ARCHIVO_EVALUACION_AUT_LN().PRD_INSERTA_FILE_COLABORACION(o_GENM_ARCHIVO_EVALUACION_AUT);

                                if (!Convert.ToBoolean(result_archivo["flag"]))
                                {
                                    //ELIMINAMOS ARCHIVO
                                    _DeleteArchivoFisicos(message);

                                    //ELIMINAMOS COLABORACION
                                    o_Genm_Atencion.XID_HDERIVACION_PERMISO_AUT = result_colaboracion["Id_hderivacion_Permiso_AUT"].ToString();
                                    result_colaboracion = new T_GEND_HDERIVACION_PERMISO_AUT_LN().PRD_DELETE_COLABORACION(o_Genm_Atencion);

                                    //MOSATRAMOS EL ERROR
                                    lista_archivo.Add("*", result_archivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista_archivo
                                    }, JsonRequestBehavior.AllowGet);
                                }
                                
                            }
                            else
                            {
                                lista_archivo.Add("*", message);
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista_archivo
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                    lista_archivo.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista_archivo
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool _SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion, BETramitePVN o_BETramitePVN, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta = "";
                if (o_BETramitePVN.ID_TIPO_AMBITO==1)
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesColaboracionAutNac"];
                else
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesColaboracionAutInt"];

                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + carpeta;

                string FileName = "DGAC$" + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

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


    }
}

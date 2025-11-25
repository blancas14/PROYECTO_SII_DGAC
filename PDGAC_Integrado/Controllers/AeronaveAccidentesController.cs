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
    public class AeronaveAccidentesController : Controller
    {
        //
        // GET: /AeronaveAccidentes/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

            ComboTipoAeronavePA();

            ComboTipoServicioPA();

            ComboEstadoAeronavePA();

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_empresas_nacional();


            return View(l_GENM_CONSULBANDEJAEMPRESA);
        }


        private void ComboTipoAeronavePA()
        {
            List<T_MAE_TIPO_AERONAVE_PA> tipoaeronavepa = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.Listatipoaeronavepa = tipoaeronavepa;
        }

        private void ComboTipoServicioPA()
        {
            List<T_MAE_TIPO_SERVICIO_PA> tiposerviciopa = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();
            ViewBag.Listatiposerviciopa = tiposerviciopa;
        }

        private void ComboEstadoAeronavePA()
        {
            List<T_MAE_ESTADO_AERONAVE_PA> estadoaeronave = new T_MAE_ESTADO_AERONAVE_PA_LN().prd_select_estado_aeronave_pa();
            ViewBag.Listaestadoaeronave = estadoaeronave;
        }

        [UserSystemAttribute]
        public ActionResult ListaAccidentes(string xid_aeronave_pa, string contregistro, string xbandeja)
        {
            T_GEND_ACCIDENTES_AEREO_PA o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();

            o_TGEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA=xid_aeronave_pa;
            o_TGEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(contregistro);

            o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA_LN().prd_Cabecera_Accidente(xbandeja, xid_aeronave_pa, contregistro);



            return PartialView("_ListaAccidentes", o_TGEND_ACCIDENTES_AEREO_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetListaAccidentes (string xid_aeronave_pa, string contregistro , int page = 0, int pageSize = 10)
        {
            List<T_GEND_ACCIDENTES_AEREO_PA> l_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA_LN().Prd_SelPag_Accidentes_Aeronave(xid_aeronave_pa, contregistro, page, pageSize);

            pageSize = l_TGEND_ACCIDENTES_AEREO_PA.Count == 0 ? 0 : l_TGEND_ACCIDENTES_AEREO_PA[0].TotalVirtual;

            return Json(new { l_TGEND_ACCIDENTES_AEREO_PA = l_TGEND_ACCIDENTES_AEREO_PA, pageSize = pageSize });
        }

        public ActionResult AddAcidente(string xid_aeronave_pa="", string contregistro="", int corre=0, string xid_accidente_aereo_pa="")
        {
            T_GEND_ACCIDENTES_AEREO_PA o_TGEND_ACCIDENTES_AEREO_PA = null;



            if (DataUtil.NullString(xid_accidente_aereo_pa).Trim().Equals(string.Empty))
            {
                o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                o_TGEND_ACCIDENTES_AEREO_PA.XID_ACCIDENTE_AEREO_PA = xid_accidente_aereo_pa;
                o_TGEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA = xid_aeronave_pa;
                o_TGEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(contregistro);
                o_TGEND_ACCIDENTES_AEREO_PA.CORRE = corre;
                o_TGEND_ACCIDENTES_AEREO_PA.FLG_ESTADO = true;

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarAerodromo = new List<T_MAE_AERODROMO>();


                o_TGEND_ACCIDENTES_AEREO_PA.FEC_INFORME = DateTime.Now.ToString();
                o_TGEND_ACCIDENTES_AEREO_PA.FEC_FINAL = DateTime.Now.ToString();
                o_TGEND_ACCIDENTES_AEREO_PA.FEC_ACCIDENTE = DateTime.Now;

                o_TGEND_ACCIDENTES_AEREO_PA.FLG_MIGRADO = 0;

            }
            else
            {
                o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                o_TGEND_ACCIDENTES_AEREO_PA.XID_ACCIDENTE_AEREO_PA = xid_accidente_aereo_pa;
                o_TGEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA = xid_aeronave_pa;
                o_TGEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(contregistro);
                o_TGEND_ACCIDENTES_AEREO_PA.CORRE = corre;
                o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA_LN().prd_detalle_Accidente(o_TGEND_ACCIDENTES_AEREO_PA);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_TGEND_ACCIDENTES_AEREO_PA.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_TGEND_ACCIDENTES_AEREO_PA.XPROVINCIA);

                T_GENM_AERONAVE_PA OBJ = new T_GENM_AERONAVE_PA();

                OBJ.XAERONAVE_PA = o_TGEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA;

                OBJ = new T_GENM_DATOS_INSPECCION_PA_LN().prd_Get_InfoHistorica_Aeronave(OBJ);
                ViewBag.InformacionEmpresa = OBJ.MATRICULA + " - " + OBJ.RAZON_SOCIAL;


                

            }

            LlenarMaestras();

            return PartialView("_RegistroAccidente", o_TGEND_ACCIDENTES_AEREO_PA);
        }

        public void LlenarMaestras()
        {
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaTipoAccidente = new T_MAE_TIPO_ACCIDENTE_LN().prd_lista_TipoAccidente();
            ViewBag.ListaInspector1 = new T_GENM_INSPECTOR_PA_LN().prd_lista_Inspectores();
            ViewBag.ListaInspector2 = new T_GENM_INSPECTOR_PA_LN().prd_lista_Inspectores();


            ViewBag.ListaInspectorPA1 = new T_GENM_INSPECTOR_PA_LN().prd_lista_Inspectores2();
            ViewBag.ListaInspectorPA2 = new T_GENM_INSPECTOR_PA_LN().prd_lista_Inspectores2();

            ViewBag.ListaTipoDanio = new T_MAE_TIPO_DANIO_LN().prd_lista_TIpoDanio();
            ViewBag.ListaLugarTramo = new T_MAE_LUGAR_TRAMO_LN().prd_select_lugar_tramo();

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ViewPais(string XPAIS)
        {

            bool respuesta;
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try{
                int id_pais = Convert.ToInt16(CShrapEncryption.DecryptString(XPAIS, VariablesWeb.AuthKey));

                int eva_id_pais = Convert.ToInt16(EnumPais.Peru);

                if (id_pais == eva_id_pais)
                {
                    respuesta = true;
                }
                else
                {
                    respuesta = false;
                }
            }catch(Exception ex)
            {
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = respuesta,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
            

        }


        public JsonResult SaveAccidente(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    objAcidentesAereo.FEC_REG = DateTime.Now;
                    objAcidentesAereo.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objAcidentesAereo.XID_ACCIDENTE_AEREO_PA).Trim().Equals(string.Empty))
                    {
                        objAcidentesAereo.FEC_REG = Variables.FechaHoy;
                        objAcidentesAereo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAcidentesAereo.FLG_ESTADO = true;
                        result = new T_GEND_ACCIDENTES_AEREO_PA_LN().prd_inserta_AccidenteAereo(objAcidentesAereo);
                    }
                    else
                    {
                        objAcidentesAereo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAcidentesAereo.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_ACCIDENTES_AEREO_PA_LN().prd_actualizar_AccidenteAereo(objAcidentesAereo);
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

        [UserSystemAttribute]
        public ActionResult AdjuntarFile(string xid_accidente_aereo)
        {
            T_GEND_ADJUNTO_ACCIDENTE o_TGEND_ACCIDENTES_AEREO_PA = new T_GEND_ADJUNTO_ACCIDENTE();

            o_TGEND_ACCIDENTES_AEREO_PA.XID_ACCIDENTE_AEREO_PA = xid_accidente_aereo;

            return PartialView("_AdjuntarFile", o_TGEND_ACCIDENTES_AEREO_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaAdjuntos(string xid_accidente_aereo, int page = 0, int pageSize = 10)
        {
            List<T_GEND_ADJUNTO_ACCIDENTE> l_GEND_ADJUNTO_ACCIDENTE = new T_GEND_ADJUNTO_ACCIDENTE_LN().prd_select_adjuntos_expediente(xid_accidente_aereo, page, pageSize);

            pageSize = l_GEND_ADJUNTO_ACCIDENTE.Count == 0 ? 0 : l_GEND_ADJUNTO_ACCIDENTE[0].TotalVirtual;

            return Json(new { l_GEND_ADJUNTO_ACCIDENTE = l_GEND_ADJUNTO_ACCIDENTE, pageSize = pageSize });
        }

        [UserSystem]
        public JsonResult SaveAdjunto(T_GEND_ADJUNTO_ACCIDENTE o_GEND_ADJUNTO_ACCIDENTE, HttpPostedFileBase Documento_Adjunto)
        {
            o_GEND_ADJUNTO_ACCIDENTE.FEC_ACT = DateTime.Now;
            o_GEND_ADJUNTO_ACCIDENTE.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GEND_ADJUNTO_ACCIDENTE>(o_GEND_ADJUNTO_ACCIDENTE);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto != null && valido)
            {
                if (Documento_Adjunto.ContentType == "application/pdf" || Documento_Adjunto.ContentType == "image/jpeg" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    valido = true;
                }
                else
                {
                    valido = false;
                    ModelState.AddModelError("NOM_FILE", "Solo se permite guardar archivos : <b>.pdf, .jpg, .docx, .xlsx</b>");
                }
            }
            else if (Documento_Adjunto == null || !valido)
            {
                valido = false;
                ModelState.AddModelError("NOM_FILE", "Debe Ingresar Todos los Datos Solicitados");
            }
            

            if (valido)
            {
                try
                {
                    string message = "";
                    string ruta_adjunto = "";

                    if (SaveArchivoFisico(Documento_Adjunto, o_GEND_ADJUNTO_ACCIDENTE, out message, out ruta_adjunto))
                    {
                        if (DataUtil.NullString(o_GEND_ADJUNTO_ACCIDENTE.XID_ACCIDENTE_AEREO_PA).Trim().Length > 0)
                        {
                            o_GEND_ADJUNTO_ACCIDENTE.FEC_REG = Variables.FechaHoy;
                            o_GEND_ADJUNTO_ACCIDENTE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_ADJUNTO_ACCIDENTE.NOM_FILE = message;
                            result = new T_GEND_ADJUNTO_ACCIDENTE_LN().prd_inserta_documento(o_GEND_ADJUNTO_ACCIDENTE);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(ruta_adjunto);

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

            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, T_GEND_ADJUNTO_ACCIDENTE o_GEND_ADJUNTO_ACCIDENTE, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto_Pa = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoPA"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta_Adjunto_Pa;

                string extension_Foto = Path.GetExtension(Documento_Adjunto.FileName);

                string NombreArchivopdf = DateTime.Now.ToString("yyyyMMddhhmmss") + "_"
                                        + CShrapEncryption.DecryptString(o_GEND_ADJUNTO_ACCIDENTE.XID_ACCIDENTE_AEREO_PA, VariablesWeb.AuthKey)
                                        + extension_Foto;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Documento_Adjunto.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    ruta_adjunto = "La ubiccion ya esta ocupada";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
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

        [UserSystemAttribute]
        public ActionResult DownloadDocumento(string xid_adjunto)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoPA"];

            var o_Documento = new T_GEND_ADJUNTO_ACCIDENTE();
            o_Documento.XID_ADJUNTO_ACCIDENTE = xid_adjunto;
            o_Documento = new T_GEND_ADJUNTO_ACCIDENTE_LN().prd_detalle_documento(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_notificacion
                + @"\" + o_Documento.NOM_FILE;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            string path_file = Path.GetExtension(o_Documento.NOM_FILE);
            string aplication_path = "";
            if (path_file.ToString().Equals(".jpg"))
            {
                aplication_path = "image/jpeg";
            }
            else if (path_file.ToString().Equals(".pdf"))
            {
                aplication_path = "application/pdf";
            }
            else if (path_file.ToString().Equals(".docx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            else if (path_file.ToString().Equals(".xlsx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            return File(Ruta_Documento, aplication_path);

        }

        [UserSystem]
        public JsonResult RemoveAdjunto(string xid_adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_ADJUNTO_ACCIDENTE objAdjunto = new T_GEND_ADJUNTO_ACCIDENTE();

                objAdjunto.XID_ADJUNTO_ACCIDENTE = xid_adjunto;
                objAdjunto.FEC_ACT = DateTime.Now;
                objAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GEND_ADJUNTO_ACCIDENTE_LN().prd_elimina_Adjunto(objAdjunto);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

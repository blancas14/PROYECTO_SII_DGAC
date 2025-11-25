using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using System.Configuration;
using PDGAC_Integrado.Helper;
using DocumentFormat.OpenXml.Office.Word;

namespace PDGAC_Integrado.Controllers
{
    public class PvEmisionPermisoAdminController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ListaPvEmisionPermisoAdmin(string In_Correlativo = "", string In_Operador_Nombre_Razon = "", int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_EMISION_PERMIS_VUELO> l_Lista_Permisos = new List<T_GENM_PV_EMISION_PERMIS_VUELO>();
            l_Lista_Permisos = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Pag_Emision_Permiso_Admin(In_Correlativo, In_Operador_Nombre_Razon, page, pageSize);
            pageSize = l_Lista_Permisos.Count == 0 ? 0 : l_Lista_Permisos[0].TotalVirtual;
            return Json(new { l_Lista = l_Lista_Permisos, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Registrar(string Index = "")
        {
            T_GENM_PV_EMISION_PERMIS_VUELO o_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO();
            o_PV_EMISION_PERMIS_VUELO.ID_PV_EMISION_PERMIS_VUELO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Datos(o_PV_EMISION_PERMIS_VUELO.ID_PV_EMISION_PERMIS_VUELO);
            o_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_TIPO_AMBITO = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            o_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_AERONAVE.L_GENM_FABRICANTE_PA = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            o_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_AERONAVE.L_MAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_sel_modelo_tip_aeroanve();
            o_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_TRIPULANTE.L_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().Prd_Select_Tipo_Licencia_Prevalidacion();
            return View(o_PV_EMISION_PERMIS_VUELO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPermisoAmbito(String XID_PV_TIPO_AMBITO)
        {
            List<T_GENM_PV_PERMISO_AMBITO> l_PermisoAmbito = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Select_Permiso_Ambito(XID_PV_TIPO_AMBITO, "0");
            return Json(new { l_PermisoAmbito = l_PermisoAmbito }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotivoVueloXPermisoAmbito(String XID_PV_PERMISO_AMBITO)
        {
            List<T_GEND_PV_MOT_VUE_X_PER_AMB> l_MotVueXPerAmb = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Obtener_Motivo_Permiso_WCF(XID_PV_PERMISO_AMBITO);
            return Json(new { l_MotVueXPerAmb = l_MotVueXPerAmb }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetAeronave(string MATRICULA)
        {
            var o_GEND_PV_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE_LN().Prd_Obtener_Info_Aeronave(MATRICULA);
            return Json(new { Rpta = (o_GEND_PV_AERONAVE != null), Aeronave = o_GEND_PV_AERONAVE }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetTripulanteLicencia(string XID_PAIS_EMISION, string XID_TIPO_LICENCIA, string NUMERO_LICENCIA)
        {
            var o_GEND_PV_TRIPULANTE = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(XID_PAIS_EMISION, XID_TIPO_LICENCIA, NUMERO_LICENCIA);
            return Json(new { Rpta = (o_GEND_PV_TRIPULANTE != null), Tripulante = o_GEND_PV_TRIPULANTE }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetPermisoVuelo(string CORRELATIVO)
        {
            var o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_PV_Admin(CORRELATIVO);
            return Json(new { Rpta = DataUtil.StringToBool(o_GENM_PV_SOLICITUD_PERMISO.OUT_FLG_RESULT) , o_GENM_PV_SOLICITUD_PERMISO = o_GENM_PV_SOLICITUD_PERMISO }, JsonRequestBehavior.AllowGet);
        }

        //A IMPLEMENTAR EN ACTUALIZACION
        //[AjaxOnly]
        //public ActionResult AjaxGetTripulanteNombre(string NOMBRE, string APELLIDO_PATERNO, string APELLIDO_MATERNO)
        //{
        //    var o_GEND_PV_TRIPULANTE = new T_GENM_PV_PREVALIDAR_TRIPU_LN().Prd_Obtener_Info_Tripulante_Por_Nombre(NOMBRE, APELLIDO_PATERNO, APELLIDO_MATERNO);
        //    return Json(new { Rpta = (o_GEND_PV_TRIPULANTE != null), Tripulante = o_GEND_PV_TRIPULANTE }, JsonRequestBehavior.AllowGet);
        //}

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveEmisionPermiso(T_GENM_PV_EMISION_PERMIS_VUELO O_GENM_PV_EMISION_PERMIS_VUELO)
        {
            string idPV1 = "", idPV2 = "", rutaArchivoFisico = "", rutaArchivoFisicoPrimerPermiso = "";
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_emision1 = new Dictionary<string, object>();
            Dictionary<string, object> result_emision2 = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> listaDeControl = new Dictionary<string, object>();
            StringBuilder message_success = new StringBuilder();
            DateTime fechaEntrada = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO.Min(r => DateTime.Parse(r.FECHA_ENTRADA));
            DateTime fechaSalida = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO.Max(r => DateTime.Parse(r.FECHA_SALIDA));
            O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO = DataUtil.DateToStrDMY(fechaEntrada);
            O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN = DataUtil.DateToStrDMY(fechaSalida);
            O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.CANT_DIAS_OPERACION = (fechaSalida - fechaEntrada).Days + 1;

            try
            {
                if (string.IsNullOrEmpty(O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO))
                {
                    O_GENM_PV_EMISION_PERMIS_VUELO.FEC_REG = Variables.FechaHoy;
                    O_GENM_PV_EMISION_PERMIS_VUELO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insertar_Emision_Permiso_Admin(O_GENM_PV_EMISION_PERMIS_VUELO);                    
                }
                else
                {
                    O_GENM_PV_EMISION_PERMIS_VUELO.FEC_ACT= Variables.FechaHoy;
                    O_GENM_PV_EMISION_PERMIS_VUELO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }
                else 
                {
                    O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(result["OUT_ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                    //O_PV_EMISION_PERMISO_VUELO.O_GENM_PV_SOLICITUD_PERMISO.CONT_SOLICITUD_PERMISO = DataUtil.ObjectToInt32(result["OUT_CONT_SOLICITUD_PERMISO"]);
                    O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_SOLICITUD_PERMISO = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO;
                    O_GENM_PV_EMISION_PERMIS_VUELO.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(result["OUT_CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                    O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO);
                    O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO;
                    O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN;
                    O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_EMISION = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO;
                    O_GENM_PV_EMISION_PERMIS_VUELO.CORREO_PARA = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL;
                    O_GENM_PV_EMISION_PERMIS_VUELO.CORREO_CC = (O_GENM_PV_EMISION_PERMIS_VUELO.TIPO_CODIGO == "PVO" || O_GENM_PV_EMISION_PERMIS_VUELO.TIPO_CODIGO == "PVI") ? ConfigurationManager.AppSettings["EmailToPVI"].ToString() : ConfigurationManager.AppSettings["EmailToPVN"].ToString();
                    O_GENM_PV_EMISION_PERMIS_VUELO.CORREO_CC += "," + ConfigurationManager.AppSettings["CorreoDestinoPVI"].ToString();
                    O_GENM_PV_EMISION_PERMIS_VUELO.OBSERVACION_EMISION = "SIIDGAC";
                    T_GENM_PV_SOLICITUD_PERMISO O_GENM_PV_SOLICITUD_PERMISO = O_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO;

                    try
                    {
                        if (O_GENM_PV_EMISION_PERMIS_VUELO.FLG_ACTUALIZACION)
                        {
                            result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Actualizacion_PV(O_GENM_PV_EMISION_PERMIS_VUELO);

                            if (!Convert.ToBoolean(result_emision1["flag"]))
                            {
                                lista.Add("*", result_emision1["message"].ToString());
                                return Json(new
                                {
                                    Rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                O_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(O_GENM_PV_EMISION_PERMIS_VUELO);
                                O_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                O_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                idPV1 = O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                if (!GenerarReporte(O_GENM_PV_SOLICITUD_PERMISO, O_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                    throw new Exception("Error al intentar generar el permiso de vuelo en el servidor de Reportes.");
                                else
                                    message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString());
                            }
                        }
                        else
                        {
                            int cantPermiso = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year == Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN).Year ? 1 : 2;

                            if (cantPermiso == 1)
                            {
                                O_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                                result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(O_GENM_PV_EMISION_PERMIS_VUELO);

                                if (!Convert.ToBoolean(result_emision1["flag"]))
                                {
                                    listaDeControl.Add("*", result_emision1["message"].ToString());
                                    return Json(new
                                    {
                                        Rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    
                                    O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                    O_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(O_GENM_PV_EMISION_PERMIS_VUELO);
                                    O_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                    O_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                    idPV1 = O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                    if (!GenerarReporte(O_GENM_PV_SOLICITUD_PERMISO, O_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                        throw new Exception("Error al intentar generar el permiso de vuelo en el servidor de Reportes.");                                    
                                    else
                                        message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString());
                                }
                            }
                            else
                            {
                                DateTime fechaInicio = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO);
                                DateTime fechaFin = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN);
                                DateTime primerDiaSiguienteAnio = new DateTime(fechaFin.Year, 1, 1);
                                DateTime ultimoDiaAnioActual = new DateTime(fechaInicio.Year, 12, 31);

                                O_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                                O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN = ultimoDiaAnioActual.ToShortDateString();
                                result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(O_GENM_PV_EMISION_PERMIS_VUELO);

                                if (!Convert.ToBoolean(result_emision1["flag"]))
                                {
                                    new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solicitud_Y_Permiso_Admin_PV(result["OUT_ID_PV_SOLICITUD_PERMISO"].ToString());
                                    lista.Add("*", result_emision1["message"].ToString());
                                    return Json(new
                                    {
                                        Rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO = primerDiaSiguienteAnio.ToShortDateString();
                                    O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN = fechaFin.ToShortDateString(); ;
                                    O_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(O_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                                    result_emision2 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(O_GENM_PV_EMISION_PERMIS_VUELO);

                                    if (!Convert.ToBoolean(result_emision2["flag"]))
                                    {
                                        new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solicitud_Y_Permiso_Admin_PV(result["OUT_ID_PV_SOLICITUD_PERMISO"].ToString());
                                        lista.Add("*", result_emision2["message"].ToString());
                                        return Json(new
                                        {
                                            Rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }
                                    else
                                    {
                                        O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                        O_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(O_GENM_PV_EMISION_PERMIS_VUELO);
                                        O_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                        O_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                        idPV1 = O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                        if (!GenerarReporte(O_GENM_PV_SOLICITUD_PERMISO, O_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                        {
                                            EliminarRegistroPorErrorEnFlujo(O_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                                            O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision2["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                            new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solo_Emision_PV(O_GENM_PV_EMISION_PERMIS_VUELO);
                                        }
                                        else
                                        {
                                            rutaArchivoFisicoPrimerPermiso = rutaArchivoFisico;
                                            O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision2["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                            O_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(O_GENM_PV_EMISION_PERMIS_VUELO);
                                            O_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                            O_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                            idPV2 = O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                            if (!GenerarReporte(O_GENM_PV_SOLICITUD_PERMISO, O_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                            {
                                                EliminarRegistroPorErrorEnFlujo(O_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                                                O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solo_Emision_PV(O_GENM_PV_EMISION_PERMIS_VUELO);
                                                _DeleteArchivoFisicos(rutaArchivoFisicoPrimerPermiso);
                                                new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Remove_File_Emision_Pv(O_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO, 1);
                                            }
                                            else
                                                message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString(), result_emision2["message"].ToString(), result_emision2["CORRELATIVO"].ToString());
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (result.ContainsKey("flag") && Convert.ToBoolean(result["flag"]))
                            new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solicitud_Y_Permiso_Admin_PV(result["OUT_ID_PV_SOLICITUD_PERMISO"].ToString());

                        EliminarRegistroPorErrorEnFlujo(O_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                        lista.Add("*", ex.Message);
                        return Json(new
                        {
                            Rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new
                    {
                        Rpta = true,
                        errores = Utiles.GetErrorsFromModelState(ModelState),
                        message = message_success.ToString(),
                        XID_PV_SOLICITUD_PERMISO = O_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO,
                        XID_PV_EMISION_PERMIS_VUELO = idPV1,
                        XCONT_PERMISO_PVI = idPV2,
                        //XID_FILE_EMISION_PV = o_GEND_FILE_EMISION_PV.XID_FILE_EMISION_PV

                    }, JsonRequestBehavior.AllowGet);
                }
                //return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                lista.Add("*", ex.Message);
                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        public bool GenerarReporte(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO, T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, out Dictionary<string, object> listaDeControl, out string rutaArchivoFisico)
        {
            rutaArchivoFisico = "";
            Dictionary<string, object> result_file_permiso = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string Reporte = CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey);

            BEReporte beReporte = new BEReporte();
            beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptPermisoVuelo.rdl";
            beReporte.RUTA_REPORTE = "";

            //Generamos los parametros
            List<BEParameter> lParameter = new List<BEParameter>();
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PV_EMISION_PERMIS_VUELO", Str_Value = Reporte });
            
            try
            {
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");
            }
            catch (Exception ex)
            {
                string message = "Ocurrió un problema al tratar de generar el reporte: " + ex.Message;
                lista.Add("RESULTADO_GENERANDO_ARCHIVO_SERVIDOR_REPORTE", false);
                lista.Add("MENSAJE_RESULTADO_GENERANDO_ARCHIVO_SERVIDOR_REPORTE", message);
                listaDeControl = lista;
                return false;
            }            

            if (_SaveArchivoEmisionPVFisico(beReporte.REPORTE, o_GENM_EMISION_PERMIS_VUELO_PV, Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey)), out string message_Permiso, out string Nombre_Archivo_Permiso, out string Ruta_Permiso))
            {
                lista.Add("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", true);
                lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", message_Permiso);
                T_GEND_PV_FILE_EMISION_PERMISO o_GEND_PV_FILE_EMISION_PERMISO = new T_GEND_PV_FILE_EMISION_PERMISO();
                o_GEND_PV_FILE_EMISION_PERMISO.XID_EMISION_PERMIS_VUELO_PV = o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO;
                o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_REFERENCIAL = Nombre_Archivo_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_FILE = Nombre_Archivo_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.RUTA_FILE = Ruta_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.FLG_ESTADO = true;
                o_GEND_PV_FILE_EMISION_PERMISO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GEND_PV_FILE_EMISION_PERMISO.FEC_REG = Variables.FechaHoy;
                rutaArchivoFisico = Ruta_Permiso;

                result_file_permiso = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Insert_File_Emision_Pv(o_GEND_PV_FILE_EMISION_PERMISO); 

                if (!Convert.ToBoolean(result_file_permiso["flag"]))
                {
                    lista.Add("RESULTADO_GUARDADO_ARCHIVO_BD", false);
                    lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_BD", result_file_permiso["message"].ToString());
                    listaDeControl = lista;
                    return false;
                }
                else
                {
                    lista.Add("RESULTADO_GUARDADO_ARCHIVO_BD", true);
                    lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_BD", result_file_permiso["message"].ToString());
                    string comentariosAdicionales = "";
                    StringBuilder Asunto = new StringBuilder();
                    StringBuilder Cuerpo = new StringBuilder();
                    StringBuilder Cuerpo_mail = new StringBuilder();
                    string asunto;

                    comentariosAdicionales = o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO;
                    o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA = o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA.Replace(",", ";");
                    o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC = o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC.Replace(",", ";");

                    //ASUNTO
                    Asunto.Append("PERMISO DE VUELO " + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO) + " GENERADO - DGAC");
                    //CUERPO
                    Cuerpo.Append("Buen día<br>");
                    if (!o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION)
                        Cuerpo.Append("Se informa que se ha generado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));
                    else
                        Cuerpo.Append("Se informa que se ha actualizado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));

                    asunto = Asunto.ToString();
                    Cuerpo_mail = Cuerpo;
                    Cuerpo_mail.Append("<br><br>" + comentariosAdicionales);

                    CCorreo mail = new CCorreo();
                    StringBuilder Pie = new StringBuilder();
                    Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");
                    Cuerpo_mail.Append(Pie.ToString());

                    if (Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString())))
                    {
                        //SEND MAIL
                        result_correo = mail.EnviarArchivoAdjunto_Aut(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA, o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC, asunto, Cuerpo_mail, Nombre_Archivo_Permiso, "", "", beReporte.REPORTE, false, null, false, null);

                        if (!Convert.ToBoolean(result_correo["flag"]))
                        {
                            lista.Add("RESULTADO_ENVIANDO_CORREO", false);
                            lista.Add("MENSAJE_RESULTADO_ENVIANDO_CORREO", result_correo["message"].ToString());
                            listaDeControl = lista;
                            return false;
                        }
                        else
                        {
                            lista.Add("RESULTADO_ENVIANDO_CORREO", true);
                            lista.Add("MENSAJE_RESULTADO_ENVIANDO_CORREO", result_correo["message"].ToString());
                            listaDeControl = lista;
                            return true;
                        }
                    }
                    else
                    {
                        //ESTE BLOQUE SE EJECUTA AL ESTAR EN EL SERVIDOR DE DESARROLLO
                        listaDeControl = lista;
                        return true;
                    }
                }
            }
            else
            {
                lista.Add("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", false);
                lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", message_Permiso);
                listaDeControl = lista;
                return false;
            }
        }

        [UserSystem]
        public bool _SaveArchivoEmisionPVFisico(byte[] REPORTE, T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, int ID_TIPO_AMBITO, out string message, out string Nombre_Archivo, out string ruta_Permiso)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string _Constancia = "";
                if (ID_TIPO_AMBITO == 1)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                if (ID_TIPO_AMBITO == 2)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];

                string Ruta_Documento =
                 @"\\" + server
               + @"\" + _Constancia;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string FileName;

                if (o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION)
                    FileName = "DGAC-" + o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO + "." + o_GENM_EMISION_PERMIS_VUELO_PV.NUM_ACTUALIZACION + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";
                else
                    FileName = "DGAC-" + o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";
                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                MemoryStream theMemStream = new MemoryStream(REPORTE);
                theMemStream.Write(REPORTE, 0, REPORTE.Length);

                FileStream file = new FileStream(Ruta_Documento, FileMode.Create, FileAccess.Write);
                theMemStream.WriteTo(file);
                file.Close();
                theMemStream.Close();

                ruta_Permiso = Ruta_Documento;
                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
                ruta_Permiso = "";
            }
            return false;
        }
        //2025
        [UserSystem]
        /*public ActionResult DownloadDocumento(string XID_PV_FILE_SOLICITUD_PERM)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFilePermisoVueloAutInt"];
                string Ruta = @"\\" + server + @"\" + path;

                T_GEND_PV_FILE_SOLICITUD_PERM Archivo = new T_GEND_PV_FILE_SOLICITUD_PERM();
                Archivo.XID_PV_FILE_SOLICITUD_PERM = XID_PV_FILE_SOLICITUD_PERM;
                Archivo = new T_GEND_PV_FILE_SOLICITUD_PERM_LN().Prd_Obtener_File_Solicitud_Permiso(Archivo);
                string ContentType = MimeMapping.GetMimeMapping(Archivo.NOMBRE_FILE);

                Ruta = Ruta + @"\" + Archivo.NOMBRE_FILE;

                if (System.IO.File.Exists(Ruta))
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(Ruta);
                    return File(Ruta, ContentType, Archivo.NOMBRE_FILE);
                }
                else
                {
                    if (SaveArchivoFisicoSolicitudContigencia(Archivo.NOMBRE_FILE, Archivo.PDF_CONTINGENCIA, out string message, out string ruta_adjunto))
                    {
                        Archivo.FEC_ACT = DateTime.Now;
                        Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Archivo.RUTA_FILE = ruta_adjunto;
                        new T_GEND_PV_FILE_SOLICITUD_PERM_LN().Prd_Actualizar_File_Solicitud_Permiso(Archivo);
                    }
                    return File(Archivo.PDF_CONTINGENCIA, ContentType, Archivo.NOMBRE_FILE);
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }*/

        private StringBuilder MostrarMensajeModalImpresionPermisoVuelo(string mensaje1 = "", string correlativo1 = "", string mensaje2 = null, string correlativo2 = null)
        {
            StringBuilder message_success = new StringBuilder();
            message_success.Append("<div class='row'>");
            message_success.Append("<div class='col-md-12' align='center'>");
            message_success.Append("<span class='fa fa-file-text-o fa-3x'></span><span class='text-success fa fa-check fa-3x'></span>");
            message_success.Append("<div>");
            message_success.Append("<div class='col-md-12'");
            if (string.IsNullOrEmpty(mensaje2) && string.IsNullOrEmpty(correlativo2))
                message_success.Append("<p><br>" + mensaje1 + " " + correlativo1 + "</p>");
            else
                message_success.Append("<p><br>" + mensaje2 + " " + correlativo1 + " y " + correlativo2 + "</p>");
            message_success.Append("<div>");
            message_success.Append("<div class='col-md-12'");
            message_success.Append("<p>¿Desea imprimir el permiso de vuelo?</p>");
            message_success.Append("<div>");
            message_success.Append("<div>");
            return message_success;
        }

        [UserSystemAttribute]
        private void EliminarRegistroPorErrorEnFlujo(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, Dictionary<string, object> listaDeControl, string rutaArchivoFisico)
        {
            if (listaDeControl.ContainsKey("RESULTADO_GENERANDO_ARCHIVO_SERVIDOR_REPORTE") && !Convert.ToBoolean(listaDeControl["RESULTADO_GENERANDO_ARCHIVO_SERVIDOR_REPORTE"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                throw new Exception("Error al intentar generar el permiso de vuelo en el servidor de Reportes.");
            }
            if (listaDeControl.ContainsKey("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR") && !Convert.ToBoolean(listaDeControl["RESULTADO_GUARDADO_ARCHIVO_SERVIDOR"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                throw new Exception("Error al intentar guardar el permiso de vuelo en el servidor de Archivos.");
            }
            if (listaDeControl.ContainsKey("RESULTADO_GUARDADO_ARCHIVO_BD") && !Convert.ToBoolean(listaDeControl["RESULTADO_GUARDADO_ARCHIVO_BD"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                _DeleteArchivoFisicos(rutaArchivoFisico);
                throw new Exception("Error al intentar guardar el permiso de vuelo en la Base de Datos.");
            }
            if (listaDeControl.ContainsKey("RESULTADO_ENVIANDO_CORREO") && !Convert.ToBoolean(listaDeControl["RESULTADO_ENVIANDO_CORREO"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                _DeleteArchivoFisicos(rutaArchivoFisico);
                new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Remove_File_Emision_Pv(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, 1);
                throw new Exception("Error al intentar enviar el permiso de vuelo a los correos destinatarios.");
            }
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

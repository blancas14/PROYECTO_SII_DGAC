using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class SuspensionPVController : baseController
    {
        //
        // GET: /SuspensionPV/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            ViewData["XCOORDINACION"] = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            // LlenarCombos();
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            int CONTA = l_MAE_TIPO_INSPECTOR_DS.Count();

            if (CONTA > 0)
            {
                ViewData["txtTipoInspectorCoor"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            }

            ViewBag.ListaInspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_pag_inspectores("", 1, 100);


            return View(o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoInspectorEmpCoordDS(string objInspector, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_pag_inspectores(objInspector, page, pageSize);

            pageSize = l_GENM_TIPO_INSPECTOR_EMP_COORD_DS.Count == 0 ? 0 : l_GENM_TIPO_INSPECTOR_EMP_COORD_DS[0].TotalVirtual;

            return Json(new { l_GENM_TIPO_INSPECTOR_EMP_COORD_DS = l_GENM_TIPO_INSPECTOR_EMP_COORD_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EditarSuspensionPV(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();

            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_det_inspectores(Index);

            ViewData["XTIPO_INSPECTOR_DS_"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            ViewData["XDESCRIPCION_"] = l_MAE_TIPO_INSPECTOR_DS[0].DESCRIPCION;
            ViewData["XINSPECTOR_"] = Index;

            ViewData["XNOMBREINSPECTOR_"] = l_GENM_INSPECTOR[0].XNOMBRECOMPLETO;

            return PartialView("EditarSuspensionPV", o_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        public ActionResult SuspensionPV(string Index = "")
        {
            T_GENM_SUSPENSION_PV_DS o_GENM_SUSPENSION_PV_DS = null;
            int Coordiancion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            ViewBag.CordinacionTecnica = Coordiancion_tecnica;



            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS();
                o_GENM_SUSPENSION_PV_DS.FLG_RESULT = "N";
                o_GENM_SUSPENSION_PV_DS.T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                o_GENM_SUSPENSION_PV_DS.T_GENM_GIRO = new List<T_GENM_GIRO>();
                o_GENM_SUSPENSION_PV_DS.T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                o_GENM_SUSPENSION_PV_DS.T_GENM_PLAN_VIGILANCIA_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_plan_vigi_general(Coordiancion_tecnica);
                //ViewBag.ListaTipoDocumentoBaja = new T_MAE_TIPO_DOCUMENTO_BAJA_LN().prd_sel_tipo_doc_baja();
            }
            else
            {
                o_GENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS();
                o_GENM_SUSPENSION_PV_DS.FLG_RESULT = "E";
                o_GENM_SUSPENSION_PV_DS.XID_SUSPENSION_PV_DS = Index;
                o_GENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_det_susp_pv(o_GENM_SUSPENSION_PV_DS);

                //ViewBag.ListaTipoDocumentoBaja = new T_MAE_TIPO_DOCUMENTO_BAJA_LN().prd_sel_tipo_doc_baja();
                
            }

            return PartialView("SuspensionPV", o_GENM_SUSPENSION_PV_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarSuspensionPVDS(string objINSPECTOR)
        {
            List<T_GENM_SUSPENSION_PV_DS> l_GENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_insp_susp_pv(objINSPECTOR);

            return Json(new { l_GENM_SUSPENSION_PV_DS = l_GENM_SUSPENSION_PV_DS });
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult ListarDetSuspensionPVDS(string objInspector, string objPersonaJuridica)
        {
            List<T_GENM_SUSPENSION_PV_DS> l_GENM_DET_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_det_insp_susp_pv(objInspector, objPersonaJuridica);

            return Json(new { l_GENM_DET_SUSPENSION_PV_DS = l_GENM_DET_SUSPENSION_PV_DS });
        }
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPlanVigilancia()
        {
            try
            {
                int Coordiancion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
                List<T_GENM_PLAN_VIGILANCIA_DS> l_T_GENM_PLAN_VIGILANCIA = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                l_T_GENM_PLAN_VIGILANCIA = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_plan_vigi_general(Coordiancion_tecnica);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PLAN_VIGILANCIA = l_T_GENM_PLAN_VIGILANCIA
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaPV(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_jur_vig_baja(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroPV(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_vig_baja(Id_Plan_Vigilancia, Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = l_T_GENM_GIRO
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabiliPV(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_hab_vig_baja(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = l_T_GENM_HABILITACION
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpGet]
        public ActionResult FileSuspension(string file = "")
        {

            T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_PV = null;

            if (file.Trim().Equals(string.Empty))
            {
                o_T_Gend_Archivo_Suspension_PV = new T_GEND_ARCHIVO_SUSPENSION_PV();

            }

            return PartialView("FileSuspension", o_T_Gend_Archivo_Suspension_PV);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveRegisSuspension(T_GENM_SUSPENSION_PV_DS RegisSuspension)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaRegSuspension = new Dictionary<string, object>();
            Dictionary<string, object> listaDetRegSuspension = new Dictionary<string, object>();
            Dictionary<string, object> listaActPV = new Dictionary<string, object>();


            RegisSuspension.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            RegisSuspension.FEC_REG = Variables.FechaHoy;
            RegisSuspension.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            RegisSuspension.FEC_ACT = Variables.FechaHoy;
            RegisSuspension.FLG_ESTADO = true;

            string saludo = "";
            var res = DateTime.Now.ToString("tt");
            
            int Coordiancion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
            if (res == "p.m.")
            {
                //saludo = "Buenas Tardes, este es un CORREO DE PRUEBA; POR FAVOR NO CONSIDERAR.";
                saludo = "Buenas Tardes,";
            }
            else
            {
                //saludo = "Buenos Días, este es un CORREO DE PRUEBA; POR FAVOR NO CONSIDERAR.";
                saludo = "Buenos Días,";
            }

            if (DataUtil.ObjectToStringTryParse(RegisSuspension.XID_SUSPENSION_PV_DS).Trim().Equals(string.Empty))
            {

                if (RegisSuspension.FLG_SUSPENSION == true)
                {
                    string[] ArrayIndex = RegisSuspension.XID_PERSONA_JURIDICA.Split('^');

                    RegisSuspension.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    RegisSuspension.XID_PERSONA_JURIDICA = ArrayIndex[0];
                }

                listaRegSuspension = new T_GENM_SUSPENSION_PV_DS_LN().prd_inserta_suspension_pv(RegisSuspension);

                string Id_Suspension_PV = listaRegSuspension["Id_Suspension_PV"].ToString().Trim();

                foreach (var objHabilitacion in RegisSuspension.XID_HABILITACION.Split(','))
                {
                    T_GEND_SUSPENSION_PV_DS T_Gend_Susp_PV = new T_GEND_SUSPENSION_PV_DS();

                    T_Gend_Susp_PV.XID_SUSPENSION_PV_DS = Id_Suspension_PV;
                    T_Gend_Susp_PV.XID_HABILITACION = objHabilitacion;
                    T_Gend_Susp_PV.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    T_Gend_Susp_PV.FEC_REG = Variables.FechaHoy;
                    T_Gend_Susp_PV.FLG_ESTADO = true;

                    listaDetRegSuspension = new T_GEND_SUSPENSION_PV_DS_LN().prd_inserta_det_suspension_pv(T_Gend_Susp_PV);

                    if (!Convert.ToBoolean(listaDetRegSuspension["flag"]))
                    {
                        listaError.Add("*", listaDetRegSuspension["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }

                }

                if ( Convert.ToInt32(CShrapEncryption.DecryptString(RegisSuspension.XID_TIPO_DOCUMENTO_BAJA, VariablesWeb.AuthKey)) == (int)EnumTipoDocuBajaDS.Susp_Tem )
                {
                    if (Convert.ToBoolean(listaRegSuspension["flag"]))
                    {
                        int mes = RegisSuspension.FECHA_SUSPENSION.Month;

                        string varHabilitacion = string.Empty;

                        foreach (var obj in RegisSuspension.XID_HABILITACION.Split(','))
                        {
                            varHabilitacion += CShrapEncryption.DecryptString(obj, VariablesWeb.AuthKey) + ",";
                        }

                        RegisSuspension.MES = mes;
                        RegisSuspension.XID_HABILITACION = varHabilitacion;

                        listaActPV = new T_GENM_SUSPENSION_PV_DS_LN().prd_actualiza_susp_plan_vigi(RegisSuspension);

                        if (Convert.ToBoolean(listaActPV["flag"]))
                        {

                            string ctx = Coordiancion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad ? "" + EnumCoordinacionTecnica.Aeronavegavilidad.ToString() + "" : "" + EnumCoordinacionTecnica.Operaciones.ToString() + "";

                            string title = "se le ha suspendido temporalmente el Plan de Vigilancia de la Coordinacion Tecnica de " + ctx + "";
                    
                            CCorreo mail = new CCorreo();
                            int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                            string NOMBRE_CORREO = new T_GENM_INSPECTOR_LN().prd_list_correo_suspension(IdCoordinacionTecnica).Where(p => p.ID_CARGO == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico).First().XNOMBRECOMPLETO;
                            string CARGO_CORREO = new T_GENM_INSPECTOR_LN().prd_list_correo_suspension(IdCoordinacionTecnica).Where(p => p.ID_CARGO == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico).First().DES_CARGO;

                            List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_email_susp();
                            StringBuilder strBodyMail = new T_GENM_SUSPENSION_PV_DS_LN().prd_correo_suspension_pv(Id_Suspension_PV, NOMBRE_CORREO, CARGO_CORREO, saludo, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, title);

                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "SUSPENSION TEMPORAL DEL PV", strBodyMail, "", "", "");

                        }

                    }
                }
                else
                {
                    string air = EnumCoordinacionTecnica.Aeronavegavilidad.ToString();
                    string ope = EnumCoordinacionTecnica.Operaciones.ToString();

                    string ctx = Coordiancion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad ? "" + EnumCoordinacionTecnica.Aeronavegavilidad.ToString() + "" : "" + EnumCoordinacionTecnica.Operaciones.ToString() + "";

                    string Subjects = Convert.ToInt32(CShrapEncryption.DecryptString(RegisSuspension.XID_TIPO_DOCUMENTO_BAJA, VariablesWeb.AuthKey)) == (int)EnumTipoDocuBajaDS.Reactiva_PV ? "REACTIVACION DEL PV" : "CANCELACION TOTAL";
                    string title = Convert.ToInt32(CShrapEncryption.DecryptString(RegisSuspension.XID_TIPO_DOCUMENTO_BAJA, VariablesWeb.AuthKey)) == (int)EnumTipoDocuBajaDS.Reactiva_PV ? "se le ha reactivado el Plan de Vigilancia de la Coordinacion Tecnica de " + ctx + "" : "se le ha suspendido definitivamente";
                    
                    CCorreo mail = new CCorreo();
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    string NOMBRE_CORREO = new T_GENM_INSPECTOR_LN().prd_list_correo_suspension(IdCoordinacionTecnica).Where(p => p.ID_CARGO == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico).First().XNOMBRECOMPLETO;
                    string CARGO_CORREO = new T_GENM_INSPECTOR_LN().prd_list_correo_suspension(IdCoordinacionTecnica).Where(p => p.ID_CARGO == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico).First().DES_CARGO;


                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_email_susp();
                    StringBuilder strBodyMail = new T_GENM_SUSPENSION_PV_DS_LN().prd_correo_suspension_pv(Id_Suspension_PV, NOMBRE_CORREO, CARGO_CORREO, saludo, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, title);

                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), Subjects, strBodyMail, "", "", "");
                }

                
            }
            /*
            else
            {
                if (RegisSuspension.FLG_SUSPENSION == true)
                {
                    string[] ArrayIndex = RegisSuspension.XID_PERSONA_JURIDICA.Split('^');

                    RegisSuspension.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    RegisSuspension.XID_PERSONA_JURIDICA = ArrayIndex[0];
                }

                T_GENM_SUSPENSION_PV_DS T_Genm_Suspension = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_det_susp_pv(RegisSuspension);

                listaRegSuspension = new T_GENM_SUSPENSION_PV_DS_LN().prd_actualiza_suspension_pv(RegisSuspension);


                if (Convert.ToBoolean(listaRegSuspension["flag"]))
                {
                    
                    if ((T_Genm_Suspension.XID_GIRO != RegisSuspension.XID_GIRO) || (T_Genm_Suspension.XID_HABILITACION != RegisSuspension.XID_HABILITACION) || (T_Genm_Suspension.XID_TIPO_DOCUMENTO_BAJA != RegisSuspension.XID_TIPO_DOCUMENTO_BAJA)
                            || (T_Genm_Suspension.MOTIVO != RegisSuspension.MOTIVO) || (T_Genm_Suspension.FECHA_SUSPENSION != RegisSuspension.FECHA_SUSPENSION))
                    {
                        CCorreo mail = new CCorreo();
                        int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_SUSPENSION_PV_DS_LN().prd_sel_email_susp();
                        StringBuilder strBodyMail = new T_GENM_SUSPENSION_PV_DS_LN().prd_correo_suspension_pv(RegisSuspension.XID_SUSPENSION_PV_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_CARGO, saludo, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);

                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "SUSPENSION PV", strBodyMail, "", "", "");

                    }
                }
            }
            */
            if (!Convert.ToBoolean(listaRegSuspension["flag"]))
            {
                listaError.Add("*", listaRegSuspension["message"].ToString());
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                Id_Registrador_Vuelo = listaRegSuspension["Id_Suspension_PV"]
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveFileSuspensionPV(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo, HttpPostedFileBase DOCUMENTO_ADJUNTO)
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


                    string[] ArrayMessage = message.Split('^');
                    
                    if (DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo.XID_ARCHIVO_SUSPENSION_PV).Trim().Equals(string.Empty))
                    {
                        o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = ArrayMessage[0];
                        result = new T_GEND_ARCHIVO_SUSPENSION_PV_LN().prd_insert_file_susp_pv(o_T_Gend_Archivo);
                    }
                    else
                    {
                        o_T_Gend_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = ArrayMessage[0];
                        result = new T_GEND_ARCHIVO_SUSPENSION_PV_LN().prd_act_file_susp_pv(o_T_Gend_Archivo);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        DeleteArchivoFisico(ArrayMessage[1]);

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
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_ARCHIVO_SUSPENSION_PV o_Genm_Documento, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSuspensionPV"];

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

                message = Archivo.FileName + "^" + Ruta_Documento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult DeleteArchivo(string fileName)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSuspensionPV"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;
                
                result = new T_GEND_ARCHIVO_SUSPENSION_PV_LN().prd_del_file_suspension(fileName);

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
                    Ruta_Documento = Ruta_Documento + @"\" + result["ruta"].ToString();

                    System.IO.File.Delete(Ruta_Documento);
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
        public ActionResult DownloadDocumento(string Id_file)
        {
            
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSuspensionPV"];

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                ;

            T_GEND_ARCHIVO_SUSPENSION_PV o_Genm_Documento = new T_GEND_ARCHIVO_SUSPENSION_PV_LN().prd_det_archivo_suspension_pv(Id_file);

            Ruta_Documento = Ruta_Documento + @"\" + o_Genm_Documento.ARCHIVO;

            string contentType = MimeMapping.GetMimeMapping(Ruta_Documento);
            byte[] pdf_bytes = System.IO.File.ReadAllBytes(Ruta_Documento);
            o_Genm_Documento.REPORTE_PDF = pdf_bytes;
            return PartialView(o_Genm_Documento);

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
        public JsonResult ConsultaArchivos(string XID_SUSPENSION_PV_DS)
        {
            T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_DS = new T_GEND_ARCHIVO_SUSPENSION_PV();
            o_T_Gend_Archivo_Suspension_DS.XID_SUSPENSION_PV_DS = XID_SUSPENSION_PV_DS;

            List<T_GEND_ARCHIVO_SUSPENSION_PV> l_T_Gend_Archivo_Suspension_DS = new List<T_GEND_ARCHIVO_SUSPENSION_PV>();

            if (!XID_SUSPENSION_PV_DS.Trim().Equals(string.Empty))
            {
                l_T_Gend_Archivo_Suspension_DS = new T_GEND_ARCHIVO_SUSPENSION_PV_LN().prd_sel_files_susp(o_T_Gend_Archivo_Suspension_DS);
            }

            return Json(new { lista = l_T_Gend_Archivo_Suspension_DS });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarEmpresaCoordDS()
        {
            try
            {                
                List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_list_juridicas();
                
                return Json(new
                {
                    rpta = true,
                    data = l_GENM_PERSONA_JURIDICA
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroOutPV(string Id_Persona_Juridica)
        {
            try
            {
                string[] ArrayIndex = Id_Persona_Juridica.Split('^');

                int Coordiancion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_gir_sus_pv(ArrayIndex[0]);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = l_T_GENM_GIRO
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabilitacionOutPV(string Id_Persona_Juridica, string Id_Giro)
        {
            try
            {

                int Coordiancion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                string[] ArrayIndex = Id_Persona_Juridica.Split('^');
                
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_sel_hab_sus_pv( ArrayIndex[0], Id_Giro);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = l_T_GENM_HABILITACION
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoDocumento(bool flg)
        {
            try
            {

                List<T_MAE_TIPO_DOCUMENTO_BAJA> l_T_GENM_TIPO_DOC_BAJA = new List<T_MAE_TIPO_DOCUMENTO_BAJA>();

                if (!flg)
                {
                    l_T_GENM_TIPO_DOC_BAJA = new T_MAE_TIPO_DOCUMENTO_BAJA_LN().prd_sel_tipo_doc_baja().Where(p => p.ID_TIPO_DOCUMENTO_BAJA != (int)EnumTipoDocuBajaDS.Susp_total).ToList();
                }else{
                    l_T_GENM_TIPO_DOC_BAJA = new T_MAE_TIPO_DOCUMENTO_BAJA_LN().prd_sel_tipo_doc_baja().Where(p => p.ID_TIPO_DOCUMENTO_BAJA == (int)EnumTipoDocuBajaDS.Susp_total).ToList();
                }
                

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_TIPO_DOC_BAJA
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }



    }
}

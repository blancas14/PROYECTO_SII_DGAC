using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TipoInspectorEmpCoordDSController : baseController
    {
        //
        // GET: /TipoInspectorEmpCoordDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            ViewData["XCOORDINACION"] = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            // LlenarCombos();
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewData["txtTipoInspectorCoor"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;

            ViewBag.ListaInspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_pag_inspectores("",1,100);
            

            return View(o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        public ActionResult IndexAvsec()
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            ViewData["XCOORDINACION"] = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            // LlenarCombos();
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewData["txtTipoInspectorCoor"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;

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
        public ActionResult TipoInspectorEmpCoordDS(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_det_inspectores(Index);
            o_GENM_TIPO_INSPECTOR_EMP_COORD_DS.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
            o_GENM_TIPO_INSPECTOR_EMP_COORD_DS.XID_ANIO = DateTime.Now.Year.ToString();
            
            ViewData["XTIPO_INSPECTOR_DS_"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            ViewData["XDESCRIPCION_"] = l_MAE_TIPO_INSPECTOR_DS[0].DESCRIPCION;
            ViewData["XINSPECTOR_"] = Index;

            ViewData["XNOMBREINSPECTOR_"] = l_GENM_INSPECTOR[0].XNOMBRECOMPLETO;

            return PartialView("TipoInspectorEmpCoordDS", o_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        public ActionResult TipoInspectorEmpCoordDSAvsec(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();

            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_det_inspectores(Index);

            ViewData["XTIPO_INSPECTOR_DS_"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            ViewData["XDESCRIPCION_"] = l_MAE_TIPO_INSPECTOR_DS[0].DESCRIPCION;
            ViewData["XINSPECTOR_"] = Index;

            ViewData["XNOMBREINSPECTOR_"] = l_GENM_INSPECTOR[0].XNOMBRECOMPLETO;

            ViewData["ANIOACTUAL"] = DateTime.Now.Year.ToString(); 

            ViewBag.ListAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();

            return PartialView("TipoInspectorEmpCoordDSAvsec", o_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroTipoInspectorEmpCoordDS(List<T_GENM_TIPO_INSPECTOR_EMP_DS> objTipoInspecEmpCoordDS)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTipoInsEmpCoorDS = new Dictionary<string, object>();

            try
            {
                if (objTipoInspecEmpCoordDS != null)
                {
                    foreach (T_GENM_TIPO_INSPECTOR_EMP_DS oTipoInspectorEmpCoordDS in objTipoInspecEmpCoordDS)
                    {
                        oTipoInspectorEmpCoordDS.FEC_REG = Variables.FechaHoy;
                        oTipoInspectorEmpCoordDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInspectorEmpCoordDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInspectorEmpCoordDS.FEC_ACT = Variables.FechaHoy;

                        if (DataUtil.NullString(oTipoInspectorEmpCoordDS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                        {
                            listaTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_inserta_tip_ins_emp_ds(oTipoInspectorEmpCoordDS);
                        }
                        else
                        {
                            listaTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_actualiza_tip_ins_emp_ds(oTipoInspectorEmpCoordDS);
                        }

                        if (!(bool)listaTipoInsEmpCoorDS["flag"])
                        {
                            listaError.Add("*", listaTipoInsEmpCoorDS["message"].ToString() + " (Razón Social: " + oTipoInspectorEmpCoordDS.XRAZONSOCIAL.ToString() + ")");
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                            break;
                        }
                    }
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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
            
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosRazonSocial(string IDTIPOINSPECTOR)
        {
            bool flag = true;
            string message = "";
            string varDato = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDato = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_perjuri_tip_inspec_ds(IDTIPOINSPECTOR);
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
                message = message,
                varDatoRazonSocial = varDato
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarEmpresaCoordDS(string XTIPOINSPECTOR)
        {
            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos )
                {
                    l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certi_auto(XTIPOINSPECTOR, Id_Coordinacion_Tecnica);
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_navegacion(XTIPOINSPECTOR, Id_Coordinacion_Tecnica);
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_nac_inter(XTIPOINSPECTOR);
                }
                else
                {
                    l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificadas(XTIPOINSPECTOR);
                }
                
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult dataGrillaTipoInsEmpDS(string TIPOINSPECTORDS, string INSPECTOR, string objAnio)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                objAnio = DataUtil.NullString(objAnio).Equals(string.Empty) == true ? "0" : objAnio;
                List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_tip_ins_emp_ds(TIPOINSPECTORDS, INSPECTOR, objAnio);
                
                return Json(new
                {
                    rpta = true,
                    l_GENM_TIPO_INSPECTOR_EMP_DS = l_GENM_TIPO_INSPECTOR_EMP_DS
                }, JsonRequestBehavior.AllowGet);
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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroTipoInspectorEmpCoordDSXML(List<T_GENM_TIPO_INSPECTOR_EMP_DS> objTipoInspecEmpCoordDS)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTipoInsEmpCoorDS = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                if (objTipoInspecEmpCoordDS != null)
                {
                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> LIST_TIP_INSP_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();
                    
                    foreach (T_GENM_TIPO_INSPECTOR_EMP_DS oTipoInspectorEmpCoordDS in objTipoInspecEmpCoordDS)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS TIPOINSPECTOREMPDS = new T_GENM_TIPO_INSPECTOR_EMP_DS();

                        if (DataUtil.NullString(oTipoInspectorEmpCoordDS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                        {
                            TIPOINSPECTOREMPDS.ID_TIPO_INSPECTOR_EMP = 0;
                        }
                        else
                        {
                            TIPOINSPECTOREMPDS.ID_TIPO_INSPECTOR_EMP = Convert.ToInt32(CShrapEncryption.DecryptString(oTipoInspectorEmpCoordDS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));
                        }

                        TIPOINSPECTOREMPDS.ID_PERSONA_JURIDICA = Convert.ToInt32(oTipoInspectorEmpCoordDS.ID_PERSONA_JURIDICA);
                        TIPOINSPECTOREMPDS.ID_TIPO_INSPECTOR_DS = Convert.ToInt32(CShrapEncryption.DecryptString(oTipoInspectorEmpCoordDS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                        TIPOINSPECTOREMPDS.ID_INSPECTOR = Convert.ToInt32(CShrapEncryption.DecryptString(oTipoInspectorEmpCoordDS.XINSPECTOR, VariablesWeb.AuthKey));
                        TIPOINSPECTOREMPDS.FECHA_INICIO = oTipoInspectorEmpCoordDS.FECHA_INICIO;
                        TIPOINSPECTOREMPDS.FECHA_FIN = oTipoInspectorEmpCoordDS.FECHA_FIN;
                        TIPOINSPECTOREMPDS.FLG_ESTADO = oTipoInspectorEmpCoordDS.FLG_ESTADO; // == true ? 1 : 0;
                        TIPOINSPECTOREMPDS.FEC_REG = Variables.FechaHoy;
                        TIPOINSPECTOREMPDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        TIPOINSPECTOREMPDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        TIPOINSPECTOREMPDS.FEC_ACT = Variables.FechaHoy;
                        TIPOINSPECTOREMPDS.XRAZONSOCIAL = oTipoInspectorEmpCoordDS.XRAZONSOCIAL;
                        TIPOINSPECTOREMPDS.FLG_RESPONSABLE = oTipoInspectorEmpCoordDS.FLG_RESPONSABLE; // == true ? 1 : 0;
                        LIST_TIP_INSP_EMP_DS.Add(TIPOINSPECTOREMPDS);
                    }

                    var xEleTipInsEmpDS = new XElement("ROW",
                            from emp in LIST_TIP_INSP_EMP_DS
                            select new XElement("T_GENM_TIPO_INSPECTOR_EMP_DS",
                                           new XElement("ID_TIPO_INSPECTOR_EMP", emp.ID_TIPO_INSPECTOR_EMP),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("ID_TIPO_INSPECTOR_DS", emp.ID_TIPO_INSPECTOR_DS),
                                           new XElement("ID_INSPECTOR", emp.ID_INSPECTOR),
                                           new XElement("FECHA_INICIO", emp.FECHA_INICIO),
                                           new XElement("FECHA_FIN", emp.FECHA_FIN),
                                           new XElement("FLG_ESTADO", emp.FLG_ESTADO),
                                           new XElement("FEC_REG", emp.FEC_REG),
                                           new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                           new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT),
                                           new XElement("FEC_ACT", emp.FEC_ACT),
                                           new XElement("XRAZONSOCIAL", emp.XRAZONSOCIAL),
                                           new XElement("FLG_RESPONSABLE", emp.FLG_RESPONSABLE)
                                       ));

                    listaTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_insert_tip_ins_emp_ds_xml(xEleTipInsEmpDS);

                    if (!(bool)listaTipoInsEmpCoorDS["flag"])
                    {
                        listaError.Add("*", listaTipoInsEmpCoorDS["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        foreach (T_GENM_TIPO_INSPECTOR_EMP_DS oTipoInspectorEmpCoordDS in objTipoInspecEmpCoordDS)
                        {
                            if (DataUtil.NullString(oTipoInspectorEmpCoordDS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                            {
                                oTipoInspectorEmpCoordDS.FEC_REG = Variables.FechaHoy;
                                oTipoInspectorEmpCoordDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_inserta_tip_ins_emp_ds(oTipoInspectorEmpCoordDS);
                            }
                            else
                            {
                                oTipoInspectorEmpCoordDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                oTipoInspectorEmpCoordDS.FEC_ACT = Variables.FechaHoy;

                                result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_actualiza_tip_ins_emp_ds(oTipoInspectorEmpCoordDS);
                            }

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                listaError.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                                break;
                            }
                        }
                    }


                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegMasivoInspecEmpCoordDS(T_GENM_TIPO_INSPECTOR_EMP_DS objTGENMTIPOINSPECTOREMPDS)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTipoInsEmpCoorDS = new Dictionary<string, object>();

            try
            {
                if (objTGENMTIPOINSPECTOREMPDS != null)
                {

                    objTGENMTIPOINSPECTOREMPDS.FEC_REG = Variables.FechaHoy;
                    objTGENMTIPOINSPECTOREMPDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTGENMTIPOINSPECTOREMPDS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

                    listaTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_insert_inspect_coordi_ds(objTGENMTIPOINSPECTOREMPDS);
                    
                    if (!(bool)listaTipoInsEmpCoorDS["flag"])
                    {
                        listaError.Add("*", listaTipoInsEmpCoorDS["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                            
                    }
                    
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaAsociacionAvsec(string XANIO, string XMES, string XCIUDAD, string XINSPECTOR)
        {
            List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_PlanVigilancia_DS = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

            if (!XMES.Trim().Equals(string.Empty) && !XCIUDAD.Trim().Equals(string.Empty))
            {

                l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_mes_por_lugar_avsec(XANIO, XMES, XCIUDAD.Trim().Split('^')[1], XINSPECTOR, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            }

            return Json(new { l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.OrderBy(p => p.RAZON_SOCIAL) });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SaveDatosGrillaAsosiacionAvsec(List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_GenM_Tipo_Inspec_EmpCoord_DS)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> dicRetorno = new Dictionary<string, object>();

            foreach (var obj in l_T_GenM_Tipo_Inspec_EmpCoord_DS)
            {
                
                obj.FEC_REG = Variables.FechaHoy;
                obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_ACT = Variables.FechaHoy;
                obj.XID_CIUDAD = obj.XID_CIUDAD.Trim().Split('^')[1].ToString();
                
                if (obj.XTIPO_INSPECTOR_EMP_DS.ToString().Trim() == "0")
                {
                    dicRetorno = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_inserta_tip_ins_emp_avs_ds(obj);
                }
                else
                {
                    dicRetorno = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_actual_tip_ins_emp_avs_ds(obj);
                    
                }
                
                if (!(bool)dicRetorno["flag"])
                {
                    listaError.Add("*", dicRetorno["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                    break;
                }
                 
            }

            return Json(new { rpta = true });
        }

        [UserSystemAttribute]
        public ActionResult IndexAirOpe()
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            ViewData["XCOORDINACION"] = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            // LlenarCombos();
            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewData["txtTipoInspectorCoor"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;

            ViewBag.ListaInspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_pag_inspectores("", 1, 100);


            return View(o_T_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        public ActionResult TipoInspectorEmpCoordDSAirOpe(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TIPO_INSPECTOR_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();

            List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_sel_tip_inspec_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_det_inspectores(Index);
            o_GENM_TIPO_INSPECTOR_EMP_COORD_DS.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
            o_GENM_TIPO_INSPECTOR_EMP_COORD_DS.XID_ANIO = DateTime.Now.Year.ToString();

            ViewData["XTIPO_INSPECTOR_DS_"] = l_MAE_TIPO_INSPECTOR_DS[0].XTIPO_INSPECTOR_DS;
            ViewData["XDESCRIPCION_"] = l_MAE_TIPO_INSPECTOR_DS[0].DESCRIPCION;
            ViewData["XINSPECTOR_"] = Index;

            ViewData["XNOMBREINSPECTOR_"] = l_GENM_INSPECTOR[0].XNOMBRECOMPLETO;

            return PartialView("TipoInspectorEmpCoordDSAirOpe", o_GENM_TIPO_INSPECTOR_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        public ActionResult EmpresaGiroAirOpe(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TP_INSP_EMP_COORD_DS = null;
            ViewBag.CordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string anio_inicio = "01/01/"+Convert.ToString(anio);
            string anio_fin = "31/12/" + Convert.ToString(anio);

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TP_INSP_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                o_GENM_TP_INSP_EMP_COORD_DS.FLG_RESULT = "N";
                o_GENM_TP_INSP_EMP_COORD_DS.FECHA_INICIO = DataUtil.ObjectToDateTime(anio_inicio);
                o_GENM_TP_INSP_EMP_COORD_DS.FECHA_FIN = DataUtil.ObjectToDateTime(anio_fin);
                o_GENM_TP_INSP_EMP_COORD_DS.T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                o_GENM_TP_INSP_EMP_COORD_DS.T_GENM_GIRO = new List<T_GENM_GIRO>();
                o_GENM_TP_INSP_EMP_COORD_DS.FLG_ESTADO = true;
                ViewBag.ListaTipoInspector = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_Tipo_Inspetor(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            }
            else
            {
                o_GENM_TP_INSP_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                o_GENM_TP_INSP_EMP_COORD_DS.FLG_RESULT = "E";
                o_GENM_TP_INSP_EMP_COORD_DS.XTIPO_INSPECTOR_EMP_DS = Index;

                o_GENM_TP_INSP_EMP_COORD_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_det_emp_air_ope_ds(o_GENM_TP_INSP_EMP_COORD_DS);
                o_GENM_TP_INSP_EMP_COORD_DS.FLG_VIEW = o_GENM_TP_INSP_EMP_COORD_DS.FECHA_INICIO.Year == DateTime.Now.Year ? true : false;
                ViewBag.ListaTipoInspector = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_Tipo_Inspetor(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                

                /*
                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    string str_Giro = Index;

                    o_GENM_TP_INSP_EMP_COORD_DS.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificadas(str_Giro.Trim().Split('^')[1].ToString());
                    o_GENM_TP_INSP_EMP_COORD_DS.XPERSONA_JURIDICA = str_Giro.Trim().Split('^')[0].ToString();
                    o_GENM_TP_INSP_EMP_COORD_DS.T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_giro_habi_perj(Id_Coordinacion_Tecnica, str_Giro.Trim().Split('^')[0].ToString());
                    o_GENM_TP_INSP_EMP_COORD_DS.XIDGIRO = new T_GENM_GIRO_LN().prd_sel_giro_habil_coord(Id_Coordinacion_Tecnica, str_Giro.Trim().Split('^')[0].ToString(), str_Giro.Trim().Split('^')[1].ToString(), str_Giro.Trim().Split('^')[2].ToString());
                */
            }




            return PartialView("EmpresaGiroAirOpe", o_GENM_TP_INSP_EMP_COORD_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarGiroHabilitacion(int ID_COORDINACION_TECNICA, string XPERSONA_JURIDICA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_GIRO> T_GENM_GIRO = new List<T_GENM_GIRO>();

            try
            {
                T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_giro_habi_perj(ID_COORDINACION_TECNICA, XPERSONA_JURIDICA);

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
                message = message,
                T_GENM_GIRO = T_GENM_GIRO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarGiroHabilitacionAirOpe(int ID_COORDINACION_TECNICA, string XPERSONA_JURIDICA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_GIRO> T_GENM_GIRO = new List<T_GENM_GIRO>();

            try
            {
                string[] ArrayIndex = XPERSONA_JURIDICA.Split('^');

                int FLG_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                /*
                if (FLG_NACIONALIDAD == (int)EnumNacionalidadEmp.Emp_Nacional)
                {
                    T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_giro_habi_perj(ID_COORDINACION_TECNICA, ArrayIndex[0]);
                }
                else
                {
                    T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_girhab_perj_int(ID_COORDINACION_TECNICA, ArrayIndex[0]);                    
                }
                */
                T_GENM_GIRO = new T_GENM_GIRO_LN().prd_sel_giro_habi_perj(ID_COORDINACION_TECNICA, ArrayIndex[0]);

                foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_perj_int(ID_COORDINACION_TECNICA, ArrayIndex[0]))
                {
                    T_GENM_GIRO.Add(obj);
                }
                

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
                message = message,
                T_GENM_GIRO = T_GENM_GIRO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarTipoInspecEmpCoordDSAirOpe(string objTIPOINSPECTORDS, string objINSPECTOR, string objAnio)
        {
            objAnio = DataUtil.NullString(objAnio).Equals(string.Empty) == true ? "0" : objAnio;

            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_tip_ins_emp_ds_air_ope(objTIPOINSPECTORDS, objINSPECTOR, objAnio);

            return Json(new { l_GENM_TIPO_INSPECTOR_EMP_DS = l_GENM_TIPO_INSPECTOR_EMP_DS });
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult ListarDetTipoInspecEmpCoordDSAirOpe(string objTipoInspectorDS, string objInspector, string objPersonaJuridica, string objAnio)
        {
            objAnio = DataUtil.NullString(objAnio).Equals(string.Empty) == true ? "0" : objAnio;

            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_DET_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_det_tpins_emp_air_ope(objTipoInspectorDS, objInspector, objPersonaJuridica, objAnio);

            return Json(new { l_GENM_DET_TIPO_INSPECTOR_EMP_DS = l_GENM_DET_TIPO_INSPECTOR_EMP_DS });
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoInspEmpDSAirOpe(T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_DS, List<T_GENM_TIPO_INSPECTOR_EMP_DS> objDataTipoGiroHabi)
        {

            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resulTipoInsEmpCoorDS = new Dictionary<string, object>();
            Dictionary<string, object> resultDeleteTipoInsEmpCoorDS = new Dictionary<string, object>();
            Dictionary<string, object> resultDataTipoInsEmpCoorDS = new Dictionary<string, object>();

            try
            {
                List<T_GENM_TIPO_INSPECTOR_EMP_DS> LIST_TIP_INSP_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                if (!DataUtil.NullString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                {
                    o_T_GENM_TIPO_INSPECTOR_EMP_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    resultDataTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_actualiza_tip_ins_air_ope(o_T_GENM_TIPO_INSPECTOR_EMP_DS);

                    if (!Convert.ToBoolean(resultDataTipoInsEmpCoorDS["flag"]))
                    {
                        lista.Add("*", resultDataTipoInsEmpCoorDS["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    string[] ArrayPersonaJuridica = o_T_GENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA.Split('^');
                    o_T_GENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA = ArrayPersonaJuridica[0];

                    foreach (var obj in objDataTipoGiroHabi)
                    {
                        string str_Giro = obj.XID_GIRO;

                        obj.XID_GIRO = str_Giro.Trim().Split('^')[1].ToString();
                        obj.XID_HABILITACION = str_Giro.Trim().Split('^')[2].ToString();

                        T_GENM_TIPO_INSPECTOR_EMP_DS dataXML = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        dataXML.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(obj.XID_GIRO, VariablesWeb.AuthKey));
                        dataXML.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(obj.XID_HABILITACION, VariablesWeb.AuthKey));
                        dataXML.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                        dataXML.ID_TIPO_INSPECTOR_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                        dataXML.ID_INSPECTOR = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                        dataXML.FECHA_INICIO = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                        dataXML.FECHA_FIN = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;
                        dataXML.FLG_RESPONSABLE = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE;
                        dataXML.XID_TIPO_INSPECTOR = CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR, VariablesWeb.AuthKey).ToString().Trim();

                        LIST_TIP_INSP_EMP_DS.Add(dataXML);
                    }

                    var xEleTipInsEmpDS = new XElement("ROW",
                                from emp in LIST_TIP_INSP_EMP_DS
                                select new XElement("T_GENM_TIPO_INSPECTOR_EMP_DS",
                                               new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                               new XElement("ID_TIPO_INSPECTOR_DS", emp.ID_TIPO_INSPECTOR_DS),
                                               new XElement("ID_INSPECTOR", emp.ID_INSPECTOR),
                                               new XElement("FECHA_INICIO", emp.FECHA_INICIO),
                                               new XElement("FECHA_FIN", emp.FECHA_FIN),
                                               new XElement("ID_GIRO", emp.ID_GIRO),
                                               new XElement("ID_HABILITACION", emp.ID_HABILITACION),
                                               new XElement("FLG_RESPONSABLE", emp.FLG_RESPONSABLE),
                                               new XElement("ID_TIPO_INSPECTOR", emp.XID_TIPO_INSPECTOR)
                                           ));


                    string str_fec_inicio = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO.ToString();
                    string str_fec_fin = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN.ToString();
                    resulTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_insert_tip_ins_air_ope_xml(xEleTipInsEmpDS, str_fec_inicio, str_fec_fin);

                    if (!(bool)resulTipoInsEmpCoorDS["flag"])
                    {
                        lista.Add("*", resulTipoInsEmpCoorDS["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {

                        /*resultDeleteTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_delete_tp_insp_air_ope_ds(o_T_GENM_TIPO_INSPECTOR_EMP_DS);

                        if (!(bool)resultDeleteTipoInsEmpCoorDS["flag"])
                        {
                            lista.Add("*", resultDeleteTipoInsEmpCoorDS["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {*/
                        foreach (T_GENM_TIPO_INSPECTOR_EMP_DS o_DATA_TIPO_INSPECTOR_EMP_DS in LIST_TIP_INSP_EMP_DS)
                        {
                            o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_GIRO = o_DATA_TIPO_INSPECTOR_EMP_DS.ID_GIRO;
                            o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_HABILITACION = o_DATA_TIPO_INSPECTOR_EMP_DS.ID_HABILITACION;
                            o_T_GENM_TIPO_INSPECTOR_EMP_DS.FEC_REG = Variables.FechaHoy;
                            o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            resultDataTipoInsEmpCoorDS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_inserta_tp_ins_emp_air_ope(o_T_GENM_TIPO_INSPECTOR_EMP_DS);

                            if (!Convert.ToBoolean(resultDataTipoInsEmpCoorDS["flag"]))
                            {
                                lista.Add("*", resultDataTipoInsEmpCoorDS["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }


                        //}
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarEmpresaGiroAirOpe(T_GENM_TIPO_INSPECTOR_EMP_DS obj_Tipo_Insp_Emp_DS)
        {

            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            
            try
            {
                
                if (!DataUtil.NullString(obj_Tipo_Insp_Emp_DS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_delete_tip_ins_air_ope(obj_Tipo_Insp_Emp_DS);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarAsociacionEmpresa(T_GENM_TIPO_INSPECTOR_EMP_DS obj_Tipo_Insp_Emp_DS)
        {

            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                
                if (!DataUtil.NullString(obj_Tipo_Insp_Emp_DS.XPERSONA_JURIDICA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_delete_tp_insp_air_ope_ds(obj_Tipo_Insp_Emp_DS);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }


    }
}

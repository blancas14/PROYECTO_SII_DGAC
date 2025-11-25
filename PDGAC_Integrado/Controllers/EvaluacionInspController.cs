using DocumentFormat.OpenXml.EMMA;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EvaluacionInspController : Controller
    {
        //
        // GET: /EvaluacionInsp/

        public ActionResult Index(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", int ID_HABILITACION = 0, string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_LUGAR_EXTRANJERO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Lugar_Extranjero), VariablesWeb.AuthKey).ToString();

            

            T_GENM_INSPECCION o_Inspeccion = new T_GENM_INSPECCION();
            o_Inspeccion.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
            o_Inspeccion.ID_COORDINACION_TECNICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_Inspeccion.FLG_SATISFACTORIA = true;

            ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            ViewBag.ListaGiro = new List<T_GENM_GIRO>();
            ViewBag.ListarTipoInspeccion = new List<T_MAE_TIPO_INSPECCION>();
            ViewBag.ListaMatricula = new List<T_GENM_BANDEJA>();

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.ID_HABILITACION = ID_HABILITACION;
            o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(ID_HABILITACION.ToString(), VariablesWeb.AuthKey);
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            ViewData["XCOMBO_PERSONA_JUR"] = XID_PERSONA_JURIDICA;
            ViewData["XID_AERODROMO_JUR"] = XID_AERODROMO;
            ViewData["XID_HELIPUERTO_JUR"] = XID_HELIPUERTO;
            o_Actividad.XID_ESTADO_ACTIVIDAD = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
            ViewBag.ListaPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XGIROS = XID_GIRO;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
            ViewBag.ListaGiro = new List<T_GENM_GIRO>();
            o_Actividad.DESC_ANO = DESC_ANO;
            
            o_Inspeccion.CT_GENM_ACTIVIDAD_DS = o_Actividad;

            ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(o_Inspeccion.ID_COORDINACION_TECNICA);
            o_Inspeccion.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);

            LlenarCombos(o_Inspeccion);


            return PartialView("Index", o_Inspeccion);
        }

        public ActionResult IndexComplementaria(string XID_ACTIVIDAD = "")
        {
            ViewData["XCB_ID_AERODROMO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_HELIPUERTO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_UBIGEO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey).ToString();
            ViewData["XCB_ID_LUGAR_EXTRANJERO"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumInspeccionTipoLugar.Id_Lugar_Extranjero), VariablesWeb.AuthKey).ToString();


            T_GENM_INSPECCION o_Inspeccion = new T_GENM_INSPECCION();
            o_Inspeccion = new T_GENM_INSPECCION_LN().prd_det_complementaria(XID_ACTIVIDAD);
            
            LlenarCombos(o_Inspeccion);            
            ViewBag.ListaInspectorRegistra = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(o_Inspeccion.ID_COORDINACION_TECNICA);

            return PartialView("IndexComplementaria", o_Inspeccion);
        }

        private void LlenarCombos(T_GENM_INSPECCION o_GENM_INSPECCION)
        {
            
            if (String.IsNullOrEmpty(o_GENM_INSPECCION.XINSPECCION))
            {

                
                ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();

                

            }
            else
            {
                if (o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS == null)
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
                }
                else
                {
                    ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                    ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_GENM_INSPECCION.CT_GENM_PAIS.XPAIS);
                }

                if (o_GENM_INSPECCION.XDEPARTAMENTO == null)
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                    ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                }
                else
                {
                    ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                    ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_INSPECCION.XDEPARTAMENTO);
                    ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_INSPECCION.CT_GENM_PROVINCIA.XPROVINCIA);
                }

                ViewBag.ListarTipoLugar = new T_MAE_TIPO_LUGAR_DS_LN().prd_select_tipo_lugar_ds();
                ViewBag.ListarAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                ViewBag.ListarHelipuerto = new T_GENM_HELIPUERTO_LN().prd_sel_cb_helipuerto();
                ViewBag.ListaMatricula = new T_GENM_BANDEJA_LN().prd_sel_per_juri_razon_social(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

                

            }


        }

        [HttpPost]
        public JsonResult SaveEvaluacion(T_GEND_ACTIVIDAD_DS oActividad, T_GENM_INSPECCION oInspeccion)
        {
            oInspeccion.FEC_ACT = DateTime.Now;
            oInspeccion.FEC_REG = DateTime.Now;

            string r1 = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);

            var valido = TryUpdateModel<T_GENM_INSPECCION>(oInspeccion);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultActividad = new Dictionary<string, object>();
            string id_inspeccion = "";

            try
            {
                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                if (String.IsNullOrEmpty(oInspeccion.XINSPECCION))
                {
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                    }


                    resultActividad = new T_GENM_INSPECCION_LN().prd_create_orden_inspeccion(oActividad);
                    if (Convert.ToBoolean(resultActividad["flag"]))
                    {
                        oInspeccion.FEC_REG = Variables.FechaHoy;
                        oInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oInspeccion.FLG_ESTADO = true;
                        string id_actividad = resultActividad["Out_Id_Actividad"].ToString();
                        string XGIRO = oInspeccion.XGIRO;

                        oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(id_actividad);
                        oInspeccion.XACTIVIDAD_DS = oActividad.XID_ACTIVIDAD_DS;
                        string N1 = CShrapEncryption.DecryptString(oActividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XTIPO_ACTIVIDAD_DS = oActividad.XID_TIPO_ACTIVIDAD_DS;
                        string N2 = CShrapEncryption.DecryptString(oActividad.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                        oInspeccion.XPERSONA_JURIDICA = oActividad.XID_PERSONA_JURIDICA;
                        oInspeccion.XTIPO_INSPECCION = oActividad.XID_TIPO_INSPECCION;
                        oInspeccion.XGIRO = XGIRO.Split('^')[1];
                        oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                        oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;

                        result = new T_GENM_INSPECCION_LN().prd_inserta_Inspeccion(oInspeccion);
                        id_inspeccion = Convert.ToString(result["Id_Inspeccion"]);
                    }
                }
                else
                {
                    oActividad.ID_INSPECTOR_OPS = 0;
                    oActividad.ID_INSPECTOR_AIR = 0;
                    oActividad.FEC_REG = Variables.FechaHoy;
                    oActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oActividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    oActividad.ID_TIPO_ACTIVIDAD_DS = (int)UtilFactoria.EnumTipoActividad.Id_Complementaria;
                    oActividad.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[1], VariablesWeb.AuthKey));
                    oActividad.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.Split('^')[2], VariablesWeb.AuthKey));
                    oActividad.XID_ACTIVIDAD_DS = oInspeccion.XACTIVIDAD_DS;
                    oActividad.XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(oActividad.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);


                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(oActividad.ID_AERODROMO);
                    }
                    else
                    {
                        oActividad.ID_AERODROMO = Convert.ToInt32(CShrapEncryption.DecryptString(oActividad.XID_AERODROMO, VariablesWeb.AuthKey));
                    }

                    result = new T_GEND_ACTIVIDAD_DS_LN().prd_actualiza_orden_inspeccion(oActividad);

                    oActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_detalle_actividas_ds(oInspeccion.XACTIVIDAD_DS);
                    string activ = CShrapEncryption.DecryptString(oInspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    string XGIRO = oInspeccion.XGIRO;

                    oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oInspeccion.FEC_ACT = Variables.FechaHoy;
                    oInspeccion.FLG_ESTADO = true;
                    oInspeccion.XPERSONA_JURIDICA = oInspeccion.XPERSONA_JURIDICA;
                    oInspeccion.ID_AERODROMO = oActividad.ID_AERODROMO;
                    oInspeccion.XTIPO_INSPECCION = CShrapEncryption.EncryptString(oInspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    oInspeccion.XGIRO = XGIRO.Split('^')[1];
                    oInspeccion.XHABILITACION = XGIRO.Split('^')[2];
                    result = new T_GENM_INSPECCION_LN().prd_actualiza_inspeccion(oInspeccion);
                    id_inspeccion = oInspeccion.XINSPECCION;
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
                inspeccion = id_inspeccion,
                actividad = oActividad.XID_ACTIVIDAD_DS,
                persona_juridica = oActividad.XID_PERSONA_JURIDICA,
                tipo_inspeccion = oActividad.XID_TIPO_ACTIVIDAD_DS,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult SaveEditEvaluacion(T_GENM_INSPECCION oInspeccion)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {

                oInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oInspeccion.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_INSPECCION_LN().prd_update_complementaria(oInspeccion);
                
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
                errores = lista
            }, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Observacion(string Index = "")
        {

            T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = null;

            
            if (Index.Trim().Equals(string.Empty))
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                

            }
            else
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_observacion(Index);
            }
            return PartialView("Observacion", o_GENM_DISCREPANCIA);
        }

        [HttpPost]
        public ActionResult SaveObservacion(T_GENM_DISCREPANCIA Discrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_REG = Variables.FechaHoy;
            Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_ACT = Variables.FechaHoy;
            Discrepancia.FLG_ESTADO = true;

            if (DataUtil.ObjectToStringTryParse(Discrepancia.XDISCREPANCIA).Trim().Equals(string.Empty))
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_inserta_observacion(Discrepancia);
            }
            else
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_actualiza_observacion(Discrepancia);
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
                
        [HttpPost]
        public JsonResult ListarObservaciones(string inspeccion)
        {
            List<T_GENM_DISCREPANCIA> l_Discrepancias = new T_GENM_INSPECCION_LN().prd_detalle_observacion(inspeccion);
            return Json(new { l_Discrepancias = l_Discrepancias }, JsonRequestBehavior.AllowGet);
        }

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

                    resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_borrar_discrepancia(objDiscrepancia);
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

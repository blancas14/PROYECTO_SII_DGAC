using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PvGestionMaestrosController : Controller
    {
        [UserSystemAttribute]
        public ActionResult PermisoAmbito()
        {
            T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO();
            o_GENM_PV_PERMISO_AMBITO.L_MAE_PV_TIPO_AMBITO = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            return View(o_GENM_PV_PERMISO_AMBITO);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAutorizacion(string cbxAmbito = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            List<T_MAE_TIPO_AUTORIZACION> l_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();

            try
            {
                l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(cbxAmbito);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = !flag,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_AUTORIZACION = l_MAE_TIPO_AUTORIZACION
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPermisoAmbito(string cbxAmbito, string cbxAutorizacion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PERMISO_AMBITO> l_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Pagina_Permiso_Ambito(cbxAmbito, cbxAutorizacion, page, pageSize);
            pageSize = l_GENM_PV_PERMISO_AMBITO.Count == 0 ? 0 : l_GENM_PV_PERMISO_AMBITO[0].TotalVirtual;
            return Json(new { l_GENM_PV_PERMISO_AMBITO = l_GENM_PV_PERMISO_AMBITO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AgregarPermisoAmbito(string Index = "")
        {
            T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO();     
            o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO = Index;

            if(!DataUtil.NullString(Index).Trim().Equals(string.Empty)) 
                o_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Detalle_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);

            o_GENM_PV_PERMISO_AMBITO.L_MAE_PV_TIPO_AMBITO = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            o_GENM_PV_PERMISO_AMBITO.L_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().prd_select_autorizacion(CShrapEncryption.EncryptString("3", VariablesWeb.AuthKey));
            return PartialView("_AgregarPermisoAmbito", o_GENM_PV_PERMISO_AMBITO);
        }

        private bool ValidaSavePermisoAmbito(T_GENM_PV_PERMISO_AMBITO oPermisoAmbito)
        {
            ModelState.Clear();
            if (DataUtil.NullString(oPermisoAmbito.XID_PV_TIPO_AMBITO).Length == 0)
                ModelState.AddModelError("XID_TIPO_AMBITO", "Debe Ingresar el Tipo de Ambito");
            if (DataUtil.NullString(oPermisoAmbito.XID_TIPO_AUTORIZACION).Length == 0)
                ModelState.AddModelError("XID_TIPO_AUTORIZACION", "Debe Ingresar el Tipo de Autorización");
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SavePermisoAmbito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            var valido = ValidaSavePermisoAmbito(o_GENM_PV_PERMISO_AMBITO);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            if (valido)
            {
                try
                {
                    if (DataUtil.NullString(o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO).Trim().Equals(string.Empty))
                    {
                        o_GENM_PV_PERMISO_AMBITO.FEC_REG = Variables.FechaHoy;
                        o_GENM_PV_PERMISO_AMBITO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_PV_PERMISO_AMBITO.FLG_ESTADO = true;
                        result = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Inserta_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);
                    }
                    else 
                    {
                        o_GENM_PV_PERMISO_AMBITO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_PV_PERMISO_AMBITO.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Actualiza_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);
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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("PermisoAmbito")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult MotivoVuelo()
        {
            T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO();
            return View(o_MAE_PV_MOTIVO_VUELO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarMotivoVuelo(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_PV_MOTIVO_VUELO> l_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO_LN().Prd_Pagina_Motivo_Vuelo(objDescripcion, page, pageSize);
            pageSize = l_MAE_PV_MOTIVO_VUELO.Count == 0 ? 0 : l_MAE_PV_MOTIVO_VUELO[0].TotalVirtual;
            return Json(new { l_MAE_PV_MOTIVO_VUELO = l_MAE_PV_MOTIVO_VUELO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AgregarMotivoVuelo(string Index = "")
        {
            T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO();
            o_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO = Index;

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO_LN().Prd_Detalle_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELO);

            return PartialView("_AgregarMotivoVuelo", o_MAE_PV_MOTIVO_VUELO);
        }

        public bool ValidaSaveMotivoVuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            ModelState.Clear();
            string descripcionEsp = o_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO;
            string descripcionEng = o_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO;

            if (descripcionEsp == null)
                ModelState.AddModelError("DESC_ESP_MOTIVO", "Debe Ingresar el motivo de vuelo en Español");
            if (descripcionEng == null)
                ModelState.AddModelError("DESC_ESP_MOTIVO", "Debe Ingresar el motivo de vuelo en Inglés");
            return ModelState.IsValid;
        }

        public JsonResult SaveMotivoVuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            var valido = ValidaSaveMotivoVuelo(o_MAE_PV_MOTIVO_VUELO);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
           
            if (valido)
            {
                try
                {
                    if (DataUtil.NullString(o_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO).Trim().Equals(string.Empty))
                    {
                        o_MAE_PV_MOTIVO_VUELO.FEC_REG = Variables.FechaHoy;
                        o_MAE_PV_MOTIVO_VUELO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_PV_MOTIVO_VUELO.FLG_ESTADO = true;
                        result = new T_MAE_PV_MOTIVO_VUELO_LN().Prd_Insertar_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELO);
                    }
                    else
                    {
                        o_MAE_PV_MOTIVO_VUELO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_PV_MOTIVO_VUELO.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_PV_MOTIVO_VUELO_LN().Prd_Actualizar_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELO);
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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("MotivoVuelo")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult MotVueXPerAmb()
        {
            T_GEND_PV_MOT_VUE_X_PER_AMB o_MAE_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB();
            o_MAE_PV_MOT_VUE_X_PER_AMB.L_MAE_PV_TIPO_AMBITO = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            return View(o_MAE_PV_MOT_VUE_X_PER_AMB);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPermisoAmbitoConfigurados(string XID_PV_TIPO_AMBITO, string Flg_Considerar_todos = "0")
        {
            List<T_GENM_PV_PERMISO_AMBITO> l_PermisoAmbito = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Select_Permiso_Ambito(XID_PV_TIPO_AMBITO, Flg_Considerar_todos);
            return Json(new { l_PermisoAmbito = l_PermisoAmbito }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotivoVueloXPermisoAmbitoConfigurados(String XID_PV_PERMISO_AMBITO)
        {
            List<T_GEND_PV_MOT_VUE_X_PER_AMB> l_MotVueXPerAmb = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Obtener_Motivo_Permiso_WCF(XID_PV_PERMISO_AMBITO);
            return Json(new { l_MotVueXPerAmb = l_MotVueXPerAmb }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotivoVueloXPermisoAmbito(string cbxAmbito, string cbxAutorizacion, string cbxMotivoVuelo, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PV_MOT_VUE_X_PER_AMB> l_GEND_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Pagina_Motivo_Vuelo_X_Permiso_Ambito(cbxAmbito, cbxAutorizacion, cbxMotivoVuelo, page, pageSize);
            pageSize = l_GEND_PV_MOT_VUE_X_PER_AMB.Count == 0 ? 0 : l_GEND_PV_MOT_VUE_X_PER_AMB[0].TotalVirtual;
            return Json(new { l_GEND_PV_MOT_VUE_X_PER_AMB = l_GEND_PV_MOT_VUE_X_PER_AMB, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AgregarMotivoVueloXPermisoAmbito(string Index = "")
        {
            T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB();
            o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB = Index;

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GEND_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Detalle_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
                o_GEND_PV_MOT_VUE_X_PER_AMB.L_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO_LN().Prd_Select_Permiso_Ambito("", "0");
            }       

            o_GEND_PV_MOT_VUE_X_PER_AMB.L_MAE_PV_TIPO_AMBITO = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            o_GEND_PV_MOT_VUE_X_PER_AMB.L_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO_LN().Prd_Select_Motivo_Vuelo();
            return PartialView("_AgregarMotVueXPerAmb", o_GEND_PV_MOT_VUE_X_PER_AMB);
        }

        private bool ValidaSaveMotivoVueloXPermisoAmbito(T_GEND_PV_MOT_VUE_X_PER_AMB oMotVueXPerAmb)
        {
            ModelState.Clear();
            if (DataUtil.NullString(oMotVueXPerAmb.XID_PV_TIPO_AMBITO).Length == 0)
                ModelState.AddModelError("XID_TIPO_AMBITO", "Debe Ingresar el Tipo de Ambito");
            if (DataUtil.NullString(oMotVueXPerAmb.XID_PV_PERMISO_AMBITO).Length == 0)
                ModelState.AddModelError("XID_PV_PERMISO_AMBITO", "Debe Ingresar el Tipo de Autorización");
            if (DataUtil.NullString(oMotVueXPerAmb.XID_PV_MOTIVO_VUELO).Length == 0)
                ModelState.AddModelError("XID_PV_MOTIVO_VUELO", "Debe Ingresar el Motivo de Vuelo");
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveMotivoVueloXPermisoAmbito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            var valido = ValidaSaveMotivoVueloXPermisoAmbito(o_GEND_PV_MOT_VUE_X_PER_AMB);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (DataUtil.NullString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB).Trim().Equals(string.Empty))
                    {
                        o_GEND_PV_MOT_VUE_X_PER_AMB.FEC_REG = Variables.FechaHoy;
                        o_GEND_PV_MOT_VUE_X_PER_AMB.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GEND_PV_MOT_VUE_X_PER_AMB.FLG_ESTADO = true;
                        result = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Inserta_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
                    }
                    else
                    {
                        o_GEND_PV_MOT_VUE_X_PER_AMB.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GEND_PV_MOT_VUE_X_PER_AMB.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_PV_MOT_VUE_X_PER_AMB_LN().Prd_Actualiza_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("MotVueXPerAmb")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult SituacionPermiso()
        {
            T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
            return View(o_MAE_PV_SITUACION_PERMISO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarSituacionPermiso(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso(objDescripcion, page, pageSize);
            pageSize = l_MAE_PV_SITUACION_PERMISO.Count == 0 ? 0 : l_MAE_PV_SITUACION_PERMISO[0].TotalVirtual;
            return Json(new { l_MAE_PV_SITUACION_PERMISO = l_MAE_PV_SITUACION_PERMISO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AgregarSituacionPermiso(string Index = "")
        {
            T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
            o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO = Index;
            o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Detalle_Situacion_Permiso(o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO);
            return PartialView("_AgregarSituacionPermiso", o_MAE_PV_SITUACION_PERMISO);
        }

        private bool ValidaSaveSituacionPermiso(T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO)
        {
            ModelState.Clear();
            string color = o_MAE_PV_SITUACION_PERMISO.COLOR;
            if (color == null)
                ModelState.AddModelError("COLOR", "Debe seleccionar un color");
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveSituacionPermiso(T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO)
        {
            var valido = ValidaSaveSituacionPermiso(o_MAE_PV_SITUACION_PERMISO);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_MAE_PV_SITUACION_PERMISO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_MAE_PV_SITUACION_PERMISO.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Actualiza_Situacion_Permiso(o_MAE_PV_SITUACION_PERMISO);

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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AreaEvaluacion()
        {
            T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION();
            return View(o_MAE_PV_AREA_EVALUACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAreaEvaluacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_PV_AREA_EVALUACION> l_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Pagina_Area_Evaluacion(objDescripcion, page, pageSize);
            pageSize = l_MAE_PV_AREA_EVALUACION.Count == 0 ? 0 : l_MAE_PV_AREA_EVALUACION[0].TotalVirtual;
            return Json(new { l_MAE_PV_AREA_EVALUACION = l_MAE_PV_AREA_EVALUACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult agregarAreaEvaluacion(string Index = "")
        {
            T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION();
            o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION = Index;
            o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Detalle_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
            return PartialView("_AgregarAreaEvaluacion", o_MAE_PV_AREA_EVALUACION);
        }

        public bool ValidaSaveAreaEvaluacio(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            ModelState.Clear();
            string descripcion = o_MAE_PV_AREA_EVALUACION.DESCRIPCION;
            if (descripcion == null)
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripción");
            return ModelState.IsValid;
        }

        public JsonResult SaveAreaEvaluacion(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            var valido = ValidaSaveAreaEvaluacio(o_MAE_PV_AREA_EVALUACION);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            if (valido)
            {
                try
                {
                    if (DataUtil.NullString(o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION).Trim().Equals(string.Empty))
                    {
                        o_MAE_PV_AREA_EVALUACION.FEC_REG = Variables.FechaHoy;
                        o_MAE_PV_AREA_EVALUACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_PV_AREA_EVALUACION.FLG_ESTADO = true;
                        result = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Insertar_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
                    }
                    else
                    {
                        o_MAE_PV_AREA_EVALUACION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_PV_AREA_EVALUACION.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Actualiza_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("AreaEvaluacion")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AutorEvaluacion()
        {
            T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION();
            o_GENM_PV_AUTOR_EVALUACION.L_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Select_Area_Evaluacion();
            return View(o_GENM_PV_AUTOR_EVALUACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAutorEvaluacion(string Id_PvAreaEvaluacion, string Str_Usuario, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Pagina_Autor_Evaluacion(Id_PvAreaEvaluacion, Str_Usuario, page, pageSize);
            pageSize = l_GENM_PV_AUTOR_EVALUACION.Count == 0 ? 0 : l_GENM_PV_AUTOR_EVALUACION[0].TotalVirtual;
            return Json(new { l_GENM_PV_AUTOR_EVALUACION = l_GENM_PV_AUTOR_EVALUACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AgregarAutorEvaluacion(string Index = "")
        {
            T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION();
            o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION = Index;
            o_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Detalle_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
            o_GENM_PV_AUTOR_EVALUACION.L_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Select_Area_Evaluacion();
            return PartialView("_AgregarAutorEvaluacion", o_GENM_PV_AUTOR_EVALUACION);
        }

        public JsonResult SaveAutorEvaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION).Trim().Equals(string.Empty))
                {
                    o_GENM_PV_AUTOR_EVALUACION.FEC_REG = Variables.FechaHoy;
                    o_GENM_PV_AUTOR_EVALUACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PV_AUTOR_EVALUACION.FLG_ESTADO = true;
                    result = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Insertar_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
                }
                else
                {
                    o_GENM_PV_AUTOR_EVALUACION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PV_AUTOR_EVALUACION.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Actualiza_Autor_Evaluacion(o_GENM_PV_AUTOR_EVALUACION);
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
                url = Url.Action("AutorEvaluacion")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult SearchPersonaNatural(string NOMBRE_EVALUADOR = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Select_Colaborador(NOMBRE_EVALUADOR);
            List<Object> referenceObject = new List<Object>();
            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    XID_USUARIO = item.XID_USUARIO,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }
            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult GetColaborador(string xid_usuario = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = null;
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                o_GENM_TRABAJADOR = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Detalle_Colaborador(xid_usuario);
                DirectoryEntry DomainUser = ValidDirectory.UserEntry(o_GENM_TRABAJADOR.LOGIN);

                if (DomainUser != null)
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = DomainUser.Properties.Contains("mail") == false ? String.Empty : DomainUser.Properties["mail"][0].ToString();
                }
                else
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = "";
                }
                result.Add("flag", true);
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message.ToString());
            }
            return Json(new { o_GENM_TRABAJADOR = o_GENM_TRABAJADOR, result = result }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult FirmaResponsableDgac()
        {
            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
        {
            List<T_MAE_UNIDAD_ORGANICA> listaOpcion = new T_MAE_UNIDAD_ORGANICA_LN().prd_lista_UnidadOrganica();
            List<BETreeView> TreeviewNodes = new List<BETreeView>();
            foreach (T_MAE_UNIDAD_ORGANICA menu in (from o in listaOpcion where o.ID_UNIDAD_ORIGEN == 0 orderby o.ORDEN select o))
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_MAE_UNIDAD_ORGANICA nodo, List<T_MAE_UNIDAD_ORGANICA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_MAE_UNIDAD_ORGANICA> listaOpciones = (from o in listaOpcion where o.ID_UNIDAD_ORIGEN == nodo.ID_UNIDAD_ORGANICA orderby Convert.ToInt32(o.ORDEN) ascending select o).ToList<T_MAE_UNIDAD_ORGANICA>();
            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_UNIDAD_ORGANICA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_MAE_UNIDAD_ORGANICA n in listaOpciones)
                lista.Add(ConstruirNodos(n, listaOpcion));
            Nodos.items = lista;
            return Nodos;
        }

        [UserSystemAttribute]
        public ActionResult AgregarFirmaResponsableDgac(string IndexMenu = "", string nombre = "")
        {
            T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC = new T_GENM_FIRMA_RESPONSABLE_DGAC();
            o_GENM_FIRMA_RESPONSABLE_DGAC.XID_UNIDAD_ORGANICA = IndexMenu;
            o_GENM_FIRMA_RESPONSABLE_DGAC.DESCRIPCION = nombre;
            ViewBag.Cabecera = "Responsable de : " + o_GENM_FIRMA_RESPONSABLE_DGAC.DESCRIPCION;
            ViewBag.L_T_MAE_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();

            T_GENM_FIRMA_RESPONSABLE_DGAC obj = new T_GENM_FIRMA_RESPONSABLE_DGAC_LN().Prd_Detalle_Firma_Responsable_DGAC(IndexMenu);
            if (obj != null)
            {
                o_GENM_FIRMA_RESPONSABLE_DGAC.XID_FIRMA_RESPONSABLE_DGAC = obj.XID_FIRMA_RESPONSABLE_DGAC;
                o_GENM_FIRMA_RESPONSABLE_DGAC.XID_USUARIO = obj.XID_USUARIO;
                o_GENM_FIRMA_RESPONSABLE_DGAC.XCARGO = obj.XCARGO;
                o_GENM_FIRMA_RESPONSABLE_DGAC.FLG_ENCARGATURA = obj.FLG_ENCARGATURA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA = obj.NOM_FIRMA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.RUTA_FIRMA = obj.RUTA_FIRMA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.IMG_CONTINGENCIA = obj.IMG_CONTINGENCIA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.FULL_NAME_PERSONA_NATURAL = obj.FULL_NAME_PERSONA_NATURAL;
            }
            return PartialView("_AgregarFirmaResponsableDgac", o_GENM_FIRMA_RESPONSABLE_DGAC);
        }

        [UserSystemAttribute]
        public JsonResult SaveFirmaResponsableDgac(T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC, HttpPostedFileBase Firma_Adjunto)
        {
            var valido = TryUpdateModel<T_GENM_FIRMA_RESPONSABLE_DGAC>(o_GENM_FIRMA_RESPONSABLE_DGAC);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string message = "";
            string Nombre_Archivo_Firma = "";
            string Ruta_Firma = "";

            if (valido)
            {
                if (Firma_Adjunto == null)
                {
                    lista.Add("*", "Debe asignar una firma para el jefe de area");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    try
                    {             
                        if (SaveArchivoFisico(Firma_Adjunto, out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                        {
                            o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_REG = Variables.FechaHoy;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_ACT = Variables.FechaHoy;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA = Nombre_Archivo_Firma;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.RUTA_FIRMA = Ruta_Firma;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.IMG_CONTINGENCIA = new System.IO.BinaryReader(Firma_Adjunto.InputStream).ReadBytes(Firma_Adjunto.ContentLength);
                            result = new T_GENM_FIRMA_RESPONSABLE_DGAC_LN().Prd_Insertar_Firma_Responsable_DGAC(o_GENM_FIRMA_RESPONSABLE_DGAC);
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
                        DeleteArchivoFisico(Ruta_Firma);
                        lista.Add("*", ex.Message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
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
        public bool SaveArchivoFisico(HttpPostedFileBase Firma_Adjunto, out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_firmas = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmasResponsablesDGAC"];

                if (Firma_Adjunto == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string Ruta_Documento_Firma = @"\\" + server + @"\" + carpeta_firmas;
                    string extension_Firma = Path.GetExtension(Firma_Adjunto.FileName);
                    string NombreArchivoFirma = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Firma;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Firma))
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Firma);

                    Ruta_Documento_Firma = Ruta_Documento_Firma + @"\" + NombreArchivoFirma;

                    if (!System.IO.File.Exists(Ruta_Documento_Firma))
                        Firma_Adjunto.SaveAs(Ruta_Documento_Firma);
                    else
                    {
                        message = "Ya existe un documento con el mismo nombre.";
                        Nombre_Archivo_Firma = "";
                        Ruta_Firma = "";
                        return false;
                    }
                    Nombre_Archivo_Firma = NombreArchivoFirma;
                    Ruta_Firma = Ruta_Documento_Firma;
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

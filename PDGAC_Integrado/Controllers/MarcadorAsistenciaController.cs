using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class MarcadorAsistenciaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchMarcadorAsistencia(T_MAE_MARCADOR_ASISTENCIA p_Mae_Marcador_Asistencia, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Search_Marcador_Asistencia(p_Mae_Marcador_Asistencia, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Marcador_Asistencia);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult MarcadorAsistencia(string XID_MARCADOR_ASISTENCIA = "")
        {
            T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia = null;

            if (string.IsNullOrEmpty(XID_MARCADOR_ASISTENCIA))
            {
                o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA();
            }
            else
            {
                o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Get_Marcador_Asistencia(XID_MARCADOR_ASISTENCIA);
            }

            ViewBag.SelTemaRPASPve = new T_MAE_TEMA_RPAS_PVE_LN().prd_Select_Tema_RPAS_Pve();

            return PartialView("_MarcadorAsistencia", o_Mae_Marcador_Asistencia);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveMarcadorAsistencia(T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (!ZktecoHelper.CanConnect(o_Mae_Marcador_Asistencia.o_BeDevice))
                    {
                        lista.Add("*", "Error de conexión con el dispositivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (string.IsNullOrEmpty(o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA))
                    {
                        o_Mae_Marcador_Asistencia.FEC_REG = Variables.FechaHoy;
                        o_Mae_Marcador_Asistencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Insert_Marcador_Asistencia(o_Mae_Marcador_Asistencia);
                    }
                    else
                    {
                        o_Mae_Marcador_Asistencia.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Marcador_Asistencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Update_Marcador_Asistencia(o_Mae_Marcador_Asistencia);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult MarcadorTrabajador(string XID_MARCADOR_ASISTENCIA = "")
        {
            if (string.IsNullOrEmpty(XID_MARCADOR_ASISTENCIA))
            {
                return HttpNotFound();
            }

            var o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Get_Marcador_Asistencia(XID_MARCADOR_ASISTENCIA);

            if (o_Mae_Marcador_Asistencia == null)
            {
                return HttpNotFound();
            }
            
            return PartialView("_MarcadorTrabajador", o_Mae_Marcador_Asistencia);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxLoadTempTrabajador(T_TEMP_MTRABAJADOR p_Temp_MTrabajador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Get_Marcador_Asistencia(p_Temp_MTrabajador.XID_MARCADOR_ASISTENCIA);

                    if (o_Mae_Marcador_Asistencia == null)
                    {
                        lista.Add("*", "HTTP 404 Not Found");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Mae_Marcador_Asistencia.o_BeDevice.CommKey = DataUtil.ObjectToInt(CShrapEncryption.DecryptStrCnn(o_Mae_Marcador_Asistencia.PASSWORD));

                    if (!ZktecoHelper.CanConnect(o_Mae_Marcador_Asistencia.o_BeDevice))
                    {
                        lista.Add("*", "Error de conexión con el dispositivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    var users = ZktecoHelper.GetUsers(o_Mae_Marcador_Asistencia.o_BeDevice);

                    foreach (var o_BeUserInfo in users) 
                    {
                        var o_Temp_MTrabajador = new T_TEMP_MTRABAJADOR();
                        o_Temp_MTrabajador.XID_MARCADOR_ASISTENCIA = o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA;
                        o_Temp_MTrabajador.ID_MTRABAJADOR = DataUtil.ObjectToInt(o_BeUserInfo.EnrollNumber);
                        o_Temp_MTrabajador.NOMBRE_COMPLETO = o_BeUserInfo.Name;
                        o_Temp_MTrabajador.PASSWORD = o_BeUserInfo.Password;
                        o_Temp_MTrabajador.PRIVILEGIO = o_BeUserInfo.Privilege;
                        o_Temp_MTrabajador.FLG_HABILITADO = o_BeUserInfo.Enabled;
                        o_Temp_MTrabajador.FEC_REG = Variables.FechaHoy;
                        o_Temp_MTrabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_MARCADOR_TRABAJADOR_LN().prd_Insert_MTrabajador(o_Temp_MTrabajador);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());

                            return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    return Json(new { Rpta = true, Message = "" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchTempTrabajador(T_TEMP_MTRABAJADOR p_Temp_MTrabajador)
        {
            var l_Temp_M_Trabajador = new T_GEND_MARCADOR_TRABAJADOR_LN().prd_Search_MTrabajador(p_Temp_MTrabajador);

            return JsonData(l_Temp_M_Trabajador);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchMarcadorTrabajador(T_GEND_MARCADOR_TRABAJADOR p_Gend_Marcador_Trabajador)
        {
            var l_Gend_Marcador_Trabajador = new T_GEND_MARCADOR_TRABAJADOR_LN().prd_Search_Marcador_Trabajador(p_Gend_Marcador_Trabajador);

            return JsonData(l_Gend_Marcador_Trabajador);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxMoveAllMarcadorTrabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Gend_Marcador_Trabajador.FEC_REG = Variables.FechaHoy;
                    o_Gend_Marcador_Trabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MARCADOR_TRABAJADOR_LN().prd_MoveAll_Marcador_Trabajador(o_Gend_Marcador_Trabajador);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult LogAsistencia(string XID_MARCADOR_ASISTENCIA = "")
        {
            if (string.IsNullOrEmpty(XID_MARCADOR_ASISTENCIA))
            {
                return HttpNotFound();
            }

            var o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Get_Marcador_Asistencia(XID_MARCADOR_ASISTENCIA);

            if (o_Mae_Marcador_Asistencia == null)
            {
                return HttpNotFound();
            }

            return PartialView("_LogAsistencia", o_Mae_Marcador_Asistencia);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSyncInOutAsistencia(T_GENM_LOG_ASISTENCIA p_Genm_Log_Asistencia)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA_LN().prd_Get_Marcador_Asistencia(p_Genm_Log_Asistencia.XID_MARCADOR_ASISTENCIA);

                    if (o_Mae_Marcador_Asistencia == null)
                    {
                        lista.Add("*", "HTTP 404 Not Found");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Mae_Marcador_Asistencia.o_BeDevice.CommKey = DataUtil.ObjectToInt(CShrapEncryption.DecryptStrCnn(o_Mae_Marcador_Asistencia.PASSWORD));

                    if (!ZktecoHelper.CanConnect(o_Mae_Marcador_Asistencia.o_BeDevice))
                    {
                        lista.Add("*", "Error de conexión con el dispositivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    var serverName = ConfigHelper.GetSetting("ServidorArchivos");
                    var dirName = ConfigHelper.GetSetting("CarpetaAsistencia");
                    var fileName = string.Format("{0}.csv", Guid.NewGuid());

                    var csvPath = System.IO.Path.Combine(@"\\" + serverName, dirName, fileName);
                    var logs = new List<BELogDevice>();

                    var lastTimestamp = new T_GENM_LOG_ASISTENCIA_LN().prd_Get_Ultimo_Timestamp(o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA);

                    if (ZktecoHelper.SaveNewLogsToCsv(o_Mae_Marcador_Asistencia.o_BeDevice, csvPath, ref logs))
                    {
                        foreach (var o_BeLogDevice in logs) 
                        {
                            if (o_BeLogDevice.LogTime > lastTimestamp)
                            {
                                var o_Genm_Log_Asistencia = new T_GENM_LOG_ASISTENCIA();
                                o_Genm_Log_Asistencia.XID_MARCADOR_ASISTENCIA = o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA;
                                o_Genm_Log_Asistencia.ID_MTRABAJADOR = Convert.ToInt32(o_BeLogDevice.EnrollNumber);
                                o_Genm_Log_Asistencia.FECHA_TIEMPO = o_BeLogDevice.LogTime;
                                o_Genm_Log_Asistencia.IN_OUT = o_BeLogDevice.InOutMode;
                                o_Genm_Log_Asistencia.COD_VERIFICACION = o_BeLogDevice.WorkCode;
                                o_Genm_Log_Asistencia.URL_CSV = fileName;
                                o_Genm_Log_Asistencia.FEC_REG = Variables.FechaHoy;
                                o_Genm_Log_Asistencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                result = new T_GENM_LOG_ASISTENCIA_LN().prd_Insert_Log_Asistencia(o_Genm_Log_Asistencia);

                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    lista.Add("*", result["message"].ToString());

                                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                                }
                            }
                        }
                    }

                    return Json(new { Rpta = true, Message = "" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchLogAsistencia(T_GENM_LOG_ASISTENCIA p_Genm_Log_Asistencia, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Log_Asistencia = new T_GENM_LOG_ASISTENCIA_LN().prd_Search_Log_Asistencia(p_Genm_Log_Asistencia, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Log_Asistencia);
        }
    }
}

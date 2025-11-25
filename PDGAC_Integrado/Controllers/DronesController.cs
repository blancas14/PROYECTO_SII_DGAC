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
    [UserSystemAttribute]
    public class DronesController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ReporteCargos()
        {
            return View();
        }
                
        [HttpPost]
        public JsonResult VerReporteCargos(string numero_documento)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Licencias/rptDrones.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_NUMERO_DOCUMENTO", Str_Value = numero_documento });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        public ActionResult ReporteAcreditacion()
        {
            return View();
        }

        [HttpGet]
        public ActionResult rptReporteAcreditacion(string FechaInicio = "0", string FechaTermino = "0")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptAcreditacionRpas.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_INICIO", Str_Value = FechaInicio });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_FECHA_TERMINO", Str_Value = FechaTermino });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ListarOperadorDrones(string objnNombre, int page = 0, int pageSize = 10)
        {
            List<T_GENM_OPERADOR_DRONES> l_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES_LN().prd_sel_pag_Operador_Drones(objnNombre, page, pageSize);

            pageSize = l_GENM_OPERADOR_DRONES.Count == 0 ? 0 : l_GENM_OPERADOR_DRONES[0].TotalVirtual;

            return Json(new { l_GENM_OPERADOR_DRONES = l_GENM_OPERADOR_DRONES, pageSize = pageSize });
        }

        public ActionResult Operador(string Index = " ")
        {
            T_GENM_OPERADOR_DRONES o_GENM_OPERADOR_DRONES = null;
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES();
                o_GENM_OPERADOR_DRONES.FLG_ESTADO = true;
                o_GENM_OPERADOR_DRONES.XTIPODOCUMENTO = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
                o_GENM_OPERADOR_DRONES.FECHA_INSTRUCTOR_ACRED = Variables.FechaHoy;
                o_GENM_OPERADOR_DRONES.XID_OPERADOR_DRONES= Index;
            }
            else
            {
                o_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES();
                o_GENM_OPERADOR_DRONES.XID_OPERADOR_DRONES= Index;
                o_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES_LN().prd_det_operador_drone(o_GENM_OPERADOR_DRONES);
            }

            return PartialView("_EditarOperador", o_GENM_OPERADOR_DRONES);
        }

        [HttpPost]
        public JsonResult SaveOperador(T_GENM_OPERADOR_DRONES objOperador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objOperador.FEC_REG = DateTime.Now;
                objOperador.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objOperador.XID_OPERADOR_DRONES).Trim().Equals(string.Empty))
                {
                    objOperador.FEC_REG = Variables.FechaHoy;
                    objOperador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objOperador.FLG_ESTADO = true;
                    result = new T_GENM_OPERADOR_DRONES_LN().prd_inserta_Operador(objOperador);
                }
                else
                {
                    objOperador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objOperador.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_OPERADOR_DRONES_LN().prd_actualiza_Operador(objOperador);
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

        [HttpPost]
        public JsonResult EliminarOperador(string Id_Operador_Drones)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (String.IsNullOrEmpty(Id_Operador_Drones))
                {
                    lista.Add("*", "No se pudo encontrar al Operador RPAS");
                }
                else
                {
                    var objOperador = new T_GENM_OPERADOR_DRONES();

                    objOperador.XID_OPERADOR_DRONES = Id_Operador_Drones;
                    objOperador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objOperador.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_OPERADOR_DRONES_LN().prd_eliminar_Operador(objOperador);

                    if (!Convert.ToBoolean(result["flag"])) lista.Add("*", result["message"].ToString());
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);
            }
            return Json(new
            {
                rpta = !lista.Any(),
                errores = lista
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Acreditacion()
        {
            return View();
        }

        public ActionResult AgregarAcreditacion(string Index = " ")
        {
            T_GENM_ACREDITACION_DRONES o_GENM_ACREDITACION_DRONES = null;
            ViewBag.ListaOperador = new T_GENM_OPERADOR_DRONES_LN().prd_sel_cb_Operador_Drones();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_ACREDITACION_DRONES = new T_GENM_ACREDITACION_DRONES();
                o_GENM_ACREDITACION_DRONES.FLG_ESTADO = true;
                o_GENM_ACREDITACION_DRONES.FECHA_ACREDITACION = Variables.FechaHoy;
                o_GENM_ACREDITACION_DRONES.XNUMERO_ACREDITACION = Index;
            }
            else
            {
                o_GENM_ACREDITACION_DRONES = new T_GENM_ACREDITACION_DRONES();
                o_GENM_ACREDITACION_DRONES.XNUMERO_ACREDITACION = Index;
                o_GENM_ACREDITACION_DRONES = new T_GENM_OPERADOR_DRONES_LN().prd_det_acreditacion_drone(o_GENM_ACREDITACION_DRONES);
            }

            return PartialView(o_GENM_ACREDITACION_DRONES);
        }

        [HttpPost]
        public JsonResult ListarAcredtacionrDrones(string objnNombre, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ACREDITACION_DRONES> l_GENM_ACREDITACION_DRONES  = new T_GENM_OPERADOR_DRONES_LN().prd_sel_pag_Acreditacion_Drones(objnNombre, page, pageSize);

            pageSize = l_GENM_ACREDITACION_DRONES.Count == 0 ? 0 : l_GENM_ACREDITACION_DRONES[0].TotalVirtual;

            return Json(new { l_GENM_ACREDITACION_DRONES = l_GENM_ACREDITACION_DRONES, pageSize = pageSize });
        }

        [HttpPost]
        public JsonResult OptenerOperador(string XOPERADOR)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            T_GENM_OPERADOR_DRONES o_GENM_OPERADOR_DRONES = null;
            o_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES();
            o_GENM_OPERADOR_DRONES.XID_OPERADOR_DRONES = XOPERADOR;
            try
            {
                o_GENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES_LN().prd_det_operador_drone(o_GENM_OPERADOR_DRONES);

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
                o_GENM_OPERADOR_DRONES = o_GENM_OPERADOR_DRONES
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAcreditacionr(T_GENM_ACREDITACION_DRONES objAcreditacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objAcreditacion.FEC_REG = DateTime.Now;
                objAcreditacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objAcreditacion.XNUMERO_ACREDITACION).Trim().Equals(string.Empty))
                {
                    objAcreditacion.FEC_REG = Variables.FechaHoy;
                    objAcreditacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAcreditacion.FLG_ESTADO = true;
                    result = new T_GENM_OPERADOR_DRONES_LN().prd_inserta_Acreditacion(objAcreditacion);
                }
                else
                {
                    objAcreditacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAcreditacion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_OPERADOR_DRONES_LN().prd_actualiza_Acreditacion(objAcreditacion);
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
    }
}

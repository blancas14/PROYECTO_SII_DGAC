using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class ListaVerificacionDSAController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        public JsonResult PageListaVerificacion(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            int Id_Coordinacion_Tecnica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_pag_lista_verificacion(DESCRIPCION, Id_Coordinacion_Tecnica, page, pageSize);

            pageSize = l_Lista_Verificacion.Count == 0 ? 0 : l_Lista_Verificacion[0].TotalVirtual;

            return Json(new { l_Lista_Verificacion = l_Lista_Verificacion, pageSize = pageSize });
        }

        public ActionResult ListaVerificacion(string Index = "")
        {
            T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = null;

            int Id_Coordinacion_Tecnica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_tipo_Actividad = new List<int>();
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Programada);
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_NoProgramada);
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Complementaria);

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {                
                o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                //o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tipo_insp_ct(Id_Coordinacion_Tecnica).Where(p => p.ID_MOTIVO_INSPECCIONES == (int)EnumMotivoInspeccion.Programada).ToList();
                o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tipo_insp_ct(Id_Coordinacion_Tecnica);
                o_Lista_Verificacion.l_T_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_DS_LN().prd_select_tipo_actividad_ds().Where(p => l_tipo_Actividad.Any( ta => ta == p.ID_TIPO_ACTIVIDAD_DS)).ToList();
                o_Lista_Verificacion.l_T_GENM_DATOS_LISTA_DSA = new T_GENM_DATOS_LISTA_DSA_LN().prd_select_datos_lista();
                o_Lista_Verificacion.l_T_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();
                o_Lista_Verificacion.l_T_GENM_GIRO = new List<T_GENM_GIRO>();
                o_Lista_Verificacion.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                o_Lista_Verificacion.l_T_GEND_LISTA_ASOCIADA_DSA = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = Index;
                o_Lista_Verificacion.FLG_ESTADO = true;
            }
            else
            {
                o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = Index;
                o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_detalle_lista_verifica(o_Lista_Verificacion, Id_Coordinacion_Tecnica);
                //o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION.Where(p => p.ID_MOTIVO_INSPECCIONES == (int)EnumMotivoInspeccion.Programada).ToList();
                o_Lista_Verificacion.l_T_MAE_TIPO_ACTIVIDAD = o_Lista_Verificacion.l_T_MAE_TIPO_ACTIVIDAD.Where(p => l_tipo_Actividad.Any(ta => ta == p.ID_TIPO_ACTIVIDAD_DS)).ToList();
            }

            return PartialView(o_Lista_Verificacion);
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroCT(string Index)
        {
            try
            {
                T_MAE_TIPO_INSPECCION o_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();

                o_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_LN().prd_lista_giro_ct(Index);

                

                return Json(new
                {
                    rpta = true,
                    o_Tipo_Inspeccion = o_Tipo_Inspeccion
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetListaAsociada(int Id_CT = 0)
        {
            try
            {
                List<T_GEND_LISTA_ASOCIADA_DSA> o_ListaVerificacion = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                                
                o_ListaVerificacion = new T_GEND_LISTA_ASOCIADA_DSA_LN().prd_lista_verificacion_dsa(Id_CT);


                return Json(new
                {
                    rpta = true,
                    o_ListaVerificacion = o_ListaVerificacion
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabilitacion(string Id_Giro = "0")
        {
            try
            {
                List<T_GENM_HABILITACION> o_Habilitacion = new List<T_GENM_HABILITACION>();
                
                o_Habilitacion = new T_GENM_HABILITACION_LN().prd_select_habilita_x_giro(Id_Giro);


                return Json(new
                {
                    rpta = true,
                    o_Habilitacion = o_Habilitacion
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
        
        [HttpPost]
        public JsonResult SaveListaVerificacion(T_GENM_LISTA_VERIFICACION_DSA objListaVerificacion)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objListaVerificacion.FEC_REG = DateTime.Now;
                objListaVerificacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objListaVerificacion.XID_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
                {
                    objListaVerificacion.FEC_REG = Variables.FechaHoy;
                    objListaVerificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaVerificacion.XID_TIPO_INSPECCION = String.Join(",", objListaVerificacion.ID_TIPO_INSPECCIONES.ToArray());
                    objListaVerificacion.XID_GIRO = String.Join(",", objListaVerificacion.ID_GIROS.ToArray());
                    objListaVerificacion.XID_HABILITACION = String.Join(",", objListaVerificacion.ID_HABILITACIONES.ToArray());
                    objListaVerificacion.XID_LISTA_ASOCIADA = objListaVerificacion.ID_LISTA_ASOCIADA == null ? "0" : String.Join(",", objListaVerificacion.ID_LISTA_ASOCIADA.ToArray());
                    objListaVerificacion.XID_DATOS_LISTA_DSA = objListaVerificacion.ID_DATO_LISTAS_DSA == null ? "0" : String.Join(",", objListaVerificacion.ID_DATO_LISTAS_DSA.ToArray());
                    objListaVerificacion.XID_TIPO_ACTIVIDAD = String.Join(",", objListaVerificacion.ID_TIPO_ACTIVIDADES.ToArray());
                    result = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_inserta_lista_verificacion(objListaVerificacion);
                }
                else
                {
                    objListaVerificacion.FEC_ACT = Variables.FechaHoy;
                    objListaVerificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaVerificacion.XID_TIPO_INSPECCION = String.Join(",", objListaVerificacion.ID_TIPO_INSPECCIONES.ToArray());
                    objListaVerificacion.XID_GIRO = String.Join(",", objListaVerificacion.ID_GIROS.ToArray());
                    objListaVerificacion.XID_HABILITACION = String.Join(",", objListaVerificacion.ID_HABILITACIONES.ToArray());
                    objListaVerificacion.XID_LISTA_ASOCIADA = objListaVerificacion.ID_LISTA_ASOCIADA == null ? "0" : String.Join(",", objListaVerificacion.ID_LISTA_ASOCIADA.ToArray());
                    objListaVerificacion.XID_DATOS_LISTA_DSA = objListaVerificacion.ID_DATO_LISTAS_DSA == null ? "0" : String.Join(",", objListaVerificacion.ID_DATO_LISTAS_DSA.ToArray());
                    objListaVerificacion.XID_TIPO_ACTIVIDAD = String.Join(",", objListaVerificacion.ID_TIPO_ACTIVIDADES.ToArray());
                    result = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_update_lista_verificacion(objListaVerificacion);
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

        public ActionResult ListaRevisionDSA(string Index = "")
        {
            T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = null;

            int Id_Coordinacion_Tecnica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_tipo_Actividad = new List<int>();
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Programada);
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_NoProgramada);
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Complementaria);

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                //o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tipo_insp_ct(Id_Coordinacion_Tecnica).Where(p => p.ID_MOTIVO_INSPECCIONES == (int)EnumMotivoInspeccion.Programada).ToList();

                o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = Index;
                o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica(o_Lista_Verificacion);
                
                o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tipo_insp_ct(Id_Coordinacion_Tecnica);
                o_Lista_Verificacion.l_T_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_DS_LN().prd_select_tipo_actividad_ds().Where(p => l_tipo_Actividad.Any(ta => ta == p.ID_TIPO_ACTIVIDAD_DS)).ToList();
                o_Lista_Verificacion.l_T_GENM_DATOS_LISTA_DSA = new T_GENM_DATOS_LISTA_DSA_LN().prd_select_datos_lista();
                o_Lista_Verificacion.l_T_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();
                o_Lista_Verificacion.l_T_GENM_GIRO = new List<T_GENM_GIRO>();
                o_Lista_Verificacion.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                o_Lista_Verificacion.l_T_GEND_LISTA_ASOCIADA_DSA = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                o_Lista_Verificacion.REVISION = o_Lista_Verificacion.REVISION + 1;
                o_Lista_Verificacion.FLG_ESTADO = true;
            }

            return PartialView(o_Lista_Verificacion);
        }

        [HttpPost]
        public JsonResult SaveRevisionDSA(T_GENM_LISTA_VERIFICACION_DSA objListaVerificacion)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objListaVerificacion.FEC_REG = DateTime.Now;
                objListaVerificacion.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objListaVerificacion.XID_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
                {
                    objListaVerificacion.FEC_REG = Variables.FechaHoy;
                    objListaVerificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaVerificacion.XID_TIPO_INSPECCION = String.Join(",", objListaVerificacion.ID_TIPO_INSPECCIONES.ToArray());
                    objListaVerificacion.XID_GIRO = String.Join(",", objListaVerificacion.ID_GIROS.ToArray());
                    objListaVerificacion.XID_HABILITACION = String.Join(",", objListaVerificacion.ID_HABILITACIONES.ToArray());
                    objListaVerificacion.XID_LISTA_ASOCIADA = objListaVerificacion.ID_LISTA_ASOCIADA == null ? "0" : String.Join(",", objListaVerificacion.ID_LISTA_ASOCIADA.ToArray());
                    objListaVerificacion.XID_DATOS_LISTA_DSA = objListaVerificacion.ID_DATO_LISTAS_DSA == null ? "0" : String.Join(",", objListaVerificacion.ID_DATO_LISTAS_DSA.ToArray());
                    objListaVerificacion.XID_TIPO_ACTIVIDAD = String.Join(",", objListaVerificacion.ID_TIPO_ACTIVIDADES.ToArray());
                    result = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_inserta_rev_lista_veri(objListaVerificacion);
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

        public ActionResult IndexCT()
        {
            
            ViewBag.CT = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();

            return View();
        }

        [HttpPost]
        public JsonResult getCoordinacion(string In_CT)
        {
            VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA = In_CT;

            return Json(new { rpta = true});
        }

        [HttpGet]
        public ActionResult ExportToExcel()
        {
            string fileName = "Master_Lista_Verificacion" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ".xlsx";

            using (var workbook = new XLWorkbook())
            {
                ListtoDataTableConverter converter = new ListtoDataTableConverter();
                DataTable dt = converter.ToDataTable(new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_master_revision_lv_dsa(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA));

                workbook.Worksheets.Add(dt, "Lista Verificación");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}

using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using Entidades;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class TipoInspeccionController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            var o_Tipo = new T_MAE_TIPO_INSPECCION();
            
            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetTipos(int page, int pageSize, string DESCRIPCION = "")
        {
            var Tipos = new T_MAE_TIPO_INSPECCION_LN().prd_pagina_tipos(page, pageSize, DESCRIPCION);

            int count = (Tipos.Count > 0) ? Tipos[0].TotalVirtual : 0;

            return Json(new { total = count, data = Tipos }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewTipoInspeccion()
        {
            var o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
            o_TipoInspeccion.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();
            o_TipoInspeccion.T_MAE_MOTIVO_INSPECCIONES = new T_MAE_MOTIVO_INSPECCION_LN().prd_select_motivo_inspeccion();

            return PartialView(o_TipoInspeccion);
        }

        [UserSystem]
        public ActionResult EditTipoInspeccion(int ID_TIPO_INSPECCION = 0)
        {
            var o_TipoInspeccion = new T_MAE_TIPO_INSPECCION_LN().prd_get_tipo_inspeccion(ID_TIPO_INSPECCION);
            o_TipoInspeccion.T_MAE_MOTIVO_INSPECCIONES = new T_MAE_MOTIVO_INSPECCION_LN().prd_select_motivo_inspeccion();
            o_TipoInspeccion.ID_MOTIVO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_select_motivo_x_tipo_inspeccion(o_TipoInspeccion.ID_TIPO_INSPECCION);
            o_TipoInspeccion.T_GENM_GIROS = new T_GENM_GIRO_LN().prd_select_giro();
            o_TipoInspeccion.ID_GIRO = new T_MAE_TIPO_INSPECCION_LN().prd_lista_giro_x_tpinspeccion(o_TipoInspeccion.ID_TIPO_INSPECCION);
            o_TipoInspeccion.GIRO = String.Join(",", o_TipoInspeccion.ID_GIRO.ToArray());
            o_TipoInspeccion.T_GENM_COORDINACION_TECNICAS = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordi_in_giro(o_TipoInspeccion.GIRO);
            o_TipoInspeccion.ID_COORDINACION_TECNICAS = new T_MAE_TIPO_INSPECCION_LN().prd_select_coordinacion_x_tipo_inspeccion(o_TipoInspeccion.ID_TIPO_INSPECCION);

            return PartialView(o_TipoInspeccion);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult ComboCoordinacionTecnicas(List<T_GENM_GIRO> objGiro)
        {

            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            T_GENM_GIRO oGiro = new T_GENM_GIRO();
            string varDato = "";

            foreach (T_GENM_GIRO Giro in objGiro)
            {
                varDato = varDato + "," + Giro.ID_GIRO;
            }

            oGiro.XGIRO = varDato.TrimStart(',');

            List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new List<T_GENM_COORDINACION_TECNICA>();

            try
            {
                Coordinaciones = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordi_in_giro(oGiro.XGIRO);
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
                T_GENM_COORDINACION_TECNICAS = Coordinaciones 
            
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SaveTipoInspeccion(T_MAE_TIPO_INSPECCION TipoInspeccion)
        {
            var valido = TryUpdateModel<T_MAE_TIPO_INSPECCION>(TipoInspeccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (TipoInspeccion.ID_TIPO_INSPECCION.ToString() == Variables.ValorFalso)
                    {
                        TipoInspeccion.FEC_REG = Variables.FechaHoy;
                        TipoInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_INSPECCION_LN().prd_create_tipo_inspeccion(TipoInspeccion);
                    }
                    else
                    {
                        TipoInspeccion.FEC_ACT = Variables.FechaHoy;
                        TipoInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_INSPECCION_LN().prd_update_tipo_inspeccion(TipoInspeccion);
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}

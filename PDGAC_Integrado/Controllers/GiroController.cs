using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class GiroController : baseController
    {
        //
        // GET: /TipoDocumento/
        [UserSystem]
        public ActionResult Index()
        {
            var o_Giro = new T_GENM_GIRO();

            return View();
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetGiros(string DESCRIPCION = "")
        {
            var Giros = new T_GENM_GIRO_LN().prd_pagina_giro(DESCRIPCION);

            return Json(new { data = Giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewGiro()
        {
            var o_Giro = new T_GENM_GIRO();
            o_Giro.T_GENM_COORDINACION_TECNICAS = new T_GENM_GIRO_LN().prd_select_coordinacion2();

            return PartialView(o_Giro);
        }

        [UserSystem]
        public ActionResult EditGiro(int ID_GIRO)
        {
            var o_Giro = new T_GENM_GIRO_LN().prd_get_giro(ID_GIRO);
            o_Giro.T_GENM_COORDINACION_TECNICAS = new T_GENM_GIRO_LN().prd_select_coordinacion2();
            o_Giro.ID_COORDINACION_TECNICAS = new T_GENM_GIRO_LN().prd_select_coordinacion_x_giro(ID_GIRO);

            return PartialView(o_Giro);
        }

        //[UserSystem]
        //public ActionResult Giro(string IDGIRO = "")
        //{
        //    T_GENM_GIRO o_GENM_GIRO = null;

        //    if (IDGIRO.Trim().Equals(string.Empty))
        //    {
        //        o_GENM_GIRO = new T_GENM_GIRO();
        //        o_GENM_GIRO.XGIRO = IDGIRO;
        //        o_GENM_GIRO.FLG_ESTADO = true;
        //    }
        //    else
        //    {
        //        o_GENM_GIRO = new T_GENM_GIRO();
        //        o_GENM_GIRO.XGIRO = IDGIRO;
        //        o_GENM_GIRO = new T_GENM_GIRO_LN().prd_detalle_giro(o_GENM_GIRO);
        //    }


        //    if (Request.IsAjaxRequest())
        //    {
        //        return PartialView("_EditarGiro", o_GENM_GIRO);
        //    }

        //    return View(o_GENM_GIRO);
        //}

        //[UserSystem]
        //public ActionResult CoordinacionTecnicas(string XGIRO = "")
        //{
        //    T_GENM_GIRO o_Giro = new T_GENM_GIRO();
        //    o_Giro.T_GENM_COORDINACION_TECNICAS = new T_GENM_GIRO_LN().prd_coordinacion_tecnicas(XGIRO);

        //    List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new T_GENM_GIRO_LN().prd_coordinacion_tecnicas();

        //    return View(Coordinaciones);
        //}

        [UserSystem]
        public ActionResult SaveGiro(T_GENM_GIRO Giro)
        {
            var valido = TryUpdateModel<T_GENM_GIRO>(Giro);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Giro.ID_GIRO.ToString() == Variables.ValorFalso)
                    {
                        Giro.FEC_REG = Variables.FechaHoy;
                        Giro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_GIRO_LN().prd_create_giro(Giro);
                    }
                    else
                    {
                        Giro.FEC_ACT = Variables.FechaHoy;
                        Giro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_GIRO_LN().prd_update_giro(Giro);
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


    //    [UserSystemAttribute]
    //    [HttpPost]
    //    public JsonResult SaveTipoDocumento(T_MAE_TIPO_DOCUMENTO oTIPODOCUMENTO)
    //    {
    //        oTIPODOCUMENTO.FEC_ACT = DateTime.Now;
    //        oTIPODOCUMENTO.FEC_REG = DateTime.Now;
    //        var valido = TryUpdateModel<T_MAE_TIPO_DOCUMENTO>(oTIPODOCUMENTO);
    //        Dictionary<string, object> result = new Dictionary<string, object>();
    //        Dictionary<string, object> lista = new Dictionary<string, object>();
    //        if (valido)
    //        {
    //            try
    //            {
                   
    //                if (oTIPODOCUMENTO.XTIPODOCUMENTO.Trim().Equals(string.Empty))
    //                {
    //                    oTIPODOCUMENTO.FEC_REG = Variables.FechaHoy;
    //                    oTIPODOCUMENTO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
    //                    result = new T_MAE_TIPO_DOCUMENTO_LN().prd_inserta_tipo_documento(oTIPODOCUMENTO);
    //                }
    //                else
    //                {
    //                    oTIPODOCUMENTO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
    //                    oTIPODOCUMENTO.FEC_ACT = Variables.FechaHoy;
    //                    result = new T_MAE_TIPO_DOCUMENTO_LN().prd_actualiza_tipo_documento(oTIPODOCUMENTO);
    //                }
    //                if (!Convert.ToBoolean(result["flag"]))
    //                {
    //                    lista.Add("*", result["message"].ToString());
    //                    return Json(new
    //                    {
    //                        rpta = false,
    //                        errores = lista
    //                    }, JsonRequestBehavior.AllowGet);
    //                }
    //            }
    //            catch (Exception ex)
    //            {
                    
    //                lista.Add("*", ex.Message);
    //                return Json(new
    //                {
    //                    rpta = false,
    //                    errores = lista
    //                }, JsonRequestBehavior.AllowGet);
    //            }
    //        }

    //        return Json(new
    //        {
    //            rpta = valido,
    //            errores = Utiles.GetErrorsFromModelState(ModelState),
    //            url = Url.Action("Index")
    //        }, JsonRequestBehavior.AllowGet);

    //    }

    //}
    }
}




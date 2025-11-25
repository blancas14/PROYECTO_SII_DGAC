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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class IdentificadorDiscoLimitantePAController : baseController
    {
        //
        // GET: /IdentificadorDiscoLimitantePA/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_IDENT_DISCO_LIMITANTE_PA l_T_MAE_IDENT_DISCO_LIMITANTE_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA();
            return View(l_T_MAE_IDENT_DISCO_LIMITANTE_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarIdentDiscoLimitantePA(string objDescripcion, int page = 0, int pagesize = 10)
        {
            List<T_MAE_IDENT_DISCO_LIMITANTE_PA> l_T_MAE_IDENT_DISCO_LIMITANTE_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_pagina_disco_limitante_pa(objDescripcion, page, pagesize);

            pagesize = l_T_MAE_IDENT_DISCO_LIMITANTE_PA.Count == 0 ? 0 : l_T_MAE_IDENT_DISCO_LIMITANTE_PA[0].TotalVirtual;

            return Json(new { l_T_MAE_IDENT_DISCO_LIMITANTE_PA = l_T_MAE_IDENT_DISCO_LIMITANTE_PA, pageSize = pagesize });
        }

        [UserSystemAttribute]
        public ActionResult IdentDiscoLimitantePA(string Index = "")
        {
            T_MAE_IDENT_DISCO_LIMITANTE_PA o_MAE_IDENT_DISCO_LIMITANTE_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA();


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_IDENT_DISCO_LIMITANTE_PA.XIDENT_DISCO_LIMITANTE_PA = Index;
                o_MAE_IDENT_DISCO_LIMITANTE_PA.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_IDENT_DISCO_LIMITANTE_PA.XIDENT_DISCO_LIMITANTE_PA = Index;
                o_MAE_IDENT_DISCO_LIMITANTE_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_detalle_dis_limit_pa(o_MAE_IDENT_DISCO_LIMITANTE_PA);

            }

            return PartialView("IdentDiscoLimitantePA", o_MAE_IDENT_DISCO_LIMITANTE_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveIdentDiscoLimitantePA(T_MAE_IDENT_DISCO_LIMITANTE_PA objIdentDiscoLimitantePA)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objIdentDiscoLimitantePA.FEC_REG = DateTime.Now;
                objIdentDiscoLimitantePA.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objIdentDiscoLimitantePA.XIDENT_DISCO_LIMITANTE_PA).Trim().Equals(string.Empty))
                {
                    objIdentDiscoLimitantePA.FEC_REG = Variables.FechaHoy;
                    objIdentDiscoLimitantePA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_inserta_tipo_lugar_ds(objIdentDiscoLimitantePA);
                }
                else
                {
                    objIdentDiscoLimitantePA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objIdentDiscoLimitantePA.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_actual_disco_limit_pa(objIdentDiscoLimitantePA);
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

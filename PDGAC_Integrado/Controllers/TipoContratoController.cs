using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class TipoContratoController : baseController
    {
        //
        // GET: /TipoContrato/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoContrato(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_CONTRATO> l_REGISTRO = new T_MAE_TIPO_CONTRATO_LN().prd_pagina_tipo_contrato(objDescripcion, page, pageSize);

            pageSize = l_REGISTRO.Count == 0 ? 0 : l_REGISTRO[0].TotalVirtual;

            return Json(new { l_REGISTRO = l_REGISTRO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoContrato(string Index = "")
        {

            ViewBag.LCondicionLaboral = new T_GENM_CONDICION_LABORAL_LN().PRD_PAG_CONDICION_CONTRATO("", 1, 99);

            T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = Index;
            }
            else
            {
                o_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = Index;
                o_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO_LN().prd_detalle_tipo_contrato(o_MAE_TIPO_CONTRATO);

            }

            return PartialView("TipoContrato", o_MAE_TIPO_CONTRATO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoContrato(T_MAE_TIPO_CONTRATO objRegistro)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (DataUtil.NullString(objRegistro.XID_TIPO_CONTRATO).Trim().Equals(string.Empty))
                {
                    objRegistro.FEC_REG = Variables.FechaHoy;
                    objRegistro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_CONTRATO_LN().prd_inserta_tipo_contrato(objRegistro);
                }
                else
                {
                    objRegistro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objRegistro.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_CONTRATO_LN().prd_update_tipo_contrato(objRegistro);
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

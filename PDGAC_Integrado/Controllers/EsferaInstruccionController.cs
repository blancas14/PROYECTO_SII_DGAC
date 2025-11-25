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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EsferaInstruccionController : baseController
    {
        //
        // GET: /EsferaInstruccion/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInstruccion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESFERA_INSTRUCCION> l_REGISTRO = new T_MAE_ESFERA_INSTRUCCION_LN().prd_pagina_esfera(objDescripcion, page, pageSize);

            pageSize = l_REGISTRO.Count == 0 ? 0 : l_REGISTRO[0].TotalVirtual;

            return Json(new { l_REGISTRO = l_REGISTRO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EsferaInstruccion(string Index = "", string Flag = "true")
        {

            T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA_INSTRUCCION = null;
            
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESFERA_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION();
                o_MAE_ESFERA_INSTRUCCION.XID_ESFERA_INSTRUCCION = Index;
                o_MAE_ESFERA_INSTRUCCION.FLG_RESULT = Flag;
            }
            else
            {
                o_MAE_ESFERA_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION();
                o_MAE_ESFERA_INSTRUCCION.XID_ESFERA_INSTRUCCION = Index;
                o_MAE_ESFERA_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION_LN().prd_detalle_instruccion(o_MAE_ESFERA_INSTRUCCION);
                o_MAE_ESFERA_INSTRUCCION.FLG_RESULT = Flag;

            }

            return PartialView("EsferaInstruccion", o_MAE_ESFERA_INSTRUCCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEsferaInstruccion(T_MAE_ESFERA_INSTRUCCION objRegistro)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (DataUtil.NullString(objRegistro.XID_ESFERA_INSTRUCCION).Trim().Equals(string.Empty))
                {
                    objRegistro.FEC_REG = Variables.FechaHoy;
                    objRegistro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_ESFERA_INSTRUCCION_LN().prd_inserta_instruccion(objRegistro);
                }
                else
                {
                    objRegistro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objRegistro.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESFERA_INSTRUCCION_LN().prd_update_instruccion(objRegistro);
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
                flag = objRegistro.FLG_RESULT,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        
    }
}

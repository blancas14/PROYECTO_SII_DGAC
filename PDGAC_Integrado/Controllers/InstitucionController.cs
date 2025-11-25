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
    public class InstitucionController : baseController
    {
        //
        // GET: /Institucion/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInstitucion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_INSTITUCION> l_REGISTRO = new T_MAE_INSTITUCION_LN().prd_pagina_institucion(objDescripcion, page, pageSize);

            pageSize = l_REGISTRO.Count == 0 ? 0 : l_REGISTRO[0].TotalVirtual;

            return Json(new { l_REGISTRO = l_REGISTRO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Institucion(string Index = "")
        {

            T_MAE_INSTITUCION o_MAE_INSTITUCION = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_INSTITUCION = new T_MAE_INSTITUCION();
                o_MAE_INSTITUCION.XID_INSTITUCION = Index;
            }
            else
            {
                o_MAE_INSTITUCION = new T_MAE_INSTITUCION();
                o_MAE_INSTITUCION.XID_INSTITUCION = Index;
                o_MAE_INSTITUCION = new T_MAE_INSTITUCION_LN().prd_detalle_institucion(o_MAE_INSTITUCION);

            }

            return PartialView("Institucion", o_MAE_INSTITUCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInstitucion(T_MAE_INSTITUCION objRegistro)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (DataUtil.NullString(objRegistro.XID_INSTITUCION).Trim().Equals(string.Empty))
                {
                    objRegistro.FEC_REG = Variables.FechaHoy;
                    objRegistro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_INSTITUCION_LN().prd_inserta_institucion(objRegistro);
                }
                else
                {
                    objRegistro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objRegistro.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_INSTITUCION_LN().prd_update_institucion(objRegistro);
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

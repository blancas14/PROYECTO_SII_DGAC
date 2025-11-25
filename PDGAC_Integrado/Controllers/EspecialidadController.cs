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
    public class EspecialidadController : baseController
    {
        //
        // GET: /Especialidad/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEspecialidad(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESPECIALIDAD> l_REGISTRO = new T_MAE_ESPECIALIDAD_LN().prd_pagina_especialidad(objDescripcion, page, pageSize);

            pageSize = l_REGISTRO.Count == 0 ? 0 : l_REGISTRO[0].TotalVirtual;

            return Json(new { l_REGISTRO = l_REGISTRO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Especialidad(string Index = "")
        {

            T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = Index;
            }
            else
            {
                o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = Index;
                o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD_LN().prd_detalle_especialidad(o_MAE_ESPECIALIDAD);

            }

            return PartialView("Especialidad", o_MAE_ESPECIALIDAD);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEspecialidad(T_MAE_ESPECIALIDAD objRegistro)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (DataUtil.NullString(objRegistro.XID_ESPECIALIDAD).Trim().Equals(string.Empty))
                {
                    objRegistro.FEC_REG = Variables.FechaHoy;
                    objRegistro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_ESPECIALIDAD_LN().prd_inserta_especialidad(objRegistro);
                }
                else
                {
                    objRegistro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objRegistro.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESPECIALIDAD_LN().prd_update_especialidad(objRegistro);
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

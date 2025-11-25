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
    [UserSystem]
    public class TipoPermisosAsistenciaController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ListarTipoPermisos(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {
            var lMaeTipoPermiso = new T_MAE_TIPO_PERMISO_ASISTENCIA_LN().prd_pagina_tipo_permiso(new T_MAE_TIPO_PERMISO_ASISTENCIA 
            {
                DESCRIPCION = DESCRIPCION,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lMaeTipoPermiso.Count == 0 ? 0 : lMaeTipoPermiso[0].TotalVirtual;

            return Json(new { data = lMaeTipoPermiso, total = total });
        }

        public ActionResult TipoPermiso(int ID_TIPO_PERMISO_ASISTENCIA = 0)
        {
            var oMaeTipoPermiso = new T_MAE_TIPO_PERMISO_ASISTENCIA();

            if (ID_TIPO_PERMISO_ASISTENCIA != 0)
            {
                oMaeTipoPermiso = new T_MAE_TIPO_PERMISO_ASISTENCIA_LN().prd_obtener_tipo_permiso(ID_TIPO_PERMISO_ASISTENCIA);

                if (oMaeTipoPermiso == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(oMaeTipoPermiso);
        }

        public ActionResult SaveTipoPermiso(T_MAE_TIPO_PERMISO_ASISTENCIA oMaeTipoPermiso)
        {
            var valido = TryUpdateModel<T_MAE_TIPO_PERMISO_ASISTENCIA>(oMaeTipoPermiso);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oMaeTipoPermiso.ID_TIPO_PERMISO_ASISTENCIA.ToString() == Variables.ValorFalso)
                    {
                        oMaeTipoPermiso.FEC_REG = Variables.FechaHoy;
                        oMaeTipoPermiso.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_PERMISO_ASISTENCIA_LN().prd_inserta_tipo_permiso(oMaeTipoPermiso);
                    }
                    else
                    {
                        oMaeTipoPermiso.FEC_ACT = Variables.FechaHoy;
                        oMaeTipoPermiso.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_PERMISO_ASISTENCIA_LN().prd_modificar_tipo_permiso(oMaeTipoPermiso);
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

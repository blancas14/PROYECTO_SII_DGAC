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
    public class TArchivoJIACController : Controller
    {
        //
        // GET: /TArchivoJIAC/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_ARCHIVO_JIAC o_T_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC();

            return View(o_T_MAE_TIPO_ARCHIVO_JIAC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoArchivo(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_ARCHIVO_JIAC> l_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_select_tipo_AchivoJIAC(objDescripcion, page, pageSize);
            pageSize = l_MAE_TIPO_ARCHIVO_JIAC.Count == 0 ? 0 : l_MAE_TIPO_ARCHIVO_JIAC[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_ARCHIVO_JIAC = l_MAE_TIPO_ARCHIVO_JIAC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TArchivoJIAC(string Index = "")
        {
            T_MAE_TIPO_ARCHIVO_JIAC o_MAE_TIPO_ARCHIVO_JIAC = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC();
                o_MAE_TIPO_ARCHIVO_JIAC.XID_TIPO_ARCHIVO_JIAC = Index;
                o_MAE_TIPO_ARCHIVO_JIAC.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC();
                o_MAE_TIPO_ARCHIVO_JIAC.XID_TIPO_ARCHIVO_JIAC = Index;
                o_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_det_TArchivoJIAC(o_MAE_TIPO_ARCHIVO_JIAC);

            }

            return PartialView("_TArchivoJIAC", o_MAE_TIPO_ARCHIVO_JIAC);
        }

        public bool ValidaSaveColorOjo(T_MAE_TIPO_ARCHIVO_JIAC oTipoArchivo)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoArchivo.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC oTipoArchivo)
        {

            var valido = ValidaSaveColorOjo(oTipoArchivo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoArchivo.FEC_REG = DateTime.Now;
                    oTipoArchivo.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoArchivo.XID_TIPO_ARCHIVO_JIAC).Trim().Equals(string.Empty))
                    {
                        oTipoArchivo.FEC_REG = Variables.FechaHoy;
                        oTipoArchivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoArchivo.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_inserta_TArchivoJIAC(oTipoArchivo);
                    }
                    else
                    {
                        oTipoArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoArchivo.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_actualiza_TArchivoJIAC(oTipoArchivo);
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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}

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
    public class TipoActividadCertController : Controller
    {
        //
        // GET: /TipoActividadCert/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA();

            return View(o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA);
        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoActividad(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_ACTIVIDAD_CERTIFICA> l_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN().PRD_SEL_PAG_TIPO_ACT_CERTIF(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_ACTIVIDAD_CERTIFICA.Count == 0 ? 0 : l_MAE_TIPO_ACTIVIDAD_CERTIFICA[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_ACTIVIDAD_CERTIFICA = l_MAE_TIPO_ACTIVIDAD_CERTIFICA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoActividad(string Index = "")
        {
            T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA();
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA = Index;
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA();
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA = Index;
                o_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN().PRD_DET_TIPO_ACTIVIDAD_CERT(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);

            }

            return PartialView("_TipoActividad", o_MAE_TIPO_ACTIVIDAD_CERTIFICA);
        }

        public bool ValidaSaveTipoActividad(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = o_MAE_TIPO_ACTIVIDAD_CERTIFICA.DESC_TIPO_ACTIVIDAD;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESC_TIPO_ACTIVIDAD", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoActividad(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA)
        {

            var valido = ValidaSaveTipoActividad(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_REG = DateTime.Now;
                    o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(o_MAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA).Trim().Equals(string.Empty))
                    {
                        o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_REG = Variables.FechaHoy;
                        o_MAE_TIPO_ACTIVIDAD_CERTIFICA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN().PR_INSERT_ACTIVIDAD_CERT(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);
                    }
                    else
                    {
                        o_MAE_TIPO_ACTIVIDAD_CERTIFICA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN().PRD_ACTUALIZA_TIPO_ACT_CERT(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);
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

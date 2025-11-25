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
    public class AlertaJIACController : Controller
    {
        //
        // GET: /AlertaJIAC/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();

            return View(o_TGENM_ALERTA_JIAC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAlertaJIAC(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ALERTA_JIAC> l_GENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC_LN().prd_sel_pag_alertaJIAC(objDescripcion, page, pageSize);

            pageSize = l_GENM_ALERTA_JIAC.Count == 0 ? 0 : l_GENM_ALERTA_JIAC[0].TotalVirtual;

            return Json(new { l_GENM_ALERTA_JIAC = l_GENM_ALERTA_JIAC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AlertaJIAC(string Index = "")
        {
            T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                o_TGENM_ALERTA_JIAC.XID_ALERTA = Index;
                o_TGENM_ALERTA_JIAC.FLG_ESTADO = true;
                o_TGENM_ALERTA_JIAC.FLG_CORREO = true;
            }
            else
            {
                o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                o_TGENM_ALERTA_JIAC.XID_ALERTA = Index;
                o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC_LN().prd_det_alertaJIAC(o_TGENM_ALERTA_JIAC);
            }

            return PartialView("_AlertaJIAC", o_TGENM_ALERTA_JIAC);
        }

        public JsonResult SaveAlertaJIAC(T_GENM_ALERTA_JIAC objAlertaJIAC)
        {
            var valido = ValidaSaveAlertaJIAC(objAlertaJIAC);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    objAlertaJIAC.FEC_REG = DateTime.Now;
                    objAlertaJIAC.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objAlertaJIAC.XID_ALERTA).Trim().Equals(string.Empty))
                    {
                        objAlertaJIAC.FEC_REG = Variables.FechaHoy;
                        objAlertaJIAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAlertaJIAC.FLG_ESTADO = true;
                        result = new T_GENM_ALERTA_JIAC_LN().prd_inserta_alertaJIAC(objAlertaJIAC);
                    }
                    else
                    {
                        objAlertaJIAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAlertaJIAC.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_ALERTA_JIAC_LN().prd_actualiza_alertaJIAC(objAlertaJIAC);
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

        public bool ValidaSaveAlertaJIAC(T_GENM_ALERTA_JIAC objAlertaJIAC)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objAlertaJIAC.DESCRIPCION;
            string color = objAlertaJIAC.COLOR;

            //evaluamaos mensajes de salida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una descripcion");
            }
            if (color == null)
            {
                ModelState.AddModelError("COLOR", "Debe seleccionar un color");
            }

            return ModelState.IsValid;

        }

    }
}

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
    public class EstadoRPASController : Controller
    {
        //
        // GET: /EstadoRPAS/
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_ESTADO_SOLICITUD_RPAS o_TMAESTADO = new T_MAE_ESTADO_SOLICITUD_RPAS();

            return View(o_TMAESTADO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstado(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_SOLICITUD_RPAS> l_MAE_ESTADO = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().PRD_PAG_ESTADO_RPAS(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO.Count == 0 ? 0 : l_MAE_ESTADO[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO = l_MAE_ESTADO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EstadoRPAS(string Index = "")
        {
            T_MAE_ESTADO_SOLICITUD_RPAS o_TMAE_ESTADO = null;

            o_TMAE_ESTADO = new T_MAE_ESTADO_SOLICITUD_RPAS();
            o_TMAE_ESTADO.XID_ESTADO_SOLICITUD_RPAS = Index;
            o_TMAE_ESTADO = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().PRD_PAG_ESTADO_RPAS("",1,999).Where(x=>x.XID_ESTADO_SOLICITUD_RPAS == o_TMAE_ESTADO.XID_ESTADO_SOLICITUD_RPAS).First();

            return PartialView("_Estado", o_TMAE_ESTADO);
        }

        public JsonResult SaveEstado(T_MAE_ESTADO_SOLICITUD_RPAS objEstado)
        {
            var valido = ValidaSaveEstado(objEstado);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    objEstado.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstado.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().prd_actualiza_estado(objEstado);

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

        public bool ValidaSaveEstado(T_MAE_ESTADO_SOLICITUD_RPAS objEstado)
        {
            ModelState.Clear();
            //declaramos las variables
            string color = objEstado.COLOR;

            //evaluamaos mensajes de salida segun Condicion
            if (color == null)
            {
                ModelState.AddModelError("COLOR", "Debe seleccionar un color");
            }

            return ModelState.IsValid;

        }

    }
}

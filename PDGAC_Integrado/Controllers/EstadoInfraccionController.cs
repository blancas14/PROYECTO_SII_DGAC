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
    public class EstadoInfraccionController : Controller
    {
        //
        // GET: /EstadoInfraccion/

        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_ESTADO_INFRACCION o_TMAESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();

            return View(o_TMAESTADO_INFRACCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoInfraccion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_INFRACCION> l_MAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION_LN().prd_sel_pag_estado_infraccion(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO_INFRACCION.Count == 0 ? 0 : l_MAE_ESTADO_INFRACCION[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO_INFRACCION = l_MAE_ESTADO_INFRACCION, pageSize = pageSize });    
        }

        [UserSystemAttribute]
        public ActionResult EstadoInfraccion(string Index= "")
        {
            T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TMAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                o_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION = Index;
                o_TMAE_ESTADO_INFRACCION.FLG_ESTADO = true;
                o_TMAE_ESTADO_INFRACCION.FLG_EDITAR = true;
            }
            else
            {
                o_TMAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                o_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION = Index;
                o_TMAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION_LN().prd_det_estado_infraccion(o_TMAE_ESTADO_INFRACCION);
            }

            return PartialView("_EstadoInfraccion", o_TMAE_ESTADO_INFRACCION);
        }

        public JsonResult SaveEstadoInfraccion(T_MAE_ESTADO_INFRACCION objEstadoInfraccion)
        {
            var valido = ValidaSaveEstadoInfraccion(objEstadoInfraccion);

            Dictionary<string, object> result = new Dictionary<string,object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if(valido)
            {
                try
                {
                    objEstadoInfraccion.FEC_REG = DateTime.Now;
                    objEstadoInfraccion.FEC_ACT = DateTime.Now;

                    if(DataUtil.NullString(objEstadoInfraccion.XID_ESTADO_INFRACCION).Trim().Equals(string.Empty))
                    {
                        objEstadoInfraccion.FEC_REG = Variables.FechaHoy;
                        objEstadoInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objEstadoInfraccion.FLG_ESTADO = true;
                        result = new T_MAE_ESTADO_INFRACCION_LN().prd_inserta_estado_infraccion(objEstadoInfraccion);
                    }
                    else
                    {
                        objEstadoInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objEstadoInfraccion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_ESTADO_INFRACCION_LN().prd_actualiza_estado_infraccion(objEstadoInfraccion);
                    }

                    if(!Convert.ToBoolean(result["flag"]))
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

        public bool ValidaSaveEstadoInfraccion(T_MAE_ESTADO_INFRACCION objEstadoInfraccion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objEstadoInfraccion.DESCRIPCION;
            string color = objEstadoInfraccion.COLOR;

            //evaluamaos mensajes de salida segun Condicion
            if(descripcion==null)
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

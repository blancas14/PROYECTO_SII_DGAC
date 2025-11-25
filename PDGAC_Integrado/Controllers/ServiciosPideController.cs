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
    public class ServiciosPideController : Controller
    {
        //
        // GET: /ServiciosPide/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_WWSS_SERVICE o_T_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();

            return View(o_T_MAE_WWSS_SERVICE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarService(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_WWSS_SERVICE> l_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE_LN().PRD_SEL_PAG_WWSS_SERVICE(objDescripcion, page, pageSize);

            pageSize = l_MAE_WWSS_SERVICE.Count == 0 ? 0 : l_MAE_WWSS_SERVICE[0].TotalVirtual;

            return Json(new { l_MAE_WWSS_SERVICE = l_MAE_WWSS_SERVICE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult wwssService(string Index = "")
        {
            T_MAE_WWSS_SERVICE o_MAE_WWSS_SERVICE = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();
                o_MAE_WWSS_SERVICE.XID_WWSS_SERVICE = Index;
                o_MAE_WWSS_SERVICE.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();
                o_MAE_WWSS_SERVICE.XID_WWSS_SERVICE = Index;
                o_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE_LN().PRD_DET_WWSS_SERVICE(o_MAE_WWSS_SERVICE);

            }

            return PartialView("_wwssService", o_MAE_WWSS_SERVICE);
        }

        public bool ValidaSavewwssService(T_MAE_WWSS_SERVICE owwssService)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = owwssService.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SavewwssService(T_MAE_WWSS_SERVICE owwssService)
        {
            var valido = ValidaSavewwssService(owwssService);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    owwssService.FEC_REG = DateTime.Now;
                    owwssService.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(owwssService.XID_WWSS_SERVICE).Trim().Equals(string.Empty))
                    {
                        owwssService.FEC_REG = Variables.FechaHoy;
                        owwssService.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        owwssService.FLG_ESTADO = true;
                        result = new T_MAE_WWSS_SERVICE_LN().PRD_INSERTA_WWSS_SERVICE(owwssService);
                    }
                    else
                    {
                        owwssService.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        owwssService.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_WWSS_SERVICE_LN().PRD_ACTUALIZA_WWSS_SERVICE(owwssService);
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

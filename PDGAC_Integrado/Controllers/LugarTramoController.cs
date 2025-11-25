using Entidades;
using Entidades.Base;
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
    public class LugarTramoController : Controller
    {
        //
        // GET: /LugarTramo/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_LUGAR_TRAMO o_T_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();

            return View(o_T_MAE_LUGAR_TRAMO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarLugarTramo(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_LUGAR_TRAMO> l_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO_LN().prd_sel_pag_LugarTramo(objDescripcion, page, pageSize);

            pageSize = l_MAE_LUGAR_TRAMO.Count == 0 ? 0 : l_MAE_LUGAR_TRAMO[0].TotalVirtual;

            return Json(new { l_MAE_LUGAR_TRAMO = l_MAE_LUGAR_TRAMO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult LugarTramo(string Index = "")
        {
            T_MAE_LUGAR_TRAMO l_MAE_LUGAR_TRAMO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();
                l_MAE_LUGAR_TRAMO.XLUGARTRAMO = Index;
                l_MAE_LUGAR_TRAMO.FLG_ESTADO = true;
                l_MAE_LUGAR_TRAMO.FLG_EDITAR = true;
            }
            else
            {
                l_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO();
                l_MAE_LUGAR_TRAMO.XLUGARTRAMO = Index;
                l_MAE_LUGAR_TRAMO = new T_MAE_LUGAR_TRAMO_LN().prd_det_LugarTramo(l_MAE_LUGAR_TRAMO);

            }

            return PartialView("_LugarTramo", l_MAE_LUGAR_TRAMO);
        }

        public bool ValidaSaveLugarTramo(T_MAE_LUGAR_TRAMO oLugarTramo)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oLugarTramo.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveLugarTramo(T_MAE_LUGAR_TRAMO objLugarTramo)
        {

            var valido = ValidaSaveLugarTramo(objLugarTramo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objLugarTramo.FEC_REG = DateTime.Now;
                    objLugarTramo.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objLugarTramo.XLUGARTRAMO).Trim().Equals(string.Empty))
                    {
                        objLugarTramo.FEC_REG = Variables.FechaHoy;
                        objLugarTramo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objLugarTramo.FLG_ESTADO = true;
                        result = new T_MAE_LUGAR_TRAMO_LN().prd_inserta_LugarTramo(objLugarTramo);
                    }
                    else
                    {
                        objLugarTramo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objLugarTramo.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_LUGAR_TRAMO_LN().prd_actualiza_LugarTramo(objLugarTramo);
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


        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarLugarTramoPA(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_MAE_LUGAR_TRAMO_LN().prd_BuscaLugarTramo(Filtro);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }



    }
}

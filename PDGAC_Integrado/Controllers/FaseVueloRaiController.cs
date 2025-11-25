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
    public class FaseVueloRaiController : Controller
    {
        //
        // GET: /FaseVueloRai/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_FASE_VUELO_RAI o_TMAE_FASE_VUELO_RAI = new T_MAE_FASE_VUELO_RAI();
            return View(o_TMAE_FASE_VUELO_RAI);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarFaseVueloRai(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_FASE_VUELO_RAI> l_MAE_FASE_VUELO_RAI = new T_MAE_FASE_VUELO_RAI_LN().prd_sel_pag_FaseVuelo(objDescripcion, page, pageSize);

            pageSize = l_MAE_FASE_VUELO_RAI.Count == 0 ? 0 : l_MAE_FASE_VUELO_RAI[0].TotalVirtual;

            return Json(new { l_MAE_FASE_VUELO_RAI = l_MAE_FASE_VUELO_RAI, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult FaseVueloRai(string Index = "")
        {
            T_MAE_FASE_VUELO_RAI l_MAE_FASE_VUELO_RAI = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_MAE_FASE_VUELO_RAI = new T_MAE_FASE_VUELO_RAI();
                l_MAE_FASE_VUELO_RAI.XID_FASE_VUELO_RAI = Index;
                l_MAE_FASE_VUELO_RAI.FLG_ESTADO = true;
                l_MAE_FASE_VUELO_RAI.FLG_EDITAR = true;
            }
            else
            {
                l_MAE_FASE_VUELO_RAI = new T_MAE_FASE_VUELO_RAI();
                l_MAE_FASE_VUELO_RAI.XID_FASE_VUELO_RAI = Index;
                l_MAE_FASE_VUELO_RAI = new T_MAE_FASE_VUELO_RAI_LN().prd_det_FaseVueloRai(l_MAE_FASE_VUELO_RAI);

            }

            return PartialView("_FaseVueloRai", l_MAE_FASE_VUELO_RAI);
        }

        public bool ValidaSaveFaseVueloRai(T_MAE_FASE_VUELO_RAI oFaseVueloRai)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oFaseVueloRai.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveFaseVueloRai(T_MAE_FASE_VUELO_RAI oFaseVueloRai)
        {

            var valido = ValidaSaveFaseVueloRai(oFaseVueloRai);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oFaseVueloRai.FEC_REG = DateTime.Now;
                    oFaseVueloRai.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oFaseVueloRai.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty))
                    {
                        oFaseVueloRai.FEC_REG = Variables.FechaHoy;
                        oFaseVueloRai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oFaseVueloRai.FLG_ESTADO = true;
                        result = new T_MAE_FASE_VUELO_RAI_LN().prd_inserta_FaseVueloRai(oFaseVueloRai);
                    }
                    else
                    {
                        oFaseVueloRai.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oFaseVueloRai.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_FASE_VUELO_RAI_LN().prd_actualiza_FaseVueloRai(oFaseVueloRai);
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

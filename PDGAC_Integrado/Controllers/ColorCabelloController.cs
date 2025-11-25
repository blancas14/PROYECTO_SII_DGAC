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
    public class ColorCabelloController : baseController
    {
        //
        // GET: /ColoCabello/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_COLOR_CABELLO o_T_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();

            return View(o_T_MAE_COLOR_CABELLO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarColorCabello(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO_LN().prd_sel_pag_color_cabello(objDescripcion, page, pageSize);

            pageSize = l_MAE_COLOR_CABELLO.Count == 0 ? 0 : l_MAE_COLOR_CABELLO[0].TotalVirtual;

            return Json(new { l_MAE_COLOR_CABELLO = l_MAE_COLOR_CABELLO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ColorCabello(string Index = "")
        {
            T_MAE_COLOR_CABELLO o_MAE_COLOR_CABELLO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                o_MAE_COLOR_CABELLO.XID_COLOR_CABELLO = Index;
                o_MAE_COLOR_CABELLO.FLG_ESTADO = true;
                o_MAE_COLOR_CABELLO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                o_MAE_COLOR_CABELLO.XID_COLOR_CABELLO = Index;
                o_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO_LN().prd_det_color_cabello(o_MAE_COLOR_CABELLO);

            }

            return PartialView("_ColorCabello", o_MAE_COLOR_CABELLO);
        }


        public bool ValidaSaveColorCabello(T_MAE_COLOR_CABELLO oColorCabello)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oColorCabello.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveColorCabello(T_MAE_COLOR_CABELLO objColorCabello)
        {

            var valido = ValidaSaveColorCabello(objColorCabello);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if(valido)
            {
                try
                {
                    objColorCabello.FEC_REG = DateTime.Now;
                    objColorCabello.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objColorCabello.XID_COLOR_CABELLO).Trim().Equals(string.Empty))
                    {
                        objColorCabello.FEC_REG = Variables.FechaHoy;
                        objColorCabello.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColorCabello.FLG_ESTADO = true;
                        result = new T_MAE_COLOR_CABELLO_LN().prd_inserta_color_cabello(objColorCabello);
                    }
                    else
                    {
                        objColorCabello.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColorCabello.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_COLOR_CABELLO_LN().prd_actualiza_color_cabello(objColorCabello);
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

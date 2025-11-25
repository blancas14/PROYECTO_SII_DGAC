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
    public class RutaInfraccionController : Controller
    {
        //
        // GET: /RutaInfraccion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_RUTA_INFRACCION o_TMAE_RUTA_INFRACCCION = new T_MAE_RUTA_INFRACCION();

            return View(o_TMAE_RUTA_INFRACCCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarItemInfraccion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_RUTA_INFRACCION> l_MAE_RUTA_INFRACCION = new T_MAE_RUTA_INFRACCION_LN().prd_sel_pag_Item_Infraccion(objDescripcion, page, pageSize);

            pageSize = l_MAE_RUTA_INFRACCION.Count == 0 ? 0 : l_MAE_RUTA_INFRACCION[0].TotalVirtual;

            return Json(new { l_MAE_RUTA_INFRACCION = l_MAE_RUTA_INFRACCION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ItemInfraccion(string Index = "")
        {
            T_MAE_RUTA_INFRACCION o_MAE_RUTA_INFRACCION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_RUTA_INFRACCION = new T_MAE_RUTA_INFRACCION();
                o_MAE_RUTA_INFRACCION.XID_RUTA_INFRACCION = Index;
                o_MAE_RUTA_INFRACCION.FLG_ESTADO = true;
                o_MAE_RUTA_INFRACCION.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_RUTA_INFRACCION = new T_MAE_RUTA_INFRACCION();
                o_MAE_RUTA_INFRACCION.XID_RUTA_INFRACCION = Index;
                o_MAE_RUTA_INFRACCION = new T_MAE_RUTA_INFRACCION_LN().prd_det_ItemInfraccion(o_MAE_RUTA_INFRACCION);

            }

            return PartialView("_ItemInfraccion", o_MAE_RUTA_INFRACCION);
        }

        public bool ValidaSaveItemInfraccion(T_MAE_RUTA_INFRACCION ObjItemInfraccion)
        {
            ModelState.Clear();

            string descripcion = ObjItemInfraccion.DESCRIPCION;

            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingrasar una Descripcion");
            }
            return ModelState.IsValid;
        }

        public JsonResult SaveItemInfraccion(T_MAE_RUTA_INFRACCION ObjItemInfraccion)
        {
            var valido = ValidaSaveItemInfraccion(ObjItemInfraccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if(valido)
            {

                try
                {

                    ObjItemInfraccion.FEC_REG = DateTime.Now;
                    ObjItemInfraccion.FEC_ACT = DateTime.Now;

                    if(DataUtil.NullString(ObjItemInfraccion.XID_RUTA_INFRACCION).Trim().Equals(string.Empty))
                    {
                        ObjItemInfraccion.FEC_REG = Variables.FechaHoy;
                        ObjItemInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        ObjItemInfraccion.FLG_ESTADO = true;
                        result = new T_MAE_RUTA_INFRACCION_LN().prd_Inserta_ItemInfraccion(ObjItemInfraccion);
                    }
                    else
                    {
                        ObjItemInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        ObjItemInfraccion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_RUTA_INFRACCION_LN().prd_Actualiza_ItemInfraccion(ObjItemInfraccion);
                    }

                    if(!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["mesage"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }


                }
                catch(Exception ex)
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

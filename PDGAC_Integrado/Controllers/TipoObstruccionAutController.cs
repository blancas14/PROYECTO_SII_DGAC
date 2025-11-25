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
    public class TipoObstruccionAutController : baseController
    {
        //
        // GET: /TipoObstruccionAut/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_OBSTRUCCION_AUT o_T_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT();
            return View(o_T_MAE_OBSTRUCCION_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoObstruccion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_OBSTRUCCION_AUT> l_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT_LN().PRD_SEL_PAG_TIPO_OBSTRUC_AUT(objDescripcion, page, pageSize);

            pageSize = l_MAE_OBSTRUCCION_AUT.Count == 0 ? 0 : l_MAE_OBSTRUCCION_AUT[0].TotalVirtual;

            return Json(new { l_MAE_OBSTRUCCION_AUT = l_MAE_OBSTRUCCION_AUT, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Obstruccion(string Index = "")
        {
            T_MAE_OBSTRUCCION_AUT o_MAE_OBSTRUCCION_AUT = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT();
                o_MAE_OBSTRUCCION_AUT.XID_OBSTRUCCION_AUT = Index;
                o_MAE_OBSTRUCCION_AUT.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT();
                o_MAE_OBSTRUCCION_AUT.XID_OBSTRUCCION_AUT = Index;
                o_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT_LN().PRD_DET_OBSTRUCCION_AUT(o_MAE_OBSTRUCCION_AUT);

            }

            return PartialView("_Obstruccion", o_MAE_OBSTRUCCION_AUT);
        }

        public bool ValidaSaveObstruccion(T_MAE_OBSTRUCCION_AUT oObstruccion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oObstruccion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveObstruccion(T_MAE_OBSTRUCCION_AUT objObstruccion)
        {

            var valido = ValidaSaveObstruccion(objObstruccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(objObstruccion.XID_OBSTRUCCION_AUT).Trim().Equals(string.Empty))
                    {
                        objObstruccion.FEC_REG = Variables.FechaHoy;
                        objObstruccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objObstruccion.FLG_ESTADO = true;
                        result = new T_MAE_OBSTRUCCION_AUT_LN().PRD_INSERT_TIPO_OBSTRUC_AUT(objObstruccion);
                    }
                    else
                    {
                        objObstruccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objObstruccion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_OBSTRUCCION_AUT_LN().PRD_ACTUALIZA_TIPO_OBSTRUC_AUT(objObstruccion);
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

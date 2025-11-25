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
    public class TipoSuperficieAutController : baseController
    {
        //
        // GET: /TipoSuperficieAut/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_SUPERFICIE_AUT o_T_MAE_SUPERFICIE_AUT = new T_MAE_SUPERFICIE_AUT();
            return View(o_T_MAE_SUPERFICIE_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoSuperficie(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_SUPERFICIE_AUT> l_MAE_SUPERFICIE_AUT = new T_MAE_SUPERFICIE_AUT_LN().PRD_SEL_PAG_TIPO_SUPERF_AUT(objDescripcion, page, pageSize);

            pageSize = l_MAE_SUPERFICIE_AUT.Count == 0 ? 0 : l_MAE_SUPERFICIE_AUT[0].TotalVirtual;

            return Json(new { l_MAE_SUPERFICIE_AUT = l_MAE_SUPERFICIE_AUT, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Superficie(string Index = "")
        {
            T_MAE_SUPERFICIE_AUT o_MAE_SUPERFICIE_AUT = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_SUPERFICIE_AUT = new T_MAE_SUPERFICIE_AUT();
                o_MAE_SUPERFICIE_AUT.XID_SUPERFICIE_AUT = Index;
                o_MAE_SUPERFICIE_AUT.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_SUPERFICIE_AUT = new T_MAE_SUPERFICIE_AUT();
                o_MAE_SUPERFICIE_AUT.XID_SUPERFICIE_AUT = Index;
                o_MAE_SUPERFICIE_AUT = new T_MAE_SUPERFICIE_AUT_LN().PRD_DET_SUPERFICIE_AUT(o_MAE_SUPERFICIE_AUT);

            }

            return PartialView("_Superficie", o_MAE_SUPERFICIE_AUT);
        }

        public bool ValidaSaveSuperficie(T_MAE_SUPERFICIE_AUT oSuperficie)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oSuperficie.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveSuperficie(T_MAE_SUPERFICIE_AUT objSuperficie)
        {

            var valido = ValidaSaveSuperficie(objSuperficie);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(objSuperficie.XID_SUPERFICIE_AUT).Trim().Equals(string.Empty))
                    {
                        objSuperficie.FEC_REG = Variables.FechaHoy;
                        objSuperficie.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objSuperficie.FLG_ESTADO = true;
                        result = new T_MAE_SUPERFICIE_AUT_LN().PRD_INSERT_TIPO_SUPERF_AUT(objSuperficie);
                    }
                    else
                    {
                        objSuperficie.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objSuperficie.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_SUPERFICIE_AUT_LN().PRD_ACTUALIZA_TIPO_SUPERF_AUT(objSuperficie);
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

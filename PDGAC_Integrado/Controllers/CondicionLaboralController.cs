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
    [UserSystemAttribute]
    public class CondicionLaboralController : Controller
    {
        public ActionResult Index()
        {
            T_GENM_CONDICION_LABORAL o_T_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL();

            return View(o_T_GENM_CONDICION_LABORAL);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Listar_CondicionLaboral(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CONDICION_LABORAL> l_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL_LN().PRD_PAG_CONDICION_CONTRATO(objDescripcion, page, pageSize);

            pageSize = l_GENM_CONDICION_LABORAL.Count == 0 ? 0 : l_GENM_CONDICION_LABORAL[0].TotalVirtual;

            return Json(new { l_GENM_CONDICION_LABORAL = l_GENM_CONDICION_LABORAL, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult CondicionLaboral(string Index = "")
        {
            T_GENM_CONDICION_LABORAL o_GENM_CONDICION_LABORAL = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL();
                o_GENM_CONDICION_LABORAL.XID_CONDICION_LABORAL = Index;
                o_GENM_CONDICION_LABORAL.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL();
                o_GENM_CONDICION_LABORAL.XID_CONDICION_LABORAL = Index;
                o_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL_LN().PRD_DET_CONDICION(o_GENM_CONDICION_LABORAL);

            }

            return PartialView("_CondicionLaboral", o_GENM_CONDICION_LABORAL);
        }

        public bool ValidaSaveCondicionLaboral(T_GENM_CONDICION_LABORAL oCondicion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oCondicion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveCondicionLaboral(T_GENM_CONDICION_LABORAL oCondicion)
        {

            var valido = ValidaSaveCondicionLaboral(oCondicion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oCondicion.FEC_REG = DateTime.Now;
                    oCondicion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oCondicion.XID_CONDICION_LABORAL).Trim().Equals(string.Empty))
                    {
                        oCondicion.FEC_REG = Variables.FechaHoy;
                        oCondicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCondicion.FLG_ESTADO = true;
                        result = new T_GENM_CONDICION_LABORAL_LN().PRD_INSERT_CONDICION(oCondicion);
                    }
                    else
                    {
                        oCondicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCondicion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CONDICION_LABORAL_LN().PRD_UPDATE_CONDICION(oCondicion);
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

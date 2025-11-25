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
    public class ComisionSeguroController : Controller
    {
        //
        // GET: /ComisionSeguro/

        public ActionResult Index()
        {
            T_GENM_TIPO_COMISION_SEGURO o_T_GENM_TIPO_COMISION_SEGURO = new T_GENM_TIPO_COMISION_SEGURO();

            return View(o_T_GENM_TIPO_COMISION_SEGURO);
        }

        
        [HttpPost]
        public JsonResult Listar_ComisionSeguro(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_COMISION_SEGURO> l_GENM_TIPO_COMISION_SEGURO = new T_GENM_TIPO_COMISION_SEGURO_LN().PRD_PAG_TIPO_COMISION_SEGURO(objDescripcion, page, pageSize);

            pageSize = l_GENM_TIPO_COMISION_SEGURO.Count == 0 ? 0 : l_GENM_TIPO_COMISION_SEGURO[0].TotalVirtual;

            return Json(new { l_GENM_TIPO_COMISION_SEGURO = l_GENM_TIPO_COMISION_SEGURO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ComisionSeguro(string Index = "")
        {
            T_GENM_TIPO_COMISION_SEGURO o_GENM_TIPO_COMISION_SEGURO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TIPO_COMISION_SEGURO = new T_GENM_TIPO_COMISION_SEGURO();
                o_GENM_TIPO_COMISION_SEGURO.XID_TIPO_COMISION_SEGURO = Index;
                o_GENM_TIPO_COMISION_SEGURO.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TIPO_COMISION_SEGURO = new T_GENM_TIPO_COMISION_SEGURO();
                o_GENM_TIPO_COMISION_SEGURO.XID_TIPO_COMISION_SEGURO = Index;
                o_GENM_TIPO_COMISION_SEGURO = new T_GENM_TIPO_COMISION_SEGURO_LN().PRD_DET_TIPO_COMISION(o_GENM_TIPO_COMISION_SEGURO);

            }

            return PartialView("_ComisionSeguro", o_GENM_TIPO_COMISION_SEGURO);
        }

        public bool ValidaSaveComisionSeguro(T_GENM_TIPO_COMISION_SEGURO oComision)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oComision.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveComisionSeguro(T_GENM_TIPO_COMISION_SEGURO oComision)
        {

            var valido = ValidaSaveComisionSeguro(oComision);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oComision.FEC_REG = DateTime.Now;
                    oComision.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oComision.XID_TIPO_COMISION_SEGURO).Trim().Equals(string.Empty))
                    {
                        oComision.FEC_REG = Variables.FechaHoy;
                        oComision.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oComision.FLG_ESTADO = true;
                        result = new T_GENM_TIPO_COMISION_SEGURO_LN().PRD_INSERT_TIPO_COMISION(oComision);
                    }
                    else
                    {
                        oComision.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oComision.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_TIPO_COMISION_SEGURO_LN().PRD_UPDATE_TIPO_COMISION(oComision);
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

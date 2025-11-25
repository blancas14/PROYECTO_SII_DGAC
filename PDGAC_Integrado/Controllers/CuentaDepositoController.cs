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
    public class CuentaDepositoController : Controller
    {
        //
        // GET: /CuentaDeposito/

        public ActionResult Index()
        {
            T_GENM_TIPO_CUENTA o_T_GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA();

            return View(o_T_GENM_TIPO_CUENTA);
        }

        [HttpPost]
        public JsonResult Listar_CuerntaDeposito(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_CUENTA> GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA_LN().PRD_PAG_TIPO_CUENTA_BANCO(objDescripcion, page, pageSize);

            pageSize = GENM_TIPO_CUENTA.Count == 0 ? 0 : GENM_TIPO_CUENTA[0].TotalVirtual;

            return Json(new { GENM_TIPO_CUENTA = GENM_TIPO_CUENTA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult CuentaDeposito(string Index = "")
        {
            T_GENM_TIPO_CUENTA o_GENM_TIPO_CUENTA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA();
                o_GENM_TIPO_CUENTA.XID_TIPO_CUENTA = Index;
                o_GENM_TIPO_CUENTA.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA();
                o_GENM_TIPO_CUENTA.XID_TIPO_CUENTA = Index;
                o_GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA_LN().PRD_DET_TIPO_CUENTA(o_GENM_TIPO_CUENTA);

            }

            return PartialView("_CuentaDeposito", o_GENM_TIPO_CUENTA);
        }

        public bool ValidaSaveCuentaDeposito(T_GENM_TIPO_CUENTA oTipoCuenta)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoCuenta.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveCuentaDeposito(T_GENM_TIPO_CUENTA oTipoCuenta)
        {

            var valido = ValidaSaveCuentaDeposito(oTipoCuenta);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoCuenta.FEC_REG = DateTime.Now;
                    oTipoCuenta.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoCuenta.XID_TIPO_CUENTA).Trim().Equals(string.Empty))
                    {
                        oTipoCuenta.FEC_REG = Variables.FechaHoy;
                        oTipoCuenta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoCuenta.FLG_ESTADO = true;
                        result = new T_GENM_TIPO_CUENTA_LN().PRD_INSERT_TIPO_CUENTA(oTipoCuenta);
                    }
                    else
                    {
                        oTipoCuenta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoCuenta.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_TIPO_CUENTA_LN().PRD_UPDATE_TIPO_CUENTA(oTipoCuenta);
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

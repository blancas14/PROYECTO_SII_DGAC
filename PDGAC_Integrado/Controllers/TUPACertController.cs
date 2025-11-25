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
    public class TUPACertController : Controller
    {
        //
        // GET: /TipoActividadCert/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TUPA o_T_MAE_TUPA = new T_MAE_TUPA();

            return View(o_T_MAE_TUPA);
        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTUPA(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TUPA> l_MAE_TUPA = new T_MAE_TUPA_LN().PRD_SEL_PAG_TUPA(objDescripcion, page, pageSize);

            pageSize = l_MAE_TUPA.Count == 0 ? 0 : l_MAE_TUPA[0].TotalVirtual;

            return Json(new { l_MAE_TUPA = l_MAE_TUPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TUPA(string Index = "")
        {
            T_MAE_TUPA o_MAE_TUPA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TUPA = new T_MAE_TUPA();
                o_MAE_TUPA.XID_TUPA = Index;
                o_MAE_TUPA.MODULO_CERTIF = true;
                o_MAE_TUPA.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TUPA = new T_MAE_TUPA();
                o_MAE_TUPA.XID_TUPA = Index;
                o_MAE_TUPA = new T_MAE_TUPA_LN().PRD_DET_TUPA(o_MAE_TUPA);

            }

            return PartialView("_TUPA", o_MAE_TUPA);
        }

        public bool ValidaSaveTUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            ModelState.Clear();
            //declaramos las variables
            string codigo = o_MAE_TUPA.CODIGO;
            string descripcion = o_MAE_TUPA.DESCRIPCION;
            string duracion_tramite = o_MAE_TUPA.DURACION_TRAMITE;

            //evaluamos mensajes de salida segun Condicion
            if (codigo == null)
            {
                ModelState.AddModelError("CODIGO", "Debe Ingresar el código");
            }
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una descripción");
            }
            if (duracion_tramite == null)
            {
                o_MAE_TUPA.DURACION_TRAMITE = "";
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTUPA(T_MAE_TUPA o_MAE_TUPA)
        {

            var valido = ValidaSaveTUPA(o_MAE_TUPA);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    o_MAE_TUPA.FEC_REG = DateTime.Now;
                    o_MAE_TUPA.FEC_ACT = DateTime.Now;
                    o_MAE_TUPA.MODULO_CERTIF = true;

                    if (DataUtil.NullString(o_MAE_TUPA.XID_TUPA).Trim().Equals(string.Empty))
                    {
                        o_MAE_TUPA.FEC_REG = Variables.FechaHoy;
                        o_MAE_TUPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_TUPA.FLG_ESTADO = true;
                        o_MAE_TUPA.MODULO_CERTIF = true;
                        result = new T_MAE_TUPA_LN().PR_INSERT_TUPA(o_MAE_TUPA);
                    }
                    else
                    {
                        o_MAE_TUPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_TUPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TUPA_LN().PRD_ACTUALIZA_TUPA(o_MAE_TUPA);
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

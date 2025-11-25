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
    public class TipoParentescoController : Controller
    {
        //
        // GET: /TipoParentesco/


        public ActionResult Index()
        {
            T_MAE_TIPO_PARENTESCO o_T_MAE_TIPO_PARENTESCO = new T_MAE_TIPO_PARENTESCO();

            return View(o_T_MAE_TIPO_PARENTESCO);
        }

        
        [HttpPost]
        public JsonResult Listar_TipoParentesco(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_PARENTESCO> l_MAE_TIPO_PARENTESCO = new T_MAE_TIPO_PARENTESCO_LN().PRD_PAGINA_TIPO_PARENTESCO(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_PARENTESCO.Count == 0 ? 0 : l_MAE_TIPO_PARENTESCO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_PARENTESCO = l_MAE_TIPO_PARENTESCO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoParentesco(string Index = "")
        {
            T_MAE_TIPO_PARENTESCO o_GENM_TITULO_PROFESIONAL = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TITULO_PROFESIONAL = new T_MAE_TIPO_PARENTESCO();
                o_GENM_TITULO_PROFESIONAL.XID_TIPO_PARENTESCO = Index;
                o_GENM_TITULO_PROFESIONAL.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TITULO_PROFESIONAL = new T_MAE_TIPO_PARENTESCO();
                o_GENM_TITULO_PROFESIONAL.XID_TIPO_PARENTESCO = Index;
                o_GENM_TITULO_PROFESIONAL = new T_MAE_TIPO_PARENTESCO_LN().PRD_DET_TIPO_PARENTESCO(o_GENM_TITULO_PROFESIONAL);

            }

            return PartialView("_TipoParentesco", o_GENM_TITULO_PROFESIONAL);
        }

        public bool ValidaSaveTipoParentesco(T_MAE_TIPO_PARENTESCO oTitulo)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTitulo.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoParentesco(T_MAE_TIPO_PARENTESCO oParentesco)
        {

            var valido = ValidaSaveTipoParentesco(oParentesco);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oParentesco.FEC_REG = DateTime.Now;
                    oParentesco.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oParentesco.XID_TIPO_PARENTESCO).Trim().Equals(string.Empty))
                    {
                        oParentesco.FEC_REG = Variables.FechaHoy;
                        oParentesco.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oParentesco.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_PARENTESCO_LN().PRD_INSERT_TIPO_PARENTESCO(oParentesco);
                    }
                    else
                    {
                        oParentesco.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oParentesco.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_PARENTESCO_LN().PRD_UPDATE_TIPO_PARENTESCO(oParentesco);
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

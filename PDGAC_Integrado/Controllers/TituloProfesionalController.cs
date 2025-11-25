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
    public class TituloProfesionalController : Controller
    {
        //
        // GET: /TituloProfesional/

        public ActionResult Index()
        {
            T_GENM_TITULO_PROFESIONAL o_T_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL();

            return View(o_T_GENM_TITULO_PROFESIONAL);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Listar_TituloProfesional(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TITULO_PROFESIONAL> l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL(objDescripcion, page, pageSize);

            pageSize = l_GENM_TITULO_PROFESIONAL.Count == 0 ? 0 : l_GENM_TITULO_PROFESIONAL[0].TotalVirtual;

            return Json(new { l_GENM_TITULO_PROFESIONAL = l_GENM_TITULO_PROFESIONAL, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TituloProfesional(string Index = "")
        {
            T_GENM_TITULO_PROFESIONAL o_GENM_TITULO_PROFESIONAL = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL();
                o_GENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL = Index;
                o_GENM_TITULO_PROFESIONAL.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL();
                o_GENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL = Index;
                o_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_DET_TIPO_MODALIDAD(o_GENM_TITULO_PROFESIONAL);

            }

            return PartialView("_TituloProfesional", o_GENM_TITULO_PROFESIONAL);
        }

        public bool ValidaSaveTituloProfesional(T_GENM_TITULO_PROFESIONAL oTitulo)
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

        public JsonResult SaveTituloProfesional(T_GENM_TITULO_PROFESIONAL oTitulo)
        {

            var valido = ValidaSaveTituloProfesional(oTitulo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTitulo.FEC_REG = DateTime.Now;
                    oTitulo.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTitulo.XID_TITULO_PROFESIONAL).Trim().Equals(string.Empty))
                    {
                        oTitulo.FEC_REG = Variables.FechaHoy;
                        oTitulo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTitulo.FLG_ESTADO = true;
                        result = new T_GENM_TITULO_PROFESIONAL_LN().PRD_INSERT_TITULO_PROF(oTitulo);
                    }
                    else
                    {
                        oTitulo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTitulo.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_TITULO_PROFESIONAL_LN().PRD_UPDATE_TITULO_PROF(oTitulo);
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

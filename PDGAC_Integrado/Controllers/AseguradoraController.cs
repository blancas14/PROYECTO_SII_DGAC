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
    public class AseguradoraController : Controller
    {
        //
        // GET: /Aseguradora/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_COMPANIA_SEGUROS o_T_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();

            return View(o_T_GENM_COMPANIA_SEGUROS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCompaniaAseguradora(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_COMPANIA_SEGUROS> l_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS_LN().prd_sel_pag_CompaniaSeguro(objDescripcion, page, pageSize);

            pageSize = l_GENM_COMPANIA_SEGUROS.Count == 0 ? 0 : l_GENM_COMPANIA_SEGUROS[0].TotalVirtual;

            return Json(new { l_GENM_COMPANIA_SEGUROS = l_GENM_COMPANIA_SEGUROS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Aseguradora(string Index = "")
        {
            T_GENM_COMPANIA_SEGUROS o_GENM_COMPANIA_SEGUROS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();
                o_GENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS = Index;
                o_GENM_COMPANIA_SEGUROS.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();
                o_GENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS = Index;
                o_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS_LN().prd_det_CompaniaSeguro(o_GENM_COMPANIA_SEGUROS);

            }

            return PartialView("_Aseguradora", o_GENM_COMPANIA_SEGUROS);
        }

        public bool ValidaSaveAseguradora(T_GENM_COMPANIA_SEGUROS oGENM_COMPANIA_SEGUROS)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oGENM_COMPANIA_SEGUROS.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveAseguradora(T_GENM_COMPANIA_SEGUROS objAseguradora)
        {

            var valido = ValidaSaveAseguradora(objAseguradora);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objAseguradora.FEC_REG = DateTime.Now;
                    objAseguradora.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objAseguradora.XCOMPANIA_SEGUROS).Trim().Equals(string.Empty))
                    {
                        objAseguradora.FEC_REG = Variables.FechaHoy;
                        objAseguradora.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAseguradora.FLG_ESTADO = true;
                        result = new T_GENM_COMPANIA_SEGUROS_LN().prd_inserta_CompaniaSeguro(objAseguradora);
                    }
                    else
                    {
                        objAseguradora.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAseguradora.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_COMPANIA_SEGUROS_LN().prd_actualiza_CompaniaSeguro(objAseguradora);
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

using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class CiudadController : baseController
    {
        //
        // GET: /Ciudad/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_CIUDAD o_T_GENM_CIUDAD = new T_GENM_CIUDAD();

            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();

            return View(o_T_GENM_CIUDAD);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarCiudad(string objDescripcion, string objPais, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CIUDAD> l_T_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_sel_pag_ciudad(objDescripcion, objPais, page, pageSize);
            pageSize = l_T_GENM_CIUDAD.Count == 0 ? 0 : l_T_GENM_CIUDAD[0].TotalVirtual;

            return Json(new { l_T_GENM_CIUDAD = l_T_GENM_CIUDAD, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult Ciudad(string Index = "")
        {
            T_GENM_CIUDAD o_T_Genm_Ciudad = new T_GENM_CIUDAD();

            o_T_Genm_Ciudad.XCIUDAD = Index;
            o_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_ciudad(o_T_Genm_Ciudad);

            if (Request.IsAjaxRequest())
            {
                return PartialView("Ciudad", o_T_Genm_Ciudad);
            }

            return View(o_T_Genm_Ciudad);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCiudad(T_GENM_CIUDAD objCiudad)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objCiudad.FEC_REG = DateTime.Now;
                objCiudad.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objCiudad.XCIUDAD).Trim().Equals(string.Empty))
                {
                    objCiudad.FEC_REG = Variables.FechaHoy;
                    objCiudad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CIUDAD_LN().prd_inserta_ciudad(objCiudad);
                }
                else
                {
                    objCiudad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCiudad.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_CIUDAD_LN().prd_actualiza_ciudad(objCiudad);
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarCiudad(string XPAIS)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

            try
            {
                l_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(XPAIS);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_GENM_CIUDAD = l_GENM_CIUDAD
            }, JsonRequestBehavior.AllowGet);
        }



    }
}

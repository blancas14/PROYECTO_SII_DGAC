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
    public class HelipuertoController : Controller
    {
        //
        // GET: /Helipuerto/
        public int Id_Pais = (int)UtilFactoria.EnumPaises.Peru;

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_HELIPUERTO o_T_GENM_HELIPUERTO = new T_GENM_HELIPUERTO();

            LlenarCombos();

            return View(o_T_GENM_HELIPUERTO);
        }

        private void LlenarCombos()
        {
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            ViewBag.ListaCiudad = new List<T_GENM_CIUDAD>();
            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SeleccionarPais(string pais)
        {
            int Id_Peru = (int)UtilFactoria.EnumPaises.Peru;
            int Id_Pais = Int32.Parse(CShrapEncryption.DecryptString(pais, VariablesWeb.AuthKey));
            bool rpta;

            if (Id_Pais == Id_Peru)
                rpta = true;
            else
                rpta = false;

            return Json(new { rpta = rpta }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarProvincia(string XDEPARTAMENTO)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();

            try
            {
                l_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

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
                l_GENM_PROVINCIA = l_GENM_PROVINCIA
            }, JsonRequestBehavior.AllowGet);
        }



        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarDistrito(string XPROVINCIA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DISTRITO> l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();

            try
            {
                l_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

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
                l_GENM_DISTRITO = l_GENM_DISTRITO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarHelipuerto(string objHeliPuerto, string objPais, string objDepartamento, string objProvincia, string objDistrito, int page = 0, int pageSize = 10, string txtOaci = "", string txtIata = "")
        {
            List<T_GENM_HELIPUERTO> l_GENM_HELIPUERTO = new T_GENM_HELIPUERTO_LN().prd_sel_pag_helipuerto(objHeliPuerto, objPais, objDepartamento, objProvincia, objDistrito, page, pageSize, txtOaci, txtIata);
            pageSize = l_GENM_HELIPUERTO.Count == 0 ? 0 : l_GENM_HELIPUERTO[0].TotalVirtual;
            return Json(new { l_GENM_HELIPUERTO = l_GENM_HELIPUERTO, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Helipuerto(string IDHELIPUERTO = "")
        {
            T_GENM_HELIPUERTO o_GENM_HELIPUERTO = null;
            ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();

            if (IDHELIPUERTO.Trim().Equals(string.Empty))
            {
                LlenarCombos();
                o_GENM_HELIPUERTO = new T_GENM_HELIPUERTO();
                o_GENM_HELIPUERTO.XHELIPUERTO = IDHELIPUERTO;
            }
            else
            {
                o_GENM_HELIPUERTO = new T_GENM_HELIPUERTO();
                o_GENM_HELIPUERTO.XHELIPUERTO = IDHELIPUERTO;
                o_GENM_HELIPUERTO = new T_GENM_HELIPUERTO_LN().prd_detalle_helipuerto(o_GENM_HELIPUERTO);
                ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(o_GENM_HELIPUERTO.XPAIS);
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_HELIPUERTO.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_HELIPUERTO.XPROVINCIA);
            }



            return PartialView("_EditarHelipuerto", o_GENM_HELIPUERTO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveHelipuerto(T_GENM_HELIPUERTO objHelipuerto)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objHelipuerto.FEC_REG = DateTime.Now;
                objHelipuerto.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objHelipuerto.XHELIPUERTO).Trim().Equals(string.Empty))
                {
                    objHelipuerto.FEC_REG = Variables.FechaHoy;
                    objHelipuerto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_HELIPUERTO_LN().prd_inserta_helipuerto(objHelipuerto);
                }
                else
                {
                    objHelipuerto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objHelipuerto.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_HELIPUERTO_LN().prd_actualiza_helipuerto(objHelipuerto);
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



    }
}

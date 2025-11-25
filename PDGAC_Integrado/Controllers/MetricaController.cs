using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class MetricaController : baseController
    {
        //
        // GET: /Metrica/
        [UserSystem]
        public ActionResult Index()
        {            
            return View();
        }

        [UserSystem]
        public ActionResult Logeo()
        {
            
            
            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            
            T_GENM_METRICA o_Metrica = new T_GENM_METRICA();

            o_Metrica.FECHA_INICIO = new DateTime(date.Year, date.Month, 1);
            o_Metrica.FECHA_FIN = o_Metrica.FECHA_INICIO.AddMonths(1).AddDays(-1);
            o_Metrica.FLG_USUARIO_INTERNO = false;
            o_Metrica.l_T_GENM_USUARIOS = new T_GENM_USUARIO_LN().prd_get_filtros(o_Metrica.FECHA_INICIO.ToString("dd'/'MM'/'yyyy"), o_Metrica.FECHA_FIN.ToString("dd'/'MM'/'yyyy"), o_Metrica.FLG_USUARIO_INTERNO);
            return View(o_Metrica);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetGrafico(string str_fec_ini, string str_fec_fin, int periodo = 1, bool chk_DatosAdicional = false, bool chk_FlgUsuario = false, string Id_Usuario = "")
        {
            bool flag = true;
            string message = "";
            string periodos = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_METRICA> l_Genm_Metrica = new List<T_GENM_METRICA>();

            periodos = periodo == 1 ? EnumPeriodo.days.ToString() : periodo == 2 ? EnumPeriodo.months.ToString() : EnumPeriodo.years.ToString();

            try
            {
                if (!chk_DatosAdicional)
                {
                    l_Genm_Metrica = new T_GENM_METRICA_LN().prd_rpt_metrica(str_fec_ini, str_fec_fin);
                }
                else
                {
                    string Id_Usuarios = Id_Usuario.Equals(string.Empty) == true ? "0" : Id_Usuario;
                    l_Genm_Metrica = new T_GENM_METRICA_LN().prd_rpt_metrica_filtro(str_fec_ini, str_fec_fin, chk_FlgUsuario, Id_Usuarios);
                }
                
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Genm_Metrica = l_Genm_Metrica,
                periodos = periodos
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetUsuariLogeo(string str_fec_ini, string str_fec_fin, bool chk_FlgUsuario = false)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_USUARIO> l_Genm_Usuario = new List<T_GENM_USUARIO>();
                        
            try
            {
                l_Genm_Usuario = new T_GENM_USUARIO_LN().prd_get_filtros(str_fec_ini, str_fec_fin, chk_FlgUsuario);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Genm_Usuario = l_Genm_Usuario
            }, JsonRequestBehavior.AllowGet);

        }

    }
}

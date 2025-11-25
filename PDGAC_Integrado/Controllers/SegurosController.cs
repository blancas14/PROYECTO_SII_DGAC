using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;

namespace PDGAC_Integrado.Controllers
{
    public class SegurosController : Controller
    {

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_SEGUROS o_GENM_SEGUROS = new T_GENM_SEGUROS();
            ViewBag.ListaCompaniaSeguros = new T_GENM_COMPANIA_SEGUROS_LN().prd_select_compañia_seguros();
            ViewBag.ListaTipoCobertura = new T_MAE_TIPO_COBERTURA_SEGURO_LN().prd_select_cobertura_seguro();
            ViewBag.ListaTipoVencimiento = new T_MAE_TIPO_VENCIMIENTO_POLIZA_LN().prd_select_tipo_vencimiento();
            return View(o_GENM_SEGUROS);
        }

        [UserSystemAttribute]
        public JsonResult ListarSeguro(string txtMatricula, string txtRazonSocial, string tipo_poliza, string fec_fin, int page = 0, int pageSize = 10)
        {
            if (fec_fin == null)
                fec_fin = "0";
            List<T_GENM_SEGUROS> l_GENM_SEGUROS = new T_GENM_SEGUROS_LN().prd_sel_seguros(txtMatricula, txtRazonSocial,tipo_poliza, fec_fin, page, pageSize);
            pageSize = l_GENM_SEGUROS.Count == 0 ? 0 : l_GENM_SEGUROS[0].TotalVirtual;
            return Json(new { l_GENM_SEGUROS = l_GENM_SEGUROS, pageSize = pageSize });
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePoliza(List<T_GENM_SEGUROS> objMatricula, T_GENM_SEGUROS oSeguros, List<T_GEND_COBERTURA_SEGURO> objCobertura)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultCobertura = new Dictionary<string, object>();
            string id_Seguros;

            try
            {

                foreach (T_GENM_SEGUROS OBSEGUROS in objMatricula)
                {
                    OBSEGUROS.FEC_ACT = DateTime.Now;
                    OBSEGUROS.FEC_REG = DateTime.Now;
                    // OBBANDEJA.FEC_RECEPCIONADO = DateTime.Now;

                    OBSEGUROS.FEC_REG = Variables.FechaHoy;
                    OBSEGUROS.FEC_ACT = Variables.FechaHoy;
                    OBSEGUROS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBSEGUROS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBSEGUROS.FLG_ESTADO = true;

                    OBSEGUROS.XCOMPANIA_SEGUROS = oSeguros.XCOMPANIA_SEGUROS;
                    OBSEGUROS.FECHA_INICIO_VIGENCIA = oSeguros.FECHA_INICIO_VIGENCIA;
                    OBSEGUROS.FECHA_FIN_VIGENICIA = oSeguros.FECHA_FIN_VIGENICIA;
                    OBSEGUROS.XTIPO_COBERTURA = oSeguros.XTIPO_COBERTURA;
                    OBSEGUROS.LIMITE_GEOGRAFICO = oSeguros.LIMITE_GEOGRAFICO;
                    OBSEGUROS.XTIPO_VENCIMIENTO_POLIZA = oSeguros.XTIPO_VENCIMIENTO_POLIZA;
                    OBSEGUROS.OBSERVACION = oSeguros.OBSERVACION;

                    //OBBANDEJA.FEC_RECEPCIONADO = Variables.FechaHoy;

                    result = new T_GENM_SEGUROS_LN().prd_inserta_seguros(OBSEGUROS);

                    id_Seguros = Convert.ToString(result["Id_Seguros"]);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    foreach (T_GEND_COBERTURA_SEGURO o_T_Gend_Cobertura_seguro in objCobertura)
                    {
                        o_T_Gend_Cobertura_seguro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Cobertura_seguro.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Cobertura_seguro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Cobertura_seguro.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Cobertura_seguro.FLG_ESTADO = true;
                        o_T_Gend_Cobertura_seguro.XSEGUROS = id_Seguros;
                        resultCobertura = new T_GEND_COBERTURA_SEGURO_LN().prd_inserta_cobertura(o_T_Gend_Cobertura_seguro);
                    }


                }


                if (!Convert.ToBoolean(resultCobertura["flag"]))
                {
                    lista.Add("*", resultCobertura["message"].ToString());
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
            //}


            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                //url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oAutorizacion.XPERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DetallePoliza(List<T_GENM_SEGUROS> objMatricula)
        {
            List<T_GENM_SEGUROS> l_seguros = new List<T_GENM_SEGUROS>();
            foreach (T_GENM_SEGUROS OBSEGUROS in objMatricula)
            {
                if (!OBSEGUROS.XSEGUROS.Trim().Equals(string.Empty))
                {
                T_GENM_SEGUROS o_GenmSeguro = new T_GENM_SEGUROS();
                o_GenmSeguro = new T_GENM_SEGUROS_LN().prd_detalle_seguros(OBSEGUROS);

                
                List<T_GEND_COBERTURA_SEGURO> l_Gend_cobertura_Seguro = new List<T_GEND_COBERTURA_SEGURO>();
                l_Gend_cobertura_Seguro = new T_GEND_COBERTURA_SEGURO_LN().prd_detalle_cobertura_seguros(OBSEGUROS);

                    l_seguros.Add(o_GenmSeguro);
                return Json(new
                {
                    rpta = true,
                    errores = Utiles.GetErrorsFromModelState(ModelState),
                    l_seguros = l_seguros,
                    l_Gend_cobertura_Seguro = l_Gend_cobertura_Seguro,
                    //url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oAutorizacion.XPERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
                }, JsonRequestBehavior.AllowGet);

                }
            }

            return Json(new
            {
                rpta = false,
                //errores = Utiles.GetErrorsFromModelState(ModelState),
                //url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oAutorizacion.XPERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystem]
        [HttpGet]
        public ActionResult ExporToExcelRPT(string txtMatricula, string txtRazonSocial, string tipo_poliza, string fec_fin)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Seguros Aeronaúticos.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GENM_SEGUROS_LN().prd_sel_segurosRPT(txtMatricula, txtRazonSocial, tipo_poliza, fec_fin);
            return View();
        }



    }

    



}

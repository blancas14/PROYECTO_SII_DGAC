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
    public class ConsultaInfoAeronaveController : Controller
    {
        //
        // GET: /ConsultaInfoAeronave/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_AERONAVE_PA o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            return View();
        }

        [UserSystemAttribute]
        public ActionResult ListarInformacion(string MATRICULA = "")
        {
            List<BEConsultaInfoAeronavePA> List_ConsultaInformacion = new List<BEConsultaInfoAeronavePA>();

            List_ConsultaInformacion = new T_GENM_AERONAVE_PA_LN().prdListaInformacion(MATRICULA);

            return PartialView("_ListaInformacion", List_ConsultaInformacion);
        }

        [UserSystemAttribute]
        public ActionResult ViewTipoServicio(string xid_aeronave_pa = "", string xid_tipo_servicio_pa="")
        {
            T_MAE_TIPO_SERVICIO_PA o_MAE_TIPO_SERVICIO_PA = new T_MAE_TIPO_SERVICIO_PA();
            o_MAE_TIPO_SERVICIO_PA.XTIPOSERVICIOPA = xid_tipo_servicio_pa;
            o_MAE_TIPO_SERVICIO_PA.XID_AERONAVE_PA = xid_aeronave_pa;
            ViewBag.ListaTipoServicio=new T_MAE_TIPO_SERVICIO_PA_LN().prd_pagina_tipo_servicio_pa("",1,99999);

            return PartialView("_ViewTipoServicio", o_MAE_TIPO_SERVICIO_PA);
        }

        [UserSystemAttribute]
        public ActionResult ViewSistemaPropulsion(string xid_aeronave_pa = "", string XMOTOR_AERONAVE_PA = "")
        {
            T_GENM_MOTOR_AERONAVE_PA o_GENM_MOTOR_AERONAVE_PA = new T_GENM_MOTOR_AERONAVE_PA();
            o_GENM_MOTOR_AERONAVE_PA.XAERONAVE_PA = xid_aeronave_pa;
            o_GENM_MOTOR_AERONAVE_PA.XMOTOR_AERONAVE_PA = XMOTOR_AERONAVE_PA;
            o_GENM_MOTOR_AERONAVE_PA = new T_GENM_MOTOR_AERONAVE_PA_LN().Prd_MSelectMotor(o_GENM_MOTOR_AERONAVE_PA);
            ViewBag.ListaSistemaPropulsion = new T_MAE_SISTEMA_PROPULSION_PA_LN().prd_ListaSistemaPropulsion("");
            ViewBag.Desc_Posicion = o_GENM_MOTOR_AERONAVE_PA.DESCRIPCION_POSICION;
            return PartialView("_ViewSistemaPropulsion", o_GENM_MOTOR_AERONAVE_PA);
        }




        public JsonResult UpdateSistemaPropulsion(T_GENM_MOTOR_AERONAVE_PA o_GENM_MOTOR_AERONAVE_PA)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (o_GENM_MOTOR_AERONAVE_PA != null)
            {
                try
                {
                    o_GENM_MOTOR_AERONAVE_PA.FEC_REG = DateTime.Now;
                    o_GENM_MOTOR_AERONAVE_PA.FEC_ACT = DateTime.Now;

                    o_GENM_MOTOR_AERONAVE_PA.FEC_REG = Variables.FechaHoy;
                    o_GENM_MOTOR_AERONAVE_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_MOTOR_AERONAVE_PA.FLG_ESTADO = true;
                    result = new T_GENM_MOTOR_AERONAVE_PA_LN().UpdateSistemaPropulsion(o_GENM_MOTOR_AERONAVE_PA);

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


        public JsonResult UpdateTipoServicio(T_MAE_TIPO_SERVICIO_PA o_MAE_TIPO_SERVICIO_PA)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (o_MAE_TIPO_SERVICIO_PA!= null)
            {
                try
                {
                    o_MAE_TIPO_SERVICIO_PA.FEC_REG = DateTime.Now;
                    o_MAE_TIPO_SERVICIO_PA.FEC_ACT = DateTime.Now;

                        o_MAE_TIPO_SERVICIO_PA.FEC_REG = Variables.FechaHoy;
                        o_MAE_TIPO_SERVICIO_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_MAE_TIPO_SERVICIO_PA.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_SERVICIO_PA_LN().prd_UpdateTipoServicio(o_MAE_TIPO_SERVICIO_PA);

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

        [UserSystemAttribute]
        public ActionResult PrintPlane(string xid_aeronave_pa = "")
        {
            T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
            o_Aeronave.XAERONAVE_PA = xid_aeronave_pa;
            return PartialView("_PrintPlane", o_Aeronave);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteAeronave(string Id_AeronavePA)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/RptAeronave.rdl";
                beReporte.RUTA_REPORTE = "";

                Id_AeronavePA = CShrapEncryption.DecryptString(Id_AeronavePA, VariablesWeb.AuthKey);

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_AERONAVE_PA", Str_Value = Id_AeronavePA });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult ViewDetailPlane(string xid_aeronave_pa)
        {
            List<BEConsultaInfoAeronavePA> List_ConsultaInformacion = new List<BEConsultaInfoAeronavePA>();
            List_ConsultaInformacion = new T_GENM_AERONAVE_PA_LN().prdListaDetalleAeronave(xid_aeronave_pa);
            List<T_MAE_ANO> l_Ano = new T_MAE_ANO_LN().prd_cb_Ano().OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION)).ToList();

            ViewBag.l_Ano = l_Ano;
            ViewBag.TITULO = "Detalle de Parte Mensual";
            ViewBag.MATRICULA = List_ConsultaInformacion[0].MATRICULA;
            ViewBag.DESC_TIPO_AERONAVE = List_ConsultaInformacion[0].DESC_TIPO_AERONAVE;
            ViewBag.DESC_SERVICIO = List_ConsultaInformacion[0].DESC_SERVICIO;
            ViewBag.RAZON_SOCIAL = List_ConsultaInformacion[0].RAZON_SOCIAL;

            ViewBag.XID_AERONAVE_PA = List_ConsultaInformacion[0].XID_AERONAVE_PA;

            return View(List_ConsultaInformacion);
        }


        







    }
}

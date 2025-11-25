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
    public class AeronaveParteMensualPADMController : baseController
    {
        //
        // GET: /AeronaveParteMensualPADM/

        [UserSystemAttribute]
        public ActionResult IndexParteAeronave()
        {

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();
            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
            //Lista el Tipo de Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio
            ComboTipoServicioPA();
            //Lista el Estado de la Aeronave
            ComboEstadoAeronavePA();
            
            return View(l_GENM_CONSULBANDEJAEMPRESA);

        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaBandejaEmpresa(string objtxtRazonSocial, string objtxtMatricula, string objtxtSerie, string objfiltro_Tipo_Aeronave, string objfiltro_Tipo_Servicio, string objfiltro_Estado_Aeronave, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new T_GENM_BANDEJA_LN().prd_sel_aero_emp_padm(objtxtRazonSocial, objtxtMatricula, objtxtSerie, objfiltro_Tipo_Aeronave, objfiltro_Tipo_Servicio, objfiltro_Estado_Aeronave, page, pageSize);

            pageSize = l_GENM_CONSULBANDEJAEMPRESA.Count == 0 ? 0 : l_GENM_CONSULBANDEJAEMPRESA[0].TotalVirtual;

            return Json(new { l_GENM_CONSULBANDEJAEMPRESA = l_GENM_CONSULBANDEJAEMPRESA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public JsonResult ListarParteAeronaveHistorico(string objCONTREGISTRO, string objSITUACION, string objMES, string objAnio, int page = 0, int pageSize = 10)
        {

            List<T_GENM_PARTE_AERONAVE_PA> l_T_Genm_Parte_Aeronave_PA = new T_GENM_PARTE_AERONAVE_PA_LN().prd_sel_pag_parte_aeronave(objCONTREGISTRO, objSITUACION, objMES, objAnio, page, pageSize);

            pageSize = l_T_Genm_Parte_Aeronave_PA.Count == 0 ? 0 : l_T_Genm_Parte_Aeronave_PA[0].TotalVirtual;

            return Json(new { l_T_Genm_Parte_Aeronave_PA = l_T_Genm_Parte_Aeronave_PA, pageSize = pageSize });

        }

        [UserSystemAttribute]
        public ActionResult DatosParteAeronave(string Index, string ParteAeronave = "", string flg_editar="")
        {
            T_GENM_PARTE_AERONAVE_PA o_T_Genm_Parte_Aeronave_PA = new T_GENM_PARTE_AERONAVE_PA();

            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);

            ViewBag.ListaSituacion = new T_MAE_SITUACION_AERONAVE_PA_LN().prd_sel_situac_aeronave_pa();

            /*LLENA MES Y AÑO*/

            List<T_GENM_PARTE_AERONAVE_PA> l_T_MAE_ANO = new List<T_GENM_PARTE_AERONAVE_PA>();
            l_T_MAE_ANO = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = l_T_MAE_ANO.Where(p => Convert.ToInt32(p.XDESANO) <= Convert.ToInt32(DateTime.Now.Year));


            if (DataUtil.NullString(ParteAeronave).Trim().Equals(string.Empty))
            {
                o_T_Genm_Parte_Aeronave_PA.MATRICULA = l_T_Genm_Aeronave_PA[0].MATRICULA.Trim();
                o_T_Genm_Parte_Aeronave_PA.NUMERO_SERIE = l_T_Genm_Aeronave_PA[0].NUMERO_SERIE.Trim();
                o_T_Genm_Parte_Aeronave_PA.MODELO = l_T_Genm_Aeronave_PA[0].XFABRIMODEL.Trim();
                o_T_Genm_Parte_Aeronave_PA.XCONTREGISTRO = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO.Trim();
                o_T_Genm_Parte_Aeronave_PA.XAERONAVE_PA = Index;

                /*SITUACION DE LA AERONAVE*/

                o_T_Genm_Parte_Aeronave_PA.XTIPO_SITUACION = CShrapEncryption.EncryptString(l_T_Genm_Aeronave_PA[0].XTIPO_SITUACION.Trim(), VariablesWeb.AuthKey);

                /*HORAS_AEROANVE*/
                string HORAS_AERONAVE = l_T_Genm_Aeronave_PA[0].HORAS_AERONAVE.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].HORAS_AERONAVE.ToString();
                string MINUTOS_VUELO = l_T_Genm_Aeronave_PA[0].MINUTOS_VUELO.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].MINUTOS_VUELO.ToString();
                string DESDEULTOVER_HORA = l_T_Genm_Aeronave_PA[0].TSO_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].TSO_HORA.ToString();
                string DESDEULTOVER_MINU = l_T_Genm_Aeronave_PA[0].TSO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].TSO_MINUTO.ToString();
                string LIMITEULTOVER_HORA = l_T_Genm_Aeronave_PA[0].TBO_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].TBO_HORA.ToString();
                string LIMITEULTOVER_MINU = l_T_Genm_Aeronave_PA[0].TBO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].TBO_MINUTO.ToString();
                string OPERACION_HORA = l_T_Genm_Aeronave_PA[0].REMANENTE_TOH_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].REMANENTE_TOH_HORA.ToString();
                string OPERACION_MINU = l_T_Genm_Aeronave_PA[0].REMANENTE_TOH_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].REMANENTE_TOH_MINUTO.ToString();


                /*CICLOS_AEROANVE*/
                string CICLOS_AERONAVE = l_T_Genm_Aeronave_PA[0].CICLOS_AERONAVE.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].CICLOS_AERONAVE.ToString();
                string CICLOS_DESDEULTIOVER = l_T_Genm_Aeronave_PA[0].CSO_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].CSO_HORA.ToString();
                string CICLOS_LIMITEULTIOVER = l_T_Genm_Aeronave_PA[0].CBO_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].CBO_HORA.ToString();
                string CICLOS_OPERACION = l_T_Genm_Aeronave_PA[0].REMANENTE_COH_HORA.Equals(string.Empty) == true ? "0" : l_T_Genm_Aeronave_PA[0].REMANENTE_COH_HORA.ToString();

                /*MES Y AÑO A INGRESAR*/

                string XMES = l_T_Genm_Aeronave_PA[0].XMES;
                string XANO = l_T_Genm_Aeronave_PA[0].XANO;

                o_T_Genm_Parte_Aeronave_PA.HORA_TOTAL_ANTERIOR_HORA = Convert.ToInt32(HORAS_AERONAVE);
                o_T_Genm_Parte_Aeronave_PA.HORA_TOTAL_ANTERIOR_MINUTO = Convert.ToInt32(MINUTOS_VUELO);
                o_T_Genm_Parte_Aeronave_PA.HORA_ULTIMO_OH_HORA = Convert.ToInt32(DESDEULTOVER_HORA);
                o_T_Genm_Parte_Aeronave_PA.HORA_ULTIMO_OH_MINUTO = Convert.ToInt32(DESDEULTOVER_MINU);
                o_T_Genm_Parte_Aeronave_PA.HORA_LIMITE_OH_HORA = Convert.ToInt32(LIMITEULTOVER_HORA);
                o_T_Genm_Parte_Aeronave_PA.HORA_LIMITE_OH_MINUTO = Convert.ToInt32(LIMITEULTOVER_MINU);
                o_T_Genm_Parte_Aeronave_PA.HORA_OPERACION_HORA = Convert.ToInt32(OPERACION_HORA);
                o_T_Genm_Parte_Aeronave_PA.HORA_OPERACION_MINUTO = Convert.ToInt32(OPERACION_MINU);
                o_T_Genm_Parte_Aeronave_PA.HORA_FECHA_TURM = l_T_Genm_Aeronave_PA[0].XFECHA_TURNM;

                o_T_Genm_Parte_Aeronave_PA.CICLO_TOTAL_ANTERIOR = Convert.ToInt32(CICLOS_AERONAVE);
                o_T_Genm_Parte_Aeronave_PA.CICLO_ULTIMO_OH = Convert.ToInt32(CICLOS_DESDEULTIOVER);
                o_T_Genm_Parte_Aeronave_PA.CICLO_LIMITE_OH = Convert.ToInt32(CICLOS_LIMITEULTIOVER);
                o_T_Genm_Parte_Aeronave_PA.CICLO_OPERACION = Convert.ToInt32(CICLOS_OPERACION);
                o_T_Genm_Parte_Aeronave_PA.CICLO_FECHA_TURM = l_T_Genm_Aeronave_PA[0].XFECHA_CURM;

                o_T_Genm_Parte_Aeronave_PA.FECHA_INFORMACION = DateTime.Now;
                o_T_Genm_Parte_Aeronave_PA.XPARTE_AERONAVE_PA = ParteAeronave;

                o_T_Genm_Parte_Aeronave_PA.XDESMES = XMES;
                o_T_Genm_Parte_Aeronave_PA.XDESANO = XANO;


                o_T_Genm_Parte_Aeronave_PA.FLG_EDITAR = "1";


                //EVALUAMOS SI LA DISPONIBILIDAD DE HORAS YA ES 0

                if(Convert.ToInt32(OPERACION_HORA)+Convert.ToInt32(OPERACION_MINU)==0)
                {
                    o_T_Genm_Parte_Aeronave_PA.HORA_OPERACION_HORA = Convert.ToInt32(LIMITEULTOVER_HORA);
                    o_T_Genm_Parte_Aeronave_PA.HORA_OPERACION_MINUTO = Convert.ToInt32(LIMITEULTOVER_MINU);
                }

                if (Convert.ToInt32(CICLOS_OPERACION) == 0)
                {
                    o_T_Genm_Parte_Aeronave_PA.CICLO_OPERACION = Convert.ToInt32(CICLOS_LIMITEULTIOVER);
                }



            }
            else
            {

                o_T_Genm_Parte_Aeronave_PA.XPARTE_AERONAVE_PA = ParteAeronave;
                o_T_Genm_Parte_Aeronave_PA = new T_GENM_PARTE_AERONAVE_PA_LN().prd_detalle_parte_aeronave_pa(o_T_Genm_Parte_Aeronave_PA);
                o_T_Genm_Parte_Aeronave_PA.FLG_EDITAR = flg_editar;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("DatosParteAeronave", o_T_Genm_Parte_Aeronave_PA);
            }

            return View(o_T_Genm_Parte_Aeronave_PA);
        }

        [UserSystemAttribute]
        public JsonResult SaveDatosParteAeronave(T_GENM_PARTE_AERONAVE_PA dataParteAeronave)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(dataParteAeronave.XPARTE_AERONAVE_PA).Trim().Equals(string.Empty))
                {
                    dataParteAeronave.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteAeronave.FEC_REG = Variables.FechaHoy;
                    dataParteAeronave.FLG_ESTADO = true;

                    result = new T_GENM_PARTE_AERONAVE_PA_LN().prd_inserta_parte_aero_pa(dataParteAeronave);

                }
                else
                {
                    dataParteAeronave.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteAeronave.FEC_ACT = Variables.FechaHoy;
                    dataParteAeronave.FLG_ESTADO = true;

                    result = new T_GENM_PARTE_AERONAVE_PA_LN().prd_actualiza_parte_aero_pa(dataParteAeronave);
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
                newidaeronave = CShrapEncryption.EncryptString(result["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult ListaDatosParteAeronave(string Index)
        {
            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            l_T_Genm_Aeronave_PA[0].XAERONAVE_PA = Index;

            List<T_GENM_PARTE_AERONAVE_PA> l_T_MAE_ANO = new List<T_GENM_PARTE_AERONAVE_PA>();

            l_T_MAE_ANO = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            ViewBag.ListaSituacion = new T_MAE_SITUACION_AERONAVE_PA_LN().prd_sel_situac_aeronave_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = l_T_MAE_ANO.Where(p => Convert.ToInt32(p.XDESANO)<=Convert.ToInt32(DateTime.Now.Year));

            if (Request.IsAjaxRequest())
            {
                return PartialView("ListaDatosParteAeronave", l_T_Genm_Aeronave_PA[0]);
            }

            return View(l_T_Genm_Aeronave_PA);
        }

        private void ComboTipoAeronavePA()
        {
            List<T_MAE_TIPO_AERONAVE_PA> tipoaeronavepa = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.Listatipoaeronavepa = tipoaeronavepa;
        }

        private void ComboTipoServicioPA()
        {
            List<T_MAE_TIPO_SERVICIO_PA> tiposerviciopa = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();
            ViewBag.Listatiposerviciopa = tiposerviciopa;
        }

        private void ComboEstadoAeronavePA()
        {
            List<T_MAE_ESTADO_AERONAVE_PA> estadoaeronave = new T_MAE_ESTADO_AERONAVE_PA_LN().prd_select_estado_aeronave_pa();
            ViewBag.Listaestadoaeronave = estadoaeronave;
        }

        public JsonResult DeleteParte(string xid_parte_AeronavePA)
        {

            T_GENM_PARTE_AERONAVE_PA o_T_GENM_PARTE_AERONAVE_PA = new T_GENM_PARTE_AERONAVE_PA();

            o_T_GENM_PARTE_AERONAVE_PA.XPARTE_AERONAVE_PA = xid_parte_AeronavePA;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


                try
                {
                    o_T_GENM_PARTE_AERONAVE_PA.FEC_ACT = DateTime.Now;

                    o_T_GENM_PARTE_AERONAVE_PA.FEC_ACT = Variables.FechaHoy;
                    o_T_GENM_PARTE_AERONAVE_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_GENM_PARTE_AERONAVE_PA.FLG_ESTADO = true;

                    result = new T_GENM_PARTE_AERONAVE_PA_LN().Prd_Delete_ParteMensual(o_T_GENM_PARTE_AERONAVE_PA);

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
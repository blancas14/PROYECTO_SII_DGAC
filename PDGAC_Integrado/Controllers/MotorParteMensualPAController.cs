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
    public class MotorParteMensualPAController : baseController
    {
        //
        // GET: /MotorParteMensualPA/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult ListaDatosParteMotor(string Index)
        {
            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            ViewData["XMATRICULA_"] = l_T_Genm_Aeronave_PA[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_T_Genm_Aeronave_PA[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_T_Genm_Aeronave_PA[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_T_Genm_Aeronave_PA[0].XFABRIMODEL;
            ViewData["XPERSONAJURIDICA_"] = l_T_Genm_Aeronave_PA[0].XPERSONAJURIDICA;
            ViewData["XCONREGISTRO_"] = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO;

            ViewData["XAERONAVEPA_"] = Index;

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;
            if (ViewBag.IDPERSONAJURIDICA == null)
            {
                ViewData["Valida_Cancelar"] = '0';
            }
            else {
                ViewData["Valida_Cancelar"] = '1';
            }

            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaParteMotor(string objAeronave, int page = 0, int pageSize = 10)
        {

            List<T_GENM_MOTOR_AERONAVE_PA> l_GENM_MOTOR_AERONAVEPA = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_sel_pag_motor_aero_pa(objAeronave, page, pageSize);

            pageSize = l_GENM_MOTOR_AERONAVEPA.Count == 0 ? 0 : l_GENM_MOTOR_AERONAVEPA[0].TotalVirtual;

            return Json(new { l_GENM_MOTOR_AERONAVEPA = l_GENM_MOTOR_AERONAVEPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ParteMotor(string Index = "", string Xindex = "", string Item = "")
        {
            T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA = new T_GENM_PARTE_MOTOR_PA();
            List<T_GENM_PARTE_AERONAVE_PA> l_ano = new List<T_GENM_PARTE_AERONAVE_PA>();

            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Xindex);
            ViewData["XMATRICULA_"] = l_T_Genm_Aeronave_PA[0].MATRICULA;
            ViewData["XRAZONSOCIAL_"] = l_T_Genm_Aeronave_PA[0].XRAZONSOCIAL;
            ViewData["XCONTREGISTRO"] = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO;

            ViewData["XIDMOTORAERONAVE"] = Index;
            ViewData["XITEM_"] = Item;

            ViewBag.ListaSituacion = new T_MAE_SITUACION_MOTOR_PA_LN().prd_sel_situac_motor_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();

            l_ano = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            ViewBag.ListaAno = l_ano.Where(p=>Convert.ToInt16(p.XDESANO)<=DateTime.Now.Year);


            ViewBag.ListaSerie = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_select_HSeries(l_T_Genm_Aeronave_PA[0].XCONTREGISTRO, Item);


            return PartialView("ParteMotor", o_TGENM_PARTEMOTORPA);

        }

        [UserSystemAttribute]
        public JsonResult ListarSelectParteMotor(string objCONTREGISTRO, string objITEM, string objSITUACION, string objMES, string objAnio, string objSerie, int page = 0, int pageSize = 10)
        {

            List<T_GENM_PARTE_MOTOR_PA> l_GENM_PARTEMOTOR = new T_GENM_PARTE_MOTOR_PA_LN().prd_sel_pag_parte_motor_pa(objCONTREGISTRO, objITEM, objSITUACION, objMES, objAnio, objSerie, page, pageSize);

            pageSize = l_GENM_PARTEMOTOR.Count == 0 ? 0 : l_GENM_PARTEMOTOR[0].TotalVirtual;

            return Json(new { l_GENM_PARTEMOTOR = l_GENM_PARTEMOTOR, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult DatosParteMotor(string Index, string IndexParte = "", string flg_editar = "0", string XMOTOR_AERONAVE_PA="")
        {
            T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA = null;

            List<T_GENM_MOTOR_AERONAVE_PA> l_T_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_detalle_motor_aeronave_pa(Index);

            ViewBag.ListaSituacion = new T_MAE_SITUACION_MOTOR_PA_LN().prd_sel_situac_motor_pa();

            ViewData["XNUMEROSERIE_"] = l_T_Genm_Motor_Aeronave_PA[0].NUMERO_SERIE;
            ViewData["XFABRICANTE_"] = l_T_Genm_Motor_Aeronave_PA[0].DESCRIPCION_FABRICANTE;
            ViewData["XMODELO_"] = l_T_Genm_Motor_Aeronave_PA[0].DESCRIPCION_MODELO;            
            ViewData["XPOSICIONMOTOR_"] = l_T_Genm_Motor_Aeronave_PA[0].DESCRIPCION_POSICION;

            /*LLENA MES Y AÑO*/

            List<T_GENM_PARTE_AERONAVE_PA> l_T_MAE_ANO = new List<T_GENM_PARTE_AERONAVE_PA>();
            l_T_MAE_ANO = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = l_T_MAE_ANO.Where(p => Convert.ToInt32(p.XDESANO) <= Convert.ToInt32(DateTime.Now.Year));



            if (DataUtil.NullString(IndexParte).Trim().Equals(string.Empty))
            {

                o_TGENM_PARTEMOTORPA = new T_GENM_PARTE_MOTOR_PA();

                o_TGENM_PARTEMOTORPA.XTIPO_SITUACION = l_T_Genm_Motor_Aeronave_PA[0].XID_SITUACION_MOTOR_LAST_PARTE;


                /*HORAS_MOTOR*/
                string TSN_HORA = l_T_Genm_Motor_Aeronave_PA[0].TSN.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TSN.ToString();
                string TSN_MINUTO = l_T_Genm_Motor_Aeronave_PA[0].TSN_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TSN_MINUTO.ToString();
                string TBO_HORA = l_T_Genm_Motor_Aeronave_PA[0].TBO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TBO.ToString();
                string TBO_MINUTO = l_T_Genm_Motor_Aeronave_PA[0].TBO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TBO_MINUTO.ToString();
                string TSO_HORA = l_T_Genm_Motor_Aeronave_PA[0].TSO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TSO.ToString();
                string TSO_MINUTO = l_T_Genm_Motor_Aeronave_PA[0].TSO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].TSO_MINUTO.ToString();
                string OPERACION_HORA = l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_HORAS.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_HORAS.ToString();
                string OPERACION_MINUTO = l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_MINUTO.ToString();

                /*CICLOS_MOTOR*/
                string TOTAL_CSN = l_T_Genm_Motor_Aeronave_PA[0].CSN.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].CSN.ToString();
                string TOTAL_CBO = l_T_Genm_Motor_Aeronave_PA[0].CBO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].CBO.ToString();
                string TOTAL_CSO = l_T_Genm_Motor_Aeronave_PA[0].CSO.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].CSO.ToString();
                string TOTAL_OPERACION = l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_CICLOS.Equals(string.Empty) == true ? "0" : l_T_Genm_Motor_Aeronave_PA[0].REMANENTE_CICLOS.ToString();

                /*MES Y AÑO A INGRESAR*/

                string XMES = l_T_Genm_Motor_Aeronave_PA[0].XMES;
                string XANO = l_T_Genm_Motor_Aeronave_PA[0].XANO;

                o_TGENM_PARTEMOTORPA.HORA_TOTAL_ANTERIOR_HORA = Convert.ToInt32(TSN_HORA);
                o_TGENM_PARTEMOTORPA.HORA_TOTAL_ANTERIOR_MINUTO = Convert.ToInt32(TSN_MINUTO);
                o_TGENM_PARTEMOTORPA.HORA_LIMITE_OH_HORA = Convert.ToInt32(TBO_HORA);
                o_TGENM_PARTEMOTORPA.HORA_LIMITE_OH_MINUTO = Convert.ToInt32(TBO_MINUTO);
                o_TGENM_PARTEMOTORPA.HORA_ULTIMO_OH_HORA = Convert.ToInt32(TSO_HORA);
                o_TGENM_PARTEMOTORPA.HORA_ULTIMO_OH_MINUTO = Convert.ToInt32(TSO_MINUTO);
                o_TGENM_PARTEMOTORPA.HORA_OPERACION_HORA = Convert.ToInt32(OPERACION_HORA);
                o_TGENM_PARTEMOTORPA.HORA_OPERACION_MINUTO = Convert.ToInt32(OPERACION_MINUTO);
                o_TGENM_PARTEMOTORPA.HORA_FECHA_TURM = l_T_Genm_Motor_Aeronave_PA[0].XFECHA_TURNM;

                o_TGENM_PARTEMOTORPA.CICLO_TOTAL_ANTERIOR = Convert.ToInt32(TOTAL_CSN);
                o_TGENM_PARTEMOTORPA.CICLO_LIMITE_OH = Convert.ToInt32(TOTAL_CBO);
                o_TGENM_PARTEMOTORPA.CICLO_ULTIMO_OH = Convert.ToInt32(TOTAL_CSO);
                o_TGENM_PARTEMOTORPA.CICLO_OPERACION = Convert.ToInt32(TOTAL_OPERACION);
                o_TGENM_PARTEMOTORPA.CICLO_FECHA_TURM = l_T_Genm_Motor_Aeronave_PA[0].XFECHA_CURM;

                o_TGENM_PARTEMOTORPA.FECHA_INFORMACION = DateTime.Now;
                o_TGENM_PARTEMOTORPA.XPARTE_MOTOR_PA = IndexParte;

                o_TGENM_PARTEMOTORPA.XDESMES = XMES;
                o_TGENM_PARTEMOTORPA.XDESANO = XANO;

                o_TGENM_PARTEMOTORPA.FLG_EDITAR = "1";

                //EVALUAMOS SI LA DISPONIBILIDAD DE HORAS YA ES 0

                if (Convert.ToInt32(OPERACION_HORA) + Convert.ToInt32(OPERACION_MINUTO) == 0)
                {
                    o_TGENM_PARTEMOTORPA.HORA_OPERACION_HORA = Convert.ToInt32(TBO_HORA);
                    o_TGENM_PARTEMOTORPA.HORA_OPERACION_MINUTO = Convert.ToInt32(TBO_MINUTO);
                }

                if (Convert.ToInt32(TOTAL_OPERACION) == 0)
                {
                    o_TGENM_PARTEMOTORPA.CICLO_OPERACION = Convert.ToInt32(TOTAL_CBO);
                }


            }
            else
            {

                List<T_GENM_MOTOR_AERONAVE_PA> l_T_Genm_Motor_Aeronave_PA_Ant = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_detalle_motor_aeronave_pa(XMOTOR_AERONAVE_PA);
                ViewData["XNUMEROSERIE_"] = l_T_Genm_Motor_Aeronave_PA_Ant[0].NUMERO_SERIE;
                ViewData["XFABRICANTE_"] = l_T_Genm_Motor_Aeronave_PA_Ant[0].DESCRIPCION_FABRICANTE;
                ViewData["XMODELO_"] = l_T_Genm_Motor_Aeronave_PA_Ant[0].DESCRIPCION_MODELO;
                ViewData["XPOSICIONMOTOR_"] = l_T_Genm_Motor_Aeronave_PA_Ant[0].DESCRIPCION_POSICION;

                o_TGENM_PARTEMOTORPA = new T_GENM_PARTE_MOTOR_PA();
                o_TGENM_PARTEMOTORPA.XPARTE_MOTOR_PA = IndexParte;
                o_TGENM_PARTEMOTORPA = new T_GENM_PARTE_MOTOR_PA_LN().prd_detalle_parte_motor_pa(o_TGENM_PARTEMOTORPA);
                o_TGENM_PARTEMOTORPA.FLG_EDITAR = flg_editar;
            }

            

            /*SITUACION AERONAVE*/
            ViewBag.MATRICULA = l_T_Genm_Motor_Aeronave_PA[0].MATRICULA;
            ViewBag.SITUACION_AERONAVE = l_T_Genm_Motor_Aeronave_PA[0].DESCRIPCION_INSPECCION;
            

            return PartialView("DatosParteMotor", o_TGENM_PARTEMOTORPA);
        }

        [UserSystemAttribute]
        public JsonResult SaveDatosParteMotor(T_GENM_PARTE_MOTOR_PA dataParteMotor)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(dataParteMotor.XPARTE_MOTOR_PA).Trim().Equals(string.Empty))
                {
                    dataParteMotor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteMotor.FEC_REG = Variables.FechaHoy;
                    dataParteMotor.FLG_ESTADO = true;

                    result =  new T_GENM_PARTE_MOTOR_PA_LN().prd_inserta_parte_motor_pa(dataParteMotor);

                }
                else
                {
                    dataParteMotor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteMotor.FEC_ACT = Variables.FechaHoy;

                    result =  new T_GENM_PARTE_MOTOR_PA_LN().prd_actualiza_parte_motor_pa(dataParteMotor);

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


        public JsonResult DeleteParte(string xid_parte_MotorPA)
        {

            T_GENM_PARTE_MOTOR_PA o_T_GENM_PARTE_MOTOR_PA = new T_GENM_PARTE_MOTOR_PA();

            o_T_GENM_PARTE_MOTOR_PA.XPARTE_MOTOR_PA = xid_parte_MotorPA;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                o_T_GENM_PARTE_MOTOR_PA.FEC_ACT = DateTime.Now;

                o_T_GENM_PARTE_MOTOR_PA.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_PARTE_MOTOR_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PARTE_MOTOR_PA.FLG_ESTADO = true;

                result = new T_GENM_PARTE_MOTOR_PA_LN().Prd_Delete_ParteMensual(o_T_GENM_PARTE_MOTOR_PA);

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

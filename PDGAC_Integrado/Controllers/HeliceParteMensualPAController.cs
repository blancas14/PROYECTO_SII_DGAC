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
    public class HeliceParteMensualPAController : baseController
    {
        //
        // GET: /HeliceParteMensualPA/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult ListaDatosParteHelice(string Index)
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
            else
            {
                ViewData["Valida_Cancelar"] = '1';
            }

            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaParteHelice(string objAeronave, int page = 0, int pageSize = 10)
        {

            List<T_GENM_HELICES_PA> l_GENM_HELICE_AERONAVEPA = new T_GENM_HELICES_PA_LN().prd_select_pag_helices_pa(objAeronave, page, pageSize);

            pageSize = l_GENM_HELICE_AERONAVEPA.Count == 0 ? 0 : l_GENM_HELICE_AERONAVEPA[0].TotalVirtual;
            

            return Json(new { l_GENM_HELICE_AERONAVEPA = l_GENM_HELICE_AERONAVEPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ParteHelice(string Index = "", string Xindex = "", string Item = "")
        {
            T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA = new T_GENM_PARTE_HELICES_PA();

            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Xindex);
            ViewData["XMATRICULA_"] = l_T_Genm_Aeronave_PA[0].MATRICULA;
            ViewData["XRAZONSOCIAL_"] = l_T_Genm_Aeronave_PA[0].XRAZONSOCIAL;
            ViewData["XCONTREGISTRO"] = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO;

            ViewData["XIDHELICEAERONAVE"] = Index;
            ViewData["XITEM_"] = Item;

            ViewBag.ListaSituacion = new T_MAE_SITUACION_HELICE_PA_LN().prd_sel_situac_helice_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            return PartialView("ParteHelice", o_TGENM_PARTEHELICEPA);

        }

        [UserSystemAttribute]
        public JsonResult ListarSelectParteHelice(string objCONTREGISTRO, string objITEM, string objSITUACION, string objMES, string objAnio, int page = 0, int pageSize = 10)
        {

            List<T_GENM_PARTE_HELICES_PA> l_GENM_PARTEHELICE = new T_GENM_PARTE_HELICES_PA_LN().prd_sel_pag_parte_helice_pa(objCONTREGISTRO, objITEM, objSITUACION, objMES, objAnio, page, pageSize);

            pageSize = l_GENM_PARTEHELICE.Count == 0 ? 0 : l_GENM_PARTEHELICE[0].TotalVirtual;

            return Json(new { l_GENM_PARTEHELICE = l_GENM_PARTEHELICE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult DatosParteHelice(string Index, string IndexParte = "", string flg_editar = "0")
        {
            T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA = null;

            List<T_GENM_HELICES_PA> l_T_Genm_Helice_Aeronave_PA = new T_GENM_HELICES_PA_LN().prd_detalle_helice_aeronave_pa(Index);

            ViewBag.ListaSituacion = new T_MAE_SITUACION_HELICE_PA_LN().prd_sel_situac_helice_pa();

            ViewData["XNUMEROSERIE_"] = l_T_Genm_Helice_Aeronave_PA[0].NUMERO_SERIE;
            ViewData["XFABRICANTE_"] = l_T_Genm_Helice_Aeronave_PA[0].DESCRIPCION_FABRICANTE;
            ViewData["XMODELO_"] = l_T_Genm_Helice_Aeronave_PA[0].DESCRIPCION_MODELO;
            ViewData["XPOSICIONMOTOR_"] = l_T_Genm_Helice_Aeronave_PA[0].DESCRIPCION_POSICION;

            /*LLENA MES Y AÑO*/

            List<T_GENM_PARTE_AERONAVE_PA> l_T_MAE_ANO = new List<T_GENM_PARTE_AERONAVE_PA>();
            l_T_MAE_ANO = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = l_T_MAE_ANO.Where(p => Convert.ToInt32(p.XDESANO) <= Convert.ToInt32(DateTime.Now.Year));

            if (DataUtil.NullString(IndexParte).Trim().Equals(string.Empty))
            {

                o_TGENM_PARTEHELICEPA = new T_GENM_PARTE_HELICES_PA();

                o_TGENM_PARTEHELICEPA.XTIPO_SITUACION = l_T_Genm_Helice_Aeronave_PA[0].XID_SITUACION_HELICE_LAST_PARTE;

                /*HORAS_HELICE*/
                string TSN_HORA = l_T_Genm_Helice_Aeronave_PA[0].TSN.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TSN.ToString();
                string TSN_MINUTO = l_T_Genm_Helice_Aeronave_PA[0].TSN_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TSN_MINUTO.ToString();
                string TBO_HORA = l_T_Genm_Helice_Aeronave_PA[0].TBO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TBO.ToString();
                string TBO_MINUTO = l_T_Genm_Helice_Aeronave_PA[0].TBO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TBO_MINUTO.ToString();
                string TSO_HORA = l_T_Genm_Helice_Aeronave_PA[0].TSO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TSO.ToString();
                string TSO_MINUTO = l_T_Genm_Helice_Aeronave_PA[0].TSO_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].TSO_MINUTO.ToString();
                string OPERACION_HORA = l_T_Genm_Helice_Aeronave_PA[0].REMANENTE_HORAS.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].REMANENTE_HORAS.ToString();
                string OPERACION_MINUTO = l_T_Genm_Helice_Aeronave_PA[0].REMANENTE_MINUTO.Equals(string.Empty) == true ? "0" : l_T_Genm_Helice_Aeronave_PA[0].REMANENTE_MINUTO.ToString();


                /*MES Y AÑO A INGRESAR*/

                string XMES = l_T_Genm_Helice_Aeronave_PA[0].XMES;
                string XANO = l_T_Genm_Helice_Aeronave_PA[0].XANO;

                o_TGENM_PARTEHELICEPA.HORA_TOTAL_ANTERIOR_HORA = Convert.ToInt32(TSN_HORA);
                o_TGENM_PARTEHELICEPA.HORA_TOTAL_ANTERIOR_MINUTO = Convert.ToInt32(TSN_MINUTO);
                o_TGENM_PARTEHELICEPA.HORA_LIMITE_OH_HORA = Convert.ToInt32(TBO_HORA);
                o_TGENM_PARTEHELICEPA.HORA_LIMITE_OH_MINUTO = Convert.ToInt32(TBO_MINUTO);
                o_TGENM_PARTEHELICEPA.HORA_ULTIMO_OH_HORA = Convert.ToInt32(TSO_HORA);
                o_TGENM_PARTEHELICEPA.HORA_ULTIMO_OH_MINUTO = Convert.ToInt32(TSO_MINUTO);
                o_TGENM_PARTEHELICEPA.HORA_OPERACION_HORA = Convert.ToInt32(OPERACION_HORA);
                o_TGENM_PARTEHELICEPA.HORA_OPERACION_MINUTO = Convert.ToInt32(OPERACION_MINUTO);
                o_TGENM_PARTEHELICEPA.HORA_FECHA_TURM = l_T_Genm_Helice_Aeronave_PA[0].XFECHA_TURNM;


                o_TGENM_PARTEHELICEPA.FECHA_INFORMACION = DateTime.Now;
                o_TGENM_PARTEHELICEPA.XPARTE_HELICES_PA = IndexParte;

                o_TGENM_PARTEHELICEPA.XDESMES = XMES;
                o_TGENM_PARTEHELICEPA.XDESANO = XANO;

                o_TGENM_PARTEHELICEPA.FLG_EDITAR = "1";

                if (Convert.ToInt32(OPERACION_HORA) + Convert.ToInt32(OPERACION_MINUTO) == 0)
                {
                    o_TGENM_PARTEHELICEPA.HORA_OPERACION_HORA = Convert.ToInt32(TBO_HORA);
                    o_TGENM_PARTEHELICEPA.HORA_OPERACION_MINUTO = Convert.ToInt32(TBO_MINUTO);
                }

                /*if (Convert.ToInt32(TOTAL_OPERACION) == 0)
                {
                    o_TGENM_PARTEMOTORPA.CICLO_OPERACION = Convert.ToInt32(TOTAL_CBO);
                }
                 */

            }
            else
            {
                o_TGENM_PARTEHELICEPA = new T_GENM_PARTE_HELICES_PA();
                o_TGENM_PARTEHELICEPA.XPARTE_HELICES_PA = IndexParte;
                o_TGENM_PARTEHELICEPA = new T_GENM_PARTE_HELICES_PA_LN().prd_detalle_parte_helice_pa(o_TGENM_PARTEHELICEPA);
                o_TGENM_PARTEHELICEPA.FLG_EDITAR = flg_editar;
            }


            /*SITUACION AERONAVE*/
            ViewBag.MATRICULA = l_T_Genm_Helice_Aeronave_PA[0].XMATRICULA;
            ViewBag.SITUACION_AERONAVE = l_T_Genm_Helice_Aeronave_PA[0].DESCRIPCION_INSPECCION;

            return PartialView("DatosParteHelice", o_TGENM_PARTEHELICEPA);
        }

        [UserSystemAttribute]
        public JsonResult SaveDatosParteHelice(T_GENM_PARTE_HELICES_PA dataParteHelice)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                if (DataUtil.NullString(dataParteHelice.XPARTE_HELICES_PA).Trim().Equals(string.Empty))
                {
                    dataParteHelice.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteHelice.FEC_REG = Variables.FechaHoy;
                    dataParteHelice.FLG_ESTADO = true;

                    result = new T_GENM_PARTE_HELICES_PA_LN().prd_inserta_parte_helices_pa(dataParteHelice);

                }
                else
                {
                    dataParteHelice.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    dataParteHelice.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_PARTE_HELICES_PA_LN().prd_update_parte_helices_pa(dataParteHelice);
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

        public JsonResult DeleteParte(string xid_parte_HelicePA)
        {

            T_GENM_PARTE_HELICES_PA o_T_GENM_PARTE_HELICES_PA = new T_GENM_PARTE_HELICES_PA();

            o_T_GENM_PARTE_HELICES_PA.XPARTE_HELICES_PA = xid_parte_HelicePA;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                o_T_GENM_PARTE_HELICES_PA.FEC_ACT = DateTime.Now;

                o_T_GENM_PARTE_HELICES_PA.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_PARTE_HELICES_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PARTE_HELICES_PA.FLG_ESTADO = true;

                result = new T_GENM_PARTE_HELICES_PA_LN().Prd_Delete_ParteMensual(o_T_GENM_PARTE_HELICES_PA);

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

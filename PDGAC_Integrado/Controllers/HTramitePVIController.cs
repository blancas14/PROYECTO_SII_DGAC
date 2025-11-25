using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class HTramitePVIController : Controller
    {
        //
        // GET: /HTramitePVI/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            
            #region ESTADOS COMPROMETIDOS
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION_ARCHIVADO = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> new_L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();

            L_MAE_SITUACION_ARCHIVADO.Add(new T_MAE_PV_SITUACION_PERMISO
            {
                ID_PV_SITUACION_PERMISO = (int)EnumSituacionPermiso.DESAPROBADO,
                DESCRIPCION_ESP = "DESAPROBADO"
            });
            L_MAE_SITUACION_ARCHIVADO.Add(new T_MAE_PV_SITUACION_PERMISO
            {
                ID_PV_SITUACION_PERMISO = (int)EnumSituacionPermiso.EMITIDO,
                DESCRIPCION_ESP = "EMITIDO"
            });

            L_MAE_SITUACION = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999);

            var query = from Situacion in L_MAE_SITUACION
                        join archivado in L_MAE_SITUACION_ARCHIVADO on Situacion.ID_PV_SITUACION_PERMISO equals archivado.ID_PV_SITUACION_PERMISO
                        select new
                        {
                            ID_SITUACION_PERMISO_AUT = Situacion.ID_PV_SITUACION_PERMISO,
                            COLOR = Situacion.COLOR,
                            DESCRIPCION = Situacion.DESCRIPCION_ESP,
                        };

            foreach (var item in query)
            {
                T_MAE_PV_SITUACION_PERMISO obj = new T_MAE_PV_SITUACION_PERMISO();
                obj.ID_PV_SITUACION_PERMISO = item.ID_SITUACION_PERMISO_AUT;
                obj.DESCRIPCION_ESP = item.DESCRIPCION;
                obj.COLOR = item.COLOR;
                new_L_MAE_SITUACION.Add(obj);
            }
            #endregion

            o_GENM_PERMISO_VUELO_AUT.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;

            ViewBag.TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");

            return View(o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystem]
        public ActionResult IndexSobrevuelo()
        {
            #region ESTADOS COMPROMETIDOS
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION_ARCHIVADO = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> new_L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();

            L_MAE_SITUACION_ARCHIVADO.Add(new T_MAE_PV_SITUACION_PERMISO
            {
                ID_PV_SITUACION_PERMISO = (int)EnumSituacionPermiso.DESAPROBADO,
                DESCRIPCION_ESP = "DESAPROBADO"
            });
            L_MAE_SITUACION_ARCHIVADO.Add(new T_MAE_PV_SITUACION_PERMISO
            {
                ID_PV_SITUACION_PERMISO = (int)EnumSituacionPermiso.EMITIDO,
                DESCRIPCION_ESP = "EMITIDO"
            });

            L_MAE_SITUACION = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999);

            var query = from Situacion in L_MAE_SITUACION
                        join archivado in L_MAE_SITUACION_ARCHIVADO on Situacion.ID_PV_SITUACION_PERMISO equals archivado.ID_PV_SITUACION_PERMISO
                        select new
                        {
                            ID_SITUACION_PERMISO_AUT = Situacion.ID_PV_SITUACION_PERMISO,
                            COLOR = Situacion.COLOR,
                            DESCRIPCION = Situacion.DESCRIPCION_ESP,
                        };

            foreach (var item in query)
            {
                T_MAE_PV_SITUACION_PERMISO obj = new T_MAE_PV_SITUACION_PERMISO();
                obj.ID_PV_SITUACION_PERMISO = item.ID_SITUACION_PERMISO_AUT;
                obj.DESCRIPCION_ESP = item.DESCRIPCION;
                obj.COLOR = item.COLOR;
                new_L_MAE_SITUACION.Add(obj);
            }
            #endregion

            T_GENM_PV_SOLICITUD_PERMISO o_GENM_SOL_PERMIS_INTERNACI_PV = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_SOL_PERMIS_INTERNACI_PV.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;
            ViewBag.TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");

            return View(o_GENM_SOL_PERMIS_INTERNACI_PV);
        }

        [UserSystem]
        public ActionResult ListarHSolicitudPVI(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            List<BETramitePVN> l_TramitePVN = new T_GENM_AUTORIZACION_LN().PRD_LISTA_BANDEJA_HTRAMITE_PVI(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2);
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarHConceptoPagoOnlinePVI(string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            //LISTA PERMISO DE VUELO INTERNACIONAL
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().prd_pag_Hconcepto_pago_online(TIPO_AUTORIZACION,NRO_TRAMITE,RAZON_SOCIAL,SOLICITANTE,OPERADOR, page, pageSize, 2);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult TrazabilidadPVSobrevuelo(string XID_PERMISO_VUELO = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_SOL_PERMIS_INTERNACI_PV = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_SOL_PERMIS_INTERNACI_PV.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_SOL_PERMIS_INTERNACI_PV = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_SOL_PERMIS_INTERNACI_PV);

            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_SOL_PERMIS_INTERNACI_PV.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));

            #endregion

            //PERMISO DE VUELO DESAPROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_SOL_PERMIS_INTERNACI_PV.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            //PERMISO DE VUELO DESAPROBADO
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_SOL_PERMIS_INTERNACI_PV.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_SOL_PERMIS_INTERNACI_PV.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;

            return View(o_GENM_SOL_PERMIS_INTERNACI_PV);
        }

        [UserSystemAttribute]
        public ActionResult TrazabilidadPV(string XID_PERMISO_VUELO = "", string XCONT_PERMISO = "")
        {
            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO = XCONT_PERMISO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));

            #endregion

            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;

            return View(o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult SituacionPVN(string xid = "")
        {
            int cant_areas = 0;
            int area_jefe = 0;
            int cant_aprobaciones_success = 0;

            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
            string xid_area_evaluadora = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
            o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_SITUACION_SOLICITUD_PVN(xid, xid_area_evaluadora);

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = xid;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
            T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
            List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
            T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

            foreach (T_MAE_PV_AREA_EVALUACION item_Area in o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT)
            {
                o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Area.XID_PV_AREA_EVALUACION;
                o_T_MAE_AREA_EVALUACION_AUT.ID_PV_AREA_EVALUACION = item_Area.ID_PV_AREA_EVALUACION;
                o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = item_Area.DESCRIPCION;

                l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();
                foreach (T_GENM_PV_AUTOR_EVALUACION item_Evaluador in item_Area.l_GENM_PV_AUTOR_EVALUACION.Where(p => p.XID_PV_AREA_EVALUACION == item_Area.XID_PV_AREA_EVALUACION))
                {
                    o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                    o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = item_Evaluador.XID_PV_AUTOR_EVALUACION;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = item_Evaluador.XID_USUARIO;
                    o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = item_Evaluador.NOMBRE_EVALUADOR;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Evaluador.XID_PV_AREA_EVALUACION;
                    o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = item_Evaluador.COORDINACION;
                    o_GENM_AUTOR_EVALUACION_AUT.FLG_RESPONDIDO = item_Evaluador.FLG_RESPONDIDO;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT = item_Evaluador.XID_HDERIVACION_PERMISO_AUT;

                    o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO = item_Evaluador.FLG_APROBADO;

                    if (o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO)
                        cant_aprobaciones_success++;


                    string foto = "";

                    DirectoryEntry DomainUser = ValidDirectory.UserEntry(item_Evaluador.LOGIN);

                    if (DomainUser != null)
                    {
                        foto = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                    }
                    else
                    {
                        foto = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                    }

                    l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                }

                o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
            }
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = xid;
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

            ViewBag.OBSERVACION = DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION).Length == 0 ? "-" : DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION);
            ViewBag.Fecha_Deriva = o_GENM_DERIVACION_PERMISO_AUT.FEC_REG.Year == 1 ? "-" : o_GENM_DERIVACION_PERMISO_AUT.FEC_REG.ToString("dd/MM/yyyy hh:mm:ss tt");
            ViewBag.USUARIO_SOLICITA = DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA).Length == 0 ? "-" : DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA);

            /**************************************************/
            /*VERIFICAMOS LA OPCION DE DERIVAR AL DIRECTOR DCA*/
            /**************************************************/

            //Cantidad de cant_areas colaboradoras (excepto el area del jefe)
            cant_areas = o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Where(p => p.ID_PV_AREA_EVALUACION != (int)EnumEvaluador.DCA).Count();
            //contar el area del jefe
            area_jefe = o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Where(p => p.ID_PV_AREA_EVALUACION == (int)EnumEvaluador.DCA).Count();

            if (area_jefe > 0)
            {
                ViewBag.FLG_DERIVA_DIRECTOR = false;
                ViewBag.APROBAR_PVN = true;
                ViewBag.IMPRIMIR_PVN = true;
            }
            else
            {
                if (cant_areas == cant_aprobaciones_success)
                    ViewBag.FLG_DERIVA_DIRECTOR = true;
                else
                    ViewBag.FLG_DERIVA_DIRECTOR = false;

                ViewBag.APROBAR_PVN = false;
                ViewBag.IMPRIMIR_PVN = false;
            }

            //PERMISO DE VUELO COMPROMETIDO
            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));

            #endregion

            //PERMISO DE VUELO APROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;

            List<T_MAE_PV_SITUACION_PERMISO> l_situacion = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999).Where(p => p.XID_PV_SITUACION_PERMISO.Equals(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO)).ToList();
            T_MAE_PV_SITUACION_PERMISO o_MAE_SITUACION_PERMISO_AUT = new T_MAE_PV_SITUACION_PERMISO()
            {
                DESCRIPCION_ESP = l_situacion.First().DESCRIPCION_ESP,
                COLOR = l_situacion.First().COLOR,
                XID_PV_SITUACION_PERMISO = l_situacion.First().XID_PV_SITUACION_PERMISO
            };

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.o_MAE_PV_SITUACION_PERMISO = o_MAE_SITUACION_PERMISO_AUT;
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XCONT_PERMISO = o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO;

            return View(o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }

    }
}

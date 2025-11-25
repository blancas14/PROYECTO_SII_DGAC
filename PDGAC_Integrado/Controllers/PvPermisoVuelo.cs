using DocumentFormat.OpenXml.Office.Word;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PvPermisoVueloController : baseController
    {
        //2025
        [UserSystem]
        public ActionResult BandejaPVI()
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999);
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        //
        // GET: /HTramitePVI/

        [UserSystem]
        public ActionResult HistoricoPVI()
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            //T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();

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

            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult HistoricoOperador()
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            //T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();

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

            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult HistoricoCorpac()
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            //T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();

            #region ESTADOS COMPROMETIDOS
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION_ARCHIVADO = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> new_L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();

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

            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult BandejaPVN()
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999);
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult BandejaEvaluador()
        {
            T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD = new T_GENM_PV_DERIVAR_SOLICITUD();
            o_GENM_PV_DERIVAR_SOLICITUD.l_MAE_PV_ESTADO_DERIVACION = new T_MAE_PV_ESTADO_DERIVACION_LN().Prd_Select_Estado_Derivacion();
            return View(o_GENM_PV_DERIVAR_SOLICITUD);
        }

        //2025
        [UserSystem]
        public ActionResult ListarSolicitudPVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");
            List<BETramitePVN> l_TramitePVN = new T_GENM_AUTORIZACION_LN().PRD_LISTA_BANDEJA_TRAMITE_PVI(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2, "0");
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarSolicitudPVN(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");
            List<BETramitePVN> l_TramitePVN = new T_GENM_AUTORIZACION_LN().PRD_LISTA_BANDEJA_TRAMITE_PVI(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 1, "0");
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarHistoricoPVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");
            List<BETramitePVN> l_TramitePVN = new T_GENM_AUTORIZACION_LN().PRD_LISTA_BANDEJA_TRAMITE_PVI(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2, "1");
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarHistoricoOperador(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10)
        {
            List<BETramitePVN> l_TramitePVN = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Lista_Permiso_Vuelo_Operador(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, 2, "1");
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarHistoricoCorpac(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10)
        {
            List<BETramitePVN> l_TramitePVN = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Lista_Permiso_Vuelo_Corpac(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, 2, "1");
            pageSize = l_TramitePVN.Count == 0 ? 0 : l_TramitePVN[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePVN }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarBandejaEvaluador(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD, int page = 0, int pageSize = 10)
        {
            o_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_DESTINO = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
            List<T_GENM_PV_DERIVAR_SOLICITUD> l_GENM_PV_DERIVAR_SOLICITUD = new T_GENM_PV_DERIVAR_SOLICITUD_LN().Prd_Sel_Pag_Derivar_Solicitud(o_GENM_PV_DERIVAR_SOLICITUD, page, pageSize);
            pageSize = l_GENM_PV_DERIVAR_SOLICITUD.Count == 0 ? 0 : l_GENM_PV_DERIVAR_SOLICITUD[0].TotalVirtual;
            return Json(new { l_GENM_PV_DERIVAR_SOLICITUD = l_GENM_PV_DERIVAR_SOLICITUD, pageSize = pageSize });
        }
        //2025
        [UserSystem]
        public ActionResult DetalleTramite(string xid = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = xid;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            if (Request.IsAjaxRequest())
                return PartialView("_DetalleTramite", o_GENM_PV_SOLICITUD_PERMISO);
            else
                return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        //2025
        [UserSystem]
        public ActionResult DetalleTrazabilidad(string xid = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = xid;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            //if (Request.IsAjaxRequest())
                return PartialView("_DetalleTrazabilidad", o_GENM_PV_SOLICITUD_PERMISO);
            //else
                //return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        //2025
        [UserSystemAttribute]
        public ActionResult Trazabilidad(string XID_PV_SOLICITUD_PERMISO = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);
            ViewBag.FLG_CONPROMETIDO = (l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey))) || (o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVABLE && !o_GENM_PV_SOLICITUD_PERMISO.FLG_REVISADO));//l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));
            #endregion

            //PERMISO DE VUELO APROBADO, DESAPROBADO, EMITIDO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;
            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult ListarAccionesPV(string XID_PV_SOLICITUD_PERMISO, string XCONT_SOL_PERMIS_INTERNACI, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_PASO_SOLICITUD_PERM> l_GENM_PV_PASO_SOLICITUD_PERM = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Acciones_Solicitud_PV(XID_PV_SOLICITUD_PERMISO, page, pageSize);
            pageSize = l_GENM_PV_PASO_SOLICITUD_PERM.Count == 0 ? 0 : l_GENM_PV_PASO_SOLICITUD_PERM[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_GENM_PV_PASO_SOLICITUD_PERM }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AprobarPV(string Index = "", bool Aprobar = false)
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = Index;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);
            o_GENM_PV_SOLICITUD_PERMISO.APROBAR_PERMISO = Aprobar;

            if (Aprobar)
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(((int)EnumSituacionPermiso.APROBADO).ToString(), VariablesWeb.AuthKey);
            else
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(((int)EnumSituacionPermiso.DESAPROBADO).ToString(), VariablesWeb.AuthKey);

            return PartialView("_AprobarPV", o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystemAttribute]
        public JsonResult SaveIndicaPaso(List<BEParameter> l_Observacion, T_GENM_PV_PASO_SOLICITUD_PERM o_GENM_PV_PASO_SOLICITUD_PERM, bool Flg_Notificar = false)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            bool valido = true;
            StringBuilder str_message = new StringBuilder();
            ModelState.Clear();

            if (l_Observacion != null)
            {
                foreach (BEParameter Item in l_Observacion)
                {
                    if (DataUtil.NullString(Item.str_Nombre).Length == 0)
                    {
                        ModelState.AddModelError("Observacion", "Se detectó una observación sin ningun texto, favor de verificar");
                        valido = !valido;
                        break;
                    }
                }
            }
            else
            {
                l_Observacion = new List<BEParameter>();
            }

            if (valido)
            {
                try
                {
                    o_GENM_PV_PASO_SOLICITUD_PERM.FEC_REG = DateTime.Now;
                    o_GENM_PV_PASO_SOLICITUD_PERM.FEC_ACT = DateTime.Now;

                    if (!DataUtil.NullString(o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_PASO_SOLICITUD_PERM).Trim().Equals(string.Empty))
                    {
                        o_GENM_PV_PASO_SOLICITUD_PERM.FEC_REG = Variables.FechaHoy;
                        o_GENM_PV_PASO_SOLICITUD_PERM.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_PV_PASO_SOLICITUD_PERM.FLG_ESTADO = true;


                        var xEleObservacion = new XElement("ROW",
                              from emp in l_Observacion
                              select new XElement("T_GEND_PV_DPASO_SOLICITUD_PERM",
                                     new XElement("OBSERVACION", emp.str_Nombre)));

                        result = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Insertar_Detalle_Paso_Observacion_PV(o_GENM_PV_PASO_SOLICITUD_PERM, xEleObservacion);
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
                    else
                    {
                        //Personalizamos el mensaje
                        //Analizamos la situacion del paso a generar
                        int _situacion = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey));
                        //CONDICION APROBADO
                        if (_situacion == (int)EnumSituacionPermiso.APROBADO)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-success fa fa-check fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se aprobó satisfactoriamente la solicitud de permiso de vuelo.</p></div></div>");
                        }
                        //CONDICION DESAPROBADO
                        if (_situacion == (int)EnumSituacionPermiso.DESAPROBADO)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-danger fa fa-trash-o fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se procedió a desaprobar la solicitud de permiso de vuelo.</p></div></div>");
                        }
                        //CONDICION SOLICITUD DE MODIFICACIÓN
                        if (_situacion == (int)EnumSituacionPermiso.EN_MODIFICACION)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-info fa fa-tachometer fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se procedió a registrar su acción.</p></div></div>");

                            /*
                            if(Flg_Notificar)
                            {
                                string message = "";
                                if (EnviarMensaje_Modificacion(out  message))
                                {
                                    //ENVIAMOS MENSAJE DE MODIFICACION A LOS INVOLUCRADOS

                                }
                                else
                                {
                                    lista.Add("*", message);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                            */
                        }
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index"),
                message = str_message.ToString()
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult EmitirPV(string XID_PV_SOLICITUD_PERMISO)
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV = new T_GENM_PV_EMISION_PERMIS_VUELO();
            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_SOLICITUD_PERMISO = o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO;
            o_GENM_EMISION_PERMIS_VUELO_PV.XCONT_SOLICITUD_PERMISO = o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO;
            o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_INICIO = o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO;
            o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_FIN = o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN;
            o_GENM_EMISION_PERMIS_VUELO_PV.TIPO_CODIGO = o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO == "NACIONAL" ? "PVN" : "PVI";

            if (o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO == "INTERNACIONAL" && o_GENM_PV_SOLICITUD_PERMISO.CODIGO_FORMULARIO == "F001-PVI")
                o_GENM_EMISION_PERMIS_VUELO_PV.TIPO_CODIGO = "PVO";

            o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION = o_GENM_PV_SOLICITUD_PERMISO.FLG_ACTUALIZACION;
            o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO = o_GENM_PV_SOLICITUD_PERMISO.NRO_PERMISO_VUELO_ASOCIADO;

            int cantPermiso = Convert.ToDateTime(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_INICIO).Year == Convert.ToDateTime(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_FIN).Year ? 1 : 2;

            StringBuilder Asunto = new StringBuilder();
            StringBuilder Cuerpo = new StringBuilder();
            string message = "";

            if (Gest_Message_Notification_Aut(XID_PV_SOLICITUD_PERMISO, cantPermiso, o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION, out Asunto, out Cuerpo, out message))
            {
                ViewBag.Asunto = Asunto.ToString();
                ViewBag.Cuerpo = Cuerpo.ToString();
            }
            else
            {
                ViewBag.Asunto = message;
                ViewBag.Cuerpo = message;
            }

            StringBuilder Pie = new StringBuilder();
            Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");
            ViewBag.Pie = Pie.ToString();

            //PAGINA EMAIL
            ViewBag.L_CorreoSolicitante = o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL.ToLower();

            if (o_GENM_PV_SOLICITUD_PERMISO.ID_PV_TIPO_AMBITO == 1)
                ViewBag.Correo = ConfigurationManager.AppSettings["EmailToPVN"].ToString();
            else
                ViewBag.Correo = ConfigurationManager.AppSettings["EmailToPVI"].ToString();

            //PERMISO DE VUELO APROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;
            //PERMISO DE VUELO EN MODIFICACIÓN
            ViewBag.FLG_EN_MODIFICACION = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EN_MODIFICACION ? true : false;

            return PartialView("_EmitirPV", o_GENM_EMISION_PERMIS_VUELO_PV);
        }

        //GET : ASUNTO / CUERPO TO MESSAGE  
        private bool Gest_Message_Notification_Aut(string XID_PV_SOLICITUD_PERMISO, int cantPermiso, bool flgActualizacion, out StringBuilder Asunto, out StringBuilder Cuerpo, out string message)
        {
            bool flg_result = true;
            string _mesage = "";
            StringBuilder str_Asunto = new StringBuilder();
            StringBuilder str_Cuerpo = new StringBuilder();

            try
            {
                T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

                //ASUNTO
                str_Asunto.Append("PERMISO DE VUELO " + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO) + " GENERADO - DGAC");
                //CUERPO
                str_Cuerpo.Append("Buen día<br>");
                if (!flgActualizacion)
                    str_Cuerpo.Append("Se informa que se ha generado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));
                else
                    str_Cuerpo.Append("Se informa que se ha actualizado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));

            }
            catch (Exception ex)
            {
                _mesage = ex.Message.ToString();
                flg_result = !flg_result;
            }

            message = _mesage;
            Asunto = str_Asunto;
            Cuerpo = str_Cuerpo;

            return flg_result;
        }

        [UserSystemAttribute]
        public JsonResult SaveEmitePV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_PV_EMISION_PERMIS_VUELO)
        {
            string idPV1 = "", idPV2 = "", rutaArchivoFisico = "", rutaArchivoFisicoPrimerPermiso = "";
            o_GENM_PV_EMISION_PERMIS_VUELO.FEC_REG = Variables.FechaHoy;
            o_GENM_PV_EMISION_PERMIS_VUELO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_SOLICITUD_PERMISO;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            var valido = TryUpdateModel<T_GENM_PV_EMISION_PERMIS_VUELO>(o_GENM_PV_EMISION_PERMIS_VUELO);

            Dictionary<string, object> result_emision1 = new Dictionary<string, object>();
            Dictionary<string, object> result_emision2 = new Dictionary<string, object>();
            Dictionary<string, object> listaDeControl = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            StringBuilder message_success = new StringBuilder();

            if (valido)
            {
                try
                {
                    if (o_GENM_PV_EMISION_PERMIS_VUELO.FLG_ACTUALIZACION)
                    {
                        result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Actualizacion_PV(o_GENM_PV_EMISION_PERMIS_VUELO);

                        if (!Convert.ToBoolean(result_emision1["flag"]))
                        {
                            lista.Add("*", result_emision1["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(o_GENM_PV_EMISION_PERMIS_VUELO);
                            o_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                            o_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                            idPV1 = o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                            if (!GenerarReporte(o_GENM_PV_SOLICITUD_PERMISO, o_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                EliminarRegistroPorErrorEnFlujo(o_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                            else
                                message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString());
                        }
                    }
                    else
                    {
                        int cantPermiso = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year == Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN).Year ? 1 : 2;

                        if (cantPermiso == 1)
                        {
                            o_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                            result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);

                            if (!Convert.ToBoolean(result_emision1["flag"]))
                            {
                                listaDeControl.Add("*", result_emision1["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(o_GENM_PV_EMISION_PERMIS_VUELO);
                                o_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                o_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                idPV1 = o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                if (!GenerarReporte(o_GENM_PV_SOLICITUD_PERMISO, o_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                    EliminarRegistroPorErrorEnFlujo(o_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                                else
                                    message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString());
                            }
                        }
                        else
                        {
                            DateTime fechaInicio = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO);
                            DateTime fechaFin = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN);
                            DateTime primerDiaSiguienteAnio = new DateTime(fechaFin.Year, 1, 1);
                            DateTime ultimoDiaAnioActual = new DateTime(fechaInicio.Year, 12, 31);

                            o_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                            o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN = ultimoDiaAnioActual.ToShortDateString();
                            result_emision1 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);

                            if (!Convert.ToBoolean(result_emision1["flag"]))
                            {
                                lista.Add("*", result_emision1["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO = primerDiaSiguienteAnio.ToShortDateString();
                                o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_FIN = fechaFin.ToShortDateString(); ;
                                o_GENM_PV_EMISION_PERMIS_VUELO.ANO = Convert.ToDateTime(o_GENM_PV_EMISION_PERMIS_VUELO.FECHA_PERMISO_INICIO).Year.ToString();
                                result_emision2 = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Insert_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);

                                if (!Convert.ToBoolean(result_emision2["flag"]))
                                {
                                    o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                    o_GENM_PV_EMISION_PERMIS_VUELO.CORRELATIVO = result_emision1["CORRELATIVO"].ToString();
                                    new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);

                                    lista.Add("*", result_emision2["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                    o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(o_GENM_PV_EMISION_PERMIS_VUELO);
                                    o_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                    o_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                    idPV1 = o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                    if (!GenerarReporte(o_GENM_PV_SOLICITUD_PERMISO, o_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                    {
                                        EliminarRegistroPorErrorEnFlujo(o_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision2["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                        new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solo_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);
                                    }
                                    else
                                    {
                                        rutaArchivoFisicoPrimerPermiso = rutaArchivoFisico;
                                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision2["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                        o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(o_GENM_PV_EMISION_PERMIS_VUELO);
                                        o_GENM_PV_EMISION_PERMIS_VUELO.OUT_FLG_RESULT = result_emision1["flag"].ToString();
                                        o_GENM_PV_EMISION_PERMIS_VUELO.OUT_MESSAGE = result_emision1["message"].ToString();
                                        idPV2 = o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO;

                                        if (!GenerarReporte(o_GENM_PV_SOLICITUD_PERMISO, o_GENM_PV_EMISION_PERMIS_VUELO, out listaDeControl, out rutaArchivoFisico))
                                        {
                                            EliminarRegistroPorErrorEnFlujo(o_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
                                            o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                                            new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solo_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);
                                            _DeleteArchivoFisicos(rutaArchivoFisicoPrimerPermiso);
                                            new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Remove_File_Emision_Pv(o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO, 1);
                                        }
                                        else
                                            message_success = MostrarMensajeModalImpresionPermisoVuelo(result_emision1["message"].ToString(), result_emision1["CORRELATIVO"].ToString(), result_emision2["message"].ToString(), result_emision2["CORRELATIVO"].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (result_emision1.ContainsKey("flag") && Convert.ToBoolean(result_emision1["flag"]))
                    {
                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision1["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.CORRELATIVO = result_emision1["CORRELATIVO"].ToString();
                        new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);
                    }

                    if (result_emision2.ContainsKey("flag") && Convert.ToBoolean(result_emision2["flag"]))
                    {
                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(result_emision2["ID_PV_EMISION_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.CORRELATIVO = result_emision2["CORRELATIVO"].ToString();
                        new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Solo_Emision_PV(o_GENM_PV_EMISION_PERMIS_VUELO);
                    }
                    
                    EliminarRegistroPorErrorEnFlujo(o_GENM_PV_EMISION_PERMIS_VUELO, listaDeControl, rutaArchivoFisico);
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                message = message_success.ToString(),
                XID_PV_SOLICITUD_PERMISO = o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO,
                XID_PV_EMISION_PERMIS_VUELO = idPV1,
                XCONT_PERMISO_PVI = idPV2,
                //XID_FILE_EMISION_PV = o_GEND_FILE_EMISION_PV.XID_FILE_EMISION_PV

            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult DownloadEmisionPV(string XID_PV_SOLICITUD_PERMISO, string XID_PV_EMISION_PERMIS_VUELO, string XCONT_PERMISO_PVI)
        {
            T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV = new T_GENM_PV_EMISION_PERMIS_VUELO();
            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO = XID_PV_EMISION_PERMIS_VUELO;
            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
            o_GENM_EMISION_PERMIS_VUELO_PV.XCONT_PERMISO_PVI = XCONT_PERMISO_PVI;
            return PartialView("_DownloadEmisionPV", o_GENM_EMISION_PERMIS_VUELO_PV);
        }

        [UserSystemAttribute]
        public ActionResult VerEmisionPVRpt(string XID_PV_EMISION_PERMIS_VUELO, string XID_PV_SOLICITUD_PERMISO)
        {
            string server = "";
            string ConstanciaPV = "";
            string Ruta_Documento = "";
            string nombreArchivo = "";
            try
            {
                //CONFIGURAMOS EL PATH
                T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);
                T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO();
                o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = XID_PV_EMISION_PERMIS_VUELO;
                o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;

                server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                if (o_GENM_PV_SOLICITUD_PERMISO.ID_PV_TIPO_AMBITO == 1)
                    ConstanciaPV = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                else
                    ConstanciaPV = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];

                Ruta_Documento =
                  @"\\" + server
                + @"\" + ConstanciaPV;

                //OBTENEMOS DATOS DEL ARCHIVO
                T_GEND_PV_FILE_EMISION_PERMISO o_GEND_FILE_EMISION_PV = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Mselect_File_Emision_Pv(XID_PV_EMISION_PERMIS_VUELO/*, 1*/);

                Ruta_Documento = Ruta_Documento + @"\" + o_GEND_FILE_EMISION_PV.NOMBRE_FILE;
                nombreArchivo = o_GEND_FILE_EMISION_PV.NOMBRE_FILE;
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

            if (System.IO.File.Exists(Ruta_Documento))
            {
                return File(Ruta_Documento, "application/pdf"/*, nombreArchivo*/);
            }
            else
            {
                return HttpNotFound();
            }

        }

        [UserSystem]
        public ActionResult Download_PV(string XID_PV_EMISION_PERMIS_VUELO)
        {
            T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV = new T_GENM_PV_EMISION_PERMIS_VUELO();
            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO = XID_PV_EMISION_PERMIS_VUELO;
            o_GENM_EMISION_PERMIS_VUELO_PV = new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Get_Obtener_PVI(o_GENM_EMISION_PERMIS_VUELO_PV);
            string nombrePDF = o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO + ((o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION) ? "." + o_GENM_EMISION_PERMIS_VUELO_PV.NUM_ACTUALIZACION + ".pdf" : ".pdf");
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptPermisoVuelo.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Permiso = CShrapEncryption.DecryptString(XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PV_EMISION_PERMIS_VUELO", Str_Value = Id_Permiso });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

                return File(beReporte.REPORTE, System.Net.Mime.MediaTypeNames.Application.Pdf, nombrePDF);
            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult AddEmail(string table = "")
        {
            ViewBag.table = table;
            return PartialView("_AddEmail");
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ValidEmail(List<string> l_correoCC, string correo = "")
        {
            bool valido = true;
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (!DataUtil.IsValidEmail(correo))
            {
                lista.Add("*", "El correo electrónico no es válido");
                return Json(new
                {
                    rpta = !valido,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (l_correoCC.Count > 0)
                    if (l_correoCC.Contains(correo))
                    {
                        lista.Add("*", "El correo electrónico ya fue incluido");
                        return Json(new
                        {
                            rpta = !valido,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
            }
            return Json(new
            {
                rpta = valido,
                correo = correo
            }, JsonRequestBehavior.AllowGet);
        }

        private StringBuilder MostrarMensajeModalImpresionPermisoVuelo(string mensaje1 = "", string correlativo1 = "", string mensaje2 = null, string correlativo2 = null)
        {
            StringBuilder message_success = new StringBuilder();
            message_success.Append("<div class='row'>");
            message_success.Append("<div class='col-md-12' align='center'>");
            message_success.Append("<span class='fa fa-file-text-o fa-3x'></span><span class='text-success fa fa-check fa-3x'></span>");
            message_success.Append("<div>");
            message_success.Append("<div class='col-md-12'");
            if (string.IsNullOrEmpty(mensaje2) && string.IsNullOrEmpty(correlativo2))
                message_success.Append("<p><br>" + mensaje1 + " " + correlativo1 + "</p>");
            else
                message_success.Append("<p><br>" + mensaje2 + " " + correlativo1 + " y " + correlativo2 + "</p>");
            message_success.Append("<div>");
            message_success.Append("<div class='col-md-12'");
            message_success.Append("<p>¿Desea imprimir el permiso de vuelo?</p>");
            message_success.Append("<div>");
            message_success.Append("<div>");
            return message_success;
        }

        [UserSystemAttribute]
        private void EliminarRegistroPorErrorEnFlujo(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, Dictionary<string, object> listaDeControl, string rutaArchivoFisico)
        {
            if (listaDeControl.ContainsKey("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR") && !Convert.ToBoolean(listaDeControl["RESULTADO_GUARDADO_ARCHIVO_SERVIDOR"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                throw new Exception("Error al intentar guardar el permiso de vuelo en el servidor de Archivos.");
            }
            if (listaDeControl.ContainsKey("RESULTADO_GUARDADO_ARCHIVO_BD") && !Convert.ToBoolean(listaDeControl["RESULTADO_GUARDADO_ARCHIVO_BD"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                _DeleteArchivoFisicos(rutaArchivoFisico);
                throw new Exception("Error al intentar guardar el permiso de vuelo en la Base de Datos.");
            }
            if (listaDeControl.ContainsKey("RESULTADO_ENVIANDO_CORREO") && !Convert.ToBoolean(listaDeControl["RESULTADO_ENVIANDO_CORREO"]))
            {
                new T_GENM_PV_EMISION_PERMIS_VUELO_LN().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
                _DeleteArchivoFisicos(rutaArchivoFisico);
                new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Remove_File_Emision_Pv(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, 1);
                throw new Exception("Error al intentar enviar el permiso de vuelo a los correos destinatarios.");
            }
        }

        [UserSystemAttribute]
        public bool GenerarReporte(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO, T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, out Dictionary<string, object> listaDeControl, out string rutaArchivoFisico)
        {
            //o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO NO SE ETA PASANDO, REVISAR EL ENVIO DEL MISMO EN ROXIMA PRUEBA
            rutaArchivoFisico = "";
            Dictionary<string, object> result_file_permiso = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string Reporte = CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey);

            BEReporte beReporte = new BEReporte();
            beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptPermisoVuelo.rdl";
            beReporte.RUTA_REPORTE = "";

            //Generamos los parametros
            List<BEParameter> lParameter = new List<BEParameter>();
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PV_EMISION_PERMIS_VUELO", Str_Value = Reporte });
            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            if (_SaveArchivoEmisionPVFisico(beReporte.REPORTE, o_GENM_EMISION_PERMIS_VUELO_PV, Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey)), out string message_Permiso, out string Nombre_Archivo_Permiso, out string Ruta_Permiso))
            {
                lista.Add("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", true);
                lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", message_Permiso);
                T_GEND_PV_FILE_EMISION_PERMISO o_GEND_PV_FILE_EMISION_PERMISO = new T_GEND_PV_FILE_EMISION_PERMISO();
                o_GEND_PV_FILE_EMISION_PERMISO.XID_EMISION_PERMIS_VUELO_PV = o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO;
                o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_REFERENCIAL = Nombre_Archivo_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.NOMBRE_FILE = Nombre_Archivo_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.RUTA_FILE = Ruta_Permiso;
                o_GEND_PV_FILE_EMISION_PERMISO.FLG_ESTADO = true;
                o_GEND_PV_FILE_EMISION_PERMISO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GEND_PV_FILE_EMISION_PERMISO.FEC_REG = Variables.FechaHoy;
                rutaArchivoFisico = Ruta_Permiso;

                result_file_permiso = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Insert_File_Emision_Pv(o_GEND_PV_FILE_EMISION_PERMISO);

                if (!Convert.ToBoolean(result_file_permiso["flag"]))
                {
                    lista.Add("RESULTADO_GUARDADO_ARCHIVO_BD", false);
                    lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_BD", result_file_permiso["message"].ToString());
                    listaDeControl = lista;
                    return false;
                }
                else
                {
                    lista.Add("RESULTADO_GUARDADO_ARCHIVO_BD", true);
                    lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_BD", result_file_permiso["message"].ToString());
                    string comentariosAdicionales = "";
                    StringBuilder Asunto = new StringBuilder();
                    StringBuilder Cuerpo = new StringBuilder();
                    StringBuilder Cuerpo_mail = new StringBuilder();
                    string asunto;

                    comentariosAdicionales = o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO;
                    o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA = o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA.Replace(",", ";");
                    o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC = o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC.Replace(",", ";");

                    //ASUNTO
                    Asunto.Append("PERMISO DE VUELO " + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO) + " GENERADO - DGAC");
                    //CUERPO
                    Cuerpo.Append("Buen día<br>");
                    if (!o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION)
                        Cuerpo.Append("Se informa que se ha generado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));
                    else
                        Cuerpo.Append("Se informa que se ha actualizado el permiso de vuelo adjunto para el Operador " + DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL) + ". <br>Tipo de permiso: <strong>" + DataUtil.NullStringUpper(o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION) + "</strong>" + ((DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 6 || DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == 9) ? "<br>Estado: <strong>Emitido</strong>" : ""));

                    asunto = Asunto.ToString();
                    Cuerpo_mail = Cuerpo;
                    Cuerpo_mail.Append("<br><br>" + comentariosAdicionales);

                    CCorreo mail = new CCorreo();
                    StringBuilder Pie = new StringBuilder();
                    Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");
                    Cuerpo_mail.Append(Pie.ToString());

                    if (Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString())))
                    {
                        //SEND MAIL
                        result_correo = mail.EnviarArchivoAdjunto_Aut(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA, o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC, asunto, Cuerpo_mail, Nombre_Archivo_Permiso, "", "", beReporte.REPORTE, false, null, false, null);

                        if (!Convert.ToBoolean(result_correo["flag"]))
                        {
                            lista.Add("RESULTADO_ENVIANDO_CORREO", false);
                            lista.Add("MENSAJE_RESULTADO_ENVIANDO_CORREO", result_correo["message"].ToString());
                            listaDeControl = lista;
                            return false;
                        }
                        else
                        {
                            lista.Add("RESULTADO_ENVIANDO_CORREO", true);
                            lista.Add("MENSAJE_RESULTADO_ENVIANDO_CORREO", result_correo["message"].ToString());
                            listaDeControl = lista;
                            return true;
                        }
                    }
                    else
                    {
                        //ESTE BLOQUE SE EJECUTA AL ESTAR EN EL SERVIDOR DE DESARROLLO
                        listaDeControl = lista;
                        return true;
                    }
                }
            }
            else
            {
                lista.Add("RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", false);
                lista.Add("MENSAJE_RESULTADO_GUARDADO_ARCHIVO_SERVIDOR", message_Permiso);
                listaDeControl = lista;
                return false;
            }
        }

        [UserSystem]
        public bool _SaveArchivoEmisionPVFisico(byte[] REPORTE, T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV, int ID_TIPO_AMBITO, out string message, out string Nombre_Archivo, out string ruta_Permiso)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string _Constancia = "";
                if (ID_TIPO_AMBITO == 1)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                if (ID_TIPO_AMBITO == 2)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];

                string Ruta_Documento =
                 @"\\" + server
               + @"\" + _Constancia;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string FileName;

                if (o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION)
                    FileName = "DGAC-" + o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO + "." + o_GENM_EMISION_PERMIS_VUELO_PV.NUM_ACTUALIZACION + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";
                else
                    FileName = "DGAC-" + o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";
                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                MemoryStream theMemStream = new MemoryStream(REPORTE);
                theMemStream.Write(REPORTE, 0, REPORTE.Length);

                FileStream file = new FileStream(Ruta_Documento, FileMode.Create, FileAccess.Write);
                theMemStream.WriteTo(file);
                file.Close();
                theMemStream.Close();

                ruta_Permiso = Ruta_Documento;
                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
                ruta_Permiso = "";
            }
            return false;
        }
        //2025
        [UserSystem]
        public ActionResult DownloadDocumento(string XID_PV_FILE_SOLICITUD_PERM)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFilePermisoVueloAutInt"];
                string Ruta = @"\\" + server + @"\" + path;

                T_GEND_PV_FILE_SOLICITUD_PERM Archivo = new T_GEND_PV_FILE_SOLICITUD_PERM();
                Archivo.XID_PV_FILE_SOLICITUD_PERM = XID_PV_FILE_SOLICITUD_PERM;
                Archivo = new T_GEND_PV_FILE_SOLICITUD_PERM_LN().Prd_Obtener_File_Solicitud_Permiso(Archivo);
                string ContentType = MimeMapping.GetMimeMapping(Archivo.NOMBRE_FILE);

                Ruta = Ruta + @"\" + Archivo.NOMBRE_FILE;

                if (System.IO.File.Exists(Ruta))
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(Ruta);
                    return File(Ruta, ContentType, Archivo.NOMBRE_FILE);
                }
                else
                {
                    if (SaveArchivoFisicoSolicitudContigencia(Archivo.NOMBRE_FILE, Archivo.PDF_CONTINGENCIA, out string message, out string ruta_adjunto))
                    {
                        Archivo.FEC_ACT = DateTime.Now;
                        Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Archivo.RUTA_FILE = ruta_adjunto;
                        new T_GEND_PV_FILE_SOLICITUD_PERM_LN().Prd_Actualizar_File_Solicitud_Permiso(Archivo);
                    }
                    return File(Archivo.PDF_CONTINGENCIA, ContentType, Archivo.NOMBRE_FILE);
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        public bool SaveArchivoFisicoSolicitudContigencia(string nombrePDF, byte[] pdfBytes, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFilePermisoVueloAutInt"];
                string Ruta_Documento = @"\\" + server + @"\" + carpeta_Adjunto;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                    System.IO.Directory.CreateDirectory(Ruta_Documento);

                Ruta_Documento = Ruta_Documento + @"\" + nombrePDF;

                if (!System.IO.File.Exists(Ruta_Documento))
                    System.IO.File.WriteAllBytes(Ruta_Documento, pdfBytes);
                else
                {
                    message = "";
                    ruta_adjunto = "";
                    return false;
                }

                message = nombrePDF;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool _DeleteArchivoFisicos(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        

        [UserSystem]
        public ActionResult BandejaOperador()
        {
            /*#region ESTADOS COMPROMETIDOS
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION_ARCHIVADO = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> new_L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();

            L_MAE_SITUACION_ARCHIVADO.Add(new T_MAE_PV_SITUACION_PERMISO
            {
                ID_PV_SITUACION_PERMISO = (int)EnumSituacionPermiso.APROBADO,
                DESCRIPCION_ESP = "APROBADO"
            });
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

            L_MAE_SITUACION = new T_MAE_PV_SITUACION_PERMISO_LN().PRD_PAGINA_SITUACION_PERMISO("", 1, 999);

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
            #endregion*/

            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999); //new_L_MAE_SITUACION;
            ViewBag.TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");

            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult BandejaCorpac()
        {
            #region ESTADOS COMPROMETIDOS
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION_ARCHIVADO = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();
            List<T_MAE_PV_SITUACION_PERMISO> new_L_MAE_SITUACION = new List<T_MAE_PV_SITUACION_PERMISO>();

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

            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_SITUACION_PERMISO = new_L_MAE_SITUACION;
            ViewBag.TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");

            return View(o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystem]
        public ActionResult ListarPermisoVueloOperador(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10)
        {
            List<BETramitePVN> l_TramitePV = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Lista_Permiso_Vuelo_Operador(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, 2, "0");
            pageSize = l_TramitePV.Count == 0 ? 0 : l_TramitePV[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePV }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarPermisoVueloCorpac(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10)
        {
            List<BETramitePVN> l_TramitePV = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Lista_Permiso_Vuelo_Corpac(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, 2, "0");
            pageSize = l_TramitePV.Count == 0 ? 0 : l_TramitePV[0].TotalVirtual;
            return Json(new { TOTAL = pageSize, DATA = l_TramitePV }, JsonRequestBehavior.AllowGet);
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
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().prd_pag_Hconcepto_pago_online(TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult TrazabilidadPVSobrevuelo(string XID_PERMISO_VUELO = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);

            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = (l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey))) || (o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVABLE && !o_GENM_PV_SOLICITUD_PERMISO.FLG_REVISADO));

            #endregion

            //PERMISO DE VUELO DESAPROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            //PERMISO DE VUELO DESAPROBADO
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;

            return View(o_GENM_PV_SOLICITUD_PERMISO);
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


        [UserSystem]
        [HttpPost]
        public ActionResult DerivarSolicitud(string XID_PV_EMISION_PERMIS_VUELO = "")
        {
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_EMISION_PERMIS_VUELO;
            o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(o_GENM_PV_SOLICITUD_PERMISO);
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_ITEM_EVALUACION = new T_MAE_PV_ITEM_EVALUACION_LN().Prd_Select_Item_Evaluacion();
            o_GENM_PV_SOLICITUD_PERMISO.l_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Select_Area_Evaluacion();
            o_GENM_PV_SOLICITUD_PERMISO.l_GENM_PV_AUTOR_EVALUACION = new List<T_GENM_PV_AUTOR_EVALUACION>();
            o_GENM_PV_SOLICITUD_PERMISO.FECHA_DERIVACION = Variables.FechaHoy.ToString("dd/MM/yyyy");
            return PartialView("_DerivarSolicitud", o_GENM_PV_SOLICITUD_PERMISO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaColaboradores(String idAreaEvaluacion)
        {
            List<T_GENM_PV_AUTOR_EVALUACION> l_Colaboradores = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Pagina_Autor_Evaluacion(idAreaEvaluacion, "", 1, 100);
            return Json(new { l_Colaboradores = l_Colaboradores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult SaveDerivacionSolicitud(T_GENM_PV_SOLICITUD_PERMISO obj_GENM_PV_SOLICITUD_PERMISO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Obtener_Solicitud_PV(obj_GENM_PV_SOLICITUD_PERMISO);
            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = obj_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO;
            o_GENM_PV_SOLICITUD_PERMISO.L_GENM_PV_DERIVAR_SOLICITUD = obj_GENM_PV_SOLICITUD_PERMISO.L_GENM_PV_DERIVAR_SOLICITUD;
            o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_GENM_PV_SOLICITUD_PERMISO.FEC_REG = Variables.FechaHoy;

            try
            {
                result = new T_GENM_PV_DERIVAR_SOLICITUD_LN().Prd_Inserta_Derivacion_Origen(o_GENM_PV_SOLICITUD_PERMISO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                if (flg_correo && Convert.ToBoolean(result["flag"]))
                {
                    string[] nombresInspectores = result["Nombre_Insp"].ToString().Split(';');
                    string[] correosInspectores = result["Nombre_Correo"].ToString().Split(';');
                    string[] itemsEvaluacion = result["Item_Evaluacion"].ToString().Split(';');

                    if (nombresInspectores.Length != correosInspectores.Length)
                    {
                        lista.Add("*", "La cantidad de nombres y correos no coincide.");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    CCorreo mail = new CCorreo();
                    List<string> erroresEnvio = new List<string>();

                    for (int i = 0; i < nombresInspectores.Length; i++)
                    {
                        string nombreInspector = nombresInspectores[i].Trim();
                        string correoInspector = correosInspectores[i].Trim();
                        string itemEvaluacion = itemsEvaluacion[i].Trim();

                        if (string.IsNullOrEmpty(nombreInspector) || string.IsNullOrEmpty(correoInspector) || string.IsNullOrEmpty(itemEvaluacion))
                        {
                            erroresEnvio.Add($"El inspector en la posición {i + 1} tiene datos incompletos.");
                            continue;
                        }

                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append($"<p>Buen día Estimad@ {nombreInspector}, <br>");
                        messageCorreo.Append($"Se hace conocimiento que el día {DataUtil.DateToStrDMY(o_GENM_PV_SOLICITUD_PERMISO.FEC_REG)} ");
                        messageCorreo.Append($"se le ha asignado la revisión de la solicitud de permiso de vuelo del operador {o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL}. Aspecto a Evaluar: {itemEvaluacion}</p>");
                        result_correo = mail.EnviarArchivoAdjunto(correoInspector, result["Usuario_Correo_Admin"].ToString(), "Nueva Revisión de Solicitud de Permiso de Vuelo asignada", messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            erroresEnvio.Add($"Error al enviar correo a {correoInspector}: {result_correo["message"]}");
                        }
                    }
 
                    if (erroresEnvio.Count > 0)
                    {
                        //lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        lista.Add("*", "Se detectaron los siguientes errores:<br>" + string.Join("<br>", erroresEnvio));
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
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

        [UserSystem]
        public JsonResult ArchivarPV(string XID_PV_SOLICITUD_PERMISO, string XCONT_SOLICITUD_PERMISO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (XID_PV_SOLICITUD_PERMISO == null)
                return Json(new
                {
                    valido = false,
                    errores = ""
                }, JsonRequestBehavior.AllowGet);

            try
            {
                T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO = XCONT_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_DGAC = true;
                o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_DGAC = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_DGAC = Variables.FechaHoy;

                result = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Archivar_PVI(o_GENM_PV_SOLICITUD_PERMISO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        valido = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);
                return Json(new
                {
                    valido = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = "",
                url = Url.Action("BandejaPVI")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult ArchivarOperador(string XID_PV_SOLICITUD_PERMISO, string XCONT_SOLICITUD_PERMISO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (XID_PV_SOLICITUD_PERMISO == null)
                return Json(new
                {
                    valido = false,
                    errores = ""
                }, JsonRequestBehavior.AllowGet);

            try
            {
                T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO = XCONT_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_OPERADOR = true;
                o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_OPERADOR = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_OPERADOR = Variables.FechaHoy;

                result = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Archivar_Operador(o_GENM_PV_SOLICITUD_PERMISO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        valido = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);
                return Json(new
                {
                    valido = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = "",
                url = Url.Action("BandejaOperador")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult ArchivarCorpac(string XID_PV_SOLICITUD_PERMISO, string XCONT_SOLICITUD_PERMISO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (XID_PV_SOLICITUD_PERMISO == null)
                return Json(new
                {
                    valido = false,
                    errores = ""
                }, JsonRequestBehavior.AllowGet);

            try
            {
                T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();
                o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = XID_PV_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO = XCONT_SOLICITUD_PERMISO;
                o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_CORPAC = true;
                o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_CORPAC = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_CORPAC = Variables.FechaHoy;

                result = new T_GENM_PV_SOLICITUD_PERMISO_LN().Prd_Archivar_Corpac(o_GENM_PV_SOLICITUD_PERMISO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        valido = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);
                return Json(new
                {
                    valido = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = "",
                url = Url.Action("BandejaCorpac")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AtenderDerivacion(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            o_GENM_PV_DERIVAR_SOLICITUD = new T_GENM_PV_DERIVAR_SOLICITUD_LN().Prd_Obtener_Detalle_Solicitd_Derivada(o_GENM_PV_DERIVAR_SOLICITUD);

            if (!o_GENM_PV_DERIVAR_SOLICITUD.FLG_ATENDIDO)
            {
                o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_PV_DERIVAR_SOLICITUD.FEC_RECEPCION = DateTime.Now;
                o_GENM_PV_DERIVAR_SOLICITUD.FEC_RESPUESTA = DateTime.Now;

                if (o_GENM_PV_DERIVAR_SOLICITUD.ESTADO_DERIVACION == null)
                    o_GENM_PV_DERIVAR_SOLICITUD.ESTADO_DERIVACION = "";
            }

            if (!o_GENM_PV_DERIVAR_SOLICITUD.FLG_VISTO)
                new T_GENM_PV_DERIVAR_SOLICITUD_LN().Prd_Recepcionar_Derivacion(o_GENM_PV_DERIVAR_SOLICITUD);

            o_GENM_PV_DERIVAR_SOLICITUD.l_MAE_PV_ESTADO_DERIVACION = new T_MAE_PV_ESTADO_DERIVACION_LN().Prd_Select_Estado_Derivacion();
            return PartialView("_AtenderDerivacion", o_GENM_PV_DERIVAR_SOLICITUD);
        }

        [UserSystemAttribute]
        public JsonResult SaveRespuestaDerivacion(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD, HttpPostedFileBase Documento_Adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string Nombre_Archivo = "", Ruta_Archivo = "", message = "";

            try
            {
                if (!SaveArchivoRespuestaDerivacion(Documento_Adjunto, VariablesWeb.oT_Genm_Usuario.LOGIN, DataUtil.StringToInt(CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey)) , out Nombre_Archivo, out Ruta_Archivo, out message))
                {
                    lista.Add("*", "No se guardó el documento adjunto. Error: " + message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PV_DERIVAR_SOLICITUD.FEC_RESPUESTA = DateTime.Now;
                    o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_REFERENCIAL = (Documento_Adjunto == null) ? "" : Documento_Adjunto.FileName;
                    o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_FILE = Nombre_Archivo;
                    o_GENM_PV_DERIVAR_SOLICITUD.RUTA_FILE = Ruta_Archivo;

                    if (!o_GENM_PV_DERIVAR_SOLICITUD.FLG_ATENDIDO)
                        result = new T_GENM_PV_DERIVAR_SOLICITUD_LN().Prd_Inserta_Derivacion_Respuesta(o_GENM_PV_DERIVAR_SOLICITUD);
                    else
                        result = null;

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                    if (flg_correo && Convert.ToBoolean(result["flag"]) && Convert.ToString(result["Notificar_Por_Correo"]) != "0")
                    {
                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimad@ Operador " + o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_RAZON_SOCIAL + ", <br>");
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_PV_DERIVAR_SOLICITUD.FEC_RESPUESTA) + " se ha dado respuesta a su solicitud de vuelo, la cual ha sido RECHAZADA, ingrese a <a href='https://siidgac.mtc.gob.pe/' target='_blank'>https://siidgac.mtc.gob.pe/</a> con su cuenta de usuario para obtener mayor información.");

                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjunto(result["Correo_Operador"].ToString(), result["Usuario_Correo_Admin_E_Insp"].ToString(), "SOLICITUD RECHAZADA", messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);

                        }
                    }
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

        [UserSystem]
        public bool SaveArchivoRespuestaDerivacion(HttpPostedFileBase Documento_Adjunto, string Descripcion, int CategoriaAPrevalidar, out string Nombre_Documentacion_Fisico, out string Ruta_Documentacion, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_respuesta_derivacion_nacional = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRespuestaDerivacionNac"];
                string carpeta_respuesta_derivacion_internacional = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRespuestaDerivacionInt"];

                string guidString = Guid.NewGuid().ToString();

                if (Documento_Adjunto == null)
                {
                    Nombre_Documentacion_Fisico = "";
                    Ruta_Documentacion = "";
                }
                else
                {
                    string RutaDocumento = "";
                    if (CategoriaAPrevalidar == (int)EnumTipoAmbito.NACIONAL)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_respuesta_derivacion_nacional;

                    if (CategoriaAPrevalidar == (int)EnumTipoAmbito.INTERNACIONAL)
                        RutaDocumento = @"\\" + server + @"\" + carpeta_respuesta_derivacion_internacional;

                    string ExtensionDocumento = Path.GetExtension(Documento_Adjunto.FileName);
                    string NombreArchivo = Descripcion + "_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ExtensionDocumento;

                    if (!System.IO.Directory.Exists(RutaDocumento))
                        System.IO.Directory.CreateDirectory(RutaDocumento);

                    RutaDocumento = RutaDocumento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(RutaDocumento))
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    else
                    {
                        DeleteArchivoFisico(RutaDocumento);
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }

                    Ruta_Documentacion = RutaDocumento;
                    Nombre_Documentacion_Fisico = NombreArchivo;
                }
                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Documentacion_Fisico = "";
                Ruta_Documentacion = "";
                return false;
            }
        }

        [UserSystem]
        public ActionResult File_Respuesta_Derivacion(string TIPO_AMBITO = "", string FILE = "")
        {
            int TipoAmbito = DataUtil.StringToInt(CShrapEncryption.DecryptString(TIPO_AMBITO, VariablesWeb.AuthKey));
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = "";
            string carpeta_respuesta_derivacion_nacional = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRespuestaDerivacionNac"];
            string carpeta_respuesta_derivacion_internacional = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRespuestaDerivacionInt"];

            if (TipoAmbito == (int)EnumTipoAmbito.NACIONAL)
                Path =  Server + @"\" + carpeta_respuesta_derivacion_nacional;

            if (TipoAmbito == (int)EnumTipoAmbito.INTERNACIONAL)
                Path = Server + @"\" + carpeta_respuesta_derivacion_internacional;

            string ContentType = "application/pdf";
            return Download(Path, FILE, ContentType);
        }

        [UserSystem]
        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystem]
        public ActionResult Download(string Server, string Filename, string ContentType, string defaultFilename = "")
        {
            string Path = @"\\" + Server + @"\" + Filename;

            if (System.IO.File.Exists(Path))
            {
                return File(Path, ContentType);
            }
            else
            {
                if (String.IsNullOrEmpty(defaultFilename))
                {
                    return HttpNotFound();
                }
                else
                {
                    return File(@"\\" + Server + @"\" + defaultFilename, ContentType);
                }
            }
        }   
    }
}

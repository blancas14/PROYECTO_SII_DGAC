using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class NotificacionObligatoriaController : baseController
    {
        //
        // GET: /NotificacionObligatoria/
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

            o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
            o_Suceso_NO.l_T_GENM_GIRO = new List<T_GENM_GIRO>();
            o_Suceso_NO.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();            
            o_Suceso_NO.l_T_MAE_NATURALEZA_VUELO = new List<T_MAE_NATURALEZA_VUELO>();
            o_Suceso_NO.l_T_MAE_FASE_VUELO = new List<T_MAE_FASE_VUELO>();
            
            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO = new T_GENM_NOTIFICADOR_NO();
            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.T_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();

            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA = new List<T_GENM_AERONAVE_PA>();

            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION = new List<T_MAE_TIPO_PRECIPITACION>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD = new List<T_MAE_TIPO_INTENSIDAD>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA = new List<T_MAE_ESTADO_PISTA>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA = new List<T_MAE_TIPO_CATEGORIA>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA = new List<T_MAE_TIPO_HELADA>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA = new List<T_MAE_TIPO_TURBULENCIA>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD = new List<T_MAE_TIPO_VISIBILIDAD>();
            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA = new List<T_MAE_TIPO_NIEBLA>();

            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO = new T_GENM_DATOS_AVES_NO();
            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_TAMANO_AVE = new List<T_MAE_TAMANO_AVE>();
            //o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_RANGO_OBSERVADAS = new List<T_MAE_RANGO_AVES>();
            //o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_RANGO_GOLPEADAS = new List<T_MAE_RANGO_AVES>();
            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_ZONA_GOLPEADA = new List<T_MAE_ZONA_AFECTADA>();
            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_ZONA_DANADA = new List<T_MAE_ZONA_AFECTADA>();
            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_CONSECUENCIA_VUELO = new List<T_MAE_CONSECUENCIA_VUELO>();
            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_SITUACION_AVE = new List<T_MAE_SITUACION_AVE>();

            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
            //o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.T_MAE_CATEGORIA_SUCESO_AGA = new List<T_MAE_CATEGORIA_SUCESO_AGA>();
            //o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.T_MAE_ELEMENTO_AFECTADO = new List<T_MAE_ELEMENTO_AFECTADO>();
            //o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.T_MAE_SERVICIO_AFECTADO = new List<T_MAE_SERVICIO_AFECTADO>();
            //o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.T_MAE_INCIDENCIA_SISTEMA = new List<T_MAE_INCIDENCIA_SISTEMA>();

            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO = new T_GENM_DATOS_BASICO_NAV_NO();
            //o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO.T_GENM_AERONAVE_NAV = new List<T_GENM_AERONAVE_PA>();
            
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO = new T_GENM_DATOS_NAV_NO();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_CATEGORIA_SUCESO_NAV = new List<T_MAE_CATEGORIA_SUCESO_NAV>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_EQUIPO_VIGILANCIA = new List<T_MAE_EQUIPO_VIGILANCIA>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_CONDICION_METEROLOGICA = new List<T_MAE_CONDICION_METEROLOGICA>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_CLASE_SUCESO = new List<T_MAE_CLASE_SUCESO>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_ESPACIO_SUCESO = new List<T_MAE_ESPACIO_SUCESO>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_SERVICIO_ATS = new List<T_MAE_SERVICIO_ATS>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_SERVICIO_ATC = new List<T_MAE_SERVICIO_ATC>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_FASE_VUELO_NAV = new List<T_MAE_FASE_VUELO_NAV>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_CONFLICTO = new List<T_MAE_CONFLICTO>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_TIPO_CONFLICTO = new List<T_MAE_TIPO_CONFLICTO>();
            o_Suceso_NO.o_T_GENM_DATOS_NAV_NO.T_MAE_DEPENDENCIA_ATS = new List<T_MAE_DEPENDENCIA_ATS>();

            return View(o_Suceso_NO);
        }

        [UserSystem]
        public ActionResult DatosIds()
        {
            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            o_Suceso_NO.CANT_AOC = new T_GENM_CERTIFICACION_LN().prd_get_pj_certificacion(Id_Empresa).Where(p => p.ID_GIRO == (int)EnumGiro.Id_ExplotadorAereo).Count();

            o_Suceso_NO.CANT_OMA = new T_GENM_CERTIFICACION_LN().prd_get_pj_certificacion(Id_Empresa).Where(p => p.ID_GIRO == (int)EnumGiro.Id_OMA).Count();

            return View("DatosIds", o_Suceso_NO);

        }

        [UserSystem]
        public ActionResult IndexOps(string Index = "", bool Flg_Admin = false)
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            bool flg_trabajador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_DIRECCION_MTC.Equals((int)EnumDireccionMTC.DSA);


            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            
            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_operaciones(Id_Empresa, Id_Tipo, Id_Suceso_NO);
            o_Suceso_NO.XID_OTRO_CAMPO = CShrapEncryption.EncryptString(((int)EnumOtroCampo.Otro).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_USUARIO = flg_usuario;
            o_Suceso_NO.ID_OTRO_TITULO = (int)EnumOtroTituoNO.Otro_Ops;
            o_Suceso_NO.FLG_TRABAJADOR = flg_trabajador;
            o_Suceso_NO.FLG_ADMIN = Flg_Admin;

            return View("IndexOps", o_Suceso_NO);
        }
        
        [UserSystem]
        public ActionResult IndexAga(string Index = "", bool Flg_Admin = false)
        {

            T_GENM_SUCESO_NO Suceso_NO = new T_GENM_SUCESO_NO();
            Suceso_NO.ID_PERSONA_JURIDICA = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            Suceso_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            Suceso_NO.ID_SUCESO_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_aga(Suceso_NO);
            Suceso_NO.FLG_USUARIO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            
            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            bool flg_trabajador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_DIRECCION_MTC.Equals((int)EnumDireccionMTC.DSA);

            Suceso_NO.FLG_TRABAJADOR = flg_trabajador;
            Suceso_NO.FLG_ADMIN = Flg_Admin;

            return View("IndexAga", Suceso_NO);
        }
        
        /*[UserSystem]
        public ActionResult IndexAga(string Index = "")
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            

            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            o_Suceso_NO.XID_CIUDAD = "4";
            o_Suceso_NO.XID_PERSONA_JURIDICA = "667";// DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            //int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_aga(o_Suceso_NO);
            o_Suceso_NO.FLG_USUARIO = flg_usuario;

            return View("IndexAga", o_Suceso_NO);
        }*/

        [UserSystem]
        public ActionResult IndexIbis(string Index = "", bool Flg_Admin = false)
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            
            bool flg_trabajador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_DIRECCION_MTC.Equals((int)EnumDireccionMTC.DSA);



            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_V;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_ibis(Id_Empresa, Id_Tipo, Id_Suceso_NO);
            o_Suceso_NO.XID_OTRO_CAMPO = CShrapEncryption.EncryptString(((int)EnumOtroCampo.Otro).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_USUARIO = flg_usuario;
            o_Suceso_NO.FLG_TRABAJADOR = flg_trabajador;
            o_Suceso_NO.FLG_ADMIN = Flg_Admin;

            return View("IndexIbis", o_Suceso_NO);
        }

        [UserSystem]
        public ActionResult IndexNav(string Index = "", bool Flg_Admin = false)
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            bool flg_trabajador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_DIRECCION_MTC.Equals((int)EnumDireccionMTC.DSA);

            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_III;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_nav(Id_Empresa, Id_Tipo, Id_Suceso_NO);

            o_Suceso_NO.o_T_GENM_DATOS_LICENCIA_NO.l_T_MAE_TIPO_LICENCIA = o_Suceso_NO.o_T_GENM_DATOS_LICENCIA_NO.l_T_MAE_TIPO_LICENCIA.Where(p => p.DESCRIPCION_ESPANOL.Contains("PILOTO")).ToList();
            o_Suceso_NO.FLG_USUARIO = flg_usuario;
            o_Suceso_NO.FLG_TRABAJADOR = flg_trabajador;
            o_Suceso_NO.FLG_ADMIN = Flg_Admin;

            return View("IndexNav", o_Suceso_NO);
        }

        [UserSystem]
        public ActionResult IndexIds(string Index = "", bool Flg_Admin = false)
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            bool flg_trabajador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_DIRECCION_MTC.Equals((int)EnumDireccionMTC.DSA);

            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_ids(Id_Empresa, Id_Tipo, Id_Suceso_NO, 0);

            o_Suceso_NO.FLG_CARGO = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_OMA).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_CARGO_FAB = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_Fabricante).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_SITUACION = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumSituacionIDS.Id_Si).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.XID_OTRO_CAMPO = CShrapEncryption.EncryptString(((int)EnumOtroCampo.Otro).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_USUARIO = flg_usuario;
            o_Suceso_NO.FLG_TRABAJADOR = flg_trabajador;
            o_Suceso_NO.FLG_ADMIN = Flg_Admin;

            return View("IndexIds", o_Suceso_NO);

        }

        [UserSystem]
        public ActionResult IndexIdsAoc(string Index = "")
        {
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));


            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            int Id_Giro = (int)EnumGiro.Id_ExplotadorAereo;

            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_ids(Id_Empresa, Id_Tipo, Id_Suceso_NO, Id_Giro);

            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA = o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA.Where(p => p.DESCRIPCION_ESPANOL.Contains("PILOTO")).ToList();
            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.l_T_MAE_TIPO_LICENCIA = o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA.Where(p => p.DESCRIPCION_ESPANOL.Contains("PILOTO")).ToList();
            
            o_Suceso_NO.FLG_CARGO = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_OMA).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_CARGO_FAB = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_Fabricante).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_SITUACION = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumSituacionIDS.Id_Si).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.XID_OTRO_CAMPO = CShrapEncryption.EncryptString(((int)EnumOtroCampo.Otro).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.DESC_IDS = "Ops";
            o_Suceso_NO.ID_OTRO_TITULO = (int)EnumOtroTituoNO.Otro_Ids_Aoc;

            return View("IndexIds", o_Suceso_NO);

        }

        [UserSystem]
        public ActionResult IndexIdsOma(string Index = "")
        {
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));


            T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
            int Id_Tipo = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            int Id_Suceso_NO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            int Id_Giro = (int)EnumGiro.Id_OMA;

            o_Suceso_NO = new T_GENM_SUCESO_NO_LN().prd_get_datos_ids(Id_Empresa, Id_Tipo, Id_Suceso_NO, Id_Giro);

            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA = o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA.Where(p => p.DESCRIPCION_ESPANOL.Contains("CNICO DE MANTENIMIENTO")).ToList();
            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.l_T_MAE_TIPO_LICENCIA = o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA.Where(p => p.DESCRIPCION_ESPANOL.Contains("CNICO DE MANTENIMIENTO")).ToList();
            
            o_Suceso_NO.FLG_CARGO = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_OMA).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_CARGO_FAB = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumCargoIDS.Id_Fabricante).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.FLG_SITUACION = CShrapEncryption.EncryptString(((int)UtilFactoria.EnumSituacionIDS.Id_Si).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.XID_OTRO_CAMPO = CShrapEncryption.EncryptString(((int)EnumOtroCampo.Otro).ToString(), VariablesWeb.AuthKey);
            o_Suceso_NO.DESC_IDS = "Oma";
            o_Suceso_NO.ID_OTRO_TITULO = (int)EnumOtroTituoNO.Otro_Ids_Oma;

            return View("IndexIds", o_Suceso_NO);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaHabilitacion(string Id_PJ, string Id_Giro)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();

            try
            {
                l_Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion_ops(Id_PJ, Id_Giro);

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
                l_Habilitacion = l_Habilitacion
            }, JsonRequestBehavior.AllowGet);

        }

        //GET DATOS DEL NOTIFICADOR
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosNotificador(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO)
        {
            bool valido = true;
            mResponse error;
            bool flg_conexion = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona_dni(t_document, NUMERO_DOCUMENTO);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    error = new mResponse();

                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);
                            break;
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error.Mensaje,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }

                }
            }
            catch (Exception)
            {
                o_T_GENM_PERSONA_NATURAL = null;
            }
            return Json(new
            {
                rpta = valido,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        //LISTAR MATRICULA
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarMatricula(string Index)
        {
            T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            //o_TGENM_AERONAVE_PA.MATRICULA = MATRICULA;

            string message = "";
            bool valid = true;

            try
            {
                o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA_LN().prd_listar_matricula_snsp(Index);

            }
            catch (Exception)
            {
                o_TGENM_AERONAVE_PA = null;
                valid = false;
            }

            return Json(new
            {
                dato = o_TGENM_AERONAVE_PA,
                valid = valid,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult getNameMatricula(string Index)
        {
            T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            //o_TGENM_AERONAVE_PA.MATRICULA = MATRICULA;

            string message = "";
            bool valid = true;
            bool valid2 = true;

            try
            {
                o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA_LN().prd_get_name_matricula(Index);

                if (o_TGENM_AERONAVE_PA == null)
                {
                    valid2 = false; 
                }
            }
            catch (Exception ex)
            {
                o_TGENM_AERONAVE_PA = null;
                valid = false;
                message = ex.Message;
            }

            return Json(new
            {
                dato = o_TGENM_AERONAVE_PA,
                valid = valid,
                valid2 = valid2,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetPersonalLicencia(string XID_TIPO_LICENCIA, string NUMERO_LICENCIA)
        {
            T_GENM_PERSONAL_AERONAUTICO o_TGENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
            try
            {
                o_TGENM_PERSONAL_AERONAUTICO = new T_GENM_LICENCIA_LN().prd_consulta_licencia(2, XID_TIPO_LICENCIA, NUMERO_LICENCIA);
            }
            catch (Exception)
            {
                o_TGENM_PERSONAL_AERONAUTICO = null;
            }
            return Json(new
            {
                dato = o_TGENM_PERSONAL_AERONAUTICO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetOperadorAerodromo(string Index)
        {
            T_MAE_AERODROMO o_AERODROMO = new T_MAE_AERODROMO();
            //o_TGENM_AERONAVE_PA.MATRICULA = MATRICULA;

            string message = "";
            bool valid = true;

            try
            {
                o_AERODROMO = new T_MAE_AERODROMO_LN().prd_get_operador_aerodromo(Index);

            }
            catch (Exception)
            {
                o_AERODROMO = null;
                valid = false;
            }

            return Json(new
            {
                dato = o_AERODROMO,
                valid = valid,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        //LISTAR EMPRESA NAV
        [UserSystem]
        [HttpPost]
        public JsonResult ListarMatriculaNav(string Id_PJ)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_AERONAVE_PA> l_MATRICULA_NAV = new List<T_GENM_AERONAVE_PA>();

            try
            {
                l_MATRICULA_NAV = new T_GENM_AERONAVE_PA_LN().prd_lista_matricula_nav(Id_PJ);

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
                l_MATRICULA_NAV = l_MATRICULA_NAV
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosBasico(string Index)
        {
            List<T_GENM_DATOS_BASICO_NO> l_DATOS_BASICO = new List<T_GENM_DATOS_BASICO_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_DATOS_BASICO = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_BASICO = l_DATOS_BASICO });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosVehiculo(string Index)
        {
            List<T_GENM_DATOS_VEHICULO_NO> l_DATOS_VEHICULO = new List<T_GENM_DATOS_VEHICULO_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_DATOS_VEHICULO = new T_GENM_DATOS_VEHICULO_NO_LN().prd_lista_datos_vehiculo(Index);
            }


            return Json(new { l_DATOS_VEHICULO = l_DATOS_VEHICULO });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosBasicoNav(string Index)
        {
            List<T_GENM_DATOS_BASICO_NAV_NO> l_DATOS_BASICO = new List<T_GENM_DATOS_BASICO_NAV_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_DATOS_BASICO = new T_GENM_DATOS_BASICO_NAV_NO_LN().prd_lista_datos_basico_nav(Index);
            }


            return Json(new { l_DATOS_BASICO = l_DATOS_BASICO });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOpsNO(string o_Suceso, string o_Ambiental, string l_Basico, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_SUCESO_NO o_T_GENM_SUCESO_NO = JsonConvert.DeserializeObject<T_GENM_SUCESO_NO>(o_Suceso, settings);
                T_GENM_DATOS_AMBIENTALES_NO o_T_GENM_DATOS_AMBIENTALES_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_AMBIENTALES_NO>(o_Ambiental, settings);
                List<T_GENM_DATOS_BASICO_NO> list_Basico = JsonConvert.DeserializeObject<List<T_GENM_DATOS_BASICO_NO>>(l_Basico, settings);
                

                T_GENM_SUCESO_NO o_SUCESO_NO = new T_GENM_SUCESO_NO();
                //Datos del Suceso
                o_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_I;
                o_SUCESO_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Operaciones;
                o_SUCESO_NO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_TITULO_SUCESO_NO);
                o_SUCESO_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.RAZON_SOCIAL);                
                o_SUCESO_NO.ID_HABILITACION = o_T_GENM_SUCESO_NO.XID_HABILITACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_HABILITACION.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FECHA_SUCESO = o_T_GENM_SUCESO_NO.FECHA_SUCESO;
                o_SUCESO_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.HORA_SUCESO);

                o_SUCESO_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO);
                o_SUCESO_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO));
                
                o_SUCESO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_AERODROMO);
                o_SUCESO_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.LOCALIZACION_POSICION);
                o_SUCESO_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.NUMERO_VUELO);
                o_SUCESO_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_SUCESO);
                o_SUCESO_NO.ID_NATURALEZA_VUELO = o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_FASE_VUELO = (o_T_GENM_SUCESO_NO.XID_FASE_VUELO == null || DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_FASE_VUELO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_FASE_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FEC_REG = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FEC_ACT = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FLG_ESTADO = true;
                o_SUCESO_NO.ID_TIPO_SERVICIO_SSP = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_TIPO_SERVICIO_SSP);
                o_SUCESO_NO.DESC_TITULO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.DESC_TITULO);
                
                //Datos del Notificador
                
                //Datos Basicos
                List<T_GENM_DATOS_BASICO_NO> l_Datos_Basico = new List<T_GENM_DATOS_BASICO_NO>();
                if (list_Basico != null)
                {
                    foreach (T_GENM_DATOS_BASICO_NO objDatoBasico in list_Basico)
                    {
                        T_GENM_DATOS_BASICO_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NO();

                        if (DataUtil.NullString(objDatoBasico.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objDatoBasico.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                        }
                        //o_Datos_Basico.ID_SUCESO_NO = objDatoBasico.XID_SUCESO_NO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDatoBasico.XID_SUCESO_NO, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(objDatoBasico.ID_AERONAVE_PA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(objDatoBasico.MATRICULA).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = objDatoBasico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_MODELO_PA = (objDatoBasico.XID_MODELO_PA == null || DataUtil.NullString(objDatoBasico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDatoBasico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(objDatoBasico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(objDatoBasico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(objDatoBasico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(objDatoBasico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_AERODROMO_ORIGEN = DataUtil.ObjectToStringTryParse(objDatoBasico.DESC_AERODROMO_ORIGEN).ToUpper();
                        o_Datos_Basico.DESC_AERODROMO_DESTINO = DataUtil.ObjectToStringTryParse(objDatoBasico.DESC_AERODROMO_DESTINO).ToUpper();
                        o_Datos_Basico.RUMBO = DataUtil.ObjectToStringTryParse(objDatoBasico.RUMBO).ToUpper();
                        o_Datos_Basico.VELOCIDAD = DataUtil.ObjectToDecimal_RoundPlace(objDatoBasico.VELOCIDAD,2);
                        o_Datos_Basico.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(objDatoBasico.NIVEL_VUELO_ALTITUD);                        
                        o_Datos_Basico.IAS = DataUtil.ObjectToStringTryParse(objDatoBasico.IAS).ToUpper();
                        o_Datos_Basico.FIR = DataUtil.ObjectToStringTryParse(objDatoBasico.FIR).ToUpper();
                        o_Datos_Basico.FLG_EDTOPS = objDatoBasico.FLG_EDTOPS;
                        o_Datos_Basico.ID_FASE_VUELO = objDatoBasico.XID_FASE_VUELO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDatoBasico.XID_FASE_VUELO, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(objDatoBasico.DESC_FASE_VUELO).ToUpper();
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_DATOS_BASICO_NO",
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_AERODROMO_ORIGEN", emp.DESC_AERODROMO_ORIGEN),
                                           new XElement("DESC_AERODROMO_DESTINO", emp.DESC_AERODROMO_DESTINO),
                                           new XElement("RUMBO", emp.RUMBO),
                                           new XElement("VELOCIDAD", emp.VELOCIDAD),
                                           new XElement("NIVEL_VUELO_ALTITUD", emp.NIVEL_VUELO_ALTITUD),
                                           new XElement("IAS", emp.IAS),
                                           new XElement("FIR", emp.FIR),
                                           new XElement("FLG_EDTOPS", emp.FLG_EDTOPS),
                                           new XElement("ID_FASE_VUELO", emp.ID_FASE_VUELO)
                                       ));

                //Datos Ambientales
                List<T_GENM_DATOS_AMBIENTALES_NO> l_Datos_Ambientales = new List<T_GENM_DATOS_AMBIENTALES_NO>();

                if (o_T_GENM_DATOS_AMBIENTALES_NO != null)
                {
                    T_GENM_DATOS_AMBIENTALES_NO o_Datos_Ambientales = new T_GENM_DATOS_AMBIENTALES_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Ambientales.ID_DATOS_AMBIENTALES_NO = 0;
                    }
                    else
                    {
                        o_Datos_Ambientales.ID_DATOS_AMBIENTALES_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO.Trim(), VariablesWeb.AuthKey));
                    }

                    //o_Datos_Ambientales.ID_SUCESO_NO = o_T_GENM_DATOS_AMBIENTALES_NO.XID_SUCESO_NO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_SUCESO_NO, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB);
                    o_Datos_Ambientales.VELOCIDAD_AMB = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB, 2);
                    o_Datos_Ambientales.ID_TIPO_NUBE = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ALTITUD_AMB = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB, 2);
                    o_Datos_Ambientales.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB);
                    o_Datos_Ambientales.ID_TIPO_PRECIPITACION = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_INTENSIDAD = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_ESTADO_PISTA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_CATEGORIA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.VISIBILIDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD);
                    o_Datos_Ambientales.ID_TIPO_VISIBILIDAD = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_NIEBLA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_HELADA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_HELADA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_HELADA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_HELADA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_TURBULENCIA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.TEMPERATURA = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA, 2);
                    l_Datos_Ambientales.Add(o_Datos_Ambientales);

                }

                var xEleDatosAmbientales = new XElement("ROW",
                            from emp in l_Datos_Ambientales
                            select new XElement("T_GENM_DATOS_AMBIENTALES_NO",
                                           new XElement("ID_DATOS_AMBIENTALES_NO", emp.ID_DATOS_AMBIENTALES_NO),
                                            new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("DIRECCION_AMB", emp.DIRECCION_AMB),
                                           new XElement("VELOCIDAD_AMB", emp.VELOCIDAD_AMB),
                                           new XElement("ID_TIPO_NUBE", emp.ID_TIPO_NUBE),
                                           new XElement("ALTITUD_AMB", emp.ALTITUD_AMB),
                                           new XElement("UN_OCTAVO_AMB", emp.UN_OCTAVO_AMB),
                                           new XElement("ID_TIPO_PRECIPITACION", emp.ID_TIPO_PRECIPITACION),
                                           new XElement("ID_TIPO_INTENSIDAD", emp.ID_TIPO_INTENSIDAD),
                                           new XElement("ID_ESTADO_PISTA", emp.ID_ESTADO_PISTA),
                                           new XElement("ID_TIPO_CATEGORIA", emp.ID_TIPO_CATEGORIA),
                                           new XElement("VISIBILIDAD", emp.VISIBILIDAD),
                                           new XElement("ID_TIPO_VISIBILIDAD", emp.ID_TIPO_VISIBILIDAD),
                                           new XElement("ID_TIPO_NIEBLA", emp.ID_TIPO_NIEBLA),
                                           new XElement("ID_TIPO_HELADA", emp.ID_TIPO_HELADA),
                                           new XElement("ID_TIPO_TURBULENCIA", emp.ID_TIPO_TURBULENCIA),
                                           new XElement("TEMPERATURA", emp.TEMPERATURA)
                                       ));


                if (DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_SUCESO_NO_LN().prd_insertar_ops_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosAmbientales);
                }
                else
                {
                    o_SUCESO_NO.ID_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_SUCESO_NO_LN().prd_update_ops_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosAmbientales);
                    result["Id_Suceso"] = o_SUCESO_NO.ID_SUCESO_NO;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, o_SUCESO_NO.ID_TIPO_SUCESO_NO, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_SSP o_T_Gend_Archivo = new T_GEND_ARCHIVO_SSP();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(result["Id_Suceso"]);


                                resultArchivo = new T_GEND_ARCHIVO_SSP_LN().prd_inserta_archivo(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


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
                url = Url.Action("Index"),          
            }, JsonRequestBehavior.AllowGet);
        }
                
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAgaNO(string oSuceso, string lDatosBasico, string lDatosVehiculo, string lTituloSuceso, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            bool FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };
                
                T_GENM_SUCESO_NO o_T_GENM_SUCESO_NO = JsonConvert.DeserializeObject<T_GENM_SUCESO_NO>(oSuceso, settings);
                List<T_GENM_DATOS_BASICO_NO> list_Basico = JsonConvert.DeserializeObject<List<T_GENM_DATOS_BASICO_NO>>(lDatosBasico, settings);
                List<T_GENM_DATOS_VEHICULO_NO> list_Vehiculo = JsonConvert.DeserializeObject<List<T_GENM_DATOS_VEHICULO_NO>>(lDatosVehiculo, settings);
                List<T_GEND_TITULO_SUCESO_NO> list_Titulo = JsonConvert.DeserializeObject<List<T_GEND_TITULO_SUCESO_NO>>(lTituloSuceso, settings);
                
                T_GENM_SUCESO_NO o_SUCESO_NO = new T_GENM_SUCESO_NO();
                //Datos del Suceso
                o_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
                o_SUCESO_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Aerodromos;
                o_SUCESO_NO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_AERODROMO);
                o_SUCESO_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_TITULO_SUCESO_NO);
                o_SUCESO_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.RAZON_SOCIAL);
                o_SUCESO_NO.ID_GIRO = o_T_GENM_SUCESO_NO.XID_GIRO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_GIRO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_HABILITACION = o_T_GENM_SUCESO_NO.XID_HABILITACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_HABILITACION.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FECHA_SUCESO = o_T_GENM_SUCESO_NO.FECHA_SUCESO;
                o_SUCESO_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.HORA_SUCESO);

                o_SUCESO_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO);
                o_SUCESO_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO));
                                        
                o_SUCESO_NO.ID_CIUDAD = o_T_GENM_SUCESO_NO.XID_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_CIUDAD.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.LOCALIZACION_POSICION);
                o_SUCESO_NO.ID_UBICACION_SUCESO = o_T_GENM_SUCESO_NO.XID_UBICACION_SUCESO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_UBICACION_SUCESO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.NUMERO_VUELO);
                o_SUCESO_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_SUCESO);
                o_SUCESO_NO.ID_NATURALEZA_VUELO = o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_FASE_VUELO = (o_T_GENM_SUCESO_NO.XID_FASE_VUELO == null || DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_FASE_VUELO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_FASE_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.NOMBRE_EXPLOTADOR = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.NOMBRE_EXPLOTADOR);
                o_SUCESO_NO.FEC_REG = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FLG_ESTADO = true;

                o_SUCESO_NO.FLG_NOTIFICA = true; //o_T_GENM_SUCESO_NO.FLG_NOTIFICA;

                //Datos del Pasajero
                List<T_GENM_DATOS_BASICO_NO> l_Datos_Basico = new List<T_GENM_DATOS_BASICO_NO>();
                if (list_Basico != null)
                {
                    foreach (T_GENM_DATOS_BASICO_NO obj_Basico in list_Basico)
                    {
                        T_GENM_DATOS_BASICO_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NO();

                        if (DataUtil.NullString(obj_Basico.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_DATOS_BASICO_NO",
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC)
                                       ));

                //Vehiculo
                List<T_GENM_DATOS_VEHICULO_NO> l_Vehiculo = new List<T_GENM_DATOS_VEHICULO_NO>();
                if (list_Vehiculo != null)
                {
                    foreach (T_GENM_DATOS_VEHICULO_NO objVehiculo in list_Vehiculo)
                    {
                        T_GENM_DATOS_VEHICULO_NO o_Vehiculo = new T_GENM_DATOS_VEHICULO_NO();

                        if (DataUtil.NullString(objVehiculo.XID_DATOS_VEHICULO_NO).Trim().Equals(string.Empty))
                        {
                            o_Vehiculo.ID_DATOS_VEHICULO_NO = 0;
                        }
                        else
                        {
                            o_Vehiculo.ID_DATOS_VEHICULO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objVehiculo.XID_DATOS_VEHICULO_NO, VariablesWeb.AuthKey));
                        }
                        o_Vehiculo.VEHICULO = DataUtil.ObjectToStringTryParse(objVehiculo.VEHICULO);
                        o_Vehiculo.PLACA_RODAJE = DataUtil.ObjectToStringTryParse(objVehiculo.PLACA_RODAJE);
                        o_Vehiculo.CODIGO_AD = DataUtil.ObjectToStringTryParse(objVehiculo.CODIGO_AD);
                        o_Vehiculo.PROPIETARIO = DataUtil.ObjectToStringTryParse(objVehiculo.PROPIETARIO);
                        l_Vehiculo.Add(o_Vehiculo);
                    }
                }

                var xEleVehiculo = new XElement("ROW",
                            from emp in l_Vehiculo
                            select new XElement("T_GENM_DATOS_VEHICULO_NO",
                                           new XElement("ID_DATOS_VEHICULO_NO", emp.ID_DATOS_VEHICULO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("VEHICULO", emp.VEHICULO),
                                           new XElement("PLACA_RODAJE", emp.PLACA_RODAJE),
                                           new XElement("CODIGO_AD", emp.CODIGO_AD),
                                           new XElement("PROPIETARIO", emp.PROPIETARIO)
                                       ));

                //Acciones
                List<T_GEND_TITULO_SUCESO_NO> l_Titulo = new List<T_GEND_TITULO_SUCESO_NO>();
                if (list_Titulo != null)
                {
                    foreach (T_GEND_TITULO_SUCESO_NO objTitulo in list_Titulo)
                    {
                        T_GEND_TITULO_SUCESO_NO o_Titulo = new T_GEND_TITULO_SUCESO_NO();

                        if (DataUtil.NullString(objTitulo.XID_DET_TITULO_SUCESO_NO).Trim().Equals(string.Empty))
                        {
                            o_Titulo.ID_DET_TITULO_SUCESO_NO = 0;
                        }
                        else
                        {
                            o_Titulo.ID_DET_TITULO_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objTitulo.XID_DET_TITULO_SUCESO_NO, VariablesWeb.AuthKey));
                        }
                        o_Titulo.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(objTitulo.ID_TITULO_SUCESO_NO);
                        l_Titulo.Add(o_Titulo);
                    }
                }

                var xEleTitulo = new XElement("ROW",
                            from emp in l_Titulo
                            select new XElement("T_GEND_TITULO_SUCESO_NO",
                                           new XElement("ID_DET_TITULO_SUCESO_NO", emp.ID_DET_TITULO_SUCESO_NO),
                                           new XElement("ID_TITULO_SUCESO_NO", emp.ID_TITULO_SUCESO_NO)
                                       ));

                //Titulo


                if (DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_SUCESO_NO_LN().prd_insertar_aga_no(o_SUCESO_NO, xEleDatosBasico, xEleVehiculo, xEleTitulo);
                }
                else
                {
                    o_SUCESO_NO.ID_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_SUCESO_NO_LN().prd_update_aga_no(o_SUCESO_NO, xEleDatosBasico, xEleVehiculo, xEleTitulo);
                    result["Id_Suceso"] = o_SUCESO_NO.ID_SUCESO_NO;
                }
                
                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, o_SUCESO_NO.ID_TIPO_SUCESO_NO, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_SSP o_T_Gend_Archivo = new T_GEND_ARCHIVO_SSP();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(result["Id_Suceso"]);


                                resultArchivo = new T_GEND_ARCHIVO_SSP_LN().prd_inserta_archivo(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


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
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveIbisNO(string o_Suceso, string o_Aves, string o_Afectacion, string l_Parte_Aeronave, string l_Consecuencia, string o_Basico, string o_Motor, string o_Ambiental, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_SUCESO_NO o_T_GENM_SUCESO_NO = JsonConvert.DeserializeObject<T_GENM_SUCESO_NO>(o_Suceso, settings);
                T_GENM_DATOS_AVES_NO o_T_GENM_DATOS_AVES_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_AVES_NO>(o_Aves, settings);
                T_GENM_AFECTACION o_T_GENM_AFECTACION = JsonConvert.DeserializeObject<T_GENM_AFECTACION>(o_Afectacion, settings);
                List<T_GEND_AERONAVE_AFECTADA> list_Parte_Aeronave = JsonConvert.DeserializeObject<List<T_GEND_AERONAVE_AFECTADA>>(l_Parte_Aeronave, settings);
                List<T_GEND_CONSE_AFECTADA> list_Consecuencia = JsonConvert.DeserializeObject<List<T_GEND_CONSE_AFECTADA>>(l_Consecuencia, settings);
                T_GENM_DATOS_BASICO_NO o_T_GENM_DATOS_BASICO_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_BASICO_NO>(o_Basico, settings);
                T_GENM_DATOS_MOTOR_NO o_T_GENM_DATOS_MOTOR_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_MOTOR_NO>(o_Motor, settings);
                T_GENM_DATOS_AMBIENTALES_NO o_T_GENM_DATOS_AMBIENTALES_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_AMBIENTALES_NO>(o_Ambiental, settings);
                
                T_GENM_SUCESO_NO o_SUCESO_NO = new T_GENM_SUCESO_NO();
                //Datos del Suceso
                o_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_V;
                o_SUCESO_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Aerodromos;
                o_SUCESO_NO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.RAZON_SOCIAL);
                o_SUCESO_NO.ID_HABILITACION = o_T_GENM_SUCESO_NO.XID_HABILITACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_HABILITACION.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FECHA_SUCESO = o_T_GENM_SUCESO_NO.FECHA_SUCESO;
                o_SUCESO_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.HORA_SUCESO);

                o_SUCESO_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO);
                o_SUCESO_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO));

                o_SUCESO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_AERODROMO);
                o_SUCESO_NO.FLG_DETERMINADO = o_T_GENM_SUCESO_NO.FLG_DETERMINADO;
                o_SUCESO_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_SUCESO);
                o_SUCESO_NO.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_ADICIONAL);
                o_SUCESO_NO.ID_NATURALEZA_VUELO = (o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO == null || DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_NATURALEZA_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FEC_REG = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FEC_ACT = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FLG_ESTADO = true;
                

                //Datos del Ave
                List<T_GENM_DATOS_AVES_NO> l_Aves = new List<T_GENM_DATOS_AVES_NO>();

                if (o_T_GENM_DATOS_AVES_NO != null)
                {
                    T_GENM_DATOS_AVES_NO o_Datos_Aves = new T_GENM_DATOS_AVES_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_AVES_NO.XID_DATOS_AVES_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Aves.ID_DATOS_AVES_NO = 0;
                    }
                    else
                    {
                        o_Datos_Aves.ID_DATOS_AVES_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AVES_NO.XID_DATOS_AVES_NO.Trim(), VariablesWeb.AuthKey));
                    }

                    o_Datos_Aves.DESCRIPCION_AVE = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_AVES_NO.DESCRIPCION_AVE).ToUpper();
                    o_Datos_Aves.ID_TAMANO_AVE = (o_T_GENM_DATOS_AVES_NO.XID_TAMANO_AVE == null || DataUtil.NullString(o_T_GENM_DATOS_AVES_NO.XID_TAMANO_AVE).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AVES_NO.XID_TAMANO_AVE, VariablesWeb.AuthKey));
                    o_Datos_Aves.ID_AVE_OBSERVADA = (o_T_GENM_DATOS_AVES_NO.XID_AVE_OBSERVADA == null || DataUtil.NullString(o_T_GENM_DATOS_AVES_NO.XID_AVE_OBSERVADA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AVES_NO.XID_AVE_OBSERVADA, VariablesWeb.AuthKey));
                    o_Datos_Aves.ID_AVE_GOLPEADA = (o_T_GENM_DATOS_AVES_NO.XID_AVE_GOLPEADA == null || DataUtil.NullString(o_T_GENM_DATOS_AVES_NO.XID_AVE_GOLPEADA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AVES_NO.XID_AVE_GOLPEADA, VariablesWeb.AuthKey));
                    o_Datos_Aves.ID_ESPECIE_AVE = (o_T_GENM_DATOS_AVES_NO.XID_ESPECIE_AVE == null || DataUtil.NullString(o_T_GENM_DATOS_AVES_NO.XID_ESPECIE_AVE).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AVES_NO.XID_ESPECIE_AVE, VariablesWeb.AuthKey));
                    l_Aves.Add(o_Datos_Aves);
                }

                var xEleAves = new XElement("ROW",
                            from emp in l_Aves
                            select new XElement("T_GENM_DATOS_AVES_NO",
                                           new XElement("ID_DATOS_AVES_NO", emp.ID_DATOS_AVES_NO),
                                           new XElement("DESCRIPCION_AVE", emp.DESCRIPCION_AVE),
                                           new XElement("ID_TAMANO_AVE", emp.ID_TAMANO_AVE),
                                           new XElement("ID_AVE_OBSERVADA", emp.ID_AVE_OBSERVADA),
                                           new XElement("ID_AVE_GOLPEADA", emp.ID_AVE_GOLPEADA),
                                           new XElement("ID_ESPECIE_AVE", emp.ID_ESPECIE_AVE)
                                       ));

                //Datos Afectacion
                List<T_GENM_AFECTACION> l_Afectacion = new List<T_GENM_AFECTACION>();

                if (o_T_GENM_AFECTACION != null)
                {
                    T_GENM_AFECTACION o_Datos_Afectacion = new T_GENM_AFECTACION();

                    if (DataUtil.NullString(o_T_GENM_AFECTACION.XID_AFECTACION).Trim().Equals(string.Empty))
                    {
                        o_Datos_Afectacion.ID_AFECTACION = 0;
                    }
                    else
                    {
                        o_Datos_Afectacion.ID_AFECTACION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AFECTACION.XID_AFECTACION.Trim(), VariablesWeb.AuthKey));
                    }

                    //o_Datos_Afectacion.ID_PARTE_AERONAVE = (o_T_GENM_AFECTACION.XID_PARTE_AERONAVE == null || DataUtil.NullString(o_T_GENM_AFECTACION.XID_PARTE_AERONAVE).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AFECTACION.XID_PARTE_AERONAVE, VariablesWeb.AuthKey));
                    //o_Datos_Afectacion.DESC_PARTE_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_AFECTACION.DESC_PARTE_AERONAVE).ToUpper();
                    o_Datos_Afectacion.FLG_TRIP_NOTIFICADA = o_T_GENM_AFECTACION.FLG_TRIP_NOTIFICADA;
                    l_Afectacion.Add(o_Datos_Afectacion);
                }

                var xEleAfectacion = new XElement("ROW",
                            from emp in l_Afectacion
                            select new XElement("T_GENM_AFECTACION",
                                           new XElement("ID_AFECTACION", emp.ID_AFECTACION),
                                           //new XElement("ID_PARTE_AERONAVE", emp.ID_PARTE_AERONAVE),
                                           //new XElement("DESC_PARTE_AERONAVE", emp.DESC_PARTE_AERONAVE),
                                           new XElement("FLG_TRIP_NOTIFICADA", emp.FLG_TRIP_NOTIFICADA)
                                       ));

                //lista parte aeronave
                List<T_GEND_AERONAVE_AFECTADA> lista_ParteAeronave = new List<T_GEND_AERONAVE_AFECTADA>();
                if (list_Parte_Aeronave != null)
                {
                    foreach (T_GEND_AERONAVE_AFECTADA objParteAeronave in list_Parte_Aeronave)
                    {
                        T_GEND_AERONAVE_AFECTADA o_ParteAeronave = new T_GEND_AERONAVE_AFECTADA();

                        if (DataUtil.NullString(objParteAeronave.XID_AERONAVE_AFECTADA).Trim().Equals(string.Empty))
                        {
                            o_ParteAeronave.ID_AERONAVE_AFECTADA = 0;
                        }
                        else
                        {
                            o_ParteAeronave.ID_AERONAVE_AFECTADA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objParteAeronave.XID_AERONAVE_AFECTADA, VariablesWeb.AuthKey));
                        }
                        o_ParteAeronave.ID_PARTE_AERONAVE = DataUtil.ObjectToIntTryParse(objParteAeronave.ID_PARTE_AERONAVE);
                        o_ParteAeronave.DESCRIPCION = DataUtil.ObjectToStringTryParse(objParteAeronave.DESCRIPCION).ToUpper();
                        o_ParteAeronave.ID_AFECTACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objParteAeronave.XID_AFECTACION, VariablesWeb.AuthKey));
                        lista_ParteAeronave.Add(o_ParteAeronave);
                    }
                }

                var xEleParteAeronave = new XElement("ROW",
                            from emp in lista_ParteAeronave
                            select new XElement("T_GEND_AERONAVE_AFECTADA",
                                           new XElement("ID_AERONAVE_AFECTADA", emp.ID_AERONAVE_AFECTADA),
                                           new XElement("ID_PARTE_AERONAVE", emp.ID_PARTE_AERONAVE),
                                           new XElement("DESCRIPCION", emp.DESCRIPCION),
                                           new XElement("ID_AFECTACION", emp.ID_AFECTACION)
                                       ));

                //lista consecuencia
                List<T_GEND_CONSE_AFECTADA> lista_Consecuencia = new List<T_GEND_CONSE_AFECTADA>();
                if (list_Consecuencia != null)
                {
                    foreach (T_GEND_CONSE_AFECTADA objConsecuencia in list_Consecuencia)
                    {
                        T_GEND_CONSE_AFECTADA o_Consecuencia = new T_GEND_CONSE_AFECTADA();

                        if (DataUtil.NullString(objConsecuencia.XID_CONSE_AFECTADA).Trim().Equals(string.Empty))
                        {
                            o_Consecuencia.ID_CONSE_AFECTADA = 0;
                        }
                        else
                        {
                            o_Consecuencia.ID_CONSE_AFECTADA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objConsecuencia.XID_CONSE_AFECTADA, VariablesWeb.AuthKey));
                        }
                        o_Consecuencia.ID_CONSECUENCIA_VUELO = DataUtil.ObjectToIntTryParse(objConsecuencia.ID_CONSECUENCIA_VUELO);
                        o_Consecuencia.DESCRIPCION = DataUtil.ObjectToStringTryParse(objConsecuencia.DESCRIPCION).ToUpper();
                        o_Consecuencia.ID_AFECTACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objConsecuencia.XID_AFECTACION, VariablesWeb.AuthKey));
                        lista_Consecuencia.Add(o_Consecuencia);
                    }
                }

                var xEleConsecuencia = new XElement("ROW",
                            from emp in lista_Consecuencia
                            select new XElement("T_GEND_CONSE_AFECTADA",
                                           new XElement("ID_CONSE_AFECTADA", emp.ID_CONSE_AFECTADA),
                                           new XElement("ID_CONSECUENCIA_VUELO", emp.ID_CONSECUENCIA_VUELO),
                                           new XElement("DESCRIPCION", emp.DESCRIPCION),
                                           new XElement("ID_AFECTACION", emp.ID_AFECTACION)
                                       ));

                //Datos Basicos
                List<T_GENM_DATOS_BASICO_NO> l_Datos_Basico = new List<T_GENM_DATOS_BASICO_NO>();
                if (o_T_GENM_DATOS_BASICO_NO != null)
                {
                    
                    T_GENM_DATOS_BASICO_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_BASICO_NO.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Basico.ID_DATOS_BASICO_NO = 0;
                    }
                    else
                    {
                        o_Datos_Basico.ID_DATOS_BASICO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_BASICO_NO.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                    }
                    o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_BASICO_NO.ID_AERONAVE_PA);
                    o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.MATRICULA).ToUpper();
                    o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.DESC_FABRICANTE).ToUpper();
                    o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.DESC_MODELO).ToUpper();
                    o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.NRO_SERIE).ToUpper();
                    o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN);
                    o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO);
                    o_Datos_Basico.FLG_MATRICULA_DGAC = o_T_GENM_DATOS_BASICO_NO.FLG_MATRICULA_DGAC;


                    o_Datos_Basico.DESC_CAUSA_FALLO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.DESC_CAUSA_FALLO).ToUpper();
                    o_Datos_Basico.ID_FASE_VUELO = (o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO == null || DataUtil.NullString(o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO, VariablesWeb.AuthKey));
                    o_Datos_Basico.NIVEL_VUELO_ALTITUD = o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD;
                    o_Datos_Basico.PISTA_UTILIZADA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.PISTA_UTILIZADA).ToUpper();
                    o_Datos_Basico.RUMBO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.RUMBO).ToUpper();
                    o_Datos_Basico.IAS = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_BASICO_NO.IAS).ToUpper();
                    o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_BASICO_NO.NRO_PASAJERO);
                    o_Datos_Basico.NRO_TRIPULANTE = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_BASICO_NO.NRO_TRIPULANTE);
                    l_Datos_Basico.Add(o_Datos_Basico);
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_DATOS_BASICO_NO",
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("DESC_CAUSA_FALLO", emp.DESC_CAUSA_FALLO),
                                           new XElement("ID_FASE_VUELO", emp.ID_FASE_VUELO),
                                           new XElement("NIVEL_VUELO_ALTITUD", emp.NIVEL_VUELO_ALTITUD),
                                           new XElement("PISTA_UTILIZADA", emp.PISTA_UTILIZADA),
                                           new XElement("RUMBO", emp.RUMBO),
                                           new XElement("IAS", emp.IAS),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                           new XElement("NRO_TRIPULANTE", emp.NRO_TRIPULANTE)
                                       ));

                //Datos Motor
                List<T_GENM_DATOS_MOTOR_NO> l_Datos_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                if (o_T_GENM_DATOS_MOTOR_NO != null)
                {

                    T_GENM_DATOS_MOTOR_NO o_Datos_Motor = new T_GENM_DATOS_MOTOR_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_MOTOR_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Motor.ID_DATOS_MOTOR_NO = 0;
                    }
                    else
                    {
                        o_Datos_Motor.ID_DATOS_MOTOR_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_MOTOR_NO, VariablesWeb.AuthKey));
                    }
                    o_Datos_Motor.ID_DATOS_BASICO_NO = (o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_BASICO_NO == null || DataUtil.NullString(o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                    o_Datos_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_MOTOR_NO.NUMERO_SERIE).ToUpper();
                    o_Datos_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_MOTOR_NO.DESC_FABRICANTE_MOT).ToUpper();
                    o_Datos_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_MOTOR_NO.DESC_MODELO_MOT).ToUpper();
                    l_Datos_Motor.Add(o_Datos_Motor);
                }

                var xEleDatosMotor = new XElement("ROW",
                            from emp in l_Datos_Motor
                            select new XElement("T_GENM_DATOS_MOTOR_NO",
                                           new XElement("ID_DATOS_MOTOR_NO", emp.ID_DATOS_MOTOR_NO),
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_MOT", emp.DESC_FABRICANTE_MOT),
                                           new XElement("DESC_MODELO_MOT", emp.DESC_MODELO_MOT)
                                       ));

                //Datos Ambientales
                List<T_GENM_DATOS_AMBIENTALES_NO> l_Datos_Ambientales = new List<T_GENM_DATOS_AMBIENTALES_NO>();

                if (o_T_GENM_DATOS_AMBIENTALES_NO != null)
                {
                    T_GENM_DATOS_AMBIENTALES_NO o_Datos_Ambientales = new T_GENM_DATOS_AMBIENTALES_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Ambientales.ID_DATOS_AMBIENTALES_NO = 0;
                    }
                    else
                    {
                        o_Datos_Ambientales.ID_DATOS_AMBIENTALES_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO.Trim(), VariablesWeb.AuthKey));
                    }

                    o_Datos_Ambientales.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB);
                    o_Datos_Ambientales.VELOCIDAD_AMB = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB, 2);
                    o_Datos_Ambientales.ID_TIPO_NUBE = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ALTITUD_AMB = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB, 2);
                    o_Datos_Ambientales.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB).ToUpper();
                    o_Datos_Ambientales.ID_TIPO_PRECIPITACION = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_INTENSIDAD = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_ESTADO_PISTA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_CATEGORIA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.VISIBILIDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD);
                    o_Datos_Ambientales.ID_TIPO_VISIBILIDAD = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_NIEBLA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.ID_TIPO_TURBULENCIA = (o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA == null || DataUtil.NullString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA, VariablesWeb.AuthKey));
                    o_Datos_Ambientales.TEMPERATURA = DataUtil.ObjectToDecimal_RoundPlace(o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA, 2);
                    l_Datos_Ambientales.Add(o_Datos_Ambientales);

                }

                var xEleDatosAmbientales = new XElement("ROW",
                            from emp in l_Datos_Ambientales
                            select new XElement("T_GENM_DATOS_AMBIENTALES_NO",
                                           new XElement("ID_DATOS_AMBIENTALES_NO", emp.ID_DATOS_AMBIENTALES_NO),
                                           new XElement("DIRECCION_AMB", emp.DIRECCION_AMB),
                                           new XElement("VELOCIDAD_AMB", emp.VELOCIDAD_AMB),
                                           new XElement("ID_TIPO_NUBE", emp.ID_TIPO_NUBE),
                                           new XElement("ALTITUD_AMB", emp.ALTITUD_AMB),
                                           new XElement("UN_OCTAVO_AMB", emp.UN_OCTAVO_AMB),
                                           new XElement("ID_TIPO_PRECIPITACION", emp.ID_TIPO_PRECIPITACION),
                                           new XElement("ID_TIPO_INTENSIDAD", emp.ID_TIPO_INTENSIDAD),
                                           new XElement("ID_ESTADO_PISTA", emp.ID_ESTADO_PISTA),
                                           new XElement("ID_TIPO_CATEGORIA", emp.ID_TIPO_CATEGORIA),
                                           new XElement("VISIBILIDAD", emp.VISIBILIDAD),
                                           new XElement("ID_TIPO_VISIBILIDAD", emp.ID_TIPO_VISIBILIDAD),
                                           new XElement("ID_TIPO_NIEBLA", emp.ID_TIPO_NIEBLA),
                                           new XElement("ID_TIPO_TURBULENCIA", emp.ID_TIPO_TURBULENCIA),
                                           new XElement("TEMPERATURA", emp.TEMPERATURA)
                                       ));


                if (DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_SUCESO_NO_LN().prd_insertar_ibis_no(o_SUCESO_NO, xEleAves, xEleAfectacion, xEleParteAeronave, xEleConsecuencia, xEleDatosBasico, xEleDatosMotor, xEleDatosAmbientales);
                }
                else
                {
                    o_SUCESO_NO.ID_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_SUCESO_NO_LN().prd_update_ibis_no(o_SUCESO_NO, xEleAves, xEleAfectacion, xEleParteAeronave, xEleConsecuencia, xEleDatosBasico, xEleDatosMotor, xEleDatosAmbientales);
                    result["Id_Suceso"] = o_SUCESO_NO.ID_SUCESO_NO;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, o_SUCESO_NO.ID_TIPO_SUCESO_NO, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_SSP o_T_Gend_Archivo = new T_GEND_ARCHIVO_SSP();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(result["Id_Suceso"]);


                                resultArchivo = new T_GEND_ARCHIVO_SSP_LN().prd_inserta_archivo(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNavNO(string o_Suceso, string o_Aerodromo, string o_Notificador, string l_Basico, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_SUCESO_NO o_T_GENM_SUCESO_NO = JsonConvert.DeserializeObject<T_GENM_SUCESO_NO>(o_Suceso, settings);
                T_GENM_DATOS_AERODROMO_NO o_T_GENM_DATOS_AERODROMO_NO = JsonConvert.DeserializeObject<T_GENM_DATOS_AERODROMO_NO>(o_Aerodromo, settings);
                T_GENM_NOTIFICADOR_NO o_T_GENM_NOTIFICADOR_NO = JsonConvert.DeserializeObject<T_GENM_NOTIFICADOR_NO>(o_Notificador, settings);
                List<T_GENM_DATOS_BASICO_NAV_NO> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_DATOS_BASICO_NAV_NO>>(l_Basico, settings);
                
                T_GENM_SUCESO_NO o_SUCESO_NO = new T_GENM_SUCESO_NO();
                //Datos del Suceso
                o_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_III;
                o_SUCESO_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_SUCESO_NO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.ID_TITULO_SUCESO_NO);
                o_SUCESO_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.RAZON_SOCIAL);
                o_SUCESO_NO.ID_GIRO = o_T_GENM_SUCESO_NO.XID_GIRO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_GIRO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_HABILITACION = o_T_GENM_SUCESO_NO.XID_HABILITACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_HABILITACION.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FECHA_SUCESO = o_T_GENM_SUCESO_NO.FECHA_SUCESO;
                o_SUCESO_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.HORA_SUCESO);

                o_SUCESO_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO);
                o_SUCESO_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO));
                
                o_SUCESO_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_SUCESO);
                o_SUCESO_NO.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_ADICIONAL);
                o_SUCESO_NO.OBS_TITULO = DataUtil.ObjectToStringTryParse(o_T_GENM_SUCESO_NO.OBS_TITULO);
                o_SUCESO_NO.FEC_REG = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FLG_ESTADO = true;

                o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);
                
                //Datos del Aerodromo
                List<T_GENM_DATOS_AERODROMO_NO> l_Aerodromo = new List<T_GENM_DATOS_AERODROMO_NO>();

                if (o_T_GENM_DATOS_AERODROMO_NO != null)
                {
                    T_GENM_DATOS_AERODROMO_NO o_Datos_Aerodromo = new T_GENM_DATOS_AERODROMO_NO();

                    if (DataUtil.NullString(o_T_GENM_DATOS_AERODROMO_NO.XID_DATOS_AERODROMO_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Aerodromo.ID_DATOS_AERODROMO_NO = 0;
                    }
                    else
                    {
                        o_Datos_Aerodromo.ID_DATOS_AERODROMO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AERODROMO_NO.XID_DATOS_AERODROMO_NO.Trim(), VariablesWeb.AuthKey));
                    }

                    o_Datos_Aerodromo.ID_SUCESO_NO = (o_T_GENM_DATOS_AERODROMO_NO.XID_SUCESO_NO == null || DataUtil.NullString(o_T_GENM_DATOS_AERODROMO_NO.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AERODROMO_NO.XID_SUCESO_NO, VariablesWeb.AuthKey));
                    o_Datos_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AERODROMO_NO.XID_AERODROMO, VariablesWeb.AuthKey));
                    o_Datos_Aerodromo.NOMBRE_EXPLOTADOR = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_AERODROMO_NO.NOMBRE_EXPLOTADOR);
                    o_Datos_Aerodromo.ID_DEPENDENCIA_ATS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_AERODROMO_NO.XID_DEPENDENCIA_ATS, VariablesWeb.AuthKey));
                    o_Datos_Aerodromo.CODIGO_DEPENDENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA);

                    l_Aerodromo.Add(o_Datos_Aerodromo);
                }

                var xEleAerodromo = new XElement("ROW",
                            from emp in l_Aerodromo
                            select new XElement("T_GENM_DATOS_AERODROMO_NO",
                                           new XElement("ID_DATOS_AERODROMO_NO", emp.ID_DATOS_AERODROMO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("ID_AERODROMO", emp.ID_AERODROMO),
                                           new XElement("NOMBRE_EXPLOTADOR", emp.NOMBRE_EXPLOTADOR),
                                           new XElement("ID_DEPENDENCIA_ATS", emp.ID_DEPENDENCIA_ATS),
                                           new XElement("CODIGO_DEPENDENCIA", emp.CODIGO_DEPENDENCIA)
                                       ));

                //Datos del Notificador
                List<T_GENM_NOTIFICADOR_NO> l_Notificador = new List<T_GENM_NOTIFICADOR_NO>();
                if (o_T_GENM_NOTIFICADOR_NO != null)
                {
                    T_GENM_NOTIFICADOR_NO o_Notificadores = new T_GENM_NOTIFICADOR_NO();

                    o_Notificadores.ID_TIPO_DOCU_NOTIFICADOR_NO = DataUtil.ObjectToIntTryParse(o_T_GENM_NOTIFICADOR_NO.ID_TIPO_DOCU_NOTIFICADOR_NO);
                    o_Notificadores.NUMERO_DNI_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.NUMERO_DNI_NOTIFICADOR_NO);
                    o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.NOMBRE_SUPERVISOR).ToUpper();
                    o_Notificadores.NOMBRE_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.NOMBRE_NOTIFICADOR_NO).ToUpper();
                    o_Notificadores.APELLIDO_PATERNO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.APELLIDO_PATERNO_NOTIFICADOR_NO).ToUpper();
                    o_Notificadores.APELLIDO_MATERNO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.APELLIDO_MATERNO_NOTIFICADOR_NO).ToUpper();
                    o_Notificadores.NRO_LIC_NOT = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.NRO_LIC_NOT);
                    o_Notificadores.DESC_TIPO_LIC_NOT = DataUtil.ObjectToStringTryParse(o_T_GENM_NOTIFICADOR_NO.DESC_TIPO_LIC_NOT).ToUpper();
                    l_Notificador.Add(o_Notificadores);
                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_NOTIFICADOR_NO",
                                           new XElement("ID_TIPO_DOCU_NOTIFICADOR_NO", emp.ID_TIPO_DOCU_NOTIFICADOR_NO),
                                           new XElement("NUMERO_DNI_NOTIFICADOR_NO", emp.NUMERO_DNI_NOTIFICADOR_NO),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("NOMBRE_NOTIFICADOR_NO", emp.NOMBRE_NOTIFICADOR_NO),
                                           new XElement("APELLIDO_PATERNO_NOTIFICADOR_NO", emp.APELLIDO_PATERNO_NOTIFICADOR_NO),
                                           new XElement("APELLIDO_MATERNO_NOTIFICADOR_NO", emp.APELLIDO_MATERNO_NOTIFICADOR_NO),
                                           new XElement("NRO_LIC_NOT", emp.NRO_LIC_NOT),
                                           new XElement("DESC_TIPO_LIC_NOT", emp.DESC_TIPO_LIC_NOT)
                                       ));

                //Datos Basicos 
                List<T_GENM_DATOS_BASICO_NAV_NO> l_Datos_Basico = new List<T_GENM_DATOS_BASICO_NAV_NO>();

                if(o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0 )
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_DATOS_BASICO_NAV_NO obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_DATOS_BASICO_NAV_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NAV_NO();

                        if (DataUtil.NullString(obj_Basico.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_DATOS_BASICO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_DATOS_LICENCIA_NO = (obj_Basico.XID_DATOS_LICENCIA_NO == null || DataUtil.NullString(obj_Basico.XID_DATOS_LICENCIA_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_DATOS_LICENCIA_NO, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_DATOS_BASICO_NO",
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                           new XElement("ID_DATOS_LICENCIA_NO", emp.ID_DATOS_LICENCIA_NO),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                           new XElement("NOMBRES", emp.NOMBRES),
                                           new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                           new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)
                                       ));
                
                //Datos Licencia

                if (DataUtil.NullString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_SUCESO_NO_LN().prd_insertar_nav_no(o_SUCESO_NO, xEleAerodromo, xEleNotificador, xEleDatosBasico);
                }
                else
                {
                    o_SUCESO_NO.ID_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_NO.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_SUCESO_NO_LN().prd_update_nav_no(o_SUCESO_NO, xEleAerodromo, xEleNotificador, xEleDatosBasico);
                    result["Id_Suceso"] = o_SUCESO_NO.ID_SUCESO_NO;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, o_SUCESO_NO.ID_TIPO_SUCESO_NO, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_SSP o_T_Gend_Archivo = new T_GEND_ARCHIVO_SSP();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(result["Id_Suceso"]);


                                resultArchivo = new T_GEND_ARCHIVO_SSP_LN().prd_inserta_archivo(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult CargarDatosIDS(string Index, string Id_Suceso, string Flg_Matricula, string Matricula)
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            if (DataUtil.NullString(Id_Suceso).Trim().Equals(string.Empty))
            {
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_parque_aero_no(Index);
            }
            else
            {
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_datos_aero_no(Id_Suceso, Index, Flg_Matricula, Matricula);
            }

            
            
            //o_Suceso.o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
            //o_Suceso.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO = new T_GENM_DATOS_ROTOR_PRINCIPAL_NO();
            //o_Suceso.o_T_GENM_DATOS_ROTOR_COLA_NO = new T_GENM_DATOS_ROTOR_COLA_NO();
            return PartialView("_DatosIDS", o_Suceso);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosBasicoMotor(string Index)
        {
            List<T_GENM_DATOS_MOTOR_NO> l_DATOS_MOTOR = new List<T_GENM_DATOS_MOTOR_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                //l_DATOS_MOTOR = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_MOTOR = l_DATOS_MOTOR });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosBasicoHelice(string Index)
        {
            List<T_GENM_DATOS_HELICE_NO> l_DATOS_HELICE = new List<T_GENM_DATOS_HELICE_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                //l_DATOS_HELICE = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_HELICE = l_DATOS_HELICE });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosRotorPrincipal(string Index)
        {
            List<T_GENM_DATOS_ROTOR_PRINCIPAL_NO> l_DATOS_ROTOR_PRINCIPAL = new List<T_GENM_DATOS_ROTOR_PRINCIPAL_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                //l_DATOS_ROTOR_PRINCIPAL = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_ROTOR_PRINCIPAL = l_DATOS_ROTOR_PRINCIPAL });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosRotorCola(string Index)
        {
            List<T_GENM_DATOS_ROTOR_COLA_NO> l_DATOS_ROTOR_COLA = new List<T_GENM_DATOS_ROTOR_COLA_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                //l_DATOS_ROTOR_COLA = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_ROTOR_COLA = l_DATOS_ROTOR_COLA });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDatosElementoParte(string Index)
        {
            List<T_GENM_DATOS_ELEMENTO_PARTE_NO> l_DATOS_ELEMENTO_PARTE = new List<T_GENM_DATOS_ELEMENTO_PARTE_NO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                //l_DATOS_ELEMENTO_PARTE = new T_GENM_DATOS_BASICO_NO_LN().prd_lista_datos_basico(Index);
            }


            return Json(new { l_DATOS_ELEMENTO_PARTE = l_DATOS_ELEMENTO_PARTE });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoSubCodigoAta(string Index)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_SUB_CODIGO_ATA> l_T_Mae_Sub_Codigo_Ata = new List<T_MAE_SUB_CODIGO_ATA>();

            try
            {
                l_T_Mae_Sub_Codigo_Ata = new T_MAE_SUB_CODIGO_ATA_LN().prd_sel_sub_cod_ata_ids();
                l_T_Mae_Sub_Codigo_Ata = l_T_Mae_Sub_Codigo_Ata.Where(p => p.XID_CODIGO_ATA == Index).ToList();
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
                l_T_Mae_Sub_Codigo_Ata = l_T_Mae_Sub_Codigo_Ata
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveIdsNO(string o_Suceso, string o_Basico, string lis_Motor, string lis_Helice, string lis_Helicoptero, string lis_Falla, string ob_Correctiva, string lis_Correctiva, string lis_Condicion, string ob_Preventiva, string lis_Funcionamiento, string lis_RotorPrincipal, string lis_RotorCola, string o_Naturaleza, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_SUCESO_NO obj_Suceso = JsonConvert.DeserializeObject<T_GENM_SUCESO_NO>(o_Suceso, settings);
                T_GENM_DATOS_BASICO_NO obj_Basico = JsonConvert.DeserializeObject<T_GENM_DATOS_BASICO_NO>(o_Basico, settings);
                List<T_GENM_DATOS_MOTOR_NO> l_Motor = JsonConvert.DeserializeObject<List<T_GENM_DATOS_MOTOR_NO>>(lis_Motor, settings);
                List<T_GENM_DATOS_HELICE_NO> l_Helice = JsonConvert.DeserializeObject<List<T_GENM_DATOS_HELICE_NO>>(lis_Helice, settings);
                List<T_GENM_DATOS_HELICOPTERO_NO> l_Helicoptero = JsonConvert.DeserializeObject<List<T_GENM_DATOS_HELICOPTERO_NO>>(lis_Helicoptero, settings);
                List<T_GENM_COMPONENTE_FALLA_NO> l_Falla = JsonConvert.DeserializeObject<List<T_GENM_COMPONENTE_FALLA_NO>>(lis_Falla, settings);
                T_GENM_ACCION_CORRECTIVA_NO obj_Correctiva = JsonConvert.DeserializeObject<T_GENM_ACCION_CORRECTIVA_NO>(ob_Correctiva, settings);
                List<T_GEND_COMPO_CORRECTIVA_NO> l_Correctiva = JsonConvert.DeserializeObject<List<T_GEND_COMPO_CORRECTIVA_NO>>(lis_Correctiva, settings);
                List<T_GEND_CONDICION_AERONAVE_NO> l_Condicion = JsonConvert.DeserializeObject<List<T_GEND_CONDICION_AERONAVE_NO>>(lis_Condicion, settings);
                T_GENM_ACCION_PREVENTIVA_NO obj_Preventiva = JsonConvert.DeserializeObject<T_GENM_ACCION_PREVENTIVA_NO>(ob_Preventiva, settings);
                List<T_GEND_FASE_SUCESO> l_Funcionamiento = JsonConvert.DeserializeObject<List<T_GEND_FASE_SUCESO>>(lis_Funcionamiento, settings);
                List<T_GENM_DATOS_ROT_PRIN_NO> l_Rotor_Principal = JsonConvert.DeserializeObject<List<T_GENM_DATOS_ROT_PRIN_NO>>(lis_RotorPrincipal, settings);
                List<T_GENM_DATOS_ROT_COLA_NO> l_Rotor_Cola = JsonConvert.DeserializeObject<List<T_GENM_DATOS_ROT_COLA_NO>>(lis_RotorCola, settings);
                T_GENM_NATURALEZA_NO o_NaturalezaSistema = JsonConvert.DeserializeObject<T_GENM_NATURALEZA_NO>(o_Naturaleza, settings);
                

                T_GENM_SUCESO_NO o_SUCESO_NO = new T_GENM_SUCESO_NO();
                //Datos del Suceso
                o_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_II;
                o_SUCESO_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
                o_SUCESO_NO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Suceso.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(obj_Suceso.ID_TITULO_SUCESO_NO);
                o_SUCESO_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(obj_Suceso.RAZON_SOCIAL);
                o_SUCESO_NO.ID_HABILITACION = obj_Suceso.XID_HABILITACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Suceso.XID_HABILITACION.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FECHA_SUCESO = obj_Suceso.FECHA_SUCESO;
                o_SUCESO_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(obj_Suceso.HORA_SUCESO);

                o_SUCESO_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO);
                o_SUCESO_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO), o_SUCESO_NO.HORA_SUCESO));
                
                o_SUCESO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(obj_Suceso.ID_AERODROMO);
                o_SUCESO_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(obj_Suceso.LOCALIZACION_POSICION);
                o_SUCESO_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(obj_Suceso.NUMERO_VUELO);
                o_SUCESO_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(obj_Suceso.OBS_SUCESO);
                o_SUCESO_NO.DESC_TITULO = DataUtil.ObjectToStringTryParse(obj_Suceso.DESC_TITULO);
                
                //o_SUCESO_NO.ID_NATURALEZA_VUELO = obj_Suceso.XID_NATURALEZA_VUELO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Suceso.XID_NATURALEZA_VUELO.Trim(), VariablesWeb.AuthKey));
                o_SUCESO_NO.FEC_REG = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FEC_ACT = Variables.FechaHoy;
                o_SUCESO_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_SUCESO_NO.FLG_ESTADO = true;

                //Datos Basicos
                List<T_GENM_DATOS_BASICO_NO> l_Datos_Basico = new List<T_GENM_DATOS_BASICO_NO>();
                if (obj_Basico != null)
                {                    
                    T_GENM_DATOS_BASICO_NO o_Datos_Basico = new T_GENM_DATOS_BASICO_NO();

                    if (DataUtil.NullString(obj_Basico.XID_DATOS_BASICO_NO).Trim().Equals(string.Empty))
                    {
                        o_Datos_Basico.ID_DATOS_BASICO_NO = 0;
                    }
                    else
                    {
                        o_Datos_Basico.ID_DATOS_BASICO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_DATOS_BASICO_NO, VariablesWeb.AuthKey));
                    }
                    o_Datos_Basico.ID_SUCESO_NO = (obj_Basico.XID_SUCESO_NO == null || DataUtil.NullString(obj_Basico.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_SUCESO_NO, VariablesWeb.AuthKey));
                    o_Datos_Basico.ID_AERONAVE_PA = (obj_Basico.XID_AERONAVE_PA == null || DataUtil.NullString(obj_Basico.XID_AERONAVE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_PA, VariablesWeb.AuthKey));
                    o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                    o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                    o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                    o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                    o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                    o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                    o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                    o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                    o_Datos_Basico.ID_FASE_VUELO = (obj_Basico.XID_FASE_VUELO == null || DataUtil.NullString(obj_Basico.XID_FASE_VUELO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FASE_VUELO, VariablesWeb.AuthKey));
                    o_Datos_Basico.ID_PROCEDIMIENTO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PROCEDIMIENTO);
                    o_Datos_Basico.ID_CAUSA_FALLO_IDS = (obj_Basico.XID_CAUSA_FALLO_IDS == null || DataUtil.NullString(obj_Basico.XID_CAUSA_FALLO_IDS).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_CAUSA_FALLO_IDS, VariablesWeb.AuthKey));
                    o_Datos_Basico.TSN_HORA = DataUtil.ObjectToIntTryParse(obj_Basico.TSN_HORA);
                    o_Datos_Basico.TSN_MINUTO = DataUtil.ObjectToIntTryParse(obj_Basico.TSN_MINUTO);
                    o_Datos_Basico.TSN_CICLO = DataUtil.ObjectToIntTryParse(obj_Basico.TSN_CICLO);
                    o_Datos_Basico.TSLMC_HORA = DataUtil.ObjectToIntTryParse(obj_Basico.TSLMC_HORA);
                    o_Datos_Basico.TSLMC_MINUTO = DataUtil.ObjectToIntTryParse(obj_Basico.TSLMC_MINUTO);
                    o_Datos_Basico.TSLMC_CICLO = DataUtil.ObjectToIntTryParse(obj_Basico.TSLMC_CICLO);
                    o_Datos_Basico.ID_FASE_MANTENIMIENTO = (obj_Basico.XID_FASE_MANTENIMIENTO == null || DataUtil.NullString(obj_Basico.XID_FASE_MANTENIMIENTO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FASE_MANTENIMIENTO, VariablesWeb.AuthKey));
                    o_Datos_Basico.DESC_FASE_MANTENIMIENTO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FASE_MANTENIMIENTO).ToUpper();
                    o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                    o_Datos_Basico.DESC_CAUSA_FALLO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_CAUSA_FALLO).ToUpper();
                    l_Datos_Basico.Add(o_Datos_Basico);
                    
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_DATOS_BASICO_NO",
                                           new XElement("ID_DATOS_BASICO_NO", emp.ID_DATOS_BASICO_NO),
                                           new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("ID_FASE_VUELO", emp.ID_FASE_VUELO),
                                           new XElement("ID_PROCEDIMIENTO", emp.ID_PROCEDIMIENTO),
                                           new XElement("ID_CAUSA_FALLO_IDS", emp.ID_CAUSA_FALLO_IDS),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLO", emp.TSN_CICLO),
                                           new XElement("TSLMC_HORA", emp.TSLMC_HORA),
                                           new XElement("TSLMC_MINUTO", emp.TSLMC_MINUTO),
                                           new XElement("TSLMC_CICLO", emp.TSLMC_CICLO),
                                           new XElement("ID_FASE_MANTENIMIENTO", emp.ID_FASE_MANTENIMIENTO),
                                           new XElement("DESC_FASE_MANTENIMIENTO", emp.DESC_FASE_MANTENIMIENTO),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("DESC_CAUSA_FALLO", emp.DESC_CAUSA_FALLO)
                                       ));

                //Datos Motor
                List<T_GENM_DATOS_MOTOR_NO> l_Datos_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                if (l_Motor != null)
                {
                    foreach (T_GENM_DATOS_MOTOR_NO objMotor in l_Motor)
                    {
                        T_GENM_DATOS_MOTOR_NO o_Datos_Motor = new T_GENM_DATOS_MOTOR_NO();

                        if (DataUtil.NullString(objMotor.XID_DATOS_MOTOR_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Motor.ID_DATOS_MOTOR_NO = 0;
                        }
                        else
                        {
                            o_Datos_Motor.ID_DATOS_MOTOR_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objMotor.XID_DATOS_MOTOR_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Motor.ID_POSICION_MOTOR_PA = DataUtil.ObjectToIntTryParse(objMotor.ID_POSICION_MOTOR_PA);
                        o_Datos_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objMotor.NUMERO_SERIE).ToUpper();
                        o_Datos_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(objMotor.DESC_FABRICANTE_MOT).ToUpper();
                        o_Datos_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(objMotor.DESC_MODELO_MOT).ToUpper();
                        o_Datos_Motor.TSN_HORA = DataUtil.ObjectToIntTryParse(objMotor.TSN_HORA);
                        o_Datos_Motor.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objMotor.TSN_MINUTO);
                        o_Datos_Motor.TSN_CICLOS = DataUtil.ObjectToIntTryParse(objMotor.TSN_CICLOS);
                        o_Datos_Motor.TSO_HORA = DataUtil.ObjectToIntTryParse(objMotor.TSO_HORA);
                        o_Datos_Motor.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objMotor.TSO_MINUTO);
                        o_Datos_Motor.TSO_CICLOS = DataUtil.ObjectToIntTryParse(objMotor.TSO_CICLOS);
                        l_Datos_Motor.Add(o_Datos_Motor);
                    }
                }

                var xEleDatosMotor = new XElement("ROW",
                            from emp in l_Datos_Motor
                            select new XElement("T_GENM_DATOS_MOTOR_NO",
                                           new XElement("ID_DATOS_MOTOR_NO", emp.ID_DATOS_MOTOR_NO),
                                           new XElement("ID_POSICION_MOTOR_PA", emp.ID_POSICION_MOTOR_PA),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_MOT", emp.DESC_FABRICANTE_MOT),
                                           new XElement("DESC_MODELO_MOT", emp.DESC_MODELO_MOT),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLOS", emp.TSN_CICLOS),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("TSO_CICLOS", emp.TSO_CICLOS)
                                       ));

                //Datos Helice
                List<T_GENM_DATOS_HELICE_NO> l_Datos_Helice = new List<T_GENM_DATOS_HELICE_NO>();
                if (l_Helice != null)
                {
                    foreach (T_GENM_DATOS_HELICE_NO objHelice in l_Helice)
                    {
                        T_GENM_DATOS_HELICE_NO o_Datos_Helice = new T_GENM_DATOS_HELICE_NO();

                        if (DataUtil.NullString(objHelice.XID_DATOS_HELICE_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Helice.ID_DATOS_HELICE_NO = 0;
                        }
                        else
                        {
                            o_Datos_Helice.ID_DATOS_HELICE_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objHelice.XID_DATOS_HELICE_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Helice.ID_POSICION_HELICES_PA = DataUtil.ObjectToIntTryParse(objHelice.ID_POSICION_HELICES_PA);
                        o_Datos_Helice.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objHelice.NUMERO_SERIE).ToUpper();
                        o_Datos_Helice.DESC_FABRICANTE_HEL = DataUtil.ObjectToStringTryParse(objHelice.DESC_FABRICANTE_HEL).ToUpper();
                        o_Datos_Helice.DESC_MODELO_HEL = DataUtil.ObjectToStringTryParse(objHelice.DESC_MODELO_HEL).ToUpper();
                        o_Datos_Helice.TSN_HORA = DataUtil.ObjectToIntTryParse(objHelice.TSN_HORA);
                        o_Datos_Helice.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objHelice.TSN_MINUTO);
                        o_Datos_Helice.TSN_CICLOS = DataUtil.ObjectToIntTryParse(objHelice.TSN_CICLOS);
                        o_Datos_Helice.TSO_HORA = DataUtil.ObjectToIntTryParse(objHelice.TSO_HORA);
                        o_Datos_Helice.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objHelice.TSO_MINUTO);
                        o_Datos_Helice.TSO_CICLOS = DataUtil.ObjectToIntTryParse(objHelice.TSO_CICLOS);
                        l_Datos_Helice.Add(o_Datos_Helice);
                    }
                }

                var xEleDatosHelice = new XElement("ROW",
                            from emp in l_Datos_Helice
                            select new XElement("T_GENM_DATOS_HELICE_NO",
                                           new XElement("ID_DATOS_HELICE_NO", emp.ID_DATOS_HELICE_NO),
                                           new XElement("ID_POSICION_HELICES_PA", emp.ID_POSICION_HELICES_PA),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_HEL", emp.DESC_FABRICANTE_HEL),
                                           new XElement("DESC_MODELO_HEL", emp.DESC_MODELO_HEL),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLOS", emp.TSN_CICLOS),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("TSO_CICLOS", emp.TSO_CICLOS)
                                       ));

                //Datos Helicoptero
                List<T_GENM_DATOS_HELICOPTERO_NO> l_Datos_Helicoptero = new List<T_GENM_DATOS_HELICOPTERO_NO>();
                if (l_Helicoptero != null)
                {
                    foreach (T_GENM_DATOS_HELICOPTERO_NO objHelicoptero in l_Helicoptero)
                    {
                        T_GENM_DATOS_HELICOPTERO_NO o_Datos_Helicoptero = new T_GENM_DATOS_HELICOPTERO_NO();

                        if (DataUtil.NullString(objHelicoptero.XID_DATOS_HELICOPTERO_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Helicoptero.ID_DATOS_HELICOPTERO_NO = 0;
                        }
                        else
                        {
                            o_Datos_Helicoptero.ID_DATOS_HELICOPTERO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objHelicoptero.XID_DATOS_HELICOPTERO_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Helicoptero.ID_TIPO_HELICOPTERO_PA = DataUtil.ObjectToIntTryParse(objHelicoptero.ID_TIPO_HELICOPTERO_PA);
                        o_Datos_Helicoptero.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objHelicoptero.NUMERO_SERIE).ToUpper();
                        o_Datos_Helicoptero.DESC_FABRICANTE_HELICOP = DataUtil.ObjectToStringTryParse(objHelicoptero.DESC_FABRICANTE_HELICOP).ToUpper();
                        o_Datos_Helicoptero.DESC_MODELO_HELICOP = DataUtil.ObjectToStringTryParse(objHelicoptero.DESC_MODELO_HELICOP).ToUpper();
                        o_Datos_Helicoptero.TSN_HORA = DataUtil.ObjectToIntTryParse(objHelicoptero.TSN_HORA);
                        o_Datos_Helicoptero.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objHelicoptero.TSN_MINUTO);
                        o_Datos_Helicoptero.TSN_CICLOS = DataUtil.ObjectToIntTryParse(objHelicoptero.TSN_CICLOS);
                        o_Datos_Helicoptero.TSO_HORA = DataUtil.ObjectToIntTryParse(objHelicoptero.TSO_HORA);
                        o_Datos_Helicoptero.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objHelicoptero.TSO_MINUTO);
                        o_Datos_Helicoptero.TSO_CICLOS = DataUtil.ObjectToIntTryParse(objHelicoptero.TSO_CICLOS);
                        l_Datos_Helicoptero.Add(o_Datos_Helicoptero);
                    }
                }

                var xEleDatosHelicoptero = new XElement("ROW",
                            from emp in l_Datos_Helicoptero
                            select new XElement("T_GENM_DATOS_HELICOPTERO_NO",
                                           new XElement("ID_DATOS_HELICOPTERO_NO", emp.ID_DATOS_HELICOPTERO_NO),
                                           new XElement("ID_TIPO_HELICOPTERO_PA", emp.ID_TIPO_HELICOPTERO_PA),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_HELICOP", emp.DESC_FABRICANTE_HELICOP),
                                           new XElement("DESC_MODELO_HELICOP", emp.DESC_MODELO_HELICOP),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLOS", emp.TSN_CICLOS),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("TSO_CICLOS", emp.TSO_CICLOS)
                                       ));

                //Datos Rotor Principal
                List<T_GENM_DATOS_ROT_PRIN_NO> l_Datos_Rotor_Principal = new List<T_GENM_DATOS_ROT_PRIN_NO>();
                if (l_Rotor_Principal != null)
                {
                    foreach (T_GENM_DATOS_ROT_PRIN_NO objRotorPrincipal in l_Rotor_Principal)
                    {
                        T_GENM_DATOS_ROT_PRIN_NO o_Datos_Rotor_Principal = new T_GENM_DATOS_ROT_PRIN_NO();

                        if (DataUtil.NullString(objRotorPrincipal.XID_DATOS_ROT_PRIN_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Rotor_Principal.ID_DATOS_ROT_PRIN_NO = 0;
                        }
                        else
                        {
                            o_Datos_Rotor_Principal.ID_DATOS_ROT_PRIN_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objRotorPrincipal.XID_DATOS_ROT_PRIN_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Rotor_Principal.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objRotorPrincipal.NUMERO_SERIE).ToUpper();
                        o_Datos_Rotor_Principal.DESC_FABRICANTE_RP = DataUtil.ObjectToStringTryParse(objRotorPrincipal.DESC_FABRICANTE_RP).ToUpper();
                        o_Datos_Rotor_Principal.DESC_MODELO_RP = DataUtil.ObjectToStringTryParse(objRotorPrincipal.DESC_MODELO_RP).ToUpper();
                        o_Datos_Rotor_Principal.TSN_HORA = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSN_HORA);
                        o_Datos_Rotor_Principal.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSN_MINUTO);
                        o_Datos_Rotor_Principal.TSN_CICLOS = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSN_CICLOS);
                        o_Datos_Rotor_Principal.TSO_HORA = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSO_HORA);
                        o_Datos_Rotor_Principal.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSO_MINUTO);
                        o_Datos_Rotor_Principal.TSO_CICLOS = DataUtil.ObjectToIntTryParse(objRotorPrincipal.TSO_CICLOS);
                        l_Datos_Rotor_Principal.Add(o_Datos_Rotor_Principal);
                    }
                }

                var xEleRotorPrincipal = new XElement("ROW",
                            from emp in l_Datos_Rotor_Principal
                            select new XElement("T_GENM_DATOS_ROT_PRIN_NO",
                                           new XElement("ID_DATOS_ROT_PRIN_NO", emp.ID_DATOS_ROT_PRIN_NO),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_RP", emp.DESC_FABRICANTE_RP),
                                           new XElement("DESC_MODELO_RP", emp.DESC_MODELO_RP),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLOS", emp.TSN_CICLOS),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("TSO_CICLOS", emp.TSO_CICLOS)
                                       ));

                //Datos Rotor Cola
                List<T_GENM_DATOS_ROT_COLA_NO> l_Datos_Rotor_Cola = new List<T_GENM_DATOS_ROT_COLA_NO>();
                if (l_Rotor_Cola != null)
                {
                    foreach (T_GENM_DATOS_ROT_COLA_NO objRotorCola in l_Rotor_Cola)
                    {
                        T_GENM_DATOS_ROT_COLA_NO o_Datos_Rotor_Cola = new T_GENM_DATOS_ROT_COLA_NO();

                        if (DataUtil.NullString(objRotorCola.XID_DATOS_ROT_COLA_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Rotor_Cola.ID_DATOS_ROT_COLA_NO = 0;
                        }
                        else
                        {
                            o_Datos_Rotor_Cola.ID_DATOS_ROT_COLA_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objRotorCola.XID_DATOS_ROT_COLA_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Rotor_Cola.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objRotorCola.NUMERO_SERIE).ToUpper();
                        o_Datos_Rotor_Cola.DESC_FABRICANTE_RC = DataUtil.ObjectToStringTryParse(objRotorCola.DESC_FABRICANTE_RC).ToUpper();
                        o_Datos_Rotor_Cola.DESC_MODELO_RC = DataUtil.ObjectToStringTryParse(objRotorCola.DESC_MODELO_RC).ToUpper();
                        o_Datos_Rotor_Cola.TSN_HORA = DataUtil.ObjectToIntTryParse(objRotorCola.TSN_HORA);
                        o_Datos_Rotor_Cola.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objRotorCola.TSN_MINUTO);
                        o_Datos_Rotor_Cola.TSN_CICLOS = DataUtil.ObjectToIntTryParse(objRotorCola.TSN_CICLOS);
                        o_Datos_Rotor_Cola.TSO_HORA = DataUtil.ObjectToIntTryParse(objRotorCola.TSO_HORA);
                        o_Datos_Rotor_Cola.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objRotorCola.TSO_MINUTO);
                        o_Datos_Rotor_Cola.TSO_CICLOS = DataUtil.ObjectToIntTryParse(objRotorCola.TSO_CICLOS);
                        l_Datos_Rotor_Cola.Add(o_Datos_Rotor_Cola);
                    }
                }

                var xEleRotorCola = new XElement("ROW",
                            from emp in l_Datos_Rotor_Cola
                            select new XElement("T_GENM_DATOS_ROT_COLA_NO",
                                           new XElement("ID_DATOS_ROT_COLA_NO", emp.ID_DATOS_ROT_COLA_NO),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("DESC_FABRICANTE_RC", emp.DESC_FABRICANTE_RC),
                                           new XElement("DESC_MODELO_RC", emp.DESC_MODELO_RC),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSN_CICLOS", emp.TSN_CICLOS),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("TSO_CICLOS", emp.TSO_CICLOS)
                                       ));

                //Datos Fase Funcionamiento
                List<T_GEND_FASE_SUCESO> l_Fase_Suceso = new List<T_GEND_FASE_SUCESO>();

                if (l_Funcionamiento != null)
                {
                    foreach (T_GEND_FASE_SUCESO objFaseSuceso in l_Funcionamiento)
                    {
                        T_GEND_FASE_SUCESO o_FaseSuceso = new T_GEND_FASE_SUCESO();

                        if (DataUtil.NullString(objFaseSuceso.XID_FASE_SUCESO).Trim().Equals(string.Empty))
                        {
                            o_FaseSuceso.ID_FASE_SUCESO = 0;
                        }
                        else
                        {
                            o_FaseSuceso.ID_FASE_SUCESO = Convert.ToInt32(CShrapEncryption.DecryptString(objFaseSuceso.XID_FASE_SUCESO, VariablesWeb.AuthKey));
                        }
                        o_FaseSuceso.ID_FASE_VUELO = objFaseSuceso.ID_FASE_VUELO;
                        o_FaseSuceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(objFaseSuceso.DESCRIPCION).ToUpper();
                        l_Fase_Suceso.Add(o_FaseSuceso);
                    }
                }

                var xEleFaseSuceso = new XElement("ROW",
                            from emp in l_Fase_Suceso
                            select new XElement("T_GEND_FASE_SUCESO",
                                           new XElement("ID_FASE_SUCESO", emp.ID_FASE_SUCESO),
                                           new XElement("ID_FASE_VUELO", emp.ID_FASE_VUELO),
                                           new XElement("DESCRIPCION", emp.DESCRIPCION)
                                       ));

                //Datos Naturaleza
                List<T_GENM_NATURALEZA_NO> l_Naturaleza = new List<T_GENM_NATURALEZA_NO>();
                T_GENM_NATURALEZA_NO o_NauralezaSis = new T_GENM_NATURALEZA_NO();
                if (o_NaturalezaSistema != null)
                {
                    o_NauralezaSis.ID_NATURALEZA_NO = (o_NaturalezaSistema.XID_NATURALEZA_NO == null || DataUtil.NullString(o_NaturalezaSistema.XID_NATURALEZA_NO).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_NaturalezaSistema.XID_NATURALEZA_NO, VariablesWeb.AuthKey));
                    o_NauralezaSis.ID_CODIGO_ATA = (o_NaturalezaSistema.XID_CODIGO_ATA == null || DataUtil.NullString(o_NaturalezaSistema.XID_CODIGO_ATA).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_NaturalezaSistema.XID_CODIGO_ATA, VariablesWeb.AuthKey));
                    o_NauralezaSis.SISTEMA = DataUtil.ObjectToStringTryParse(o_NaturalezaSistema.SISTEMA).ToUpper();
                    l_Naturaleza.Add(o_NauralezaSis);
                }

                var xEleNaturaleza = new XElement("ROW",
                            from emp in l_Naturaleza
                            select new XElement("T_GENM_NATURALEZA_NO",
                                           new XElement("ID_NATURALEZA_NO", emp.ID_NATURALEZA_NO),
                                           new XElement("ID_CODIGO_ATA", emp.ID_CODIGO_ATA),
                                           new XElement("SISTEMA", emp.SISTEMA)
                                       ));
                
                //Datos Componente Falla
                List<T_GENM_COMPONENTE_FALLA_NO> l_Datos_Falla = new List<T_GENM_COMPONENTE_FALLA_NO>();
                if (l_Falla != null)
                {
                    foreach (T_GENM_COMPONENTE_FALLA_NO objFalla in l_Falla)
                    {
                        T_GENM_COMPONENTE_FALLA_NO o_Datos_Falla = new T_GENM_COMPONENTE_FALLA_NO();

                        o_Datos_Falla.ID_COMPONENTE_FALLA_NO = (objFalla.XID_COMPONENTE_FALLA_NO == null || DataUtil.NullString(objFalla.XID_COMPONENTE_FALLA_NO).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objFalla.XID_COMPONENTE_FALLA_NO, VariablesWeb.AuthKey));
                        o_Datos_Falla.ID_NATURALEZA_NO = o_NauralezaSis.ID_NATURALEZA_NO;
                        o_Datos_Falla.ID_CODIGO_ATA = 0;
                        o_Datos_Falla.ID_SUB_CODIGO_ATA = 0;
                        o_Datos_Falla.SISTEMA = "";
                        o_Datos_Falla.NOMBRE = DataUtil.ObjectToStringTryParse(objFalla.NOMBRE).ToUpper();
                        o_Datos_Falla.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objFalla.NUMERO_SERIE).ToUpper();
                        o_Datos_Falla.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(objFalla.NUMERO_PARTE).ToUpper();
                        o_Datos_Falla.TSN_HORA = DataUtil.ObjectToIntTryParse(objFalla.TSN_HORA);
                        o_Datos_Falla.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objFalla.TSN_MINUTO);
                        o_Datos_Falla.TSO_HORA = DataUtil.ObjectToIntTryParse(objFalla.TSO_HORA);
                        o_Datos_Falla.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objFalla.TSO_MINUTO);
                        o_Datos_Falla.FABRICANTE = DataUtil.ObjectToStringTryParse(objFalla.FABRICANTE).ToUpper();
                        o_Datos_Falla.MODELO = DataUtil.ObjectToStringTryParse(objFalla.MODELO).ToUpper();
                        o_Datos_Falla.ID_COMPONENTE_PARTE_IDS = (objFalla.XID_COMPONENTE_PARTE_IDS == null || DataUtil.NullString(objFalla.XID_COMPONENTE_PARTE_IDS).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objFalla.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey));
                        l_Datos_Falla.Add(o_Datos_Falla);
                    }
                }

                var xEleDatosFalla = new XElement("ROW",
                            from emp in l_Datos_Falla
                            select new XElement("T_GENM_COMPONENTE_FALLA_NO",
                                           new XElement("ID_COMPONENTE_FALLA_NO", emp.ID_COMPONENTE_FALLA_NO),
                                           new XElement("ID_NATURALEZA_NO", emp.ID_NATURALEZA_NO),
                                           new XElement("ID_CODIGO_ATA", emp.ID_CODIGO_ATA),
                                           new XElement("ID_SUB_CODIGO_ATA", emp.ID_SUB_CODIGO_ATA),
                                           new XElement("SISTEMA", emp.SISTEMA),
                                           new XElement("NOMBRE", emp.NOMBRE),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("NUMERO_PARTE", emp.NUMERO_PARTE),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("FABRICANTE", emp.FABRICANTE),
                                           new XElement("MODELO", emp.MODELO),
                                           new XElement("ID_COMPONENTE_PARTE_IDS", emp.ID_COMPONENTE_PARTE_IDS)
                                       ));

                //Datos Correctiva
                List<T_GENM_ACCION_CORRECTIVA_NO> l_Accion_Correctiva = new List<T_GENM_ACCION_CORRECTIVA_NO>();
                if (obj_Correctiva != null)
                {
                    T_GENM_ACCION_CORRECTIVA_NO o_Correctiva = new T_GENM_ACCION_CORRECTIVA_NO();

                    if (DataUtil.NullString(obj_Correctiva.XID_ACCION_CORRECTIVA_NO).Trim().Equals(string.Empty))
                    {
                        o_Correctiva.ID_ACCION_CORRECTIVA_NO = 0;
                    }
                    else
                    {
                        o_Correctiva.ID_ACCION_CORRECTIVA_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_ACCION_CORRECTIVA_NO, VariablesWeb.AuthKey));
                    }
                    o_Correctiva.ID_SUCESO_NO = (obj_Correctiva.XID_SUCESO_NO == null || DataUtil.NullString(obj_Correctiva.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_SUCESO_NO, VariablesWeb.AuthKey));
                    o_Correctiva.ID_CARGO_IDS = (obj_Correctiva.XID_CARGO_IDS == null || DataUtil.NullString(obj_Correctiva.XID_CARGO_IDS).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_CARGO_IDS, VariablesWeb.AuthKey));
                    o_Correctiva.ID_SITUACION_IDS = (obj_Correctiva.XID_SITUACION_IDS == null || DataUtil.NullString(obj_Correctiva.XID_SITUACION_IDS).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                    o_Correctiva.CERTIFICADO = DataUtil.ObjectToStringTryParse(obj_Correctiva.CERTIFICADO).ToUpper();
                    o_Correctiva.NOMBRE = DataUtil.ObjectToStringTryParse(obj_Correctiva.NOMBRE).ToUpper();
                    o_Correctiva.DOCUMENTO_REFERENCIA = DataUtil.ObjectToStringTryParse(obj_Correctiva.DOCUMENTO_REFERENCIA).ToUpper();
                    o_Correctiva.OBS_CORRECTIVA = DataUtil.ObjectToStringTryParse(obj_Correctiva.OBS_CORRECTIVA);
                    o_Correctiva.ID_PERSONA_JURIDICA = (obj_Correctiva.XID_PERSONA_JURIDICA == null || DataUtil.NullString(obj_Correctiva.XID_PERSONA_JURIDICA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString(), VariablesWeb.AuthKey));
                    o_Correctiva.NRO_LICENCIA = o_Correctiva.ID_CARGO_IDS == (int)EnumCargoIDS.Id_Fabricante ? DataUtil.ObjectToStringTryParse(obj_Correctiva.NUM_LICENCIA_CORREC).ToUpper() 
                        : (o_Correctiva.ID_CARGO_IDS == (int)EnumCargoIDS.Id_OMA ? DataUtil.ObjectToStringTryParse(obj_Correctiva.NUM_LICENCIA_CORREC).ToUpper() : DataUtil.ObjectToStringTryParse(obj_Correctiva.NRO_LICENCIA).ToUpper());
                    o_Correctiva.ID_TIPO_LICENCIA = (obj_Correctiva.XID_TIPO_LICENCIA == null || DataUtil.NullString(obj_Correctiva.XID_TIPO_LICENCIA).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj_Correctiva.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                    o_Correctiva.ID_PERSONAL_AERONAUTICO = (obj_Correctiva.XID_PERSONAL_AERONAUTICO == null || DataUtil.NullString(obj_Correctiva.XID_PERSONAL_AERONAUTICO).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj_Correctiva.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                    l_Accion_Correctiva.Add(o_Correctiva);
                }

                var xEleCorrectiva = new XElement("ROW",
                            from emp in l_Accion_Correctiva
                            select new XElement("T_GENM_ACCION_CORRECTIVA_NO",
                                           new XElement("ID_ACCION_CORRECTIVA_NO", emp.ID_ACCION_CORRECTIVA_NO),
                                           new XElement("ID_CARGO_IDS", emp.ID_CARGO_IDS),
                                           new XElement("ID_SITUACION_IDS", emp.ID_SITUACION_IDS),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("CERTIFICADO", emp.CERTIFICADO),
                                           new XElement("NOMBRE", emp.NOMBRE),
                                           new XElement("DOCUMENTO_REFERENCIA", emp.DOCUMENTO_REFERENCIA),
                                           new XElement("OBS_CORRECTIVA", emp.OBS_CORRECTIVA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO)
                                       ));

                int Situacion = (obj_Correctiva.XID_SITUACION_IDS == null || DataUtil.NullString(obj_Correctiva.XID_SITUACION_IDS).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Correctiva.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                //Datos Componente Falla
                List<T_GEND_COMPO_CORRECTIVA_NO> l_Compo_Correctiva = new List<T_GEND_COMPO_CORRECTIVA_NO>();
                if ((l_Correctiva != null) && (Situacion == (int)EnumSituacionIDS.Id_Si))
                {
                    foreach (T_GEND_COMPO_CORRECTIVA_NO objComponente in l_Correctiva)
                    {
                        T_GEND_COMPO_CORRECTIVA_NO o_Datos_Componente = new T_GEND_COMPO_CORRECTIVA_NO();

                        if (DataUtil.NullString(objComponente.XID_COMPO_CORRECTIVA_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Componente.ID_COMPO_CORRECTIVA_NO = 0;
                        }
                        else
                        {
                            o_Datos_Componente.ID_COMPO_CORRECTIVA_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objComponente.XID_COMPO_CORRECTIVA_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Componente.ID_SUCESO_NO = (objComponente.XID_SUCESO_NO == null || DataUtil.NullString(objComponente.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objComponente.XID_SUCESO_NO, VariablesWeb.AuthKey));
                        o_Datos_Componente.NOMBRE = DataUtil.ObjectToStringTryParse(objComponente.NOMBRE).ToUpper();
                        o_Datos_Componente.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(objComponente.NUMERO_SERIE).ToUpper();
                        o_Datos_Componente.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(objComponente.NUMERO_PARTE).ToUpper();
                        o_Datos_Componente.TSN_HORA = DataUtil.ObjectToIntTryParse(objComponente.TSN_HORA);
                        o_Datos_Componente.TSN_MINUTO = DataUtil.ObjectToIntTryParse(objComponente.TSN_MINUTO);
                        o_Datos_Componente.TSO_HORA = DataUtil.ObjectToIntTryParse(objComponente.TSO_HORA);
                        o_Datos_Componente.TSO_MINUTO = DataUtil.ObjectToIntTryParse(objComponente.TSO_MINUTO);
                        o_Datos_Componente.FABRICANTE = DataUtil.ObjectToStringTryParse(objComponente.FABRICANTE).ToUpper();
                        o_Datos_Componente.MODELO = DataUtil.ObjectToStringTryParse(objComponente.MODELO).ToUpper();
                        o_Datos_Componente.ID_COMPONENTE_PARTE_IDS = (objComponente.XID_COMPONENTE_PARTE_IDS == null || DataUtil.NullString(objComponente.XID_COMPONENTE_PARTE_IDS).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objComponente.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey));
                        l_Compo_Correctiva.Add(o_Datos_Componente);
                    }
                }

                var xEleComponente = new XElement("ROW",
                            from emp in l_Compo_Correctiva
                            select new XElement("T_GEND_COMPO_CORRECTIVA_NO",
                                           new XElement("ID_COMPO_CORRECTIVA_NO", emp.ID_COMPO_CORRECTIVA_NO),
                                           new XElement("NOMBRE", emp.NOMBRE),
                                           new XElement("NUMERO_SERIE", emp.NUMERO_SERIE),
                                           new XElement("NUMERO_PARTE", emp.NUMERO_PARTE),
                                           new XElement("TSN_HORA", emp.TSN_HORA),
                                           new XElement("TSN_MINUTO", emp.TSN_MINUTO),
                                           new XElement("TSO_HORA", emp.TSO_HORA),
                                           new XElement("TSO_MINUTO", emp.TSO_MINUTO),
                                           new XElement("FABRICANTE", emp.FABRICANTE),
                                           new XElement("MODELO", emp.MODELO),
                                           new XElement("ID_COMPONENTE_PARTE_IDS", emp.ID_COMPONENTE_PARTE_IDS)
                                       ));

                //Datos Condicion
                List<T_GEND_CONDICION_AERONAVE_NO> l_Datos_Condicion = new List<T_GEND_CONDICION_AERONAVE_NO>();
                if (l_Condicion != null)
                {
                    foreach (T_GEND_CONDICION_AERONAVE_NO objCondicion in l_Condicion)
                    {
                        T_GEND_CONDICION_AERONAVE_NO o_Datos_Condicion = new T_GEND_CONDICION_AERONAVE_NO();

                        if (DataUtil.NullString(objCondicion.XID_CONDICION_AERONAVE_NO).Trim().Equals(string.Empty))
                        {
                            o_Datos_Condicion.ID_CONDICION_AERONAVE_NO = 0;
                        }
                        else
                        {
                            o_Datos_Condicion.ID_CONDICION_AERONAVE_NO = Convert.ToInt32(CShrapEncryption.DecryptString(objCondicion.XID_CONDICION_AERONAVE_NO, VariablesWeb.AuthKey));
                        }
                        o_Datos_Condicion.ID_SUCESO_NO = (objCondicion.XID_SUCESO_NO == null || DataUtil.NullString(objCondicion.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objCondicion.XID_SUCESO_NO, VariablesWeb.AuthKey));
                        o_Datos_Condicion.ID_CONDICION_IDS = (objCondicion.XID_CONDICION_IDS == null || DataUtil.NullString(objCondicion.XID_CONDICION_IDS).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objCondicion.XID_CONDICION_IDS, VariablesWeb.AuthKey));
                        o_Datos_Condicion.ID_SITUACION_IDS = (objCondicion.XID_SITUACION_IDS == null || DataUtil.NullString(objCondicion.XID_SITUACION_IDS).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objCondicion.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                        l_Datos_Condicion.Add(o_Datos_Condicion);
                    }
                }

                var xEleCondicion = new XElement("ROW",
                            from emp in l_Datos_Condicion
                            select new XElement("T_GEND_CONDICION_AERONAVE_NO",
                                           new XElement("ID_CONDICION_AERONAVE_NO", emp.ID_CONDICION_AERONAVE_NO),
                                           new XElement("ID_CONDICION_IDS", emp.ID_CONDICION_IDS),
                                           new XElement("ID_SITUACION_IDS", emp.ID_SITUACION_IDS)
                                       ));

                //Datos Preventiva
                List<T_GENM_ACCION_PREVENTIVA_NO> l_Accion_Preventiva = new List<T_GENM_ACCION_PREVENTIVA_NO>();
                if (obj_Preventiva != null)
                {
                    T_GENM_ACCION_PREVENTIVA_NO o_Preventiva = new T_GENM_ACCION_PREVENTIVA_NO();

                    if (DataUtil.NullString(obj_Preventiva.XID_ACCION_PREVENTIVA_NO).Trim().Equals(string.Empty))
                    {
                        o_Preventiva.ID_ACCION_PREVENTIVA_NO = 0;
                    }
                    else
                    {
                        o_Preventiva.ID_ACCION_PREVENTIVA_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Preventiva.XID_ACCION_PREVENTIVA_NO, VariablesWeb.AuthKey));
                    }
                    o_Preventiva.ID_SUCESO_NO = (obj_Preventiva.XID_SUCESO_NO == null || DataUtil.NullString(obj_Preventiva.XID_SUCESO_NO).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Preventiva.XID_SUCESO_NO, VariablesWeb.AuthKey));
                    o_Preventiva.ID_CARGO_IDS = (obj_Preventiva.XID_CARGO_IDS == null || DataUtil.NullString(obj_Preventiva.XID_CARGO_IDS).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Preventiva.XID_CARGO_IDS, VariablesWeb.AuthKey));
                    o_Preventiva.CERTIFICADO = DataUtil.ObjectToStringTryParse(obj_Preventiva.CERTIFICADO).ToUpper();
                    o_Preventiva.NOMBRE = DataUtil.ObjectToStringTryParse(obj_Preventiva.NOMBRE).ToUpper();
                    o_Preventiva.OBS_PREVENTIVA = DataUtil.ObjectToStringTryParse(obj_Preventiva.OBS_PREVENTIVA);
                    o_Preventiva.ID_PERSONA_JURIDICA = (obj_Preventiva.XID_PERSONA_JURIDICA == null || DataUtil.NullString(obj_Preventiva.XID_PERSONA_JURIDICA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Preventiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString(), VariablesWeb.AuthKey));
                    o_Preventiva.NRO_LICENCIA = o_Preventiva.ID_CARGO_IDS == (int)EnumCargoIDS.Id_Fabricante ? DataUtil.ObjectToStringTryParse(obj_Correctiva.NUM_LICENCIA_CORREC).ToUpper()
                        : (o_Preventiva.ID_CARGO_IDS == (int)EnumCargoIDS.Id_OMA ? DataUtil.ObjectToStringTryParse(obj_Preventiva.NUM_LICENCIA_PREVEN).ToUpper() : DataUtil.ObjectToStringTryParse(obj_Preventiva.NRO_LICENCIA).ToUpper());
                    o_Preventiva.ID_TIPO_LICENCIA = (obj_Preventiva.XID_TIPO_LICENCIA == null || DataUtil.NullString(obj_Preventiva.XID_TIPO_LICENCIA).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj_Preventiva.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                    o_Preventiva.ID_PERSONAL_AERONAUTICO = (obj_Preventiva.XID_PERSONAL_AERONAUTICO == null || DataUtil.NullString(obj_Preventiva.XID_PERSONAL_AERONAUTICO).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj_Preventiva.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                    l_Accion_Preventiva.Add(o_Preventiva);
                }

                var xElePreventiva = new XElement("ROW",
                            from emp in l_Accion_Preventiva
                            select new XElement("T_GENM_ACCION_PREVENTIVA_NO",
                                           new XElement("ID_ACCION_PREVENTIVA_NO", emp.ID_ACCION_PREVENTIVA_NO),
                                           new XElement("ID_CARGO_IDS", emp.ID_CARGO_IDS),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("CERTIFICADO", emp.CERTIFICADO),
                                           new XElement("NOMBRE", emp.NOMBRE),
                                           new XElement("OBS_PREVENTIVA", emp.OBS_PREVENTIVA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO)
                                       ));

                if (DataUtil.NullString(obj_Suceso.XID_SUCESO_NO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_SUCESO_NO_LN().prd_insertar_ids_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosMotor, xEleDatosHelice, xEleDatosHelicoptero, xEleDatosFalla, xEleCorrectiva, xEleComponente, xEleCondicion, xElePreventiva, xEleRotorPrincipal, xEleRotorCola, xEleFaseSuceso, xEleNaturaleza);
                }
                else
                {
                    o_SUCESO_NO.ID_SUCESO_NO = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Suceso.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_SUCESO_NO_LN().prd_update_ids_no(o_SUCESO_NO, xEleDatosBasico, xEleDatosMotor, xEleDatosHelice, xEleDatosHelicoptero, xEleDatosFalla, xEleCorrectiva, xEleComponente, xEleCondicion, xElePreventiva, xEleRotorPrincipal, xEleRotorCola, xEleFaseSuceso, xEleNaturaleza);
                    result["Id_Suceso"] = o_SUCESO_NO.ID_SUCESO_NO;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, o_SUCESO_NO.ID_TIPO_SUCESO_NO, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_SSP o_T_Gend_Archivo = new T_GEND_ARCHIVO_SSP();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(result["Id_Suceso"]);


                                resultArchivo = new T_GEND_ARCHIVO_SSP_LN().prd_inserta_archivo(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaMotor(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_DATOS_MOTOR_NO o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_MOTOR_NO = objIndex;
                o_T_GENM_DATOS_MOTOR_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_DATOS_MOTOR_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_DATOS_MOTOR_NO_LN().prd_delete_motor_no(o_T_GENM_DATOS_MOTOR_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaHelice(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_DATOS_HELICE_NO o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
                o_T_GENM_DATOS_HELICE_NO.XID_DATOS_HELICE_NO = objIndex;
                o_T_GENM_DATOS_HELICE_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_DATOS_HELICE_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_DATOS_HELICE_NO_LN().prd_delete_helice_no(o_T_GENM_DATOS_HELICE_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaHelicoptero(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_DATOS_HELICOPTERO_NO o_T_GENM_DATOS_HELICOPTERO_NO = new T_GENM_DATOS_HELICOPTERO_NO();
                o_T_GENM_DATOS_HELICOPTERO_NO.XID_DATOS_HELICOPTERO_NO = objIndex;
                o_T_GENM_DATOS_HELICOPTERO_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_DATOS_HELICOPTERO_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_DATOS_HELICOPTERO_NO_LN().prd_delete_helicoptero_no(o_T_GENM_DATOS_HELICOPTERO_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaRP(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_DATOS_ROT_PRIN_NO o_T_GENM_DATOS_ROT_PRIN_NO = new T_GENM_DATOS_ROT_PRIN_NO();
                o_T_GENM_DATOS_ROT_PRIN_NO.XID_DATOS_ROT_PRIN_NO= objIndex;
                o_T_GENM_DATOS_ROT_PRIN_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_DATOS_ROT_PRIN_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_DATOS_ROT_PRIN_NO_LN().prd_delete_rp_no(o_T_GENM_DATOS_ROT_PRIN_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaRC(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_DATOS_ROT_COLA_NO o_T_GENM_DATOS_ROT_COLA_NO = new T_GENM_DATOS_ROT_COLA_NO();
                o_T_GENM_DATOS_ROT_COLA_NO.XID_DATOS_ROT_COLA_NO = objIndex;
                o_T_GENM_DATOS_ROT_COLA_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_DATOS_ROT_COLA_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_DATOS_ROT_COLA_NO_LN().prd_delete_rc_no(o_T_GENM_DATOS_ROT_COLA_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaCompFalla(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_COMPONENTE_FALLA_NO o_T_GENM_COMPONENTE_FALLA_NO = new T_GENM_COMPONENTE_FALLA_NO();
                o_T_GENM_COMPONENTE_FALLA_NO.XID_COMPONENTE_FALLA_NO = objIndex;
                o_T_GENM_COMPONENTE_FALLA_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_COMPONENTE_FALLA_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_COMPONENTE_FALLA_NO_LN().prd_delete_falla_no(o_T_GENM_COMPONENTE_FALLA_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaCompCorrec(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GEND_COMPO_CORRECTIVA_NO o_T_GEND_COMPO_CORRECTIVA_NO = new T_GEND_COMPO_CORRECTIVA_NO();
                o_T_GEND_COMPO_CORRECTIVA_NO.XID_COMPO_CORRECTIVA_NO = objIndex;
                o_T_GEND_COMPO_CORRECTIVA_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GEND_COMPO_CORRECTIVA_NO.FEC_ACT = Variables.FechaHoy;

                result = new T_GEND_COMPO_CORRECTIVA_NO_LN().prd_delete_correctiva_no(o_T_GEND_COMPO_CORRECTIVA_NO);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoTipoModelo(string Index)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_MODELO_PA> l_Tipo_Modelo = new List<T_MAE_TIPO_MODELO_PA>();

            try
            {
                l_Tipo_Modelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer(Index);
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
                l_Tipo_Modelo = l_Tipo_Modelo
            }, JsonRequestBehavior.AllowGet);

        }
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, int Id_Tipo_Suceso, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSSP"];

                string suceso = Id_Tipo_Suceso == (int)EnumNotificacionObligatoria.NO_TIPO_I ? "OPS" :
                    (Id_Tipo_Suceso == (int)EnumNotificacionObligatoria.NO_TIPO_II ? "IDS" :
                    (Id_Tipo_Suceso == (int)EnumNotificacionObligatoria.NO_TIPO_III ? "NAV" :
                    (Id_Tipo_Suceso == (int)EnumNotificacionObligatoria.NO_TIPO_IV ? "AGA" :
                    (Id_Tipo_Suceso == (int)EnumNotificacionObligatoria.NO_TIPO_V ? "IBIS" : "ERROR"))));
                
                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + suceso;



                string namefiles = Archivo.FileName.Split('^')[0];
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileName = Path.GetFileName(namefiles);
                //string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
            }
            return false;
        }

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
        public ActionResult DownloadArchivo(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaSSP"];

            T_GEND_ARCHIVO_SSP o_Gend_Archivo = new T_GEND_ARCHIVO_SSP_LN().prd_det_files_ssp(Index);

            string suceso = o_Gend_Archivo.ID_TIPO_SUCESO == (int)EnumNotificacionObligatoria.NO_TIPO_I ? "OPS" :
                    (o_Gend_Archivo.ID_TIPO_SUCESO == (int)EnumNotificacionObligatoria.NO_TIPO_II ? "IDS" :
                    (o_Gend_Archivo.ID_TIPO_SUCESO == (int)EnumNotificacionObligatoria.NO_TIPO_III ? "NAV" :
                    (o_Gend_Archivo.ID_TIPO_SUCESO == (int)EnumNotificacionObligatoria.NO_TIPO_IV ? "AGA" :
                    (o_Gend_Archivo.ID_TIPO_SUCESO == (int)EnumNotificacionObligatoria.NO_TIPO_V ? "IBIS" : "ERROR"))));
                

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + suceso
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonal(string In_Criterio)
        {
            string message = "";

            //In_Criterio = "%" + In_Criterio + "%";
            List<T_GENM_REPORTE_LICENCIA> l_Autocomplete = new List<T_GENM_REPORTE_LICENCIA>();

            try
            {
                l_Autocomplete = new T_GENM_LICENCIA_LN().prd_lista_personal(In_Criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonalNav(string In_Criterio)
        {
            string message = "";

            //In_Criterio = "%" + In_Criterio + "%";
            List<T_GENM_REPORTE_LICENCIA> l_Autocomplete = new List<T_GENM_REPORTE_LICENCIA>();

            try
            {
                l_Autocomplete = new T_GENM_LICENCIA_LN().prd_lista_personal_nav(In_Criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        private int ExtraerHora(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {

                        int HOUR = Convert.ToInt32(test.Trim().Split(':')[0]);

                        if (HOUR > 25) throw new FormatoHoraNOException(HORA_SUCESO);

                        return HOUR;
                    }

                    //DateTime FECHA;

                    //if (DateTime.TryParse(HORA, out FECHA))
                    //{
                    //    var dias = (FECHA.Year == 1899) ? 0 : FECHA.Day;

                    //    return (24 * dias) + FECHA.Hour;
                    //}

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }


            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA);
            }
        }
        private int ExtraerMin(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {
                        int MIN = Convert.ToInt32(test.Trim().Split(':')[1]);

                        if (MIN > 59) throw new FormatoHoraNOException(HORA_SUCESO);

                        return MIN;
                    }

                    //DateTime FECHA;

                    //if (DateTime.TryParse(HORA, out FECHA))
                    //{
                    //    return FECHA.Minute;
                    //}

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }

            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA_SUCESO);
            }
        }

        public class FormatoHoraNOException : Exception
        {
            public FormatoHoraNOException(string HORA)
                : base("Formato de Hora debe ser de 24 horas. Por favor corrija la hora ingresada: " + HORA)
            {

            }
        }

        #region CONSLTA RENIEC
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                var consultaDNI = new objConsultaDNI()
                {
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response.ListaConsulta.coResultado == "0000")
                {
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else if (response.ListaConsulta.coResultado == "1002")
                {
                    error = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";
                    flg_conexion = false;
                }
                else
                {
                    error = "DNI consultado no válido";
                }
            }
            catch
            {
                error = "El servicio con la reniec no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }
        #endregion

    }
}

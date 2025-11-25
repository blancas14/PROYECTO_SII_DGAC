using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GENM_PV_SOLICITUD_PERMISO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        public Dictionary<string, object> Prd_Insertar_PV_WCF(T_GENM_PV_SOLICITUD_PERMISO_VUELO o_GENM_SOLICITUD_PERMISO_VUELO, T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM, XElement xEleInformacionVuelo, XElement xEleAeronave, XElement xEleTripulacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_INSERT_SOLICITUD_PERMISO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Expediente_Tupa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.numeroExpediente).ToUpper();
                    cmd.Parameters.Add("In_Codigo_Formulario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.codigoFormulario).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Solicitud", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_SOLICITUD_PERMISO_VUELO.fechaEnviado).Date;
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoInicio).Date;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.fechaPermisoFin).Date;
                    cmd.Parameters.Add("In_Cant_Dias_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.cantidadDiasOperacion);
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAmbito);
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idTipoAutorizacion);
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvPermisoAmbito);
                    cmd.Parameters.Add("In_Id_Pv_Mot_Vue_X_Per_Amb", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito);
                    cmd.Parameters.Add("In_Nro_Pasajeros", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.numeroPasajero).ToUpper();
                    cmd.Parameters.Add("In_Adelanto_Demora", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitud.adelantoDemora).ToUpper();
                    cmd.Parameters.Add("In_Flg_Flota_Autorizada", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion3.flotaAutorizada);
                    cmd.Parameters.Add("In_Flg_Tripulacion_Calificada", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion4.tripulacionAutorizada);
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion5.comentarios).ToUpper();
                    cmd.Parameters.Add("In_Flg_Actualizacion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.esActualizacion);
                    cmd.Parameters.Add("In_Nro_Permiso_Vuelo_Asociado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.tipoSolicitud.permisoVuelo).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(UsuarioSistemaSIIDGAC.SIIDGAC); 
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_SOLICITUD_PERMISO_VUELO.fechaEnviado).Date;
                    cmd.Parameters.Add("In_Dat_Ope_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.nombreORazonSocial).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.idPais);
                    cmd.Parameters.Add("In_Dat_Ope_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.domicilioLegal).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.telefono).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.email).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosOperador.usuarioSiidgac).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.nombreORazonSocial).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Fbo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.fbo).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.cargo).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.telefono).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.datosSolicitante.email).ToUpper();
                    cmd.Parameters.Add("In_Fac_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.nombreORazonSocial).ToUpper();
                    cmd.Parameters.Add("In_Fac_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.domicilioLegal).ToUpper();
                    cmd.Parameters.Add("In_Fac_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.telefono).ToUpper();
                    cmd.Parameters.Add("In_Fac_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_SOLICITUD_PERMISO_VUELO.metaData.seccion1.facturarA.email).ToUpper();
                    cmd.Parameters.Add("In_Nombre_Referencial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE);
                    cmd.Parameters.Add("In_Pdf_Contingencia", OracleDbType.Blob, ParameterDirection.Input).Value = o_GEND_PV_FILE_SOLICITUD_PERM.PDF_CONTINGENCIA;
                    cmd.Parameters.Add("In_Xml_Info_Vuelo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInformacionVuelo.ToString();
                    cmd.Parameters.Add("In_Xml_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAeronave.ToString();
                    cmd.Parameters.Add("In_Xml_Tripulacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulacion.ToString();          

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("idSolicitud", cmd.Parameters[2].Value.ToString().Trim());

                    return result;
                }
            }
        }       

        public T_GENM_PV_SOLICITUD_PERMISO_VUELO Prd_Obtener_PV_WCF(string permisoVuelo, string usuarioSIIDGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_SOLICITUD_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Permiso_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = permisoVuelo.ToUpper();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = usuarioSIIDGAC.ToUpper();
                    cmd.Parameters.Add("Out_Cur_PvSolicitudPermiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosOperador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosSolicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosFacturacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvInformacionVuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvTripulante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PV_SOLICITUD_PERMISO_VUELO o_GENM_SOLICITUD_PERMISO_VUELO_INT = new T_GENM_PV_SOLICITUD_PERMISO_VUELO();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData = new MetaData();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1 = new Seccion1();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud = new TipoSolicitud();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante = new DatosSolicitante();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador = new DatosOperador();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.facturarA = new FacturarA();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud = new DatosSolicitud();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion2 = new Seccion2();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion3 = new Seccion3();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion4 = new Seccion4();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion5 = new Seccion5();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion6 = new Seccion6();
                    List<InformacionVuelo> l_INFORMACION_VUELO = new List<InformacionVuelo>();
                    List<Aeronave> l_AERONAVE = new List<Aeronave>();
                    List<Tripulacion> l_TRIPULACION = new List<Tripulacion>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_SOLICITUD_PERMISO_VUELO_INT.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();

                    if (o_GENM_SOLICITUD_PERMISO_VUELO_INT.OUT_FLG_RESULT == "1")
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.codigoFormulario = dr["CODIGO_FORMULARIO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.idTipoAmbito = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.idTipoAutorizacion = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.idPvPermisoAmbito = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.motivoVuelo = dr["MOTIVO_VUELO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.idPvMotivoVueloPorPermisoAmbito = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.fechaPermisoInicio = DataUtil.DateToStrDMY(dr["FECHA_PERMISO_INICIO"].ToString());
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.fechaPermisoFin = DataUtil.DateToStrDMY(dr["FECHA_PERMISO_FIN"].ToString());
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.cantidadDiasOperacion = DataUtil.ObjectToIntTryParse(dr["CANT_DIAS_OPERACION"]);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.numeroPasajero = dr["NRO_PASAJEROS"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitud.adelantoDemora = dr["ADELANTO_DEMORA"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion3.flotaAutorizada = DataUtil.ObjectStringToBoolean(dr["FLG_FLOTA_AUTORIZADA"].ToString());
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion4.tripulacionAutorizada = DataUtil.ObjectStringToBoolean(dr["FLG_TRIPULACION_CALIFICADA"].ToString());
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion5.comentarios = dr["COMENTARIOS"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.esActualizacion = DataUtil.ObjectStringToBoolean(dr["FLG_ACTUALIZACION"].ToString());
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.permisoVuelo = dr["NRO_PERMISO_VUELO_ASOCIADO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.opcionSeleccionada = o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.esActualizacion == true ? o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.opcionSeleccionada = "2" : o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.tipoSolicitud.opcionSeleccionada = "1";
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion6.declaracion1 = true;
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion6.declaracion2 = true;
                        }

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.nombreORazonSocial = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.pais = dr["PAIS"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.idPais = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.domicilioLegal = dr["DOMICILIO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.telefono = dr["TELEFONO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.email = dr["EMAIL"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosOperador.usuarioSiidgac = dr["USUARIO_SIIDGAC"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.nombreORazonSocial = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.fbo = dr["FBO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.cargo = dr["CARGO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.telefono = dr["TELEFONO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.email = dr["EMAIL"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.datosSolicitante.notificar = true;
                        }

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.facturarA.nombreORazonSocial = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.facturarA.domicilioLegal = dr["DOMICILIO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.facturarA.telefono = dr["TELEFONO"].ToString();
                            o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion1.facturarA.email = dr["EMAIL"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            InformacionVuelo o_INFORMACION_VUELO = new InformacionVuelo();
                            o_INFORMACION_VUELO.origen = dr["ORIGEN"].ToString();
                            o_INFORMACION_VUELO.destino = dr["DESTINO"].ToString();
                            o_INFORMACION_VUELO.rutaPlanificada = dr["RUTA_PLANIFICADA"].ToString();
                            o_INFORMACION_VUELO.fechaEntrada = DataUtil.DateToStrDMY(dr["FECHA_ENTRADA"].ToString());
                            o_INFORMACION_VUELO.fechaSalida = DataUtil.DateToStrDMY(dr["FECHA_SALIDA"].ToString());
                            l_INFORMACION_VUELO.Add(o_INFORMACION_VUELO);
                        }

                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            Aeronave o_AERONAVE = new Aeronave();
                            o_AERONAVE.idPvPrevalidarAeronave = dr["ID_PV_PREVALIDAR_AERONAVE"].ToString();
                            o_AERONAVE.idModeloTipoAeronavePa = dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString();
                            o_AERONAVE.tipoAeronave = dr["TIPO_AERONAVE"].ToString();
                            o_AERONAVE.matricula = dr["MATRICULA"].ToString();
                            o_AERONAVE.pesoBasicoVacio = dr["PESO_BASICO_VACIO"].ToString();
                            o_AERONAVE.callSign = dr["CALLSIGN"].ToString();
                            o_AERONAVE.numeroVuelo = dr["NUMERO_VUELO"].ToString();
                            o_AERONAVE.fechaVencimiento = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                            l_AERONAVE.Add(o_AERONAVE);
                        }

                        if (ds.Tables[6].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[6].Rows)
                            {
                                Tripulacion o_Tripulacion = new Tripulacion();
                                o_Tripulacion.idPvPrevalidarTripu = dr["ID_PV_PREVALIDAR_TRIPU"].ToString();
                                o_Tripulacion.idPaisEmision = dr["ID_PAIS_EMISION"].ToString();
                                o_Tripulacion.paisEmision = dr["PAIS_EMISION"].ToString();
                                o_Tripulacion.idTipoLicencia = dr["ID_TIPO_LICENCIA"].ToString();
                                o_Tripulacion.tipoLicenciaEsp = dr["TIPO_LICENCIA_ESP"].ToString();
                                o_Tripulacion.tipoLicenciaEng = dr["TIPO_LICENCIA_ENG"].ToString();
                                o_Tripulacion.numeroLicencia = dr["NUMERO_LICENCIA"].ToString();
                                o_Tripulacion.nombre = dr["NOMBRE"].ToString();
                                o_Tripulacion.apellidoPaterno = dr["APELLIDO_PATERNO"].ToString();
                                o_Tripulacion.apellidoMaterno = dr["APELLIDO_MATERNO"].ToString();
                                o_Tripulacion.fechaVencimiento = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                                l_TRIPULACION.Add(o_Tripulacion);
                            }
                        }

                        cn.Close();

                        o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion2.listaInfoVuelo = l_INFORMACION_VUELO;
                        o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion3.listaAeronave = l_AERONAVE;
                        o_GENM_SOLICITUD_PERMISO_VUELO_INT.metaData.seccion4.listaTripulacion = l_TRIPULACION;        
                        return o_GENM_SOLICITUD_PERMISO_VUELO_INT;
                    }
                    else
                    {
                        return o_GENM_SOLICITUD_PERMISO_VUELO_INT;
                    }                  
                }
            }
        }

        public T_GENM_PV_SOLICITUD_PERMISO Prd_Obtener_PV_Admin(string permisoVuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_GET_SOLICITUD_PERMISO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Correlativo", OracleDbType.Varchar2, ParameterDirection.Input).Value = permisoVuelo.ToUpper();
                    cmd.Parameters.Add("Out_Cur_PvSolicitudPermiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosOperador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosSolicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosFacturacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvInformacionVuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvTripulante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_PV_SOLICITUD_PERMISO.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_SOLICITUD_PERMISO.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();

                    if (o_GENM_PV_SOLICITUD_PERMISO.OUT_FLG_RESULT == "1")
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.CODIGO_FORMULARIO = dr["CODIGO_FORMULARIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.CONT_SOLICITUD_PERMISO = DataUtil.ObjectToInt32(DataUtil.ObjectToIntTryParse(dr["CONT_SOLICITUD_PERMISO"]));
                            o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_SOLICITUD = DataUtil.ObjectToDateTime(dr["FECHA_SOLICITUD"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_INICIO"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_FIN"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.CANT_DIAS_OPERACION = DataUtil.ObjectToInt32(DataUtil.ObjectToIntTryParse(dr["CANT_DIAS_OPERACION"]));
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ACTIVO = DataUtil.ObjectStringToBoolean(dr["FLG_ACTIVO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.SITUACION_PERMISO = dr["SITUACION_PERMISO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO = dr["TIPO_AMBITO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.PERMISO_AMBITO = dr["TIPO_AMBITO"].ToString() + " - " + dr["TIPO_AUTORIZACION"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_MOT_VUE_X_PER_AMB = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.MOT_VUE_X_PER_AMB = dr["TIPO_VUELO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.NRO_PASAJEROS = dr["NRO_PASAJEROS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.ADELANTO_DEMORA = dr["ADELANTO_DEMORA"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_FLOTA_AUTORIZADA = DataUtil.ObjectStringToBoolean(dr["FLG_FLOTA_AUTORIZADA"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_TRIPULACION_CALIFICADA = DataUtil.ObjectStringToBoolean(dr["FLG_TRIPULACION_CALIFICADA"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.COMENTARIOS = dr["COMENTARIOS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ACTUALIZACION = DataUtil.ObjectStringToBoolean(dr["FLG_ACTUALIZACION"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_MAS_RECIENTE = DataUtil.ObjectStringToBoolean(dr["FLG_MAS_RECIENTE"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.NRO_PERMISO_VUELO_ASOCIADO = dr["NRO_PERMISO_VUELO_ASOCIADO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVABLE = DataUtil.ObjectStringToBoolean(dr["FLG_DERIVABLE"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVADO = DataUtil.ObjectStringToBoolean(dr["FLG_DERIVADO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_REVISADO = DataUtil.ObjectStringToBoolean(dr["FLG_REVISADO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.OBSERVACIONES_DGAC = dr["OBSERVACIONES_DGAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_DGAC = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_DGAC"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_DGAC = dr["USUARIO_ARCHIVADO_DGAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_DGAC = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_DGAC"]);
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_CORPAC = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_CORPAC"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_CORPAC = dr["USUARIO_ARCHIVADO_CORPAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_CORPAC = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_CORPAC"]);
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_OPERADOR = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_OPERADOR"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_OPERADOR = dr["USUARIO_ARCHIVADO_OPERADOR"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_OPERADOR = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_OPERADOR"]);
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PASO_PERM_INTERNACI_PV = CShrapEncryption.EncryptString(dr["ID_PV_PASO_SOLICITUD_PERM"].ToString(), VariablesWeb.AuthKey);
                        }

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.PAIS = dr["PAIS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.DOMICILIO = dr["DOMICILIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.EMAIL = dr["EMAIL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PV_USUARIO_PREVALID = CShrapEncryption.EncryptString(dr["ID_PV_USUARIO_PREVALID"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.USUARIO_SIIDGAC = dr["USUARIO_SIIDGAC"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO = dr["FBO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.CARGO = dr["CARGO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL = dr["EMAIL"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.DOMICILIO = dr["DOMICILIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.EMAIL = dr["EMAIL"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            T_GEND_PV_INFORMACION_VUELO o_GEND_PV_INFORMACION_VUELO = new T_GEND_PV_INFORMACION_VUELO();
                            o_GEND_PV_INFORMACION_VUELO.ORIGEN = dr["ORIGEN"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.DESTINO = dr["DESTINO"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.RUTA_PLANIFICADA = dr["RUTA_PLANIFICADA"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.FECHA_ENTRADA = DataUtil.ObjectToDateTime(dr["FECHA_ENTRADA"]).ToShortDateString();
                            o_GEND_PV_INFORMACION_VUELO.FECHA_SALIDA = DataUtil.ObjectToDateTime(dr["FECHA_SALIDA"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO.Add(o_GEND_PV_INFORMACION_VUELO);
                        }

                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            T_GEND_PV_AERONAVE o_GEND_PV_AERONAVE = new T_GEND_PV_AERONAVE();
                            o_GEND_PV_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.FABRICANTE = dr["FABRICANTE"].ToString();
                            o_GEND_PV_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString();
                            o_GEND_PV_AERONAVE.MATRICULA = dr["MATRICULA"].ToString();
                            o_GEND_PV_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString();
                            o_GEND_PV_AERONAVE.CALLSIGN = dr["CALLSIGN"].ToString();
                            o_GEND_PV_AERONAVE.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString();
                            o_GEND_PV_AERONAVE.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FECHA_VENCIMIENTO"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_AERONAVE.Add(o_GEND_PV_AERONAVE);
                        }

                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            T_GEND_PV_TRIPULANTE o_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
                            o_GEND_PV_TRIPULANTE.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                            o_GEND_PV_TRIPULANTE.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.TIPO_LICENCIA = dr["TIPO_LICENCIA_ESP"].ToString();
                            o_GEND_PV_TRIPULANTE.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString();
                            o_GEND_PV_TRIPULANTE.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                            o_GEND_PV_TRIPULANTE.NOMBRE = dr["NOMBRE"].ToString();
                            o_GEND_PV_TRIPULANTE.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                            o_GEND_PV_TRIPULANTE.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                            o_GEND_PV_TRIPULANTE.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FECHA_VENCIMIENTO"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE.Add(o_GEND_PV_TRIPULANTE);
                        }

                        cn.Close();
                        return o_GENM_PV_SOLICITUD_PERMISO;
                    }
                    else
                    {
                        cn.Close();
                        return o_GENM_PV_SOLICITUD_PERMISO;
                    }
                }
            }
        }
        //2025
        public T_GENM_PV_SOLICITUD_PERMISO Prd_Obtener_Solicitud_PV(T_GENM_PV_SOLICITUD_PERMISO obj_GENM_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_GET_SOLICITUD_PERMISO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PvSolicitudPermiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosOperador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosSolicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDatosFacturacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvInformacionVuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvTripulante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File_SolicitudPerm", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File_Tit_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File_OpSpecs", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PvDerivarSolicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO = new T_GENM_PV_SOLICITUD_PERMISO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_PV_SOLICITUD_PERMISO.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_SOLICITUD_PERMISO.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();

                    if (o_GENM_PV_SOLICITUD_PERMISO.OUT_FLG_RESULT == "1")
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.CODIGO_FORMULARIO = dr["CODIGO_FORMULARIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.CONT_SOLICITUD_PERMISO = DataUtil.ObjectToInt32(DataUtil.ObjectToIntTryParse(dr["CONT_SOLICITUD_PERMISO"]));
                            o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_SOLICITUD = DataUtil.ObjectToDateTime(dr["FECHA_SOLICITUD"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_INICIO"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_FIN"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.CANT_DIAS_OPERACION = DataUtil.ObjectToInt32(DataUtil.ObjectToIntTryParse(dr["CANT_DIAS_OPERACION"]));
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ACTIVO = DataUtil.ObjectStringToBoolean(dr["FLG_ACTIVO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.SITUACION_PERMISO = dr["SITUACION_PERMISO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.TIPO_AMBITO = dr["TIPO_AMBITO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.PERMISO_AMBITO = dr["TIPO_AMBITO"].ToString() + " - " + dr["TIPO_AUTORIZACION"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PV_MOT_VUE_X_PER_AMB = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.MOT_VUE_X_PER_AMB = dr["TIPO_VUELO"].ToString(); 
                            o_GENM_PV_SOLICITUD_PERMISO.NRO_PASAJEROS = dr["NRO_PASAJEROS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.ADELANTO_DEMORA = dr["ADELANTO_DEMORA"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_FLOTA_AUTORIZADA = DataUtil.ObjectStringToBoolean(dr["FLG_FLOTA_AUTORIZADA"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_TRIPULACION_CALIFICADA = DataUtil.ObjectStringToBoolean(dr["FLG_TRIPULACION_CALIFICADA"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.COMENTARIOS = dr["COMENTARIOS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ACTUALIZACION = DataUtil.ObjectStringToBoolean(dr["FLG_ACTUALIZACION"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_MAS_RECIENTE = DataUtil.ObjectStringToBoolean(dr["FLG_MAS_RECIENTE"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.NRO_PERMISO_VUELO_ASOCIADO = dr["NRO_PERMISO_VUELO_ASOCIADO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVABLE = DataUtil.ObjectStringToBoolean(dr["FLG_DERIVABLE"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_DERIVADO = DataUtil.ObjectStringToBoolean(dr["FLG_DERIVADO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_REVISADO = DataUtil.ObjectStringToBoolean(dr["FLG_REVISADO"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.OBSERVACIONES_DGAC = dr["OBSERVACIONES_DGAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_DGAC = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_DGAC"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_DGAC = dr["USUARIO_ARCHIVADO_DGAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_DGAC = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_DGAC"]);
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_CORPAC = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_CORPAC"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_CORPAC = dr["USUARIO_ARCHIVADO_CORPAC"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_CORPAC = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_CORPAC"]);
                            o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_OPERADOR = DataUtil.ObjectStringToBoolean(dr["FLG_ARCHIVADO_OPERADOR"].ToString());
                            o_GENM_PV_SOLICITUD_PERMISO.USUARIO_ARCHIVADO_OPERADOR = dr["USUARIO_ARCHIVADO_OPERADOR"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.STR_FEC_ARCHIVADO_OPERADOR = DataUtil.DateToStrDMY(dr["FEC_ARCHIVADO_OPERADOR"]);
                            o_GENM_PV_SOLICITUD_PERMISO.XID_PASO_PERM_INTERNACI_PV = CShrapEncryption.EncryptString(dr["ID_PV_PASO_SOLICITUD_PERM"].ToString(), VariablesWeb.AuthKey);
                        }

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.PAIS = dr["PAIS"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.DOMICILIO = dr["DOMICILIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.EMAIL = dr["EMAIL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.USUARIO_SIIDGAC = dr["USUARIO_SIIDGAC"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO = dr["FBO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.CARGO = dr["CARGO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL = dr["EMAIL"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.DOMICILIO = dr["DOMICILIO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.TELEFONO = dr["TELEFONO"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.EMAIL = dr["EMAIL"].ToString();
                        }

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            T_GEND_PV_INFORMACION_VUELO o_GEND_PV_INFORMACION_VUELO = new T_GEND_PV_INFORMACION_VUELO();
                            o_GEND_PV_INFORMACION_VUELO.ORIGEN = dr["ORIGEN"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.DESTINO = dr["DESTINO"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.RUTA_PLANIFICADA = dr["RUTA_PLANIFICADA"].ToString();
                            o_GEND_PV_INFORMACION_VUELO.FECHA_ENTRADA = DataUtil.ObjectToDateTime(dr["FECHA_ENTRADA"]).ToShortDateString();
                            o_GEND_PV_INFORMACION_VUELO.FECHA_SALIDA = DataUtil.ObjectToDateTime(dr["FECHA_SALIDA"]).ToShortDateString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO.Add(o_GEND_PV_INFORMACION_VUELO);
                        }

                        foreach (DataRow dr in ds.Tables[5].Rows)
                        {
                            T_GEND_PV_AERONAVE o_GEND_PV_AERONAVE = new T_GEND_PV_AERONAVE();
                            o_GEND_PV_AERONAVE.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString();
                            o_GEND_PV_AERONAVE.MATRICULA = dr["MATRICULA"].ToString();
                            o_GEND_PV_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString();
                            o_GEND_PV_AERONAVE.CALLSIGN = dr["CALLSIGN"].ToString();
                            o_GEND_PV_AERONAVE.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString();
                            o_GEND_PV_AERONAVE.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FECHA_VENCIMIENTO"]).ToShortDateString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CM"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_SA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CM"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CA"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_SA"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA.NOMBRE_FILE = dr["NOMBRE_FILE_CM"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD.NOMBRE_FILE = dr["NOMBRE_FILE_CA"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE = dr["NOMBRE_FILE_SA"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_MATRICULA.RUTA_FILE = dr["RUTA_FILE_CM"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_CERTIFICADO_AERONAVEGABILIDAD.RUTA_FILE = dr["RUTA_FILE_CA"].ToString();
                            o_GEND_PV_AERONAVE.O_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE = dr["RUTA_FILE_SA"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_AERONAVE.Add(o_GEND_PV_AERONAVE);
                        }

                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            T_GEND_PV_TRIPULANTE o_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
                            o_GEND_PV_TRIPULANTE.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                            o_GEND_PV_TRIPULANTE.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                            o_GEND_PV_TRIPULANTE.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString();
                            o_GEND_PV_TRIPULANTE.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                            o_GEND_PV_TRIPULANTE.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FECHA_VENCIMIENTO"]).ToShortDateString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_L"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_AM"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CL"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_L"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_AM"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CL"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE = dr["NOMBRE_FILE_L"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE = dr["NOMBRE_FILE_AM"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE = dr["NOMBRE_FILE_CL"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE = dr["RUTA_FILE_L"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE = dr["RUTA_FILE_AM"].ToString();
                            o_GEND_PV_TRIPULANTE.O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE = dr["RUTA_FILE_CL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE.Add(o_GEND_PV_TRIPULANTE);
                        }

                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_FILE_SOLICITUD_PERM.XID_PV_FILE_SOLICITUD_PERM = CShrapEncryption.EncryptString(dr["ID_PV_FILE_SOLICITUD_PERM"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE = dr["RUTA_FILE"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_FILE_SOLICITUD_PERM.PDF_CONTINGENCIA = (dr["PDF_CONTINGENCIA"] == DBNull.Value) ? null : (byte[])dr["PDF_CONTINGENCIA"];
                        }
                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {
                            T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
                            o_GEND_PV_PREVALIDAR_FILE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString();
                            o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString();
                            o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_FILE_PREVALIDAR_FILE_TIT_HAB.Add(o_GEND_PV_PREVALIDAR_FILE);
                        }
                        foreach (DataRow dr in ds.Tables[9].Rows)
                        {
                            T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
                            o_GEND_PV_PREVALIDAR_FILE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString();
                            o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString();
                            o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_FILE_PREVALIDAR_FILE_OPSPECS.Add(o_GEND_PV_PREVALIDAR_FILE);
                        }
                        foreach (DataRow dr in ds.Tables[10].Rows)
                        {
                            T_GENM_PV_DERIVAR_SOLICITUD o_GEND_PV_DERIVAR_SOLICITUD = new T_GENM_PV_DERIVAR_SOLICITUD();
                            o_GEND_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD = CShrapEncryption.EncryptString(dr["ID_PV_DERIVAR_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_DERIVAR_SOLICITUD.USUARIO_ORIGEN = dr["USUARIO_ORIGEN"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.ITEM_EVALUACION = dr["ITEM_EVALUACION"].ToString();                        
                            o_GEND_PV_DERIVAR_SOLICITUD.USUARIO_DESTINO = dr["USUARIO_DESTINO"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.OBSERVACION_DERIVACION = dr["OBSERVACION_DERIVACION"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.STR_FEC_DERIVACION = dr["FEC_DERIVACION"].ToString().Trim();
                            o_GEND_PV_DERIVAR_SOLICITUD.STR_FEC_RECEPCION = dr["FEC_RECEPCION"].ToString().Trim();
                            o_GEND_PV_DERIVAR_SOLICITUD.ESTADO_DERIVACION = dr["ESTADO_DERIVACION"].ToString().Trim();
                            o_GEND_PV_DERIVAR_SOLICITUD.OBSERVACION_RESPUESTA = dr["OBSERVACION_RESPUESTA"].ToString().Trim();
                            o_GEND_PV_DERIVAR_SOLICITUD.XID_PV_FILE_RPTA_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_FILE_RPTA_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GEND_PV_DERIVAR_SOLICITUD.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                            o_GEND_PV_DERIVAR_SOLICITUD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.RUTA_FILE = dr["RUTA_FILE"].ToString();
                            o_GEND_PV_DERIVAR_SOLICITUD.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                            o_GENM_PV_SOLICITUD_PERMISO.L_GENM_PV_DERIVAR_SOLICITUD.Add(o_GEND_PV_DERIVAR_SOLICITUD);
                        }
                        cn.Close();
                        return o_GENM_PV_SOLICITUD_PERMISO;
                    }
                    else
                    {
                        cn.Close();
                        return o_GENM_PV_SOLICITUD_PERMISO;
                    }
                }
            }
        }

        public List<T_GENM_PV_PASO_SOLICITUD_PERM> Prd_Obtener_Acciones_Solicitud_PV(string XID_PV_SOLICITUD_PERMISO, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_GET_ACCIONES_SOLICITUD_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Acciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PASO_SOLICITUD_PERM> l_GENM_PASO_PERM_INTERNACI_PV = new List<T_GENM_PV_PASO_SOLICITUD_PERM>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PASO_SOLICITUD_PERM o_GENM_PV_PASO_SOLICITUD_PERM = new T_GENM_PV_PASO_SOLICITUD_PERM();
                        o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_PASO_SOLICITUD_PERM = CShrapEncryption.EncryptString(dr["ID_PV_PASO_SOLICITUD_PERM"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_SOLICITUD_PERMISO = DataUtil.NullString(XID_PV_SOLICITUD_PERMISO);
                        o_GENM_PV_PASO_SOLICITUD_PERM.X_PASO = DataUtil.NullString(dr["PASO"]);
                        o_GENM_PV_PASO_SOLICITUD_PERM.COLOR_PASO = DataUtil.NullString(dr["COLOR"]);
                        o_GENM_PV_PASO_SOLICITUD_PERM.DESC_PASO = DataUtil.NullString(dr["DESCRIPCION_ESP"].ToString());
                        o_GENM_PV_PASO_SOLICITUD_PERM.LOGIN = DataUtil.NullString(dr["LOGIN"].ToString());
                        o_GENM_PV_PASO_SOLICITUD_PERM.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        o_GENM_PV_PASO_SOLICITUD_PERM.STR_FEC_REG = o_GENM_PV_PASO_SOLICITUD_PERM.FEC_REG.ToString("ddMMyyyyHHmmss");
                        o_GENM_PV_PASO_SOLICITUD_PERM.OBSERVACIONES = DataUtil.NullString(dr["OBSERVACIONES"].ToString());
                        o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PASO_SOLICITUD_PERM.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString()));
                        o_GENM_PV_PASO_SOLICITUD_PERM.FLG_APROBADO = DataUtil.ObjectToInt32(dr["ID_PV_SITUACION_PERMISO"]) == (int)EnumSituacionPermiso.APROBADO ? true : false;
                        o_GENM_PV_PASO_SOLICITUD_PERM.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_GENM_PASO_PERM_INTERNACI_PV.Add(o_GENM_PV_PASO_SOLICITUD_PERM);
                    }
                    return l_GENM_PASO_PERM_INTERNACI_PV;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Detalle_Paso_Observacion_PV(T_GENM_PV_PASO_SOLICITUD_PERM o_GENM_PV_PASO_SOLICITUD_PERM, XElement xEleObservacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_DET_PASO_OBS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PASO_SOLICITUD_PERM.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Observacion", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.NullString(xEleObservacion);                 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_PASO_SOLICITUD_PERM.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PASO_SOLICITUD_PERM.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PASO_SOLICITUD_PERM.FEC_REG;       

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Archivar_PVI(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_ARCHIVAR_PV_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Cont_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_DGAC).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Archivado", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_DGAC;
                    cmd.Parameters.Add("In_Fec_Archivado", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_DGAC);             

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Archivar_Operador(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_ARCHIVAR_PV_OPERADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Cont_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_OPERADOR).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Archivado", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_OPERADOR;
                    cmd.Parameters.Add("In_Fec_Archivado", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_OPERADOR);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Archivar_Corpac(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_ARCHIVAR_PV_CORPAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Cont_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_SOLICITUD_PERMISO.FLG_ARCHIVADO_CORPAC).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Archivado", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_ARCHIVADO_CORPAC;
                    cmd.Parameters.Add("In_Fec_Archivado", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_PV_SOLICITUD_PERMISO.FEC_ARCHIVADO_CORPAC);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<BETramitePVN> Prd_Lista_Permiso_Vuelo_Operador(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_LISTA_BANDEJA_OPERADOR", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nro_Pv", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_PV);
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_TRAMITE);
                    //cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    //cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    //cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.NullStringUpper(flgArchivado);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.STR_FEC_TRAMITE = Convert.ToDateTime(dr["FECHA_SOLICITUD"]).ToShortDateString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["MOTIVO_VUELO"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION_ESP"].ToString().Trim();
                        o_BETramitePVN.DESC_SITUACION_ENG = dr["DESC_SITUACION_ENG"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["SOLICITANTE"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["OPERADOR"]);
                        o_BETramitePVN.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_NUM_PERMISO = DataUtil.NullStringUpper(dr["CORRELATIVO"]);
                        o_BETramitePVN.NUM_ACTUALIZACION = DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]) == "0" ? "N/A" : DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]);
                        o_BETramitePVN.STR_OBS_DERIVA = DataUtil.NullStringUpper(dr["OBSERVACION_EMISION"]);
                        o_BETramitePVN.STR_FEC_EMISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_EMISION"]) == null ? "N/A" : dr["FECHA_EMISION"].ToString();
                        o_BETramitePVN.FLG_ARCHIVADO_OPERADOR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ARCHIVADO_OPERADOR"].ToString().Trim()));

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }

        public List<BETramitePVN> Prd_Lista_Permiso_Vuelo_Corpac(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, /*string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_LISTA_BANDEJA_CORPAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nro_Pv", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_PV);
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_TRAMITE);
                    //cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    //cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    //cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.NullStringUpper(flgArchivado);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.STR_FEC_TRAMITE = Convert.ToDateTime(dr["FECHA_SOLICITUD"]).ToShortDateString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["MOTIVO_VUELO"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION_ESP"].ToString().Trim();
                        o_BETramitePVN.DESC_SITUACION_ENG = dr["DESC_SITUACION_ENG"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["SOLICITANTE"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["OPERADOR"]);
                        o_BETramitePVN.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_NUM_PERMISO = DataUtil.NullStringUpper(dr["CORRELATIVO"]);
                        o_BETramitePVN.NUM_ACTUALIZACION = DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]) == "0" ? "N/A" : DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]);
                        o_BETramitePVN.STR_OBS_DERIVA = DataUtil.NullStringUpper(dr["OBSERVACION_EMISION"]);
                        o_BETramitePVN.STR_FEC_EMISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_EMISION"]) == null ? "N/A" : dr["FECHA_EMISION"].ToString();
                        o_BETramitePVN.FLG_ARCHIVADO_CORPAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ARCHIVADO_CORPAC"].ToString().Trim()));

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }
    }
}

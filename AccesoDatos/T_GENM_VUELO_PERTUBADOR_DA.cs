using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_VUELO_PERTUBADOR_DA : BaseConexion
    {
        public T_GENM_VUELO_PERTUBADOR prd_get_vuelo_pertubador(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_get_vuelo_pertubador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vuelo_Pertubador", OracleDbType.Int32, ParameterDirection.Input).Value = Index.Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Vuelo", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Genero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Accion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                    o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR = new T_GENM_PASAJERO_PERTUBADOR();
                    o_Vuelo.l_T_GEND_ARCHIVO_VUELO = new List<T_GEND_ARCHIVO_VUELO>();
                    
                    o_Vuelo.FLG_VUELO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    
                    List<T_GENM_CIUDAD> l_Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_Ciudad = new T_GENM_CIUDAD();
                        o_Ciudad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_Ciudad.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ciudad.Add(o_Ciudad);
                    }
                    o_Vuelo.l_T_GENM_CIUDAD = l_Ciudad;


                    List<T_MAE_TIPO_DOCUMENTO> l_Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.l_T_MAE_TIPO_DOCUMENTO = l_Tipo_Documento;

                    List<T_MAE_NACIONALIDAD> l_Nacionalidad = new List<T_MAE_NACIONALIDAD>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_NACIONALIDAD o_Nacionalidad = new T_MAE_NACIONALIDAD();
                        o_Nacionalidad.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Nacionalidad.ID_NACIONALIDAD = DataUtil.ObjectToIntTryParse(dr["ID_NACIONALIDAD"]);
                        o_Nacionalidad.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Nacionalidad.Add(o_Nacionalidad);
                    }
                    o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.l_T_MAE_NACIONALIDAD = l_Nacionalidad;

                    List<T_MAE_TIPO_GENERO> l_Genero = new List<T_MAE_TIPO_GENERO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_GENERO o_Genero = new T_MAE_TIPO_GENERO();
                        o_Genero.XID_CGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genero.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_Genero.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Genero.Add(o_Genero);
                    }
                    o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.l_T_MAE_TIPO_GENERO = l_Genero;

                    List<T_MAE_TIPIFICACION> l_Tipificacion = new List<T_MAE_TIPIFICACION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPIFICACION o_Tipificacion = new T_MAE_TIPIFICACION();
                        o_Tipificacion.XID_TIPIFICACION_VUELO = DataUtil.ObjectToStringTryParse(dr["ID_TIPIFICACION_VUELO"]).Equals(string.Empty) ? "" :  (CShrapEncryption.EncryptString(dr["ID_TIPIFICACION_VUELO"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Tipificacion.XID_TIPIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipificacion.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Tipificacion.ID_MENU_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_MENU_ORIGEN"]);
                        o_Tipificacion.ID_TIPIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPIFICACION"]);
                        o_Tipificacion.OBS_TIPIFICACION = DataUtil.ObjectToStringTryParse(dr["OBS_TIPIFICACION"]);
                        l_Tipificacion.Add(o_Tipificacion);
                    }
                    o_Vuelo.l_T_MAE_TIPIFICACION = l_Tipificacion;

                    List<T_MAE_ACCION> l_Accion = new List<T_MAE_ACCION>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_ACCION o_Accion = new T_MAE_ACCION();
                        o_Accion.XID_ACCION_VUELO = DataUtil.ObjectToStringTryParse(dr["ID_ACCION_VUELO"]).Equals(string.Empty) ? "" : (CShrapEncryption.EncryptString(dr["ID_ACCION_VUELO"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Accion.XID_ACCION = CShrapEncryption.EncryptString(dr["ID_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Accion.ID_ACCION = DataUtil.ObjectToIntTryParse(dr["ID_ACCION"]);
                        o_Accion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Accion.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Accion.OBS_ACCION = DataUtil.ObjectToStringTryParse(dr["OBS_ACCION"]);
                        l_Accion.Add(o_Accion);
                    }
                    o_Vuelo.l_T_MAE_ACCION = l_Accion;

                    o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
                    o_Vuelo.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

                    if (o_Vuelo.FLG_VUELO)
                    {
                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            o_Vuelo.XID_VUELO_PERTUBADOR = CShrapEncryption.EncryptString(dr["ID_VUELO_PERTUBADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Vuelo.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Vuelo.FECHA_INCIDENTE = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_INCIDENTE"]);
                            o_Vuelo.ID_CIUDAD_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD_ORIGEN"]);
                            o_Vuelo.ID_CIUDAD_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD_DESTINO"]);
                            o_Vuelo.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Vuelo.OBS_INCIDENTE = DataUtil.ObjectToStringTryParse(dr["OBS_INCIDENTE"]);
                            o_Vuelo.OBS_TRIPULACION = DataUtil.ObjectToStringTryParse(dr["OBS_TRIPULACION"]);
                            o_Vuelo.ID_ESTADO_REGISTRO = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_REGISTRO"]);
                            o_Vuelo.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Vuelo.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        }

                        List<T_GEND_ARCHIVO_VUELO> l_Archivo = new List<T_GEND_ARCHIVO_VUELO>();
                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {
                            T_GEND_ARCHIVO_VUELO o_Archivo = new T_GEND_ARCHIVO_VUELO();
                            o_Archivo.XID_ARCHIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_VUELO"]);
                            o_Archivo.ID_TIPO_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ARCHIVO"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Vuelo.l_T_GEND_ARCHIVO_VUELO = l_Archivo;

                        
                    }

                    cn.Close();

                    return o_Vuelo;
                }
            }
        }
        public Dictionary<string, object> prd_insertar_vuelo(T_GENM_VUELO_PERTUBADOR o_Vuelo, XElement xElePasajero, XElement xEleTipificacion, XElement xEleAccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_insertar_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Vuelo", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.RAZON_SOCIAL;
                    cmd.Parameters.Add("In_Fecha_Incidente", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Vuelo.FECHA_INCIDENTE).Date;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.NRO_VUELO;
                    cmd.Parameters.Add("In_Id_Ciudad_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_CIUDAD_ORIGEN;
                    cmd.Parameters.Add("In_Id_Ciudad_Destino", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_CIUDAD_DESTINO;
                    cmd.Parameters.Add("In_Obs_Incidente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.OBS_INCIDENTE;
                    cmd.Parameters.Add("In_Obs_Tripulacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.OBS_TRIPULACION;
                    cmd.Parameters.Add("In_Id_Estado_Registro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_ESTADO_REGISTRO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Vuelo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Vuelo.FEC_REG;

                    cmd.Parameters.Add("In_Xml_Pasajero", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePasajero.ToString();
                    cmd.Parameters.Add("In_Xml_Tipificacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipificacion.ToString();
                    cmd.Parameters.Add("In_Xml_Accion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAccion.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Vuelo", cmd.Parameters[2].Value.ToString().Trim());
                    
                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_update_vuelo(T_GENM_VUELO_PERTUBADOR o_Vuelo, XElement xElePasajero, XElement xEleTipificacion, XElement xEleAccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_update_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Vuelo_Pertubador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_VUELO_PERTUBADOR;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.RAZON_SOCIAL;
                    cmd.Parameters.Add("In_Fecha_Incidente", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Vuelo.FECHA_INCIDENTE).Date;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.NRO_VUELO;
                    cmd.Parameters.Add("In_Id_Ciudad_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_CIUDAD_ORIGEN;
                    cmd.Parameters.Add("In_Id_Ciudad_Destino", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_CIUDAD_DESTINO;
                    cmd.Parameters.Add("In_Obs_Incidente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.OBS_INCIDENTE;
                    cmd.Parameters.Add("In_Obs_Tripulacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Vuelo.OBS_TRIPULACION;
                    cmd.Parameters.Add("In_Id_Estado_Registro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_ESTADO_REGISTRO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Vuelo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vuelo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Vuelo.FEC_REG;
                    
                    
                    cmd.Parameters.Add("In_Xml_Pasajero", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePasajero.ToString();
                    cmd.Parameters.Add("In_Xml_Tipificacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipificacion.ToString();
                    cmd.Parameters.Add("In_Xml_Accion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAccion.ToString();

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

        public List<T_GENM_VUELO_PERTUBADOR> prd_pag_vuelo(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_pag_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VUELO_PERTUBADOR> l_Vuelo = new List<T_GENM_VUELO_PERTUBADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                        o_Vuelo.XID_VUELO_PERTUBADOR = CShrapEncryption.EncryptString(dr["ID_VUELO_PERTUBADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.XFECHA_INCIDENTE = DataUtil.ObjectToStringTryParse(dr["FECHA_INCIDENTE"]);
                        o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Vuelo.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Vuelo.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Vuelo.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Vuelo.ID_ESTADO_REGISTRO = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_REGISTRO"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_Vuelo.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Vuelo;
                }
            }
        }

        public List<T_GENM_VUELO_PERTUBADOR> prd_rpt_vuelo(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_rpt_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VUELO_PERTUBADOR> l_Vuelo = new List<T_GENM_VUELO_PERTUBADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                        o_Vuelo.ID_VUELO_PERTUBADOR = DataUtil.ObjectToIntTryParse(dr["ID_VUELO_PERTUBADOR"]);
                        o_Vuelo.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Vuelo.XFECHA_INCIDENTE = DataUtil.ObjectToStringTryParse(dr["FECHA_INCIDENTE"]);
                        o_Vuelo.DESC_CIUDAD_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD_ORIGEN"]);
                        o_Vuelo.DESC_CIUDAD_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD_DESTINO"]);
                        o_Vuelo.OBS_INCIDENTE = DataUtil.ObjectToStringTryParse(dr["OBS_INCIDENTE"]);
                        o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Vuelo.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Vuelo.OBS_TRIPULACION = DataUtil.ObjectToStringTryParse(dr["OBS_TRIPULACION"]);

                        o_Vuelo.DESC_TIPIFICACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPIFICACION"]);
                        o_Vuelo.DESC_ACCION = DataUtil.ObjectToStringTryParse(dr["DESC_ACCION"]);
                        o_Vuelo.OTRA_TIPIFICACION = DataUtil.ObjectToStringTryParse(dr["OTRA_TIPIFICACION"]);
                        o_Vuelo.OTRA_ACCION = DataUtil.ObjectToStringTryParse(dr["OTRA_ACCION"]);

                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR = new T_GENM_PASAJERO_PERTUBADOR();
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.DESC_GENERO = DataUtil.ObjectToStringTryParse(dr["DESC_GENERO"]);
                        o_Vuelo.o_T_GENM_PASAJERO_PERTUBADOR.XFECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);

                        l_Vuelo.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Vuelo;
                }
            }
        }
        public T_GENM_VUELO_PERTUBADOR prd_rpt_vuelos(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_rpt_vuelos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_VUELO_PERTUBADOR obj_Vuelo = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                        obj_Vuelo.ID_VUELO_PERTUBADOR = DataUtil.ObjectToIntTryParse(dr["ID_VUELO_PERTUBADOR"]);
                        obj_Vuelo.NUMERO_GEN = dr["NUM_GENERADO"].ToString().Trim();
                        obj_Vuelo.ANIO_GEN = dr["ANIO_GEN"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Vuelo;
                }
            }
        }

        public List<T_GENM_VUELO_PERTUBADOR> prd_get_pdf_vuelo(string Id_Persona_Juridica, int Id_Ano, int Id_Mes_Inicio, int Id_Mes_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_get_pdf_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("In_Id_Mes_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Mes_Inicio);
                    cmd.Parameters.Add("In_Id_Mes_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Mes_Fin);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VUELO_PERTUBADOR> l_Vuelo = new List<T_GENM_VUELO_PERTUBADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                        o_Vuelo.XID_VUELO_PERTUBADOR = CShrapEncryption.EncryptString(dr["ID_VUELO_PERTUBADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Vuelo.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Vuelo.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Vuelo;
                }
            }
        }

    }
}

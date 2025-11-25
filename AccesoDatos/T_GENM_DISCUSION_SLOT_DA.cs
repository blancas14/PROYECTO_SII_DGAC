using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_DISCUSION_SLOT_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_discusion(T_GENM_DISCUSION_SLOT o_Discusion, XElement xDatosArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_insertar_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Discusion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg", OracleDbType.Int32).Direction = ParameterDirection.Output;


                    cmd.Parameters.Add("In_Id_Discusion_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Discusion.XID_DISCUSION_SLOT.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_TEMPORADA_SLOT;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Aerodromo_OD", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_AERODROMO_OD;
                    cmd.Parameters.Add("In_Id_Tipo_Opera_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_TIPO_OPERA_SLOT;
                    cmd.Parameters.Add("In_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Discusion.OCURRENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Discusion.o_T_GEND_DET_DISCUS_SLOT.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Situacion_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_SITUACION_SLOT;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Discusion.NRO_VUELO;
                    cmd.Parameters.Add("In_Fecha_Inicio_Programa", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Discusion.FECHA_INICIO_PROG).Date;
                    cmd.Parameters.Add("In_Fecha_Fin_Programa", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Discusion.FECHA_FIN_PROG).Date;
                    
                    cmd.Parameters.Add("In_Fecha_Inicio_Plazo", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Discusion.FECHA_INICIO_PLAZO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin_Plazo", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Discusion.FECHA_FIN_PLAZO).Date;

                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Discusion.LOGIN;
                    cmd.Parameters.Add("In_Flg_Usuario", OracleDbType.Char, ParameterDirection.Input).Value = o_Discusion.FLG_USUARIO;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_PERFIL;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Discusion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Discusion.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xDatosArchivo.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Discusion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Numero", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Condicion", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }
        }
        public T_GENM_DISCUSION_SLOT prd_get_discusion(string Id_Discusion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discusion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Discusion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DISCUSION_SLOT o_Discusion = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Discusion = new T_GENM_DISCUSION_SLOT();
                        o_Discusion.XID_DISCUSION_SLOT = CShrapEncryption.EncryptString(dr["ID_DISCUSION_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Discusion.ID_DISCUSION_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_DISCUSION_SLOT"]);
                        o_Discusion.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Discusion.ID_AERODROMO_OD = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_OD"]);
                        o_Discusion.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_Discusion.ID_TIPO_OPERA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERA_SLOT"]);
                        o_Discusion.ID_SITUACION_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_SLOT"]);
                        o_Discusion.OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["OCURRENCIA"]);
                        o_Discusion.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Discusion.FECHA_INICIO_PROG = DataUtil.ObjectToDateTime(dr["FECHA_INICIO_PROG"]).Date;
                        o_Discusion.FECHA_FIN_PROG = DataUtil.ObjectToDateTime(dr["FECHA_FIN_PROG"]).Date;
                        o_Discusion.FECHA_INICIO_PLAZO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO_PLAZO"]).Date;
                        o_Discusion.FECHA_FIN_PLAZO = DataUtil.ObjectToDateTime(dr["FECHA_FIN_PLAZO"]).Date;
                        o_Discusion.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Discusion.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Discusion.DIA_PLAZO = DataUtil.ObjectToIntTryParse(dr["DIA_PLAZO"]);
                        o_Discusion.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(DataUtil.ObjectToStringTryParse(dr["FLG_FINALIZADO"])));
                    }

                    List<T_GEND_DET_DISCUS_SLOT> l_Discusion = new List<T_GEND_DET_DISCUS_SLOT> ();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DET_DISCUS_SLOT o_Detalle = new T_GEND_DET_DISCUS_SLOT();
                        o_Detalle.ID_DET_DISCUS_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_DET_DISCUS_SLOT"]);
                        o_Detalle.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        o_Detalle.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Detalle.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Detalle.FLG_USUARIO = DataUtil.ObjectToStringTryParse(dr["FLG_USUARIO"]);                        
                        o_Detalle.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Detalle.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Discusion.Add(o_Detalle);
                    }
                    o_Discusion.l_T_GEND_DET_DISCUS_SLOT = l_Discusion;

                    cn.Close();

                    return o_Discusion;
                }
            }
        }

        public List<T_GENM_DISCUSION_SLOT> prd_pag_discusion(int Id_Ano, int Id_Numero, int Id_Aerolinea, int Id_Aeropuerto, int Id_Situacion, int Id_Tipo_Operacion, int Id_Temporada, string Nro_Vuelo, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_pag_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("In_Id_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Numero);
                    cmd.Parameters.Add("In_Id_Aerolinea", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerolinea;
                    cmd.Parameters.Add("In_Id_Aeropuerto_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aeropuerto;
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Situacion;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Temporada", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Nro_Vuelo).ToUpper() == "0" ? "" : DataUtil.ObjectToStringTryParse(Nro_Vuelo).ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCUSION_SLOT> Notam = new List<T_GENM_DISCUSION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Discusion = new T_GENM_DISCUSION_SLOT();
                        o_Discusion.XID_DISCUSION_SLOT = CShrapEncryption.EncryptString(dr["ID_DISCUSION_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Discusion.DESC_AEROPUERTO_OD = DataUtil.ObjectToStringTryParse(dr["DESC_AEROPUERTO_OD"]);
                        o_Discusion.DESC_TEMPORADA = DataUtil.ObjectToStringTryParse(dr["DESC_TEMPORADA"]);
                        o_Discusion.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["CODIGO_OACI"]);
                        o_Discusion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Discusion.DESC_TIPO_OPERACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_OPERACION"]);
                        o_Discusion.OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["OCURRENCIA"]);
                        o_Discusion.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Discusion.DESC_FECHA_INICIO_PROG = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO_PROG"]);
                        o_Discusion.DESC_FECHA_FIN_PROG = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN_PROG"]);
                        o_Discusion.DESC_FECHA_FIN_PLAZO = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN_PLAZO"]);
                        o_Discusion.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Discusion.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        Notam.Add(o_Discusion);
                    }

                    cn.Close();
                    return Notam;
                }
            }
        }

        public string prd_calcular_fecha_laboral(DateTime Fecha_Inicio_Plazo, int Dias_Plazo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_calcular_fecha_laboral", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Fecha_Fin", OracleDbType.Varchar2,10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Fecha_Inicio_Plazo.Date;
                    cmd.Parameters.Add("In_Dias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Dias_Plazo);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    string Fecha_Fin_Plazo = cmd.Parameters[0].Value.ToString().Trim();

                    return Fecha_Fin_Plazo;
                }
            }
        }

        public T_GENM_DISCUSION_SLOT prd_get_ocurrencia_fecha(int Id_Temporada, int Id_Aerolinea, int Id_Destino, int Id_Tipo_Operacion, string In_Nro_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_ocurrencia_fecha", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Titulo", OracleDbType.Varchar2, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Min", OracleDbType.Varchar2, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Max", OracleDbType.Varchar2, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Temporada", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Temporada);
                    cmd.Parameters.Add("In_Id_Aerolinea", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aerolinea);
                    cmd.Parameters.Add("In_Id_Destino", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Destino);
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("In_Flight", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Nro_Vuelo).ToUpper();

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    T_GENM_DISCUSION_SLOT o_Discusion = new T_GENM_DISCUSION_SLOT();
                    o_Discusion.OCURRENCIA = cmd.Parameters[0].Value.ToString().Trim();
                    o_Discusion.DESC_FECHA_INICIO_PROG = cmd.Parameters[1].Value.ToString().Trim();
                    o_Discusion.DESC_FECHA_FIN_PROG = cmd.Parameters[2].Value.ToString().Trim();

                    cn.Close();

                    return o_Discusion;
                }
            }
        }

        public Dictionary<string, object> prd_delete_discusion(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_delete_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Discusion_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_DISCUSION_SLOT;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Discusion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Discusion.FEC_ACT;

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
        public List<T_GENM_DISCUSION_SLOT> prd_get_nro_discusion(int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_nro_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCUSION_SLOT> l_Discusion = new List<T_GENM_DISCUSION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Notam = new T_GENM_DISCUSION_SLOT();
                        o_Notam.ID_DISCUSION_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_DISCUSION_SLOT"]);
                        o_Notam.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Notam.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        l_Discusion.Add(o_Notam);
                    }

                    cn.Close();
                    return l_Discusion;
                }
            }
        }
        public List<T_GENM_DISCUSION_SLOT> prd_rpt_discusion(int Id_Ano, int Id_Numero, int Id_Aerolinea, int Id_Aeropuerto, int Id_Situacion, int Id_Tipo_Operacion, int Id_Temporada, string Nro_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_rpt_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("In_Id_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Numero);
                    cmd.Parameters.Add("In_Id_Aerolinea", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerolinea;
                    cmd.Parameters.Add("In_Id_Aeropuerto_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aeropuerto;
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Situacion;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Temporada", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Nro_Vuelo).ToUpper() == "0" ? "" : DataUtil.ObjectToStringTryParse(Nro_Vuelo).ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCUSION_SLOT> l_Discusion = new List<T_GENM_DISCUSION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Discusion = new T_GENM_DISCUSION_SLOT();
                        o_Discusion.XID_DISCUSION_SLOT = CShrapEncryption.EncryptString(dr["ID_DISCUSION_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Discusion.DESC_AEROPUERTO_OD = DataUtil.ObjectToStringTryParse(dr["DESC_AEROPUERTO_OD"]);
                        o_Discusion.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["CODIGO_OACI"]);
                        o_Discusion.DESC_TEMPORADA = DataUtil.ObjectToStringTryParse(dr["DESC_TEMPORADA"]);
                        o_Discusion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Discusion.DESC_TIPO_OPERACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_OPERACION"]);
                        o_Discusion.OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["OCURRENCIA"]);
                        o_Discusion.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Discusion.DESC_FECHA_INICIO_PROG = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO_PROG"]);
                        o_Discusion.DESC_FECHA_FIN_PROG = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN_PROG"]);
                        o_Discusion.DESC_FECHA_FIN_PLAZO = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN_PLAZO"]);
                        o_Discusion.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        l_Discusion.Add(o_Discusion);
                    }

                    cn.Close();
                    return l_Discusion;
                }
            }
        }

        public T_GENM_DISCUSION_SLOT prd_get_correo_discusion(T_GENM_DISCUSION_SLOT o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_correo_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_CODIGO);
                    cmd.Parameters.Add("In_Id_Discusion_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_DISCUSION_SLOT);
                    cmd.Parameters.Add("In_Id_Usuario_E", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_USUARIO_REG);
                    cmd.Parameters.Add("Out_Cur_Principal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Correo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCUSION_SLOT o_Proceso = new T_GENM_DISCUSION_SLOT();

                    
                    List<T_GEND_CORREO_PROCESO_DGAC> l_GEND_CORREO_PROCESO_DGAC = new List<T_GEND_CORREO_PROCESO_DGAC>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.ID_CORREO_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_CORREO_PROCESO_DGAC"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_GEND_CORREO_PROCESO_DGAC.Add(o_Correo);
                    }
                    o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN = l_GEND_CORREO_PROCESO_DGAC;

                    l_GEND_CORREO_PROCESO_DGAC = new List<T_GEND_CORREO_PROCESO_DGAC>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.ID_CORREO_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_CORREO_PROCESO_DGAC"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_GEND_CORREO_PROCESO_DGAC.Add(o_Correo);
                    }
                    o_Proceso.l_T_GEND_CORREO_PROCESO_DGAC = l_GEND_CORREO_PROCESO_DGAC;

                    List<T_GENM_DISCUSION_SLOT> l_Correo_Empresa = new List<T_GENM_DISCUSION_SLOT>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Correo_Empresa = new T_GENM_DISCUSION_SLOT();
                        o_Correo_Empresa.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_Correo_Empresa.Add(o_Correo_Empresa);
                    }
                    o_Proceso.l_T_Genm_Discusion_Slot = l_Correo_Empresa;

                    cn.Close();

                    return o_Proceso;
                }
            }
        }

        public List<T_GENM_DISCUSION_SLOT> prd_get_vuelo_discusion(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen, int Id_Tipo_Operacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_vuelo_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("In_Id_Aerodromo_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerodromo_Origen;
                    cmd.Parameters.Add("In_Id_Tipo_Opera_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCUSION_SLOT> l_Discusion = new List<T_GENM_DISCUSION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Discuscion = new T_GENM_DISCUSION_SLOT();
                        o_Discuscion.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        l_Discusion.Add(o_Discuscion);
                    }

                    cn.Close();
                    return l_Discusion;
                }
            }
        }
        public List<T_GENM_DISCUSION_SLOT> prd_get_vuelo_asig_slot(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen, int Id_Tipo_Operacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_vuelo_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("In_Id_Aerodromo_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerodromo_Origen;
                    cmd.Parameters.Add("In_Id_Tipo_Opera_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCUSION_SLOT> l_Discusion = new List<T_GENM_DISCUSION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCUSION_SLOT o_Discuscion = new T_GENM_DISCUSION_SLOT();
                        o_Discuscion.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["FLIGHT"]);
                        l_Discusion.Add(o_Discuscion);
                    }

                    cn.Close();
                    return l_Discusion;
                }
            }
        }
    }
}

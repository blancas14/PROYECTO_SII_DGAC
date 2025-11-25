using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GEND_BANDEJA_RAI_DA :BaseConexion
    {
        public List<T_GEND_BANDEJA_RAI> prd_select_bandeja_rai(string Index, string Ident)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_select_bandeja_rai", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Ident);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_BANDEJA_RAI> l_Bandeja = new List<T_GEND_BANDEJA_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_BANDEJA_RAI o_Bandeja = new T_GEND_BANDEJA_RAI();
                        o_Bandeja.XID_BANDEJA_RAI = CShrapEncryption.EncryptString(dr["ID_BANDEJA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Bandeja.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Bandeja.ID_SITUACION_NOTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_NOTIFICACION"]);
                        o_Bandeja.XFECHA_RECEPCION_I = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_I"]);
                        o_Bandeja.MENSAJE = DataUtil.ObjectToStringTryParse(dr["MENSAJE"]);
                        o_Bandeja.XFECHA_ENVIO_I = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_I"]);
                        o_Bandeja.LOGIN_I = DataUtil.ObjectToStringTryParse(dr["LOGIN_I"]);
                        o_Bandeja.XFECHA_RECEPCION_F = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_F"]);
                        o_Bandeja.RESPUESTA = DataUtil.ObjectToStringTryParse(dr["RESPUESTA"]);
                        o_Bandeja.XFECHA_ENVIO_F = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_F"]);
                        o_Bandeja.LOGIN_F = DataUtil.ObjectToStringTryParse(dr["LOGIN_F"]);
                        o_Bandeja.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        o_Bandeja.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Bandeja.NOMBRE_ARCHIVO_I = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO_I"]);
                        o_Bandeja.NOMBRE_ARCHIVO_F = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO_F"]);
                        l_Bandeja.Add(o_Bandeja);
                    }

                    cn.Close();
                    return l_Bandeja;
                }
            }
        }

        public Dictionary<string, object> prd_registrar_mensaje_rai(T_GEND_BANDEJA_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_registrar_mensaje_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Bandeja.IDENTIFICADOR);
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_DATOS_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_SITUACION_NOTIFICACION;
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Bandeja.MENSAJE);                    
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_USUARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja.FEC_REG;

                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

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

        public string prd_valida_envio(int Id_Identificador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_valida_envio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Mensaje", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Identificador;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToStringTryParse(cmd.Parameters[0].Value.ToString().Trim());


                }
            }
        }

        public Dictionary<string, object> prd_registrar_message_rai(T_GEND_BANDEJA_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_registrar_message_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Bandeja.IDENTIFICADOR);
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_DATOS_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_SITUACION_NOTIFICACION;
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Bandeja.MENSAJE);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_USUARIO;
                    cmd.Parameters.Add("In_Id_Cargo_Envia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_CARGO_ENVIA;
                    cmd.Parameters.Add("In_Id_CT_Envia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_CT_ENVIA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja.FEC_REG;

                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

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

    }
}

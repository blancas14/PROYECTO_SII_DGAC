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
    public class T_GENM_OBSERVACION_CIAA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_obs_ciaa(T_GENM_OBSERVACION_CIAA o_Osbervacion, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_inserta_obs_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Envio", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Osbervacion.XID_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Osbervacion.ID_SITUACION_CIAA);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Osbervacion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Osbervacion.DESCRIPCION);
                    cmd.Parameters.Add("In_login_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Osbervacion.LOGIN_I;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Osbervacion.CORREO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Osbervacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Osbervacion.FEC_REG;

                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("flg_enviado", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_OBSERVACION_CIAA prd_get_obs_ciaa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_obs_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Obs_Ciaa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OBSERVACION_CIAA obj_Observacion = new T_GENM_OBSERVACION_CIAA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Observacion.XID_OBSERVACION_CIAA = CShrapEncryption.EncryptString(dr["ID_OBSERVACION_CIAA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Observacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_Observacion.FECHA_MAXIMA = DataUtil.ObjectToDateTimeNull(dr["FECHA_MAXIMA"]);                        
                    }

                    List<T_GEND_ARCHIVO_OBS_CIAA> l_Archivo = new List<T_GEND_ARCHIVO_OBS_CIAA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_ARCHIVO_OBS_CIAA o_Archivo = new T_GEND_ARCHIVO_OBS_CIAA();
                        o_Archivo.ID_ARCHIVO_OBS_CIAA = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OBS_CIAA"]);
                        o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Archivo.Add(o_Archivo);
                    }
                    obj_Observacion.l_T_GEND_ARCHIVO_OBS_CIAA = l_Archivo;


                    cn.Close();
                    return obj_Observacion;
                }
            }
        }

        public List<T_GENM_OBSERVACION_CIAA> prd_select_obs_ciaa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_select_obs_ciaa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OBSERVACION_CIAA> l_OBSERVACION = new List<T_GENM_OBSERVACION_CIAA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OBSERVACION_CIAA o_Observacion = new T_GENM_OBSERVACION_CIAA();
                        o_Observacion.XID_OBSERVACION_CIAA = CShrapEncryption.EncryptString(dr["ID_OBSERVACION_CIAA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Observacion.ID_SUCESO_AEREO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_AEREO"]);
                        o_Observacion.ID_SITUACION_CIAA = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_CIAA"]);
                        o_Observacion.XFECHA_RECEPCION_I = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_I"]);
                        o_Observacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);                        
                        o_Observacion.XFECHA_ENVIO_I = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_I"]);
                        o_Observacion.LOGIN_I = DataUtil.ObjectToStringTryParse(dr["LOGIN_I"]);
                        o_Observacion.XFECHA_RECEPCION_F = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_F"]);
                        o_Observacion.RESPUESTA = DataUtil.ObjectToStringTryParse(dr["RESPUESTA"]);                        
                        o_Observacion.XFECHA_ENVIO_F = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_F"]);
                        o_Observacion.LOGIN_F = DataUtil.ObjectToStringTryParse(dr["LOGIN_F"]);
                        o_Observacion.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        o_Observacion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Observacion.NOMBRE_ARCHIVO_I = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO_I"]);
                        o_Observacion.NOMBRE_ARCHIVO_F = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO_F"]);
                        l_OBSERVACION.Add(o_Observacion);
                    }

                    cn.Close();
                    return l_OBSERVACION;
                }
            }
        }

        public Dictionary<string, object> prd_update_obs_ciaa(T_GENM_OBSERVACION_CIAA o_Osbervacion, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_update_obs_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Obs_Ciaa", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Osbervacion.XID_OBSERVACION_CIAA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Osbervacion.XID_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Osbervacion.RESPUESTA);
                    cmd.Parameters.Add("In_login_F", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Osbervacion.LOGIN_F;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Osbervacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Osbervacion.FEC_ACT;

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

        public bool prd_recepcion_obs_ciaa(string Id_Suceso_Aereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_recepcion_obs_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Suceso_Aereo, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));


                }
            }
        }

        public bool prd_get_paso(string Id_Suceso_Aereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_paso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Paso", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Suceso_Aereo, VariablesWeb.AuthKey));
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
 
                    return Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));


                }
            }
        }

        public int prd_get_envio(string Id_Suceso_Aereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_envio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Enviado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Suceso_Aereo, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());


                }
            }
        }

        public string prd_get_email(string Id_Suceso_Aereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_email", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Suceso_Aereo, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToStringTryParse(cmd.Parameters[0].Value.ToString());


                }
            }
        }

    }
}

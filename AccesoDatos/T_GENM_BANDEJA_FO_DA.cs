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
    public class T_GENM_BANDEJA_FO_DA : BaseConexion
    {
        public List<T_GENM_BANDEJA_FO> prd_select_bandeja_fo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_select_bandeja_fo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notificacion_FO", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_FO> l_Bandeja = new List<T_GENM_BANDEJA_FO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_FO o_Bandeja = new T_GENM_BANDEJA_FO();
                        o_Bandeja.XID_BANDEJA_FO = CShrapEncryption.EncryptString(dr["ID_BANDEJA_FO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Bandeja.ID_NOTIFICACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_NOTIFICACION_FO"]);
                        o_Bandeja.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        o_Bandeja.XFECHA_RECEPCION_I = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_I"]);
                        o_Bandeja.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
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

        public Dictionary<string, object> prd_inserta_mensaje_fo(T_GENM_BANDEJA_FO objBandeja, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_inserta_mensaje_fo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Envio", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero_Gen", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Notificacion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_NOTIFICACION_FO;
                    cmd.Parameters.Add("In_Id_Suceso_No", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_SITUACION_FO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objBandeja.DESCRIPCION);
                    cmd.Parameters.Add("In_login_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = objBandeja.LOGIN_I;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objBandeja.CORREO);
                    cmd.Parameters.Add("In_Id_Grupo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse( objBandeja.ID_GRUPO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objBandeja.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("flg_enviado", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("codigoNotificacion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("IdNotificacion", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public Dictionary<string, object> prd_update_plan_accion_ibis(T_GENM_BANDEJA_FO objBandeja)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_update_plan_accion_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cmd.Parameters.Add("In_Id_Notificacion_FO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objBandeja.RESPUESTA);
                    cmd.Parameters.Add("In_login_F", OracleDbType.Varchar2, ParameterDirection.Input).Value = objBandeja.LOGIN_F;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objBandeja.FEC_ACT;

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

        public bool prd_recepcion_plan_accion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_recepcion_plan_accion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notificacion_FO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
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

        public Dictionary<string, object> prd_registrar_mensaje_pa(T_GENM_BANDEJA_FO o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_registrar_mensaje_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Tipo_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Bandeja.DESCRIPCION);
                    cmd.Parameters.Add("In_login_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Bandeja.LOGIN_I;
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_SITUACION_FO;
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
                    result.Add("codigoNotificacion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("tipoSuceso", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("idtipoSuceso", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public int prd_get_envio(string Id_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_envio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Enviado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Notificacion, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());


                }
            }
        }

        public Dictionary<string, object> prd_inserta_grupo_aga_fo(T_GENM_BANDEJA_FO objBandeja, XElement xEleArchivo, XElement xEleSuceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_inserta_grupo_aga_fo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Envio", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Codigo_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_NOTIFICACION_FO;
                    cmd.Parameters.Add("In_Id_Suceso_No", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_SITUACION_FO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objBandeja.DESCRIPCION);
                    cmd.Parameters.Add("In_login_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = objBandeja.LOGIN_I;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objBandeja.CORREO);
                    cmd.Parameters.Add("In_Id_Grupo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objBandeja.ID_GRUPO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objBandeja.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objBandeja.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();
                    cmd.Parameters.Add("In_Xml_Suceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleSuceso.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("flg_enviado", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("codigoNumero", cmd.Parameters[3].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public Dictionary<string, object> prd_update_mensaje_pa(T_GENM_BANDEJA_FO o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_update_mensaje_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Tipo_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Bandeja.RESPUESTA);
                    cmd.Parameters.Add("In_login_F", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Bandeja.LOGIN_F;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja.FEC_ACT;

                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("codigoNotificacion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("tipoSuceso", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("idtipoSuceso", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public string prd_get_email(int Id_Notificacion_Fo, int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_email", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Notificacion_Fo;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;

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

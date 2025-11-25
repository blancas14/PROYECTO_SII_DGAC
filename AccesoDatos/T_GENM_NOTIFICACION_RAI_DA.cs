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
    public class T_GENM_NOTIFICACION_RAI_DA : BaseConexion
    {
        public List<T_GENM_NOTIFICACION_RAI> prd_pag_notificacion_rai(int Id_Persona_Juridica, string Id_Numero, int Id_Anio, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_pag_notificacion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Numero_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Numero;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTIFICACION_RAI> lNotificacion = new List<T_GENM_NOTIFICACION_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTIFICACION_RAI oNotificacion = new T_GENM_NOTIFICACION_RAI();
                        oNotificacion.XID_NOTIFICACION_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NOTIFICACION_RAI"]), VariablesWeb.AuthKey);
                        oNotificacion.FECHA_NOTI = DataUtil.ObjectToStringTryParse(dr["FECHA_NOTI"]);
                        oNotificacion.NUM_ANO_NOTI = DataUtil.ObjectToStringTryParse(dr["NUM_ANO_NOTI"]);
                        oNotificacion.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        oNotificacion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        oNotificacion.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        lNotificacion.Add(oNotificacion);
                    }

                    cn.Close();

                    return lNotificacion;
                }
            }
        }

        public T_GENM_NOTIFICACION_RAI prd_detalle_notificacion_rai(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_detalle_notificacion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_NOTIFICACION_RAI o_Notificacion = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Notificacion = new T_GENM_NOTIFICACION_RAI();
                        o_Notificacion.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Notificacion.NUM_NOTIFICACION = DataUtil.ObjectToStringTryParse(dr["NUM_NOTIFICACION"]);
                        o_Notificacion.ANIO_NOTIFICACION = DataUtil.ObjectToStringTryParse(dr["ANIO_NOTIFICACION"]);
                        o_Notificacion.DESC_TAXONOMIA = DataUtil.ObjectToStringTryParse(dr["DESC_TAXONOMIA"]);
                        o_Notificacion.NOMBRE_ARCHIVO = DataUtil.ObjectToString(dr["NOMBRE_ARCHIVO"]);
                        o_Notificacion.CORREO_1 = DataUtil.ObjectToString(dr["CORREO"]);
                    }

                    cn.Close();

                    return o_Notificacion;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_correo_rai(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_correo_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> lCorreo = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_Usuario = new T_GENM_USUARIO();
                        o_Usuario.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_Usuario.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        lCorreo.Add(o_Usuario);
                    }

                    cn.Close();

                    return lCorreo;
                }
            }
        }

        public T_GENM_NOTIFICACION_RAI prd_get_reporte_rai(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_reporte_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Enviado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Situacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurAdicional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_NOTIFICACION_RAI o_Datos = new T_GENM_NOTIFICACION_RAI();
                    o_Datos.o_T_GENM_DATOS_RAI = new T_GENM_DATOS_RAI();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Datos.o_T_GENM_DATOS_RAI.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());
                    o_Datos.o_T_GENM_DATOS_RAI.FLG_SITUACION_TRAMITE = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString().Trim());


                    List<T_GENM_DATOS_RAI> l_T_GENM_DATOS_RAI = new List<T_GENM_DATOS_RAI>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                        o_Rai.XID_DATOS_RAI = CShrapEncryption.EncryptString(dr["ID_DATOS_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Rai.NOMBRE_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO"]);
                        l_T_GENM_DATOS_RAI.Add(o_Rai);
                    }
                    o_Datos.l_T_GENM_DATOS_RAI = l_T_GENM_DATOS_RAI;

                    List<T_GENM_ADICIONALES_RAI> l_T_GENM_ADICIONALES_RAI = new List<T_GENM_ADICIONALES_RAI>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_ADICIONALES_RAI o_Rai = new T_GENM_ADICIONALES_RAI();
                        o_Rai.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Rai.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_Rai.NORMA_AFECTADA = DataUtil.ObjectToStringTryParse(dr["NORMA_AFECTADA"]);
                        l_T_GENM_ADICIONALES_RAI.Add(o_Rai);
                    }
                    o_Datos.l_T_GENM_ADICIONALES_RAI = l_T_GENM_ADICIONALES_RAI;

                    cn.Close();
                    return o_Datos;
                }
            }
        }

        public List<T_GENM_NOTIFICACION_RAI> prd_get_notificacion_rai(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_notificacion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTIFICACION_RAI> lNotificacion = new List<T_GENM_NOTIFICACION_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTIFICACION_RAI oNotificacion = new T_GENM_NOTIFICACION_RAI();
                        oNotificacion.XID_NOTIFICACION_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NOTIFICACION_RAI"]), VariablesWeb.AuthKey);
                        oNotificacion.FECHA_NOTI = DataUtil.ObjectToStringTryParse(dr["FECHA_NOTI"]);
                        oNotificacion.NUM_ANO_NOTI = DataUtil.ObjectToStringTryParse(dr["NUM_ANO_NOTI"]);
                        oNotificacion.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        oNotificacion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        oNotificacion.FECHA_PLAN_ACCION = DataUtil.ObjectToStringTryParse(dr["FECHA_PLAN_ACCION"]);
                        oNotificacion.NUM_PLAN_ACCION = DataUtil.ObjectToStringTryParse(dr["NUM_PLAN_ACCION"]);
                        lNotificacion.Add(oNotificacion);
                    }

                    cn.Close();

                    return lNotificacion;
                }
            }
        }

        public Dictionary<string, object> prd_update_expediente_rai(T_GENM_NOTIFICACION_RAI objNotificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_update_expediente_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = objNotificacion.ID_NOTIFICACION_RAI;
                    cmd.Parameters.Add("In_Numero_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objNotificacion.NUMERO_EXPEDIENTE;
                    cmd.Parameters.Add("In_Flg_Expediente", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objNotificacion.FLG_EXPEDIENTE).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objNotificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objNotificacion.FEC_ACT;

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

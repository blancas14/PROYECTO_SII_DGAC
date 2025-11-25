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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_NOTIFICACION_DSA_DA : BaseConexion
    {
        public T_MAE_TIPO_NOTIFICACION_DSA prd_sel_tipo_notificacion(int In_Tipo_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_sel_tipo_notificacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Tipo_Notificacion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_TIPO_NOTIFICACION_DSA o_MAE_TIPO_NOTIFICACION = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_TIPO_NOTIFICACION = new T_MAE_TIPO_NOTIFICACION_DSA();
                        o_MAE_TIPO_NOTIFICACION.ID_TIPO_NOTIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NOTIFICACION_DSA"]);
                        o_MAE_TIPO_NOTIFICACION.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_MAE_TIPO_NOTIFICACION.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);                        
                    }

                    cn.Close();
                    return o_MAE_TIPO_NOTIFICACION;
                }
            }
        }
        public List<T_MAE_TIPO_NOTIFICACION_DSA> prd_pag_lista_tipo_noti(int Id_Coordinacion_Tecnica, string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_pag_lista_tipo_noti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_NOTIFICACION_DSA> TipoNotificacion = new List<T_MAE_TIPO_NOTIFICACION_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_NOTIFICACION_DSA o_TipoNotificacion = new T_MAE_TIPO_NOTIFICACION_DSA();
                        o_TipoNotificacion.XID_TIPO_NOTIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_TIPO_NOTIFICACION_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoNotificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TipoNotificacion.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_TipoNotificacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_TipoNotificacion.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        TipoNotificacion.Add(o_TipoNotificacion);
                    }

                    cn.Close();
                    return TipoNotificacion;
                }
            }
        }

        public T_MAE_TIPO_NOTIFICACION_DSA prd_det_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_det_tipo_notificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Tipo_Notificacion.XID_TIPO_NOTIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_NOTIFICACION_DSA TipoNotificacion = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        TipoNotificacion = new T_MAE_TIPO_NOTIFICACION_DSA();
                        TipoNotificacion.XID_TIPO_NOTIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_TIPO_NOTIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        TipoNotificacion.ID_TIPO_NOTIFICACION_DSA = Convert.ToInt32(dr["ID_TIPO_NOTIFICACION_DSA"]);
                        TipoNotificacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TipoNotificacion.COMENTARIO = dr["COMENTARIO"].ToString();
                        TipoNotificacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return TipoNotificacion;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_inserta_tipo_notificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Tipo_Notificacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Tipo_Notificacion.DESCRIPCION);
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Tipo_Notificacion.COMENTARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Tipo_Notificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Tipo_Notificacion.FEC_REG;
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
        public Dictionary<string, object> prd_update_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_update_tipo_notificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Tipo_Notificacion.XID_TIPO_NOTIFICACION_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Tipo_Notificacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Tipo_Notificacion.DESCRIPCION);
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Tipo_Notificacion.COMENTARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Tipo_Notificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Tipo_Notificacion.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Tipo_Notificacion.FLG_ESTADO).ToString();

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

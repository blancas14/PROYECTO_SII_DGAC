using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TRIPULACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TRIPULACION> prd_select_tipo_tripulacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_tipo_tripulacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Tripulacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TRIPULACION> l_T_MAE_TRIPULACION = new List<T_MAE_TRIPULACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRIPULACION o_T_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                        o_T_MAE_TRIPULACION.ID_TRIPULACION = Convert.ToInt32(dr["ID_TIPO_TRIPULACION"]);
                        o_T_MAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_MAE_TRIPULACION.SIGLA = dr["SIGLA"].ToString();
                        o_T_MAE_TRIPULACION.XID_TRIPULACION = CShrapEncryption.EncryptString(dr["ID_TIPO_TRIPULACION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_TRIPULACION.Add(o_T_MAE_TRIPULACION);
                    }

                    cn.Close();
                    return l_T_MAE_TRIPULACION;
                }
            }
        }

        public List<T_MAE_TRIPULACION> prd_sel_pag_tripulacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tripulacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tripulacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TRIPULACION> l_MAE_TRIPULACION = new List<T_MAE_TRIPULACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRIPULACION o_T_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                        o_T_MAE_TRIPULACION.XID_TRIPULACION = CShrapEncryption.EncryptString(dr["ID_TIPO_TRIPULACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TRIPULACION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TRIPULACION.SIGLA = dr["SIGLA"].ToString().Trim();
                        o_T_MAE_TRIPULACION.TIPO_FUNCION = dr["TIPO_FUNCION"].ToString().Trim();
                        o_T_MAE_TRIPULACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TRIPULACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TRIPULACION.Add(o_T_MAE_TRIPULACION);
                    }

                    cn.Close();
                    return l_MAE_TRIPULACION;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_Tripulacion(T_MAE_TRIPULACION o_TMAE_TRIPULACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_Tripulacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Sigla", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.SIGLA.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TRIPULACION.XID_TIPO_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TRIPULACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_MAE_TRIPULACION prd_det_Tripulacion(T_MAE_TRIPULACION o_MAE_TRIPULACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_Tripulacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TRIPULACION.XID_TRIPULACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tripulacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TRIPULACION obj_TMAE_TRIPULACION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TRIPULACION = new T_MAE_TRIPULACION();
                        obj_TMAE_TRIPULACION.ID_TRIPULACION = 0;
                        obj_TMAE_TRIPULACION.XID_TRIPULACION = CShrapEncryption.EncryptString(dr["ID_TIPO_TRIPULACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TRIPULACION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TRIPULACION.SIGLA = dr["SIGLA"].ToString().Trim();
                        obj_TMAE_TRIPULACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TRIPULACION;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Tripulacion(T_MAE_TRIPULACION o_TMAE_TRIPULACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_Tripulacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TRIPULACION.XID_TRIPULACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Sigla", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TMAE_TRIPULACION.SIGLA);
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TRIPULACION.XID_TIPO_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TRIPULACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TRIPULACION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}

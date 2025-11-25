using AccesoDatos.Base;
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

namespace AccesoDatos
{
    public class T_MAE_EQUIPAMENTO_RPAS_DA: BaseConexion
    {
        public List<T_MAE_EQUIPAMENTO_RPAS> PRD_PAG_EQUIPAMENTO_RPAS(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAG_EQUIPAMENTO_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Equipamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EQUIPAMENTO_RPAS> l_MAE_EQUIPAMENTO_RPAS = new List<T_MAE_EQUIPAMENTO_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS();
                        o_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS = CShrapEncryption.EncryptString(dr["ID_EQUIPAMENTO_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_EQUIPAMENTO_RPAS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_EQUIPAMENTO_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_EQUIPAMENTO_RPAS.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                        o_MAE_EQUIPAMENTO_RPAS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_EQUIPAMENTO_RPAS.Add(o_MAE_EQUIPAMENTO_RPAS);
                    }

                    cn.Close();
                    return l_MAE_EQUIPAMENTO_RPAS;
                }
            }
        }

        public T_MAE_EQUIPAMENTO_RPAS PRD_DET_EQUIPAMENTO_RPAS(T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_DET_EQUIPAMENTO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Equipamento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Equipamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_EQUIPAMENTO_RPAS obj_MAE_EQUIPAMENTO_RPAS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS();
                        obj_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS = CShrapEncryption.EncryptString(dr["ID_EQUIPAMENTO_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_MAE_EQUIPAMENTO_RPAS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_MAE_EQUIPAMENTO_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_MAE_EQUIPAMENTO_RPAS.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_MAE_EQUIPAMENTO_RPAS;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_EQUIPAMENTO_RPAS(T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_INSERTA_EQUIPAMENTO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_EQUIPAMENTO_RPAS.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_ACTUALIZA_EQUIPAMENTO_RPAS(T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_ACTUALIZA_EQUIPAMENTO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Equipamento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_EQUIPAMENTO_RPAS.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_EQUIPAMENTO_RPAS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}

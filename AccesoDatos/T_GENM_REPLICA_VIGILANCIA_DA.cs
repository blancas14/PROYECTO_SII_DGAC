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
    public class T_GENM_REPLICA_VIGILANCIA_DA : BaseConexion
    {
        public List<T_GENM_REPLICA_VIGILANCIA> prd_sel_pag_replica_pv(int objAnio, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_replica_pv", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = objAnio;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPLICA_VIGILANCIA> l_GENM_REPLICA_VIGILANCIA = new List<T_GENM_REPLICA_VIGILANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPLICA_VIGILANCIA o_TGENM_REPLICA_VIGILANCIA = new T_GENM_REPLICA_VIGILANCIA();
                        o_TGENM_REPLICA_VIGILANCIA.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_TGENM_REPLICA_VIGILANCIA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_REPLICA_VIGILANCIA.DESC_ANO = dr["ANO"].ToString().Trim();
                        o_TGENM_REPLICA_VIGILANCIA.DESC_CT = dr["CT"].ToString().Trim();
                        o_TGENM_REPLICA_VIGILANCIA.FLG_SITUACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SITUACION"].ToString().Trim()));
                        o_TGENM_REPLICA_VIGILANCIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_GENM_REPLICA_VIGILANCIA.Add(o_TGENM_REPLICA_VIGILANCIA);
                    }

                    cn.Close();
                    return l_GENM_REPLICA_VIGILANCIA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_replica_pv(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_replica_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = oReplica.ID_ANO;
                    cmd.Parameters.Add("In_CT", OracleDbType.Int32, ParameterDirection.Input).Value = oReplica.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oReplica.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oReplica.FEC_REG;
                    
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

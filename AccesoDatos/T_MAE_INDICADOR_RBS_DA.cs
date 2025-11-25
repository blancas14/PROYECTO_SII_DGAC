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
    public class T_MAE_INDICADOR_RBS_DA : BaseConexion
    {
        public List<T_MAE_INDICADOR_RBS> prd_select_indicador_rbs(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_select_indicador_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_INDICADOR_RBS> l_Data = new List<T_MAE_INDICADOR_RBS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INDICADOR_RBS o_Data = new T_MAE_INDICADOR_RBS();
                        o_Data.XID_INDICADOR_RBS = CShrapEncryption.EncryptString(dr["ID_INDICADOR_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Data.Add(o_Data);
                    }

                    return l_Data;
                }
            }
        }
    }
}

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
    public class T_MAE_CAUSA_FALLO_IDS_DA : BaseConexion
    {
        public List<T_MAE_CAUSA_FALLO_IDS> prd_lista_causa_ids()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_lista_causa_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ids", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CAUSA_FALLO_IDS> l_MAE_CAUSA_FALLO_IDS = new List<T_MAE_CAUSA_FALLO_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CAUSA_FALLO_IDS o_MAE_CAUSA_FALLO_IDS = new T_MAE_CAUSA_FALLO_IDS();
                        o_MAE_CAUSA_FALLO_IDS.ID_CAUSA_FALLO_IDS = Convert.ToInt32(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim());
                        o_MAE_CAUSA_FALLO_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_CAUSA_FALLO_IDS.XID_CAUSA_FALLO_IDS = CShrapEncryption.EncryptString(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_CAUSA_FALLO_IDS.Add(o_MAE_CAUSA_FALLO_IDS);
                    }

                    cn.Close();
                    return l_MAE_CAUSA_FALLO_IDS;
                }
            }
        }

    }
}

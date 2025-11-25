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
    public class T_MAE_USO_DA : BaseConexion
    {
        public List<T_MAE_USO> prd_select_uso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_USO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_USO> l_t_Mae_Uso = new List<T_MAE_USO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_USO o_MAE_USO = new T_MAE_USO();
                        o_MAE_USO.ID_USO = Convert.ToInt32(dr["ID_USO"].ToString().Trim());
                        o_MAE_USO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_USO.XID_USO = CShrapEncryption.EncryptString(dr["ID_USO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        l_t_Mae_Uso.Add(o_MAE_USO);
                    }

                    cn.Close();
                    return l_t_Mae_Uso;

                }
            }
        }
    }
}

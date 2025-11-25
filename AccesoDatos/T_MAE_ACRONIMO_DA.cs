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
    public class T_MAE_ACRONIMO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*PERMITE LISTAR LOS ACRONIMOS*/
        public List<T_MAE_ACRONIMO> prd_select_acronimo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_acronimo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Acronimo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ACRONIMO> l_MAE_ACRONIMO = new List<T_MAE_ACRONIMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACRONIMO o_TMAE_ACRONIMO = new T_MAE_ACRONIMO();
                        o_TMAE_ACRONIMO.ID_ACRONIMO = DataUtil.ObjectToIntTryParse(dr["ID_ACRONIMO"]);
                        o_TMAE_ACRONIMO.XID_ACRONIMO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ACRONIMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ACRONIMO.Add(o_TMAE_ACRONIMO);
                    }

                    cn.Close();
                    return l_MAE_ACRONIMO;
                }
            }
        }

    }
}

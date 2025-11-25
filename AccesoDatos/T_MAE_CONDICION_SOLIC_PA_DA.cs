using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_CONDICION_SOLIC_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_CONDICION_SOLIC_PA> prd_select_condi_sol_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_condi_sol_pa", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Condi_Sol_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CONDICION_SOLIC_PA> l_Mae_Condicion_Solic_PA = new List<T_MAE_CONDICION_SOLIC_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONDICION_SOLIC_PA o_Mae_Condicion_Solic_PA = new T_MAE_CONDICION_SOLIC_PA();
                        o_Mae_Condicion_Solic_PA.XCONDICION_SOLIC_PA = CShrapEncryption.EncryptString(dr["ID_CONDICION_SOLIC_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Mae_Condicion_Solic_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Mae_Condicion_Solic_PA.Add(o_Mae_Condicion_Solic_PA);
                    }

                    cn.Close();
                    return l_Mae_Condicion_Solic_PA;
                }
            }
        }
    }
}

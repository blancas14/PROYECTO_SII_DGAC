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
    public class T_MAE_SEMANA_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar las semanas*/
        public List<T_MAE_SEMANA_DS> prd_select_semana_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_semana_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Semana_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SEMANA_DS> l_MAE_ANO = new List<T_MAE_SEMANA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SEMANA_DS o_TMAE_ANO = new T_MAE_SEMANA_DS();
                        o_TMAE_ANO.XSEMANA_DS = CShrapEncryption.EncryptString(dr["ID_SEMANA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ANO.Add(o_TMAE_ANO);
                    }

                    cn.Close();
                    return l_MAE_ANO;
                }
            }
        }

    }
}

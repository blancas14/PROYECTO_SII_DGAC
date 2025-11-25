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
    public class T_MAE_TIPO_DOCU_DISCREPANCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_DOCU_DISCREPANCIA> prd_sel_tip_doc_discrepancia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tip_doc_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Tipo_Docu_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCU_DISCREPANCIA> l_MAE_TIPO_DOCU_DISCREPANCIA = new List<T_MAE_TIPO_DOCU_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCU_DISCREPANCIA o_TMAE_TIPO_DOCU_DISCREPANCIA = new T_MAE_TIPO_DOCU_DISCREPANCIA();
                        o_TMAE_TIPO_DOCU_DISCREPANCIA.ID_TIPO_DOCU_DISCREPANCIA = Convert.ToInt32(dr["ID_TIPO_DOCU_DISCREPANCIA"].ToString().Trim());
                        o_TMAE_TIPO_DOCU_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCU_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOCU_DISCREPANCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCU_DISCREPANCIA.Add(o_TMAE_TIPO_DOCU_DISCREPANCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCU_DISCREPANCIA;
                }
            }
        }

    }
}

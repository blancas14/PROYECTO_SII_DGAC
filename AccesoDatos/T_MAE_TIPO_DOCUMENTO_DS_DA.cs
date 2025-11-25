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
    public class T_MAE_TIPO_DOCUMENTO_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_DOCUMENTO_DS> prd_sel_tip_doc_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tip_doc_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Tipo_Docu_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO_DS> l_MAE_TIPO_DOCUMENTO_DS = new List<T_MAE_TIPO_DOCUMENTO_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO_DS o_TMAE_TIPO_DOCUMENTO_DS = new T_MAE_TIPO_DOCUMENTO_DS();
                        o_TMAE_TIPO_DOCUMENTO_DS.ID_TIPO_DOCUMENTO_DS = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim());
                        o_TMAE_TIPO_DOCUMENTO_DS.XID_TIPO_DOCUMENTO_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOCUMENTO_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCUMENTO_DS.Add(o_TMAE_TIPO_DOCUMENTO_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO_DS;
                }
            }
        }
    }
}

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
    public class T_MAE_ACC_EXTRANJERA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_ACC_EXTRANJERA> prd_select_acc_extranjera()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_acc_extranjera", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Acc_Extranjera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ACC_EXTRANJERA> l_TMAE_ACC_EXTRANJERA = new List<T_MAE_ACC_EXTRANJERA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACC_EXTRANJERA o_TMAE_ACC_EXTRANJERA = new T_MAE_ACC_EXTRANJERA();
                        o_TMAE_ACC_EXTRANJERA.XID_ACC_EXTRANJERA = CShrapEncryption.EncryptString(dr["ID_ACC_EXTRANJERA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ACC_EXTRANJERA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_ACC_EXTRANJERA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_TMAE_ACC_EXTRANJERA.Add(o_TMAE_ACC_EXTRANJERA);
                    }

                    cn.Close();
                    return l_TMAE_ACC_EXTRANJERA;
                }
            }
        }
    }
}

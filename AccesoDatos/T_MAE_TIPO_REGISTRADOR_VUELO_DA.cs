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
    public class T_MAE_TIPO_REGISTRADOR_VUELO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_REGISTRADOR_VUELO> prd_select_tipo_reg_vuelo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tipo_reg_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Reg_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_REGISTRADOR_VUELO> l_MAE_TIPO_REGISTRADOR_VUELO = new List<T_MAE_TIPO_REGISTRADOR_VUELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_REGISTRADOR_VUELO o_TMAE_TIPO_REGISTRADOR_VUELO = new T_MAE_TIPO_REGISTRADOR_VUELO();
                        o_TMAE_TIPO_REGISTRADOR_VUELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_REGISTRADOR_VUELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_REGISTRADOR_VUELO.XID_TIPO_REGISTRADOR_VUELO = CShrapEncryption.EncryptString(dr["ID_TIPO_REGISTRADOR_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_REGISTRADOR_VUELO.Add(o_TMAE_TIPO_REGISTRADOR_VUELO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_REGISTRADOR_VUELO;
                }
            }
        }

    }
}

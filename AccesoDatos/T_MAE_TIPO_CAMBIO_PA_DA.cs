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
    public class T_MAE_TIPO_CAMBIO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_CAMBIO_PA> prd_select_tipo_cambio()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tipo_cambio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Tipo_Cambio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CAMBIO_PA> l_T_MAE_TIPO_CAMBIO = new List<T_MAE_TIPO_CAMBIO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CAMBIO_PA o_T_MAE_TIPO_CAMBIO = new T_MAE_TIPO_CAMBIO_PA();
                        o_T_MAE_TIPO_CAMBIO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        //o_T_MAE_TIPO_CAMBIO.XTIPOCAMBIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_CAMBIO.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        l_T_MAE_TIPO_CAMBIO.Add(o_T_MAE_TIPO_CAMBIO);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_CAMBIO;
                }
            }
        }

    }
}

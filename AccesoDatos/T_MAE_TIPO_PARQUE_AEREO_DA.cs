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
    public class T_MAE_TIPO_PARQUE_AEREO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_PARQUE_AEREO> prd_select_tipo_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tipo_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Tipo_Parque_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PARQUE_AEREO> l_GENM_TIPO_PARQUE_AEREO = new List<T_MAE_TIPO_PARQUE_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PARQUE_AEREO o_TMAE_TIPO_PARQUE_AEREO = new T_MAE_TIPO_PARQUE_AEREO();
                        o_TMAE_TIPO_PARQUE_AEREO.ID_TIPO_PARQUE_AEREO = 0;
                        o_TMAE_TIPO_PARQUE_AEREO.XID_TIPO_PARQUE_AEREO = CShrapEncryption.EncryptString(dr["ID_TIPO_PARQUE_AEREO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_PARQUE_AEREO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_PARQUE_AEREO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_GENM_TIPO_PARQUE_AEREO.Add(o_TMAE_TIPO_PARQUE_AEREO);
                    }


                    cn.Close();
                    return l_GENM_TIPO_PARQUE_AEREO;

                }
            }
        }

    }
}

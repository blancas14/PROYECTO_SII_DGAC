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
    public class T_MAE_MODELO_AERON_PA_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_MODELO_AERON_PA_LIC> prd_sel_modelo_aeroanve_lic()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_modelo_aeroanve_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Modelo_Tipo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_AERON_PA_LIC> l_MAE_MODELO_AERONAVE_LIC = new List<T_MAE_MODELO_AERON_PA_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_AERON_PA_LIC o_TMAE_MODELO_AERONAVE_LIC = new T_MAE_MODELO_AERON_PA_LIC();
                        o_TMAE_MODELO_AERONAVE_LIC.XID_MODELO_AERON_PA_LIC = CShrapEncryption.EncryptString(dr["ID_MODELO_AERON_PA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELO_AERONAVE_LIC.DESCRIPCION = dr["DESC_MODELO_TIPO_AERONAVE"].ToString().Trim();
                        o_TMAE_MODELO_AERONAVE_LIC.ID_MODELO_PA_LIC = Convert.ToInt32(dr["ID_MODELO_AERON_PA_LIC"].ToString().Trim());
                        l_MAE_MODELO_AERONAVE_LIC.Add(o_TMAE_MODELO_AERONAVE_LIC);
                    }

                    cn.Close();
                    return l_MAE_MODELO_AERONAVE_LIC;
                }
            }
        }

    }
}

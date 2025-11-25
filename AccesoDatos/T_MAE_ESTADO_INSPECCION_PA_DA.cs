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
    public class T_MAE_ESTADO_INSPECCION_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar el estado de inspección*/
        public List<T_MAE_ESTADO_INSPECCION_PA> prd_select_est_inspec_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_est_inspec_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estadoinspeccionpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_INSPECCION_PA> l_MAE_ESTADOINSPECCIONPA = new List<T_MAE_ESTADO_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_INSPECCION_PA o_TMAE_ESTADOINSPECCIONPA = new T_MAE_ESTADO_INSPECCION_PA();
                        o_TMAE_ESTADOINSPECCIONPA.XESTADOINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ESTADO_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADOINSPECCIONPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADOINSPECCIONPA.Add(o_TMAE_ESTADOINSPECCIONPA);
                    }

                    cn.Close();
                    return l_MAE_ESTADOINSPECCIONPA;
                }
            }
        }

    }
}

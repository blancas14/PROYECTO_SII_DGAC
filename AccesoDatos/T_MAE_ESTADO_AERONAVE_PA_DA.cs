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
    public class T_MAE_ESTADO_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite listar el estado de la aeronave*/
        public List<T_MAE_ESTADO_AERONAVE_PA> prd_select_estado_aeronave_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_est_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estadoaeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_AERONAVE_PA> l_MAE_ESTADO_AERONAVE_PA = new List<T_MAE_ESTADO_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_AERONAVE_PA o_TMAE_ESTADOAERONAVEPA = new T_MAE_ESTADO_AERONAVE_PA();
                        o_TMAE_ESTADOAERONAVEPA.XESTADOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_AERONAVE_PA.Add(o_TMAE_ESTADOAERONAVEPA);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_AERONAVE_PA;
                }
            }
        }


    }
}

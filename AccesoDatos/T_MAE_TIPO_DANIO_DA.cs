using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_TIPO_DANIO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_DANIO> prd_lista_TIpoDanio()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_lista_TIpoDanio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TipoDanio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DANIO> l_MAE_TIPO_DANIO = new List<T_MAE_TIPO_DANIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DANIO o_MAE_TIPO_DANIO = new T_MAE_TIPO_DANIO();
                        o_MAE_TIPO_DANIO.ID_TIPO_DANIO = dr["ID_TIPO_DANIO"].ToString().Trim();
                        o_MAE_TIPO_DANIO.DESC_DANIO = dr["DESC_DANIO"].ToString().Trim();
                        l_MAE_TIPO_DANIO.Add(o_MAE_TIPO_DANIO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DANIO;
                }
            }
        }
    }
}

using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class T_MAE_SITUACION_CIAA_DA : BaseConexion
    {
        public List<T_MAE_SITUACION_CIAA> prd_select_situacion_ciaa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_select_situacion_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SITUACION_CIAA> l_MAE_SITUACION = new List<T_MAE_SITUACION_CIAA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SITUACION_CIAA o_TMAE_SITUACION = new T_MAE_SITUACION_CIAA();
                        o_TMAE_SITUACION.ID_SITUACION_CIAA = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_CIAA"]);
                        o_TMAE_SITUACION.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_SITUACION.Add(o_TMAE_SITUACION);
                    }

                    cn.Close();
                    return l_MAE_SITUACION;

                }
            }
        }
    }
}

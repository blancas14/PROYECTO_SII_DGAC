using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class T_MAE_DIFICULTAD_OACI_DA : BaseConexion
    {
        public List<T_MAE_DIFICULTAD_OACI> prd_get_dificultad_oaci()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_get_dificultad_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_DIFICULTAD_OACI> l_MAE_DIFICULTAD = new List<T_MAE_DIFICULTAD_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DIFICULTAD_OACI o_MAE_SITUACION_IDS = new T_MAE_DIFICULTAD_OACI();
                        o_MAE_SITUACION_IDS.ID_DIFICULTAD_OACI = Convert.ToInt32(dr["ID_DIFICULTAD_OACI"].ToString().Trim());
                        o_MAE_SITUACION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_DIFICULTAD.Add(o_MAE_SITUACION_IDS);
                    }

                    cn.Close();
                    return l_MAE_DIFICULTAD;
                }
            }
        }
    }
}

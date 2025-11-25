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
    public class T_MAE_MATERIA_AVSEC_DA : BaseConexion
    {
        public List<T_MAE_MATERIA_AVSEC> prd_lista_materia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICADO_INSTRUCTOR.prd_lista_materia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MATERIA_AVSEC> l_Materia = new List<T_MAE_MATERIA_AVSEC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MATERIA_AVSEC o_Materia = new T_MAE_MATERIA_AVSEC();
                        o_Materia.ID_MATERIA_AVSEC = Convert.ToInt32(dr["ID_MATERIA_AVSEC"]);
                        o_Materia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Materia.Add(o_Materia);
                    }

                    cn.Close();
                    return l_Materia;
                }
            }
        }
    }
}

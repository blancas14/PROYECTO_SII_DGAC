using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TITULARIDAD_DA : BaseConexion
    {
        public List<T_MAE_TITULARIDAD> prd_select_titularidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_TITULARIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TITULARIDAD> l_t_Mae_Titularidad = new List<T_MAE_TITULARIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULARIDAD o_MAE_TITULARIDAD = new T_MAE_TITULARIDAD();
                        o_MAE_TITULARIDAD.ID_TITULARIDAD = Convert.ToInt32(dr["ID_TITULARIDAD"].ToString().Trim());
                        o_MAE_TITULARIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TITULARIDAD.XID_TITULARIDAD = CShrapEncryption.EncryptString(dr["ID_TITULARIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_t_Mae_Titularidad.Add(o_MAE_TITULARIDAD);
                    }

                    cn.Close();
                    return l_t_Mae_Titularidad;

                }
            }
        }
    }
}

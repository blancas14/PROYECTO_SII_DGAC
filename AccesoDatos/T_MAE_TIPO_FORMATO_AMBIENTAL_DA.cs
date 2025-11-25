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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_FORMATO_AMBIENTAL_DA : BaseConexion
    {
        public List<T_MAE_TIPO_FORMATO_AMBIENTAL> prd_get_tipo_formato()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_get_tipo_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_FORMATO_AMBIENTAL> l_Tipo_Formato = new List<T_MAE_TIPO_FORMATO_AMBIENTAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_FORMATO_AMBIENTAL obj_Tipo_Formato = new T_MAE_TIPO_FORMATO_AMBIENTAL();
                        obj_Tipo_Formato.ID_TIPO_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_FORMATO_AMBIENTAL"]);
                        obj_Tipo_Formato.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Tipo_Formato.Add(obj_Tipo_Formato);
                    }

                    cn.Close();
                    return l_Tipo_Formato;
                }
            }
        }
    }
}

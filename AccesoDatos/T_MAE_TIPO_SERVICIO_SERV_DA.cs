using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_TIPO_SERVICIO_SERV_DA : BaseConexion
    {
        public List<T_MAE_TIPO_SERVICIO_SERV> prd_select_tipo_servicio_serv()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_tipo_servicio_serv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_SERVICIO_SERV> T_Mae_Lista = new List<T_MAE_TIPO_SERVICIO_SERV>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SERVICIO_SERV o_T_Mae_Lista = new T_MAE_TIPO_SERVICIO_SERV();
                        o_T_Mae_Lista.ID_TIPO_SERVICIO_SERV = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_SERV"]);
                        o_T_Mae_Lista.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
    }
}

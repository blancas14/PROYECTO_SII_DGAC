using AccesoDatos.Base;
using Entidades.Helpers;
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
    public class T_MAE_TIPO_TRAMITE_LICENCIA_DA: BaseConexion
    {
        public List<T_MAE_TIPO_TRAMITE_LICENCIA> prd_Select_Tipo_Tramite_Licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_SELECT_TIPO_ARCHIVO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Tramite_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_TRAMITE_LICENCIA> l_Mae_Tipo_Tramite_Licencia = new List<T_MAE_TIPO_TRAMITE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_TRAMITE_LICENCIA o_Mae_Tipo_Tramite_Licencia = new T_MAE_TIPO_TRAMITE_LICENCIA();
                        o_Mae_Tipo_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA = DataUtil.ObjectToInt(dr["ID_TIPO_TRAMITE_LICENCIA"]);
                        o_Mae_Tipo_Tramite_Licencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Tramite_Licencia.Add(o_Mae_Tipo_Tramite_Licencia);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Tramite_Licencia;
                }
            }
        }
    }
}

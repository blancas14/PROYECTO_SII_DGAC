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
    public class T_MAE_TIPIFICACION_DA : BaseConexion
    {
        public List<T_MAE_TIPIFICACION> prd_select_tipificacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_select_tipificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPIFICACION> l_Tipificacion = new List<T_MAE_TIPIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPIFICACION obj_Tipificacion = new T_MAE_TIPIFICACION();
                        obj_Tipificacion.ID_TIPIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPIFICACION"]);
                        obj_Tipificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_Tipificacion.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        l_Tipificacion.Add(obj_Tipificacion);
                    }

                    cn.Close();
                    return l_Tipificacion;
                }
            }
        }
    }
}

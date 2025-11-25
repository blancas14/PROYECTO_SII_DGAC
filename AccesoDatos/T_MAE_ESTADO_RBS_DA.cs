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
    public class T_MAE_ESTADO_RBS_DA :BaseConexion
    {
        public List<T_MAE_ESTADO_RBS> prd_get_estado_rbs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_get_estado_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_RBS> l_MAE_ESTADO_RBS = new List<T_MAE_ESTADO_RBS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_RBS o_T_MAE_ESTADO = new T_MAE_ESTADO_RBS();                        
                        o_T_MAE_ESTADO.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_T_MAE_ESTADO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_ESTADO_RBS.Add(o_T_MAE_ESTADO);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_RBS;
                }
            }
        }
    }
}

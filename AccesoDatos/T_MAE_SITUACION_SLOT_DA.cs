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
    public class T_MAE_SITUACION_SLOT_DA : BaseConexion
    {
        public List<T_MAE_SITUACION_SLOT> prd_select_situacion_slot()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_situacion_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SITUACION_SLOT> T_Mae_Lista = new List<T_MAE_SITUACION_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SITUACION_SLOT o_T_Mae_Lista = new T_MAE_SITUACION_SLOT();
                        o_T_Mae_Lista.ID_SITUACION_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(DataUtil.ObjectToStringTryParse(dr["FLG_FINALIZADO"])));
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
    }
}

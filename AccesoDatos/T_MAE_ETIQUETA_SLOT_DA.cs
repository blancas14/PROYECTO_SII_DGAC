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

namespace AccesoDatos
{
    public class T_MAE_ETIQUETA_SLOT_DA : BaseConexion
    {
        public List<T_MAE_ETIQUETA_SLOT> prd_select_etiqueta_slot()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_etiqueta_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ETIQUETA_SLOT> T_Mae_Lista = new List<T_MAE_ETIQUETA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ETIQUETA_SLOT o_T_Mae_Lista = new T_MAE_ETIQUETA_SLOT();
                        o_T_Mae_Lista.ID_ETIQUETA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_ETIQUETA_SLOT"]);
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

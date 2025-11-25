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
    public class T_MAE_TIPO_EVALUADOR_PVE_DA : BaseConexion
    {
        public List<T_MAE_TIPO_EVALUADOR_PVE> prd_Select_Tipo_Evaluador_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SELECT_TIPO_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Evaluador_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EVALUADOR_PVE> l_Mae_Tipo_Evaluador_Pve = new List<T_MAE_TIPO_EVALUADOR_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EVALUADOR_PVE o_Mae_Tipo_Evaluador_Pve = new T_MAE_TIPO_EVALUADOR_PVE();
                        o_Mae_Tipo_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EVALUADOR_PVE"]);
                        o_Mae_Tipo_Evaluador_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Evaluador_Pve.Add(o_Mae_Tipo_Evaluador_Pve);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Evaluador_Pve;
                }
            }
        }
    }
}

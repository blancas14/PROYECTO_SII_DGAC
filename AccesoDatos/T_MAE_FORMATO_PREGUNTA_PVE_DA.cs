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
    public class T_MAE_FORMATO_PREGUNTA_PVE_DA: BaseConexion
    {
        public List<T_MAE_FORMATO_PREGUNTA_PVE> prd_Select_Formato_Pregunta_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_FORMATO_PREG_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Formato_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FORMATO_PREGUNTA_PVE> l_Mae_Formato_Pregunta_Pve = new List<T_MAE_FORMATO_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FORMATO_PREGUNTA_PVE o_Mae_Formato_Pregunta_Pve = new T_MAE_FORMATO_PREGUNTA_PVE();
                        o_Mae_Formato_Pregunta_Pve.ID_FORMATO_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_FORMATO_PREGUNTA_PVE"]);
                        o_Mae_Formato_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Formato_Pregunta_Pve.Add(o_Mae_Formato_Pregunta_Pve);
                    }

                    cn.Close();

                    return l_Mae_Formato_Pregunta_Pve;
                }
            }
        }
    }
}

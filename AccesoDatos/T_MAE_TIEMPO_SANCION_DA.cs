using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIEMPO_SANCION_DA : BaseConexion
    {

        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de ojo*/

        public List<T_MAE_TIEMPO_SANCION> prd_sel_pag_tiempo_sancion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_tiempo_sancion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tiempo_Sancion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIEMPO_SANCION> l_MAE_TIEMPO_SANCION = new List<T_MAE_TIEMPO_SANCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIEMPO_SANCION o_T_MAE_TIEMPO_SANCION = new T_MAE_TIEMPO_SANCION();
                        o_T_MAE_TIEMPO_SANCION.XID_TIEMPO_SANCION = CShrapEncryption.EncryptString(dr["ID_TIEMPO_SANCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIEMPO_SANCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIEMPO_SANCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIEMPO_SANCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIEMPO_SANCION.Add(o_T_MAE_TIEMPO_SANCION);
                    }

                    cn.Close();
                    return l_MAE_TIEMPO_SANCION;
                }
            }
        }

    }
}

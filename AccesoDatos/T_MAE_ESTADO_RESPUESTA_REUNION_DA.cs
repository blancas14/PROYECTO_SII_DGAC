using AccesoDatos.Base;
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
    public class T_MAE_ESTADO_RESPUESTA_REUNION_DA : BaseConexion
    {
        public List<T_MAE_ESTADO_RESPUESTA_REUNION> prd_sel_pag_EstadoRespuesta(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_sel_pag_EstadoRespuesta", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_color_estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_RESPUESTA_REUNION> l_MAE_ESTADO_RESPUESTA_REUNION = new List<T_MAE_ESTADO_RESPUESTA_REUNION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_RESPUESTA_REUNION o_T_MAE_ESTADO_RESPUESTA_REUNION = new T_MAE_ESTADO_RESPUESTA_REUNION();
                        o_T_MAE_ESTADO_RESPUESTA_REUNION.XID_ESTADO_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_ESTADO_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESTADO_RESPUESTA_REUNION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ESTADO_RESPUESTA_REUNION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_ESTADO_RESPUESTA_REUNION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_RESPUESTA_REUNION.Add(o_T_MAE_ESTADO_RESPUESTA_REUNION);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_RESPUESTA_REUNION;
                }
            }
        }
    }
}

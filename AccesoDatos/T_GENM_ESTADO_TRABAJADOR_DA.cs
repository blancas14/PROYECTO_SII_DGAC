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
    public class T_GENM_ESTADO_TRABAJADOR_DA : BaseConexion
    {
        public List<T_GENM_ESTADO_TRABAJADOR> PRD_PAG_ESTADO_TRABAJADOR(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_ESTADO_TRABAJADOR", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ESTADO_TRABAJADOR> l_GENM_ESTADO_TRABAJADOR = new List<T_GENM_ESTADO_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ESTADO_TRABAJADOR o_GENM_ESTADO_TRABAJADOR = new T_GENM_ESTADO_TRABAJADOR();
                        o_GENM_ESTADO_TRABAJADOR.XID_ESTADO_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_ESTADO_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ESTADO_TRABAJADOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_ESTADO_TRABAJADOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_ESTADO_TRABAJADOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ESTADO_TRABAJADOR.Add(o_GENM_ESTADO_TRABAJADOR);
                    }

                    cn.Close();
                    return l_GENM_ESTADO_TRABAJADOR;
                }
            }
        }
    }
}

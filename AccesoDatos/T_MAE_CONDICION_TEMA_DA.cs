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
    public class T_MAE_CONDICION_TEMA_DA : BaseConexion
    {
        public List<T_MAE_CONDICION_TEMA> PRD_SEL_PAG_CONDICION_TEMA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEL_PAG_CONDICION_TEMA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_CondicionTema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CONDICION_TEMA> l_MAE_CONDICION_TEMA = new List<T_MAE_CONDICION_TEMA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONDICION_TEMA o_T_MAE_CONDICION_TEMA = new T_MAE_CONDICION_TEMA();
                        o_T_MAE_CONDICION_TEMA.XID_CONDICION_TEMA = CShrapEncryption.EncryptString(dr["ID_CONDICION_TEMA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_CONDICION_TEMA.ID_CONDICION_TEMA = DataUtil.ObjectToInt32(dr["ID_CONDICION_TEMA"]);
                        o_T_MAE_CONDICION_TEMA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_CONDICION_TEMA.OBJETIVO = dr["OBJETIVO"].ToString().Trim();
                        o_T_MAE_CONDICION_TEMA.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_MAE_CONDICION_TEMA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_CONDICION_TEMA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_CONDICION_TEMA.Add(o_T_MAE_CONDICION_TEMA);
                    }

                    cn.Close();
                    return l_MAE_CONDICION_TEMA;
                }
            }
        }
    }
}

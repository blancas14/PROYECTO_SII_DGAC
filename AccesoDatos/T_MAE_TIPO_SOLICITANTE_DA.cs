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
    public class T_MAE_TIPO_SOLICITANTE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_SOLICITANTE> prd_sel_pag_Tipo_solicitante(string descripcion, int NumPag = 1 , int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            { 
                using (OracleCommand cmd = new OracleCommand ("PCK_JUNTA_INFRACCIONES.prd_sel_pag_tipo_solicitante" ,cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType=CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_SOLICITANTE> l_MAE_TIPO_SOLICITANTE = new List<T_MAE_TIPO_SOLICITANTE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SOLICITANTE o_TMAE_TIPO_SOLICITANTE = new T_MAE_TIPO_SOLICITANTE();
                        o_TMAE_TIPO_SOLICITANTE.XID_TIPO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_TIPO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_SOLICITANTE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_SOLICITANTE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_SOLICITANTE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_SOLICITANTE.Add(o_TMAE_TIPO_SOLICITANTE);
                    }

                    cn.Close();

                    return l_MAE_TIPO_SOLICITANTE;
                }
            }
        }
    }
}

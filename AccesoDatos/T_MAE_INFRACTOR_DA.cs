using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_INFRACTOR_DA : BaseConexion
    {
        public List<T_MAE_INFRACTOR> prd_select_infractor(string id_provincia, string flg_aprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_infractor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_provincia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_flg_aprobadoi", OracleDbType.Char, ParameterDirection.Input).Value = flg_aprobado.Trim();
                    cmd.Parameters.Add("Out_Cur_Infractor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_INFRACTOR> l_MAE_INFRACTOR = new List<T_MAE_INFRACTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INFRACTOR o_TMAE_INFRACTOR = new T_MAE_INFRACTOR();
                        o_TMAE_INFRACTOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_INFRACTOR.ID_INFRACTOR = Convert.ToInt32(dr["ID_INFRACTOR"].ToString().Trim());

                        l_MAE_INFRACTOR.Add(o_TMAE_INFRACTOR);
                    }

                    cn.Close();
                    return l_MAE_INFRACTOR;
                }
            }
        }
    }
}

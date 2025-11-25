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
    public class T_MAE_TIPO_SUSTENTO_DA : BaseConexion
    {
        
        public List<T_MAE_TIPO_SUSTENTO> prd_select_tipo_sustento_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_tipo_sustento_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Sustento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_SUSTENTO> l_MAE_TIPO_SUSTENTO = new List<T_MAE_TIPO_SUSTENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SUSTENTO o_TMAETIPOSUSTENTO = new T_MAE_TIPO_SUSTENTO();
                        o_TMAETIPOSUSTENTO.ID_TIPO_SUSTENTO = Convert.ToInt32((dr["ID_TIPO_SUSTENTO"].ToString().Trim()));
                        o_TMAETIPOSUSTENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAETIPOSUSTENTO.XID_TIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_SUSTENTO.Add(o_TMAETIPOSUSTENTO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_SUSTENTO;
                }
            }
        }

    }
}

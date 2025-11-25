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
    public class T_MAE_TIPO_ACCIDENTE_DA : BaseConexion
    {
        public List<T_MAE_TIPO_ACCIDENTE> prd_lista_TipoAccidente()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tipo_accidente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TipoAccidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACCIDENTE> l_MAE_TIPO_ACCIDENTE = new List<T_MAE_TIPO_ACCIDENTE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACCIDENTE o_T_MAE_TIPO_ACCIDENTE = new T_MAE_TIPO_ACCIDENTE();
                        o_T_MAE_TIPO_ACCIDENTE.DESC_ACCIDENTE = dr["DESC_ACCIDENTE"].ToString().Trim();
                        o_T_MAE_TIPO_ACCIDENTE.XID_TIPO_ACCIDENTE = CShrapEncryption.EncryptString(dr["ID_TIPO_ACCIDENTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_ACCIDENTE.Add(o_T_MAE_TIPO_ACCIDENTE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ACCIDENTE;
                }
            }
        }
    }
}

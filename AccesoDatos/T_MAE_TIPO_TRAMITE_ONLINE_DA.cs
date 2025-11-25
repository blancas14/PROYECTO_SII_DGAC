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
    public class T_MAE_TIPO_TRAMITE_ONLINE_DA : BaseConexion
    {
        public List<T_MAE_TIPO_TRAMITE_ONLINE> Prd_SelPag_TipoTramite()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.Prd_Lista_TipoTramiteOnline", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TipoTramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_TRAMITE_ONLINE> l_MAE_TIPO_TRAMITE_ONLINE = new List<T_MAE_TIPO_TRAMITE_ONLINE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_TRAMITE_ONLINE o_T_MAE_TIPO_TRAMITE_ONLINE = new T_MAE_TIPO_TRAMITE_ONLINE();
                        o_T_MAE_TIPO_TRAMITE_ONLINE.XID_TIPO_TRAMITE_ONLINE = CShrapEncryption.EncryptString(dr["ID_TIPO_TRAMITE_ONLINE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_TRAMITE_ONLINE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_TRAMITE_ONLINE.Add(o_T_MAE_TIPO_TRAMITE_ONLINE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_TRAMITE_ONLINE;
                }
            }
        }
    }
}

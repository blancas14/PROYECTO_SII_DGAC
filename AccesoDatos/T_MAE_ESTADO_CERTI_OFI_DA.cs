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
    public class T_MAE_ESTADO_CERTI_OFI_DA : BaseConexion
    {
        public List<T_MAE_ESTADO_CERTI_OFI> prd_Select_Estado_Certi_Ofi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_ESTADO_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_CERTI_OFI> l_Mae_Estado_Certi_Ofi = new List<T_MAE_ESTADO_CERTI_OFI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_CERTI_OFI o_Mae_Estado_Certi_Ofi = new T_MAE_ESTADO_CERTI_OFI();
                        o_Mae_Estado_Certi_Ofi.XID_ESTADO_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTADO_CERTI_OFI"]), VariablesWeb.AuthKey);
                        o_Mae_Estado_Certi_Ofi.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Estado_Certi_Ofi.Add(o_Mae_Estado_Certi_Ofi);
                    }

                    cn.Close();
                    return l_Mae_Estado_Certi_Ofi;
                }
            }
        }
    }
}

using AccesoDatos.Base;
using Entidades.Helpers;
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
    public class T_MAE_RAP_CERTI_OFI_DA : BaseConexion
    {
        public List<T_MAE_RAP_CERTI_OFI> prd_Select_Rap_Certi_Ofi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_RAP_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Rap_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_RAP_CERTI_OFI> lMaeRapCertiOfi = new List<T_MAE_RAP_CERTI_OFI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_RAP_CERTI_OFI oMaeRapCertiOfi = new T_MAE_RAP_CERTI_OFI();
                        oMaeRapCertiOfi.XID_RAP_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RAP_CERTI_OFI"]), VariablesWeb.AuthKey);
                        oMaeRapCertiOfi.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeRapCertiOfi.Add(oMaeRapCertiOfi);
                    }

                    cn.Close();

                    return lMaeRapCertiOfi;
                }
            }
        }
    }
}

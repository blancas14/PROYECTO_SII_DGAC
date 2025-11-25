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
    public class T_MAE_HABILITACION_EPT_DA : BaseConexion
    {
        public List<T_MAE_HABILITACION_EPT> prd_select_habilitacion_ept(string XID_RAP_CERTI_OFI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_HABILITACION_EPT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_RAP_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Habilitacion_EPT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_HABILITACION_EPT> lMaeHabilitacionEPT = new List<T_MAE_HABILITACION_EPT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_HABILITACION_EPT oMaeHabilitacionEPT = new T_MAE_HABILITACION_EPT();
                        oMaeHabilitacionEPT.XID_HABILITACION_EPT = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_HABILITACION_EPT"]), VariablesWeb.AuthKey);
                        oMaeHabilitacionEPT.XID_RAP_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RAP_CERTI_OFI"]), VariablesWeb.AuthKey);
                        oMaeHabilitacionEPT.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeHabilitacionEPT.VIGENCIA = DataUtil.ObjectToInt32(dr["VIGENCIA"]);
                        lMaeHabilitacionEPT.Add(oMaeHabilitacionEPT);
                    }

                    cn.Close();

                    return lMaeHabilitacionEPT;
                }
            }
        }
    }
}

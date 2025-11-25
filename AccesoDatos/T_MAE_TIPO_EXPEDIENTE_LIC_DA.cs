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
    public class T_MAE_TIPO_EXPEDIENTE_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_EXPEDIENTE_LIC> prd_select_tipo_expediente_lic()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_tipo_expediente_lic", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Expediente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EXPEDIENTE_LIC> l_MAE_EXPEDIENTE = new List<T_MAE_TIPO_EXPEDIENTE_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EXPEDIENTE_LIC o_T_MAE_EXPEDIENTE = new T_MAE_TIPO_EXPEDIENTE_LIC();
                        o_T_MAE_EXPEDIENTE.XID_TIPO_EXPEDIENTE_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EXPEDIENTE_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_EXPEDIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_EXPEDIENTE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_EXPEDIENTE.Add(o_T_MAE_EXPEDIENTE);
                    }

                    cn.Close();
                    return l_MAE_EXPEDIENTE;
                }
            }
        }
    }
}

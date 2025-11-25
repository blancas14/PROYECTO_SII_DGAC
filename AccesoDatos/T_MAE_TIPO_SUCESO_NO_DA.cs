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
    public class T_MAE_TIPO_SUCESO_NO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_SUCESO_NO> prd_listar_tipo_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_listar_tipo_suceso", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_SUCESO_NO> l_Mae_Tipo_Suceso = new List<T_MAE_TIPO_SUCESO_NO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SUCESO_NO o_Mae_Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO();
                        o_Mae_Tipo_Suceso.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_Mae_Tipo_Suceso.XID_TIPO_SUCESO_NO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUCESO_NO"]), VariablesWeb.AuthKey);
                        o_Mae_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Suceso.Add(o_Mae_Tipo_Suceso);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Suceso;
                }
            }
        }
    }
}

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
    public class T_MAE_TIPO_OPERACION_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_OPERACION_SUCESO> prd_select_tipo_operacion_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SEL_TIPO_OPERACION_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Operacion_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_OPERACION_SUCESO> lMaeTipoOperacionSuceso = new List<T_MAE_TIPO_OPERACION_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_OPERACION_SUCESO oMaeTipoOperacionSuceso = new T_MAE_TIPO_OPERACION_SUCESO();
                        oMaeTipoOperacionSuceso.XID_TIPO_OPERACION_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_OPERACION_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeTipoOperacionSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeTipoOperacionSuceso.Add(oMaeTipoOperacionSuceso);
                    }

                    cn.Close();

                    return lMaeTipoOperacionSuceso;
                }
            }
        }
    }
}

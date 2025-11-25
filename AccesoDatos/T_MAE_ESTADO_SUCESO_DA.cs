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
    public class T_MAE_ESTADO_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_ESTADO_SUCESO> prd_select_estado_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_ESTADO_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_SUCESO> lMaEstadoSuceso = new List<T_MAE_ESTADO_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_SUCESO oMaeEstadoSuceso = new T_MAE_ESTADO_SUCESO();
                        oMaeEstadoSuceso.XID_ESTADO_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTADO_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeEstadoSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaEstadoSuceso.Add(oMaeEstadoSuceso);
                    }

                    cn.Close();

                    return lMaEstadoSuceso;
                }
            }
        }
    }
}

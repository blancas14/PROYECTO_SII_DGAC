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
    public class T_MAE_CLASIFICACION_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_CLASIFICACION_SUCESO> prd_select_clasificacion_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SEL_CLASIFICACION_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Clasificacion_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CLASIFICACION_SUCESO> lMaeClasificacionSuceso = new List<T_MAE_CLASIFICACION_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CLASIFICACION_SUCESO oMaeClasificacionSuceso = new T_MAE_CLASIFICACION_SUCESO();
                        oMaeClasificacionSuceso.XID_CLASIFICACION_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CLASIFICACION_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeClasificacionSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeClasificacionSuceso.Add(oMaeClasificacionSuceso);
                    }

                    cn.Close();

                    return lMaeClasificacionSuceso;
                }
            }
        }
    }
}

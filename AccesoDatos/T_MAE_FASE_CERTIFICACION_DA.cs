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
    public class T_MAE_FASE_CERTIFICACION_DA : BaseConexion
    {
        public List<T_MAE_FASE_CERTIFICACION> prd_Lista_FaseCertificacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Lista_FaseCertificacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_FaseCertificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FASE_CERTIFICACION> l_MAE_FASE_CERTIFICACION = new List<T_MAE_FASE_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FASE_CERTIFICACION o_T_MAE_FASE_CERTIFICACION = new T_MAE_FASE_CERTIFICACION();
                        o_T_MAE_FASE_CERTIFICACION.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_FASE_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_FASE_CERTIFICACION.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_T_MAE_FASE_CERTIFICACION.ORDEN = DataUtil.ObjectToInt(dr["ORDEN"]);
                        o_T_MAE_FASE_CERTIFICACION.DESCRIPCION_CORTA = DataUtil.ObjectToString(dr["DESCRIPCION_CORTA"]);
                        l_MAE_FASE_CERTIFICACION.Add(o_T_MAE_FASE_CERTIFICACION);
                    }

                    cn.Close();
                    return l_MAE_FASE_CERTIFICACION;
                }
            }
        }
    }
}

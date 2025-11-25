using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_PV_ESTADO_DERIVACION_DA : BaseConexion
    {
        public List<T_MAE_PV_ESTADO_DERIVACION> Prd_Select_Estado_Derivacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_ESTADO_DERIVACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_ESTADO_DERIVACION> l_MAE_PV_ESTADO_DERIVACION = new List<T_MAE_PV_ESTADO_DERIVACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_ESTADO_DERIVACION o_MAE_PV_ESTADO_DERIVACION = new T_MAE_PV_ESTADO_DERIVACION();
                        o_MAE_PV_ESTADO_DERIVACION.ID_PV_ESTADO_DERIVACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_DERIVACION"]);
                        o_MAE_PV_ESTADO_DERIVACION.XID_PV_ESTADO_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_ESTADO_DERIVACION.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        o_MAE_PV_ESTADO_DERIVACION.DESCRIPCION_ENG = dr["DESCRIPCION_ENG"].ToString().Trim();
                        l_MAE_PV_ESTADO_DERIVACION.Add(o_MAE_PV_ESTADO_DERIVACION);
                    }

                    cn.Close();
                    return l_MAE_PV_ESTADO_DERIVACION;
                }
            }
        }
    }
}
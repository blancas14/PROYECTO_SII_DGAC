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
    public class T_MAE_PV_IDIOMA_PREVALIDACION_DA : BaseConexion
    {
        public List<T_MAE_PV_IDIOMA_PREVALIDACION> Prd_Select_Idioma_Prevalidacion_Pv()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_SELECT_IDIOMA_PREVALID_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_IDIOMA_PREVALIDACION> l_MAE_PV_IDIOMA_PREVALIDACION = new List<T_MAE_PV_IDIOMA_PREVALIDACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_IDIOMA_PREVALIDACION o_MAE_PV_IDIOMA_PREVALIDACION = new T_MAE_PV_IDIOMA_PREVALIDACION();
                        o_MAE_PV_IDIOMA_PREVALIDACION.ID_PV_IDIOMA_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_IDIOMA_PREVALIDACION"]);
                        o_MAE_PV_IDIOMA_PREVALIDACION.XID_PV_IDIOMA_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_IDIOMA_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_IDIOMA_PREVALIDACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_PV_IDIOMA_PREVALIDACION.Add(o_MAE_PV_IDIOMA_PREVALIDACION);
                    }

                    cn.Close();
                    return l_MAE_PV_IDIOMA_PREVALIDACION;
                }
            }
        }
    }
}
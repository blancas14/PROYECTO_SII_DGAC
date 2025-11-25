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
    public class T_MAE_PV_ITEM_EVALUACION_DA : BaseConexion
    {
        public List<T_MAE_PV_ITEM_EVALUACION> Prd_Select_Item_Evaluacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_ITEM_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_ITEM_EVALUACION> l_MAE_PV_ITEM_EVALUACION = new List<T_MAE_PV_ITEM_EVALUACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_ITEM_EVALUACION o_MAE_PV_ITEM_EVALUACION = new T_MAE_PV_ITEM_EVALUACION();
                        o_MAE_PV_ITEM_EVALUACION.ID_PV_ITEM_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_ITEM_EVALUACION"]);
                        o_MAE_PV_ITEM_EVALUACION.XID_PV_ITEM_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_ITEM_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_ITEM_EVALUACION.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        o_MAE_PV_ITEM_EVALUACION.DESCRIPCION_ENG = dr["DESCRIPCION_ENG"].ToString().Trim();
                        l_MAE_PV_ITEM_EVALUACION.Add(o_MAE_PV_ITEM_EVALUACION);
                    }

                    cn.Close();
                    return l_MAE_PV_ITEM_EVALUACION;
                }
            }
        }
    }
}
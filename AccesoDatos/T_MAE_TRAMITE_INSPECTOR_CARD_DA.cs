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
    public class T_MAE_TRAMITE_INSPECTOR_CARD_DA : BaseConexion
    {
        public List<T_MAE_TRAMITE_INSPECTOR_CARD> prd_Select_Tramite_Inspector_Card()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_SEL_TRAMITE_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tramite_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TRAMITE_INSPECTOR_CARD> l_Mae_Tramite_Inspector_Card = new List<T_MAE_TRAMITE_INSPECTOR_CARD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRAMITE_INSPECTOR_CARD o_Mae_Tramite_Inspector_Card = new T_MAE_TRAMITE_INSPECTOR_CARD();
                        o_Mae_Tramite_Inspector_Card.ID_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_TRAMITE_INSPECTOR_CARD"]);
                        o_Mae_Tramite_Inspector_Card.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tramite_Inspector_Card.Add(o_Mae_Tramite_Inspector_Card);
                    }

                    cn.Close();

                    return l_Mae_Tramite_Inspector_Card;
                }
            }
        }
    }
}

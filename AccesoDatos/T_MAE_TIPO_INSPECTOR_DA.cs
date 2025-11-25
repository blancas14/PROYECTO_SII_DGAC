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
    public class T_MAE_TIPO_INSPECTOR_DA : BaseConexion
    {
        public List<T_MAE_TIPO_INSPECTOR> prd_select_tipo_inspector(string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_select_tipo_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Tipo_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECTOR> l_MAE_TIPO_INSPECTOR = new List<T_MAE_TIPO_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR o_TMAE_TIPO_INSPECTOR = new T_MAE_TIPO_INSPECTOR();
                        o_TMAE_TIPO_INSPECTOR.ID_TIPO_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]);
                        o_TMAE_TIPO_INSPECTOR.DESC_TIPO_INSPECTOR = dr["DESC_TIPO_INSPECTOR"].ToString().Trim();
                        o_TMAE_TIPO_INSPECTOR.DESC_CORTA = dr["DESC_CORTA"].ToString().Trim();
                        l_MAE_TIPO_INSPECTOR.Add(o_TMAE_TIPO_INSPECTOR);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INSPECTOR;
                }
            }
        }
    }
}

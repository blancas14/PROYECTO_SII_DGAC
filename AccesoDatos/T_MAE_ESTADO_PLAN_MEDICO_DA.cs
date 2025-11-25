using AccesoDatos.Base;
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
    public class T_MAE_ESTADO_PLAN_MEDICO_DA : BaseConexion
    {
        public List<T_MAE_ESTADO_PLAN_MEDICO> prd_get_estado_plan_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_estado_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_MEDICO> l_MAE_ESTADO = new List<T_MAE_ESTADO_PLAN_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_MEDICO o_TMAE_ESTADO = new T_MAE_ESTADO_PLAN_MEDICO();
                        o_TMAE_ESTADO.ID_ESTADO_PLAN_MEDICO = Convert.ToInt32(dr["ID_ESTADO_PLAN_MEDICO"]);
                        o_TMAE_ESTADO.XID_ESTADO_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO.Add(o_TMAE_ESTADO);
                    }

                    cn.Close();
                    return l_MAE_ESTADO;

                }
            }
        }
    }
}

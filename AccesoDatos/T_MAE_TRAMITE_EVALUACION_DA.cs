using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TRAMITE_EVALUACION_DA : BaseConexion
    {
        public List<T_MAE_TRAMITE_EVALUACION> prd_sel_tramite_eval()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_tramite_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tramite_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TRAMITE_EVALUACION> l_MAE_TRAMITE_EVALUACION = new List<T_MAE_TRAMITE_EVALUACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRAMITE_EVALUACION obj_TMAE_TRAMITE_EVALUACION = new T_MAE_TRAMITE_EVALUACION();
                        obj_TMAE_TRAMITE_EVALUACION.XID_TRAMITE_EVALUACION = CShrapEncryption.EncryptString(dr["ID_TRAMITE_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TRAMITE_EVALUACION.ID_TRAMITE_EVALUACION = Convert.ToInt32(dr["ID_TRAMITE_EVALUACION"].ToString().Trim());
                        obj_TMAE_TRAMITE_EVALUACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TRAMITE_EVALUACION.Add(obj_TMAE_TRAMITE_EVALUACION);
                    }

                    cn.Close();
                    return l_MAE_TRAMITE_EVALUACION;

                }
            }
        }

    }
}

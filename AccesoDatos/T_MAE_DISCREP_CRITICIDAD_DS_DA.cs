using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_DISCREP_CRITICIDAD_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_DISCREP_CRITICIDAD_DS> prd_sel_discep_criticidad(string COORD_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_crip_discre", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_coordinacion_tec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(COORD_TEC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_estado_disc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_DISCREP_CRITICIDAD_DS> l_T_MAE_DISCREP_CRITICIDAD_DS = new List<T_MAE_DISCREP_CRITICIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DISCREP_CRITICIDAD_DS obj_TMAE_DISCREP_CRITICIDAD_DS = new T_MAE_DISCREP_CRITICIDAD_DS();
                        obj_TMAE_DISCREP_CRITICIDAD_DS.XDISCREP_CRITICIDAD_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_DISCREP_CRITICIDAD_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_MAE_DISCREP_CRITICIDAD_DS.Add(obj_TMAE_DISCREP_CRITICIDAD_DS);
                    }

                    cn.Close();
                    return l_T_MAE_DISCREP_CRITICIDAD_DS;

                }
            }
        }

        public List<T_MAE_DISCREP_CRITICIDAD_DS> prd_sel_discrep_criticidad_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_discrep_criticidad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Discrep_Criticidad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_DISCREP_CRITICIDAD_DS> l_T_MAE_DISCREP_CRITICIDAD_DS = new List<T_MAE_DISCREP_CRITICIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DISCREP_CRITICIDAD_DS obj_TMAE_DISCREP_CRITICIDAD_DS = new T_MAE_DISCREP_CRITICIDAD_DS();
                        obj_TMAE_DISCREP_CRITICIDAD_DS.XDISCREP_CRITICIDAD_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRITICIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_DISCREP_CRITICIDAD_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_MAE_DISCREP_CRITICIDAD_DS.Add(obj_TMAE_DISCREP_CRITICIDAD_DS);
                    }

                    cn.Close();
                    return l_T_MAE_DISCREP_CRITICIDAD_DS;

                }
            }
        }
    }
}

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
    public class T_MAE_ESTADO_PLANVIGILANCIA_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del estado del plan de vigilancia ds*/

        public List<T_MAE_ESTADO_PLANVIGILANCIA_DS> prd_sel_pag_est_planvigil_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_est_planvigil_ds", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Est_PlaVig_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLANVIGILANCIA_DS> l_MAE_ESTADO_PLAN_VIGILANCIA_DS = new List<T_MAE_ESTADO_PLANVIGILANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLANVIGILANCIA_DS o_TMAE_ESTADO_PLAN_VIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLANVIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_PLAN_VIGILANCIA_DS.Add(o_TMAE_ESTADO_PLAN_VIGILANCIA_DS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_PLAN_VIGILANCIA_DS;
                }
            }
        }

        /*Permite listar los estado del plan de vigilancia ds*/
        public List<T_MAE_ESTADO_PLANVIGILANCIA_DS> prd_select_est_planvigil_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_est_planvigil_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Est_PlaVig_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLANVIGILANCIA_DS> l_MAE_ESTADO_PLAN_VIGILANCIA_DS = new List<T_MAE_ESTADO_PLANVIGILANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLANVIGILANCIA_DS o_TMAE_ESTADO_PLAN_VIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLANVIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO_PLAN_VIGILANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_PLAN_VIGILANCIA_DS.Add(o_TMAE_ESTADO_PLAN_VIGILANCIA_DS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_PLAN_VIGILANCIA_DS;
                }
            }
        }

        /*Permite listar el estado del plan de vigilancia ds por el identificador propio estado del plan de vigilancia ds*/
        public T_MAE_ESTADO_PLANVIGILANCIA_DS prd_det_est_planvigil_ds(T_MAE_ESTADO_PLANVIGILANCIA_DS o_TMAE_ESTADO_PLANVIGILANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_est_planvigil_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_EstadoPlaVig_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_PLANVIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Est_PlaVig_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESTADO_PLANVIGILANCIA_DS obj_TMAE_ESTADO_PLANVIGILANCIA_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ESTADO_PLANVIGILANCIA_DS = new T_MAE_ESTADO_PLANVIGILANCIA_DS();
                        obj_TMAE_ESTADO_PLANVIGILANCIA_DS.ID_ESTADO_PLANVIGILANCIA_DS = 0;
                        obj_TMAE_ESTADO_PLANVIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLANVIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ESTADO_PLANVIGILANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ESTADO_PLANVIGILANCIA_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_ESTADO_PLANVIGILANCIA_DS;

                }
            }
        }

        /*Permite insertar el estado del plan de vigilancia ds*/
        public Dictionary<string, object> prd_inserta_est_planvigil_ds(T_MAE_ESTADO_PLANVIGILANCIA_DS o_TMAE_ESTADO_PLANVIGILANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_est_planvigil_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_PLANVIGILANCIA_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite actualizar el estado del plan de vigilancia ds*/
        public Dictionary<string, object> prd_actual_est_planvigil_ds(T_MAE_ESTADO_PLANVIGILANCIA_DS o_TMAE_ESTADO_PLANVIGILANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actual_est_planvigil_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_EstadoPlaVig_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_PLANVIGILANCIA_DS.XESTADO_PLANVIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.DESCRIPCION.ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_PLANVIGILANCIA_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLANVIGILANCIA_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}

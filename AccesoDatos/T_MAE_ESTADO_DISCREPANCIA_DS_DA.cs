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
    public class T_MAE_ESTADO_DISCREPANCIA_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrepancia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_estado_disc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_estado_disc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ESTADO_DISCREPANCIA_DS> l_TMAE_ESTADO_DISCREPANCIA_DS = new List<T_MAE_ESTADO_DISCREPANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_DISCREPANCIA_DS obj_TMAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();
                        obj_TMAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TMAE_ESTADO_DISCREPANCIA_DS.Add(obj_TMAE_ESTADO_DISCREPANCIA_DS);
                    }

                    cn.Close();
                    return l_TMAE_ESTADO_DISCREPANCIA_DS;

                }
            }
        }

        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_pag_est_discre_ds(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_est_discre_ds", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.Trim().ToUpper();                    
                    cmd.Parameters.Add("Out_Cur_Estado_Discre_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_DISCREPANCIA_DS> l_MAE_ESTADO_DISCREPANCIA_DS = new List<T_MAE_ESTADO_DISCREPANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_DISCREPANCIA_DS o_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();
                        o_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_ESTADO_DISCREPANCIA_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_ESTADO_DISCREPANCIA_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_DISCREPANCIA_DS.Add(o_MAE_ESTADO_DISCREPANCIA_DS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_DISCREPANCIA_DS;
                }
            }
        }

        public T_MAE_ESTADO_DISCREPANCIA_DS prd_select_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_est_discre_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Estado_Discre_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_ESTADO_DISCREPANCIA_DS.ID_ESTADO_DISCREPANCIA_DS = 0;
                        o_T_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_T_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ESTADO_DISCREPANCIA_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return o_T_MAE_ESTADO_DISCREPANCIA_DS;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_est_discre_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_ESTADO_DISCREPANCIA_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.FEC_ACT;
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

        public Dictionary<string, object> prd_actua_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actua_est_discre_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_ESTADO_DISCREPANCIA_DS.XESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_ESTADO_DISCREPANCIA_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_ESTADO_DISCREPANCIA_DS.FEC_ACT;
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

        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrep_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_estado_discrep_ds", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Discrep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_DISCREPANCIA_DS> l_MAE_ESTADO_DISCREPANCIA_DS = new List<T_MAE_ESTADO_DISCREPANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_MAE_ESTADO_DISCREPANCIA_DS.Add(
                            new T_MAE_ESTADO_DISCREPANCIA_DS()
                            {
                                ID_ESTADO_DISCREPANCIA_DS = 0,
                                DESCRIPCION = "TODOS"
                            }

                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_DISCREPANCIA_DS o_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();
                        o_MAE_ESTADO_DISCREPANCIA_DS.ID_ESTADO_DISCREPANCIA_DS = Convert.ToInt32(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim());                        
                        o_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_DISCREPANCIA_DS.Add(o_MAE_ESTADO_DISCREPANCIA_DS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_DISCREPANCIA_DS;
                }
            }
        }

        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrep_ds2()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_estado_discrep_ds", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Discrep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_DISCREPANCIA_DS> l_MAE_ESTADO_DISCREPANCIA_DS = new List<T_MAE_ESTADO_DISCREPANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_MAE_ESTADO_DISCREPANCIA_DS.Add(
                            new T_MAE_ESTADO_DISCREPANCIA_DS()
                            {
                                ID_ESTADO_DISCREPANCIA_DS = 0,
                                DESCRIPCION = "SIN DISCREPANCIA"
                            }

                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_DISCREPANCIA_DS o_MAE_ESTADO_DISCREPANCIA_DS = new T_MAE_ESTADO_DISCREPANCIA_DS();
                        o_MAE_ESTADO_DISCREPANCIA_DS.ID_ESTADO_DISCREPANCIA_DS = Convert.ToInt32(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim());
                        o_MAE_ESTADO_DISCREPANCIA_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_DISCREPANCIA_DS.Add(o_MAE_ESTADO_DISCREPANCIA_DS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_DISCREPANCIA_DS;
                }
            }
        }


    }
}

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
    public class T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del estado del plan de vigilancia anual ds*/

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_sel_pag_est_plaviganual_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_est_plaviganual_ds", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Est_Plan_Vigi_Anual_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_MAE_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }
        }

        /*Permite listar los estado del plan de vigilancia anual ds*/
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_select_est_plaviganual_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_est_plaviganual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Est_Plan_Vigi_Anual_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_MAE_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }
        }

        /*Permite listar el estado del plan de vigilancia anual ds por el identificador propio estado del plan de vigilancia anual ds*/
        public T_MAE_ESTADO_PLAN_VIGI_ANUALDS prd_det_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_est_plaviganual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Est_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Est_Plan_Vigi_Anual_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESTADO_PLAN_VIGI_ANUALDS obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS.ID_ESTADO_PLAN_VIGI_ANUALDS = 0;
                        obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_ESTADO_PLAN_VIGI_ANUALDS;

                }
            }
        }

        /*Permite insertar el estado del plan de vigilancia anual ds*/
        public Dictionary<string, object> prd_inserta_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_est_plaviganual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FEC_ACT;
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

        /*Permite actualizar el estado del plan de vigilancia anual ds*/
        public Dictionary<string, object> prd_actual_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actual_est_plaviganual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Est_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.XESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.DESCRIPCION.ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_PLAN_VIGI_ANUALDS.FEC_ACT;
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

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Estado_Plan_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_EstadoPV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAEESTADOPV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAEESTADOPV.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAEESTADOPV.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAEESTADOPV.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        l_T_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAEESTADOPV);
                    }

                    cn.Close();
                    return l_T_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }

        }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vig2(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Estado_Plan_Vig2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector.Trim();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion.Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion.Trim();
                    cmd.Parameters.Add("Out_Cur_EstadoPV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAEESTADOPV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAEESTADOPV.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAEESTADOPV.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAEESTADOPV.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        l_T_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAEESTADOPV);
                    }

                    cn.Close();
                    return l_T_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }

        }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Planifi_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Estado_Planifi_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;                    
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_EstadoPV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAEESTADOPV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAEESTADOPV.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAEESTADOPV.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAEESTADOPV.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        l_T_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAEESTADOPV);
                    }

                    cn.Close();
                    return l_T_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }

        }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vigi(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Estado_Plan_Vigi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Trim();                    
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion.Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion.Trim();
                    cmd.Parameters.Add("Out_Cur_EstadoPV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_ESTADO_PLAN_VIGI_ANUALDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAEESTADOPV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_TMAEESTADOPV.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAEESTADOPV.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAEESTADOPV.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        l_T_ESTADO_PLAN_VIGI_ANUALDS.Add(o_TMAEESTADOPV);
                    }

                    cn.Close();
                    return l_T_ESTADO_PLAN_VIGI_ANUALDS;
                }
            }

        }



    }
}

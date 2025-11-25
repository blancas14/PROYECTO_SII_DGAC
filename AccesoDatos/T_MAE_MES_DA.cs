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
    public class T_MAE_MES_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar los meses*/
        public List<T_MAE_MES> prd_select_mes()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_mes", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_select_mes_pv(int Id_Inspector, string In_Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_mes_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_Mes_Plan_Vig(string Id_Plan_Vigilancia, string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Mes_Plan_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_actividad(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_Meses_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Meses_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_nav_cumpl_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_nav_prog_pv(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_nav_prog_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_cant()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_get_mes_cant", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["CANTIDAD"]);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_planifica(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_planifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_TMAE_MES.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MES.Add(o_TMAE_MES);
                    }

                    cn.Close();
                    return l_MAE_MES;
                }
            }
        }
         

    }
}

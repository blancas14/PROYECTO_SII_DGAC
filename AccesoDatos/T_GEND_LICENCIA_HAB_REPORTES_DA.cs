using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_LICENCIA_HAB_REPORTES_DA
    {
        private string cadena = CShrapEncryption.DecryptStrCnn(ConfigurationManager.ConnectionStrings["strCnn"].ToString());
        private string oraCadena = CShrapEncryption.DecryptStrCnn(ConfigurationManager.ConnectionStrings["OraCnn"].ToString());

        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_select_tipo_aeronave_modelo(int ID_EMPRESA)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("SP_tp_equipo", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("idEmpresa", SqlDbType.Int).Value = ID_EMPRESA;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    List<T_MAE_TIPO_AERONAVE_MODELO> l_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO o_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        o_TIPO_AERONAVE_MODELO.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["id_aero"]);
                        o_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["desc_aero"].ToString().Trim();
                        
                        l_TIPO_AERONAVE_MODELO.Add(o_TIPO_AERONAVE_MODELO);
                    }

                    cn.Close();
                    return l_TIPO_AERONAVE_MODELO;
                }
            }
        }

        public List<T_MAE_TIPO_HABILITACION_LIC> prd_select_habilitacion_lic(int ID_EMPRESA)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("SP_habil_empresa", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("idEmpresa", SqlDbType.Int).Value = ID_EMPRESA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    List<T_MAE_TIPO_HABILITACION_LIC> l_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HABILITACION_LIC o_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                        o_TIPO_HABILITACION_LIC.ID_TIPO_HABILITACION_LIC = Convert.ToInt32(dr["cod_hab"]);
                        o_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["des_hab"].ToString().Trim();

                        l_TIPO_HABILITACION_LIC.Add(o_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_TIPO_HABILITACION_LIC;
                }
            }
        }

        public List<T_MAE_TIPO_FUNCION> prd_select_tipo_funcion(int ID_EMPRESA)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("select distinct pe.id_agrulf,al.des_agrulf from per_emp pe,agru_licfunc al where pe.id_emp = @idEmpresa and pe.id_agrulf=al.id_agrulf AND (al.id_agrulf=1 OR al.id_agrulf=2 OR al.id_agrulf=3 OR al.id_agrulf=4 OR al.id_agrulf=5 OR al.id_agrulf=53) order by pe.id_agrulf", cn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("idEmpresa", SqlDbType.Int).Value = ID_EMPRESA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new List<T_MAE_TIPO_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                        o_MAE_TIPO_FUNCION.ID_TIPO_FUNCION = Convert.ToInt32(dr["id_agrulf"]);
                        o_MAE_TIPO_FUNCION.DESCRIPCION = dr["des_agrulf"].ToString().Trim();

                        l_MAE_TIPO_FUNCION.Add(o_MAE_TIPO_FUNCION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_FUNCION;
                }
            }
        }

        public DataTable prd_Select_Vinculo_Laboral()
        {
            using (OracleConnection cn = new OracleConnection(oraCadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.PRD_SEL_RPT_VINCULO_LABORAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Rpt_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }

        public DataTable prd_Select_Vin_Lab_Habilita()
        {
            using (OracleConnection cn = new OracleConnection(oraCadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.PRD_SEL_RPT_VIN_LAB_HABILITA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Rpt_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return ds.Tables[0];
                }
            }
        }
    }
}

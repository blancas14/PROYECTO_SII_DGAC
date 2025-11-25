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
    public class T_GENM_HABILITACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_HABILITACION> prd_pagina_habilitacion(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> Habilitaciones = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Habilitacion.GIRO = dr["GIRO"].ToString();
                        o_Habilitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Habilitaciones.Add(o_Habilitacion);
                    }

                    cn.Close();
                    return Habilitaciones;
                }
            }
        }

        public T_GENM_HABILITACION prd_get_habilitacion(int ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_HABILITACION o_habilitacion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_habilitacion = new T_GENM_HABILITACION();
                        o_habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_habilitacion.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_habilitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_habilitacion;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_x_giro(int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion_x_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Coordinacion = new T_GENM_COORDINACION_TECNICA();
                        o_Coordinacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Coordinacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Coordinaciones.Add(o_Coordinacion);
                    }

                    cn.Close();
                    return Coordinaciones;
                }
            }
        }

        public Dictionary<string, object> prd_update_habilitacion(T_GENM_HABILITACION o_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Habilitacion.ID_HABILITACION;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Habilitacion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Habilitacion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnicas", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Habilitacion.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Habilitacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Habilitacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Habilitacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_create_habilitacion(T_GENM_HABILITACION o_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Habilitacion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Habilitacion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnicas", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Habilitacion.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Habilitacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Habilitacion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_select_habilitacion(string giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<int> prd_select_coordinacion_x_habilitacion(int ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion_x_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> ID_COORDINACION_TECNICAS = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA();
                        o_Coordinacion_Tecnica.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Coordinacion_Tecnica.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion_Tecnica.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_COORDINACION_TECNICAS.Add(o_Coordinacion_Tecnica.ID_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return ID_COORDINACION_TECNICAS;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_get_habilitacion_x_giro(int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_habilitacion_x_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> Habilitaciones = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Habilitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Habilitaciones.Add(o_Habilitacion);
                    }

                    cn.Close();
                    return Habilitaciones;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_get_Hab_Plan_Vig(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Hab_Plan_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Hab_Plan_Vig2(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Hab_Plan_Vig2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value =Id_Giro.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_hab_vig_baja(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_hab_vig_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_sel_hab_sus_pv(string Id_Persona_Juridica, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_hab_sus_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Hab_PV_Total(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Hab_PV_Total", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Habilita_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Habilita_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Habilita_Avsec_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Habilita_Avsec_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;                    
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Habilita_Aerodro_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Habilita_Aerodro_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_habil_air_ope_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_habil_air_ope_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;                    
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_Hab_Planifi_Vig(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Hab_Planifi_Vig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;                    
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_rpt_habi_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_habi_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_habilita_masiva(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_habilita_masiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Estado_Planficiado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Planificado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_habilita_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_habilita_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_select_habilita_x_giro(string ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_select_habilita_x_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> Habilitaciones = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Habilitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Habilitaciones.Add(o_Habilitacion);
                    }

                    cn.Close();
                    return Habilitaciones;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_get_habilitacion_ops(string Id_PJ, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_habilitacion_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_PJ.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> Habilitaciones = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Habilitaciones.Add(o_Habilitacion);
                    }

                    cn.Close();
                    return Habilitaciones;
                }
            }
        }
        public List<T_GENM_HABILITACION> prd_get_emp_habi_ds(int Id_Inspector, string Id_Persona_Juridica, int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_emp_habi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_PJ", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }

        public List<T_GENM_HABILITACION> prd_get_habilita_ide(int In_Lista_Verificacion, int In_Tipo_Actividad, int In_Tipo_Inspeccion, int In_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_habilita_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Lista_Verificacion);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Tipo_Actividad);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Giro);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_T_GENM_HABILITACION = new T_GENM_HABILITACION();
                        o_T_GENM_HABILITACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_T_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);
                    }

                    cn.Close();
                    return l_T_GENM_HABILITACION;
                }
            }

        }


    }
}

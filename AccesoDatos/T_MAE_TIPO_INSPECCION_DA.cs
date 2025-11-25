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
    public class T_MAE_TIPO_INSPECCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_INSPECCION> prd_pagina_tipos(int NumPag, int CantRegxPag, string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_pagina_tipo_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> Tipos = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_TipoInspeccion.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

        public T_MAE_TIPO_INSPECCION prd_get_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_detalle_tipo_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_INSPECCION o_TipoInspeccion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        //o_TipoInspeccion.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_TipoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_TipoInspeccion.FLG_BASE = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_BASE"]));
                        o_TipoInspeccion.FLG_HABILITADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_HABILITADO"]));
                    }

                    cn.Close();

                    return o_TipoInspeccion;
                }
            }
        }

        public List<int> prd_select_coordinacion_x_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_coord_x_tpinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_INSPECCION;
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
                        //o_Coordinacion_Tecnica.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion_Tecnica.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_COORDINACION_TECNICAS.Add(o_Coordinacion_Tecnica.ID_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return ID_COORDINACION_TECNICAS;
                }
            }
        }

        public Dictionary<string, object> prd_update_tipo_inspeccion(T_MAE_TIPO_INSPECCION o_TipoInspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_edita_tip_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoInspeccion.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoInspeccion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Motivo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_MOTIVO_INSPECCION.ToArray());
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoInspeccion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_GIRO.ToArray());
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnicas", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoInspeccion.COLOR.Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoInspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoInspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TipoInspeccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Base", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoInspeccion.FLG_BASE).ToString();
                    cmd.Parameters.Add("In_Flg_Habilitado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoInspeccion.FLG_HABILITADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_tipo_inspeccion(T_MAE_TIPO_INSPECCION o_TipoInspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_tip_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoInspeccion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Motivo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_MOTIVO_INSPECCION.ToArray());
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoInspeccion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_GIRO.ToArray());
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnicas", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_TipoInspeccion.ID_COORDINACION_TECNICAS.ToArray());
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoInspeccion.COLOR.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoInspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TipoInspeccion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Base", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoInspeccion.FLG_BASE).ToString();
                    cmd.Parameters.Add("In_Flg_Habilitado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoInspeccion.FLG_HABILITADO).ToString();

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

        public List<int> prd_select_motivo_x_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_moti_x_tpinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Cur_Motivo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> ID_MOTIVO_INSPECCION = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MOTIVO_INSPECCION o_MotivoInspeccion = new T_MAE_MOTIVO_INSPECCION();
                        o_MotivoInspeccion.ID_MOTIVO_INSPECCION = Convert.ToInt32(dr["ID_MOTIVO_INSPECCION"]);
                        //o_MotivoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        //o_MotivoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_MOTIVO_INSPECCION.Add(o_MotivoInspeccion.ID_MOTIVO_INSPECCION);
                    }

                    cn.Close();
                    return ID_MOTIVO_INSPECCION;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_plan_vigilancia(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_insp_x_plan_vigi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.T_PROGRAMADO = Convert.ToInt32(dr["PROGRAMADO"]);
                        o_TipoInspeccion.T_PLANIFICADO = Convert.ToInt32(dr["PLANIFICADO"]);
                        o_TipoInspeccion.T_CUMPLIDO = Convert.ToInt32(dr["CUMPLIDO"]);
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_ins_x_plan_vig_avsec(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_CIUDAD, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_ins_x_plan_vig_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.T_PROGRAMADO = Convert.ToInt32(dr["PROGRAMADO"]);
                        o_TipoInspeccion.T_PLANIFICADO = Convert.ToInt32(dr["PLANIFICADO"]);
                        o_TipoInspeccion.T_CUMPLIDO = Convert.ToInt32(dr["CUMPLIDO"]);
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }
        /**/
        public int prd_tipo_insp_x_plan_cont_avse(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string XCIUDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_insp_x_plan_cont_avse", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }
        /**/
        public int prd_tipo_insp_x_plan_vigi_cont(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_insp_x_plan_vigi_cont", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_planificar(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_insp_x_planificar", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value =  ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tip_ins_cordi(string COORDINACION_TEC, string Motivo_inspeccion, int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_lista_tip_ins_cordi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_coord_tec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(COORDINACION_TEC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_motivo_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Motivo_inspeccion);
                    cmd.Parameters.Add("In_Id_giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ID_GIRO);
                    cmd.Parameters.Add("Out_Cur_tipo_inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.FLG_BASE = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_BASE"]));
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<int> prd_lista_giro_x_tpinspeccion(int ID_TIPO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_giro_x_tpinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Cur_Giro_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> ID_GIRO_INSPECCION = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_GiroInspeccion = new T_GENM_GIRO();
                        o_GiroInspeccion.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        //o_MotivoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        //o_MotivoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_GIRO_INSPECCION.Add(o_GiroInspeccion.ID_GIRO);
                    }

                    cn.Close();
                    return ID_GIRO_INSPECCION;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_ins_x_planifi_avsec(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_ins_x_planifi_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdCiudad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey); 
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_sel_giro_x_tip_inspeccion(int Id_Coordinacion_Tecnica, string XIDGIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_x_tip_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIDGIRO.Trim(), VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                                        
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Inspeccion;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_get_TInspec_Plan_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_Tip_Inspec_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.ToString();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector.ToString();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion.ToString();
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION();
                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_INSPECCION.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_INSPECCION.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        l_T_MAE_TIPO_INSPECCION.Add(o_T_MAE_TIPO_INSPECCION);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_INSPECCION;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_avse_pvm(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_insp_x_avse_pvm", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;                    
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdCiudad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa_Avsec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public int prd_tipo_plan_cont_avse_x_insp(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string XCIUDAD, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tipo_plan_cont_avse_x_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCIUDAD;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_plan_avsec_x_ins(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_plan_avsec_x_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdCiudad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_get_tip_inspec_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_tip_inspec_planif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.ToString();                    
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion.ToString();
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION();
                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_INSPECCION.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_INSPECCION.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        l_T_MAE_TIPO_INSPECCION.Add(o_T_MAE_TIPO_INSPECCION);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_INSPECCION;
                }
            }
        }

        public int prd_plan_cont_airope_x_insp(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_plan_cont_airope_x_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_plan_airope_x_ins(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_plan_airope_x_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_rpt_tip_insp_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_tip_insp_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion.Trim();
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_pj_nav_tip_insp_dis(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_pj_nav_tip_insp_dis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;                    
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tipo_inspeccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_tipo_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> Tipos = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

        public T_MAE_TIPO_INSPECCION prd_lista_giro_ct(string ID_TIPO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_giro_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Cursor_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();

                    List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();                        
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Giro.Add(o_Giro);
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_CT = new List<T_GENM_COORDINACION_TECNICA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_CT = new T_GENM_COORDINACION_TECNICA();
                        o_CT.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_CT.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_CT.Add(o_CT);
                    }

                    o_TipoInspeccion.T_GENM_GIROS = l_Giro;
                    o_TipoInspeccion.T_GENM_COORDINACION_TECNICAS = l_CT;

                    cn.Close();

                    return o_TipoInspeccion;
                }
            }
        }

        public int prd_inspector_plan_vigi_cont(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inspector_plan_vigi_cont", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_inspec_tipinsp_planifica(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_INSPECTOR = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inspec_tipinsp_planifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public int prd_t_insp_x_pv_cont_air_ope(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO, int ID_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_t_insp_x_pv_cont_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int PLANIFICADO = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["PLANIFICADO"]);
                    }

                    cn.Close();
                    return PLANIFICADO;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_planif_air_ope(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_insp_x_planif_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_pv_air_ope(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_insp_x_pv_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.T_PROGRAMADO = Convert.ToInt32(dr["PROGRAMADO"]);
                        o_TipoInspeccion.T_PLANIFICADO = Convert.ToInt32(dr["PLANIFICADO"]);
                        o_TipoInspeccion.T_CUMPLIDO = Convert.ToInt32(dr["CUMPLIDO"]);
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tipo_insp_ct(int In_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_tipo_insp_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Coordinacion_Tecnica);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> Tipos = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.ID_MOTIVO_INSPECCIONES = Convert.ToInt32(dr["ID_MOTIVO_INSPECCION"]);
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }
        public List<T_MAE_TIPO_INSPECCION> prd_get_tipo_insp_ide(int In_Lista_Verificacion, int In_Tipo_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_tipo_insp_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Lista_Verificacion);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Tipo_Actividad);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> Tipos = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_pv_finaciero(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_tip_insp_x_pv_finaciero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigiliancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_TipoInspeccion = new T_MAE_TIPO_INSPECCION();
                        o_TipoInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.T_PROGRAMADO = Convert.ToInt32(dr["PROGRAMADO"]);
                        o_TipoInspeccion.T_PLANIFICADO = Convert.ToInt32(dr["PLANIFICADO"]);
                        o_TipoInspeccion.T_CUMPLIDO = Convert.ToInt32(dr["CUMPLIDO"]);
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }


    }
}

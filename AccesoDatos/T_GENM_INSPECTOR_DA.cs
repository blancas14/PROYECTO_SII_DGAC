using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_GENM_INSPECTOR_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        
        public T_GENM_INSPECTOR prd_sel_insp_per_natu(int ID_PERSONA_NATURAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_insp_per_natu", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return o_TGENM_INSPECTOR;
                }
            }
        }
        /*Permite buscar a los inspectores*/
        public List<BEAutocomplete> prd_lista_inspectores(string CRITERIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_lista_inspectores", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Criterio", OracleDbType.Varchar2, ParameterDirection.Input).Value = CRITERIO.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Lista_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_GENM_INSPECTOR = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_INSPECTOR = new BEAutocomplete();
                        o_TGENM_INSPECTOR.value = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.label = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_INSPECTOR.NUMERODOC = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_INSPECTOR;
                }
            }
        }

        /* Permite listar los inspector DS */
        public List<T_GENM_INSPECTOR> prd_select_inspectores()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_inspectores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        l_TGENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_TGENM_INSPECTOR;
                }
            }
         }

        public List<T_GENM_INSPECTOR> prd_sel_inspectores_ds(string XTIPOINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_inspectores_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTIPOINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Inspector_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_TGENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_TGENM_INSPECTOR;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_lista_instor_responsables(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_instor_responsables", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_Inspector.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        if(o_Inspector.ID_COORDINACION_TECNICA == 49 || o_Inspector.ID_COORDINACION_TECNICA == 51)
                        {
                            o_Inspector.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim() + " - " + dr["TIPO_INSPECTOR"].ToString().Trim();
                        }
                        else
                        {
                            o_Inspector.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        }                        
                        o_Inspector.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Inspector.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Inspector.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Inspector.TIPO_INSPECTOR = dr["TIPO_INSPECTOR"].ToString().Trim();
                        
                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        /*Permite listar los inspectores x coordinacion tecnica*/
        public List<T_GENM_INSPECTOR> prd_sel_inspector_cordtec_ds(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_inspector_cordtec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordina_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_T_Genm_Inspector = new T_GENM_INSPECTOR();
                        o_T_Genm_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_T_Genm_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_T_Genm_Inspector.XDESCOORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Inspector.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_T_Genm_Inspector.Add(o_T_Genm_Inspector);
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_sel_det_inspectores(string XINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_det_inspectores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XINSPECTOR, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_INSPECTOR.XDESCOORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_TGENM_INSPECTOR;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_lista_instor_respons_avsec(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA, string XIdCiudad, int IdGiro, int IdHabilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_instor_respons_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdCiudad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = IdGiro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = IdHabilitacion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_Inspector.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Inspector.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Inspector.TIPO_INSPECTOR = dr["TIPO_INSPECTOR"].ToString();
                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_lista_instor_avsec_reg(int ID_PERSONA_JURIDICA, string XID_ANO, string XID_COORDINACION_TECNICA, string XIdCiudad, int IdGiro, int IdHabilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_instor_avsec_reg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIdCiudad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = IdGiro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = IdHabilitacion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();                       
                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_list_insp_resp_air_ope(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA, int ID_GIRO, int ID_HABILITACION = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_list_insp_resp_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_Inspector.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        if (o_Inspector.ID_COORDINACION_TECNICA == 49 || o_Inspector.ID_COORDINACION_TECNICA == 51)
                        {
                            o_Inspector.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim() + " - " + dr["TIPO_INSPECTOR"].ToString().Trim();
                        }
                        else
                        {
                            o_Inspector.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        }
                        o_Inspector.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Inspector.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Inspector.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Inspector.TIPO_INSPECTOR = dr["TIPO_INSPECTOR"].ToString().Trim();

                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_list_insp_avsec_prog(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_list_insp_avsec_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_actividad(string Id_Plan_Vigilancia, string In_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Mes.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        Inspectores.Add(o_Inspector);
                    }

                    cn.Close();
                    return Inspectores;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_avsec_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_avsec_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_nav_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_aerodro_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_aerodro_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_air_ope_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_air_ope_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;                    
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_sel_pag_Inspector(string NombresInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_Inspectores", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = NombresInspector.Equals(string.Empty) == true ? "0" : NombresInspector.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"].ToString().Trim());
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_INSPECTOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString().Trim();
                        o_TGENM_INSPECTOR.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString().Trim();
                        o_TGENM_INSPECTOR.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        o_TGENM_INSPECTOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_INSPECTOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_INSPECTOR;
                }
            }
        }

        public Dictionary<string, object> prd_create_inspector(T_GENM_INSPECTOR o_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_inspector", cn))
                {
                    cmd.BindByName = true; 
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Inspector.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Inspector.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Inspector.XID_DIRECCION_MTC, VariablesWeb.AuthKey);  
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspector.ID_CARGO;
                    cmd.Parameters.Add("In_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Inspector.RESOLUCION_DIRECTORIAL);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspector.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Inspector.FEC_REG;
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

        public T_GENM_INSPECTOR prd_det_inspector(T_GENM_INSPECTOR o_TGENM_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_INSPECTOR.XIDINSPECTOR.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECTOR obj_TGENM_INSPECTOR = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        obj_TGENM_INSPECTOR.ID_INSPECTOR = 0;
                        obj_TGENM_INSPECTOR.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim(); obj_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECTOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECTOR.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECTOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey); 
                        obj_TGENM_INSPECTOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_INSPECTOR.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        obj_TGENM_INSPECTOR.RESOLUCION_DIRECTORIAL = DataUtil.ObjectToString(dr["RESOLUCION_DIRECTORIAL"]);
                    }

                    cn.Close();
                    return obj_TGENM_INSPECTOR;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_inspector(T_GENM_INSPECTOR o_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actualiza_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Inspector.XIDINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Inspector.RESOLUCION_DIRECTORIAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Inspector.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspector.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Inspector.FEC_ACT;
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

        public List<T_GENM_INSPECTOR> prd_combo_inspector()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_combo_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR obj_TGENM_INSPECTOR = null;
                        obj_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        obj_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECTOR.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim(); obj_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECTOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_GENM_INSPECTOR.Add(obj_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_INSPECTOR;

                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_insp_air_ope_pv_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_insp_air_ope_pv_planif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_air_ope_tinsp_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS, string Id_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_air_ope_tinsp_planif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_nav_cumpl_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_list_correo_suspension(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_list_correo_suspension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_T_Genm_Inspector = new T_GENM_INSPECTOR();
                        o_T_Genm_Inspector.XNOMBRECOMPLETO = dr["NOMBRES"].ToString().Trim();
                        o_T_Genm_Inspector.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"]);
                        o_T_Genm_Inspector.DES_CARGO = dr["DES_CARGO"].ToString().Trim();
                        l_T_Genm_Inspector.Add(o_T_Genm_Inspector);
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_nav_prog_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_reg_insp_air_ope_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_reg_insp_air_ope_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_prog_insp_pj_ds(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_prog_insp_pj_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_T_Genm_Inspector = new T_GENM_INSPECTOR();
                        o_T_Genm_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_T_Genm_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        l_T_Genm_Inspector.Add(o_T_Genm_Inspector);
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_firma_oficio_ps(int Id_Coordinacion_Tecnica, int Id_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_firma_oficio_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion_Tecnica);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Cargo);
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        l_TGENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_TGENM_INSPECTOR;
                }
            }
        }
        public List<T_GENM_INSPECTOR> prd_get_insp_x_tipo_inspector(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, int Id_Tipo_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_get_insp_x_tipo_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Inspector;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_get_ct_inspector(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_ct_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }

    }
}

using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PROGRAMACION_EVALUACION_DA : BaseConexion
    {
        public T_GENM_PROGRAMACION_EVALUACION prd_sel_programa_eval(string Index, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_sel_programa_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PROGRAMACION_EVALUACION o_Programa_Evaluacion = new T_GENM_PROGRAMACION_EVALUACION();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PERSONA_JURIDICA> Empresas = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresas = new T_GENM_PERSONA_JURIDICA();
                        o_Empresas.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresas.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        Empresas.Add(o_Empresas);
                    }
                    o_Programa_Evaluacion.T_GENM_PERSONA_JURIDICA = Empresas;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Inspector.FULLNAME_PERSONA_NATURAL = dr["NOMBRE_INSPECTOR"].ToString();
                        Inspector.Add(o_Inspector);
                    }
                    o_Programa_Evaluacion.T_GENM_INSPECTOR = Inspector;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Programa_Evaluacion.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Programa_Evaluacion.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Programa_Evaluacion.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Programa_Evaluacion.T_GENM_DEPARTAMENTO = Departamentos;
                                        
                    cn.Close();
                    return o_Programa_Evaluacion;
                }
            }
        }

        public List<T_GENM_GIRO> prd_pj_giro_programa_eval(int Id_Persona_Juridica, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_pj_giro_programa_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tip_ins_cordi(string COORDINACION_TEC, string Motivo_inspeccion, int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_lista_tip_ins_cordi", cn))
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
                        TiposInsp.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return TiposInsp;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_evaluacion(T_GENM_PROGRAMACION_EVALUACION o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_inserta_orden_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.DESC_ANO).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDEPARTAMENTO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDEPARTAMENTO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XPROVINCIA) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XPROVINCIA, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_EVAL_PRACTICA_ONLINE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }


    }
}

using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_TRABAJADOR_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_TRABAJADOR> prd_get_trabajadores(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> T_GENM_TRABAJADORES = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_TRABAJADOR o_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_T_GENM_TRABAJADOR.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_T_GENM_TRABAJADOR.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.NOMBRE_COMPLETO = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.CARGO = dr["CARGO"].ToString();
                        o_T_GENM_TRABAJADOR.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString();
                        o_T_GENM_TRABAJADOR.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString();
                        o_T_GENM_TRABAJADOR.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_TRABAJADORES.Add(o_T_GENM_TRABAJADOR);
                    }

                    cn.Close();
                    return T_GENM_TRABAJADORES;
                }
            }
        }

        public List<T_GENM_CARGO> prd_get_cargos()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_cargo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CARGO> T_GENM_CARGOS = new List<T_GENM_CARGO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CARGO o_TGENM_CARGO = new T_GENM_CARGO();
                        o_TGENM_CARGO.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"].ToString());
                        o_TGENM_CARGO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TGENM_CARGO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_CARGOS.Add(o_TGENM_CARGO);
                    }

                    cn.Close();
                    return T_GENM_CARGOS;
                }
            }
        }

        public List<T_GENM_DIRECCION_MTC> prd_get_direcciones_mtc()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_direccion_mtc2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Direccion_MTC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> T_GENM_DIRECCIONES_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCION_MTC.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"].ToString());
                        o_TGENM_DIRECCION_MTC.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCION_MTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DIRECCION_MTC.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_DIRECCIONES_MTC.Add(o_TGENM_DIRECCION_MTC);
                    }

                    cn.Close();
                    return T_GENM_DIRECCIONES_MTC;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_get_coordinacion_tecnicas(int ID_DIRECCION_MTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = ID_DIRECCION_MTC;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_TGENM_COORDINACION_TECNICA.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACION_TECNICA.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_COORDINACION_TECNICAS.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return T_GENM_COORDINACION_TECNICAS;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_get_trabajadores_coordinacion(int ID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_trabajadores_coord2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_GENM_TRABAJADOR.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"].ToString());
                        o_GENM_TRABAJADOR.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_GENM_TRABAJADOR.Add(o_GENM_TRABAJADOR);
                    }

                    cn.Close();
                    return l_GENM_TRABAJADOR;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_get_trabajador(int ID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRABAJADOR;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TRABAJADOR o_Trabajador = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Trabajador = new T_GENM_TRABAJADOR();
                        o_Trabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_Trabajador.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Trabajador.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_Trabajador.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"]);
                        o_Trabajador.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Trabajador.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_Trabajador.FEC_CONTRATO = dr["FEC_CONTRATO"].ToString();
                        o_Trabajador.FEC_FIN = DataUtil.ObjectToDateTime(dr["FEC_FIN"]).Year == 1 ? "" : DataUtil.ObjectToDateTime(dr["FEC_FIN"]).ToString("dd/MM/yyyy");
                        o_Trabajador.NUM_CONTRATO = dr["NUM_CONTRATO"].ToString();
                        o_Trabajador.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Trabajador.FLG_COORDINADOR = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_COORDINADOR"]));
                        o_Trabajador.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"]);
                        o_Trabajador.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        //RRHH
                        o_Trabajador.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA_RRHH"]);
                        o_Trabajador.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToInt32(dr["ID_DIRECCION_MTC_RRHH"]);
                    }

                    cn.Close();

                    return o_Trabajador;
                }
            }
        }

        public Dictionary<string, object> prd_create_trabajador(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_trabajador", cn))
                {
                    cmd.BindByName = true; var x = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_CARGO;
                    cmd.Parameters.Add("In_Fec_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Num_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CONTRATO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Trabajador.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.FLG_COORDINADOR).ToString();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.OBSERVACION);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*RRHH*/
                    cmd.Parameters.Add("In_Id_Coordi_Tecnica_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Id_Direccion_MTC_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_DIRECCION_MTC_RRHH;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personas(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_persona", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public Dictionary<string, object> prd_update_trabajador(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Fec_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Num_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CONTRATO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Trabajador.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.FLG_COORDINADOR).ToString();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.OBSERVACION);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*RRHH*/
                    cmd.Parameters.Add("In_Id_Coordi_Tecnica_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Id_Direccion_MTC_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_DIRECCION_MTC_RRHH;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_sel_trabajador_copia(string XCOORDINACION_TECNICA, int XID_PERSONA_NATURAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_trabajador_copia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_PERSONA_NATURAL);
                    cmd.Parameters.Add("Out_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_TRABAAJDOR = new T_GENM_TRABAJADOR();
                        o_TGENM_TRABAAJDOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TRABAAJDOR.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_GENM_TRABAJADOR.Add(o_TGENM_TRABAAJDOR);
                    }

                    cn.Close();
                    return l_GENM_TRABAJADOR;
                }
            }
        }

        public List<string> prd_sel_traba_copia_oficio(string XOFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_traba_copia_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XOFICIO_INSPECCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XID_TRABAJADOR = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_TRABAAJDOR = new T_GENM_TRABAJADOR();
                        o_TGENM_TRABAAJDOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_TGENM_TRABAAJDOR.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        XID_TRABAJADOR.Add(o_TGENM_TRABAAJDOR.XID_TRABAJADOR);
                    }

                    cn.Close();
                    return XID_TRABAJADOR;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_combo_investigador()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_combo_investigador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Investigador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_TRABAJADOR> l_Genm_Investigador = new List<T_GENM_TRABAJADOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_Genm_Trabajador = new T_GENM_TRABAJADOR();
                        o_Genm_Trabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Trabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim();
                        o_Genm_Trabajador.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_Genm_Investigador.Add(o_Genm_Trabajador);
                    }

                    cn.Close();
                    return l_Genm_Investigador;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_sel_pag_investigador(string NombreInvestigador, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_investigador", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = (NombreInvestigador ?? "").ToUpper();
                    cmd.Parameters.Add("Out_Cur_Investigador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_Genm_Investigador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_Genm_Trabajador = new T_GENM_TRABAJADOR();
                        o_Genm_Trabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"].ToString().Trim());
                        o_Genm_Trabajador.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim();
                        o_Genm_Trabajador.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString().Trim());
                        o_Genm_Trabajador.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString().Trim();
                        o_Genm_Trabajador.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString().Trim();
                        o_Genm_Trabajador.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"].ToString()).Trim();
                        o_Genm_Trabajador.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Genm_Trabajador.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_Genm_Investigador.Add(o_Genm_Trabajador);
                    }

                    cn.Close();
                    return l_Genm_Investigador;
                }
            }

        }

        public List<T_GENM_TRABAJADOR> prd_pagina_trabajador(string nombre_completo,string tipo_contrato, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = nombre_completo.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipo_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = tipo_contrato;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> T_GENM_TRABAJADORES = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_T_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_T_GENM_TRABAJADOR.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.NOMBRE_COMPLETO = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.CARGO = dr["CARGO"].ToString();
                        o_T_GENM_TRABAJADOR.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString();
                        o_T_GENM_TRABAJADOR.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString();
                        o_T_GENM_TRABAJADOR.ESPECIALIDAD = dr["DESC_ESPECIALIDAD"].ToString();
                        o_T_GENM_TRABAJADOR.CONTRATO = dr["DESC_CONTRATO"].ToString();
                        o_T_GENM_TRABAJADOR.ANIO_INGRESO = dr["ANIO_INGRESO"].ToString();
                        o_T_GENM_TRABAJADOR.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_TRABAJADOR.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_TRABAJADOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_T_GENM_TRABAJADOR.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_T_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_T_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }
                            
                        T_GENM_TRABAJADORES.Add(o_T_GENM_TRABAJADOR);
                    }

                    cn.Close();
                    return T_GENM_TRABAJADORES;
                }
            }
        }

        //INSERTA UN TRABAJDOR DGAC - Y GENERA UN HISTORICO DEL TRABAJADOR
        public Dictionary<string, object> prd_inserta_personal(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_personal", cn))
                {
                    cmd.BindByName = true; var x = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_CARGO_DGAC;
                    cmd.Parameters.Add("In_Fec_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Num_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CONTRATO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Trabajador.FEC_REG;                    
                    cmd.Parameters.Add("In_Id_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD);
                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_TIPO_CONTRATO;

                    cmd.Parameters.Add("In_Num_CAS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CAS);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_detalle_personal(string ID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TRABAJADOR o_Trabajador = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Trabajador = new T_GENM_TRABAJADOR();
                        o_Trabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_Trabajador.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Trabajador.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_Trabajador.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"]);
                        o_Trabajador.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Trabajador.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_Trabajador.FEC_CONTRATO = dr["FEC_CONTRATO"].ToString();
                        o_Trabajador.FEC_FIN = DataUtil.ObjectToDateTime(dr["FEC_FIN"]).Year == 1 ? "" : DataUtil.ObjectToDateTime(dr["FEC_FIN"]).ToString("dd/MM/yyyy");
                        o_Trabajador.NUM_CONTRATO = DataUtil.NullString(dr["NUM_CONTRATO"]);
                        o_Trabajador.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));                        
                        o_Trabajador.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"]);
                        o_Trabajador.ID_ESPECIALIDAD = DataUtil.NullString(dr["ID_ESPECIALIDAD"]);
                        o_Trabajador.ID_TIPO_CONTRATO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONTRATO"]);
                        o_Trabajador.ID_CARGO_DGAC = DataUtil.ObjectToInt32(dr["ID_CARGO_DGAC"]).ToString();
                        o_Trabajador.STR_CARGO_DGAC = DataUtil.NullString(dr["DESC_CARGO_DGAC"]);
                        o_Trabajador.NUM_CAS = DataUtil.NullString(dr["NUM_CAS"]);

                        o_Trabajador.ID_INSPECTOR = DataUtil.ObjectToInt32(dr["ID_INSPECTOR"]);

                        o_Trabajador.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_DIRECCION_COORDINACION"]).ToString(), VariablesWeb.AuthKey);

                        o_Trabajador.FLG_VACACIONES = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VACACIONES"]));

                        o_Trabajador.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA_RRHH"]);
                        o_Trabajador.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToInt32(dr["ID_DIRECCION_MTC_RRHH"]);

                        o_Trabajador.LOGIN = DataUtil.NullString(dr["LOGIN"]);
                        o_Trabajador.XID_USUARIO = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_USUARIO"]).ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();

                    return o_Trabajador;
                }
            }
        }

        //ACTUALIZAR LA INFORMACION DEL TRABAJADOR Y GENERAR UN HISTÓRICO
        public Dictionary<string, object> prd_update_personal(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_CARGO_DGAC;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.ID_COORDINACION_TECNICA_RRHH);
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.ID_DIRECCION_MTC_RRHH);
                    cmd.Parameters.Add("In_Fec_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Num_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CONTRATO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Trabajador.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_TIPO_CONTRATO;
                    cmd.Parameters.Add("In_Num_CAS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NUM_CAS);
                    cmd.Parameters.Add("In_Id_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;
                }
            }
        }

        #region AREA DE INSTRUCCION DGAC
        public T_GENM_CONTACTO_PNATURAL PRD_MSELECT_TRABAJADOR_PN(T_GENM_CONTACTO_PNATURAL o_ContactoPN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_TRABAJADOR_PN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_ContactoPN.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_ContactoPN.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CTDOCUMENTO = DataUtil.NullString(dr["ID_TIPO_DOCUMENTO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.NUMERO_DOCUMENTO_C = DataUtil.NullString(dr["NUMERO_DOCUMENTO"].ToString());
                        o_ContactoPN.XID_CGENERO = DataUtil.NullString(dr["ID_TIPO_GENERO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CESTADOCIVIL = DataUtil.NullString(dr["ID_TIPO_ESTADO_CIVIL"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.APELLIDO_PATERNO_C = DataUtil.NullString(dr["APELLIDO_PATERNO"].ToString());
                        o_ContactoPN.APELLIDO_MATERNO_C = DataUtil.NullString(dr["APELLIDO_MATERNO"].ToString());
                        o_ContactoPN.NOMBRES_C = DataUtil.NullString(dr["NOMBRES"].ToString());
                        o_ContactoPN.DIRECCION_C = DataUtil.NullString(dr["DIRECCION"].ToString());
                        o_ContactoPN.DIRECCION2_C = DataUtil.NullString(dr["DIRECCION2"].ToString());
                        o_ContactoPN.TELEFONO_C = DataUtil.NullString(dr["TELEFONO"].ToString());
                        o_ContactoPN.TELEFONO_ADICIONAL_C = DataUtil.NullString(dr["TELEFONO_ADICIONAL"].ToString());
                        o_ContactoPN.CORREO_C = DataUtil.NullString(dr["CORREO"].ToString());
                        o_ContactoPN.FECHA_NACIMIENTO_C = Convert.ToDateTime(dr["FECHA_NACIMIENTO"]).ToString("dd/MM/yyyy");
                        o_ContactoPN.XID_CPAIS = DataUtil.NullString(dr["ID_PAIS"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CNACIONALIDAD = DataUtil.NullString(dr["ID_NACIONALIDAD"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CDEPARTAMENTO = DataUtil.NullString(dr["ID_DEPARTAMENTO"].ToString()).Length==0 ? "": CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CPROVINCIA = DataUtil.NullString(dr["ID_PROVINCIA"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString(), VariablesWeb.AuthKey);
                        o_ContactoPN.XID_CDISTRITO = DataUtil.NullString(dr["ID_DISTRITO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return o_ContactoPN;
                }
            }
        }


        #endregion


        public T_GENM_DIRECCION_MTC prd_detalle_direccion_mtc(string XID_DIRECCION_COORDINACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_DIRECCION_COORDINACION);
                    cmd.Parameters.Add("Out_Cur_Direccion_Mtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCIONMTC.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                    }

                    cn.Close();
                    return o_TGENM_DIRECCIONMTC;
                }
            }
        }

        /**************************¨*******/
        /*INFORMACION LABORAL  - ESCALAFON*/
        /**********************************/

        public Dictionary<string, object> PRD_INSERT_LABORAL_TRABAJADOR(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_LABORAL_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Estado_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_ESTADO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Resolución", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_RESOLUCION);
                    cmd.Parameters.Add("In_Nro_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.DESC_RESOLUCION);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CARGO_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Plaza", OracleDbType.Varchar2, ParameterDirection.Input).Value =  DataUtil.NullString(o_Trabajador.NRO_PLAZA);
                    cmd.Parameters.Add("In_Fecha_Inicio_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fecha_Fin_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Id_Condicion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CONDICION_LABORAL, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value =  DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TIPO_CONTRATO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Profesion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_PROFESION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Nro_Plaza", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Sede_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_SEDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Dire_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_DIRECCION_MTC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cooor_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Nivel_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_NIVEL_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Sede_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_SEDE_RRHH, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Dire_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_DIRECCION_MTC_RRHH, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cooor_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Nivel_CFisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_NIVEL_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_BancoSueldo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_SUELDO).ToString();
                    cmd.Parameters.Add("In_Id_Bancosueldo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_SUELDO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TIpo_Cuenta", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_CUENTA_BANCO_SUELDO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Cuenta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_BANCO_SUELDO);
                    cmd.Parameters.Add("In_Cuenta_CCI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_CCI_BANCO_SUELDO);
                    cmd.Parameters.Add("In_Flg_Banco_AFP", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_AFP);
                    cmd.Parameters.Add("In_Id_Banco_AFP", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_AFP, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_CUSPP", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.CUSS_AFP);
                    cmd.Parameters.Add("In_Fec_Afiliacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FEC_AFILIACION_AFP);

                    cmd.Parameters.Add("In_Id_Tipo_Comision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_COMISION_SEGURO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Banco_CTS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_CTS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Cuenta_CTS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CUENTA_BANCO_CTS);
                    cmd.Parameters.Add("In_Moneda", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.MONEDA_BANCO_CTS);
                    cmd.Parameters.Add("In_Reg_Laboral", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.REG_LABORAL);
                    cmd.Parameters.Add("In_Reg_Pension", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.REG_PENSION);
                    cmd.Parameters.Add("In_Nro_ESSSALUD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_ESSALUD);
                    cmd.Parameters.Add("In_Nro_IMEI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.IMEI_CELULAR);

                    cmd.Parameters.Add("In_Cant_Dias_Vacacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.CANT_DIAS_VACACION);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_PersonaNatural", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[39].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[40].Value.ToString().Trim());
                    result.Add("XPERSONA_NATURAL", CShrapEncryption.EncryptString(cmd.Parameters[41].Value.ToString(), VariablesWeb.AuthKey));
                    result.Add("XID_TRABAJADOR", o_Trabajador.XID_TRABAJADOR);

                    return result;
                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_LAB_TRABAJADOR(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_LAB_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Contrato_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CONTRATO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador_Info_Finanza", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TRABAJADOR_INFO_FINANZA, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Estado_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_ESTADO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Resolución", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_RESOLUCION);
                    cmd.Parameters.Add("In_Nro_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.DESC_RESOLUCION);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CARGO_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Plaza", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.NRO_PLAZA);
                    cmd.Parameters.Add("In_Fecha_Inicio_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fecha_Fin_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_FIN);
                    cmd.Parameters.Add("In_Id_Condicion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CONDICION_LABORAL, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TIPO_CONTRATO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Profesion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_PROFESION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Nro_Plaza", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Sede_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_SEDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Dire_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_DIRECCION_MTC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cooor_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Nivel_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_NIVEL_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Sede_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_SEDE_RRHH, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Dire_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_DIRECCION_MTC_RRHH, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cooor_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Nivel_CFisico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_NIVEL_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_BancoSueldo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_SUELDO).ToString();
                    cmd.Parameters.Add("In_Id_Bancosueldo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_SUELDO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TIpo_Cuenta", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_CUENTA_BANCO_SUELDO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Cuenta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_BANCO_SUELDO);
                    cmd.Parameters.Add("In_Cuenta_CCI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_CCI_BANCO_SUELDO);
                    cmd.Parameters.Add("In_Flg_Banco_AFP", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_AFP);
                    cmd.Parameters.Add("In_Id_Banco_AFP", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_AFP, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_CUSPP", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.CUSS_AFP);
                    cmd.Parameters.Add("In_Fec_Afiliacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.FEC_AFILIACION_AFP);

                    cmd.Parameters.Add("In_Id_Tipo_Comision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_COMISION_SEGURO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Banco_CTS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_CTS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Cuenta_CTS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CUENTA_BANCO_CTS);
                    cmd.Parameters.Add("In_Moneda", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.MONEDA_BANCO_CTS);
                    cmd.Parameters.Add("In_Reg_Laboral", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.REG_LABORAL);
                    cmd.Parameters.Add("In_Reg_Pension", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.REG_PENSION);
                    cmd.Parameters.Add("In_Nro_ESSSALUD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_ESSALUD);
                    cmd.Parameters.Add("In_Nro_IMEI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Trabajador.o_GEND_TRABAJADOR_INFO_FINANZA.IMEI_CELULAR);

                    cmd.Parameters.Add("In_Cant_Dias_Vacacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.CANT_DIAS_VACACION);                    

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("Out_Id_PersonaNatural", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[41].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[42].Value.ToString().Trim());
                    result.Add("XPERSONA_NATURAL", CShrapEncryption.EncryptString(cmd.Parameters[43].Value.ToString(), VariablesWeb.AuthKey));
                    result.Add("XID_TRABAJADOR", o_Trabajador.XID_TRABAJADOR);

                    return result;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_get_DatosContrato(string XID_CONTRATO_TRABAJADOR = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_HCONTRATO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_HContrato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_CONTRATO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_HContrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRABAJADOR o_T_GENM_TRABAJADOR = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        o_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_T_GENM_TRABAJADOR.XID_CONTRATO_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_CONTRATO_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.XID_HTRABAJADOR = CShrapEncryption.EncryptString(dr["ID_HTRABAJADOR"].ToString(), VariablesWeb.AuthKey);

                        o_T_GENM_TRABAJADOR.XID_SEDE = CShrapEncryption.EncryptString(dr["ID_SEDE_CONTRATO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_SEDE_CONTRATO = DataUtil.NullString(dr["DESC_SEDE_CONTRATO"]);

                        o_T_GENM_TRABAJADOR.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_DIRECCION_MTC = DataUtil.NullString(dr["DESC_DIRECCION_MTC"]);
                        o_T_GENM_TRABAJADOR.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_COORDINACION_MTC = DataUtil.NullString(dr["DESC_COORDINACION_MTC"]);

                        o_T_GENM_TRABAJADOR.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_CONDICION_LABORAL = DataUtil.NullString(dr["DESC_CONDICION_LABORAL"]);

                        o_T_GENM_TRABAJADOR.XID_CONDICION_LABORAL = CShrapEncryption.EncryptString(dr["ID_CONDICION_LABORAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_TIPO_CONTRATO = DataUtil.NullString(dr["DESC_TIPO_CONTRATO"]);

                        o_T_GENM_TRABAJADOR.XID_CARGO_DGAC = CShrapEncryption.EncryptString(dr["ID_CARGO_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_CARGO = DataUtil.NullString(dr["DESC_CARGO"]);

                        o_T_GENM_TRABAJADOR.DESC_FECHA_CONTRATO = DataUtil.NullString(dr["DESC_FECHA_CONTRATO"]);

                        o_T_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);

                        o_T_GENM_TRABAJADOR.NUM_CONTRATO = DataUtil.NullString(dr["NUM_CONTRATO"]);
                        o_T_GENM_TRABAJADOR.FEC_CONTRATO = DataUtil.NullString(dr["FEC_CONTRATO"].ToString()).Length == 0 ? "" : Convert.ToDateTime(dr["FEC_CONTRATO"]).ToString("dd/MM/yyy");
                        o_T_GENM_TRABAJADOR.FEC_FIN = DataUtil.NullString(dr["FEC_FIN"].ToString()).Length == 0 ? "" : Convert.ToDateTime(dr["FEC_FIN"]).ToString("dd/MM/yyyy");

                        o_T_GENM_TRABAJADOR.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"]);
                        o_T_GENM_TRABAJADOR.ANEXO = DataUtil.NullString(dr["ANEXO"]);

                        o_T_GENM_TRABAJADOR.COD_PER_CAS_AEREO = DataUtil.NullString(dr["COD_PER_CAS_AEREO"]);

                        o_T_GENM_TRABAJADOR.XID_SEDE_RRHH = CShrapEncryption.EncryptString(dr["ID_SEDE_RRHH"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_SEDE_RRHH = DataUtil.NullString(dr["DESC_SEDE_RRHH"]);

                        o_T_GENM_TRABAJADOR.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_DIRECCION_MTC_RRHH = DataUtil.NullString(dr["DESC_DIRECCION_MTC_RRHH"]);
                        o_T_GENM_TRABAJADOR.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_COORDINACION_MTC_RRHH = DataUtil.NullString(dr["DESC_COORDINACION_MTC_RRHH"]);


                        o_T_GENM_TRABAJADOR.XID_NIVEL_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_NIVEL_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_NIVEL_TRABAJADOR = DataUtil.NullString(dr["DESC_NIVEL_TRABAJADOR"].ToString());

                        o_T_GENM_TRABAJADOR.XID_PROFESION = CShrapEncryption.EncryptString(dr["ID_PROFESION"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_PROFESION = DataUtil.NullString(dr["DESC_PROFESION"]);

                        o_T_GENM_TRABAJADOR.FEC_CESE_CONTRATO = DataUtil.NullString(dr["FEC_CESE_CONTRATO"].ToString()).Length == 0 ? "" : Convert.ToDateTime(dr["FEC_CESE_CONTRATO"]).ToString("dd/MM/yyyy");
                        o_T_GENM_TRABAJADOR.FEC_RESOLUCION = DataUtil.NullString(dr["FEC_RESOLUCION"].ToString()).Length == 0 ? "" : Convert.ToDateTime(dr["FEC_RESOLUCION"]).ToString("dd/MM/yyyy");

                        o_T_GENM_TRABAJADOR.DESC_RESOLUCION = DataUtil.NullString(dr["NUMERO_RESOLUCION"]);

                        o_T_GENM_TRABAJADOR.XID_ESTADO_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_ESTADO_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_ESTADO_TRABAJADOR = DataUtil.NullString(dr["DESC_ESTADO_TRABAJADOR"]);

                        o_T_GENM_TRABAJADOR.XID_TRABAJADOR_INFO_FINANZA = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_INFO_FINANZA"].ToString(), VariablesWeb.AuthKey);

                        o_T_GENM_TRABAJADOR.FLG_BANCO_SUELDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_BANCO_SUELDO"]));
                        o_T_GENM_TRABAJADOR.DES_FLG_BANCO_SUELDO = DataUtil.NullString(dr["DES_FLG_BANCO_SUELDO"]);

                        o_T_GENM_TRABAJADOR.XID_HPJ_BANCO_SUELDO = DataUtil.NullString(dr["ID_HPJ_BANCO_SUELDO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_HPJ_BANCO_SUELDO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.RAZON_SOCIAL_BANCO_SUELDO = DataUtil.NullString(dr["RAZON_SOCIAL_BANCO_SUELDO"]);

                        o_T_GENM_TRABAJADOR.XID_HPJ_BANCO_AFP = DataUtil.NullString(dr["ID_HPJ_AFP"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_HPJ_AFP"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.RAZON_SOCIAL_AFP = DataUtil.NullString(dr["RAZON_SOCIAL_AFP"]);

                        o_T_GENM_TRABAJADOR.XID_TIPO_CUENTA_BANCO_SUELDO = DataUtil.NullString(dr["ID_TIPO_CUENTA_BANCO_SUELDO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_CUENTA_BANCO_SUELDO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_TIPO_CUENTA_BANCO_SUELDO = DataUtil.NullString(dr["DESC_TIPO_CUENTA_BANCO_SUELDO"]);

                        o_T_GENM_TRABAJADOR.NRO_CTA_BANCO_SUELDO = DataUtil.NullString(dr["NRO_CTA_BANCO_SUELDO"]);
                        o_T_GENM_TRABAJADOR.NRO_CTA_CCI_BANCO_SUELDO = DataUtil.NullString(dr["NRO_CTA_CCI_BANCO_SUELDO"]);

                        o_T_GENM_TRABAJADOR.XID_HPJ_BANCO_CTS = DataUtil.NullString(dr["ID_HPJ_BANCO_CTS"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_HPJ_BANCO_CTS"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.RAZON_SOCIAL_CTS = DataUtil.NullString(dr["RAZON_SOCIAL_CTS"]);


                        o_T_GENM_TRABAJADOR.FLG_BANCO_AFP = Convert.ToBoolean(Convert.ToInt16(dr["FLG_BANCO_AFP"]));
                        o_T_GENM_TRABAJADOR.DES_FLG_BANCO_AFP = DataUtil.NullString(dr["DES_FLG_BANCO_AFP"]);

                        o_T_GENM_TRABAJADOR.CUSSPP_AFP = DataUtil.NullString(dr["CUSPP_AFP"]);

                        o_T_GENM_TRABAJADOR.FEC_AFILIACION_AFP = DataUtil.NullString(dr["FEC_AFILIACION_AFP"].ToString()).Length == 0 ? "" : Convert.ToDateTime(dr["FEC_AFILIACION_AFP"]).ToString("dd/MM/yyyy");

                        o_T_GENM_TRABAJADOR.XID_TIPO_COMISION_SEGURO = DataUtil.NullString(dr["ID_TIPO_COMISION_SEGURO"].ToString()).Length == 0 ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_COMISION_SEGURO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.DESC_TIPO_COMISION_SEGURO = DataUtil.NullString(dr["DESC_TIPO_COMISION_SEGURO"]);

                        o_T_GENM_TRABAJADOR.NRO_CTA_BANCO_CTS = DataUtil.NullString(dr["NRO_CTA_BANCO_CTS"].ToString());
                        o_T_GENM_TRABAJADOR.MONEDA_BANCO_CTS = DataUtil.NullString(dr["MONEDA_BANCO_CTS"].ToString());
                        o_T_GENM_TRABAJADOR.REG_LABORAL = DataUtil.NullString(dr["REG_LABORAL"].ToString());
                        o_T_GENM_TRABAJADOR.REG_PENSION = DataUtil.NullString(dr["REG_PENSION"].ToString());
                        o_T_GENM_TRABAJADOR.NRO_ESSALUD = DataUtil.NullString(dr["NRO_ESSALUD"].ToString());
                        o_T_GENM_TRABAJADOR.IMEI_CELULAR = DataUtil.NullString(dr["IMEI_CELULAR"].ToString());
                        o_T_GENM_TRABAJADOR.NRO_PLAZA = DataUtil.NullString(dr["NRO_PLAZA"].ToString());

                        o_T_GENM_TRABAJADOR.FLG_CESE_CONTRATO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CESE_CONTRATO"]));

                        o_T_GENM_TRABAJADOR.CANT_DIAS_VACACION = DataUtil.ObjectToIntTryParse(dr["CANT_DIAS_VACACION"]);
                    }

                    cn.Close();
                    return o_T_GENM_TRABAJADOR;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_CESE_CONTRATO (T_GENM_TRABAJADOR obj_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CESE_CONTRATO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ContratoTrabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(obj_Trabajador.XID_CONTRATO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(obj_Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Cese", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(obj_Trabajador.FEC_CESE);
                    cmd.Parameters.Add("In_Obs_Cese", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(obj_Trabajador.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_Trabajador.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public T_GENM_CONTRATO_TRABAJADOR PRD_MSELEC_CESE(T_GENM_TRABAJADOR O_T_GENM_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELEC_CESE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contrato_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(O_T_GENM_TRABAJADOR.XID_CONTRATO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cese", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CONTRATO_TRABAJADOR o_T_GENM_CONTRATO_TRABAJADOR = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_CONTRATO_TRABAJADOR = new T_GENM_CONTRATO_TRABAJADOR();
                        o_T_GENM_CONTRATO_TRABAJADOR.FECHA_CESE = DataUtil.NullString(dr["FEC_CESE_CONTRATO"].ToString());
                        o_T_GENM_CONTRATO_TRABAJADOR.OBSERVACION_CESE = DataUtil.NullString(dr["OBS_CESE_CONTRATO"].ToString().Trim());
                    }

                    cn.Close();
                    return o_T_GENM_CONTRATO_TRABAJADOR;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> PRD_PAGINA_TRABAJADOR_RRHH(string NOMBRE_COMPLETO, string ESTADO_TRABAJADOR, string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA, string XID_CONDICION_LABORAL, string XID_TIPO_CONTRATO ,int NumPag, int CantRegxPag )
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAGINA_TRABAJADOR_RRHH", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Estado_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(ESTADO_TRABAJADOR).Length==0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(ESTADO_TRABAJADOR.Trim(), VariablesWeb.AuthKey));;
                    cmd.Parameters.Add("In_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_DIRECCION_MTC);
                    cmd.Parameters.Add("In_CoordinacionTecnica", OracleDbType.Int32, ParameterDirection.Input).Value =  DataUtil.ObjectToInt32(XID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_CondicionLaboral", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(XID_CONDICION_LABORAL).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_CONDICION_LABORAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Tipo_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(XID_TIPO_CONTRATO).Length==0 ? "0": XID_TIPO_CONTRATO.Trim();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> T_GENM_TRABAJADORES = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_T_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TRABAJADOR.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_T_GENM_TRABAJADOR.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.NOMBRE_COMPLETO = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_TRABAJADOR.CARGO = dr["CARGO"].ToString();
                        o_T_GENM_TRABAJADOR.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString();
                        o_T_GENM_TRABAJADOR.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString();
                        o_T_GENM_TRABAJADOR.ESPECIALIDAD = dr["DESC_ESPECIALIDAD"].ToString();
                        o_T_GENM_TRABAJADOR.CONTRATO = dr["DESC_CONTRATO"].ToString();
                        o_T_GENM_TRABAJADOR.ANIO_INGRESO = dr["ANIO_INGRESO"].ToString();
                        o_T_GENM_TRABAJADOR.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_TRABAJADOR.LOGIN = dr["LOGIN"].ToString();

                        o_T_GENM_TRABAJADOR.ID_ESTADO_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_ESTADO_TRABAJADOR"]);
                        o_T_GENM_TRABAJADOR.DESC_ESTADO_TRABAJADOR = DataUtil.NullString(dr["DESC_ESTADO_TRABAJADOR"]);
                        o_T_GENM_TRABAJADOR.DESC_COLOR_TRABAJADOR = DataUtil.NullString(dr["DESC_COLOR_TRABAJADOR"]);

                        o_T_GENM_TRABAJADOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_T_GENM_TRABAJADOR.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_T_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_T_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        T_GENM_TRABAJADORES.Add(o_T_GENM_TRABAJADOR);
                    }

                    cn.Close();
                    return T_GENM_TRABAJADORES;
                }
            }
        }

        public Dictionary<string, object> prd_valida_vacacion(T_GENM_TRABAJADOR o_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_valida_vacacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_PersonaNatural", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contrato_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_CONTRATO_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_CONTRATO);
                    cmd.Parameters.Add("In_Fecha_Fin_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Trabajador.FEC_FIN);                    
                    cmd.Parameters.Add("In_Cant_Dias_Vacacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Trabajador.CANT_DIAS_VACACION);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_Trabajador.ID_USUARIO_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("XPERSONA_NATURAL", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString(), VariablesWeb.AuthKey));
                    result.Add("XID_TRABAJADOR", o_Trabajador.XID_TRABAJADOR);

                    return result;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_area(int Id_Datos_Rai, int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_select_ct_area", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Datos_Rai;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_TGENM_COORDINACION_TECNICA.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();                        
                        T_GENM_COORDINACION_TECNICAS.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return T_GENM_COORDINACION_TECNICAS;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_rai(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_select_ct_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_TGENM_COORDINACION_TECNICA.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        T_GENM_COORDINACION_TECNICAS.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return T_GENM_COORDINACION_TECNICAS;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_Get_Trabajador(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_GET_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRABAJADOR o_Genm_Trabajador = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Trabajador = new T_GENM_TRABAJADOR();
                        o_Genm_Trabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.XID_CARGO_DGAC = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.ID_TIPO_CARGO_DGAC = DataUtil.ObjectToInt(dr["ID_TIPO_CARGO_DGAC"]);
                        o_Genm_Trabajador.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Trabajador.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Trabajador.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Trabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Trabajador.DESC_COORDINACION_MTC = DataUtil.ObjectToString(dr["DESC_COORDINACION_TECNICA"]);
                        o_Genm_Trabajador.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Trabajador.DESC_CARGO_DGAC = DataUtil.ObjectToString(dr["DESC_CARGO_DGAC"]);
                        o_Genm_Trabajador.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Trabajador;
                }
            }
        }
    }
}

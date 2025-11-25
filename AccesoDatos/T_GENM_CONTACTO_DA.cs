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
    public class T_GENM_CONTACTO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_CONTACTO> prd_pagina_Contacto(string Id_Persona_juridica, string filtro_Nombre, string filtro_Apellidos, int hdPag_otragrilla, int hdRegxPag_otragrilla)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = hdPag_otragrilla;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = hdRegxPag_otragrilla;
                    cmd.Parameters.Add("In_Filtro_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro_Nombre;
                    cmd.Parameters.Add("In_Filtro_Apellidos", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro_Apellidos;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_CONTACTO.APELLIDOS = dr["APELLIDOS"].ToString().Trim();
                        o_TGENM_CONTACTO.CORREO = dr["CORREO"].ToString().Trim();
                        o_TGENM_CONTACTO.CARGO_DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CONTACTO.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();
                        //o_TGENM_CONTACTO.XTIPO_USUARIO = tipo_usuario;

                        o_TGENM_CONTACTO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_CONTACTO.TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString().Trim();

                        o_TGENM_CONTACTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

        public List<BEAutocomplete> prd_lista_contacto_emp(string XPERSONA_JURIDICA,string CRITERIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_lista_contacto_emp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Criterio", OracleDbType.Varchar2, ParameterDirection.Input).Value = CRITERIO.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_NATURAL = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_NATURAL = new BEAutocomplete();
                        o_TGENM_PERSONA_NATURAL.value = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_NATURAL.label = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.NUMERO = dr["TELEFONO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_NATURAL.XCARGO_DETALLE = dr["DESCRIPCION_CARGO"].ToString().Trim();
                        l_TGENM_PERSONA_NATURAL.Add(o_TGENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_NATURAL;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_select_personas(string txtNombres, string txtApePaterno, string txtApeMaterno, string txtNro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_Lista_PerNat_Activo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNombres.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_APaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtApePaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_AMaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtApeMaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_PersonaNatural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> l_TGENM_PERSONA_NATURAL = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_TGENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_TGENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_NATURAL.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"].ToString().Trim());
                        o_TGENM_PERSONA_NATURAL.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        l_TGENM_PERSONA_NATURAL.Add(o_TGENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_NATURAL;
                }
            }
        }

        public List<BEAutocomplete> prd_select_personas(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_filtro_Persona", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Apellido_com", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_NATURAL = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_NATURAL = new BEAutocomplete();
                        o_TGENM_PERSONA_NATURAL.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_NATURAL.label = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_TGENM_PERSONA_NATURAL.Add(o_TGENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_NATURAL;
                }
            }
        }

        public List<BEAutocomplete> prd_BuscaPersonaJuridica(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_BuscaPersonaJuridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_JURIDICA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_JURIDICA = new BEAutocomplete();
                        o_TGENM_PERSONA_JURIDICA.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.label = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_TGENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_JURIDICA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_contacto(T_GENM_CONTACTO o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XPERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_contacto.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_REG;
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

        public T_GENM_CONTACTO prd_detalle_contacto(T_GENM_CONTACTO o_Genm_Contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Contacto.XCONTACTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTACTO obj_Genm_Contacto = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Contacto = new T_GENM_CONTACTO();
                        obj_Genm_Contacto.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Contacto.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Contacto.XPERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Contacto.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Contacto.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Contacto.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Contacto.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                        obj_Genm_Contacto.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString();
                        obj_Genm_Contacto.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                    }

                    cn.Close();
                    return obj_Genm_Contacto;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_contacto(T_GENM_CONTACTO o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_actualiza_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCONTACTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_contacto.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_elimna_contacto(T_GENM_CONTACTO o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_eliminar_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCONTACTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_pers_natural_doc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Nro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = documento.Trim();
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        obj_Genm_Persona_Natural.ID_PERSONA_NATURAL = 0;
                        obj_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public List<T_GENM_CONTACTO> prd_select_contacto_cargo(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_contacto_cargo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Contacto_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_CONTACTO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

        public List<T_GENM_CONTACTO> prd_sel_dist_contacto_cargo(string XPERSONAJURIDICA, string XCONTACTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_dist_contacto_cargo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCONTACTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Contacto_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

        public List<string> prd_sel_contacto_ofic_refer(string X_CONTACTO, string XOFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_contacto_ofic_refer", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(X_CONTACTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XOFICIO_INSPECCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XCONTACTO = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        XCONTACTO.Add(o_TGENM_CONTACTO.XCONTACTO);
                    }

                    cn.Close();
                    return XCONTACTO;
                }
            }
        }

        public List<BEAutocomplete> prd_BuscaPersonaJuridicaCert(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_BuscaPersonaJuridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_JURIDICA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_JURIDICA = new BEAutocomplete();
                        o_TGENM_PERSONA_JURIDICA.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.label = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.ruc = dr["RUC"].ToString().Trim();
                        l_TGENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_JURIDICA;
                }
            }
        }


        //Solo Representantes Legales
        public List<T_GENM_CONTACTO> prd_pagina_Contacto_Rep_Legales(string Id_Persona_juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_contacto_RL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_CONTACTO.APELLIDOS = dr["APELLIDOS"].ToString().Trim();
                        o_TGENM_CONTACTO.CORREO = dr["CORREO"].ToString().Trim();
                        o_TGENM_CONTACTO.CARGO_DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CONTACTO.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();
                        //o_TGENM_CONTACTO.XTIPO_USUARIO = tipo_usuario;                        
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

        //Lista PersonaJuridica x Fase de Certificacion
        public List<BEAutocomplete> prd_BuscaPersonaJuridicaFase(string Filtro, string obj_OrdenFase)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_BuscaPersonaJuridicaFase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_OrdenFase", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj_OrdenFase.Trim().Length==0?"0" : CShrapEncryption.DecryptString(obj_OrdenFase.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_JuridicFase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_JURIDICA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_JURIDICA = new BEAutocomplete();
                        o_TGENM_PERSONA_JURIDICA.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.label = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_TGENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_CONTACTO> prd_select_contacto_oficio(string In_Id_PJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_select_contacto_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_PJ, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();                        
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_CONTACTO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

        public List<T_GENM_CONTACTO> prd_rpt_contacto_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_rpt_contacto_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XPERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_TGENM_CONTACTO.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["REPRESENTANTE"]);
                        o_TGENM_CONTACTO.CARGO_DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO"]);
                        o_TGENM_CONTACTO.TELEFONO = DataUtil.ObjectToStringTryParse(dr["TELEFONO"]);
                        o_TGENM_CONTACTO.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }

    }
}

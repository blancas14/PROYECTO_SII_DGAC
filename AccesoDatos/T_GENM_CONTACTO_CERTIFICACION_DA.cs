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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CONTACTO_CERTIFICACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_CONTACTO_CERTIFICACION> prd_pagina_Contacto(T_GENM_CERTIFICACION o_Genm_Certificacion, string filtro_Nombre, string filtro_Apellidos, int hdPag_otragrilla, int hdRegxPag_otragrilla)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_contacto_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Filtro_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = hdPag_otragrilla;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = hdRegxPag_otragrilla;
                    cmd.Parameters.Add("In_Filtro_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro_Nombre;
                    cmd.Parameters.Add("In_Filtro_Apellidos", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro_Apellidos;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO_CERTIFICACION> l_GENM_CONTACTO = new List<T_GENM_CONTACTO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO_CERTIFICACION o_TGENM_CONTACTO = new T_GENM_CONTACTO_CERTIFICACION();
                        o_TGENM_CONTACTO.XCONTACTO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CONTACTO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_CONTACTO.APELLIDOS = dr["APELLIDOS"].ToString().Trim();
                        o_TGENM_CONTACTO.CORREO = dr["CORREO"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        o_TGENM_CONTACTO.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();
                        o_TGENM_CONTACTO.CARGO_DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CONTACTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GENM_CONTACTO;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_contacto_certificacion(T_GENM_CONTACTO_CERTIFICACION o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_contacto_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XPERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_contacto.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public T_GENM_CONTACTO_CERTIFICACION prd_detalle_contacto(T_GENM_CONTACTO_CERTIFICACION o_Genm_Contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_contacto_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Contacto.XCONTACTO_CERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTACTO_CERTIFICACION obj_Genm_Contacto = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Contacto = new T_GENM_CONTACTO_CERTIFICACION();
                        obj_Genm_Contacto.XCONTACTO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CONTACTO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Contacto.XCERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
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

        public Dictionary<string, object> prd_actualiza_contacto(T_GENM_CONTACTO_CERTIFICACION o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_actualiza_contacto_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCONTACTO_CERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_contacto.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_contacto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_contacto.FEC_ACT;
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

        public Dictionary<string, object> prd_elimna_contacto(T_GENM_CONTACTO_CERTIFICACION o_contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_eliminar_contacto_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_contacto.XCONTACTO_CERTIFICACION, VariablesWeb.AuthKey);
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
                    cmd.Parameters.Add("In_Id_Nro_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = documento;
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

        public Dictionary<string, object> prd_inserta_contacto_ProcesoCertificacion(T_GENM_CONTACTO_CERTIFICACION o_Contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_contacto_proceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Contacto.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Contacto.XID_CONTACTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Contacto.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Contacto.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Contacto.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Contacto.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Contacto.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Contacto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Contacto.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public List<T_GENM_CONTACTO_CERTIFICACION> prd_pagina_Contacto_ProcesoCertificacion (string objProcesoCertificacion, int page = 0, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Get_ContactosProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objProcesoCertificacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contactos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTACTO_CERTIFICACION> l_GEND_CONTATO_PROCESO = new List<T_GENM_CONTACTO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO_CERTIFICACION o_TGENM_CONTACTO = new T_GENM_CONTACTO_CERTIFICACION();
                        o_TGENM_CONTACTO.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRE_CONTACTO = dr["NOMBRE_CONTACTO"].ToString().Trim();
                        o_TGENM_CONTACTO.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.CARGO = dr["DESCRIPCION"].ToString().Trim();
                        //o_TGENM_CONTACTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GEND_CONTATO_PROCESO.Add(o_TGENM_CONTACTO);
                    }

                    cn.Close();
                    return l_GEND_CONTATO_PROCESO;
                }
            }
        }


        //UPDATE LISTADO CONTACTOS

        public Dictionary<string, object> prd_Update_contacto_ProcesoCertificacion(XElement xEleContacto, int ID_USUARIO_REG, int ID_PERSONA_JURIDICA = 0, int ID_CERTIFICACION = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_update_contacto_proceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleContacto", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContacto.ToString();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CERTIFICACION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = '1';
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

    }
}
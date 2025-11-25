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
    public class T_GENM_PERSONA_NATURAL_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Paginamos la lista de personas Naturales*/

        public List<T_GENM_PERSONA_NATURAL> prd_sel_pag_persona_natural(string objNombres, string objAmaterno, string objApaterno, string objDocumento, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_persona_Natural_new", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = objNombres.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_APaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = objApaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_AMaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAmaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDocumento.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaNatural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> l_GENM_PERSONA_NATURAL = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        o_T_GENM_PERSONA_NATURAL.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_T_GENM_PERSONA_NATURAL.PAIS = dr["PAIS"].ToString().Trim();
                        o_T_GENM_PERSONA_NATURAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_PERSONA_NATURAL.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_PERSONA_NATURAL.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_NATURAL;
                }
            }
        }


        public List<T_GENM_PERSONA_NATURAL> prd_pagina_PersonaNatural(string filtro, string filtroMat, string filtroPat, string filtroDoc, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_persona_Natural_new", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_APaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtroMat.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_AMaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtroPat.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtroDoc.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaNatural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> l_GENM_PERSONA_NATURAL = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_TGENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_TGENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey); 
                        o_TGENM_PERSONA_NATURAL.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        o_TGENM_PERSONA_NATURAL.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"].ToString().Trim());
                        o_TGENM_PERSONA_NATURAL.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.PAIS = dr["PAIS"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString().Trim();
                        o_TGENM_PERSONA_NATURAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_PERSONA_NATURAL.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_PERSONA_NATURAL.Add(o_TGENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_NATURAL;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_Persona_Natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_natural.APELLIDO_MATERNO).ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;                    
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;

                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_actualiza_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_Persona_Natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_natural.APELLIDO_MATERNO).ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO== null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }


        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_persona_natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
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
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO = dr["FECHA_NACIMIENTO"].ToString().Trim();

                        obj_Genm_Persona_Natural.CORREO_AVSEC = dr["CORREO_AVSEC"].ToString().Trim();

                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public Dictionary<string, object> prd_UpdateDatosPN(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_Update_DatosPN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    //cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    //cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    //cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public T_GENM_PERSONA_NATURAL prd_lista_persona_dni(int Id_TipoDocumento, string NumeroDocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_persona_dni", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_TipoDocumento);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();                        
                        obj_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public T_GENM_PERSONA_NATURAL prd_lista_persona_prevalidacion(int Id_TipoDocumento, string NumeroDocumento, int Id_Pais)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_LISTA_PERS_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_TipoDocumento);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Pais);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        obj_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_PN_DGAC(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_Persona_Natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_natural.APELLIDO_MATERNO).ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;

                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);

                    cmd.Parameters.Add("Out_Id_Persona_Natural", OracleDbType.Int32, 8).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());
                    result.Add("In_Id_Persona_Natural", cmd.Parameters[22].Value.ToString());

                    cn.Close();
                    return result;
                }
            }
        }

        /// <summary>
        /// Inserta Datos de la Persona Natural - Consultados desde RENIEC
        /// </summary>
        /// <param name="o_Genm_Persona_natural"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insert_Datos_PN_Reniec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_insert_Datos_PN_Reniec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaNatural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO.Trim();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.NOMBRE);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_DireccionReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.DIRECCION_RENIEC);
                    cmd.Parameters.Add("In_EstadoCivilReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.XTIPOESTADOCIVIL);
                    cmd.Parameters.Add("In_RestriccionReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.RESTRICCION);
                    cmd.Parameters.Add("In_DescUbigeoReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.UBIGEO);
                    cmd.Parameters.Add("In_Foto_Reniec", OracleDbType.Blob, ParameterDirection.Input).Value = o_Genm_Persona_natural.FOTO_RENIEC;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        /// <summary>
        /// PAGINA LA PERSONA NATURAL
        /// </summary>
        /// <param name="o_Genm_Persona_natural"></param>
        /// <returns></returns>
        public T_GENM_PERSONA_NATURAL prd_pagina_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SELECT_PERSONA_NATURAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO.Trim();
                    cmd.Parameters.Add("Out_Cur_PersonaNatural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        obj_Genm_Persona_Natural.ID_PERSONA_NATURAL = 0;
                        obj_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        obj_Genm_Persona_Natural.FEC_CONSULTA_RENIEC = DataUtil.ObjectToDateTimeNull(dr["FEC_CONSULTA_RENIEC"]);
                        obj_Genm_Persona_Natural.FEC_PROX_CONSULTA_RENIEC = DataUtil.ObjectToDateTimeNull(dr["FEC_PROX_CONSULTA_RENIEC"]);
                        obj_Genm_Persona_Natural.FOTO_RENIEC = obj_Genm_Persona_Natural.FEC_PROX_CONSULTA_RENIEC == null ? null : (byte[])dr["FOTO_RENIEC"];

                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = DataUtil.NullString(dr["DESC_ESTADO_CIVIL_RENIEC"]);
                        obj_Genm_Persona_Natural.RESTRICCION = DataUtil.NullString(dr["DESC_RESTRICCION_RENIEC"]);
                        obj_Genm_Persona_Natural.UBIGEO = DataUtil.NullString(dr["DESC_UBIGEO_RENIEC"]);
                        obj_Genm_Persona_Natural.DIRECCION_RENIEC = DataUtil.NullString(dr["DESC_DIRECCION_RENIEC"]);

                    }

                    return obj_Genm_Persona_Natural;
                }
            }
        }

        /// <summary>
        /// REGISTRA DATOS DE LA PERSONA NATURAL ESCALAFON 
        /// </summary>
        /// <param name="o_GENM_PERSONA_NATURAL"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insertar_PN_Escalafon(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_insertar_PN_Escalafon", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaNatural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO.Trim();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.NOMBRE);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_MATERNO);

                    cmd.Parameters.Add("In_Correo_Electronico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.CORREO);
                    cmd.Parameters.Add("In_Correo_Institucional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.CORREO_INSTITUCIONAL);

                    cmd.Parameters.Add("In_DireccionReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.DIRECCION_RENIEC);
                    cmd.Parameters.Add("In_UbigeoReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO_RENIEC, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.TELEFONO);
                    cmd.Parameters.Add("In_Celular", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.CELULAR);
                    cmd.Parameters.Add("In_RUC", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.RUC);

                    cmd.Parameters.Add("In_Direccion_Actual", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.DIRECCION);
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TelefonoAdicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.TELEFONO_ADICIONAL);

                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.FECHA_NACIMIENTO);
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_UbigeoNacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO_NAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_GrupoSanguineo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.GRUPO_SANGUINEO);

                    cmd.Parameters.Add("In_EstadoCivil", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NivelEducativo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NIVEL_EDUCATIVO, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Reniec", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_IMG_RENIEC).ToString();

                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("Out_Persona_Natural", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Trabajador", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    //Datos RENIEC
                    cmd.Parameters.Add("In_EstadoCivilReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.ESTADO_CIVIL);
                    cmd.Parameters.Add("In_RestriccionReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.RESTRICCION);
                    cmd.Parameters.Add("In_DescUbigeoReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.DESC_UBIGEO_RENIEC);
                    cmd.Parameters.Add("In_Fec_ConsultaReniec", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC);
                    cmd.Parameters.Add("In_Fec_ProxConsultaReniec", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC) == null ? null : DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_PROX_CONSULTA_RENIEC);
                    cmd.Parameters.Add("In_Foto_Reniec", OracleDbType.Blob, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC) == null ? null : o_Genm_Persona_natural.FOTO_RENIEC;

                    cmd.Parameters.Add("In_CodigoPersonal", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.CODIGO_OACI);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[30].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[31].Value.ToString().Trim());

                    result.Add("XPERSONA_NATURAL", CShrapEncryption.EncryptString(cmd.Parameters[32].Value.ToString(), VariablesWeb.AuthKey));
                    result.Add("XID_TRABAJADOR", CShrapEncryption.EncryptString(cmd.Parameters[33].Value.ToString(), VariablesWeb.AuthKey));

                    cn.Close();
                    return result;
                }
            }
        }

        /// <summary>
        /// Obtiene el detalle de la persona Natural - Escalafón
        /// </summary>
        /// <param name="o_Genm_Persona_natural"></param>
        /// <returns></returns>
        public T_GENM_PERSONA_NATURAL PRD_MSELECT_PN_ESCALAFON(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_PN_ESCALAFON", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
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
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO = dr["FECHA_NACIMIENTO"].ToString().Trim();

                        obj_Genm_Persona_Natural.DIRECCION2 = DataUtil.NullString(dr["DIRECCION2"]);
                        obj_Genm_Persona_Natural.DIRECCION_RENIEC = DataUtil.NullString(dr["DESC_DIRECCION_RENIEC"]);

                        obj_Genm_Persona_Natural.XDEPARTAMENTO_RENIEC = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO_RENIEC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA_RENIEC = CShrapEncryption.EncryptString(dr["ID_PROVINCIA_RENIEC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO_RENIEC = CShrapEncryption.EncryptString(dr["UBIGEO_RENIEC"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_Genm_Persona_Natural.CELULAR = DataUtil.NullString(dr["NUM_CELULAR"]);
                        obj_Genm_Persona_Natural.RUC = DataUtil.NullString(dr["NUM_RUC"]);

                        obj_Genm_Persona_Natural.XDEPARTAMENTO_NAC = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO_NAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA_NAC = CShrapEncryption.EncryptString(dr["ID_PROVINCIA_NAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO_NAC = CShrapEncryption.EncryptString(dr["UBIGEO_NACIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_Genm_Persona_Natural.GRUPO_SANGUINEO = DataUtil.NullString(dr["GRUPO_SANGUINEO"]);

                        obj_Genm_Persona_Natural.XID_NIVEL_EDUCATIVO = CShrapEncryption.EncryptString(dr["ID_NIVEL_EDUCATIVO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_Genm_Persona_Natural.FLG_IMG_RENIEC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FOTO_RENIEC"].ToString().Trim()));

                        obj_Genm_Persona_Natural.FEC_CONSULTA_RENIEC = DataUtil.ObjectToDateTimeNull(dr["FEC_CONSULTA_RENIEC"]);

                        obj_Genm_Persona_Natural.CODIGO_OACI = DataUtil.NullStringUpper(dr["COD_PER_CAS_AEREO"]);

                        obj_Genm_Persona_Natural.STR_FOTO_RENIEC = obj_Genm_Persona_Natural.FEC_CONSULTA_RENIEC == null ? "https://via.placeholder.com/151" : "data:image/png;base64," + Convert.ToBase64String((byte[])dr["FOTO_RENIEC"]);
                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }


        /// <summary>
        /// REGISTRA DATOS DE LA PERSONA NATURAL ESCALAFON - FAMILIAR
        /// </summary>
        /// <param name="o_GENM_PERSONA_NATURAL"></param>
        /// <returns></returns>
        public Dictionary<string, object> prd_insertar_PN_Escalafon_Familiar(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_Insert_PN_Familiar", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_PersonaParentesco", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_PERSONA_PARENTESCO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_ConicidoParentesco", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_CONOCIDO_PARENTESCO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_PersonaNatural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Parentesco", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_PARENTESCO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO.Trim();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.NOMBRE);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.APELLIDO_MATERNO);

                    cmd.Parameters.Add("In_Correo_Electronico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.CORREO);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.DIRECCION);
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.TELEFONO);
                    cmd.Parameters.Add("In_TelefonoAdicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.TELEFONO_ADICIONAL);
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.FECHA_NACIMIENTO);
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_EstadoCivil", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Flg_Reniec", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(false).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("Out_Persona_Natural", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Trabajador", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    //Datos RENIEC
                    cmd.Parameters.Add("In_EstadoCivilReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.ESTADO_CIVIL);
                    cmd.Parameters.Add("In_RestriccionReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.RESTRICCION);
                    cmd.Parameters.Add("In_DescUbigeoReniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Persona_natural.DESC_UBIGEO_RENIEC);
                    cmd.Parameters.Add("In_Fec_ConsultaReniec", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC);
                    cmd.Parameters.Add("In_Fec_ProxConsultaReniec", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC) == null ? null : DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_PROX_CONSULTA_RENIEC);
                    cmd.Parameters.Add("In_Foto_Reniec", OracleDbType.Blob, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FEC_CONSULTA_RENIEC) == null ? null : o_Genm_Persona_natural.FOTO_RENIEC;

                    cmd.Parameters.Add("In_Direccion_Reniec", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_natural.DIRECCION_RENIEC);

                    //CONTACTO RESPONSABLE

                    cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_RESPONSABLE).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[26].Value.ToString().Trim());

                    result.Add("XPERSONA_NATURAL", CShrapEncryption.EncryptString(cmd.Parameters[27].Value.ToString(), VariablesWeb.AuthKey));
                    result.Add("XID_TRABAJADOR", CShrapEncryption.EncryptString(cmd.Parameters[28].Value.ToString(), VariablesWeb.AuthKey));

                    cn.Close();
                    return result;
                }
            }
        }
        public T_GENM_PERSONA_NATURAL prd_detalle_persona_ide(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_detalle_persona_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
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
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO = dr["FECHA_NACIMIENTO"].ToString().Trim();

                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_email_persona(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_email_persona", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
        public List<T_GENM_PERSONA_NATURAL> prd_pagina_persona_avs(int Id_Persona_Juridica, string nombre_completo, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_SEGURIDAD.prd_pagina_persona_avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(nombre_completo).ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> l_Persona = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Persona.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_Persona.TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["TIPO_DOCUMENTO"]);
                        o_Persona.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_Persona.Add(o_Persona);
                    }

                    cn.Close();
                    return l_Persona;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_persona_usuario(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Perfil, int Id_Tipo_suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_inserta_persona_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_DEPENDENCIA_ATS;
                    cmd.Parameters.Add("In_Cod_Dependencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.CODIGO_DEPENDENCIA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_suceso;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
        public T_GENM_PERSONA_NATURAL prd_get_user_nav_ssp(string Id_Usuario, int Id_PJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_user_nav_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Usuario, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_PJ;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_NATURAL o_Persona = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Persona.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Persona.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_Persona.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Persona.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Persona.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_Persona.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_Persona.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_Persona.NUM_CELULAR = DataUtil.ObjectToStringTryParse(dr["NUM_CELULAR"]);
                        o_Persona.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                        o_Persona.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Persona.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Persona.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Persona.o_GENM_USUARIO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Persona.o_GENM_USUARIO.ID_DEPENDENCIA_ATS = DataUtil.ObjectToIntTryParse(dr["ID_DEPENDENCIA_ATS"]);
                        o_Persona.o_GENM_USUARIO.CODIGO_DEPENDENCIA = DataUtil.ObjectToStringTryParse(dr["COD_DEPENDENCIA"]);
                        o_Persona.o_GENM_USUARIO.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(dr["ID_CONTACTO"]);
                        o_Persona.o_GENM_USUARIO.ID_USUARIO_DEPENDENCIA = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_DEPENDENCIA"]);
                    }

                    cn.Close();
                    return o_Persona;
                }
            }
        }
        public Dictionary<string, object> prd_update_persona_usuario(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Tipo_suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_persona_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CONTACTO;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_USUARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_USUARIO_DEPENDENCIA;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_DEPENDENCIA_ATS;
                    cmd.Parameters.Add("In_Cod_Dependencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.CODIGO_DEPENDENCIA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_suceso;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
        public T_GENM_PERSONA_NATURAL prd_get_user_ssp(string Id_Usuario, int Id_PJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_user_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Usuario, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_PJ;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_NATURAL o_Persona = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Persona.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Persona.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_Persona.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Persona.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Persona.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_Persona.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_Persona.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_Persona.NUM_CELULAR = DataUtil.ObjectToStringTryParse(dr["NUM_CELULAR"]);
                        o_Persona.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                        o_Persona.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Persona.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Persona.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Persona.o_GENM_USUARIO.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(dr["ID_CONTACTO"]);
                        
                    }

                    cn.Close();
                    return o_Persona;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_usuario_ssp(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Perfil, int Id_Tipo_suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_inserta_usuario_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_suceso;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_update_usuario_ssp(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural, int Id_Tipo_suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_usuario_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CONTACTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_suceso;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_email_avsec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_email_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_correo_avsec", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO_AVSEC;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_persona_avsec(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_persona_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_natural.APELLIDO_MATERNO).ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;

                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);
                    cmd.Parameters.Add("In_correo_avsec", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO_AVSEC;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_lista_director_dsa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICADO_INSTRUCTOR.prd_lista_director_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_lista_persona(string In_Criterio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICADO_INSTRUCTOR.prd_lista_persona", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public List<T_GENM_PERSONA_NATURAL> prd_get_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_MEDICO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public T_GENM_PERSONA_NATURAL prd_get_user_prevalidacion(string Id_Usuario, int Id_PJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_GET_USER_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Usuario, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_PJ;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    T_GENM_PERSONA_NATURAL o_Persona = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Persona.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Persona.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Persona.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Persona.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Persona.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_Persona.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                        o_Persona.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Persona.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_Persona.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_Persona.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_Persona.NUM_CELULAR = DataUtil.ObjectToStringTryParse(dr["NUM_CELULAR"]);
                        o_Persona.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                        o_Persona.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Persona.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Persona.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);               
                        o_Persona.o_GENM_USUARIO.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(dr["ID_CONTACTO"]);
                    }

                    cn.Close();
                    return o_Persona;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_usuario_prevalidacion(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_INSERT_USER_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_NACIONALIDAD;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_update_usuario_prevalidacion(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_UPDATE_USER_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CONTACTO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_NACIONALIDAD;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUM_CELULAR;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Persona_natural.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.o_GENM_USUARIO.ID_CARGO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

    }
}

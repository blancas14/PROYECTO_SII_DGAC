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
    public class T_GENM_PERSONA_JURIDICA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(string Filtro_Razon_Social, string Filtro_Ruc, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Razon_Social.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Ruc", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Ruc.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Personajuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_PERSONA_JURIDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.XTIPO = CShrapEncryption.EncryptString("PersonaJuridica", VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.XTIPO_USUARIO = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;

                }
            }
        }

        public T_GENM_PERSONA_JURIDICA prd_detalle_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_IdPersonajuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_JURIDICA obj_TMAE_PERSONAJURIDICA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                        obj_TMAE_PERSONAJURIDICA.ID_PERSONA_JURIDICA = 0;
                        obj_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.RUC = dr["RUC"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA = dr["DIRECCION_ALTERNATIVA"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.EMAIL = dr["EMAIL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.PAGINA_WEB = dr["PAGINA_WEB"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN = CShrapEncryption.EncryptString(dr["ID_PAIS_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.CODIGO_OACI = dr["CODIGO_OACI"].ToString().Trim();

                        obj_TMAE_PERSONAJURIDICA.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO = dr["DESC_DEPARTAMENTO"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_PROVINCIA = dr["DESC_PROVINCIA"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_DISTRITO = dr["DESC_DISTRITO"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_CONDICION = dr["DESC_CONDICION"].ToString().Trim();

                        obj_TMAE_PERSONAJURIDICA.TELEFONO1 = dr["TELEFONO1"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.TELEFONO2 = dr["TELEFONO2"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONALIDAD"].ToString().Trim()));
                        obj_TMAE_PERSONAJURIDICA.XFLG_NACIONALIDAD = dr["FLG_NACIONALIDAD"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_PERSONAJURIDICA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RAZON_SOCIAL;
                    cmd.Parameters.Add("In_Ruc", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RUC;
                    cmd.Parameters.Add("In_Nombre_Comercial", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION;
                    cmd.Parameters.Add("In_Direccion_Alternativa", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA;
                    cmd.Parameters.Add("In_Email", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.EMAIL;
                    cmd.Parameters.Add("In_Pagina_Web", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.PAGINA_WEB;
                    cmd.Parameters.Add("In_Flg_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD).ToString();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Pais_Origen", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN == null ? "1" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.CODIGO_OACI == null ? " " : o_TMAE_PERSONAJURIDICA.CODIGO_OACI.ToUpper();
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_desc_Departamento", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_desc_Provincia", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA;
                    cmd.Parameters.Add("In_desc_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DISTRITO;
                    cmd.Parameters.Add("In_desc_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_CONDICION;
                    cmd.Parameters.Add("In_Telefono1", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO1;
                    cmd.Parameters.Add("In_Telefono2", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO2;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Cambio*/
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_actualiza_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_IdPersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RAZON_SOCIAL;
                    cmd.Parameters.Add("In_Ruc", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RUC;
                    cmd.Parameters.Add("In_Nombre_Comercial", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION;
                    cmd.Parameters.Add("In_Direccion_Alternativa", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA;
                    cmd.Parameters.Add("In_Email", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.EMAIL;
                    cmd.Parameters.Add("In_Pagina_Web", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.PAGINA_WEB;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Pais_Origen", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN == null ? "1" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.CODIGO_OACI == null ? " " : o_TMAE_PERSONAJURIDICA.CODIGO_OACI.ToUpper();

                    cmd.Parameters.Add("In_Departamento", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDISTRITO, VariablesWeb.AuthKey);

                    // *** campos adicionales *** //
                    cmd.Parameters.Add("In_desc_Departamento", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_desc_Provincia", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA;
                    cmd.Parameters.Add("In_desc_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DISTRITO;
                    cmd.Parameters.Add("In_desc_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_CONDICION == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_CONDICION;

                    cmd.Parameters.Add("In_Telefono1", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO1;
                    cmd.Parameters.Add("In_Telefono2", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO2;
                    cmd.Parameters.Add("In_Flg_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.FEC_ACT;
                    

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

        //public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(int NumPag, int CantRegxPag, string RAZON_SOCIAL, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_persona_juridica", cn))
        //        {
        //            cmd.BindByName = true; 
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = RAZON_SOCIAL.ToUpper();
        //            cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = ID_DIRECCION_MTC;
        //            cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
        //            cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
        //            cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
        //            cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
        //            cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
        //                o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
        //                o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
        //                o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
        //                o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
        //                o_TGENM_PERSONA_JURIDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
        //                o_TGENM_PERSONA_JURIDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
        //                l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
        //            }

        //            cn.Close();
        //            return l_GENM_PERSONA_JURIDICA;

        //        }
        //    }
        //}

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_All_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }


        public List<T_GENM_PERSONA_JURIDICA> prd_get_pjuridica(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_get_pjuridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_All_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }



        public List<T_GENM_PERSONA_JURIDICA> prd_det_persona_juridica(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_All_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /* Permite listar las empresas que tengan certificación */
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificada()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_juridica_certificada", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /* Permite listar las empresas que tengan certificación */
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificadas(string XTIPOINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_juridica_certificadas", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTIPOINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_navegacion(string XTIPOINSPECTOR, int Id_Coordinacion_navegacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_juridica_navegacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTIPOINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Navegacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_navegacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certi_auto(string XTIPOINSPECTOR, int Id_Coordinacion_aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_juridica_certi_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTIPOINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_aerodromo;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /* Permite listar las empresas que se relacionen con el tipo de inspector ds */
        
        public string prd_sel_perjuri_tip_inspec_ds(string IDTIPOINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_perjuri_tip_inspec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IDTIPOINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_pag_razon_social(string txtRazonSocial, string txtRuc, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_pag_razon_social", cn))
                {

                    string XRAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XRAZONSOCIAL);
                    cmd.Parameters.Add("In_RUC", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRuc.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_razon_social", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                   
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();                       
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_razon_social", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_empresas_nacional()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_empresas_nacional", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public BEReportePersonaJuridica prd_select_prepara_reporte_pj()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_prepara_reporte_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReportePersonaJuridica T_Genm_Persona_Juridica = new BEReportePersonaJuridica();

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }



                    T_Genm_Persona_Juridica.T_Genm_Persona_Juridica = l_T_Genm_persona_Juridica;
                    //T_Genm_Bandeja. = l_T_Mae_Tipo_Aeronave_PA;

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public T_GENM_PERSONA_JURIDICA prd_select_reporte_general_pj(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_reporte_general_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Reporte_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Reporte_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_JURIDICA T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                    List<T_GENM_CERTIFICACION> l_T_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION obj = new T_GENM_CERTIFICACION();

                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.TIPO_GIRO = dr["GIRO"].ToString().Trim();
                        obj.TIPO_ESTADO_CERT = dr["TIPO_ESTADO"].ToString().Trim();
                        obj.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        obj.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();

                        l_T_Genm_Certificacion.Add(obj);
                    }

                    List<T_GENM_AUTORIZACION> l_T_Genm_Autorizacion = new List<T_GENM_AUTORIZACION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_AUTORIZACION objAuto = new T_GENM_AUTORIZACION();

                        objAuto.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        objAuto.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString().Trim();
                        objAuto.TIPO_AUTORIZACION_ORIGEN = dr["TIPO_AUTORIZACION_ORIGEN"].ToString().Trim();
                        objAuto.TIPO_ESTADO = dr["TIPO_ESTADO"].ToString().Trim();
                        objAuto.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        objAuto.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();

                        l_T_Genm_Autorizacion.Add(objAuto);
                    }



                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_CONTACTO> l_T_Genm_Contacto = new List<T_GENM_CONTACTO>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_CONTACTO objContacto = new T_GENM_CONTACTO();

                        objContacto.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        objContacto.ID_CONTACTO = Convert.ToInt32(dr["ID_CONTACTO"]);
                        objContacto.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        objContacto.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        objContacto.APELLIDOS = dr["APELLIDOS"].ToString().Trim();
                        objContacto.CORREO = dr["CORREO"].ToString().Trim();
                        objContacto.CARGO_DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        objContacto.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        objContacto.DIRECCION = dr["DIRECCION"].ToString().Trim();

                        l_T_Genm_Contacto.Add(objContacto);
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach(DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION objHabilitacion = new T_GENM_HABILITACION();

                        objHabilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        objHabilitacion.ID_CERTIFICACION = Convert.ToInt32(dr["ID_CERTIFICACION"]);
                        objHabilitacion.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString();
                    }
                    

                    T_Genm_Persona_Juridica.ListaCertificacion = l_T_Genm_Certificacion;
                    T_Genm_Persona_Juridica.T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Persona_Juridica.ListaAutorizacion = l_T_Genm_Autorizacion;
                    T_Genm_Persona_Juridica.ListaContacto = l_T_Genm_Contacto;
                    T_Genm_Persona_Juridica.ListaHabilitacion = l_T_Genm_Habilitacion;

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica(int In_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_coord_tecnica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_insp(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_cord_tec_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Ano);                    
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_jur_pv_cumpli(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_per_jur_pv_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_inter(int In_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_cord_tec_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_nac_inter(string XTIPOINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_juridica_nac_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTIPOINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey); 
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_airope_cortec_ins_int(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_airope_cortec_ins_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Ano);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_vig_baja(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_jur_vig_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cert(string Id_Giro, string Id_Rap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_CERTIFICACIONES.prd_sel_per_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Rap.Trim();
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public T_GENM_PERSONA_JURIDICA prd_sel_rpt_cert(string Id_Giro, string Id_Rap, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_CERTIFICACIONES.prd_sel_rpt_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Rap.Trim();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Trim();
                    cmd.Parameters.Add("Out_RPT_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_JURIDICA T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                    List<T_GENM_CERTIFICACION> l_T_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                XPERSONA_JURIDICA = dr["RAZON_SOCIAL"].ToString(),
                                XGIRO = dr["DES_GIRO"].ToString(),
                                RUC = dr["RUC"].ToString(),
                                NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString(),
                                XRAP = dr["RAP"].ToString(),
                                XFECHA_INICIAL = dr["FECHA_INICIAL"].ToString(),
                                XFECHA_CERTIFICADO = dr["FECHA_CERTIFICADO"].ToString(),
                                XFECHA_CADUCIDAD = dr["FECHA_CADUCIDAD"].ToString(),
                                FASE = dr["FASE"].ToString(),
                                XESTADO_CERTIFICACION = dr["EST_CERT"].ToString(),
                                CONTACTO = dr["CONTACTO"].ToString(),
                                TIP_DOCU = dr["TIP_DOC"].ToString(),
                                DNI = dr["NUMERO_DOCUMENTO"].ToString(),
                                CARGO = dr["DES_CARGO"].ToString(),
                            }
                        );
                    }



                    T_Genm_Persona_Juridica.ListaCertificacion = l_T_Genm_Certificacion;


                    cn.Close();
                    return T_Genm_Persona_Juridica;

                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_insp(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_jur_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_avs_pv_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_avs_pv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_tp_acti_insp(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_tp_acti_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Actividad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_juri_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_juri_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_juri_aero_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_juri_aero_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_persona_juridicaCert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RAZON_SOCIAL.ToUpper();
                    cmd.Parameters.Add("In_Ruc", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RUC == null ? "" : o_TMAE_PERSONAJURIDICA.RUC;
                    cmd.Parameters.Add("In_Nombre_Comercial", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL==null ? "": o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL.ToUpper();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION==null ?"":o_TMAE_PERSONAJURIDICA.DIRECCION.ToUpper();
                    cmd.Parameters.Add("In_Direccion_Alternativa", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA == null ? " " : o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA.ToUpper();
                    cmd.Parameters.Add("In_Email", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.EMAIL == null ? " " : o_TMAE_PERSONAJURIDICA.EMAIL;
                    cmd.Parameters.Add("In_Pagina_Web", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.PAGINA_WEB == null ? " " : o_TMAE_PERSONAJURIDICA.PAGINA_WEB;
                    cmd.Parameters.Add("In_Flg_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD).ToString();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Char, ParameterDirection.Input).Value = '1'; //CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Pais_Origen", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN == null ? "1" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_desc_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_desc_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA;
                    cmd.Parameters.Add("In_desc_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DISTRITO == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_DISTRITO;
                    cmd.Parameters.Add("In_desc_Condicion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_CONDICION == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_CONDICION;
                    cmd.Parameters.Add("In_Telefono1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO1;
                    cmd.Parameters.Add("In_Telefono2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO2;
                    cmd.Parameters.Add("In_Codigo_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.CODIGO_OACI == null ? "" : o_TMAE_PERSONAJURIDICA.CODIGO_OACI.ToUpper();

                    cmd.Parameters.Add("In_Flg_Ruc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_RUC);
                    cmd.Parameters.Add("In_DescTipoContri", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TIPO_CONTRIBUYENTE == null ? "" : o_TMAE_PERSONAJURIDICA.TIPO_CONTRIBUYENTE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_DescActividadEconomica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ACTIVIDAD_ECONIMICA == null ? "" : o_TMAE_PERSONAJURIDICA.ACTIVIDAD_ECONIMICA.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_DescEstado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_ESTADO == null ? "" : o_TMAE_PERSONAJURIDICA.DESC_ESTADO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Dependencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_DEPENDENCIA);
                    cmd.Parameters.Add("In_PersonaJuridicaDepend", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA_DEPEN == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA_DEPEN, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.FEC_REG;
                    
                    /*Cambio*/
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

        public T_GENM_PERSONA_JURIDICA prd_detalle_persona_juridicaCert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_detalle_per_juridicaCert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_IdPersonajuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_JURIDICA obj_TMAE_PERSONAJURIDICA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                        obj_TMAE_PERSONAJURIDICA.ID_PERSONA_JURIDICA = 0;
                        obj_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.RUC = dr["RUC"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA = dr["DIRECCION_ALTERNATIVA"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.EMAIL = dr["EMAIL"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.PAGINA_WEB = dr["PAGINA_WEB"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.CODIGO_OACI = dr["CODIGO_OACI"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN = CShrapEncryption.EncryptString(dr["ID_PAIS_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_TMAE_PERSONAJURIDICA.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PERSONAJURIDICA.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO = dr["DESC_DEPARTAMENTO"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_PROVINCIA = dr["DESC_PROVINCIA"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_DISTRITO = dr["DESC_DISTRITO"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_CONDICION = dr["DESC_CONDICION"].ToString().Trim();

                        obj_TMAE_PERSONAJURIDICA.TELEFONO1 = dr["TELEFONO1"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.TELEFONO2 = dr["TELEFONO2"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONALIDAD"].ToString().Trim()));
                        obj_TMAE_PERSONAJURIDICA.XFLG_NACIONALIDAD = dr["FLG_NACIONALIDAD"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        obj_TMAE_PERSONAJURIDICA.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString().Trim()));

                        obj_TMAE_PERSONAJURIDICA.TIPO_CONTRIBUYENTE = dr["DESC_TIPO_CONTRIBUYENTE"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.ACTIVIDAD_ECONIMICA = dr["DESC_ACTIVIDAD_ECONOMICA"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.DESC_ESTADO = dr["DESC_ESTADO"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.FLG_DEPENDENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DEPENDENCIA"].ToString().Trim()));

                        obj_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA_DEPEN = dr["ID_PERSONA_JURIDICA_DEPEND"].ToString().Trim() == "0" ? "" : CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_DEPEND"].ToString().Trim(), VariablesWeb.AuthKey); ;
                        obj_TMAE_PERSONAJURIDICA.RAZON_SOCIAL_DEPEN = dr["RAZON_SOCIAL_DEPEND"].ToString().Trim();
                        obj_TMAE_PERSONAJURIDICA.LBLRUC = dr["RUC_DEPEND"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_TMAE_PERSONAJURIDICA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_historico_Per_Cert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_hist_Per_Cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.RAZON_SOCIAL.ToUpper();
                    cmd.Parameters.Add("In_Ruc", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_PERSONAJURIDICA.RUC);
                    cmd.Parameters.Add("In_Nombre_Comercial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL==null?"":o_TMAE_PERSONAJURIDICA.NOMBRE_COMERCIAL.ToUpper();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION == null ? "" : o_TMAE_PERSONAJURIDICA.DIRECCION.ToUpper();
                    cmd.Parameters.Add("In_Direccion_Alternativa", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA == null ? " " : o_TMAE_PERSONAJURIDICA.DIRECCION_ALTERNATIVA.ToUpper();
                    cmd.Parameters.Add("In_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.EMAIL == null ? " " : o_TMAE_PERSONAJURIDICA.EMAIL;
                    cmd.Parameters.Add("In_Pagina_Web", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.PAGINA_WEB == null ? " " : o_TMAE_PERSONAJURIDICA.PAGINA_WEB;
                    cmd.Parameters.Add("In_Flg_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_NACIONALIDAD).ToString();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Pais_Origen", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN == null ? "1" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPAIS_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_desc_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_desc_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_PROVINCIA;
                    cmd.Parameters.Add("In_desc_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_DISTRITO == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_DISTRITO;
                    cmd.Parameters.Add("In_desc_Condicion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_CONDICION == null ? " " : o_TMAE_PERSONAJURIDICA.DESC_CONDICION;
                    cmd.Parameters.Add("In_Telefono1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO1;
                    cmd.Parameters.Add("In_Telefono2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TELEFONO2;
                    cmd.Parameters.Add("In_Codigo_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.CODIGO_OACI == null ? "" : o_TMAE_PERSONAJURIDICA.CODIGO_OACI.ToUpper(); ;

                    cmd.Parameters.Add("In_Flg_Ruc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_RUC);
                    cmd.Parameters.Add("In_DescTipoContri", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.TIPO_CONTRIBUYENTE == null ? "" : o_TMAE_PERSONAJURIDICA.TIPO_CONTRIBUYENTE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_DescActividadEconomica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ACTIVIDAD_ECONIMICA == null ? "" : o_TMAE_PERSONAJURIDICA.ACTIVIDAD_ECONIMICA.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_DescEstado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.DESC_ESTADO == null ? "" : o_TMAE_PERSONAJURIDICA.DESC_ESTADO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Dependencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_DEPENDENCIA);
                    cmd.Parameters.Add("In_PersonaJuridicaDepend", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA_DEPEN == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TMAE_PERSONAJURIDICA.XPERSONAJURIDICA_DEPEN, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_PERSONAJURIDICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_PERSONAJURIDICA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[30].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[31].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_emp_base()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_sel_emp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_pj_nav_cumpl_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_list_juridicas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_list_juridicas", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_pj_nav_prog_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_rpt_pj_discrepancia(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_pj_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /* Permite listar las empresas que tengan certificación */
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificada_extranet()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_sel_juridica_extranet", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_EmpresasXcontacto(string Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_EmpresasContacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaNatural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Persona.Trim());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(),VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );
                    }

                    cn.Close();
                    return l_T_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_nav_discrepancia(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_pj_nav_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_aerodro_discrepancia(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_pj_aerodro_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }


        public List<T_GENM_PERSONA_JURIDICA> prd_get_EmpresasContactoPJ()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_EmpresasContactoPJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );
                    }

                    cn.Close();
                    return l_T_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_certi_autorizada()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_pj_certi_autorizada", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_ic(string Id_Plan_Vigilancia, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_get_pj_ic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;                    
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_giro_pj(string Id_Plan_Vigilancia, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_get_giro_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_certificado_ids()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_pj_certificado_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_PJ_Ids", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + dr["NRO_CERTIFICADO"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_avsec(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_aoc_avsec(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_aoc_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_auto_avsec(int Id_Tipo_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_auto_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Autorizacion;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_nav_avsec()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_nav_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_masivo(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_empresa_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Estado_Planficiado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Planificado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_empresa_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_emp_pj_ds(int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_emp_pj_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_razon_social_ide(string Id_Persona_Natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_razon_social_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Persona_Natural.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_pj_user_avsec()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_pj_user_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_auto_avsec_noti(int Id_Tipo_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_auto_avsec_noti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Autorizacion;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_nav_avsec_noti()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_nav_avsec_noti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_aoc_avsec_noti(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_aoc_avsec_noti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_avsec_noti(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_giro_pj_avsec_noti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_user_pj()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_user_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /************************/
        //DRP - FORMATO OPERACION
        /************************/

        public T_GENM_PERSONA_JURIDICA PRD_DOWNLOAD_FORMAT_OPERACION(string XPERSONAJURIDICA, string XFORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_DOWNLOAD_FORMAT_OPERACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(XPERSONAJURIDICA).Length==0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Tipo_Formato", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.NullString(XFORMATO).Equals("N") ? 1 : 2;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_JURIDICA obj_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                    obj_GENM_PERSONA_JURIDICA.l_MATRICULA = new List<T_GENM_AERONAVE_PA>();
                    obj_GENM_PERSONA_JURIDICA.l_AERODROMO = new List<T_MAE_AERODROMO>();
                    obj_GENM_PERSONA_JURIDICA.l_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        obj_GENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString();
                        obj_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString();
                        obj_GENM_PERSONA_JURIDICA.DIRECCION = dr["DIRECCION"].ToString();
                        obj_GENM_PERSONA_JURIDICA.TELEFONO1 = dr["TELEFONO1"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO obj_MAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_MAE_AERODROMO.OACI = DataUtil.NullString(dr["OACI"]);
                        obj_MAE_AERODROMO.DESCRIPCION = DataUtil.NullString(dr["AEROPUERTO"]);

                        obj_GENM_PERSONA_JURIDICA.l_AERODROMO.Add(obj_MAE_AERODROMO);
                    }

                    //foreach (DataRow dr in ds.Tables[2].Rows)
                    //{
                    //    T_GENM_AERONAVE_PA obj_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                    //    obj_GENM_AERONAVE_PA.CONTREGISTRO = DataUtil.ObjectToInt32(dr["CONTREGISTRO"]);
                    //    obj_GENM_AERONAVE_PA.MATRICULA = DataUtil.NullString(dr["MATRICULA"]);

                    //    obj_GENM_PERSONA_JURIDICA.l_MATRICULA.Add(obj_GENM_AERONAVE_PA);
                    //}

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES obj_MES = new T_MAE_MES();
                        obj_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj_MES.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        obj_GENM_PERSONA_JURIDICA.l_MES.Add(obj_MES);
                    }

                    cn.Close();

                    return obj_GENM_PERSONA_JURIDICA;
 
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_empresa_aeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.SP_PAGINA_EMPRESA_AERONAUTICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_EMPRESA_AERONAUTICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cmd.Parameters.Add("IN_RUC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONA_JURIDICA.RUC ?? "";
                    cmd.Parameters.Add("IN_RAZON_SOCIAL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMERCIAL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL ?? "";
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA obj_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        obj_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        obj_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = DataUtil.ObjectToString(dr["NOMBRE_COMERCIAL"]);
                        obj_GENM_PERSONA_JURIDICA.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        obj_GENM_PERSONA_JURIDICA.RUC = DataUtil.ObjectToString(dr["RUC"]);

                        obj_GENM_PERSONA_JURIDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_PERSONA_JURIDICA.Add(obj_GENM_PERSONA_JURIDICA);
                    }

                    cn.Close();

                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_emp_ciudad_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Ciudad, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_emp_ciudad_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_ssp()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SSP.prd_get_pj_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }


                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public BEReporteSSP prd_rpt_persona_juridica(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SSP.prd_rpt_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Index);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteSSP o_Reporte = new BEReporteSSP();

                    o_Reporte.o_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                    o_Reporte.o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                    o_Reporte.o_T_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Persona_Juridica.RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]);
                        o_Persona_Juridica.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }
                    o_Reporte.o_T_GENM_PERSONA_JURIDICA.T_Genm_Persona_Juridica = l_Persona_Juridica;

                    List<T_GENM_AUTORIZACION> l_Autorizacion = new List<T_GENM_AUTORIZACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_AUTORIZACION o_Autorizacion = new T_GENM_AUTORIZACION();
                        o_Autorizacion.TIPO_AUTORIZACION = DataUtil.ObjectToStringTryParse(dr["TIPO_AUTORIZACION"]);
                        o_Autorizacion.TIPO_AUTORIZACION_ORIGEN = DataUtil.ObjectToStringTryParse(dr["TIPO_AUTORIZACION_ORIGEN"]);
                        o_Autorizacion.TIPO_ESTADO = DataUtil.ObjectToStringTryParse(dr["TIPO_ESTADO"]);
                        o_Autorizacion.RESOLUCION_DIRECTORIAL = DataUtil.ObjectToStringTryParse(dr["RESOLUCION_DIRECTORIAL"]);
                        l_Autorizacion.Add(o_Autorizacion);
                    }
                    o_Reporte.o_T_GENM_PERSONA_JURIDICA.ListaAutorizacion = l_Autorizacion;

                    List<T_GENM_CERTIFICACION> l_Certificacion = new List<T_GENM_CERTIFICACION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CERTIFICACION o_Certificacion = new T_GENM_CERTIFICACION();
                        o_Certificacion.ID_CERTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_CERTIFICACION"]);
                        o_Certificacion.XGIRO = DataUtil.ObjectToStringTryParse(dr["GIRO"]);
                        o_Certificacion.TIPO_ESTADO_CERT = DataUtil.ObjectToStringTryParse(dr["TIPO_ESTADO"]);
                        o_Certificacion.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Certificacion.NOMBRE_BASE_PRINCIPAL = DataUtil.ObjectToStringTryParse(dr["NOMBRE_BASE_PRINCIPAL"]);
                        l_Certificacion.Add(o_Certificacion);
                    }
                    o_Reporte.o_T_GENM_PERSONA_JURIDICA.ListaCertificacion = l_Certificacion;

                    List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_CERTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_CERTIFICACION"]);
                        o_Habilitacion.TIPO_HABILITACION = DataUtil.ObjectToStringTryParse(dr["TIPO_HABILITACION"]);
                        l_Habilitacion.Add(o_Habilitacion);
                    }
                    o_Reporte.o_T_GENM_PERSONA_JURIDICA.ListaHabilitacion = l_Habilitacion;

                    List<T_GENM_AERONAVE_PA> l_Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.XFABRICANTE_PA = DataUtil.ObjectToStringTryParse(dr["DES_FABRICANTE"]);
                        o_Aeronave.XDESMODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.ROWN = DataUtil.ObjectToIntTryParse(dr["SUBTOTAL"]);
                        o_Aeronave.XCONTREGISTRO = DataUtil.ObjectToStringTryParse(dr["TOTAL"]);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Reporte.o_T_GENM_AERONAVE_PA.listaMatricula = l_Aeronave;

                    List<T_MAE_TIPO_FUNCION> l_Funcion = new List<T_MAE_TIPO_FUNCION>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_Funcion = new T_MAE_TIPO_FUNCION();
                        o_Funcion.DESCRIPCION_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_FUNCION"]);
                        o_Funcion.TotalVirtual = DataUtil.ObjectToIntTryParse(dr["SUBTOTAL"]);
                        o_Funcion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["TOTAL"]);
                        l_Funcion.Add(o_Funcion);
                    }
                    o_Reporte.o_T_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_FUNCION = l_Funcion;

                    cn.Close();

                    return o_Reporte;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresas_ide(int Id_Giro, int Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_listar_empresas_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Giro);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Habilitacion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_pv(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_get_pj_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_avs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_SEGURIDAD.prd_listar_empresa_avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_vuelo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_listar_empresa_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_aga()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_pj_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_cert_auto()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_pj_cert_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_prevalidacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_GET_PJ_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_informe_persona_juridica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Informe_PersonaJuridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Personajuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.RUC = DataUtil.ObjectToString(dr["RUC"]).Trim();
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]).Trim();
                        o_TGENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = DataUtil.ObjectToString(dr["NOMBRE_COMERCIAL"]).Trim();
                        o_TGENM_PERSONA_JURIDICA.DESC_ESTADO = DataUtil.ObjectToString(dr["DESC_ESTADO"]).Trim();
                        o_TGENM_PERSONA_JURIDICA.XTIPO_REPORTE = DataUtil.ObjectToString(dr["TIPO_REPORTE"]).Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_lista_pj_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_lista_pj_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nac_inter(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_pj_nac_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Juridica_Certificada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social_portal()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_razon_social_portal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.CODIGO_OACI = DataUtil.ObjectToStringTryParse(dr["CODIGO_OACI"]);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_TGENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_discusion(int Id_Temporada)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_empresa_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_asig_slot(int Id_Temporada)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_empresa_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

    }
}

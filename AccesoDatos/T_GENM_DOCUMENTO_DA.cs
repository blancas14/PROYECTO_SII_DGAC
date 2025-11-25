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
    public class T_GENM_DOCUMENTO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        //public List<T_GENM_PERFIL> prd_pagina_perfil(string Filtro, int NumPag, int CantRegxPag)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_perfil", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
        //            cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
        //            cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
        //            cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Cur_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GENM_PERFIL> l_GENM_PERFIL = new List<T_GENM_PERFIL>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GENM_PERFIL o_TGENM_PERFIL = new T_GENM_PERFIL();
        //                o_TGENM_PERFIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
        //                o_TGENM_PERFIL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
        //                o_TGENM_PERFIL.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
        //                o_TGENM_PERFIL.XPERFIL = CShrapEncryption.EncryptString(dr["ID_PERFIL"].ToString().Trim(), VariablesWeb.AuthKey);
        //                l_GENM_PERFIL.Add(o_TGENM_PERFIL);
        //            }

        //            cn.Close();
        //            return l_GENM_PERFIL;
        //        }
        //    }
        //}

        public T_GENM_DOCUMENTO prd_detalle_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_DOCUMENTO;
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    T_GENM_DOCUMENTO obj_Genm_Documento = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento = new T_GENM_DOCUMENTO();
                        obj_Genm_Documento.ID_DOCUMENTO = Convert.ToInt32(dr["ID_DOCUMENTO"]);
                        obj_Genm_Documento.XDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Documento.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        obj_Genm_Documento.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj_Genm_Documento.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj_Genm_Documento.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Genm_Documento.CODIGO_DOCUMENTO = dr["CODIGO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Documento.NOMENCLATURA = dr["NOMENCLATURA"].ToString().Trim();
                        obj_Genm_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_Genm_Documento.FASE_DOCUMENTO = dr["DESCRIPCION"].ToString().Trim();
                        obj_Genm_Documento.RUTA_DOCUMENTO = dr["RUTA_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Documento.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();
                    return obj_Genm_Documento;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_eliminar_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_DOCUMENTO;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", Convert.ToString(cmd.Parameters[2].Value).Trim());
                    result.Add("ruta", Convert.ToString(cmd.Parameters[3].Value).Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_insertar_Documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Cood_tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Jurica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Codigo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.CODIGO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nomenclatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Documento.NOMENCLATURA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Documento.DESCRIPCION;
                    cmd.Parameters.Add("In_Fase_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Documento.FASE_DOCUMENTO;
                    cmd.Parameters.Add("In_Ruta_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Documento.RUTA_DOCUMENTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Documento.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Documento.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2,2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", Convert.ToString(cmd.Parameters[15].Value).Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    /*cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Documento.XPERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Documento.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Documento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Documento.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Documento.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Documento.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;*/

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

        public List<T_GENM_DOCUMENTO> prd_lista_documento(int Id_Direccion_Mtc, int Id_Coordinacion_Tecnica, int Id_Giro, int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_Lista_Documento_Por_PerJur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Direccion_Mtc;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO> l_Genm_Documento = new List<T_GENM_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO o_Genm_Documento = new T_GENM_DOCUMENTO();
                        o_Genm_Documento.XDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Documento.ID_DOCUMENTO = Convert.ToInt32(dr["ID_DOCUMENTO"]);
                        o_Genm_Documento.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_Genm_Documento.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Genm_Documento.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Genm_Documento.CODIGO_DOCUMENTO = dr["CODIGO_DOCUMENTO"].ToString().Trim();
                        o_Genm_Documento.NOMENCLATURA = dr["NOMENCLATURA"].ToString().Trim();
                        o_Genm_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Documento.FASE_DOCUMENTO = dr["FASE_DOCUMENTO"].ToString().Trim();
                        o_Genm_Documento.RUTA_DOCUMENTO = dr["RUTA_DOCUMENTO"].ToString().Trim();
                        o_Genm_Documento.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        l_Genm_Documento.Add(o_Genm_Documento);
                    }

                    cn.Close();
                    return l_Genm_Documento;
                }
            }
        }

        #region 14/10/2015
        #endregion
        public List<T_GENM_GIRO> prd_select_giros(int ID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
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
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"].ToString());
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Giro.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Giros.Add(o_Giro);
                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_search_persona_juridica(string RAZON_SOCIAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_search_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = RAZON_SOCIAL.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_PERSONA_JURIDICA o_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_PersonaJuridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_PersonaJuridica.RUC = dr["RUC"].ToString();
                        PersonaJuridicas.Add(o_PersonaJuridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }

        public List<T_GENM_DOCUMENTO> prd_pagina_documento(int NumPag, int CantRegxPag, string NOMENCLATURA, string RAZON_SOCIAL, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nomenclatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMENCLATURA.ToUpper();
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = RAZON_SOCIAL.ToUpper();
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO> Documentos = new List<T_GENM_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO o_Documento = new T_GENM_DOCUMENTO();
                        o_Documento.ID_DOCUMENTO = Convert.ToInt32(dr["ID_DOCUMENTO"]);
                        o_Documento.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_Documento.DIRECCION_MTC = dr["DIRECCION_MTC"].ToString();
                        o_Documento.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Documento.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString();
                        o_Documento.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Documento.GIRO = dr["GIRO"].ToString();
                        o_Documento.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Documento.PERSONA_JURIDICA = dr["PERSONA_JURIDICA"].ToString();
                        o_Documento.NOMENCLATURA = dr["NOMENCLATURA"].ToString();
                        o_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Documento.FASE_DOCUMENTO = dr["FASE_DOCUMENTO"].ToString();
                        o_Documento.RUTA_DOCUMENTO = dr["RUTA_DOCUMENTO"].ToString();
                        o_Documento.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        Documentos.Add(o_Documento);
                    }

                    cn.Close();
                    return Documentos;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(int NumPag, int CantRegxPag, string RAZON_SOCIAL, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_persona_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = RAZON_SOCIAL.ToUpper();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_PersonaJuridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_PersonaJuridica.RUC = dr["RUC"].ToString();
                        o_PersonaJuridica.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString();
                        o_PersonaJuridica.NUMERO_CERTIFICADO = dr["NUMERO_CERTIFICADO"].ToString();
                        o_PersonaJuridica.FASE_CERTIFICACION = dr["FASE_CERTIFICACION"].ToString();
                        o_PersonaJuridica.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_PersonaJuridica.GIRO = dr["GIRO"].ToString();
                        o_PersonaJuridica.ID_DIRECCION_MTC = ID_DIRECCION_MTC;
                        o_PersonaJuridica.ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA;
                        o_PersonaJuridica.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        PersonaJuridicas.Add(o_PersonaJuridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }

        public List<T_GENM_DOCUMENTO> prd_pagina_documento2(int NumPag, int CantRegxPag, int FASE_DOCUMENTO, int ID_PERSONA_JURIDICA, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_documento2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fase_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = FASE_DOCUMENTO;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = ID_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO> Documentos = new List<T_GENM_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO o_Documento = new T_GENM_DOCUMENTO();
                        o_Documento.ID_DOCUMENTO = Convert.ToInt32(dr["ID_DOCUMENTO"]);
                        //o_Documento.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        //o_Documento.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        //o_Documento.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Documento.NOMENCLATURA = dr["NOMENCLATURA"].ToString();
                        o_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Documento.FASE_DOCUMENTO = dr["FASE_DOCUMENTO"].ToString();
                        o_Documento.RUTA_DOCUMENTO = dr["RUTA_DOCUMENTO"].ToString();
                        o_Documento.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        Documentos.Add(o_Documento);
                    }

                    cn.Close();
                    return Documentos;
                }
            }
        }
    }
}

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
    public class T_GENM_INFRACCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_GENM_INFRACCION prd_nueva_Infraccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.sp_nueva_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_doc_Tramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_tipo_Infrac", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();

                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOC_TRAMITE> l_MAE_TIPO_DOC_TRAMITE = new List<T_MAE_TIPO_DOC_TRAMITE>();
                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();
                    List<T_MAE_TIPO_INFRACTOR> l_MAE_TIPO_INFRACTOR = new List<T_MAE_TIPO_INFRACTOR>();
                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    List<T_MAE_TIPO_SOLICITANTE> l_MAE_TIPO_SOLICITANTE = new List<T_MAE_TIPO_SOLICITANTE>();
                    List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO = new List<T_GENM_DEPARTAMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOC_TRAMITE o_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                        o_MAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOC_TRAMITE.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_DOC_TRAMITE.Add(o_MAE_TIPO_DOC_TRAMITE);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INFRACTOR o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                        o_MAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_INFRACTOR.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_INFRACTOR.Add(o_MAE_TIPO_INFRACTOR);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_MAE_AERODROMO = new T_MAE_AERODROMO();
                        o_MAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_AERODROMO.Add(o_MAE_AERODROMO);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_SOLICITANTE o_MAE_TIPO_SOLICITANTE = new T_MAE_TIPO_SOLICITANTE();
                        o_MAE_TIPO_SOLICITANTE.XID_TIPO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_TIPO_SOLICITANTE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_SOLICITANTE.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_SOLICITANTE.Add(o_MAE_TIPO_SOLICITANTE);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_GENM_DEPARTAMENTO = new T_GENM_DEPARTAMENTO();
                        o_GENM_DEPARTAMENTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DEPARTAMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_DEPARTAMENTO.Add(o_GENM_DEPARTAMENTO);
                    }


                    cn.Close();

                    T_GENM_INFRACCION o_GENM_INFRACCION = new T_GENM_INFRACCION();

                    o_GENM_INFRACCION.l_MAE_TIPO_DOC_TRAMITE = l_MAE_TIPO_DOC_TRAMITE;
                    o_GENM_INFRACCION.l_MAE_ANO = l_MAE_ANO;
                    o_GENM_INFRACCION.l_MAE_TIPO_INFRACTOR = l_MAE_TIPO_INFRACTOR;
                    o_GENM_INFRACCION.l_MAE_AERODROMO = l_MAE_AERODROMO;
                    o_GENM_INFRACCION.l_MAE_TIPO_SOLICITANTE = l_MAE_TIPO_SOLICITANTE;
                    o_GENM_INFRACCION.l_GENM_DEPARTAMENTO = l_GENM_DEPARTAMENTO;

                    return o_GENM_INFRACCION;
                }
            }
        }

        public T_GENM_INFRACCION prd_detalle_infraccion (string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_mselect_Infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PalabrasClave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INFRACCION o_TGENM_INFRACCION = null;

                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_INFRACCION = new T_GENM_INFRACCION();
                        o_TGENM_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.DESC_DOC_TRAMITE = dr["DESC_TRAMITE"].ToString().Trim();
                        o_TGENM_INFRACCION.STR_T_INFRACTOR = dr["STR_T_INFRACTOR"].ToString().Trim();
                        o_TGENM_INFRACCION.ID_TIPO_INFRACTOR = Convert.ToInt32(dr["ID_TIPO_INFRACTOR"].ToString().Trim());
                        o_TGENM_INFRACCION.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.FLG_INFRACTOR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_INFRACTOR"].ToString().Trim()));
                        o_TGENM_INFRACCION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.ID_FOTO = Convert.ToInt32(dr["ID_FOTO"].ToString().Trim());
                        o_TGENM_INFRACCION.STR_DOC_INFRACTOR = dr["STR_DOC_INFRACTOR"].ToString().Trim();
                        o_TGENM_INFRACCION.NOMBRE_INFRACTOR = dr["NOM_INFRACTOR"].ToString().Trim();
                        o_TGENM_INFRACCION.STR_NOM_CONTACTO = dr["STR_NOM_CONTACTO"].ToString().Trim();

                        
                        
                        o_TGENM_INFRACCION.DESC_INFRACCION = dr["DESC_INFRACCION"].ToString().Trim();
                        
                        o_TGENM_INFRACCION.DISTRITO = dr["DISTRITO"].ToString().Trim();
                        o_TGENM_INFRACCION.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.DESC_AERODROMO = dr["DESC_AERODROMO"].ToString().Trim();
                        o_TGENM_INFRACCION.STR_FFEC_HECHO = dr["FEC_HECHO"].ToString().Trim();
                        o_TGENM_INFRACCION.ID_SOLICITANTE = Convert.ToInt32(dr["ID_SOLICITANTE"].ToString().Trim());
                        o_TGENM_INFRACCION.XID_TIPO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.STR_TIPO_SOLICITANTE = dr["STR_TIPO_SOLICITANTE"].ToString().Trim();
                        o_TGENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_SOL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.XID_PERSONAL_NATURAL_SOL = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO_SOL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INFRACCION.DOC_SOLICITANTE = dr["DOC_SOLICITANTE"].ToString().Trim();
                        o_TGENM_INFRACCION.NOMBRE_SOLICITANTE = dr["NOM_SOLICITANTE"].ToString().Trim();
                        o_TGENM_INFRACCION.DESC_TRAMITE_SOM = dr["DESC_TRAMITE_SOM"].ToString().Trim();
                        o_TGENM_INFRACCION.STR_FFEC_SOME = dr["FEC_ORIGEN_SOM"].ToString().Trim();
                        o_TGENM_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_INFRACCION.ARCHIVO_FOTO = dr["ARCHIVO_FOTO"].ToString().Trim();
                        o_TGENM_INFRACCION.STR_NUM_EXPEDIENTE = dr["STR_NUM_EXPEDIENTE"].ToString().Trim();
                        o_TGENM_INFRACCION.DIREC_PROCESAL = dr["DIREC_PROCESAL"].ToString().Trim();

                    }

                    string STR_PALABRAS_CLAVE = "";
                    foreach(DataRow dr in ds.Tables[1].Rows)
                    {
                        STR_PALABRAS_CLAVE = STR_PALABRAS_CLAVE + ", " + dr["DESCRIPCION"].ToString().Trim();
                    }

                    o_TGENM_INFRACCION.PALABRAS = STR_PALABRAS_CLAVE.TrimStart(',');

                    cn.Close();

                    return o_TGENM_INFRACCION;
                }
            }
        }

        public T_GENM_INFRACCION prd_select_Infraccion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_Infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Det_Tipo_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INFRACCION obj_T_GENM_INFRACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_INFRACCION = new T_GENM_INFRACCION();
                        obj_T_GENM_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        obj_T_GENM_INFRACCION.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_T_GENM_INFRACCION.ID_TIPO_INFRACTOR = Convert.ToInt32(dr["ID_TIPO_INFRACTOR"].ToString().Trim());

                        obj_T_GENM_INFRACCION.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.FLG_INFRACTOR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_INFRACTOR"].ToString().Trim()));
                        obj_T_GENM_INFRACCION.XID_PERSONA_JURIDICA = dr["ID_PERSONA_JURIDICA"].ToString().Trim()=="" ? null : CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO = dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim() == "" ? null : CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_PERSONA_NATURAL = dr["ID_PERSONA_NATURAL"].ToString().Trim() == "" ? null : CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.DOC_INFRACTOR = dr["DOC_INFRACTOR"].ToString().Trim();
                        obj_T_GENM_INFRACCION.NOMBRE_INFRACTOR = dr["NOM_INFRACTOR"].ToString();

                        if (DataUtil.ObjectToString(dr["UBIGEO"]) != "")
                        {
                            obj_T_GENM_INFRACCION.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 2), VariablesWeb.AuthKey);
                            obj_T_GENM_INFRACCION.XPROVINCIA = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 4), VariablesWeb.AuthKey);
                            obj_T_GENM_INFRACCION.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString(), VariablesWeb.AuthKey);
                        }

                        obj_T_GENM_INFRACCION.XAERODROMO = dr["ID_AERODROMO"].ToString().Trim()=="" ? null : CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.DESC_INFRACCION = dr["DESC_INFRACCION"].ToString();
                        obj_T_GENM_INFRACCION.FEC_HECHO = Convert.ToDateTime(dr["FEC_HECHO"]);

                        obj_T_GENM_INFRACCION.ID_SOLICITANTE = Convert.ToInt32(dr["ID_SOLICITANTE"].ToString().Trim());

                        obj_T_GENM_INFRACCION.XID_TIPO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL = dr["ID_PERSONA_JURIDICA_SOL"].ToString().Trim()=="" ? null : CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_SOL"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL = dr["ID_PERSONAL_AERONAUTICO_SOL"].ToString().Trim()=="" ? null : CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO_SOL"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_UNIDAD_ORGANICA = dr["ID_UNIDAD_ORGANICA"].ToString().Trim()=="" ? null : CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.DOC_SOLICITANTE = dr["DOC_SOLICITANTE"].ToString();
                        obj_T_GENM_INFRACCION.NOMBRE_SOLICITANTE = dr["NOM_SOLICITANTE"].ToString();
                        obj_T_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_ORIGEN_SOME"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME = dr["NUM_DOC_ORIGEN_SOME"].ToString();
                        obj_T_GENM_INFRACCION.XID_ANO_ORIGEN_SOM = CShrapEncryption.EncryptString(dr["ID_ANO_ORIGEN_SOME"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME = dr["SEGMENT_DOC_ORIGEN_SOME"].ToString();
                        obj_T_GENM_INFRACCION.FEC_ORIGEN_SOM = Convert.ToDateTime(dr["FEC_ORIGEN_SOM"]);
                        obj_T_GENM_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_GENM_INFRACCION.STR_REPRESENTANTE = dr["STR_REPRESENTANTE"].ToString();
                        obj_T_GENM_INFRACCION.STR_CATEGORIA = dr["STR_CATEGORIA"].ToString();
                        obj_T_GENM_INFRACCION.STR_DOCUMENTO_SOMETIMIENTO = dr["STR_DOCUMENTO_SOMETIMIENTO"].ToString();
                        //obj_T_GENM_INFRACCION.XID_TIPO_INFRACCION = dr["ID_TIPO_INFRACCION"].ToString().Trim() == "" ? null : CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACCION"].ToString(), VariablesWeb.AuthKey);
                        obj_T_GENM_INFRACCION.XID_CATEGORIA_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_INFRACTOR"].ToString().Trim(),VariablesWeb.AuthKey);
                    }

                    List<string> lista_tipo_infraccion = new List<string>();


                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_INFRACCION o_TGENM_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION();
                        o_TGENM_TIPO_INFRACCION.XID_TIPO_INFRACCION = dr["ID_TIPO_INFRACCION"].ToString().Trim();
                        lista_tipo_infraccion.Add(o_TGENM_TIPO_INFRACCION.XID_TIPO_INFRACCION);
                    }

                    obj_T_GENM_INFRACCION.XID_TIPO_INFRACCION_2 = lista_tipo_infraccion;

                    cn.Close();


                    return obj_T_GENM_INFRACCION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_infraccion(T_GENM_INFRACCION o_GENM_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_TIPO_INFRACCION.ToString().Trim();

                    cmd.Parameters.Add("In_Tipo_Doc_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_TRAMITE.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_INFRACTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Infractor", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_INFRACTOR).ToString();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONA_JURIDICA == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personl_Aeronautico", OracleDbType.Varchar2, ParameterDirection.Input).Value =o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONA_NATURAL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    
                    
                    
                    cmd.Parameters.Add("In_Desc_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.DESC_INFRACCION.ToUpper();
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.UBIGEO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XAERODROMO == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Hecho", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_HECHO;
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_SOLICITANTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_UNIDAD_ORGANICA == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica_Sol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico_SOl", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME;
                    cmd.Parameters.Add("In_Ano_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_ANO_ORIGEN_SOM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME;
                    cmd.Parameters.Add("In_Fec_Origen_Some", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_ORIGEN_SOM;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[27].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[28].Value.ToString().Trim());

                    return result;
                }
            }
        }


        public List<T_GENM_INFRACCION> prd_sel_pag_Infraccion(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string num_doc_tramite, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_Infraccion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    int id_tipo_infractor;
                    if (In_Id_TipoInfractor.ToString().Trim().Equals("")) { id_tipo_infractor = 0; }
                    else { id_tipo_infractor = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_TipoInfractor.Trim(), VariablesWeb.AuthKey)); }

                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = id_tipo_infractor;
                    cmd.Parameters.Add("In_flg_Aprobado", OracleDbType.Char, ParameterDirection.Input).Value = flg_aprobado.Trim();
                    cmd.Parameters.Add("In_Id_Infractor", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Infractor.Trim();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Categoria.Trim();
                    cmd.Parameters.Add("str_fec_ini", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("str_fec_fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("str_num_doc_tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = num_doc_tramite== null ? "" : num_doc_tramite.Trim();
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFRACCION> l_GENM_INFRACCION = new List<T_GENM_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFRACCION o_GENM_INFRACCION = new T_GENM_INFRACCION();
                        o_GENM_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INFRACCION.DESC_DOC_TRAMITE = dr["DOCU"].ToString().Trim();
                        o_GENM_INFRACCION.DESC_T_INFRACCION = dr["T_INFRAC"].ToString().Trim();
                        o_GENM_INFRACCION.NOMBRE_INFRACTOR = dr["NOM_INFRACTOR"].ToString().Trim();
                        o_GENM_INFRACCION.STR_FFEC_HECHO = dr["FEC_HECHO"].ToString();
                        o_GENM_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_INFRACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_INFRACCION.Add(o_GENM_INFRACCION);
                    }

                    cn.Close();
                    return l_GENM_INFRACCION;
                }
            }
        }

        public Dictionary<string, object> prd_atualiza_infraccion(T_GENM_INFRACCION o_GENM_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_atualiza_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                     
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_TIPO_INFRACCION.ToString().Trim();
                    cmd.Parameters.Add("In_Tipo_Doc_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_TRAMITE.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_INFRACTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Infractor", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_INFRACTOR).ToString();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONA_JURIDICA == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Id_Personl_Aeronautico", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONA_NATURAL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONA_NATURAL, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Desc_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.DESC_INFRACCION.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.UBIGEO, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XAERODROMO == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XAERODROMO, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Hecho", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_INFRACCION.FEC_HECHO);
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_SOLICITANTE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_UNIDAD_ORGANICA == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Id_Persona_Juridica_Sol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL, VariablesWeb.AuthKey).ToString().Trim();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico_SOl", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL, VariablesWeb.AuthKey).ToString().Trim();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME == null ? "0" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME ==null ? "" : o_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME.ToString().Trim();
                    cmd.Parameters.Add("In_Ano_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_GENM_INFRACCION.XID_ANO_ORIGEN_SOM == null ? "0" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_ANO_ORIGEN_SOM, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME ==null ? "" :o_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Origen_Some", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_INFRACCION.FEC_ORIGEN_SOM);
                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_GENM_INFRACCION.ID_USUARIO_ACT);
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_INFRACCION.FEC_ACT);

                    cmd.Parameters.Add("In_StrDocSometimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.STR_DOCUMENTO_SOMETIMIENTO;

                    cmd.Parameters.Add("In_Id_Categoria_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_CATEGORIA_INFRACTOR.Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_aprueba_infraccion(T_GENM_INFRACCION o_TGENM_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_aprueba_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_INFRACCION.XID_INFRACCION,VariablesWeb.AuthKey).ToString().Trim());
                    cmd.Parameters.Add("In_Fec_Aprobacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_INFRACCION.FEC_APROB;
                    cmd.Parameters.Add("In_Usu_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_INFRACCION.ID_USUARIO_APROB);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_select_aerodromo(string id_departamento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_aerodromo", cn))
                {
                    //id_departamento = "HE6N8h6A2odq90aexLuZbA..";
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    string prueba = CShrapEncryption.DecryptString(id_departamento, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(id_departamento, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_MAE_AERODROMO = new T_MAE_AERODROMO();
                        o_MAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();

                        l_MAE_AERODROMO.Add(o_MAE_AERODROMO);
                    }

                    cn.Close();
                    return l_MAE_AERODROMO;
                }
            }
        }


        public string fn_get_representante_legal(string XID_INFRACTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Get_RepresentanteLegal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica",OracleDbType.Int32,ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INFRACTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Nombre_Representante", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    string nom_representante = "";
                    if (DataUtil.NullString(cmd.Parameters[1].Value).Trim().Equals(string.Empty))
                    {
                        nom_representante = "";
                    }
                    else
                    {
                        nom_representante = DataUtil.ObjectToString(cmd.Parameters[1].Value.ToString().Trim() == null ? "" : cmd.Parameters[1].Value.ToString().Trim());
                    }

                    return nom_representante;
                }
            }
        }

        public string fn_get_categoria_empresa(string xid_expediente, string XID_INFRACTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Get_CategoriaEmpresa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_expediente, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INFRACTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Nombre_Categoria", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    string nom_categoria = DataUtil.ObjectToString(cmd.Parameters[2].Value.ToString().Trim() == null ? "" : cmd.Parameters[2].Value.ToString().Trim());
                    return nom_categoria;
                }
            }
        }

        public string fn_get_categoria_personal(string xid_expediente, string XID_PERSONAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Get_Categoria_Personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_expediente, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Nombre_Categoria", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    string nom_categoria = DataUtil.ObjectToString(cmd.Parameters[2].Value.ToString().Trim() == null ? "" : cmd.Parameters[2].Value.ToString().Trim());
                    return nom_categoria;
                }
            }
        }


        public Dictionary<string, object> prd_UpdateProcesal(T_GENM_INFRACCION objInfraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Update_Direcc_Procesal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value =  Convert.ToInt32( CShrapEncryption.DecryptString(objInfraccion.XID_INFRACCION.ToString().Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Direcc_Procesal", OracleDbType.Varchar2, ParameterDirection.Input).Value = objInfraccion.DIREC_PROCESAL==null?"": objInfraccion.DIREC_PROCESAL.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objInfraccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objInfraccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public string fn_Get_Direccion_Infractor(string cod_infractor, int id_infractor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Get_Direc_Infrac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = id_infractor;
                    cmd.Parameters.Add("In_Id_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(cod_infractor, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Direc_Infractor", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    string direc_Infrac = cmd.Parameters[2].Value.ToString().Trim();
                    return direc_Infrac;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_infraccionMulti(T_GENM_INFRACCION o_GENM_INFRACCION, XElement xEleInfractor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_infraccionMulti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_TIPO_INFRACCION.ToString().Trim();

                    cmd.Parameters.Add("In_Tipo_Doc_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_TRAMITE.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XANO, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Flg_Infractor", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_INFRACTOR).ToString();

                    cmd.Parameters.Add("In_Desc_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.DESC_INFRACCION.ToUpper();
                    cmd.Parameters.Add("In_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.UBIGEO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XAERODROMO == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Hecho", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_HECHO;
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_SOLICITANTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_UNIDAD_ORGANICA == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica_Sol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_JURIDICA_SOL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico_SOl", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL == null ? "" : CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_PERSONAL_NATURAL_SOL, VariablesWeb.AuthKey);
                    
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value =Convert.ToInt32(o_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME==null?"0": CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_TIPO_DOC_ORIGEN_SOME, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME==null?"":  o_GENM_INFRACCION.NUM_DOC_ORIGEN_SOME;
                    cmd.Parameters.Add("In_Ano_Origen_Some", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_GENM_INFRACCION.XID_ANO_ORIGEN_SOM==null?"0": CShrapEncryption.DecryptString(o_GENM_INFRACCION.XID_ANO_ORIGEN_SOM, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value =o_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME == null ? " ": o_GENM_INFRACCION.SEGMENT_DOC_OIGEN_SOME;
                    
                    cmd.Parameters.Add("In_Fec_Origen_Some", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_ORIGEN_SOM;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_INFRACCION.FEC_ACT;
                    
                    cmd.Parameters.Add("In_StrDocSometimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_INFRACCION.STR_DOCUMENTO_SOMETIMIENTO;
                    cmd.Parameters.Add("In_EleInfractor", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInfractor.ToString();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[26].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_aprueba_Linfraccion(XElement xEleInspectorRai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_aprueba_Linfraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleInfraccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspectorRai.ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Aprob", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_aprob", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public BEParameter prd_LastUserUpdate(string index)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_LastUserUpdate",cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(index.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Auditoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEParameter o_Auditoria = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Auditoria = new BEParameter();
                        o_Auditoria.str_Nombre = dr["FULL_NAME"].ToString().Trim();
                        o_Auditoria.Str_Value = dr["STR_FEC_ACT"].ToString().Trim();

                    }

                    cn.Close();
                    return o_Auditoria;


                }
            }
        }

        public Dictionary<string, object> prd_Delete_infraccion(string XID_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Delete_Infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INFRACCION.ToString(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //LISTADO DE GIROS Y/O HABILITACIONES POR EMPRESA
        public List<BEAutocomplete> PRD_LISTA_GIRO_X_PJ(string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_LISTA_GIRO_X_PJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_Categorias = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_Categoria = new BEAutocomplete();
                        o_Categoria.value = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Categoria.label = dr["DESCRIPCION_GIRO"].ToString().Trim();

                        l_Categorias.Add(o_Categoria);
                    }

                    cn.Close();
                   return l_Categorias;

                }
            }
        }



        //LISTADO DE TIPOS DE LICENCIA POR PERSONAL AERONAUTICO
        public List<BEAutocomplete> PRD_LISTA_LICENCIA_X_PA(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_LISTA_LICENCIA_X_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonalAeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_Categorias = new  List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_Categoria = new BEAutocomplete();
                        o_Categoria.value = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Categoria.label = dr["DESCRIPCION_ESPANOL"].ToString().Trim();

                        l_Categorias.Add(o_Categoria);
                    }

                    cn.Close();
                   return l_Categorias;

                }
            }
        }

    }
}

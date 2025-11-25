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
    public class T_GEND_VINCULO_LABORAL_PJ_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_select_Persona_Juridica", cn))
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
                        T_GENM_PERSONA_JURIDICA o_TMAE_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TMAE_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_TMAE_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TMAE_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        /*Permite insertar el Vinculo Laboral*/
        public Dictionary<string, object> prd_inserta_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TMAE_VINCULO_LABORAL_PJ_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_inserta_Vinculo_Laboral", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_VINCULO_LABORAL_PJ_PA.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_VINCULO_LABORAL_PJ_PA.XID_TIPO_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FECHA_TERMINO;
                    cmd.Parameters.Add("In_Fecha_Contrato", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FECHA_CONTRATO;
                    cmd.Parameters.Add("In_Flg_Contrato_indeterminado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_VINCULO_LABORAL_PJ_PA.FLG_CONTRATO_INDETERMINADO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_VINCULO_LABORAL_PJ_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        /*Permite Listar el Vinculo Laboral del Personal Aeronautico para mostrarlo en la tabla*/
        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_Vinculo_Laboral(string Id_Personal_Aeronautico, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_sel_pag_Vinculo_Laboral", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Personal_Aeronautico.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_VINCULO_LABORAL_PJ_PA = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(dr["ID_VINCULO_LABORAL_PJ_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.ESTADO = dr["ESTADO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_VINCULO_LABORAL_PJ_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_VINCULO_LABORAL_PJ_PA.Add(o_TGEND_VINCULO_LABORAL_PJ_PA);
                    }

                    cn.Close();
                    return l_GEND_VINCULO_LABORAL_PJ_PA;
                }
            }
        }

        /*Permite obtener los datos Vinculo Laboral por el identificador propio del Tipo de Licencias*/
        public T_GEND_VINCULO_LABORAL_PJ_PA prd_det_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_det_Vinculo_Laboral", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vinculo_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_VINCULO_LABORAL_PJ_PA obj_TGEND_VINCULO_LABORAL_PJ_PA = null;
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(dr["ID_VINCULO_LABORAL_PJ_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.FLG_CONTRATO_INDETERMINADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONTRATO_INDETERMINADO"].ToString().Trim()));
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.FECHA_TERMINO = DataUtil.ObjectToDateTimeNull(dr["FECHA_TERMINO"]); 
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_CONTRATO = dr["FECHA_CONTRATO"].ToString().Trim();
                        obj_TGEND_VINCULO_LABORAL_PJ_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                                              
                    }

                    cn.Close();
                    return obj_TGEND_VINCULO_LABORAL_PJ_PA;

                }
            }
        }

        /*Permite Actualizar el Vinculo Laboral*/
        public Dictionary<string, object> prd_act_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TMAE_VINCULO_LABORAL_PJ_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_act_Vinculo_Laboral", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vinculo_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FECHA_TERMINO;
                    cmd.Parameters.Add("In_Flg_Contrato_indeterminado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_VINCULO_LABORAL_PJ_PA.FLG_CONTRATO_INDETERMINADO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_VINCULO_LABORAL_PJ_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_VINCULO_LABORAL_PJ_PA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_dato_personal_Aeronautico(string Id_Personal_Aeronautico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_dato_personal_Aeronautico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Personal_Aeronautico, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Nombre_Personal_Aeronautico = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONAL_AERONAUTICO o_genm_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_genm_Personal_Aeronautico.NOMBRE_COMPLETO = dr["NOMBRE"].ToString().Trim();
                        o_genm_Personal_Aeronautico.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                    }

                    cn.Close();
                    return o_genm_Personal_Aeronautico;

                }
            }
        }

        public T_GEND_VINCULO_LABORAL_PJ_PA prd_det_vinculo_laboral(string XPERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.SP_DET_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Funcion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Razon_Social", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new List<T_MAE_TIPO_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                        o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_FUNCION.ID_TIPO_FUNCION = Convert.ToInt32(dr["ID_TIPO_FUNCION"]);
                        o_MAE_TIPO_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_FUNCION.Add(o_MAE_TIPO_FUNCION);
                    }

                    cn.Close();

                    T_GEND_VINCULO_LABORAL_PJ_PA o_VINCULO_LABORAL = new T_GEND_VINCULO_LABORAL_PJ_PA();
                    o_VINCULO_LABORAL.T_Mae_Tipo_Documento = l_MAE_TIPO_DOCUMENTO;
                    o_VINCULO_LABORAL.T_Mae_Tipo_Funcion = l_MAE_TIPO_FUNCION;
                    o_VINCULO_LABORAL.RAZON_SOCIAL = cmd.Parameters[3].Value.ToString();

                    return o_VINCULO_LABORAL;
                }
            }
        }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_pagina_vinculo_laboral(T_GEND_VINCULO_LABORAL_PJ_PA oT_Genm_Vinculo_Laboral, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_pagina_vinculo_laboral", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = oT_Genm_Vinculo_Laboral.XTIPODOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oT_Genm_Vinculo_Laboral.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oT_Genm_Vinculo_Laboral.NOMBRE;
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = oT_Genm_Vinculo_Laboral.XID_TIPO_FUNCION;
                    cmd.Parameters.Add("In_Fecha_Incio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNullVacio(oT_Genm_Vinculo_Laboral.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNullVacio(oT_Genm_Vinculo_Laboral.XFECHA_TERMINO);
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Page", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_PageSize", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_VINCULO_LABORAL_PJ_PA> T_Genm_Vinculo_Laboral = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_Genm_Vinculo_Laboral = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_Genm_Vinculo_Laboral.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(dr["ID_VINCULO_LABORAL_PJ_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Vinculo_Laboral.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.NUMERO_DOCUMENTO = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.ESTADO = dr["ESTADO"].ToString().Trim();
                        o_Genm_Vinculo_Laboral.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        
                        T_Genm_Vinculo_Laboral.Add(o_Genm_Vinculo_Laboral);
                    }

                    cn.Close();

                    return T_Genm_Vinculo_Laboral;
                }
            }
        }

        /*Permite Listar el Vinculo Laboral del Personal Aeronautico para mostrarlo en la Licencias y Habilitaciones*/
        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_Vinculo_Laboral_Licencia(string Id_Personal_Aeronautico, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_pag_Vinculo_Laboral_Lic", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Personal_Aeronautico.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_VINCULO_LABORAL_PJ_PA = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(dr["ID_VINCULO_LABORAL_PJ_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_VINCULO_LABORAL_PJ_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.ESTADO = dr["ESTADO"].ToString().Trim();
                        o_TGEND_VINCULO_LABORAL_PJ_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_VINCULO_LABORAL_PJ_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_VINCULO_LABORAL_PJ_PA.Add(o_TGEND_VINCULO_LABORAL_PJ_PA);
                    }

                    cn.Close();
                    return l_GEND_VINCULO_LABORAL_PJ_PA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica_todos()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_select_Persona_Juridica", cn))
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

                    l_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_GENM_PERSONA_JURIDICA.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public Dictionary<string, object> prd_EliminarVinculoLaboral(T_GEND_VINCULO_LABORAL_PJ_PA objVinculoLaboral)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VINCULO_LABORAL_LIC.prd_eliminar_vinculo_laboral", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vinculo_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objVinculoLaboral.XID_VINCULO_LABORAL_PJ_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objVinculoLaboral.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objVinculoLaboral.FEC_ACT;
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
    }
}

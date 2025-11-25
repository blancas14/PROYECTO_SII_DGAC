using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_TIPO_AERONAVE_MODELO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_tipo_aeronave_pa(T_MAE_TIPO_AERONAVE_MODELO o_T_MAE_TIPO_AERONAVE_MODELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_tipo_aeronave_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Abreviacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.ABREVIACION.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_AERONAVE_MODELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Id_Tipo_Aeronave_Modelo", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_sel_pag_tipo_aeronave_pa(string txtDescripcion, string txtAbreviacion, int NumPag = 1, int CantRegxPag = 10)
        
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_tipo_aeronave_pa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Abreviacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtAbreviacion.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Aeronave_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AERONAVE_MODELO> l_T_MAE_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO o_T_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        o_T_MAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_MODELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AERONAVE_MODELO.ABREVIACION = dr["ABREVIACION"].ToString().Trim();
                        o_T_MAE_TIPO_AERONAVE_MODELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_AERONAVE_MODELO.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_T_MAE_TIPO_AERONAVE_MODELO.Add(o_T_MAE_TIPO_AERONAVE_MODELO);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_AERONAVE_MODELO;
                }
            }
        }


        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_sel_aeronave_modelo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_aeronave_modelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aeronave_Modelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO o_TMAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        o_TMAE_TIPO_AERONAVE_MODELO.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["ID_TIPO_AERONAVE_MODELO"]);
                        o_TMAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_MODELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_AERONAVE_MODELO.Add(o_TMAE_TIPO_AERONAVE_MODELO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_AERONAVE_MODELO;
                }
            }
        }

        public T_MAE_TIPO_AERONAVE_MODELO prd_sel_tipo_aero_modelo(string Id_Tipo_Aeronave_Modelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_tipo_aero_modelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Aeronave_Modelo, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tp_Aero_Modelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_AERONAVE_MODELO o_TMAE_TIPO_AERONAVE_MODELO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TMAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();    
                        o_TMAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_MODELO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TMAE_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_AERONAVE_MODELO.ABREVIACION = dr["ABREVIACION"].ToString().Trim();
                        o_TMAE_TIPO_AERONAVE_MODELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim())); 
                    }

                    cn.Close();
                    return o_TMAE_TIPO_AERONAVE_MODELO;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_tipo_aeronave_pa(T_MAE_TIPO_AERONAVE_MODELO o_T_MAE_TIPO_AERONAVE_MODELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actualiza_tipo_aeronave_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_MAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Abreviacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.ABREVIACION.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_AERONAVE_MODELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_AERONAVE_MODELO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Id_Tipo_Aeronave_Modelo", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_TP_AERO_PERSONA_JUR> prd_sel_pag_tipo_aeronave_pj(string id_persona_juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_PAGINA_MODELO_AERON_PJ", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("OUT_CUR_MODELO_AERONAVE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_TP_AERO_PERSONA_JUR> l_T_MAE_TIPO_AERONAVE_MODELO = new List<T_GEND_TP_AERO_PERSONA_JUR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_TP_AERO_PERSONA_JUR o_T_MAE_TIPO_AERONAVE_MODELO = new T_GEND_TP_AERO_PERSONA_JUR();
                        o_T_MAE_TIPO_AERONAVE_MODELO.XID_TP_AERO_PERSONA_JUR = CShrapEncryption.EncryptString(dr["ID_TP_AERO_PERSONA_JUR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_MODELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AERONAVE_MODELO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AERONAVE_MODELO.ABREVIACION = dr["ABREVIACION"].ToString().Trim();
                        o_T_MAE_TIPO_AERONAVE_MODELO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_T_MAE_TIPO_AERONAVE_MODELO.Add(o_T_MAE_TIPO_AERONAVE_MODELO);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_AERONAVE_MODELO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_Tipo_Modelo_PJ(T_GEND_TP_AERO_PERSONA_JUR o_TGEND_TP_AERO_PERSONA_JUR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_insert_ModAer_PerJur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TP_AERO_PERSONA_JUR.XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TP_AERO_PERSONA_JUR.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TP_AERO_PERSONA_JUR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TP_AERO_PERSONA_JUR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TP_AERO_PERSONA_JUR.FEC_REG;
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

        public Dictionary<string, object> prd_Eliminar_Tipo_Modelo_PJ(T_GEND_TP_AERO_PERSONA_JUR o_TGEND_TP_AERO_PERSONA_JUR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_Eliminar_ModAer_PerJur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ModAer_PerJur", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TP_AERO_PERSONA_JUR.XID_TP_AERO_PERSONA_JUR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TP_AERO_PERSONA_JUR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TP_AERO_PERSONA_JUR.FEC_ACT;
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

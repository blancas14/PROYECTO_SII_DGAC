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
    public class T_MAE_TIPO_INFRACTOR_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_tipo_infractor(T_MAE_TIPO_INFRACTOR o_TMAE_TIPO_INFRACTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_tipo_infractor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_INFRACTOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_tipo_infractor(T_MAE_TIPO_INFRACTOR o_TMAE_TIPO_INFRACTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_tipo_infractor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_INFRACTOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INFRACTOR.FEC_ACT;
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


        public T_MAE_TIPO_INFRACTOR prd_det_tipo_infractor(T_MAE_TIPO_INFRACTOR o_TMAE_TIPO_INFRACTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_tipo_Infractor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Infractor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_INFRACTOR obj_TMAE_TIPO_INFRACTOR = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                        obj_TMAE_TIPO_INFRACTOR.ID_TIPO_INFRACTOR = 0;
                        obj_TMAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_INFRACTOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_INFRACTOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_INFRACTOR.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_INFRACTOR;

                }
            }
        }

        public List<T_MAE_TIPO_INFRACTOR> prd_select_tipo_infractor()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_tipo_infractor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Infractor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INFRACTOR> l_MAE_TIPO_INFRACTOR = new List<T_MAE_TIPO_INFRACTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INFRACTOR o_TMAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                        o_TMAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_INFRACTOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_INFRACTOR.Add(o_TMAE_TIPO_INFRACTOR);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INFRACTOR;
                }
            }
        }


        public List<T_MAE_TIPO_INFRACTOR> prd_sel_pag_tipo_infractor(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_tipo_infractor", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Infractor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INFRACTOR> l_MAE_TIPO_INFRACTOR = new List<T_MAE_TIPO_INFRACTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INFRACTOR o_T_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                        o_T_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                        o_T_MAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INFRACTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_INFRACTOR.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_INFRACTOR.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_INFRACTOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_INFRACTOR.Add(o_T_MAE_TIPO_INFRACTOR);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INFRACTOR;
                }
            }
        }

        public T_MAE_TIPO_INFRACTOR prd_buscar_personal_aeronautico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_BUSCAR_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_PERSONA_JURIDICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_FUNCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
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
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                        o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_FUNCION.ID_TIPO_FUNCION = Convert.ToInt32(dr["ID_TIPO_FUNCION"]);
                        o_MAE_TIPO_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_FUNCION.Add(o_MAE_TIPO_FUNCION);
                    }

                    cn.Close();

                    T_MAE_TIPO_INFRACTOR o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                    o_MAE_TIPO_INFRACTOR.l_MAE_TIPO_DOCUMENTO = l_MAE_TIPO_DOCUMENTO;
                    o_MAE_TIPO_INFRACTOR.l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;
                    o_MAE_TIPO_INFRACTOR.l_MAE_TIPO_FUNCION = l_MAE_TIPO_FUNCION;

                    return o_MAE_TIPO_INFRACTOR;
                }
            }
        }



    }
}

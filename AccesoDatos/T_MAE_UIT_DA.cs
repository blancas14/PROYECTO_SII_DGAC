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
    public class T_MAE_UIT_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de ojo*/

        public T_MAE_UIT prd_det_anio_uit(T_MAE_UIT o_MAE_UIT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_anio_uit", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_UIT.STR_ANIO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Uit", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_UIT obj_TMAE_UIT = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_UIT = new T_MAE_UIT();
                        obj_TMAE_UIT.XID_UIT = CShrapEncryption.EncryptString(dr["ID_UIT"].ToString().Trim(), VariablesWeb.AuthKey); ;
                        obj_TMAE_UIT.STR_ANIO = CShrapEncryption.EncryptString(dr["STR_ANIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UIT.MONTO_UIT = Convert.ToDouble(dr["MONTO_UIT"]);                
                    }

                    cn.Close();
                    return obj_TMAE_UIT;

                }
            }
        }


        public List<T_MAE_UIT> prd_sel_pag_GestionUIT(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_GestionUIT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    int anio ;
                    if (descripcion.ToString().Trim().Equals(""))  {anio = 0; }
                    else { anio = Convert.ToInt32(CShrapEncryption.DecryptString(descripcion.Trim(), VariablesWeb.AuthKey)); }

                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = anio;
                    cmd.Parameters.Add("Out_Cur_GestionUIT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UIT> l_MAE_UIT = new List<T_MAE_UIT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UIT o_T_MAE_UIT = new T_MAE_UIT();
                        o_T_MAE_UIT.XID_UIT = CShrapEncryption.EncryptString(dr["ID_UIT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_UIT.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_UIT.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();
                        o_T_MAE_UIT.NOMBRE_ANIO = dr["NOMBRE_ANIO"].ToString().Trim();
                        o_T_MAE_UIT.MONTO_UIT = Convert.ToDouble(dr["MONTO_UIT"].ToString().Trim());
                        o_T_MAE_UIT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_UIT.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_UIT.Add(o_T_MAE_UIT);
                    }

                    cn.Close();
                    return l_MAE_UIT;
                }
            }
        }

        public T_MAE_UIT prd_det_GestionUIT(string desc_anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_GestionUIT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(desc_anio.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_UIT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_UIT obj_TMAE_UIT = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_UIT = new T_MAE_UIT();
                        obj_TMAE_UIT.XID_UIT = CShrapEncryption.EncryptString(dr["ID_UIT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UIT.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UIT.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();
                        obj_TMAE_UIT.NOMBRE_ANIO = dr["NOMBRE_ANIO"].ToString().Trim();
                        obj_TMAE_UIT.MONTO_UIT = Convert.ToDouble(dr["MONTO_UIT"]);
                        obj_TMAE_UIT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        
                    }

                    cn.Close();
                    return obj_TMAE_UIT;

                }
            }
        }

        public T_MAE_ANO prd_detalle_Ano(T_MAE_ANO o_T_MAE_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_anio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_ANO.XANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ANO obj_TMAE_ANIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ANIO = new T_MAE_ANO();
                        obj_TMAE_ANIO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ANIO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ANIO.NOM_ANIO = dr["DESC_ANIO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_ANIO;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_UIT(T_MAE_UIT oT_MAE_UIT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_UIT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Anio_UIT", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oT_MAE_UIT.XID_ANO.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Monto_UIT", OracleDbType.Double, ParameterDirection.Input).Value = oT_MAE_UIT.MONTO_UIT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oT_MAE_UIT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oT_MAE_UIT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oT_MAE_UIT.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oT_MAE_UIT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oT_MAE_UIT.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_UIT(T_MAE_UIT oT_MAE_UIT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_UIT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    
                    cmd.Parameters.Add("In_Id_UIT", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oT_MAE_UIT.XID_UIT.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Anio_UIT", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oT_MAE_UIT.XID_ANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Monto_UIT", OracleDbType.Double, ParameterDirection.Input).Value = oT_MAE_UIT.MONTO_UIT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oT_MAE_UIT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oT_MAE_UIT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oT_MAE_UIT.FEC_ACT;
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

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
    public class T_MAE_NIVEL_EDUCATIVO_DA : BaseConexion
    {
        /// <summary>
        /// PAGINJA EL NIVEL EDUCATIVO
        /// </summary>
        /// <param name="descripcion"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPag"></param>
        /// <returns></returns>

        public List<T_MAE_NIVEL_EDUCATIVO> PRD_SEL_PAG_NIVEL_EDUCATIVO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEL_PAG_NIVEL_EDUCATIVO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Nivel_Educativo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_NIVEL_EDUCATIVO> l_MAE_NIVEL_EDUCATIVO = new List<T_MAE_NIVEL_EDUCATIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_NIVEL_EDUCATIVO o_T_MAE_NIVEL_EDUCATIVO = new T_MAE_NIVEL_EDUCATIVO();
                        o_T_MAE_NIVEL_EDUCATIVO.XID_NIVEL_EDUCATIVO = CShrapEncryption.EncryptString(dr["ID_NIVEL_EDUCATIVO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_NIVEL_EDUCATIVO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_NIVEL_EDUCATIVO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_NIVEL_EDUCATIVO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_NIVEL_EDUCATIVO.Add(o_T_MAE_NIVEL_EDUCATIVO);
                    }

                    cn.Close();
                    return l_MAE_NIVEL_EDUCATIVO;
                }
            }
        }

        /*
        public T_MAE_COLOR_OJO prd_det_color_ojo(T_MAE_COLOR_OJO o_MAE_COLOR_OJO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_color_ojo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ColorOjo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_COLOR_OJO.XID_COLOR_OJO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Color_Ojo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_COLOR_OJO obj_TMAE_COLOR_OJO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                        obj_TMAE_COLOR_OJO.ID_COLOR_OJO = 0;
                        obj_TMAE_COLOR_OJO.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJOS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_COLOR_OJO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_COLOR_OJO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_COLOR_OJO.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_COLOR_OJO.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();                    
                    }

                    cn.Close();
                    return obj_TMAE_COLOR_OJO;

                }
            }
        }

        public List<T_MAE_COLOR_OJO> prd_select_color_ojo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_color_ojo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Color_ojo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_COLOR_OJO> l_MAE_COLOR_OJO = new List<T_MAE_COLOR_OJO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_COLOR_OJO o_TMAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                        o_TMAE_COLOR_OJO.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJOS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_COLOR_OJO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_COLOR_OJO.Add(o_TMAE_COLOR_OJO);
                    }

                    cn.Close();
                    return l_MAE_COLOR_OJO;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_color_ojo(T_MAE_COLOR_OJO o_TMAE_COLOR_OJO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_color_ojo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_COLOR_OJO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_color_ojo(T_MAE_COLOR_OJO o_TMAE_COLOR_OJO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_color_ojo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ColorOjo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_COLOR_OJO.XID_COLOR_OJO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_COLOR_OJO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_OJO.FEC_ACT;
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
        */

    }
}

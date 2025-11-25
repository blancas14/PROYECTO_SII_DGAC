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
    public class T_MAE_TIPO_MOTIVO_EVA_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> prd_sel_pag_tip_mot_eva_lic(string txtDescripcion, int NumPag = 0 , int CantRegxPag = 10 )
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
               using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tip_mot_eva_lic", cn))
               {
                   cmd.BindByName = true;
                   cmd.CommandType = CommandType.StoredProcedure;
                   cmd.Parameters.Clear();
                   cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.Trim().ToUpper();
                   cmd.Parameters.Add("Out_Cur_tip_mot_eva_lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                   cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                   cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                   cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                   cn.Open();
                   cmd.ExecuteNonQuery();
                   OracleDataAdapter da = new OracleDataAdapter(cmd);

                   List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_MAE_TIPO_MOTIVO_EVA_LIC = new List<T_MAE_TIPO_MOTIVO_EVA_LIC>();

                   DataSet ds = new DataSet();
                   da.Fill(ds);

                   foreach (DataRow dr in ds.Tables[0].Rows)
                   {
                       T_MAE_TIPO_MOTIVO_EVA_LIC o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();
                       o_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                       o_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                       o_MAE_TIPO_MOTIVO_EVA_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                       o_MAE_TIPO_MOTIVO_EVA_LIC.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                       o_MAE_TIPO_MOTIVO_EVA_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                       l_MAE_TIPO_MOTIVO_EVA_LIC.Add(o_MAE_TIPO_MOTIVO_EVA_LIC);
                   }

                   cn.Close();
                   return l_MAE_TIPO_MOTIVO_EVA_LIC;

               }
            }
        }

        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> prd_select_tip_mot_eva_lic()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tip_mot_eva_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_tip_mot_eva_lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_MAE_TIPO_MOTIVO_EVA_LIC = new List<T_MAE_TIPO_MOTIVO_EVA_LIC>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MOTIVO_EVA_LIC obj_TMAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();
                        obj_TMAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_MOTIVO_EVA_LIC.Add(obj_TMAE_TIPO_MOTIVO_EVA_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_MOTIVO_EVA_LIC;

                }
            }
        }

        public T_MAE_TIPO_MOTIVO_EVA_LIC prd_det_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tip_mot_eva_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tip_mot_eva_lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.ID_TIPO_MOTIVO_EVA_LIC = 0;
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_MAE_TIPO_MOTIVO_EVA_LIC.DES_FLAG_ESTADO = dr["DES_FLAG_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_T_MAE_TIPO_MOTIVO_EVA_LIC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tip_mot_eva_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_MOTIVO_EVA_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.FEC_REG;                    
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
        
        public Dictionary<string, object> prd_actualiza_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_tip_mot_eva_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_MOTIVO_EVA_LIC.FLG_ESTADO).ToString();                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_MOTIVO_EVA_LIC.FEC_ACT;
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
        
    }
}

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
    public class T_GEND_DISCREP_CRI_COORDI_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_DISCREP_CRI_COORDI_DS> prd_sel_pag_criti_coordi_ds(string txtCoordinacionTecnica, string txtCriticidad, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_criti_coordi_ds", cn))
                {
                    string COORDINACION = txtCoordinacionTecnica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtCoordinacionTecnica.ToString().Trim(), VariablesWeb.AuthKey);
                    string CRITICIDAD = txtCriticidad.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtCriticidad.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(COORDINACION);
                    cmd.Parameters.Add("In_Id_Criticidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CRITICIDAD);
                    cmd.Parameters.Add("Out_Cur_Criti_Coordi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_DISCREP_CRI_COORDI_DS> l_GEND_DISCREP_CRI_COORDI_DS = new List<T_GEND_DISCREP_CRI_COORDI_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_DISCREP_CRI_COORDI_DS o_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS();
                        o_GEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_DISCREP_CRI_COORDI_DS.DES_COORDINACION = dr["DESC_COORTECNICA"].ToString().Trim();
                        o_GEND_DISCREP_CRI_COORDI_DS.DES_CRITICIDAD = dr["DES_CRITICIDAD"].ToString().Trim();
                        o_GEND_DISCREP_CRI_COORDI_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_DISCREP_CRI_COORDI_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_DISCREP_CRI_COORDI_DS.Add(o_GEND_DISCREP_CRI_COORDI_DS);
                    }

                    cn.Close();
                    return l_GEND_DISCREP_CRI_COORDI_DS;
                }
            }
        }

        public T_GEND_DISCREP_CRI_COORDI_DS prd_select_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_criti_coordi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Criti_Coordi_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Criti_Coordi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DISCREP_CRI_COORDI_DS obj_TGEND_DISCREP_CRI_COORDI_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS();
                        obj_TGEND_DISCREP_CRI_COORDI_DS.ID_DISCREP_CRI_COORDI_DS = 0;
                        obj_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DISCREP_CRI_COORDI_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRITICIDAD_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRITICIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        obj_TGEND_DISCREP_CRI_COORDI_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_DISCREP_CRI_COORDI_DS;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_criti_coordi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Criticidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRITICIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_DISCREP_CRI_COORDI_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.FEC_ACT;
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

        public Dictionary<string, object> prd_actua_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actua_criti_coordi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Criti_Coordi_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Criticidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRITICIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DISCREP_CRI_COORDI_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_DISCREP_CRI_COORDI_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_DISCREP_CRI_COORDI_DS.FEC_ACT;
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


    }
}

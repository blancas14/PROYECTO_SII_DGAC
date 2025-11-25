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
    public class T_GEND_TIP_ACTI_DS_COORD_TEC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del tipo lugar de vigilancia ds y coordinacion tecnica*/

        public List<T_GEND_TIP_ACTI_DS_COORD_TEC> prd_sel_pag_tip_act_ds_cor_tec(string txtCoordinacionTecnica, string txtTipoActividadDS, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_tip_act_ds_cor_tec", cn))
                {

                    string COORDTECNICA = txtCoordinacionTecnica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtCoordinacionTecnica.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOACTIVIDADDS = txtTipoActividadDS.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtTipoActividadDS.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(COORDTECNICA);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOACTIVIDADDS);
                    cmd.Parameters.Add("Out_Cur_Tip_Act_DS_Coor_Tec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_TIP_ACTI_DS_COORD_TEC> l_GEND_TIP_ACTI_DS_COORD_TEC = new List<T_GEND_TIP_ACTI_DS_COORD_TEC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC();
                        o_TGEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC = CShrapEncryption.EncryptString(dr["ID_TIP_ACTI_DS_COORD_TEC"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGEND_TIP_ACTI_DS_COORD_TEC.XDESTIPOACTIVIDADDS = dr["DESTIPOACTIVIDAD"].ToString().Trim();
                        o_TGEND_TIP_ACTI_DS_COORD_TEC.XDESCOORDTECNICA = dr["DESCOORTECNICA"].ToString().Trim();
                        o_TGEND_TIP_ACTI_DS_COORD_TEC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_TIP_ACTI_DS_COORD_TEC.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_TIP_ACTI_DS_COORD_TEC.Add(o_TGEND_TIP_ACTI_DS_COORD_TEC);
                    }

                    cn.Close();
                    return l_GEND_TIP_ACTI_DS_COORD_TEC;
                }
            }
        }


        public T_GEND_TIP_ACTI_DS_COORD_TEC prd_det_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_tip_act_ds_cor_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Act_DS_Cor_Tec", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tip_Act_DS_Coor_Tec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_TIP_ACTI_DS_COORD_TEC obj_TGEND_TIP_ACTI_DS_COORD_TEC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC = new T_GEND_TIP_ACTI_DS_COORD_TEC();
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC.ID_TIP_ACTI_DS_COORD_TEC = 0;
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC = CShrapEncryption.EncryptString(dr["ID_TIP_ACTI_DS_COORD_TEC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC.XCOORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        obj_TGEND_TIP_ACTI_DS_COORD_TEC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_TIP_ACTI_DS_COORD_TEC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tip_act_ds_cor_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TIP_ACTI_DS_COORD_TEC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.FEC_ACT;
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

        public Dictionary<string, object> prd_act_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_tip_act_ds_cor_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Act_DS_Cor_Tec", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XTIP_ACTI_DS_COORD_TEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_ACTI_DS_COORD_TEC.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TIP_ACTI_DS_COORD_TEC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_ACTI_DS_COORD_TEC.FEC_ACT;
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

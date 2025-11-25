using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_INICIO_LV_DA : BaseConexion
    {
        public List<T_MAE_INICIO_LV> prd_select_inicio_lv()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_select_inicio_lv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_INICIO_LV> lMaeInicio = new List<T_MAE_INICIO_LV>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INICIO_LV oMaeInicio = new T_MAE_INICIO_LV();
                        oMaeInicio.XID_INICIO_LV = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INICIO_LV"]), VariablesWeb.AuthKey);
                        oMaeInicio.DESC_CT = DataUtil.ObjectToString(dr["DESC_CT"]);
                        oMaeInicio.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        oMaeInicio.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        oMaeInicio.DESC_DIA = DataUtil.ObjectToString(dr["DESC_DIA"]);
                        oMaeInicio.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        lMaeInicio.Add(oMaeInicio);
                    }

                    cn.Close();

                    return lMaeInicio;
                }
            }
        }

        public T_MAE_INICIO_LV prd_get_inicio_lv(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_get_inicio_lv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inicio_LV", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_INICIO_LV oMaeInicio = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oMaeInicio = new T_MAE_INICIO_LV();
                        oMaeInicio.XID_INICIO_LV = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INICIO_LV"]), VariablesWeb.AuthKey);
                        oMaeInicio.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        oMaeInicio.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        oMaeInicio.DESC_CT = DataUtil.ObjectToString(dr["DESC_CT"]);
                        oMaeInicio.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        oMaeInicio.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        oMaeInicio.DESC_DIA = DataUtil.ObjectToString(dr["DESC_DIA"]);
                        oMaeInicio.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oMaeInicio;
                }
            }
        }

        public Dictionary<string, object> prd_update_inicio_lv(T_MAE_INICIO_LV o_MAE_INICIO_LV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_update_inicio_lv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inicio_LV", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_INICIO_LV.XID_INICIO_LV, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_INICIO_LV.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_INICIO_LV.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_INICIO_LV.DESC_MES;
                    cmd.Parameters.Add("In_Desc_Dia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_INICIO_LV.DESC_DIA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_INICIO_LV.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_INICIO_LV.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_INICIO_LV.FEC_ACT;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}

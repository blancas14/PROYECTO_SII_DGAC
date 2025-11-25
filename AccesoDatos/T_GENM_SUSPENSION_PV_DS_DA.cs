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
    public class T_GENM_SUSPENSION_PV_DS_DA : BaseConexion
    {

        public Dictionary<string, object> prd_inserta_suspension_pv(T_GENM_SUSPENSION_PV_DS o_TGENM_SUSPENSION_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_suspension_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_GIRO, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento_Baja", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_TIPO_DOCUMENTO_BAJA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Suspension", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.FECHA_SUSPENSION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_SUSPENSION_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suspension_PV_DS", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.MOTIVO.ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Suspension", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_SUSPENSION_VUELO.FLG_SUSPENSION).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("Id_Suspension_PV", CShrapEncryption.EncryptString(cmd.Parameters[10].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_suspension_pv(T_GENM_SUSPENSION_PV_DS o_TGENM_SUSPENSION_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_suspension_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suspension_PV_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_SUSPENSION_PV_DS, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Tipo_Documento_Baja", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_TIPO_DOCUMENTO_BAJA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Suspension", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.FECHA_SUSPENSION;
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.MOTIVO.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_SUSPENSION_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Suspension_PV", o_TGENM_SUSPENSION_VUELO.XID_SUSPENSION_PV_DS);

                    return result;

                }
            }
        }

        public List<T_GENM_SUSPENSION_PV_DS> prd_sel_insp_susp_pv(string INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_insp_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Susp_PV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUSPENSION_PV_DS> l_GENM_SUSPENSION_PV_DS = new List<T_GENM_SUSPENSION_PV_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUSPENSION_PV_DS o_TGENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS();
                        o_TGENM_SUSPENSION_PV_DS.ID_SUSPENSION_PV_DS = 0;                        
                        o_TGENM_SUSPENSION_PV_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_SUSPENSION_PV_DS.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_SUSPENSION_PV_DS.XRAZONSOCIAL = dr["XRAZONSOCIAL"].ToString().Trim();
                        l_GENM_SUSPENSION_PV_DS.Add(o_TGENM_SUSPENSION_PV_DS);
                    }

                    cn.Close();
                    return l_GENM_SUSPENSION_PV_DS;
                }
            }
        }

        public List<T_GENM_SUSPENSION_PV_DS> prd_sel_det_insp_susp_pv(string INSPECTOR, string PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_insp_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUSPENSION_PV_DS> l_GENM_SUSPENSION_PV_DS = new List<T_GENM_SUSPENSION_PV_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUSPENSION_PV_DS o_TGENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS();
                        o_TGENM_SUSPENSION_PV_DS.ID_SUSPENSION_PV_DS = 0;
                        o_TGENM_SUSPENSION_PV_DS.XID_SUSPENSION_PV_DS = CShrapEncryption.EncryptString(dr["ID_SUSPENSION_PV_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_SUSPENSION_PV_DS.DESCRIPCION_GIRO = dr["DES_GIRO"].ToString().Trim();
                        o_TGENM_SUSPENSION_PV_DS.DESCRIPCION_HABILITACION = dr["DES_HABILITACION"].ToString().Trim();
                        o_TGENM_SUSPENSION_PV_DS.XFECHA_SUSPENSION = DataUtil.DateToStrDMY(dr["FECHA_SUSPENSION"]);
                        o_TGENM_SUSPENSION_PV_DS.DES_ANO = dr["ANO"].ToString().Trim();
                        o_TGENM_SUSPENSION_PV_DS.DESCRIPCION_TIPO_DOCUMENTO = dr["DES_TIPO_DOC"].ToString().Trim();
                        l_GENM_SUSPENSION_PV_DS.Add(o_TGENM_SUSPENSION_PV_DS);                        
                    }

                    cn.Close();
                    return l_GENM_SUSPENSION_PV_DS;
                }
            }
        }

        public T_GENM_SUSPENSION_PV_DS prd_sel_det_susp_pv(T_GENM_SUSPENSION_PV_DS o_T_GENM_SUSPENSION_PV_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suspension_PV_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUSPENSION_PV_DS.XID_SUSPENSION_PV_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Suspension_PV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUSPENSION_PV_DS obj_T_GENM_SUSPENSION_PV_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_SUSPENSION_PV_DS = new T_GENM_SUSPENSION_PV_DS();
                        obj_T_GENM_SUSPENSION_PV_DS.ID_SUSPENSION_PV_DS = 0;
                        obj_T_GENM_SUSPENSION_PV_DS.XID_SUSPENSION_PV_DS = CShrapEncryption.EncryptString(dr["ID_SUSPENSION_PV_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.FECHA_SUSPENSION = Convert.ToDateTime(dr["FECHA_SUSPENSION"]);                        
                        obj_T_GENM_SUSPENSION_PV_DS.DESCRIPCION_GIRO = dr["DES_GIRO"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.DESCRIPCION_HABILITACION = dr["DES_HABILITACION"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.DESCRIPCION_TIPO_DOCUMENTO = dr["DES_TIPO_DOC"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.DES_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        obj_T_GENM_SUSPENSION_PV_DS.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.XID_TIPO_DOCUMENTO_BAJA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_BAJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.MOTIVO = dr["MOTIVO"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.FLG_SUSPENSION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENSION"].ToString().Trim()));
                        obj_T_GENM_SUSPENSION_PV_DS.HIDE_SUSPENSION = dr["FLG_SUSPENSION"].ToString().Trim();
                        obj_T_GENM_SUSPENSION_PV_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.XFECHA_SUSPENSION = dr["XFECHA_SUSPENSION"].ToString().Trim();              
                        //obj_T_GENM_SUSPENSION_PV_DS.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_SUSPENSION_PV_DS.XID_HABILITACION = "0";
                    }

                    cn.Close();
                    return obj_T_GENM_SUSPENSION_PV_DS;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_susp_plan_vigi(T_GENM_SUSPENSION_PV_DS o_TGENM_SUSPENSION_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_susp_plan_vigi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_SUSPENSION_VUELO.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.FEC_REG;
                    cmd.Parameters.Add("In_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_SUSPENSION_VUELO.MES;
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

        public List<T_GENM_USUARIO> prd_sel_email_susp()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_email_susp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }

    }
}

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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_TIPO_INSPECTOR_EMP_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del tipo inspector de empresa ds*/
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_pag_tip_ins_emp_ds(string txtRazonSocial, string txtInspector, string txtTipoInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_tip_ins_emp_ds", cn))
                {
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);
                    string INSPECTOR = txtInspector.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtInspector.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOINSPECTOR = txtTipoInspector.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtTipoInspector.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECTOR);
                    cmd.Parameters.Add("In_Id_Tipo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOINSPECTOR);
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TIPO_INSPECTOR_EMP_DS.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TIPO_INSPECTOR_EMP_DS.XNOMBREINSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TIPO_INSPECTOR_EMP_DS.XTIPOINSPECTOR = dr["DESCRIPCION"].ToString().Trim();
                        o_TIPO_INSPECTOR_EMP_DS.XFECHA_INICIO = dr["XFECHA_INICIO"].ToString().Trim();
                        o_TIPO_INSPECTOR_EMP_DS.XFECHA_FIN = dr["XFECHA_FIN"].ToString().Trim();
                        o_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TIPO_INSPECTOR_EMP_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_TIPO_INSPECTOR_EMP_DS.Add(o_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        /*Permite listar el tipo inspector de empresa ds por el identificador propio del tipo inspector de empresa ds*/
        public T_GENM_TIPO_INSPECTOR_EMP_DS prd_detalle_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_detalle_tip_ins_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TIPO_INSPECTOR_EMP_DS obj_TGENM_TIPO_INSPECTOR_EMP_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.ID_TIPO_INSPECTOR_EMP = 0;
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]);
                        obj_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_TIPO_INSPECTOR_EMP_DS;

                }
            }
        }

        /*Permite insertar el tipo inspector de empresa ds*/
        public Dictionary<string, object> prd_inserta_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tip_ins_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());
                    
                    return result;

                }
            }
        }

        /*Permite actualizar el tipo inspector de empresa ds*/
        public Dictionary<string, object> prd_actualiza_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_tip_ins_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA);
                    //cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_tip_ins_emp_ds(string TIPOINSPECTORDS, string INSPECTOR, string objAnio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tip_ins_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(TIPOINSPECTORDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAnio.Trim();
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_TIPO_INSPECTOR_EMP = 0;
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FECHA_FIN"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XRAZONSOCIAL = dr["XRAZONSOCIAL"].ToString().Trim();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"].ToString().Trim()));
                        l_GENM_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_pag_inspectores(string txtInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_inspectores", cn))
                {
                    string INSPECTOR = txtInspector.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtInspector.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECTOR);
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XNOMBREINSPECTOR = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XDESCOORD = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public Dictionary<string, object> prd_insert_tip_ins_emp_ds_xml(XElement xEleTipInsEmpDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_tip_ins_emp_ds_xml", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_EleTipInsEmpDS", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipInsEmpDS.ToString();                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite insertar el tipo inspector de empresa ds masivamente*/
        public Dictionary<string, object> prd_insert_inspect_coordi_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_inspect_coordi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_REG;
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

        public Dictionary<string, object> prd_inserta_tip_ins_emp_avs_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tip_ins_emp_avs_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_ANIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_MES;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_CIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_HABILITACION, VariablesWeb.AuthKey));               
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actual_tip_ins_emp_avs_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actual_tip_ins_emp_avs_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_ANIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_MES;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_CIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_ACT;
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

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_tip_ins_emp_ds_air_ope(string TIPOINSPECTORDS, string INSPECTOR, string In_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tip_ins_emp_ds_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(TIPOINSPECTORDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Anio.Trim();
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_TIPO_INSPECTOR_EMP = 0;                        
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XRAZONSOCIAL = dr["XRAZONSOCIAL"].ToString().Trim();                        
                        l_GENM_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_det_tpins_emp_air_ope(string TIPOINSPECTORDS, string INSPECTOR, string PERSONA_JURIDICA, string In_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_tpins_emp_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(TIPOINSPECTORDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Anio.Trim();
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_DET_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_TIPO_INSPECTOR_EMP = 0;
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FECHA_FIN"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.DESCRIPCION_GIRO = dr["DES_GIRO"].ToString().Trim();
                        //o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"].ToString().Trim()));
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR = dr["DESC_CORTA"].ToString().Trim();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ANIO = dr["FLG_ANIO"].ToString().Trim();
                        l_GENM_DET_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_DET_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public Dictionary<string, object> prd_insert_tip_ins_air_ope_xml(XElement xEleTipInsEmpDS, string fech_inicio, string fech_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_tip_ins_air_ope_xml", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleTipInsEmpDS", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipInsEmpDS.ToString();
                    cmd.Parameters.Add("In_Str_Fech_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fech_inicio.Trim()).Date;
                    cmd.Parameters.Add("In_Str_Fech_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fech_fin.ToString()).Date;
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

        public Dictionary<string, object> prd_delete_tp_insp_air_ope_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_delete_tp_insp_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                    //cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;                    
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

        public Dictionary<string, object> prd_inserta_tp_ins_emp_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tp_ins_emp_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FEC_REG;
                    //cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE).ToString();                    
                    cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Asignasion", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_ASIGNACION;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_TIPO_INSPECTOR_EMP_DS prd_sel_det_emp_air_ope_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_emp_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Emp_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TIPO_INSPECTOR_EMP_DS obj_T_GENM_TIPO_INSPECTOR_EMP_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.ID_TIPO_INSPECTOR_EMP = 0;
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.DESCRIPCION_GIRO = dr["DES_GIRO"].ToString().Trim();
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"].ToString().Trim()));
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_ASIGNACION = DataUtil.ObjectToDateTime(dr["FECHA_ASIGNACION"]);
                    }

                    cn.Close();
                    return obj_T_GENM_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_tip_ins_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_tip_ins_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FEC_ACT;
                    //cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_RESPONSABLE).ToString();
                    cmd.Parameters.Add("In_Flg_Responsable", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Asignasion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_INSPECTOR_EMP_DS.FECHA_ASIGNACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_INSPECTOR_EMP_DS.FLG_ESTADO).ToString();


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

        public Dictionary<string, object> prd_delete_tip_ins_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_delete_tip_ins_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_Emp", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_inspector_rai(int Id_Datos_Rai, int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_inspector_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Datos_Rai);
                    cmd.Parameters.Add("In_Id_Ct", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_DET_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();                        
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        l_GENM_DET_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_DET_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_otro_inspector_rai(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_otro_inspector_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> T_GENM_USUARIOS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_USUARIO = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.NOMBRE_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_USUARIO.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_data_inspector_rai(int Id_Reporte_Rai, int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_data_inspector_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Reporte_Rai);
                    cmd.Parameters.Add("In_Id_Ct", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_DET_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        l_GENM_DET_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_DET_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

    }
}

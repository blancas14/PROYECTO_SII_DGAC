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
    public class T_GENM_PLAN_PRUEBA_SEGURIDAD_DA : BaseConexion
    {
        public List<T_GENM_PLAN_PRUEBA_SEGURIDAD> prd_pag_plan_prueba_seguridad(int Id_Coordinacion_Tecnica, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_pag_plan_prueba_seguridad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PLAN_PRUEBA_SEGURIDAD> l_T_Genm_Plan_Prueba_Seguridad = new List<T_GENM_PLAN_PRUEBA_SEGURIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_PRUEBA_SEGURIDAD o_T_Genm_Plan_Prueba = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                        o_T_Genm_Plan_Prueba.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_PLAN_PRUEBA_SEGURIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Prueba.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_T_Genm_Plan_Prueba.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_T_Genm_Plan_Prueba.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                        o_T_Genm_Plan_Prueba.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Genm_Plan_Prueba.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_T_Genm_Plan_Prueba_Seguridad.Add(o_T_Genm_Plan_Prueba);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Prueba_Seguridad;
                }
            }
        }

        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_det_plan_prueba_seguridad(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_det_plan_prueba_seguridad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Prueba_Seguridad.XID_PLAN_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_PRUEBA_SEGURIDAD Prueba_Seguridad = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Prueba_Seguridad = new T_GENM_PLAN_PRUEBA_SEGURIDAD();
                        Prueba_Seguridad.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_PLAN_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        Prueba_Seguridad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        Prueba_Seguridad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        Prueba_Seguridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return Prueba_Seguridad;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_plan_prueba_seg(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_plan_prueba_seg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Prueba_Seguridad.ID_ANO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Prueba_Seguridad.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Prueba_Seguridad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Prueba_Seguridad.FEC_REG;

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
        public Dictionary<string, object> prd_update_plan_prueba_seg(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_plan_prueba_seg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Prueba_Seguridad.XID_PLAN_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Prueba_Seguridad.ID_ANO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Prueba_Seguridad.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Prueba_Seguridad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Prueba_Seguridad.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Prueba_Seguridad.FLG_ESTADO).ToString();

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
        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_get_all_inspeccion_ps(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_all_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Plan_PS.DESCRIPCION_ANO.Trim());
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_PS.ID_INSPECTOR);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_PRUEBA_SEGURIDAD Plan_Prueba_Seguridad = new T_GENM_PLAN_PRUEBA_SEGURIDAD();

                    List<T_GENM_PLAN_ANUAL_PS> l_GENM_PLAN_PS = new List<T_GENM_PLAN_ANUAL_PS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ANUAL_PS o_Plan_Anual = new T_GENM_PLAN_ANUAL_PS();
                        o_Plan_Anual.XID_PLAN_ANUAL_PS = CShrapEncryption.EncryptString(dr["ID_PLAN_ANUAL_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Plan_Anual.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Plan_Anual.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Plan_Anual.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Plan_Anual.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Plan_Anual.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_Plan_Anual.DESC_TIPO_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA"]);
                        o_Plan_Anual.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Plan_Anual.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        l_GENM_PLAN_PS.Add(o_Plan_Anual);
                    }
                    Plan_Prueba_Seguridad.l_T_Plan_Anual_PS = l_GENM_PLAN_PS;

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_TMAE_MES.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_TMAE_MES);
                    }
                    Plan_Prueba_Seguridad.l_T_Mae_Mes = l_MAE_MES;

                    cn.Close();

                    return Plan_Prueba_Seguridad;
                }
            }
        }
        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_rpt_plan_ps(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_rpt_plan_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_PS.XID_PLAN_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Plan_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_Anual_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_PRUEBA_SEGURIDAD Plan_Prueba_Seguridad = new T_GENM_PLAN_PRUEBA_SEGURIDAD();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Plan_Prueba_Seguridad.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_PLAN_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        Plan_Prueba_Seguridad.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        Plan_Prueba_Seguridad.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);                        
                    }                                       

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_TMAE_MES.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_TMAE_MES);
                    }
                    Plan_Prueba_Seguridad.l_T_Mae_Mes = l_MAE_MES;

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_TGENM_CIUDAD.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }
                    Plan_Prueba_Seguridad.l_T_Genm_Ciudad = l_GENM_CIUDAD;

                    List<T_GENM_GIRO> l_GENM_GIRO = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_GIRO o_TGENM_GIRO = new T_GENM_GIRO();
                        o_TGENM_GIRO.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_TGENM_GIRO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_GIRO.Add(o_TGENM_GIRO);
                    }
                    Plan_Prueba_Seguridad.l_T_Genm_Giro = l_GENM_GIRO;

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_TMAE_TIPO_PRUEBA_SEGURIDAD = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_TMAE_TIPO_PRUEBA_SEGURIDAD.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_TMAE_TIPO_PRUEBA_SEGURIDAD.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_TIPO_PRUEBA_SEGURIDAD.Add(o_TMAE_TIPO_PRUEBA_SEGURIDAD);
                    }
                    Plan_Prueba_Seguridad.l_T_Mae_Tipo_Prueba = l_MAE_TIPO_PRUEBA_SEGURIDAD;

                    List<T_GENM_PLAN_ANUAL_PS> l_GENM_PLAN_ANUAL_PS = new List<T_GENM_PLAN_ANUAL_PS>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_PLAN_ANUAL_PS o_TGENM_PLAN_ANUAL_PS = new T_GENM_PLAN_ANUAL_PS();
                        o_TGENM_PLAN_ANUAL_PS.ID_PLAN_ANUAL_PS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_ANUAL_PS"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_TGENM_PLAN_ANUAL_PS.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_TGENM_PLAN_ANUAL_PS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_TGENM_PLAN_ANUAL_PS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_TGENM_PLAN_ANUAL_PS.NOMBRE_INSPECTOR_PLANIFICA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR_PLANIFICA"]);
                        o_TGENM_PLAN_ANUAL_PS.NOMBRE_INSPECTOR_EJECUTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR_EJECUTA"]);
                        l_GENM_PLAN_ANUAL_PS.Add(o_TGENM_PLAN_ANUAL_PS);
                    }
                    Plan_Prueba_Seguridad.l_T_Plan_Anual_PS = l_GENM_PLAN_ANUAL_PS;

                    cn.Close();

                    return Plan_Prueba_Seguridad;
                }
            }
        }
        
    }
}

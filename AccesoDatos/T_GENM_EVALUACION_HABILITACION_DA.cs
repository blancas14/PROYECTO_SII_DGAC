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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_EVALUACION_HABILITACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_HAB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_evaluacion_Hab", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Evalucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_HAB.XID_TIPO_EVALUACION_LIC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_HAB.XID_HABILITACION_LIC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FECHA_PROX_EVALUACION;
                    cmd.Parameters.Add("In_Fecha_Prorroga", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FECHA_PRORROGA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EVALUACION_HAB.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_EVALUACION_HABILITACION> prd_sel_pag_Evaluacion_Hab(string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_Evaluacion_Hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Habilitacion.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_HABILITACION> l_GENM_EVALUACION_LIC = new List<T_GENM_EVALUACION_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_HABILITACION o_T_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION();
                        o_T_GENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION = CShrapEncryption.EncryptString(dr["ID_EVALUACION_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_PROX_EVALUACION = dr["FECHA_PROX_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_EVALUACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        l_GENM_EVALUACION_LIC.Add(o_T_GENM_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_GENM_EVALUACION_LIC;

                }
            }
        }

        public T_GENM_EVALUACION_HABILITACION prd_det_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_T_GENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_det_Evaluacion_Hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_EVALUACION_LIC.ID_EVALUACION_HABILITACION = 0;
                        o_T_GENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION = CShrapEncryption.EncryptString(dr["ID_EVALUACION_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.FECHA_EXPEDICION = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_EXPEDICION"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_PROX_EVALUACION = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_PROX_EVALUACION"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_VENCIMIENTO"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_PRORROGA = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_PRORROGA"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.XFLG_PRORROGA = dr["FLG_PRORROGA"].ToString().Trim();
                    }

                    cn.Close();
                    return o_T_GENM_EVALUACION_LIC;

                }
            }
        }

        public Dictionary<string, object> prd_act_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_act_Evaluacion_Hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_EVALUACION_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PROX_EVALUACION;
                    cmd.Parameters.Add("In_Fecha_Prorroga", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PRORROGA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_ACT;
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
    }
}

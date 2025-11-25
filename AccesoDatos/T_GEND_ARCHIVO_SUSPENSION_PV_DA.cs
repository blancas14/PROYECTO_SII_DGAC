using AccesoDatos.Base;
using Entidades;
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
    public class T_GEND_ARCHIVO_SUSPENSION_PV_DA : BaseConexion
    {

        public Dictionary<string, object> prd_insert_file_susp_pv(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_file_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suspension_PV_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Suspension_DS.XID_SUSPENSION_PV_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Suspension_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_IdArchivoSuspension", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("IdArchivo", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_act_file_susp_pv(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_file_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Suspension_PV", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Suspension_DS.XID_ARCHIVO_SUSPENSION_PV, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Suspension_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Suspension_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("IdArchivo", CShrapEncryption.DecryptString(o_T_Gend_Archivo_Suspension_DS.XID_ARCHIVO_SUSPENSION_PV, VariablesWeb.AuthKey));
                    return result;

                }
            }
        }

        public List<T_GEND_ARCHIVO_SUSPENSION_PV> prd_sel_files_susp(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_files_susp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suspension_PV_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Suspension_DS.XID_SUSPENSION_PV_DS.Trim(), VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_SUSPENSION_PV> l_T_Gend_Archivo_Suspension_DS = new List<T_GEND_ARCHIVO_SUSPENSION_PV>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_SUSPENSION_PV obj_T_Gend_Archivo_Suspension_DS = new T_GEND_ARCHIVO_SUSPENSION_PV();
                        obj_T_Gend_Archivo_Suspension_DS.XID_ARCHIVO_SUSPENSION_PV = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SUSPENSION_PV"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Suspension_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Suspension_DS.XID_SUSPENSION_PV_DS = CShrapEncryption.EncryptString(dr["ID_SUSPENSION_PV_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Suspension_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_Gend_Archivo_Suspension_DS.Add(obj_T_Gend_Archivo_Suspension_DS);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Suspension_DS;
                }
            }
        }

        public Dictionary<string, object> prd_del_file_suspension(string Id_Archivo_Suspension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_del_file_suspension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Archivo_Suspension_PV", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo_Suspension.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("ruta", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GEND_ARCHIVO_SUSPENSION_PV prd_det_archivo_suspension_pv(string Id_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_archivo_suspension_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Suspension_PV", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_SUSPENSION_PV obj_T_Gend_Archivo_Suspension_DS = new T_GEND_ARCHIVO_SUSPENSION_PV();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        obj_T_Gend_Archivo_Suspension_DS.XID_ARCHIVO_SUSPENSION_PV = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SUSPENSION_PV"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Suspension_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Suspension_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_Gend_Archivo_Suspension_DS;
                }
            }
        }

    }
}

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
    public class T_GEND_ARCHIVO_DIS_MEDICO_DA : BaseConexion
    {
        public List<T_GEND_ARCHIVO_DIS_MEDICO> prd_sel_files_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_sel_files_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Archivo_Dis_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO.Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_DIS_MEDICO> l_T_Gend_Archivo_Discrepancia_DS = new List<T_GEND_ARCHIVO_DIS_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_DIS_MEDICO obj_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DIS_MEDICO();
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DIS_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA_MEDICO = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_Gend_Archivo_Discrepancia_DS.Add(obj_T_Gend_Archivo_Discrepancia_DS);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Discrepancia_DS;
                }
            }
        }
        public Dictionary<string, object> prd_insert_file_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_insert_file_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_IdArchivoDiscrepancia", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Discrepancia_Medica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("IdArchivo", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_act_file_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_act_file_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo_Dis_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("IdArchivo", CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO, VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public T_GEND_ARCHIVO_DIS_MEDICO prd_det_archivo_discrepancia(string Id_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_det_archivo_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_DIS_MEDICO obj_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DIS_MEDICO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        obj_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DIS_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_Gend_Archivo_Discrepancia_DS;
                }
            }
        }

        public Dictionary<string, object> prd_delete_file_discrepancia(string Id_Archivo_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_delete_file_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo_Discrepancia, VariablesWeb.AuthKey);
                   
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

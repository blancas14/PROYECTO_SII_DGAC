using AccesoDatos.Base;
using Entidades.Helpers;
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
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GEND_ARCHIVO_USER_IDE_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_file_user_ide(T_GEND_ARCHIVO_USER_IDE o_T_GEND_ARCHIVO_USER_IDE_DA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_file_user_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Ins_Empresa_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GEND_ARCHIVO_USER_IDE_DA.XID_INS_EMPRESA_IDE, VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE_DA.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE_DA.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_ARCHIVO_USER_IDE_DA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE_DA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE_DA.FEC_REG;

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

        public T_GEND_ARCHIVO_USER_IDE prd_get_file_ide(int Id_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_file_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_User_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Archivo;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ARCHIVO_USER_IDE o_Genm_Archivo = new T_GEND_ARCHIVO_USER_IDE();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        o_Genm_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                    }



                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }

        public Dictionary<string, object> prd_delete_file_user_ide(T_GEND_ARCHIVO_USER_IDE o_T_GEND_ARCHIVO_USER_IDE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_delete_file_user_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo_User_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE.ID_ARCHIVO_USER_IDE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_USER_IDE.FEC_ACT;
                    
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

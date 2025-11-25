using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_FILE_RPT_RAI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_file_rpt_rai(T_GEND_FILE_RPT_RAI o_File)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_insertar_file_rpt_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_File.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_File.ARCHIVO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_File.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_File.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_File.FEC_REG;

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

        public T_GEND_FILE_RPT_RAI prd_get_rpt_rai(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_rpt_rai", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Index;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_FILE_RPT_RAI o_GENM_FILE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_FILE = new T_GEND_FILE_RPT_RAI();
                        o_GENM_FILE.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_FILE.ARCHIVO = DataUtil.NullString(dr["ARCHIVO"]);
                    }

                    cn.Close();

                    return o_GENM_FILE;
                }
            }
        }
    }
}

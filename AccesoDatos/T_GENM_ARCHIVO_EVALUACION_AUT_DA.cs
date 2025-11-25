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
    public class T_GENM_ARCHIVO_EVALUACION_AUT_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERTA_ARCHIVO_COLABORACION_AUT(T_GENM_ARCHIVO_EVALUACION_AUT o_GENM_ARCHIVO_EVALUACION_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_ARCHIVO_COLABORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_HDerivacion_Permiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_ARCHIVO_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Desc_FIle", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.DESC_FILE.Trim();
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.NOMBRE_ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_ARCHIVO_EVALUACION_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ARCHIVO_EVALUACION_AUT.FEC_ACT;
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

        public T_GENM_ARCHIVO_EVALUACION_AUT PRD_DETALLE_DOC_EVALUACION(T_GENM_ARCHIVO_EVALUACION_AUT o_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_DOC_COLABORACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_EvaluacionAUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Documento.XID_ARCHIVO_EVALUACION_AUT.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo_EvaluacionAUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ARCHIVO_EVALUACION_AUT o_GENM_ARCHIVO_EVALUACION_AUT = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_ARCHIVO_EVALUACION_AUT = new T_GENM_ARCHIVO_EVALUACION_AUT();
                        o_GENM_ARCHIVO_EVALUACION_AUT.ID_ARCHIVO_EVALUACION_AUT = 0;
                        o_GENM_ARCHIVO_EVALUACION_AUT.XID_ARCHIVO_EVALUACION_AUT = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_EVALUACION_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ARCHIVO_EVALUACION_AUT.DESC_FILE = dr["DESC_FILE"].ToString().Trim();
                        o_GENM_ARCHIVO_EVALUACION_AUT.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_GENM_ARCHIVO_EVALUACION_AUT;

                }
            }
        }


    }
}

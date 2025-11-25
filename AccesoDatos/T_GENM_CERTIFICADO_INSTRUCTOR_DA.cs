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
    public class T_GENM_CERTIFICADO_INSTRUCTOR_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_certificado(T_GENM_CERTIFICADO_INSTRUCTOR oCertificado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICADO_INSTRUCTOR.prd_insertar_certificado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Certificado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oCertificado.ID_ACRONIMO);
                    cmd.Parameters.Add("In_Id_Materia_Avsec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oCertificado.ID_MATERIA_AVSEC);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oCertificado.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oCertificado.ID_CARGO);
                    cmd.Parameters.Add("In_Id_Instructor", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oCertificado.ID_INSTRUCTOR);
                    cmd.Parameters.Add("In_Nombre_Instructor", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oCertificado.NOMBRE_INSTRUCTOR).ToUpper();
                    cmd.Parameters.Add("In_Fec_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oCertificado.FEC_EXPEDICION).Date;
                    cmd.Parameters.Add("In_Fec_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oCertificado.FEC_VENCIMIENTO).Date;
                    cmd.Parameters.Add("In_Archivo_Foto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oCertificado.ARCHIVO_FOTO).ToLower();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oCertificado.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oCertificado.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Certificado", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Numero_Certificado", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_CERTIFICADO_INSTRUCTOR> prd_pag_certificado(string In_Nombre, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICADO_INSTRUCTOR.prd_pag_certificado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Nombre).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICADO_INSTRUCTOR> l_Vuelo = new List<T_GENM_CERTIFICADO_INSTRUCTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICADO_INSTRUCTOR o_Certificado = new T_GENM_CERTIFICADO_INSTRUCTOR();
                        o_Certificado.XID_CERTIFICADO_INSTRUCTOR = CShrapEncryption.EncryptString(dr["ID_CERTIFICADO_INSTRUCTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Certificado.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        o_Certificado.DESC_FECHA_EXPEDICION = DataUtil.ObjectToStringTryParse(dr["FEC_EXPEDICION"]);
                        o_Certificado.DESC_FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FEC_VENCIMIENTO"]);
                        o_Certificado.ARCHIVO_FOTO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO_FOTO"]);
                        o_Certificado.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Certificado.DESC_MATERIA = DataUtil.ObjectToStringTryParse(dr["DESC_MATERIA"]);
                        o_Certificado.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_Vuelo.Add(o_Certificado);
                    }

                    cn.Close();
                    return l_Vuelo;
                }
            }
        }

    }
}

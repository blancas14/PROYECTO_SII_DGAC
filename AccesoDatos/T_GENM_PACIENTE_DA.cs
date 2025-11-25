using AccesoDatos.Base;
using Entidades;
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
    public class T_GENM_PACIENTE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_paciente(T_GENM_PACIENTE o_T_GENM_PACIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_paciente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Pac_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_APELLIDO_PATERNO.ToUpper();
                    cmd.Parameters.Add("In_Pac_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_APELLIDO_MATERNO.ToUpper();
                    cmd.Parameters.Add("In_Pac_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_NOMBRES.ToUpper();
                    cmd.Parameters.Add("In_Pac_Fec_Nac", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_FEC_NAC;
                    cmd.Parameters.Add("In_Pac_Nacionalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_NACIONALIDAD.ToUpper();
                    cmd.Parameters.Add("In_Pac_Lugar_Nac", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_LUGAR_NAC.ToUpper();
                    cmd.Parameters.Add("In_Pac_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_DIRECCION.ToUpper();
                    cmd.Parameters.Add("In_Pac_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_TELEFONO;
                    cmd.Parameters.Add("In_Pac_Celular", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_CELULAR;
                    cmd.Parameters.Add("In_Pac_Grupo_Sanguinea", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_GRUPO_SANGUINEO.ToUpper();
                    cmd.Parameters.Add("In_Pac_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Pac_Sexo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.PAC_SEXO.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Id_Color_Cabello", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_COLOR_CABELLO;
                    cmd.Parameters.Add("In_Id_Color_Ojos", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_COLOR_OJOS;
                    cmd.Parameters.Add("In_Id_Tipo_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_TIPO_FISICO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_PACIENTE.FEC_ACT;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Paciente", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[20].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[21].Value.ToString().Trim());
                    result.Add("Id_Paciente", cmd.Parameters[22].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_PACIENTE> prd_sel_pag_paciente(string txtTipoDocumento, string txtNumeroDoc, string txtApellidos, string txtNombres, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_paciente", cn))
                {
                    string TIPODOCUMENTO = txtTipoDocumento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtTipoDocumento.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPODOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNumeroDoc.Trim();
                    cmd.Parameters.Add("In_Apellidos", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtApellidos.Trim().ToUpper();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNombres.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PACIENTE> l_GENM_PACIENTE = new List<T_GENM_PACIENTE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PACIENTE o_GENM_PACIENTE = new T_GENM_PACIENTE();
                        o_GENM_PACIENTE.XID_PACIENTE = CShrapEncryption.EncryptString(dr["ID_PACIENTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PACIENTE.PAC_APELLIDO_PATERNO = dr["PAC_APELLIDO_PATERNO"].ToString().Trim();
                        o_GENM_PACIENTE.PAC_APELLIDO_MATERNO = dr["PAC_APELLIDO_MATERNO"].ToString().Trim();
                        o_GENM_PACIENTE.PAC_NOMBRES = dr["PAC_NOMBRES"].ToString().Trim();
                        o_GENM_PACIENTE.DES_TIPO_DOCUMENTO = dr["DES_TIPO_DOCUMENTO"].ToString().Trim();
                        o_GENM_PACIENTE.PAC_NUMERO_DOCUMENTO = dr["PAC_NUMERO_DOCUMENTO"].ToString().Trim();
                        o_GENM_PACIENTE.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_GENM_PACIENTE.Add(o_GENM_PACIENTE);
                    }

                    cn.Close();
                    return l_GENM_PACIENTE;
                }
            }
        }

        public T_GENM_PACIENTE prd_select_detalle_paciente(string XIDPACIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_select_detalle_paciente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Paciente", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XIDPACIENTE.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PACIENTE o_TGENM_PACIENTE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_PACIENTE = new T_GENM_PACIENTE();
                        o_TGENM_PACIENTE.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim().ToUpper();
                        o_TGENM_PACIENTE.PAC_NUMERO_DOCUMENTO = dr["PAC_NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_PACIENTE.DES_TIPO_DOCUMENTO = dr["DES_TIPO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_PACIENTE.PAC_NACIONALIDAD = dr["PAC_NACIONALIDAD"].ToString().Trim().ToUpper();                       
                    }

                    cn.Close();

                    return o_TGENM_PACIENTE;
                }
            }
        }

    }
}

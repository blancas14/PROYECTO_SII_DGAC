using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_RPT_RESULT_APTO_MEDICO_DA : BaseConexion
    {
        public List<T_GENM_RPT_RESULT_APTO_MEDICO> prd_search_apto_medico(string APELLIDOS, string NOMBRES, string IN_FECHA_INICIO, string IN_FECHA_FIN, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.PRD_SEARCH_PACIENTES_EVALUADOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Apellidos", OracleDbType.Varchar2, ParameterDirection.Input).Value = APELLIDOS;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(IN_FECHA_INICIO == "" ? null : IN_FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(IN_FECHA_FIN == "" ? null : IN_FECHA_FIN);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RPT_RESULT_APTO_MEDICO> lGenmRptResultAptoMedico = new List<T_GENM_RPT_RESULT_APTO_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RPT_RESULT_APTO_MEDICO oGenmRptResultAptoMedico = new T_GENM_RPT_RESULT_APTO_MEDICO();
                        oGenmRptResultAptoMedico.XID_RPT_RESULT_APTO_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RPT_RESULT_APTO_MEDICO"]), VariablesWeb.AuthKey);
                        oGenmRptResultAptoMedico.APELLIDOS = DataUtil.ObjectToString(dr["APELLIDOS"]);
                        oGenmRptResultAptoMedico.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        oGenmRptResultAptoMedico.FECHA = DataUtil.ObjectToString(dr["FECHA"]);
                        oGenmRptResultAptoMedico.APTITUD_FINAL = DataUtil.ObjectToString(dr["APTITUD_FINAL"]);
                        oGenmRptResultAptoMedico.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmRptResultAptoMedico.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        lGenmRptResultAptoMedico.Add(oGenmRptResultAptoMedico);
                    }

                    cn.Close();

                    return lGenmRptResultAptoMedico;
                }
            }
        }
    }
}

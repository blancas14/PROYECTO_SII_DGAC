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
    public class T_GENM_EVALUADOR_LICENCIA_DA : BaseConexion
    {
        public List<T_GENM_EVALUADOR_LICENCIA> prd_lista_evaluador_licencia(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_lista_evaluador_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Comple", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUADOR_LICENCIA> l_Tripulante_Insp = new List<T_GENM_EVALUADOR_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUADOR_LICENCIA o_Evaluador = new T_GENM_EVALUADOR_LICENCIA();
                        o_Evaluador.XID_EVALUADOR_LICENCIA = CShrapEncryption.EncryptString(dr["ID_EVALUADOR_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.XID_EVALUACION_COMPLEMENTARIA = CShrapEncryption.EncryptString(dr["ID_EVALUACION_COMPLEMENTARIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(dr["NOMBRES_EVAL"]);
                        o_Evaluador.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_EVAL"]);
                        o_Evaluador.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_EVAL"]);
                        o_Evaluador.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Evaluador.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_FUNCION"]);
                        o_Evaluador.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluador.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Evaluador.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Evaluador.XFECHA_APTO_MEDICO = DataUtil.DateToStrDMY(dr["FECHA_APTO_MEDICO"]);
                        o_Evaluador.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_EVAL"]);
                        l_Tripulante_Insp.Add(o_Evaluador);
                    }

                    cn.Close();
                    return l_Tripulante_Insp;
                }
            }
        }
    }
}

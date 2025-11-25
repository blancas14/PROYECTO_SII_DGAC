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
    public class T_GEND_EVALUACION_RESULTADO_DA : BaseConexion
    {
        public List<T_GEND_EVALUACION_RESULTADO> prd_lista_evaluacion_resultado(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_lista_evaluacion_resultado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Comple", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EVALUACION_RESULTADO> l_Evaluacion_Resultado = new List<T_GEND_EVALUACION_RESULTADO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUACION_RESULTADO o_Evaluacion_Resultado = new T_GEND_EVALUACION_RESULTADO();
                        o_Evaluacion_Resultado.XID_EVALUACION_RESULTADO = CShrapEncryption.EncryptString(dr["ID_EVALUACION_RESULTADO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Evaluacion_Resultado.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Evaluacion_Resultado.ID_DIMENSION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_DIMENSION_IDE"]);
                        o_Evaluacion_Resultado.ID_SUBDIMENSION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_SUBDIMENSION_IDE"]);
                        o_Evaluacion_Resultado.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Evaluacion_Resultado.DESC_DIMENSION = DataUtil.ObjectToStringTryParse(dr["DESC_DIMENSION"]);
                        o_Evaluacion_Resultado.DESC_SUBDIMENSION = DataUtil.ObjectToStringTryParse(dr["DESC_SUBDIMENSION"]);
                        o_Evaluacion_Resultado.DESC_RESULTADO = DataUtil.ObjectToStringTryParse(dr["DESC_RESULTADO"]);
                        o_Evaluacion_Resultado.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        l_Evaluacion_Resultado.Add(o_Evaluacion_Resultado);
                    }

                    cn.Close();
                    return l_Evaluacion_Resultado;
                }
            }
        }
    }
}

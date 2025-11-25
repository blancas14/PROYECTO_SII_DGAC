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
using AccesoDatos.Base;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GENM_MATRIZ_RBS_DA : BaseConexion
    {
        public T_GENM_MATRIZ_RBS prd_get_datos_matriz(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_matriz", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor_Matriz", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Intensidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_MATRIZ_RBS o_Matriz = new T_GENM_MATRIZ_RBS();
                    o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS = new T_GENM_RESULTADO_MATRIZ_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_MATRIZ_RBS> l_Matriz = new List<T_GENM_MATRIZ_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MATRIZ_RBS o_Data = new T_GENM_MATRIZ_RBS();
                        o_Data.ID_MATRIZ_RBS = DataUtil.ObjectToIntTryParse(dr["ID_MATRIZ_RBS"]);
                        o_Data.FILA_EXPOSICION = DataUtil.ObjectToStringTryParse(dr["FILA_EXPOSICION"]);
                        o_Data.COLUMNA_RIESGO = DataUtil.ObjectToStringTryParse(dr["COLUMNA_RIESGO"]);
                        o_Data.LETRA_EXPOSICION = DataUtil.ObjectToStringTryParse(dr["LETRA_EXPOSICION"]);
                        o_Data.VALOR = DataUtil.ObjectToStringTryParse(dr["VALOR"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Matriz.Add(o_Data);
                    }
                    o_Matriz.l_T_GENM_MATRIZ_RBS = l_Matriz;

                    List<T_GENM_INTENSIDAD_RBS> l_Intensidad = new List<T_GENM_INTENSIDAD_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_INTENSIDAD_RBS o_Data = new T_GENM_INTENSIDAD_RBS();
                        o_Data.ID_INTENSIDAD_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INTENSIDAD_RBS"]);
                        o_Data.FILA_PERIORICIDAD = DataUtil.ObjectToStringTryParse(dr["FILA_PERIORICIDAD"]);
                        o_Data.COLUMNA_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Data.VALOR = DataUtil.ObjectToStringTryParse(dr["VALOR"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Intensidad.Add(o_Data);
                    }
                    o_Matriz.l_T_GENM_INTENSIDAD_RBS = l_Intensidad;

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS.PUNTAJE_IDE = DataUtil.ObjectToStringTryParse(dr["PUNTAJE_IDE"]);
                        o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS.PUNTAJE_IDR = DataUtil.ObjectToStringTryParse(dr["PUNTAJE_IDR"]);
                        o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS.PUNTAJE_IDR_IDE = DataUtil.ObjectToStringTryParse(dr["PUNTAJE_IDR_IDE"]);
                        o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS.COLUMNA_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Matriz.o_T_GENM_RESULTADO_MATRIZ_RBS.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);                        
                    }

                    cn.Close();
                    return o_Matriz;
                }
            }
        }

        public bool prd_insertar_resultado_matriz(T_GENM_MATRIZ_RBS o_Matriz)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_insertar_resultado_matriz", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Matriz.XID_VIGILANCIA_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Matriz.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Matriz.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Matriz.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    bool flg_resultado = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    

                    return flg_resultado;


                }
            }

        }
    }
}

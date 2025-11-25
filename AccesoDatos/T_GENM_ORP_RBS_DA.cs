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
    public class T_GENM_ORP_RBS_DA : BaseConexion
    {
        public T_GENM_ORP_RBS prd_get_datos_orp(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_orp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor_Orp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Nivel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ORP_RBS o_ORP = new T_GENM_ORP_RBS();
                    o_ORP.o_T_GENM_RESULTADO_ORP_RBS = new T_GENM_RESULTADO_ORP_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_ORP_RBS> l_Orp = new List<T_GENM_ORP_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ORP_RBS o_Data = new T_GENM_ORP_RBS();
                        o_Data.ID_ORP_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ORP_RBS"]);
                        o_Data.XID_ORP_RBS = CShrapEncryption.EncryptString(dr["ID_ORP_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Data.DESCRIPCION_RIESGO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_RIESGO"]);
                        o_Data.DESCRIPCION_NIVEL_01 = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NIVEL_01"]);
                        o_Data.DESCRIPCION_NIVEL_02 = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NIVEL_02"]);
                        o_Data.DESCRIPCION_NIVEL_03 = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NIVEL_03"]);
                        o_Data.XID_ORP_NIVEL_RBS = DataUtil.ObjectToStringTryParse(dr["ID_ORP_NIVEL_RBS"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ORP_NIVEL_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ID_NIVEL_ORP_RBS = DataUtil.ObjectToIntTryParse(dr["ID_NIVEL_ORP_RBS"]);
                        o_Data.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Data.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]).Equals(string.Empty) ? DataUtil.ObjectToStringTryParse(dr["PESO_ORP"]) : DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_Data.PUNTAJE_X_PESO = DataUtil.ObjectToStringTryParse(dr["PUNTAJE_X_PESO"]);
                        o_Data.FLG_SELECCIONABLE = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_SELECCIONABLE"]));
                        o_Data.TEXTO_AYUDA = DataUtil.ObjectToStringTryParse(dr["TEXTO_AYUDA"]);
                        l_Orp.Add(o_Data);
                    }
                    o_ORP.l_T_GENM_ORP_RBS = l_Orp;

                    List<T_MAE_NIVEL_ORP_RBS> l_Nivel_Orp = new List<T_MAE_NIVEL_ORP_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_NIVEL_ORP_RBS o_Data = new T_MAE_NIVEL_ORP_RBS();
                        o_Data.ID_NIVEL_ORP_RBS = DataUtil.ObjectToIntTryParse(dr["ID_NIVEL_ORP_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.PUNTAJE = DataUtil.ObjectToIntTryParse(dr["PUNTAJE"]);
                        l_Nivel_Orp.Add(o_Data);
                    }
                    o_ORP.l_T_MAE_NIVEL_ORP_RBS = l_Nivel_Orp;

                    List<T_MAE_CATEGORIA_ORP_RBS> l_Categoria_Orp = new List<T_MAE_CATEGORIA_ORP_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_CATEGORIA_ORP_RBS o_Data = new T_MAE_CATEGORIA_ORP_RBS();
                        o_Data.ID_CATEGORIA_ORP_RBS = DataUtil.ObjectToIntTryParse(dr["ID_CATEGORIA_ORP_RBS"]);
                        o_Data.RANGO = DataUtil.ObjectToStringTryParse(dr["RANGO"]);
                        o_Data.PUNTAJE = DataUtil.ObjectToIntTryParse(dr["PUNTAJE"]);
                        o_Data.RANGO_I = DataUtil.ObjectToStringTryParse(dr["RANGO_I"]);
                        o_Data.RANGO_F = DataUtil.ObjectToStringTryParse(dr["RANGO_F"]);
                        l_Categoria_Orp.Add(o_Data);
                    }

                    o_ORP.l_T_MAE_CATEGORIA_ORP_RBS = l_Categoria_Orp;

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.TOTAL_NIVEL_01 = DataUtil.ObjectToIntTryParse(dr["TOTAL_NIVEL_01"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.TOTAL_NIVEL_02 = DataUtil.ObjectToIntTryParse(dr["TOTAL_NIVEL_02"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.TOTAL_NIVEL_03 = DataUtil.ObjectToIntTryParse(dr["TOTAL_NIVEL_03"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.TOTAL_NIVEL_NA = DataUtil.ObjectToIntTryParse(dr["TOTAL_NIVEL_NA"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.TOTAL_PREGUNTA_NIVEL = DataUtil.ObjectToIntTryParse(dr["TOTAL_PREGUNTA_NIVEL"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.PUNTAJE_TOTAL = DataUtil.ObjectToStringTryParse(dr["PUNTAJE_TOTAL"]);
                        o_ORP.o_T_GENM_RESULTADO_ORP_RBS.NUM_CATEGORIA = DataUtil.ObjectToIntTryParse(dr["NUM_CATEGORIA"]);

                    }



                    cn.Close();
                    return o_ORP;
                }
            }
        }

    }
}

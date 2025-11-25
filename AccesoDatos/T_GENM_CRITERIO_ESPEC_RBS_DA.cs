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

namespace AccesoDatos
{
    public class T_GENM_CRITERIO_ESPEC_RBS_DA :BaseConexion
    {
        public T_GENM_CRITERIO_ESPEC_RBS prd_get_datos_especificos(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_especificos", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor_Datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Poblacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Poblacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_LV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CRITERIO_ESPEC_RBS o_Especifico = new T_GENM_CRITERIO_ESPEC_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CRITERIO_ESPEC_RBS> l_Especifico = new List<T_GENM_CRITERIO_ESPEC_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CRITERIO_ESPEC_RBS o_Data = new T_GENM_CRITERIO_ESPEC_RBS();
                        o_Data.ID_CRITERIO_ESPEC_RBS = DataUtil.ObjectToIntTryParse(dr["ID_CRITERIO_ESPEC_RBS"]);
                        o_Data.XID_CRITERIO_ESPEC_RBS = CShrapEncryption.EncryptString(dr["ID_CRITERIO_ESPEC_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.CRITERIO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.XID_POBLA_CRITERIO_RBS = DataUtil.ObjectToStringTryParse(dr["ID_POBLA_CRITERIO_RBS"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_POBLA_CRITERIO_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ID_POBLACION_RBS = DataUtil.ObjectToIntTryParse(dr["ID_POBLACION_RBS"]);
                        o_Data.VALOR_MUESTRA = DataUtil.ObjectToIntTryParse(dr["VALOR_MUESTRA"]);
                        l_Especifico.Add(o_Data);
                    }
                    o_Especifico.l_T_GENM_CRITERIO_ESPEC_RBS = l_Especifico;

                    List<T_GENM_POBLACION_RBS> lista_Poblacion = new List<T_GENM_POBLACION_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_POBLACION_RBS o_Data = new T_GENM_POBLACION_RBS();
                        o_Data.ID_POBLACION_RBS = DataUtil.ObjectToIntTryParse(dr["ID_POBLACION_RBS"]);
                        o_Data.FILA_POBLACION = DataUtil.ObjectToStringTryParse(dr["FILA_POBLACION"]);
                        o_Data.COLUMNA_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Data.COLUMNA_MATRIZ = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Data.VALOR = DataUtil.ObjectToIntTryParse(dr["VALOR"]);
                        lista_Poblacion.Add(o_Data);
                    }
                    o_Especifico.listaT_GENM_POBLACION_RBS = lista_Poblacion;

                    List<T_GENM_POBLACION_RBS> l_Poblacion = new List<T_GENM_POBLACION_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_POBLACION_RBS o_Data = new T_GENM_POBLACION_RBS();
                        o_Data.ID_POBLACION_RBS = DataUtil.ObjectToIntTryParse(dr["ID_POBLACION_RBS"]);
                        o_Data.FILA_POBLACION = DataUtil.ObjectToStringTryParse(dr["FILA_POBLACION"]);
                        o_Data.COLUMNA_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Data.COLUMNA_MATRIZ = DataUtil.ObjectToStringTryParse(dr["COLUMNA_INTENSIDAD"]);
                        o_Data.VALOR = DataUtil.ObjectToIntTryParse(dr["VALOR"]);
                        l_Poblacion.Add(o_Data);
                    }
                    o_Especifico.l_T_GENM_POBLACION_RBS = l_Poblacion;

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Data = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Data.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Data.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_Data.VALOR = DataUtil.ObjectToStringTryParse(dr["VALOR"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Lista.Add(o_Data);
                    }
                    o_Especifico.l_T_GENM_LISTA_VERIFICACION_DSA = l_Lista;


                    cn.Close();
                    return o_Especifico;
                }
            }
        }
    }
}

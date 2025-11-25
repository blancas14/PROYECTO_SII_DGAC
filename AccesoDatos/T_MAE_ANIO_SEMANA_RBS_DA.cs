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

namespace AccesoDatos
{
    public class T_MAE_ANIO_SEMANA_RBS_DA : BaseConexion
    {
        public T_MAE_ANIO_SEMANA_RBS prd_get_programacion_rbs(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_programacion_rbs", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Semana", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ANIO_SEMANA_RBS o_Datos = new T_MAE_ANIO_SEMANA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANIO_SEMANA_RBS> l_Semana = new List<T_MAE_ANIO_SEMANA_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANIO_SEMANA_RBS o_Data = new T_MAE_ANIO_SEMANA_RBS();
                        o_Data.ID_ANIO_SEMANA_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ANIO_SEMANA_RBS"]);
                        o_Data.ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO"]); ;
                        o_Data.TRIMESTRE = DataUtil.ObjectToStringTryParse(dr["TRIMESTRE"]);
                        o_Data.SEMANA = DataUtil.ObjectToStringTryParse(dr["SEMANA"]);
                        l_Semana.Add(o_Data);
                    }
                    o_Datos.l_T_MAE_ANIO_SEMANA_RBS = l_Semana;

                    List<T_GENM_LISTA_VERIFICACION_DSA> l_Lista = new List<T_GENM_LISTA_VERIFICACION_DSA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Data = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Data.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Data.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        l_Lista.Add(o_Data);
                    }
                    o_Datos.l_T_GENM_LISTA_VERIFICACION_DSA = l_Lista;

                    List<T_GEND_SEMANA_INSPEC_RBS> l_Programacion = new List<T_GEND_SEMANA_INSPEC_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_SEMANA_INSPEC_RBS o_Data = new T_GEND_SEMANA_INSPEC_RBS();
                        o_Data.ID_SEMANA_INSPEC_RBS = DataUtil.ObjectToIntTryParse(dr["ID_SEMANA_INSPEC_RBS"]);
                        o_Data.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(dr["ID_VIGILANCIA_RBS"]);
                        o_Data.ID_ANIO_SEMANA_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ANIO_SEMANA_RBS"]);
                        o_Data.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        l_Programacion.Add(o_Data);
                    }
                    o_Datos.l_T_GEND_SEMANA_INSPEC_RBS = l_Programacion;


                    cn.Close();
                    return o_Datos;
                }
            }
        }
    }
}

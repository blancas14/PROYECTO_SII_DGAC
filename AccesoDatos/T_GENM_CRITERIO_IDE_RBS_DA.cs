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
    public class T_GENM_CRITERIO_IDE_RBS_DA : BaseConexion
    {
        public T_GENM_CRITERIO_IDE_RBS prd_get_datos_ide(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_ide", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor_Ide", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Nivel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Leyenda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CRITERIO_IDE_RBS o_Criterio_Ide = new T_GENM_CRITERIO_IDE_RBS();
                    o_Criterio_Ide.o_T_GENM_RESULTADO_IDE_RBS = new T_GENM_RESULTADO_IDE_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CRITERIO_IDE_RBS> l_Criterio = new List<T_GENM_CRITERIO_IDE_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CRITERIO_IDE_RBS o_Data = new T_GENM_CRITERIO_IDE_RBS();
                        o_Data.ID_CRITERIO_IDE_RBS = DataUtil.ObjectToIntTryParse(dr["ID_CRITERIO_IDE_RBS"]);
                        o_Data.XID_CRITERIO_IDE_RBS = CShrapEncryption.EncryptString(dr["ID_CRITERIO_IDE_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.CRITERIO = DataUtil.ObjectToStringTryParse(dr["CRITERIO"]);
                        o_Data.CALIFICACION = DataUtil.ObjectToStringTryParse(dr["CALIFICACION"]);
                        o_Data.XID_IDE_CRITERIO_RBS = DataUtil.ObjectToStringTryParse(dr["ID_IDE_CRITERIO_RBS"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_IDE_CRITERIO_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ID_NIVEL_IDE_RBS = DataUtil.ObjectToIntTryParse(dr["ID_NIVEL_IDE_RBS"]);
                        o_Data.PUNTAJE = DataUtil.ObjectToIntTryParse(dr["PUNTAJE"]);
                        l_Criterio.Add(o_Data);
                    }
                    o_Criterio_Ide.l_T_GENM_CRITERIO_IDE_RBS = l_Criterio;

                    List<T_MAE_NIVEL_IDE_RBS> l_Nivel_Ide = new List<T_MAE_NIVEL_IDE_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_NIVEL_IDE_RBS o_Data = new T_MAE_NIVEL_IDE_RBS();
                        o_Data.ID_NIVEL_IDE_RBS = DataUtil.ObjectToIntTryParse(dr["ID_NIVEL_IDE_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.PUNTAJE = DataUtil.ObjectToIntTryParse(dr["PUNTAJE"]);
                        l_Nivel_Ide.Add(o_Data);
                    }
                    o_Criterio_Ide.l_T_MAE_NIVEL_IDE_RBS = l_Nivel_Ide;

                    List<T_MAE_LEYENDA_IDE_RBS> l_Leyenda_Ide = new List<T_MAE_LEYENDA_IDE_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_LEYENDA_IDE_RBS o_Data = new T_MAE_LEYENDA_IDE_RBS();
                        o_Data.ID_LEYENDA_IDE_RBS = DataUtil.ObjectToIntTryParse(dr["ID_LEYENDA_IDE_RBS"]);
                        o_Data.DESC_VALOR_IDE = DataUtil.ObjectToStringTryParse(dr["DESC_VALOR_IDE"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.VALOR_IDE_I = DataUtil.ObjectToIntTryParse(dr["VALOR_IDE_I"]);
                        o_Data.VALOR_IDE_F = DataUtil.ObjectToIntTryParse(dr["VALOR_IDE_F"]);
                        o_Data.DESC_IDE = DataUtil.ObjectToStringTryParse(dr["DESC_IDE"]);
                        l_Leyenda_Ide.Add(o_Data);
                    }
                    o_Criterio_Ide.l_T_MAE_LEYENDA_IDE_RBS = l_Leyenda_Ide;

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        o_Criterio_Ide.o_T_GENM_RESULTADO_IDE_RBS.PUNTAJE_TOTAL_IDE = DataUtil.ObjectToIntTryParse(dr["PUNTAJE_TOTAL_IDE"]);
                        o_Criterio_Ide.o_T_GENM_RESULTADO_IDE_RBS.CATEGORIA_IDE = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_IDE"]);

                    }

                    cn.Close();
                    return o_Criterio_Ide;
                }
            }
        }
    }
}

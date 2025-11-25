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
    public class T_MAE_LIBRO_RBS_DA : BaseConexion
    {
        public List<T_MAE_LIBRO_RBS> prd_get_libro_rbs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_libro_rbs", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_LIBRO_RBS> l_MAE_TIPO_LIBRO = new List<T_MAE_LIBRO_RBS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_LIBRO_RBS o_T_MAE_LIBRO_RBS = new T_MAE_LIBRO_RBS();
                        o_T_MAE_LIBRO_RBS.ID_LIBRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_LIBRO_RBS"]);
                        o_T_MAE_LIBRO_RBS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_MAE_LIBRO_RBS.TITULO = DataUtil.ObjectToStringTryParse(dr["TITULO"]);
                        o_T_MAE_LIBRO_RBS.URL_BOTON_01 = DataUtil.ObjectToStringTryParse(dr["URL_BOTON_01"]);
                        o_T_MAE_LIBRO_RBS.URL_BOTON_02 = DataUtil.ObjectToStringTryParse(dr["URL_BOTON_02"]);
                        o_T_MAE_LIBRO_RBS.DESC_BOTON_01 = DataUtil.ObjectToStringTryParse(dr["DESC_BOTON_01"]);
                        o_T_MAE_LIBRO_RBS.DESC_BOTON_02 = DataUtil.ObjectToStringTryParse(dr["DESC_BOTON_02"]);
                        l_MAE_TIPO_LIBRO.Add(o_T_MAE_LIBRO_RBS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LIBRO;
                }
            }
        }
    }
}

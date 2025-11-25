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
    public class T_GENM_ORIENTACION_LV_DA : BaseConexion
    {
        public List<T_GENM_ORIENTACION_LV> prd_get_orientacion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_orientacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_ORIENTACION_LV>  l_T_GENM_ORIENTACION_LV = new List<T_GENM_ORIENTACION_LV>();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_T_GENM_ORIENTACION_LV = new T_GENM_ORIENTACION_LV();
                        o_T_GENM_ORIENTACION_LV.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_T_GENM_ORIENTACION_LV.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_T_GENM_ORIENTACION_LV.ID_TIPO_ORIENTACION_LV = Convert.ToInt32(dr["ID_TIPO_ORIENTACION_LV"]);
                        o_T_GENM_ORIENTACION_LV.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_T_GENM_ORIENTACION_LV.Add(o_T_GENM_ORIENTACION_LV);
                    }

                    cn.Close();

                    return l_T_GENM_ORIENTACION_LV;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_orientacion(T_GENM_ORIENTACION_LV o_T_GENM_ORIENTACION_LV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_orientacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Orientacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GENM_ORIENTACION_LV.ID_TIPO_ORIENTACION_LV);
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GENM_ORIENTACION_LV.ID_CONTENIDO_LISTA_DSA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ORIENTACION_LV.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ORIENTACION_LV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ORIENTACION_LV.FEC_REG;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}

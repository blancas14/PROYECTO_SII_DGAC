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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_RESPUESTA_CIAA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_res_ciaa(T_GEND_RESPUESTA_CIAA o_Respuesta, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_inserta_res_ciaa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Observacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Respuesta.XID_OBSERVACION_CIAA, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Respuesta.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Respuesta.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Respuesta.FEC_REG;

                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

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

        public List<T_GEND_RESPUESTA_CIAA> prd_select_res_ciaa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_select_res_ciaa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Observacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_RESPUESTA_CIAA> l_RESPUESTA = new List<T_GEND_RESPUESTA_CIAA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_RESPUESTA_CIAA o_Observacion = new T_GEND_RESPUESTA_CIAA();
                        o_Observacion.XID_RESPUESTA_CIAA = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_CIAA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Observacion.XID_OBSERVACION_CIAA = CShrapEncryption.EncryptString(dr["ID_OBSERVACION_CIAA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Observacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Observacion.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        l_RESPUESTA.Add(o_Observacion);
                    }

                    cn.Close();
                    return l_RESPUESTA;
                }
            }
        }

    }
}

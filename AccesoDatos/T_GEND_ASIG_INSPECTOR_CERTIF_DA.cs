using AccesoDatos.Base;
using Entidades;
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
    public class T_GEND_ASIG_INSPECTOR_CERTIF_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_asig_inspector(XElement xEleInspector, string XID_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_asig_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_EleInspector", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspector.ToString();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_CERTIFICACION);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[3].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_ASIG_INSPECTOR_CERTIF> prd_select_GrupoInspectores (T_GEND_ASIG_INSPECTOR_CERTIF obj)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_select_GrupoInspectores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj.XID_PROCESO_CERTIFICACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new List<T_GEND_ASIG_INSPECTOR_CERTIF>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ASIG_INSPECTOR_CERTIF o_T_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XNUMERODOC = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XDESCOORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.FLG_JPC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_JPC"].ToString().Trim()));
                        l_GEND_ASIG_INSPECTOR_CERTIF.Add(o_T_GEND_ASIG_INSPECTOR_CERTIF);
                    }

                    cn.Close();
                    return l_GEND_ASIG_INSPECTOR_CERTIF;

                }
            }
        }

    }
}

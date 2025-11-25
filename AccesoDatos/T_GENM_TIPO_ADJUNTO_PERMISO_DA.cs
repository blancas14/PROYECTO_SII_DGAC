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
    public class T_GENM_TIPO_ADJUNTO_PERMISO_DA : BaseConexion
    {

        //PAGINA LOS TIPOS DE DOCUMENTOS A REMITIR
        public List<T_GENM_TIPO_ADJUNTO_PERMISO> PRD_PAG_ADJUNTO_PERMISO(string XID_PERMISO_AMBITO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_PAG_ADJUNTO_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = XID_PERMISO_AMBITO.Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERMISO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Adjunto_Permiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_ADJUNTO_PERMISO> l_GENM_TIPO_ADJUNTO_PERMISO = new List<T_GENM_TIPO_ADJUNTO_PERMISO>();
                    T_GENM_TIPO_ADJUNTO_PERMISO obj_GENM_TIPO_ADJUNTO_PERMISO = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_TIPO_ADJUNTO_PERMISO = new T_GENM_TIPO_ADJUNTO_PERMISO();
                        obj_GENM_TIPO_ADJUNTO_PERMISO.XID_PERMISO_AMBITO = XID_PERMISO_AMBITO;//CShrapEncryption.EncryptString(dr["ID_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_ADJUNTO_PERMISO.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString(dr["ID_TIPO_ADJUNTO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_ADJUNTO_PERMISO.DESC_DOCUMENTO = DataUtil.NullString(dr["DESC_DOCUMENTO"]);
                        obj_GENM_TIPO_ADJUNTO_PERMISO.FLG_CHECK = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CHECK"]));

                        l_GENM_TIPO_ADJUNTO_PERMISO.Add(obj_GENM_TIPO_ADJUNTO_PERMISO);
                    }

                    cn.Close();

                    return l_GENM_TIPO_ADJUNTO_PERMISO;
                }
            }
        }

        //INSERTA LOS DOCUMENTOA A ASOCIAR
        public Dictionary<string, object> PRD_INSERT_ASOCIACION_DOCUMENTOS_PERMISO_AUT(string XID_PERMISO_AMBITO, XElement xEleDocuments)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_DOC_ASOC_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoAmbito", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERMISO_AMBITO.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_xEleDocuments", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDocuments.ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }
    }
}

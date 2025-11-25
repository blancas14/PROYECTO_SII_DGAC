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
    public class T_GEND_RESPONSABLE_INSPECCION_DA : BaseConexion
    {
        public List<T_GEND_RESPONSABLE_INSPECCION> prd_lista_inspeccion_responsa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_inspeccion_responsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_RESPONSABLE_INSPECCION> l_Responsable_Insp = new List<T_GEND_RESPONSABLE_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Responsable = new T_GEND_RESPONSABLE_INSPECCION();
                        o_Responsable.XID_RESPONSABLE_INSPECCION = CShrapEncryption.EncryptString(dr["ID_RESPONSABLE_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Responsable.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Responsable.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(dr["NOMBRES_RESP"]);
                        o_Responsable.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_RESP"]);
                        o_Responsable.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_RESP"]);
                        o_Responsable.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Responsable.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Responsable.XID_CARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Responsable.DESC_CARGO = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO"]);
                        o_Responsable.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Responsable.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(dr["NUMERO_TELEFONO"]);
                        o_Responsable.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_Responsable_Insp.Add(o_Responsable);
                    }

                    cn.Close();
                    return l_Responsable_Insp;
                }
            }
        }
    }
}

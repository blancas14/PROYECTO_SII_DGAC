using AccesoDatos.Base;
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
    public class T_GENM_FIRMA_RESPONSABLE_DGAC_DA : BaseConexion
    {
        public T_GENM_FIRMA_RESPONSABLE_DGAC Prd_Detalle_Firma_Responsable_DGAC(string XID_UNIDAD_ORGANICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_FIRMA_RESPONSABLE_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FIRMA_RESPONSABLE_DGAC obj_GENM_FIRMA_RESPONSABLE_DGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_FIRMA_RESPONSABLE_DGAC = new T_GENM_FIRMA_RESPONSABLE_DGAC();
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.XID_FIRMA_RESPONSABLE_DGAC = CShrapEncryption.EncryptString(dr["ID_FIRMA_RESPONSABLE_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.FULL_NAME_PERSONA_NATURAL = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.FLG_ENCARGATURA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENCARGATURA"].ToString()));
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA = dr["NOM_FIRMA"].ToString().Trim();
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.RUTA_FIRMA = dr["RUTA_FIRMA"].ToString().Trim();
                        obj_GENM_FIRMA_RESPONSABLE_DGAC.IMG_CONTINGENCIA = (dr["IMG_CONTINGENCIA"] == DBNull.Value) ? null : (byte[])dr["IMG_CONTINGENCIA"];
                    }
                    cn.Close();
                    return obj_GENM_FIRMA_RESPONSABLE_DGAC;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Firma_Responsable_DGAC(T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_FIRMA_RESP_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_FIRMA_RESPONSABLE_DGAC.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_FIRMA_RESPONSABLE_DGAC.XID_USUARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_FIRMA_RESPONSABLE_DGAC.XCARGO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Encargatura", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FIRMA_RESPONSABLE_DGAC.FLG_ENCARGATURA).ToString();
                    cmd.Parameters.Add("In_Nombre_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA;
                    cmd.Parameters.Add("In_Ruta_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.RUTA_FIRMA;
                    cmd.Parameters.Add("In_Img_Contigencia", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.IMG_CONTINGENCIA;             
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_ACT;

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

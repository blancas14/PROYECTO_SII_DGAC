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
    public class T_GEND_HDERIVACION_PERMISO_AUT_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERTA_COLABORACION(T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERTA_COLABORACION_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Derivacion_Permiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Atencion.XID_DERIVACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Atencion.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Aprobado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Atencion.FLG_APROBADO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Atencion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Atencion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Atencion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Atencion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Atencion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_hderivacion_Permiso_AUT", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Area", OracleDbType.Int32, ParameterDirection.Input).Value = (int)EnumJefeArea.DCA;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("Id_hderivacion_Permiso_AUT", CShrapEncryption.EncryptString(cmd.Parameters[10].Value.ToString().Trim(), VariablesWeb.AuthKey) );

                    return result;

                }
            }
        }


        public Dictionary<string, object> PRD_DELETE_COLABORACION(T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_DELETE_COLABORACION_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_HDerivacion_Permiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Atencion.XID_HDERIVACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GEND_HDERIVACION_PERMISO_AUT PRD_MSELECT_COLABORACION_AUT(T_GEND_HDERIVACION_PERMISO_AUT o_GEND_HDERIVACION_PERMISO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_COLABORACION_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Hderivacion_Permiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_HDERIVACION_PERMISO_AUT.XID_HDERIVACION_PERMISO_AUT.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Hderiva_Permiso_AUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_HDERIVACION_PERMISO_AUT o_GEND_HDERIVACION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_HDERIVACION = new T_GEND_HDERIVACION_PERMISO_AUT();
                        o_GEND_HDERIVACION.ID_HDERIVACION_PERMISO_AUT = 0;
                        o_GEND_HDERIVACION.XID_HDERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_HDERIVACION_PERMISO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_HDERIVACION.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_HDERIVACION.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GEND_HDERIVACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_HDERIVACION.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString().Trim());
                        o_GEND_HDERIVACION.FLG_DOC_ADJUNTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DOC_ADJUNTO"].ToString().Trim()));
                        o_GEND_HDERIVACION.XID_ARCHIVO_EVALUACION_AUT = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_EVALUACION_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return o_GEND_HDERIVACION;

                }
            }
        }

    }
}

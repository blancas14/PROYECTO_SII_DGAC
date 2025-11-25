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
    public class T_GENM_PROGRAMA_ESPECIALIDAD_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_PROG_ESPEC(T_GENM_PROGRAMA_ESPECIALIDAD o_TGENM_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_PROG_ESPEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_CodigoPrograma", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.CODIGO_PROGRAMA);
                    cmd.Parameters.Add("In_Id_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_PROGRAMA_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_PROG_ESPC(T_GENM_PROGRAMA_ESPECIALIDAD o_TGENM_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_PROG_ESPC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_MPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_PROGRAMA_ESPECIALIDAD.XID_MPROGRAMA_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_CodigoPrograma", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.CODIGO_PROGRAMA);
                    cmd.Parameters.Add("In_Id_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_PROGRAMA_ESPECIALIDAD.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_PROGRAMA_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_PROGRAMA_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_PROGRAMA_ESPECIALIDAD PRD_MSELECT_PROG_ESPECD(string XID_DIRECCION_COORDINACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_PROG_ESPECD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Dir_Coord", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PROGRAMA_ESPECIALIDAD o_GENM_PROGRAMA_ESPECIALIDAD = new T_GENM_PROGRAMA_ESPECIALIDAD();
                    T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr1 in ds.Tables[0].Rows)
                    {
                        o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();
                        o_GEND_DIRECCION_COORDINACION.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr1["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_DIRECCION_COORDINACION.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr1["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_DIRECCION_COORDINACION.DES_DIRECCION = dr1["DESC_DIRECCION"].ToString().Trim();
                        o_GEND_DIRECCION_COORDINACION.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr1["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_DIRECCION_COORDINACION.DES_COORDINACION = dr1["DESC_COORDINACION"].ToString().Trim();
                        o_GEND_DIRECCION_COORDINACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_ESTADO"].ToString().Trim()));
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_GENM_PROGRAMA_ESPECIALIDAD = new T_GENM_PROGRAMA_ESPECIALIDAD();
                        o_GENM_PROGRAMA_ESPECIALIDAD.XID_MPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_MPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PROGRAMA_ESPECIALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_PROGRAMA_ESPECIALIDAD.CODIGO_PROGRAMA = dr["CODIGO_PROGRAMA"].ToString().Trim();
                        o_GENM_PROGRAMA_ESPECIALIDAD.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"].ToString());
                        o_GENM_PROGRAMA_ESPECIALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                    }

                    o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION = o_GEND_DIRECCION_COORDINACION;

                    return o_GENM_PROGRAMA_ESPECIALIDAD;
                }
            }
        }

    }
}

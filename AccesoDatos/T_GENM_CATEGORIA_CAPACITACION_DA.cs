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
    public class T_GENM_CATEGORIA_CAPACITACION_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_CONFIG_CATEGORIA(T_GENM_CATEGORIA_CAPACITACION o_TGENM_CATEGORIA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CONFIG_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CategoriaCapacitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Frecuencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CATEGORIA_CAPACITACION.FLG_FRECUENCIA).ToString();
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_CATEGORIA_CAPACITACION.FRECUENCIA);
                    cmd.Parameters.Add("In_Flg_Generico", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CATEGORIA_CAPACITACION.FLG_GENERICO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CATEGORIA_CAPACITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CATEGORIA_CAPACITACION.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CATEGORIA_CAPACITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CATEGORIA_CAPACITACION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_CATEGORIA_CAPACITACION PRD_MSELECT_HCATEGORIA (string XID_CATEGORIA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_HCATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CATEGORIA_CAPACITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CATEGORIA_CAPACITACION obj_Categoria = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Categoria = new T_GENM_CATEGORIA_CAPACITACION();
                        obj_Categoria.XID_CATEGORIA_CAPACITACION = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_CAPACITACION"].ToString(), VariablesWeb.AuthKey);
                        obj_Categoria.FLG_FRECUENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FRECUENCIA"].ToString()));
                        obj_Categoria.FRECUENCIA = DataUtil.ObjectToInt32(dr["FRECUENCIA"]) == 0 ? "" : dr["FRECUENCIA"].ToString().Trim();
                        obj_Categoria.FLG_GENERICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_GENERICO"].ToString()));
                    }

                    return obj_Categoria;
                }
            }
        }

        public List<T_GENM_CATEGORIA_CAPACITACION> PRD_VIEW_PROG_ENTRENAMIENTO(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_VIEW_PROG_ENTRENAMIENTO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TiempoNotificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32((int)EnumNotificacionCurso.PLAZO_NOTIFICACION);
                    cmd.Parameters.Add("Out_Cur_Entrenamiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CATEGORIA_CAPACITACION> l_GENM_CATEGORIA_CAPACITACION = new List<T_GENM_CATEGORIA_CAPACITACION>();
                    T_GENM_CATEGORIA_CAPACITACION o_T_GENM_CATEGORIA_CAPACITACION = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_CATEGORIA_CAPACITACION = new T_GENM_CATEGORIA_CAPACITACION();
                        o_T_GENM_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_CAPACITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CATEGORIA_CAPACITACION.ID_CATEGORIA_CAPACITACION = Convert.ToInt32(dr["ID_CATEGORIA_CAPACITACION"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.DESC_CATEGORIA = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.ID_CATEGORIA_ORIGEN = DataUtil.ObjectToInt32(dr["ID_CATEGORIA_ORIGEN"]);

                        o_T_GENM_CATEGORIA_CAPACITACION.FLG_FRECUENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FRECUENCIA"]));
                        o_T_GENM_CATEGORIA_CAPACITACION.FRECUENCIA = DataUtil.ObjectToInt32(dr["FRECUENCIA"]).ToString();
                        o_T_GENM_CATEGORIA_CAPACITACION.FLG_GENERICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_INSPECTOR"]));
                        o_T_GENM_CATEGORIA_CAPACITACION.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CATEGORIA_CAPACITACION.ID_CAPACITACION_PERSONAL = DataUtil.ObjectToInt32(dr["ID_CAPACITACION_PERSONAL"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.STR_FEC_CAPACITACION = DataUtil.NullString(dr["FEC_CAPACITACION"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.STR_FEC_VIGENCIA =   DataUtil.NullString(dr["FEC_VIGENCIA"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.STR_FEC_ALERTA = DataUtil.NullString(dr["FEC_ALERTA"]);

                        o_T_GENM_CATEGORIA_CAPACITACION.ID_INSPECTOR = DataUtil.ObjectToInt32(dr["ID_INSPECTOR"]);
                        o_T_GENM_CATEGORIA_CAPACITACION.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);

                        l_GENM_CATEGORIA_CAPACITACION.Add(o_T_GENM_CATEGORIA_CAPACITACION);
                    }

                    cn.Close();
                    return l_GENM_CATEGORIA_CAPACITACION;
                }
            }
        }

    }
}

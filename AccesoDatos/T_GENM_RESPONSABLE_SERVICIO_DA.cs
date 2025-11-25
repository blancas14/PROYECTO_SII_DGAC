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
    public class T_GENM_RESPONSABLE_SERVICIO_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERTA_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_TGENM_RESPONSABLE_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_INSERT_RESPONSABLESERVICIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoRegistroServicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_TIPO_REGISTRO_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_PanelServicio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_PANEL_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_RESPONSABLE_SERVICIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_RESPONSABLE_SERVICIO.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.FEC_ACT;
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

        //LISTADO DE PERSONAL RESPONSABLES (RECLAMOS Y SUGERENCIAS)
        public List<T_GENM_RESPONSABLE_SERVICIO> PRD_SEL_PAG_RESPONSABLE(string Id_Servicio, string Str_Usuario, string Id_TipoAtención, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_PAGINA_RESPONSABLES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(Id_Servicio).Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Id_Servicio.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Atencion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(Id_TipoAtención).Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Id_TipoAtención.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Str_Responsable", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Usuario.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Responsable", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESPONSABLE_SERVICIO> l_GENM_RESPONSABLE_SERVICIO = new List<T_GENM_RESPONSABLE_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESPONSABLE_SERVICIO o_T_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
                        o_T_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO = CShrapEncryption.EncryptString(dr["ID_RESPONSABLE_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RESPONSABLE_SERVICIO.NOMBRE_RESPONSABLE = dr["NOMBRE_RESPONSABLE"].ToString().Trim();
                        o_T_GENM_RESPONSABLE_SERVICIO.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_T_GENM_RESPONSABLE_SERVICIO.DESC_ATENCION = dr["DESC_ATENCION"].ToString().Trim();
                        o_T_GENM_RESPONSABLE_SERVICIO.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        o_T_GENM_RESPONSABLE_SERVICIO.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString()));
                        o_T_GENM_RESPONSABLE_SERVICIO.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_RESPONSABLE_SERVICIO.Add(o_T_GENM_RESPONSABLE_SERVICIO);
                    }

                    cn.Close();
                    return l_GENM_RESPONSABLE_SERVICIO;
                }
            }
        }

        //SELECT RESPONSABLE
        public T_GENM_RESPONSABLE_SERVICIO PRD_MSELECT_RESPONSABLET(T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_MSELECT_RESPONSABLE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ResponsableServicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Responsable", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
                        o_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO = CShrapEncryption.EncryptString(dr["ID_RESPONSABLE_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_RESPONSABLE_SERVICIO.XID_PANEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_PANEL_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_RESPONSABLE_SERVICIO.XID_TIPO_REGISTRO_SERVICIO = CShrapEncryption.EncryptString(dr["ID_TIPO_REGISTRO_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_RESPONSABLE_SERVICIO.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_RESPONSABLE_SERVICIO.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString()));
                    }

                    cn.Close();
                    return o_GENM_RESPONSABLE_SERVICIO;
                }
            }
        }

        //ACTUALIZA AL RESPONSABLE
        public Dictionary<string, object> PRD_UPDATE_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_TGENM_RESPONSABLE_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_UPDATE_RESPONSABLESERVICIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ResponsableRegistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoRegistroServicio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_TIPO_REGISTRO_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_PanelServicio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_RESPONSABLE_SERVICIO.XID_PANEL_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_RESPONSABLE_SERVICIO.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_RESPONSABLE_SERVICIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //inhabilitar al responsable del servicio
        public Dictionary<string, object> PRD_DISABLED_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_DISABLED_RESPONSABLE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Responsable_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RESPONSABLE_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_RESPONSABLE_SERVICIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //LISTA LAS PERSONAS NOTIFICADAS
        public List<T_GENM_RESPONSABLE_SERVICIO> PRD_SEL_PAG_NOTIFICADOS(string XID_RECLAMO_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_LISTA_NOTIFICADOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ReclamoServicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_RECLAMO_SERVICIO.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Notificados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESPONSABLE_SERVICIO> l_GENM_RESPONSABLE_SERVICIO = new List<T_GENM_RESPONSABLE_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESPONSABLE_SERVICIO o_T_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
                        o_T_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO = CShrapEncryption.EncryptString(dr["ID_RESPONSABLE_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RESPONSABLE_SERVICIO.DESC_ATENCION = dr["DESC_TIPO_MENSAJE"].ToString().Trim();
                        o_T_GENM_RESPONSABLE_SERVICIO.NOMBRE_RESPONSABLE = dr["NOMBRE_PERSONAL"].ToString().Trim();
                        l_GENM_RESPONSABLE_SERVICIO.Add(o_T_GENM_RESPONSABLE_SERVICIO);
                    }

                    cn.Close();
                    return l_GENM_RESPONSABLE_SERVICIO;
                }
            }
        }
    }
}

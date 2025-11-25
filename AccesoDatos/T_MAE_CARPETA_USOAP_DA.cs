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
    public class T_MAE_CARPETA_USOAP_DA : BaseConexion
    {
        public List<T_MAE_CARPETA_USOAP> prd_lista_carpeta_dgac()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_lista_carpeta_dgac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARPETA_USOAP> l_T_MAE_CARPETA_USOAP = new List<T_MAE_CARPETA_USOAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC = new T_MAE_CARPETA_USOAP();
                        o_TMAE_CARPETA_DGAC.ID_CARPETA_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_CARPETA_USOAP"]);
                        o_TMAE_CARPETA_DGAC.ID_CARPETA_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CARPETA_ORIGEN"]);
                        o_TMAE_CARPETA_DGAC.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TMAE_CARPETA_DGAC.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_TMAE_CARPETA_DGAC.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(dr["ID_CARPETA_USOAP"].ToString(), VariablesWeb.AuthKey);
                        o_TMAE_CARPETA_DGAC.XID_CARPETA_ORIGEN = CShrapEncryption.EncryptString(dr["ID_CARPETA_ORIGEN"].ToString(), VariablesWeb.AuthKey);
                        o_TMAE_CARPETA_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_T_MAE_CARPETA_USOAP.Add(o_TMAE_CARPETA_DGAC);
                    }

                    cn.Close();
                    return l_T_MAE_CARPETA_USOAP;
                }
            }
        }

        public T_MAE_CARPETA_USOAP prd_det_dependencia(T_MAE_CARPETA_USOAP o_MAE_CARPETA_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_det_Dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_CARPETA_DGAC.XID_CARPETA_DGAC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    T_MAE_CARPETA_USOAP obj_TMAE_CARPETA_DGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_CARPETA_DGAC = new T_MAE_CARPETA_USOAP();
                        obj_TMAE_CARPETA_DGAC.ID_CARPETA_DGAC = 0;
                        obj_TMAE_CARPETA_DGAC.ID_CARPETA_ORIGEN = 0;                        
                        obj_TMAE_CARPETA_DGAC.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(dr["ID_CARPETA_USOAP"].ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_CARPETA_DGAC.XID_CARPETA_ORIGEN = CShrapEncryption.EncryptString(dr["ID_CARPETA_ORIGEN"].ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_CARPETA_DGAC.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_TMAE_CARPETA_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_CARPETA_DGAC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_inserta_carpeta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Orden", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.ORDEN.ToString();
                    cmd.Parameters.Add("In_Id_Carpeta_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.ID_CARPETA_ORIGEN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_actualiza_carpeta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carpeta_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_CARPETA_DGAC.XID_CARPETA_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_CARPETA_DGAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_actualizar_movimiento_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_MENU_ORIGEN", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_ID_MENU_DESTINO", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_DESTINO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_MODO", OracleDbType.Varchar2, ParameterDirection.Input).Value = IN_MODO;
                    cmd.Parameters.Add("IN_ID_USUARIO", OracleDbType.Int32, ParameterDirection.Input).Value = IN_ID_USUARIO;
                    cmd.Parameters.Add("IN_FECHA", OracleDbType.Date, ParameterDirection.Input).Value = IN_FECHA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public List<T_GEND_CARPETA_COMPARTE_USO> prd_lista_carpeta_compartida(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_lista_carpeta_compartida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carpeta_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CARPETA_COMPARTE_USO> T_GEND_CARPETA_DGAC = new List<T_GEND_CARPETA_COMPARTE_USO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GEND_CARPETA_COMPARTE_USO o_T_GEND_CARPETA_DGAC = new T_GEND_CARPETA_COMPARTE_USO();
                        o_T_GEND_CARPETA_DGAC.LOGIN = dr["LOGIN"].ToString();
                        o_T_GEND_CARPETA_DGAC.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GEND_CARPETA_DGAC.ID_CARPETA_COMPARTIDA = Convert.ToInt32(dr["ID_CARPETA_COMPARTE_USO"].ToString());
                        o_T_GEND_CARPETA_DGAC.XID_CARPETA_COMPARTIDA = dr["ID_CARPETA_COMPARTE_USO"].ToString();
                        o_T_GEND_CARPETA_DGAC.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_USOAP"].ToString());
                        o_T_GEND_CARPETA_DGAC.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GEND_CARPETA_DGAC.FLG_REGISTRAR = DataUtil.ObjectToStringTryParse(dr["FLG_REGISTRAR"]);
                        o_T_GEND_CARPETA_DGAC.FLG_BORRAR = DataUtil.ObjectToStringTryParse(dr["FLG_BORRAR"]);
                        o_T_GEND_CARPETA_DGAC.FLG_DESCARGAR = DataUtil.ObjectToStringTryParse(dr["FLG_DESCARGAR"]); 
                        T_GEND_CARPETA_DGAC.Add(o_T_GEND_CARPETA_DGAC);
                    }

                    cn.Close();
                    return T_GEND_CARPETA_DGAC;
                }
            }
        }

        public List<BEPersonal> prd_lista_personal(string In_Criterio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_lista_personal", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEPersonal> l_GENM_PERSONAL = new List<BEPersonal>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEPersonal o_TGENM_PERSONAL = new BEPersonal();
                        o_TGENM_PERSONAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_TGENM_PERSONAL.NOMBRES = dr["FULLNAME_PERSONA_NATURAL"].ToString().Trim();
                        o_TGENM_PERSONAL.USUARIO = dr["LOGIN"].ToString().Trim();
                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_inserta_carpeta_compartida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Carpeta_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGEND_CARPETA_COMPARTIDA.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Permiso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.XID_PERMISOS;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_PERFIL;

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

        public Dictionary<string, object> prd_update_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_update_carpeta_compartida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carpeta_Compartida", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_COMPARTIDA);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGEND_CARPETA_COMPARTIDA.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.FEC_ACT;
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

        public Dictionary<string, object> prd_delete_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_delete_carpeta_compartida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Carpeta_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.FEC_ACT;
                    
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

        public List<T_MAE_CARPETA_USOAP> prd_sel_carpeta_x_colaborador(int ID_PERSONA_NATURAL, int ID_DIRECTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_sel_carpeta_x_colaborador", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARPETA_USOAP> l_Genm_Archivo = new List<T_MAE_CARPETA_USOAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARPETA_USOAP o_Genm_Archivo = new T_MAE_CARPETA_USOAP();
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_USOAP"]);
                        o_Genm_Archivo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_DIRECTORIO"]);
                        o_Genm_Archivo.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Genm_Archivo.ORDEN = Convert.ToInt32(dr["ORDEN"]);
                        o_Genm_Archivo.SELECTED = (o_Genm_Archivo.ID_CARPETA_DGAC == ID_DIRECTORIO);

                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public List<T_MAE_CARPETA_USOAP> prd_sel_carpeta_colaboradores(int ID_PERSONA_NATURAL, int ID_DIRECTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_sel_carpeta_colaboradores", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARPETA_USOAP> l_Genm_Archivo = new List<T_MAE_CARPETA_USOAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARPETA_USOAP o_Genm_Archivo = new T_MAE_CARPETA_USOAP();
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_USOAP"]);
                        o_Genm_Archivo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"]);
                        o_Genm_Archivo.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Genm_Archivo.SELECTED = (o_Genm_Archivo.ID_CARPETA_DGAC == ID_DIRECTORIO);

                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public List<T_MAE_CARPETA_USOAP> prd_lista_carpetas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_lista_carpeta_dgac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARPETA_USOAP> l_T_MAE_CARPETA_USOAP = new List<T_MAE_CARPETA_USOAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_MAE_CARPETA_USOAP o_T_GEND_CARPETA_DGAC = new T_MAE_CARPETA_USOAP();
                        o_T_GEND_CARPETA_DGAC.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_USOAP"].ToString());
                        o_T_GEND_CARPETA_DGAC.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"].ToString());
                        o_T_GEND_CARPETA_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_GEND_CARPETA_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_T_MAE_CARPETA_USOAP.Add(o_T_GEND_CARPETA_DGAC);
                    }

                    cn.Close();
                    return l_T_MAE_CARPETA_USOAP;
                }
            }
        }

        public Dictionary<string, object> prd_quitar_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_quitar_carpeta_compartida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Carpeta_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CARPETA_COMPARTIDA.FEC_ACT;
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
        public Dictionary<string, object> prd_delete_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_USOAP.prd_delete_carpeta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Carpeta_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_CARPETA_DGAC.XID_CARPETA_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_CARPETA_DGAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARPETA_DGAC.FEC_ACT;
                    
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

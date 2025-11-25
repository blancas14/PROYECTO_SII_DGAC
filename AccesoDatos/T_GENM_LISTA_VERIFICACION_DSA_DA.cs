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
    public class T_GENM_LISTA_VERIFICACION_DSA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_lista_verificacion(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_lista_verificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_GIRO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.DESCRIPCION_LISTA.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Lista_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_LISTA_ASOCIADA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FEC_REG;
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaVerificacion.NOMBRE_LISTA).ToUpper();
                    cmd.Parameters.Add("In_Id_Datos_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_DATOS_LISTA_DSA;
                    cmd.Parameters.Add("In_Flg_Lugar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_ListaVerificacion.FLG_LUGAR).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_ListaVerificacion.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_ListaVerificacion.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_ListaVerificacion.FECHA_REVISION).Date;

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

        public Dictionary<string, object> prd_update_lista_verificacion(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_lista_verificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_GIRO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.DESCRIPCION_LISTA.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Lista_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_LISTA_ASOCIADA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_ListaVerificacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FEC_ACT;
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaVerificacion.NOMBRE_LISTA).ToUpper();
                    cmd.Parameters.Add("In_Id_Datos_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_DATOS_LISTA_DSA;
                    cmd.Parameters.Add("In_Flg_Lugar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_ListaVerificacion.FLG_LUGAR).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_ListaVerificacion.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_ListaVerificacion.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_ListaVerificacion.FECHA_REVISION).Date;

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

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_pag_lista_verificacion(string DESCRIPCION, int In_Id_CT, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_pag_lista_verificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_DESCRIPCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("IN_CT", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_CT;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LISTA_VERIFICACION_DSA> ListaVerificacion = new List<T_GENM_LISTA_VERIFICACION_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_ListaVerificacion.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ListaVerificacion.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_ListaVerificacion.DESC_CT = DataUtil.ObjectToStringTryParse(dr["DESC_CT"]);
                        o_ListaVerificacion.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_ListaVerificacion.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_ListaVerificacion.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_ListaVerificacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_ListaVerificacion.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_ListaVerificacion.ID_TIPO_CONFIGURACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONFIGURACION"]);
                        o_ListaVerificacion.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        ListaVerificacion.Add(o_ListaVerificacion);
                    }

                    cn.Close();
                    return ListaVerificacion;
                }
            }
        }

        public T_GENM_LISTA_VERIFICACION_DSA prd_detalle_lista_verifica(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_detalle_lista_verifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion_Tecnica);
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Giro_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilita_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Anterior", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();

                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_Verificacion.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verificacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);                        
                        o_Lista_Verificacion.DESCRIPCION_LISTA = dr["DESCRIPCION"].ToString();
                        o_Lista_Verificacion.NOMBRE_LISTA = dr["NOMBRE_LISTA"].ToString();
                        o_Lista_Verificacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Lista_Verificacion.FLG_LUGAR = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_LUGAR"]));
                        o_Lista_Verificacion.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        o_Lista_Verificacion.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                    }

                    List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Giro.Add(o_Giro);
                    }

                    List<int> l_Giro_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        l_Giro_Lista.Add(o_Giro.ID_GIRO);
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_CT = new List<T_GENM_COORDINACION_TECNICA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_CT = new T_GENM_COORDINACION_TECNICA();
                        o_CT.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_CT.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_CT.Add(o_CT);
                    }

                    List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();
                    l_Habilitacion.Add(
                        new T_GENM_HABILITACION() 
                        { 
                            ID_HABILITACION = 0,
                            DESCRIPCION = "SIN HABILITACION"
                        }
                        );

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Habilitacion.Add(o_Habilitacion);
                    }

                    List<int> l_Habilita_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_Habilita_Lista.Add(o_Habilitacion.ID_HABILITACION);
                    }

                    List<T_MAE_TIPO_INSPECCION> l_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_Tipo_Inspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Tipo_Inspeccion.ID_MOTIVO_INSPECCIONES = Convert.ToInt32(dr["ID_MOTIVO_INSPECCION"]);
                        l_Tipo_Inspeccion.Add(o_Tipo_Inspeccion);
                    }

                    List<int> l_Tipo_Inspeccion_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_Tipo_Inspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        l_Tipo_Inspeccion_Lista.Add(o_Tipo_Inspeccion.ID_TIPO_INSPECCION);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> l_Lista_Anterior = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GEND_LISTA_ASOCIADA_DSA o_Lista_Anterior = new T_GEND_LISTA_ASOCIADA_DSA();
                        o_Lista_Anterior.ID_LISTA_ANTERIOR = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Anterior.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Lista_Anterior.Add(o_Lista_Anterior);
                    }

                    List<int> l_Lista_Asociada = new List<int>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GEND_LISTA_ASOCIADA_DSA o_Lista_Asociada = new T_GEND_LISTA_ASOCIADA_DSA();
                        o_Lista_Asociada.ID_LISTA_ANTERIOR = Convert.ToInt32(dr["ID_LISTA_ASOCIADA"]);
                        l_Lista_Asociada.Add(o_Lista_Asociada.ID_LISTA_ANTERIOR);
                    }

                    List<T_GENM_DATOS_LISTA_DSA> l_Datos_Lista = new List<T_GENM_DATOS_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Datos_Lista = new T_GENM_DATOS_LISTA_DSA();
                        o_Datos_Lista.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Datos_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Datos_Lista.Add(o_Datos_Lista);
                    }

                    List<int> l_Datos_Lista_Id = new List<int>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Datos_Lista = new T_GENM_DATOS_LISTA_DSA();
                        o_Datos_Lista.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        l_Datos_Lista_Id.Add(o_Datos_Lista.ID_DATOS_LISTA_DSA);
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_Tipo_Actividad = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_Tipo_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Tipo_Actividad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Actividad.Add(o_Tipo_Actividad);
                    }

                    List<int> l_Tipo_Actividad_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_Tipo_Actividad = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_Tipo_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        l_Tipo_Actividad_Lista.Add(o_Tipo_Actividad.ID_TIPO_ACTIVIDAD_DS);
                    }


                    o_Lista_Verificacion.l_T_GENM_GIRO = l_Giro;
                    o_Lista_Verificacion.ID_GIROS = l_Giro_Lista;
                    o_Lista_Verificacion.l_T_GENM_COORDINACION_TECNICA = l_CT;
                    o_Lista_Verificacion.l_T_GENM_HABILITACION = l_Habilitacion;
                    o_Lista_Verificacion.ID_HABILITACIONES = l_Habilita_Lista;
                    o_Lista_Verificacion.l_T_MAE_TIPO_INSPECCION = l_Tipo_Inspeccion;
                    o_Lista_Verificacion.ID_TIPO_INSPECCIONES = l_Tipo_Inspeccion_Lista;
                    o_Lista_Verificacion.l_T_GEND_LISTA_ASOCIADA_DSA = l_Lista_Anterior;
                    o_Lista_Verificacion.ID_LISTA_ASOCIADA = l_Lista_Asociada;
                    o_Lista_Verificacion.l_T_GENM_DATOS_LISTA_DSA = l_Datos_Lista;
                    o_Lista_Verificacion.ID_DATO_LISTAS_DSA = l_Datos_Lista_Id;
                    o_Lista_Verificacion.l_T_MAE_TIPO_ACTIVIDAD = l_Tipo_Actividad;
                    o_Lista_Verificacion.ID_TIPO_ACTIVIDADES = l_Tipo_Actividad_Lista;

                    cn.Close();

                    return o_Lista_Verificacion;
                }
            }
        }

        public T_GENM_LISTA_VERIFICACION_DSA prd_get_lista_verifica(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_lista_verifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_Verificacion.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        //o_Lista_Verificacion.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Lista_Verificacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        //o_Lista_Verificacion.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Lista_Verificacion.DESCRIPCION_LISTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Lista_Verificacion.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_Lista_Verificacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Lista_Verificacion.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        o_Lista_Verificacion.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                        o_Lista_Verificacion.ID_TIPO_CONFIGURACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONFIGURACION"]);
                    }

                    cn.Close();

                    return o_Lista_Verificacion;
                }
            }
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_get_lista_verifica_ide(int In_Id_Tipo_Actividad, int In_Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_lista_verifica_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Tipo_Actividad);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_CT);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LISTA_VERIFICACION_DSA> ListaVerificacion = new List<T_GENM_LISTA_VERIFICACION_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_ListaVerificacion.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ListaVerificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        ListaVerificacion.Add(o_ListaVerificacion);
                    }

                    cn.Close();
                    return ListaVerificacion;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_rev_lista_veri(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_rev_lista_veri", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_ListaVerificacion.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_GIRO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.DESCRIPCION_LISTA.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Lista_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_LISTA_ASOCIADA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaVerificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FEC_REG;
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaVerificacion.NOMBRE_LISTA).ToUpper();
                    cmd.Parameters.Add("In_Id_Datos_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_DATOS_LISTA_DSA;
                    cmd.Parameters.Add("In_Flg_Lugar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_ListaVerificacion.FLG_LUGAR).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaVerificacion.XID_TIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_ListaVerificacion.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaVerificacion.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_ListaVerificacion.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_ListaVerificacion.FECHA_REVISION).Date;
                    cmd.Parameters.Add("In_Flg_Revision", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_ListaVerificacion.FLG_REVISION);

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

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_search_revision_lv_dsa(string xID_LISTA_VERIFICACION_DSA, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.PRD_SEARCH_REVISION_LV_DSA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(xID_LISTA_VERIFICACION_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion_DSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LISTA_VERIFICACION_DSA> lGenmListaVerificacionDSA = new List<T_GENM_LISTA_VERIFICACION_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA oGenmListaVerificacionDSA = new T_GENM_LISTA_VERIFICACION_DSA();
                        oGenmListaVerificacionDSA.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LISTA_VERIFICACION_DSA"]), VariablesWeb.AuthKey);
                        oGenmListaVerificacionDSA.DESC_LISTA = DataUtil.ObjectToString(dr["DESC_LISTA"]);
                        oGenmListaVerificacionDSA.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmListaVerificacionDSA.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmListaVerificacionDSA.NOMBRE_LISTA = DataUtil.ObjectToString(dr["NOMBRE_LISTA"]);
                        oGenmListaVerificacionDSA.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        oGenmListaVerificacionDSA.FECHA_REVISION = DataUtil.ObjectToDateTime(dr["FECHA_REVISION"]);
                        oGenmListaVerificacionDSA.COD_LISTA_PS = DataUtil.ObjectToInt32(dr["DESC_LISTA"]);
                        oGenmListaVerificacionDSA.DESC_CT = DataUtil.ObjectToString(dr["DESC_CT"]);
                        oGenmListaVerificacionDSA.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        oGenmListaVerificacionDSA.DESC_GIRO = DataUtil.ObjectToString(dr["DESC_GIRO"]);
                        oGenmListaVerificacionDSA.DESC_HABILITACION = DataUtil.ObjectToString(dr["DESC_HABILITACION"]);
                        oGenmListaVerificacionDSA.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[4].Value));
                        lGenmListaVerificacionDSA.Add(oGenmListaVerificacionDSA);
                    }

                    cn.Close();

                    return lGenmListaVerificacionDSA;
                }
            }
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_master_revision_lv_dsa(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.PRD_MASTER_REVISION_LV_DSA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion_DSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LISTA_VERIFICACION_DSA> lGenmListaVerificacionDSA = new List<T_GENM_LISTA_VERIFICACION_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA oGenmListaVerificacionDSA = new T_GENM_LISTA_VERIFICACION_DSA();
                        oGenmListaVerificacionDSA.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LISTA_VERIFICACION_DSA"]), VariablesWeb.AuthKey);
                        oGenmListaVerificacionDSA.DESC_LISTA = DataUtil.ObjectToString(dr["DESC_LISTA"]);
                        oGenmListaVerificacionDSA.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmListaVerificacionDSA.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        oGenmListaVerificacionDSA.NOMBRE_LISTA = DataUtil.ObjectToString(dr["NOMBRE_LISTA"]);
                        oGenmListaVerificacionDSA.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        oGenmListaVerificacionDSA.FECHA_REVISION = DataUtil.ObjectToDateTime(dr["FECHA_REVISION"]);
                        oGenmListaVerificacionDSA.COD_LISTA_PS = DataUtil.ObjectToInt32(dr["DESC_LISTA"]);
                        oGenmListaVerificacionDSA.DESC_CT = DataUtil.ObjectToString(dr["DESC_CT"]);
                        oGenmListaVerificacionDSA.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        oGenmListaVerificacionDSA.DESC_GIRO = DataUtil.ObjectToString(dr["DESC_GIRO"]);
                        oGenmListaVerificacionDSA.DESC_HABILITACION = DataUtil.ObjectToString(dr["DESC_HABILITACION"]);
                        lGenmListaVerificacionDSA.Add(oGenmListaVerificacionDSA);
                    }

                    cn.Close();

                    return lGenmListaVerificacionDSA;
                }
            }
        }
    }
}

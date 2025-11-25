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
    public class T_GENM_LISTA_PRUEBA_SEGURIDAD_DA : BaseConexion
    {
        public List<T_GENM_LISTA_PRUEBA_SEGURIDAD> prd_pag_lista_ps(string DESCRIPCION, int In_Id_CT, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_pag_lista_ps", cn))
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

                    List<T_GENM_LISTA_PRUEBA_SEGURIDAD> ListaPruebaSeguridad = new List<T_GENM_LISTA_PRUEBA_SEGURIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPruebaSeguridad = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                        o_ListaPruebaSeguridad.ID_LISTA_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_ListaPruebaSeguridad.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ListaPruebaSeguridad.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_ListaPruebaSeguridad.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_ListaPruebaSeguridad.REVISION = DataUtil.ObjectToIntTryParse(dr["REVISION"]);
                        o_ListaPruebaSeguridad.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                        o_ListaPruebaSeguridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_ListaPruebaSeguridad.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_ListaPruebaSeguridad.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        ListaPruebaSeguridad.Add(o_ListaPruebaSeguridad);
                    }

                    cn.Close();
                    return ListaPruebaSeguridad;
                }
            }
        }

        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_detalle_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_detalle_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaPS.XID_LISTA_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista_PS = new T_GENM_LISTA_PRUEBA_SEGURIDAD();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Lista_PS.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_PS.ID_LISTA_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_Lista_PS.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Lista_PS.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_PS.NOMBRE_LISTA = dr["NOMBRE_LISTA"].ToString();
                        o_Lista_PS.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        o_Lista_PS.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                        o_Lista_PS.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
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

                    List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();
                    l_Habilitacion.Add(
                        new T_GENM_HABILITACION()
                        {
                            ID_HABILITACION = 0,
                            DESCRIPCION = "SIN HABILITACION"
                        }
                        );

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Habilitacion.Add(o_Habilitacion);
                    }

                    List<int> l_Habilita_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        l_Habilita_Lista.Add(o_Habilitacion.ID_HABILITACION);
                    }

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_Tipo_Prueba = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_Tipo_Prueba.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Prueba.Add(o_Tipo_Prueba);
                    }

                    List<int> l_Tipo_Prueba_Seguridad = new List<int>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        l_Tipo_Prueba_Seguridad.Add(o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD);
                    }

                    o_Lista_PS.l_T_GENM_GIRO = l_Giro;
                    o_Lista_PS.ID_GIROS = l_Giro_Lista;
                    o_Lista_PS.l_T_GENM_HABILITACION = l_Habilitacion;
                    o_Lista_PS.ID_HABILITACIONES = l_Habilita_Lista;
                    o_Lista_PS.l_T_MAE_TIPO_PRUEBA_SEGURIDAD = l_Tipo_Prueba;
                    o_Lista_PS.ID_TIPO_PRUEBA_SEGURIDADES = l_Tipo_Prueba_Seguridad;
                    

                    cn.Close();


                    return o_Lista_PS;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.DESCRIPCION.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaPS.NOMBRE_LISTA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaPS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Prueba", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_TIPO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.REVISION;
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_ListaPS.FECHA_REVISION);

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

        public Dictionary<string, object> prd_update_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaPS.XID_LISTA_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.DESCRIPCION.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaPS.NOMBRE_LISTA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_ListaPS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaPS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Prueba", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_TIPO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.REVISION;
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_ListaPS.FECHA_REVISION);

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
        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_get_filtro_x_giro(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_filtro_x_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista_PS = new T_GENM_LISTA_PRUEBA_SEGURIDAD();

                    List<T_GENM_HABILITACION> Habilitaciones = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Habilitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Habilitaciones.Add(o_Habilitacion);
                    }
                    o_Lista_PS.l_T_GENM_HABILITACION = Habilitaciones;

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> Tipo_Prueba  = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_Tipo_Prueba.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipo_Prueba.Add(o_Tipo_Prueba);
                    }
                    o_Lista_PS.l_T_MAE_TIPO_PRUEBA_SEGURIDAD = Tipo_Prueba;

                    cn.Close();

                    return o_Lista_PS;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_revision_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_revision_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaPS.XID_LISTA_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.DESCRIPCION.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre_Lista", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_ListaPS.NOMBRE_LISTA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_ListaPS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Prueba", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_ListaPS.XID_TIPO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = o_ListaPS.REVISION;
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_ListaPS.FECHA_REVISION);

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
        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_get_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_ListaPS.XID_LISTA_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista_PS = new T_GENM_LISTA_PRUEBA_SEGURIDAD();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Lista_PS.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_PS.ID_LISTA_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_Lista_PS.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Lista_PS.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_PS.NOMBRE_LISTA = dr["NOMBRE_LISTA"].ToString();
                        o_Lista_PS.REVISION = DataUtil.ObjectToInt32(dr["REVISION"]);
                        o_Lista_PS.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                        o_Lista_PS.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }
                    
                    cn.Close();


                    return o_Lista_PS;
                }
            }
        }

    }
}

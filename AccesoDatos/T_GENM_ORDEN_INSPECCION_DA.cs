using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_ORDEN_INSPECCION_DA : BaseConexion
    {

        /*Permite paginar los registros de las ordenes de inspecciones*/
        public List<T_GENM_ORDEN_INSPECCION> prd_sel_pag_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_OrdenInspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_sel_pag_oinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Reg_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_OrdenInspeccion.XFECHAREGINICIO);
                    cmd.Parameters.Add("In_Fecha_Reg_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_OrdenInspeccion.XFECHAREGFIN);
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XTIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Inspector", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XINSPECTOR;
                    cmd.Parameters.Add("In_Compania", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XCOMPANIA;
                    cmd.Parameters.Add("In_Estado", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XESTADO;
                    cmd.Parameters.Add("In_Coordinador_Tecnico", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XCOORDINADOR_TECNICO;
                    cmd.Parameters.Add("In_Tipo_Inspeccion", OracleDbType.Varchar2, 2000).Value = o_OrdenInspeccion.XTIPOINSPECCION;

                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orden_Inspeccion", OracleDbType.RefCursor, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ORDEN_INSPECCION> l_ORDEN_INSPECCION = new List<T_GENM_ORDEN_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ORDEN_INSPECCION o_ORDEN_INSPECCION = new T_GENM_ORDEN_INSPECCION();
                        o_ORDEN_INSPECCION.XCORRELATIVO = DataUtil.ObjectToString(dr["CORRELATIVO"]);
                        o_ORDEN_INSPECCION.XID_ORDEN_INSPECCION = DataUtil.ObjectToString(dr["ID_ORDEN_INSPECCION"]);
                        o_ORDEN_INSPECCION.XFECHAREGISTRO = DataUtil.DateToStrDMY(dr["FECHAREGISTRO"]);
                        o_ORDEN_INSPECCION.XTIPO_ACTIVIDAD = DataUtil.ObjectToString(dr["TIPO_ACTIVIDAD"]);
                        o_ORDEN_INSPECCION.XINSPECTOR = DataUtil.ObjectToString(dr["INSPECTOR"]);
                        o_ORDEN_INSPECCION.XCOORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_ORDEN_INSPECCION.XCOORDINADOR_TECNICO = DataUtil.ObjectToString(dr["COORDINADOR_TECNICO"]);
                        o_ORDEN_INSPECCION.XDIRECTOR = DataUtil.ObjectToString(dr["DIRECTOR"]);
                        o_ORDEN_INSPECCION.XDIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_ORDEN_INSPECCION.XEVALUADO = DataUtil.ObjectToString(dr["EVALUADO"]);
                        o_ORDEN_INSPECCION.XCOMPANIA = DataUtil.ObjectToString(dr["COMPANIA"]);
                        o_ORDEN_INSPECCION.XMOTIVO = DataUtil.ObjectToString(dr["MOTIVO"]);
                        o_ORDEN_INSPECCION.XFECHAINICIO = DataUtil.DateToStrDMY(dr["FECHAINICIO"]);
                        o_ORDEN_INSPECCION.XFECHAFIN = DataUtil.DateToStrDMY(dr["FECHAFIN"]);
                        o_ORDEN_INSPECCION.XLUGAR = DataUtil.ObjectToString(dr["LUGAR"]);
                        o_ORDEN_INSPECCION.XCOMPROBANTE = DataUtil.ObjectToString(dr["COMPROBANTE"]);
                        o_ORDEN_INSPECCION.XMONEDA = DataUtil.ObjectToString(dr["MONEDA"]);
                        o_ORDEN_INSPECCION.XVIATICO = DataUtil.ObjectToDouble(dr["VIATICO"]);  
                        o_ORDEN_INSPECCION.XPSJTERRESTRE = DataUtil.ObjectToDouble(dr["PSJTERRESTRE"]); 
                        o_ORDEN_INSPECCION.XPSJAEREO = DataUtil.ObjectToDouble(dr["PSJAEREO"]);
                        o_ORDEN_INSPECCION.XMOVILIDAD = DataUtil.ObjectToDouble(dr["MOVILIDAD"]); 
                        o_ORDEN_INSPECCION.XESTADO = DataUtil.ObjectToString(dr["ESTADO"]);
                        o_ORDEN_INSPECCION.XCNTDIAS = DataUtil.ObjectToString(dr["CNTDIAS"]);
                        o_ORDEN_INSPECCION.XTIPOINSPECCION = DataUtil.ObjectToString(dr["TIPOINSPECCION"]);
                        o_ORDEN_INSPECCION.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[10].Value));
                        l_ORDEN_INSPECCION.Add(o_ORDEN_INSPECCION);
                    }

                    cn.Close();
                    return l_ORDEN_INSPECCION;
                }
            }
        }

        public T_GENM_ORDEN_INSPECCION prd_sel_orden_inspeccion_xid(int id_Orden_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_sel_oinspeccion_xid", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Registro", OracleDbType.Int32, ParameterDirection.Input).Value = id_Orden_Inspeccion;
                    cmd.Parameters.Add("Out_Cur_Orden_Inspeccion", OracleDbType.RefCursor, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ORDEN_INSPECCION o_ORDEN_INSPECCION = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_ORDEN_INSPECCION = new T_GENM_ORDEN_INSPECCION();
                        o_ORDEN_INSPECCION.XCORRELATIVO = dr["CORRELATIVO"].ToString().Trim();
                        o_ORDEN_INSPECCION.XID_ORDEN_INSPECCION = dr["ID_ORDEN_INSPECCION"].ToString().Trim();
                        o_ORDEN_INSPECCION.XFECHAREGISTRO = DataUtil.DateToStrDMY(dr["FECHAREGISTRO"].ToString());
                        o_ORDEN_INSPECCION.XID_TIPO_ACTIVIDAD = dr["ID_TIPO_ACTIVIDAD"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XID_INSPECTOR = dr["ID_INSPECTOR"].ToString().Trim();
                        o_ORDEN_INSPECCION.XINSPECTOR = DataUtil.ObjectToString(dr["INSPECTOR"]);

                        o_ORDEN_INSPECCION.XID_COORDINACION_TECNICA = dr["ID_COORDINACION_TECNICA"].ToString().Trim();
                        o_ORDEN_INSPECCION.XCOORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_ORDEN_INSPECCION.XID_COORDINADOR_TECNICO = dr["ID_COORDINADOR_TECNICO"].ToString().Trim();
                        o_ORDEN_INSPECCION.XCOORDINADOR_TECNICO = DataUtil.ObjectToString(dr["COORDINADOR_TECNICO"]);
                        o_ORDEN_INSPECCION.XID_DIRECTOR = dr["ID_DIRECTOR"].ToString().Trim();
                        o_ORDEN_INSPECCION.XDIRECTOR = DataUtil.ObjectToString(dr["DIRECTOR"]);
                        o_ORDEN_INSPECCION.XID_DIRECCION = dr["ID_DIRECCION"].ToString().Trim();
                        o_ORDEN_INSPECCION.XDIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);

                        o_ORDEN_INSPECCION.XEVALUADO = DataUtil.ObjectToString(dr["EVALUADO"]);
                        o_ORDEN_INSPECCION.XID_COMPANIA = dr["ID_COMPANIA"].ToString().Trim();
                        o_ORDEN_INSPECCION.XCOMPANIA = DataUtil.ObjectToString(dr["COMPANIA"]);
                        o_ORDEN_INSPECCION.XMOTIVO = DataUtil.ObjectToString(dr["MOTIVO"]);
                        o_ORDEN_INSPECCION.XFECHAINICIO = DataUtil.DateToStrDMY(dr["FECHAINICIO"]);
                        o_ORDEN_INSPECCION.XFECHAFIN = DataUtil.DateToStrDMY(dr["FECHAFIN"]);
                        o_ORDEN_INSPECCION.XLUGAR = DataUtil.ObjectToString(dr["LUGAR"]);
                        o_ORDEN_INSPECCION.XCOMPROBANTE = DataUtil.ObjectToString(dr["COMPROBANTE"]);
                        o_ORDEN_INSPECCION.XID_MONEDA = dr["ID_MONEDA"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XID_VIATICO = dr["ID_VIATICO"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XID_PSJTERRESTRE = dr["ID_PSJTERRESTRE"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XID_PSJAEREO = dr["ID_PSJAEREO"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XID_MOVILIDAD = dr["ID_MOVILIDAD"].ToString().Trim(); 
                        o_ORDEN_INSPECCION.XMONEDA = dr["MONEDA"].ToString().Trim();
                        o_ORDEN_INSPECCION.XVIATICO = DataUtil.ObjectToDouble(dr["VIATICO"]);
                        o_ORDEN_INSPECCION.XPSJTERRESTRE = DataUtil.ObjectToDouble(dr["PSJTERRESTRE"]);
                        o_ORDEN_INSPECCION.XPSJAEREO = DataUtil.ObjectToDouble(dr["PSJAEREO"]);
                        o_ORDEN_INSPECCION.XMOVILIDAD = DataUtil.ObjectToDouble(dr["MOVILIDAD"]);
                        o_ORDEN_INSPECCION.XID_ESTADO = dr["ID_ESTADO"].ToString().Trim();
                        o_ORDEN_INSPECCION.XCNTDIAS = DataUtil.ObjectToString(dr["CNTDIAS"]);
                        o_ORDEN_INSPECCION.XID_TIPOINSPECCION = dr["ID_TIPOINSPECCION"].ToString().Trim();

                    }

                    cn.Close();
                    return o_ORDEN_INSPECCION;
                }
            }
        }

        public Dictionary<string, object> prd_sel_coordinacion_tecnica_inspector(int id_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_sel_ct_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                     
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = id_Inspeccion; 
                    cmd.Parameters.Add("Out_Id_Inspector", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspector", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Coordinacion_Tecnica", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Coordinacion_Tecnica", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Coordinador_Tecnico", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Coordinador_Tecnico", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Director", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Director", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Direccion", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Direccion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd); 
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("Id_Inspector", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("Inspector", DataUtil.ObjectToString(cmd.Parameters[2].Value));
                    result.Add("Id_Coordinacion_Tecnica", DataUtil.ObjectToString(cmd.Parameters[3].Value));
                    result.Add("Coordinacion_Tecnica", DataUtil.ObjectToString(cmd.Parameters[4].Value));
                    result.Add("Id_Coordinador_Tecnico", DataUtil.ObjectToString(cmd.Parameters[5].Value));
                    result.Add("Coordinador_Tecnico", DataUtil.ObjectToString(cmd.Parameters[6].Value));
                    result.Add("Id_Director", DataUtil.ObjectToString(cmd.Parameters[7].Value));
                    result.Add("Director", DataUtil.ObjectToString(cmd.Parameters[8].Value));
                    result.Add("Id_Direccion", DataUtil.ObjectToString(cmd.Parameters[9].Value));
                    result.Add("Direccion", DataUtil.ObjectToString(cmd.Parameters[10].Value));
                    return result;
                }
            }
        }

        public string prd_sel_coordinacion_tecnica_coordinador(int id_Coordinador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_sel_ct_coordinador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinador_Tecnico", OracleDbType.Int32, ParameterDirection.Input).Value = id_Coordinador;
                    cmd.Parameters.Add("Out_Coordinacion_Tecnica", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();
                      
                    return cmd.Parameters[1].Value.ToString().Trim();
                }
            }
        }

        public Dictionary<string, object> prd_elimina_orden_inspeccion(int id_Orden_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_elimina_oinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Orden_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = id_Orden_Inspeccion;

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


        /*Permite insertar la orden de inspeccion*/
        public Dictionary<string, object> prd_inserta_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_TGENM_ORDEN_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_inserta_oinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_TIPO_ACTIVIDAD);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_INSPECTOR);
                    cmd.Parameters.Add("In_Nom_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XINSPECTOR);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Coordinador_Tecnico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COORDINADOR_TECNICO);
                    cmd.Parameters.Add("In_Nom_Coordinador_Tecnico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOORDINADOR_TECNICO);
                    cmd.Parameters.Add("In_Id_Director", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_DIRECTOR);
                    cmd.Parameters.Add("In_Nom_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XDIRECTOR);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_DIRECCION);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XDIRECCION);
                    cmd.Parameters.Add("In_Evaluado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XEVALUADO);
                    cmd.Parameters.Add("In_Id_Compania", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COMPANIA);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XMOTIVO);
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_ORDEN_INSPECCION.XFECHAINICIO).Date;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_ORDEN_INSPECCION.XFECHAFIN).Date;
                    cmd.Parameters.Add("In_Lugar", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XLUGAR);
                    cmd.Parameters.Add("In_Comprobante_Pago", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOMPROBANTE);
                    cmd.Parameters.Add("In_Id_Moneda", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_MONEDA);
                    cmd.Parameters.Add("In_Id_Viatico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_VIATICO);
                    cmd.Parameters.Add("In_Id_Psj_Terrestre", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_PSJTERRESTRE);
                    cmd.Parameters.Add("In_Id_Psj_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_PSJAEREO);
                    cmd.Parameters.Add("In_Id_Movilidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_MOVILIDAD);
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_ESTADO);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_TIPOINSPECCION);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[26].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_inspeccion_xml(XElement o_OrdenInspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_inserta_oinspeccion_xml", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output; 
                     
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Orden_Inspeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = o_OrdenInspeccion.ToString(); 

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

        /*Permite actualizar la orden de inspeccion*/
        public Dictionary<string, object> prd_actualiza_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_TGENM_ORDEN_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_actualiza_oinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Orden_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_ORDEN_INSPECCION);
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_TIPO_ACTIVIDAD);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_INSPECTOR);
                    cmd.Parameters.Add("In_Nom_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XINSPECTOR);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Coordinador_Tecnico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COORDINADOR_TECNICO);
                    cmd.Parameters.Add("In_Nom_Coordinador_Tecnico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOORDINADOR_TECNICO);
                    cmd.Parameters.Add("In_Id_Director", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_DIRECTOR);
                    cmd.Parameters.Add("In_Nom_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XDIRECTOR);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_DIRECCION);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XDIRECCION);
                    cmd.Parameters.Add("In_Evaluado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XEVALUADO);
                    cmd.Parameters.Add("In_Id_Compania", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_COMPANIA);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XMOTIVO);
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_ORDEN_INSPECCION.XFECHAINICIO).Date;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_ORDEN_INSPECCION.XFECHAFIN).Date;
                    cmd.Parameters.Add("In_Lugar", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XLUGAR);
                    cmd.Parameters.Add("In_Comprobante_Pago", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_ORDEN_INSPECCION.XCOMPROBANTE);
                    cmd.Parameters.Add("In_Id_Moneda", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_MONEDA);
                    cmd.Parameters.Add("In_Id_Viatico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_VIATICO);
                    cmd.Parameters.Add("In_Id_Psj_Terrestre", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_PSJTERRESTRE);
                    cmd.Parameters.Add("In_Id_Psj_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_PSJAEREO);
                    cmd.Parameters.Add("In_Id_Movilidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_MOVILIDAD);
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_ESTADO);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_ORDEN_INSPECCION.XID_TIPOINSPECCION);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[26].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[27].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public BEOrdenInspeccion prd_sel_parametros_orden_inspeccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ORDEN_INSPECCION_DS.prd_sel_parametros_oinspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Compania", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Moneda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Viaticos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PsjTerrestre", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PsjAereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Movilidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinador_Tecnico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Direccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEOrdenInspeccion T_Genm_Orden_Inspeccion = new BEOrdenInspeccion();

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Actividad = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Actividad.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Inspector = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Compania = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Compania.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_COMPANIA"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }



                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Moneda = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Moneda.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_MONEDA"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Viatico = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Viatico.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_GASTO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["MONTO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_PsjTerrestre = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_PsjTerrestre.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_GASTO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["MONTO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_PsjAereo = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_PsjAereo.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_GASTO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["MONTO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Movilidad = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Genm_Movilidad.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_GASTO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["MONTO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Estado = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Estado.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }


                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Coordinador_Tecnico = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_T_Genm_Coordinador_Tecnico.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_COORDINADOR_TECNICO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Tipo_Inspeccion = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_T_Genm_Tipo_Inspeccion.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_FILTRO_BUSQUEDA> l_T_Genm_Direccion = new List<T_GENM_FILTRO_BUSQUEDA>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_T_Genm_Direccion.Add(
                            new T_GENM_FILTRO_BUSQUEDA()
                            {
                                ID = DataUtil.ObjectToIntTryParse(dr["ID_DIRECCION"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Orden_Inspeccion.T_Genm_Actividad = l_T_Genm_Actividad;
                    T_Genm_Orden_Inspeccion.T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Orden_Inspeccion.T_Genm_Compania = l_T_Genm_Compania;
                    T_Genm_Orden_Inspeccion.T_Genm_Moneda = l_T_Genm_Moneda;
                    T_Genm_Orden_Inspeccion.T_Genm_Viatico = l_T_Genm_Viatico;
                    T_Genm_Orden_Inspeccion.T_Genm_PsjTerrestre = l_T_Genm_PsjTerrestre;
                    T_Genm_Orden_Inspeccion.T_Genm_PsjAereo = l_T_Genm_PsjAereo;
                    T_Genm_Orden_Inspeccion.T_Genm_Movilidad = l_T_Genm_Movilidad;
                    T_Genm_Orden_Inspeccion.T_Genm_Estado = l_T_Genm_Estado;
                    T_Genm_Orden_Inspeccion.T_Genm_Coordinador_Tecnico = l_T_Genm_Coordinador_Tecnico;
                    T_Genm_Orden_Inspeccion.T_Genm_Tipo_Inspeccion = l_T_Genm_Tipo_Inspeccion;
                    T_Genm_Orden_Inspeccion.T_Genm_Direccion = l_T_Genm_Direccion;

                    cn.Close();
                    return T_Genm_Orden_Inspeccion;
                }
            }
        }


    }
}

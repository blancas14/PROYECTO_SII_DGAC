using AccesoDatos.Base;
using Entidades.Helpers;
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
    public class T_GENM_NOTIFICACION_DGAC_DA : BaseConexion
    {
        public List<T_GENM_NOTIFICACION_DGAC> prd_get_notificacion_dgac(int In_Tipo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_DGAC.prd_get_notificacion_dgac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Notficacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Tipo;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTIFICACION_DGAC> l_Notificacion = new List<T_GENM_NOTIFICACION_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTIFICACION_DGAC o_Notificaciones = new T_GENM_NOTIFICACION_DGAC();
                        o_Notificaciones.ID_NOTIFICACION_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_NOTIFICACION_DGAC"]);
                        o_Notificaciones.ID_TIPO_NOTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NOTIFICACION"]);
                        o_Notificaciones.ID_TIPO_ESTADO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO"]);
                        o_Notificaciones.MENSAJE = DataUtil.ObjectToString(dr["MENSAJE"]);
                        o_Notificaciones.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        l_Notificacion.Add(o_Notificaciones);
                    }

                    cn.Close();

                    return l_Notificacion;
                }
            }
        }

        public T_GENM_NOTIFICACION_DGAC prd_lista_notificacion_dgac(int In_Tipo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_DGAC.prd_get_notificacion_dgac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Notficacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Tipo;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTIFICACION_DGAC> l_Notificacion = new List<T_GENM_NOTIFICACION_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTIFICACION_DGAC o_Notificaciones = new T_GENM_NOTIFICACION_DGAC();
                        o_Notificaciones.ID_NOTIFICACION_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_NOTIFICACION_DGAC"]);
                        o_Notificaciones.ID_TIPO_NOTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NOTIFICACION"]);
                        o_Notificaciones.ID_TIPO_ESTADO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO"]);
                        o_Notificaciones.MENSAJE = DataUtil.ObjectToString(dr["MENSAJE"]);
                        o_Notificaciones.RUTA = DataUtil.ObjectToString(dr["RUTA"]);
                        o_Notificaciones.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_Notificaciones.FECHA_ENVIO = DataUtil.ObjectToDateTime(dr["FECHA_ENVIO"]);
                        l_Notificacion.Add(o_Notificaciones);
                    }

                    DateTime fechaHoy = DateTime.Now.Date;
                    var nuevas = l_Notificacion
                        .Where(n => n.FECHA_ENVIO.Date == fechaHoy && n.ID_TIPO_ESTADO == 1)
                        .ToList();

                    var pendientes = l_Notificacion
                        .Where(n => n.FECHA_ENVIO.Date < fechaHoy && n.ID_TIPO_ESTADO == 1)
                        .ToList();

                    var procesadas = l_Notificacion
                        .Where(n => n.ID_TIPO_ESTADO == 2)
                        .ToList();

                    cn.Close();

                    return new T_GENM_NOTIFICACION_DGAC
                    {
                        l_Notificaciones_Nuevas = nuevas,
                        l_Notificaciones_Pendientes = pendientes,
                        l_Notificaciones_Procesadas = procesadas
                    };
                }
            }
        }
    }
}

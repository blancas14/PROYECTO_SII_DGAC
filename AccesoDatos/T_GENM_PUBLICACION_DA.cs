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
    public class T_GENM_PUBLICACION_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_publicacion(T_GENM_PUBLICACION o_Publicacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSTRUCTOR_AVSEC.prd_inserta_publicacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Publicacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aula", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Publicacion.ID_AULA);
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Publicacion.TITULO);
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Publicacion.MENSAJE);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Publicacion.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Publicacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Publicacion.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Publicacion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_PUBLICACION prd_get_publicacion(T_GENM_PUBLICACION o_Publicacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSTRUCTOR_AVSEC.prd_get_publicacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aula", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Publicacion.XID_AULA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Publicacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PUBLICACION> l_Publicacion = new List<T_GENM_PUBLICACION>();
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PUBLICACION o_Publica = new T_GENM_PUBLICACION();
                        o_Publica.ID_PUBLICACION = DataUtil.ObjectToIntTryParse(dr["ID_PUBLICACION"]);
                        o_Publica.ID_AULA = DataUtil.ObjectToIntTryParse(dr["ID_AULA"]);
                        o_Publica.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_Publica.TITULO = DataUtil.ObjectToStringTryParse(dr["TITULO"]);
                        o_Publica.MENSAJE = DataUtil.ObjectToStringTryParse(dr["MENSAJE"]);
                        o_Publica.ID_MENSAJE_PUBLICACION = DataUtil.ObjectToIntTryParse(dr["ID_MENSAJE_PUBLICACION"]);
                        o_Publica.ARCHIVO_FOTO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO_FOTO"]);
                        o_Publica.DESC_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Publica.ARCHIVO_PUBLICACION = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        o_Publica.ORDEN_COMENTARIO = DataUtil.ObjectToIntTryParse(dr["ORDEN_COMENTARIO"]);
                        o_Publica.NOMBRE_PUBLICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_PUBLICADOR"]);
                        o_Publica.HORA_PUBLICADA = DataUtil.ObjectToStringTryParse(dr["HORA_PUBLICADA"]);
                        l_Publicacion.Add(o_Publica);
                    }
                    o_Publicacion.l_T_GENM_PUBLICACION = l_Publicacion;

                    List<T_GENM_MENSAJE_PUBLICACION> l_Mensaje_Publica = new List<T_GENM_MENSAJE_PUBLICACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_MENSAJE_PUBLICACION o_Mensaje_Publica = new T_GENM_MENSAJE_PUBLICACION();
                        o_Mensaje_Publica.ID_MENSAJE_PUBLICACION = DataUtil.ObjectToIntTryParse(dr["ID_MENSAJE_PUBLICACION"]);
                        o_Mensaje_Publica.ID_PUBLICACION = DataUtil.ObjectToIntTryParse(dr["ID_PUBLICACION"]);
                        o_Mensaje_Publica.ID_MENSAJE_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_MENSAJE_ORIGEN"]);
                        o_Mensaje_Publica.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Mensaje_Publica.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_Mensaje_Publica.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Mensaje_Publica.ARCHIVO_FOTO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO_FOTO"]);
                        l_Mensaje_Publica.Add(o_Mensaje_Publica);
                    }
                    o_Publicacion.l_T_GENM_MENSAJE_PUBLICACION = l_Mensaje_Publica;

                    cn.Close();

                    return o_Publicacion;
                }
            }
        }


    }
}

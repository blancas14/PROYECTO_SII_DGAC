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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_META_OACI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_meta(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_inserta_meta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Informe", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_INFORME_OACI;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    //Datos Meta
                    cmd.Parameters.Add("In_Meta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.META;
                    cmd.Parameters.Add("In_Fecha_Meta_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Meta_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR;
                    cmd.Parameters.Add("In_Flg_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Informe", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }
        public List<T_GENM_META_OACI> prd_sel_meta_oaci(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_sel_meta_oaci", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_META_OACI> l_META_OACI = new List<T_GENM_META_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_META_OACI o_T_META_OACI = new T_GENM_META_OACI();
                        o_T_META_OACI.XID_META_OACI = CShrapEncryption.EncryptString(dr["ID_META_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_META_OACI.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_T_META_OACI.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_T_META_OACI.FLG_COORDINADOR = DataUtil.ObjectToStringTryParse(dr["FLG_COORDINADOR"]);
                        o_T_META_OACI.FLG_DIRECTOR = DataUtil.ObjectToStringTryParse(dr["FLG_DIRECTOR"]);
                        o_T_META_OACI.XFECHA_META_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_META_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_T_META_OACI.XFECHA_META_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_META_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_T_META_OACI.ID_SEGUIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        l_META_OACI.Add(o_T_META_OACI);
                    }

                    cn.Close();
                    return l_META_OACI;
                }
            }
        }
        public T_GENM_META_OACI prd_get_meta_oaci(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_get_meta_oaci", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_META_OACI o_T_META_OACI = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_META_OACI = new T_GENM_META_OACI();
                        o_T_META_OACI.XID_META_OACI = CShrapEncryption.EncryptString(dr["ID_META_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_META_OACI.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_T_META_OACI.FECHA_META_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_META_INICIO"]);
                        o_T_META_OACI.FECHA_META_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_META_FINAL"]);
                        o_T_META_OACI.FLG_COORDINADOR = DataUtil.ObjectToStringTryParse(dr["FLG_COORDINADOR"]);
                        o_T_META_OACI.XFECHA_META_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_META_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_T_META_OACI.XFECHA_META_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_META_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_T_META_OACI.ANIO_MES_META = DataUtil.ObjectToIntTryParse(dr["ANIO_MES"]);
                        o_T_META_OACI.FLG_VISTA = DataUtil.ObjectToIntTryParse(dr["FLG_VISTA"]);
                        
                    }

                    cn.Close();
                    return o_T_META_OACI;
                }
            }
        }
        public Dictionary<string, object> prd_update_meta(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_meta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    //Datos Meta
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.ID_META_OACI;
                    cmd.Parameters.Add("In_Meta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.META;
                    cmd.Parameters.Add("In_Fecha_Meta_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Meta_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_ACT;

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
        public Dictionary<string, object> prd_inserta_meta_ct(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_inserta_meta_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Informe", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_INFORME_OACI;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    //Datos Meta
                    cmd.Parameters.Add("In_Meta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.META;
                    cmd.Parameters.Add("In_Fecha_Meta_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Meta_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR;
                    cmd.Parameters.Add("In_Flg_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Informe", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }
        public Dictionary<string, object> prd_delete_meta(T_GENM_META_OACI o_Meta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_delete_meta", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Meta.XID_META_OACI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Meta.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Meta.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Meta.FLG_ESTADO).ToString();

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
        public Dictionary<string, object> prd_asigna_meta(T_GENM_INFORME_OACI o_Informe, XElement xEleTrabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_asigna_meta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Informe", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    //Datos Meta
                    cmd.Parameters.Add("In_Meta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.META;
                    cmd.Parameters.Add("In_Fecha_Meta_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Meta_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR;
                    cmd.Parameters.Add("In_Flg_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR;
                    //Datos Actividad
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL).Date;
                    //Datos Informe
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Trabajador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTrabajador.ToString();
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Informe", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }
        public Dictionary<string, object> prd_update_meta_resp(T_GENM_INFORME_OACI o_Informe, XElement xEleTrabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_meta_resp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_INFORME_OACI;
                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    
                    //Datos Meta
                    cmd.Parameters.Add("In_Flg_Coordinador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR;
                    cmd.Parameters.Add("In_Flg_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR;
                    
                    //Datos Actividad
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_META_OACI;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Prog_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Prog_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL).Date;
                    
                    //
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Trabajador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTrabajador.ToString();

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
        public Dictionary<string, object> prd_update_before_meta(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_before_meta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                                        
                    //Datos Actividad
                    cmd.Parameters.Add("In_Id_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_META_OACI;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Prog_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Prog_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL).Date;

                    //
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Fecha_Cumple", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.XFECHA_CUMPLE;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Dificultad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_DIFICULTAD_OACI;
                    cmd.Parameters.Add("In_Desc_Dificultad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.DESC_DIFICULTAD;
                    cmd.Parameters.Add("In_Obs_Jefe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.OBS_JEFE;
                    
                    //
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    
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
        public Dictionary<string, object> prd_update_after_meta(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_after_meta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;

                    //Datos Actividad
                    cmd.Parameters.Add("In_Id_Actividad_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_META_OACI;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD;
                    cmd.Parameters.Add("In_Entregable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE;
                    cmd.Parameters.Add("In_Fecha_Prog_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Prog_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL).Date;

                    //
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI;
                    cmd.Parameters.Add("In_Fecha_Cumple", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.XFECHA_CUMPLE;
                    cmd.Parameters.Add("In_Evidencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.EVIDENCIA;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Dificultad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_DIFICULTAD_OACI;
                    cmd.Parameters.Add("In_Desc_Dificultad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.DESC_DIFICULTAD;
                    cmd.Parameters.Add("In_Obs_Jefe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GEND_ACTIVIDAD_OACI.OBS_JEFE;

                    //
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;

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
        public Dictionary<string, object> prd_update_meta_new(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_meta_new", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                   
                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    //Datos Meta
                    cmd.Parameters.Add("In_Id_Meta_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.ID_META_OACI;
                    cmd.Parameters.Add("In_Meta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.o_T_GENM_META_OACI.META;
                    cmd.Parameters.Add("In_Fecha_Meta_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Meta_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;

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

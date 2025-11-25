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
    public class T_GENM_DOCUMENTO_AMBIENTAL_DA : BaseConexion
    {
        public T_GENM_DOCUMENTO_AMBIENTAL prd_get_datos_doc_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_get_datos_doc_ambiental", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Documento", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Editar", OracleDbType.Char, 100).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Documento_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DocumentoAmbiental.ID_DOCUMENTO_AMBIENTAL);
                    cmd.Parameters.Add("In_Id_Tipo_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DocumentoAmbiental.ID_TIPO_FORMATO_AMBIENTAL);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DocumentoAmbiental.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Flg_Extranet", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt16(o_DocumentoAmbiental.FLG_EMPRESA).ToString();
                    cmd.Parameters.Add("Out_Cur_Formato_Ambiental", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar_Aerod", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Informacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Det_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Impacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Grado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Documento_Ambiental", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DOCUMENTO_AMBIENTAL o_Documento_Ambiental = new T_GENM_DOCUMENTO_AMBIENTAL();
                    o_Documento_Ambiental.o_T_GENM_INFORMACION_AMBIENTAL = new T_GENM_INFORMACION_AMBIENTAL();
                    o_Documento_Ambiental.FLG_DOCUMENTO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FORMATO_AMBIENTAL o_Formato = new T_GENM_FORMATO_AMBIENTAL();
                        o_Formato.ID_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_AMBIENTAL"]);
                        o_Formato.ID_TIPO_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_FORMATO_AMBIENTAL"]);
                        o_Formato.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Formato.NOMBRE_FORMATO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FORMATO"]);
                        o_Formato.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Documento_Ambiental.o_T_GENM_FORMATO_AMBIENTAL = o_Formato;
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }
                    o_Documento_Ambiental.l_T_GENM_PERSONA_JURIDICA = l_Empresa;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.XAERODROMO = DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]) + "^" + DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Documento_Ambiental.l_T_MAE_AERODROMO = Aerodromos;

                    List<T_GEND_INF_GENM_DOC_AMB> Informacion = new List<T_GEND_INF_GENM_DOC_AMB>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_INF_GENM_DOC_AMB o_Informacion = new T_GEND_INF_GENM_DOC_AMB();
                        o_Informacion.ID_INFORMACION_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_INFORMACION_AMBIENTAL"]);
                        o_Informacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Informacion.ID_INF_GENM_DOC_AMB = DataUtil.ObjectToIntTryParse(dr["ID_INF_GENM_DOC_AMB"]);
                        o_Informacion.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        Informacion.Add(o_Informacion);
                    }
                    o_Documento_Ambiental.o_T_GENM_INFORMACION_AMBIENTAL.l_T_GEND_INF_GENM_DOC_AMB = Informacion;

                    List<T_GENM_CONTENIDO_FORMATO> Contenido = new List<T_GENM_CONTENIDO_FORMATO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_CONTENIDO_FORMATO o_Contenido = new T_GENM_CONTENIDO_FORMATO();
                        o_Contenido.ID_CONTENIDO_FORMATO = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_FORMATO"]);
                        o_Contenido.ID_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_AMBIENTAL"]);
                        o_Contenido.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_Contenido.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Contenido.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_Contenido.FLG_CABECERA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CABECERA"].ToString()));
                        o_Contenido.ID_ITEM_DOCUMETO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_ITEM_DOCUMETO_AMBIENTAL"]);
                        o_Contenido.ID_TIPO_IMPACTO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_IMPACTO_AMBIENTAL"]);
                        o_Contenido.ID_GRADO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_GRADO_AMBIENTAL"]);
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        Contenido.Add(o_Contenido);
                    }
                    o_Documento_Ambiental.l_T_GENM_CONTENIDO_FORMATO = Contenido;

                    List<T_GENM_CONTENIDO_FORMATO> l_Det_Contenido = new List<T_GENM_CONTENIDO_FORMATO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_CONTENIDO_FORMATO o_Contenido = new T_GENM_CONTENIDO_FORMATO();
                        o_Contenido.ID_CONTENIDO_FORMATO = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_FORMATO"]);                        
                        o_Contenido.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        l_Det_Contenido.Add(o_Contenido);
                    }
                    o_Documento_Ambiental.l_T_GEND_CONTENIDO_FORMATO = l_Det_Contenido;

                    List<T_MAE_TIPO_IMPACTO_AMBIENTAL> l_Tipo_Impacto = new List<T_MAE_TIPO_IMPACTO_AMBIENTAL>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_IMPACTO_AMBIENTAL o_Tipo_Impacto = new T_MAE_TIPO_IMPACTO_AMBIENTAL();
                        o_Tipo_Impacto.ID_TIPO_IMPACTO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_IMPACTO_AMBIENTAL"]);
                        o_Tipo_Impacto.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Impacto.Add(o_Tipo_Impacto);
                    }
                    o_Documento_Ambiental.l_T_MAE_TIPO_IMPACTO_AMBIENTAL = l_Tipo_Impacto;

                    List<T_MAE_GRADO_AMBIENTAL> l_Grado = new List<T_MAE_GRADO_AMBIENTAL>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_GRADO_AMBIENTAL o_Grado = new T_MAE_GRADO_AMBIENTAL();
                        o_Grado.ID_GRADO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_GRADO_AMBIENTAL"]);
                        o_Grado.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Grado.Add(o_Grado);
                    }
                    o_Documento_Ambiental.l_T_MAE_GRADO_AMBIENTAL = l_Grado;

                    o_Documento_Ambiental.NUMERO_GEN = "";

                    if (o_Documento_Ambiental.FLG_DOCUMENTO)
                    {
                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {
                            o_Documento_Ambiental.XID_DOCUMENTO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO_AMBIENTAL"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Documento_Ambiental.XID_AERODROMO = DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]) + "^" + DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"]);
                            o_Documento_Ambiental.DESC_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"]);
                            o_Documento_Ambiental.DESC_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(dr["DESC_PERSONA_JURIDICA"]);
                            o_Documento_Ambiental.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                            o_Documento_Ambiental.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]) + '-' + DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                        }
                    }

                    o_Documento_Ambiental.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    cn.Close();

                    return o_Documento_Ambiental;
                }
            }
        }
        public Dictionary<string, object> prd_insertar_docu_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental, XElement xEleInformacion, XElement xEleContenido)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_insertar_docu_ambiental", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Documento_Ambiental", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos del Documento*/
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_FORMATO_AMBIENTAL;
                    cmd.Parameters.Add("In_Id_Tipo_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_TIPO_FORMATO_AMBIENTAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_AERODROMO;
                    cmd.Parameters.Add("In_Desc_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_DocumentoAmbiental.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_DocumentoAmbiental.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_DocumentoAmbiental.FEC_REG;

                    /*Datos de la Informacion*/
                    cmd.Parameters.Add("In_Xml_Informacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInformacion.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Documento_Ambiental", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualiza_docu_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental, XElement xEleInformacion, XElement xEleContenido)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_actualiza_docu_ambiental", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    /*Datos del Documento*/
                    cmd.Parameters.Add("In_Id_Documento_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_DOCUMENTO_AMBIENTAL;
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_FORMATO_AMBIENTAL;
                    cmd.Parameters.Add("In_Id_Tipo_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_TIPO_FORMATO_AMBIENTAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_AERODROMO;
                    cmd.Parameters.Add("In_Desc_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_DocumentoAmbiental.DESC_DEPARTAMENTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_DocumentoAmbiental.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_DocumentoAmbiental.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_DocumentoAmbiental.FEC_REG;

                    /*Datos de la Informacion*/
                    cmd.Parameters.Add("In_Xml_Informacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInformacion.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Documento_Ambiental", o_DocumentoAmbiental.ID_DOCUMENTO_AMBIENTAL.ToString().Trim());

                    return result;


                }
            }

        }
        public List<T_GENM_DOCUMENTO_AMBIENTAL> prd_bandeja_formato(int Id_Persona_Juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_bandeja_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO_AMBIENTAL> l_Documento = new List<T_GENM_DOCUMENTO_AMBIENTAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO_AMBIENTAL o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL();
                        o_Documento.XID_DOCUMENTO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO_AMBIENTAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Documento.ID_TIPO_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_FORMATO_AMBIENTAL"]);
                        o_Documento.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Documento.DESC_FORMATO = DataUtil.ObjectToStringTryParse(dr["DESC_FORMATO"]);
                        o_Documento.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Documento.DESC_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(dr["DESC_PERSONA_JURIDICA"]);
                        o_Documento.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Documento.DESC_FECHA_REG = DataUtil.ObjectToStringTryParse(dr["FECHA_REG"]);
                        o_Documento.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_Documento.Add(o_Documento);
                    }

                    cn.Close();
                    return l_Documento;
                }
            }
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_ambiental()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_listar_empresa_ambiental", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }

    }
}

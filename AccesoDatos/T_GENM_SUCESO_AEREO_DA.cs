using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_SUCESO_AEREO_DA : BaseConexion
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_AERODROMO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> lMaeAerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO oMaeAerodromo = new T_MAE_AERODROMO();
                        oMaeAerodromo.XAERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        oMaeAerodromo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeAerodromo.Add(oMaeAerodromo);
                    }

                    cn.Close();

                    return lMaeAerodromo;
                }
            }
        }
    
        //public List<T_GENM_TRABAJADOR> prd_select_trabajador_ciaa()
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_TRABAJADOR_CIAA", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Cur_Trabajador_Ciaa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GENM_TRABAJADOR oGenmTrabajador = new T_GENM_TRABAJADOR();
        //                oGenmTrabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
        //                oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
        //                lGenmTrabajador.Add(oGenmTrabajador);
        //            }

        //            cn.Close();

        //            return lGenmTrabajador;
        //        }
        //    }
        //}

        public T_GENM_DIRECCION_MTC prd_get_autoridad_remitente()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_AUTORIDAD_REMITENTE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Autoridad_Remitente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DIRECCION_MTC oGenmDireccionMtc = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmDireccionMtc = new T_GENM_DIRECCION_MTC();
                        oGenmDireccionMtc.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC"]), VariablesWeb.AuthKey);
                        oGenmDireccionMtc.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                    }

                    cn.Close();

                    return oGenmDireccionMtc;
                }
            }
        }

        //public T_GENM_TRABAJADOR prd_get_trabajador_ciaa(string XID_TRABAJADOR)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_TRABAJADOR_CIAA", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("Out_Cur_Trabajador_Ciaa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            T_GENM_TRABAJADOR oGenmTrabajador = null;

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            DirectoryEntry DomainUser = new DirectoryEntry();

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                oGenmTrabajador = new T_GENM_TRABAJADOR();
        //                oGenmTrabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
        //                oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
        //                oGenmTrabajador.CARGO = DataUtil.ObjectToString(dr["CARGO"]);
        //                oGenmTrabajador.CORREO_TRABAJADOR = DataUtil.ObjectToString(dr["CORREO"]);
        //                oGenmTrabajador.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
        //                oGenmTrabajador.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
        //                oGenmTrabajador.ARCHIVO_FOTO = DataUtil.NullString(ConfigurationManager.AppSettings["no_foto"]);

        //                DomainUser = ValidDirectory.UserEntry(oGenmTrabajador.LOGIN);

        //                if (!DataUtil.NullString(DomainUser).Equals(string.Empty))
        //                {
        //                    if (DomainUser.Properties.Contains("thumbnailPhoto")) oGenmTrabajador.ARCHIVO_FOTO = DataUtil.NullString(Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]));
        //                }
        //            }

        //            cn.Close();

        //            return oGenmTrabajador;
        //        }
        //    }
        //}

        public Dictionary<string, object> prd_insert_suceso_aereo(T_GENM_SUCESO_AEREO oGenmSucesoAereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_INSERT_SUCESO_AEREO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Clasificacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_CLASIFICACION_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fase_Vuelo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_FASE_VUELO_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Operacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_TIPO_OPERACION_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_DEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_PROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Autoridad_Remitente", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_AUTORIDAD_REMITENTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Investigador_Encargado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_INVESTIGADOR_ENCARGADO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Confidencias", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmSucesoAereo.FLG_CONFIDENCIAS);
                    cmd.Parameters.Add("In_Codigo_Ciaa", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.CODIGO_CIAA;
                    cmd.Parameters.Add("In_Informacion_Basica", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.INFORMACION_BASICA;
                    cmd.Parameters.Add("In_Tripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.TRIPULACION;
                    cmd.Parameters.Add("In_Pasajeros", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.PASAJEROS;
                    cmd.Parameters.Add("In_Otros", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.OTROS;
                    cmd.Parameters.Add("In_Ubicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.UBICACION.ToUpper();
                    cmd.Parameters.Add("In_S", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Format("{0}° {1}' {2}\"", oGenmSucesoAereo.S_GRADOS, oGenmSucesoAereo.S_MINUTOS, oGenmSucesoAereo.S_SEGUNDOS);
                    cmd.Parameters.Add("In_O", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Format("{0}° {1}' {2}\"", oGenmSucesoAereo.O_GRADOS, oGenmSucesoAereo.O_MINUTOS, oGenmSucesoAereo.O_SEGUNDOS);
                    cmd.Parameters.Add("In_Fecha_Utc", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.FECHA_UTC;
                    cmd.Parameters.Add("In_Hora_Utc", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.HORA_UTC;
                    cmd.Parameters.Add("In_Fecha_Local", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.FECHA_LOCAL;
                    cmd.Parameters.Add("In_Hora_Local", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.HORA_LOCAL;
                    cmd.Parameters.Add("In_Ultimo_Punto_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.ULTIMO_PUNTO_SALIDA.ToUpper();
                    cmd.Parameters.Add("In_Punto_Aterrizaje_Previsto", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.PUNTO_ATERRIZAJE_PREVISTO.ToUpper();
                    cmd.Parameters.Add("In_Numero_Tripulantes_Muertos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_TRIPULANTES_MUERTOS;
                    cmd.Parameters.Add("In_Numero_Pasajeros_Muertos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_PASAJEROS_MUERTOS;
                    cmd.Parameters.Add("In_Numero_Otros_Muertos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_OTROS_MUERTOS;
                    cmd.Parameters.Add("In_Numero_Tripulantes_Graves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_TRIPULANTES_GRAVES;
                    cmd.Parameters.Add("In_Numero_Pasajeros_Graves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_PASAJEROS_GRAVES;
                    cmd.Parameters.Add("In_Numero_Otros_Graves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_OTROS_GRAVES;
                    cmd.Parameters.Add("In_Numero_Tripulantes_Leves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_TRIPULANTES_LEVES;
                    cmd.Parameters.Add("In_Numero_Pasajeros_Leves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_PASAJEROS_LEVES;
                    cmd.Parameters.Add("In_Numero_Otros_Leves", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_OTROS_LEVES;
                    cmd.Parameters.Add("In_Numero_Tripulantes_Ilesos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_TRIPULANTES_ILESOS;
                    cmd.Parameters.Add("In_Numero_Pasajeros_Ilesos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_PASAJEROS_ILESOS;
                    cmd.Parameters.Add("In_Numero_Otros_Ilesos", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.NUMERO_OTROS_ILESOS;
                    cmd.Parameters.Add("In_Alcance_Investigacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.ALCANCE_INVESTIGACION;
                    cmd.Parameters.Add("In_Delegacion_Estado_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.DELEGACION_ESTADO_SUCESO;
                    cmd.Parameters.Add("In_Caracteristicas_Fisicas", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.CARACTERISTICAS_FISICAS;
                    cmd.Parameters.Add("In_Dificultades_Acceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.DIFICULTADES_ACCESO;
                    cmd.Parameters.Add("In_Flg_Mercancias_Peligrosas", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmSucesoAereo.FLG_MERCANCIAS_PELIGROSAS);
                    cmd.Parameters.Add("In_Det_Mercancias_Peligrosas", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.DETALLE_MERCANCIAS_PELIGROSAS;
                    cmd.Parameters.Add("In_Fecha_Autoridad_Remitente", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmSucesoAereo.FECHA_AUTORIDAD_REMITENTE;
                    cmd.Parameters.Add("In_Xml_Categoria_Suceso", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.XIDS_CATEGORIA_SUCESO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Aeronave_Suceso_Aereo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.L_AERONAVE_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Piloto_Suceso_Aereo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.L_PILOTO_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Tripu_Suceso_Aereo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.L_TRIPU_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Pasajero_Suceso_Aereo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.L_PASAJERO_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Recepcion_Suceso_Aereo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oGenmSucesoAereo.L_RECEPCION_SUCESO_AEREO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmSucesoAereo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmSucesoAereo.FEC_REG;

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

        public Dictionary<string, object> prd_update_suceso_aereo(T_GENM_SUCESO_AEREO oGenmSucesoAereo)
        {
            throw new NotImplementedException();
        }

        public List<T_GENM_SUCESO_AEREO> prd_search_suceso_aereo(string CODIGO_CIAA, string MATRICULA, string PROPIETARIO_AERONAVE, string FABRICANTE, string MODELO, string FECHA_LOCAL, string UBICACION, string XID_CLASIFICACION_SUCESO, string FATALIDADES, string XID_ESTADO_SUCESO, string XID_FASE_VUELO_SUCESO, string XID_TIPO_OPERACION_SUCESO, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SEARCH_SUCESO_AEREO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo_Ciaa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CODIGO_CIAA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA;
                    cmd.Parameters.Add("In_Propietario_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROPIETARIO_AERONAVE;
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = FABRICANTE;
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = MODELO;
                    cmd.Parameters.Add("In_Fecha_Local", OracleDbType.Varchar2, ParameterDirection.Input).Value = FECHA_LOCAL;
                    cmd.Parameters.Add("In_Ubicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = UBICACION;
                    cmd.Parameters.Add("In_Id_Clasificacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CLASIFICACION_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fatalidades", OracleDbType.Varchar2, ParameterDirection.Input).Value = FATALIDADES;
                    cmd.Parameters.Add("In_Id_Estado_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_ESTADO_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fase_Vuelo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_FASE_VUELO_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Operacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_TIPO_OPERACION_SUCESO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmAeronaveSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmAeronaveSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmAeronaveSuceso.XID_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGenmAeronaveSuceso.CODIGO_CIAA = DataUtil.ObjectToString(dr["CODIGO_CIAA"]);
                        oGenmAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        oGenmAeronaveSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        oGenmAeronaveSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        oGenmAeronaveSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        oGenmAeronaveSuceso.FECHA_LOCAL = DataUtil.ObjectToString(dr["FECHA_LOCAL"]);
                        oGenmAeronaveSuceso.UBICACION = DataUtil.ObjectToString(dr["UBICACION"]);
                        oGenmAeronaveSuceso.CLASIFICACION_SUCESO = DataUtil.ObjectToString(dr["CLASIFICACION_SUCESO"]);
                        oGenmAeronaveSuceso.FATALIDADES = DataUtil.ObjectToInt32(dr["FATALIDADES"]);
                        oGenmAeronaveSuceso.ESTADO_SUCESO = DataUtil.ObjectToString(dr["ESTADO_SUCESO"]);
                        oGenmAeronaveSuceso.FASE_VUELO_SUCESO = DataUtil.ObjectToString(dr["FASE_VUELO_SUCESO"]);
                        oGenmAeronaveSuceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToString(dr["TIPO_OPERACION_SUCESO"]);
                        oGenmAeronaveSuceso.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmAeronaveSuceso.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[15].Value));
                        lGenmAeronaveSuceso.Add(oGenmAeronaveSuceso);
                    }

                    cn.Close();

                    return lGenmAeronaveSuceso;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_suceso_aereo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_SUCESO_AEREO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmAeronaveSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmAeronaveSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmAeronaveSuceso.XID_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGenmAeronaveSuceso.CODIGO_CIAA = DataUtil.ObjectToString(dr["CODIGO_CIAA"]);
                        oGenmAeronaveSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        oGenmAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        oGenmAeronaveSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        oGenmAeronaveSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        oGenmAeronaveSuceso.FECHA_FABRICACION = DataUtil.ObjectToString(dr["FECHA_FABRICACION"]);
                        oGenmAeronaveSuceso.PESO_AERONAVE = DataUtil.ObjectToString(dr["PESO_AERONAVE"]);
                        oGenmAeronaveSuceso.FECHA_LOCAL = DataUtil.ObjectToString(dr["FECHA_LOCAL"]);
                        oGenmAeronaveSuceso.ANIO = DataUtil.ObjectToInt32(dr["ANIO"]);
                        oGenmAeronaveSuceso.MESES = DataUtil.ObjectToInt32(dr["MESES"]);                      
                        oGenmAeronaveSuceso.ULTIMO_PUNTO_SALIDA = DataUtil.ObjectToString(dr["ULTIMO_PUNTO_SALIDA"]);
                        oGenmAeronaveSuceso.OACI_ORIGEN = DataUtil.ObjectToString(dr["OACI_ORIGEN"]);
                        oGenmAeronaveSuceso.PUNTO_ATERRIZAJE_PREVISTO = DataUtil.ObjectToString(dr["PUNTO_ATERRIZAJE_PREVISTO"]);
                        oGenmAeronaveSuceso.OACI_DESTINO = DataUtil.ObjectToString(dr["OACI_DESTINO"]);
                        oGenmAeronaveSuceso.UBICACION = DataUtil.ObjectToString(dr["UBICACION"]);
                        oGenmAeronaveSuceso.S = DataUtil.ObjectToString(dr["LATITUD"]);
                        oGenmAeronaveSuceso.O = DataUtil.ObjectToString(dr["LONGITUD"]);
                        oGenmAeronaveSuceso.DEPARTAMENTO = DataUtil.ObjectToString(dr["DEPARTAMENTO"]);
                        oGenmAeronaveSuceso.CLASIFICACION_SUCESO = DataUtil.ObjectToString(dr["CLASIFICACION_SUCESO"]);
                        oGenmAeronaveSuceso.CATEGORIA_SUCESO = DataUtil.ObjectToString(dr["CATEGORIA_SUCESO"]);
                        oGenmAeronaveSuceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToString(dr["TIPO_OPERACION_SUCESO"]);
                        oGenmAeronaveSuceso.FASE_VUELO_SUCESO = DataUtil.ObjectToString(dr["FASE_VUELO_SUCESO"]);
                        oGenmAeronaveSuceso.FATALIDADES = DataUtil.ObjectToInt32(dr["FATALIDADES"]);
                        oGenmAeronaveSuceso.TOTAL_TRIPULANTES = DataUtil.ObjectToInt32(dr["TOTAL_TRIPULANTES"]);
                        oGenmAeronaveSuceso.NUMERO_TRIPULANTES_ILESOS = DataUtil.ObjectToInt32(dr["NUMERO_TRIPULANTES_ILESOS"]);
                        oGenmAeronaveSuceso.NUMERO_TRIPULANTES_LEVES = DataUtil.ObjectToInt32(dr["NUMERO_TRIPULANTES_LEVES"]);
                        oGenmAeronaveSuceso.NUMERO_TRIPULANTES_GRAVES = DataUtil.ObjectToInt32(dr["NUMERO_TRIPULANTES_GRAVES"]);
                        oGenmAeronaveSuceso.NUMERO_TRIPULANTES_MUERTOS = DataUtil.ObjectToInt32(dr["NUMERO_TRIPULANTES_MUERTOS"]);
                        oGenmAeronaveSuceso.TOTAL_PASAJEROS = DataUtil.ObjectToInt32(dr["TOTAL_TRIPULANTES"]);
                        oGenmAeronaveSuceso.NUMERO_PASAJEROS_ILESOS = DataUtil.ObjectToInt32(dr["NUMERO_PASAJEROS_ILESOS"]);
                        oGenmAeronaveSuceso.NUMERO_PASAJEROS_LEVES = DataUtil.ObjectToInt32(dr["NUMERO_PASAJEROS_LEVES"]);
                        oGenmAeronaveSuceso.NUMERO_PASAJEROS_GRAVES = DataUtil.ObjectToInt32(dr["NUMERO_PASAJEROS_GRAVES"]);
                        oGenmAeronaveSuceso.NUMERO_PASAJEROS_MUERTOS = DataUtil.ObjectToInt32(dr["NUMERO_PASAJEROS_MUERTOS"]);
                        oGenmAeronaveSuceso.TOTAL_OTROS = DataUtil.ObjectToInt32(dr["TOTAL_TRIPULANTES"]);
                        oGenmAeronaveSuceso.NUMERO_OTROS_ILESOS = DataUtil.ObjectToInt32(dr["NUMERO_OTROS_ILESOS"]);
                        oGenmAeronaveSuceso.NUMERO_OTROS_LEVES = DataUtil.ObjectToInt32(dr["NUMERO_OTROS_LEVES"]);
                        oGenmAeronaveSuceso.NUMERO_OTROS_GRAVES = DataUtil.ObjectToInt32(dr["NUMERO_OTROS_GRAVES"]);
                        oGenmAeronaveSuceso.NUMERO_OTROS_MUERTOS = DataUtil.ObjectToInt32(dr["NUMERO_OTROS_MUERTOS"]);
                        oGenmAeronaveSuceso.ESTADO_SUCESO = DataUtil.ObjectToString(dr["ESTADO"]);
                        lGenmAeronaveSuceso.Add(oGenmAeronaveSuceso);
                    }

                    cn.Close();

                    return lGenmAeronaveSuceso;
                }
            }
        }
        public T_GENM_SUCESO_AEREO prd_get_suceso_aereo(string UUID_SUCESO_AEREO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_SUCESO_AEREO_UUID", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_UUID_Suceso_Aereo", OracleDbType.Varchar2, ParameterDirection.Input).Value = UUID_SUCESO_AEREO;
                    cmd.Parameters.Add("Out_Cur_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_SUCESO_AEREO oGenmSucesoAereo = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                   foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmSucesoAereo = new T_GENM_SUCESO_AEREO();
                        oGenmSucesoAereo.XID_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGenmSucesoAereo.UUID_SUCESO_AEREO = DataUtil.ObjectToString(dr["UUID_SUCESO_AEREO"]);
                   }

                    cn.Close();

                    return oGenmSucesoAereo;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_fecha_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_FECHA_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Fecha_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmFechaSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmFechaSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmFechaSuceso.FECHA_LOCAL = DataUtil.ObjectToString(dr["FECHA_LOCAL"]);
                        lGenmFechaSuceso.Add(oGenmFechaSuceso);
                    }

                    cn.Close();

                    return lGenmFechaSuceso;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_ubicacion_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_UBICACION_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ubicacion_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmUbicacionSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmUbicacionSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmUbicacionSuceso.UBICACION = DataUtil.ObjectToString(dr["UBICACION"]);
                        lGenmUbicacionSuceso.Add(oGenmUbicacionSuceso);
                    }

                    cn.Close();

                    return lGenmUbicacionSuceso;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_fatalidades_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_FATALIDADES_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Fatalidades_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmFatalidadesSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmFatalidadesSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmFatalidadesSuceso.FATALIDADES = DataUtil.ObjectToInt32(dr["FATALIDADES"]);
                        lGenmFatalidadesSuceso.Add(oGenmFatalidadesSuceso);
                    }

                    cn.Close();

                    return lGenmFatalidadesSuceso;
                }
            }
        }

        public List<T_GENM_SUCESO_AEREO> prd_select_estado_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_ESTADO_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_AEREO> lGenmEstadoSuceso = new List<T_GENM_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_AEREO oGenmEstadoSuceso = new T_GENM_SUCESO_AEREO();
                        oGenmEstadoSuceso.XID_ESTADO_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTADO_SUCESO"]), VariablesWeb.AuthKey);
                        oGenmEstadoSuceso.XID_ESTADO_SUCESO = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lGenmEstadoSuceso.Add(oGenmEstadoSuceso);
                    }

                    cn.Close();

                    return lGenmEstadoSuceso;
                }
            }
        }

        public T_GENM_SUCESO_AEREO Prd_Get_Datos(int iD_SUCESO_AEREO)
        {
            throw new NotImplementedException();
        }
    }
}

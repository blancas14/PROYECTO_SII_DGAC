using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RptSucesoCIAAController : baseController
    {
        [UserSystemAttribute]
        public ActionResult Index()
        {
            BEReporteSucesoCIAA o_Suceso = new BEReporteSucesoCIAA();

            o_Suceso = new T_GENM_RPT_SUCESO_CIAA_LN().prd_rpt_filtro();

            return View(o_Suceso);
        }

        
        [UserSystem]
        public ActionResult Reporte_1(string Id_Anio = "0", string Id_Fase_Vuelo = "0", string Id_Tipo_Operacion = "0", string Id_Peso_Aeronave = "0", string Id_Departamento = "0", string Id_Mes = "0", string Id_Clasificacion = "0", string Id_Categoria = "0")
        {
            
            BEReporteSucesoCIAA o_Suceso = new BEReporteSucesoCIAA();

            o_Suceso = new T_GENM_RPT_SUCESO_CIAA_LN().prd_rpt_dashboard_one(Id_Anio, Id_Fase_Vuelo, Id_Tipo_Operacion, Id_Peso_Aeronave, Id_Departamento, Id_Mes, Id_Clasificacion, Id_Categoria);

            o_Suceso.MAPA_GRAFICO_1 = CrearMapa(o_Suceso.l_T_Genm_Mapa_Peru);

            o_Suceso.AGRUPAR_FASE_VUELO = AgruparFaseVuelo(o_Suceso.lista_T_Mae_Ano, o_Suceso.lista_T_Mae_Fase_Vuelo_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_PESO_AERONAVE = AgruparPesoAeronave(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_Peso_Aeronave_Ciaa, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_TIPO_OPERACION = AgruparTipoOperacion(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_T_Mae_Tipo_Operacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_ACCIDENTE = AgruparAccidente(o_Suceso.lista_T_Mae_Ano_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_MES_ACCIDENTE = AgruparMesAccidente(o_Suceso.lista_T_Mae_Mes_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_CAT_ACCIDENTE = AgruparCatAccidente(o_Suceso.l_Categoria_Suceso, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);


            return PartialView("_Reporte_1", o_Suceso);
        }

        [UserSystem]
        public ActionResult Reporte_2(string Id_Anio = "0", string Id_Fase_Vuelo = "0", string Id_Tipo_Operacion = "0", string Id_Peso_Aeronave = "0", string Id_Departamento = "0", string Id_Mes = "0", string Id_Clasificacion = "0", string Id_Categoria = "0")
        {

            BEReporteSucesoCIAA o_Suceso = new BEReporteSucesoCIAA();

            o_Suceso = new T_GENM_RPT_SUCESO_CIAA_LN().prd_rpt_dashboard_one(Id_Anio, Id_Fase_Vuelo, Id_Tipo_Operacion, Id_Peso_Aeronave, Id_Departamento, Id_Mes, Id_Clasificacion, Id_Categoria);

            o_Suceso.MAPA_GRAFICO_1 = CrearMapa(o_Suceso.l_T_Genm_Mapa_Peru);

            o_Suceso.AGRUPAR_FASE_VUELO = AgruparFaseVuelo(o_Suceso.lista_T_Mae_Ano, o_Suceso.lista_T_Mae_Fase_Vuelo_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_PESO_AERONAVE = AgruparPesoAeronave(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_Peso_Aeronave_Ciaa, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_TIPO_OPERACION = AgruparTipoOperacion(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_T_Mae_Tipo_Operacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_ACCIDENTE = AgruparAccidente(o_Suceso.lista_T_Mae_Ano_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_MES_ACCIDENTE = AgruparMesAccidente(o_Suceso.lista_T_Mae_Mes_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_CAT_ACCIDENTE = AgruparCatAccidente(o_Suceso.l_Categoria_Suceso, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);


            return PartialView("_Reporte_2", o_Suceso);
        }

        [UserSystem]
        public ActionResult Reporte_3(string Id_Anio = "0", string Id_Fase_Vuelo = "0", string Id_Tipo_Operacion = "0", string Id_Peso_Aeronave = "0", string Id_Departamento = "0", string Id_Mes = "0", string Id_Clasificacion = "0", string Id_Categoria = "0")
        {

            BEReporteSucesoCIAA o_Suceso = new BEReporteSucesoCIAA();

            o_Suceso = new T_GENM_RPT_SUCESO_CIAA_LN().prd_rpt_dashboard_one(Id_Anio, Id_Fase_Vuelo, Id_Tipo_Operacion, Id_Peso_Aeronave, Id_Departamento, Id_Mes, Id_Clasificacion, Id_Categoria);

            //o_Suceso.MAPA_GRAFICO_1 = CrearMapa(o_Suceso.l_T_Genm_Mapa_Peru);

            o_Suceso.AGRUPAR_FASE_VUELO = AgruparFaseVuelo(o_Suceso.lista_T_Mae_Ano, o_Suceso.lista_T_Mae_Fase_Vuelo_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_PESO_AERONAVE = AgruparPesoAeronave(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_Peso_Aeronave_Ciaa, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_TIPO_OPERACION = AgruparTipoOperacion(o_Suceso.lista_T_Mae_Ano, o_Suceso.l_T_Mae_Tipo_Operacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Aereo);
            o_Suceso.AGRUPAR_ACCIDENTE = AgruparAccidente(o_Suceso.lista_T_Mae_Ano_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Accidente);
            o_Suceso.AGRUPAR_MES_ACCIDENTE = AgruparMesAccidente(o_Suceso.lista_T_Mae_Mes_Accidente, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Accidente);
            o_Suceso.AGRUPAR_CAT_ACCIDENTE = AgruparCatAccidente(o_Suceso.l_Categoria_Suceso, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Accidente);
            o_Suceso.AGRUPAR_CAT_ACCIDENTE_02 = AgruparCatAccidente2(o_Suceso.lista_Categoria_2, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Accidente);
            o_Suceso.AGRUPAR_CAT_ACCIDENTE_03 = AgruparCatAccidente3(o_Suceso.lista_Categoria_3, o_Suceso.l_T_Mae_Clasificacion_Suceso, o_Suceso.lista_T_Genm_Suceso_Accidente);

            o_Suceso.MAPA_GRAFICO_3 = CrearMapa(o_Suceso.l_T_Genm_Mapa_Peru_Accidente);

            return PartialView("_Reporte_3", o_Suceso);
        }

        public string CrearMapa(List<T_GENM_MAPA_PERU> l_Mapa_Peru)
        {
            var sb = new StringBuilder();

            sb.Append("{");
            sb.Append(@" ""config"": {");
            sb.Append(String.Format(@" ""mapWidth"": ""{0}"",", 600.900));
            sb.Append(String.Format(@" ""mapHeight"": ""{0}"",", 700.100));
            sb.Append(String.Format(@" ""textAreaWidth"": ""{0}"",", 0));
            sb.Append(String.Format(@" ""abbreviationFontSize"": ""{0}"" ", 10));
            sb.Append("},");

            
            sb.Append(@" ""paths"": [");
            

            foreach (var item in l_Mapa_Peru)
            {
                sb.Append("{");

                sb.Append(String.Format(@" ""enable"": ""{0}"",", true));
                sb.Append(String.Format(@" ""name"": ""{0}"",", item.NOMBRE + " (" + item.ABREVIATURA + ")"));
                sb.Append(String.Format(@" ""abbreviation"": ""{0}"",", item.NOMBRE + " (" +item.ABREVIATURA + ")"));
                sb.Append(String.Format(@" ""textX"": ""{0}"",", item.TEXT_X));
                sb.Append(String.Format(@" ""textY"": ""{0}"",", item.TEXT_Y));
                sb.Append(String.Format(@" ""color"": ""{0}"",", item.COLOR));
                sb.Append(String.Format(@" ""hoverColor"": ""{0}"",", item.COLOR));
                sb.Append(String.Format(@" ""selectedColor"": ""{0}"",", item.COLOR));
                sb.Append(String.Format(@" ""value"": ""{0}"",", item.CODIGO));
                sb.Append(String.Format(@" ""path"": ""{0}""", item.NOMBRE_PATH));

                if (item.CODIGO == "20")
                {
                    sb.Append("}");
                }
                else
                {
                    sb.Append("},");
                }
                
            }


            sb.Append("]");

            sb.Append("}");

            return sb.ToString();
        }

        public string AgruparFaseVuelo(List<T_MAE_ANO> l_Anio, List<T_MAE_FASE_VUELO_SUCESO> l_Fase, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Anio.Count;

            

            foreach (var itemAnio in l_Anio)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemAnio.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemFase in l_Fase)
                {
                    int cantidad = l_Suceso.Where(p => p.ID_ANO == itemAnio.ID_ANO
                                                    && p.ID_FASE_VUELO_SUCESO == itemFase.ID_FASE_VUELO_SUCESO
                                                    && p.ID_CLASIFICACION_SUCESO == (int)EnumClasificacionSuceso.Accidente).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("],");
                sb.Append(String.Format(@" ""color"": ""{0}"" ", itemAnio.COLOR));

               
                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }
            
           
            return sb.ToString();
        }

        public string AgruparPesoAeronave(List<T_MAE_ANO> l_Anio, List<string> l_Peso, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Anio.Count;
            
            foreach (var itemAnio in l_Anio)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemAnio.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemPeso in l_Peso)
                {
                    int cantidad = l_Suceso.Where(p => p.ID_ANO == itemAnio.ID_ANO
                                                    && p.PESO_AERONAVE == itemPeso
                                                    && p.ID_CLASIFICACION_SUCESO == (int)EnumClasificacionSuceso.Accidente).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("],");
                sb.Append(String.Format(@" ""color"": ""{0}"" ", itemAnio.COLOR));


                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparTipoOperacion(List<T_MAE_ANO> l_Anio, List<T_MAE_TIPO_OPERACION_SUCESO> l_Operacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Anio.Count;

            foreach (var itemAnio in l_Anio)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemAnio.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemOperacion in l_Operacion)
                {
                    int cantidad = l_Suceso.Where(p => p.ID_ANO == itemAnio.ID_ANO
                                                    && p.ID_TIPO_OPERACION_SUCESO == itemOperacion.ID_TIPO_OPERACION_SUCESO
                                                    && p.ID_CLASIFICACION_SUCESO == (int)EnumClasificacionSuceso.Accidente).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("],");
                sb.Append(String.Format(@" ""color"": ""{0}"" ", itemAnio.COLOR));


                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparAccidente(List<T_MAE_ANO> l_Anio_Accidente, List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Clasificacion.Count;



            foreach (var itemClasificacion in l_Clasificacion)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemClasificacion.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemAnio in l_Anio_Accidente)
                {
                    int cantidad = l_Suceso.Where(p => p.ID_ANO == itemAnio.ID_ANO
                                                    && p.ID_CLASIFICACION_SUCESO == itemClasificacion.ID_CLASIFICACION_SUCESO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");
                
                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparMesAccidente(List<T_MAE_MES> l_Mes_Accidente, List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Clasificacion.Count;



            foreach (var itemClasificacion in l_Clasificacion)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemClasificacion.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemMes in l_Mes_Accidente)
                {
                    int cantidad = l_Suceso.Where(p => p.MESES == itemMes.ID_MES
                                                    && p.ID_CLASIFICACION_SUCESO == itemClasificacion.ID_CLASIFICACION_SUCESO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");

                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparCatAccidente(List<string> l_Cat_Accidente, List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Clasificacion.Count;



            foreach (var itemClasificacion in l_Clasificacion)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemClasificacion.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemCategoria in l_Cat_Accidente)
                {
                    int cantidad = l_Suceso.Where(p => p.CATEGORIA_SUCESO_1 == itemCategoria
                                                    && p.ID_CLASIFICACION_SUCESO == itemClasificacion.ID_CLASIFICACION_SUCESO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");

                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparCatAccidente2(List<string> l_Cat_Accidente, List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Clasificacion.Count;



            foreach (var itemClasificacion in l_Clasificacion)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemClasificacion.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemCategoria in l_Cat_Accidente)
                {
                    int cantidad = l_Suceso.Where(p => p.CATEGORIA_SUCESO_2 == itemCategoria
                                                    && p.ID_CLASIFICACION_SUCESO == itemClasificacion.ID_CLASIFICACION_SUCESO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");

                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

        public string AgruparCatAccidente3(List<string> l_Cat_Accidente, List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion, List<T_GENM_SUCESO_AEREO> l_Suceso)
        {
            var sb = new StringBuilder();
            List<int> l_cantidades = new List<int>();

            int index = 0;
            int count = l_Clasificacion.Count;



            foreach (var itemClasificacion in l_Clasificacion)
            {
                bool esUltimo = ++index == count;

                sb.Append("{");
                sb.Append(String.Format(@" ""name"": ""{0}"",", itemClasificacion.DESCRIPCION));

                sb.Append(@" ""data"": [");

                foreach (var itemCategoria in l_Cat_Accidente)
                {
                    int cantidad = l_Suceso.Where(p => p.CATEGORIA_SUCESO_3 == itemCategoria
                                                    && p.ID_CLASIFICACION_SUCESO == itemClasificacion.ID_CLASIFICACION_SUCESO).Count();

                    l_cantidades.Add(cantidad);
                }

                sb.Append(string.Join(",", l_cantidades));
                sb.Append("]");

                var corchete = esUltimo ? "}" : "},";
                sb.Append(corchete);

                l_cantidades.Clear();
            }


            return sb.ToString();
        }

    }
}

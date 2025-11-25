using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class CtnedRequest
    {
        public CtnedMode Mode { get; set; }

        public CtnedAction Action { get; set; }

        public T_GENM_ACTIVIDAD_CTNED UpdatedTask { get; set; }

        public T_GENM_ENLACE_CTNED UpdatedLink { get; set; }

        public long SourceId { get; set; }

        /// <summary>
        /// Create new CtnedData object and populate it
        /// </summary>
        /// <param name="form">Form collection</param>
        /// <returns>New CtnedData</returns>
        public static List<CtnedRequest> Parse(FormCollection form, string ganttMode)
        {
            // save current culture and change it to InvariantCulture for data parsing
            var currentCulture = Thread.CurrentThread.CurrentCulture;
            //Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            var dataActions = new List<CtnedRequest>();
            var prefixes = form["ids"].Split(',');

            foreach (var prefix in prefixes)
            {
                var request = new CtnedRequest();

                // lambda expression for form data parsing
                Func<string, string> parse = x => form[String.Format("{0}_{1}", prefix, x)];

                request.Mode = (CtnedMode)Enum.Parse(typeof(CtnedMode), ganttMode, true);
                request.Action = (CtnedAction)Enum.Parse(typeof(CtnedAction), parse("!nativeeditor_status"), true);
                request.SourceId = Int64.Parse(parse("id"));

                // parse gantt task
                if (request.Action != CtnedAction.Deleted && request.Mode == CtnedMode.Tasks)
                {
                    request.UpdatedTask = new T_GENM_ACTIVIDAD_CTNED()
                    {
                        ID_ACTIVIDAD_CTNED = (request.Action != CtnedAction.Inserted) ? (int)request.SourceId : 0,
                        DESCRIPCION = parse("text"),
                        FECHA_INICIO = DateTime.Parse(parse("start_date")),
                        DURACION = Int32.Parse(parse("duration")),
                        PROGRESO = DataUtil.ObjectToDecimal(parse("progress")),
                        P_ID_ACTIVIDAD_CTNED = (parse("parent") != "0") ? Int32.Parse(parse("parent")) : (int?)null,
                        ORDENADOR = (parse("order") != null) ? Int32.Parse(parse("order")) : 0,
                        TIPO = (parse("type") != null) ? parse("type") : string.Empty,
                        DESTINO = (parse("target") != null) ? parse("target") : string.Empty,
                        ID_RECURSO_CTNED = (parse("owner_id") != null) ? Int32.Parse(parse("owner_id")) : 0
                    };
                }
                // parse gantt link
                else if (request.Action != CtnedAction.Deleted && request.Mode == CtnedMode.Links)
                {
                    request.UpdatedLink = new T_GENM_ENLACE_CTNED()
                    {
                        ID_ENLACE_CTNED = (request.Action == CtnedAction.Updated) ? (int)request.SourceId : 0,
                        ID_ACTIVIDAD_ORIGEN_CTNED = Int32.Parse(parse("source")),
                        ID_ACTIVIDAD_DESTINO_CTNED = Int32.Parse(parse("target")),
                        TIPO = parse("type")
                    };
                }

                dataActions.Add(request);
            }

            // return current culture back
            //Thread.CurrentThread.CurrentCulture = currentCulture;

            return dataActions;
        }
    }

    /// <summary>
    /// Ctned modes
    /// </summary>
    public enum CtnedMode
    {
        Tasks,
        Links
    }

    /// <summary>
    /// Ctned actions
    /// </summary>
    public enum CtnedAction
    {
        Inserted,
        Updated,
        Order,
        Deleted,
        Error
    }
}
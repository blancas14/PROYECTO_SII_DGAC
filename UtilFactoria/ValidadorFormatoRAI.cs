using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class ValidadorFormatoRAI
    {
        // 1. Validación de Operador (Aeronave/Aeródromo/Facilidad o Servicio/Sistema)
        public bool ValidarOperador(string operador)
        {
            return Regex.IsMatch(operador, @"^[A-Z\s]+$");
        }

        // 2. Validación del Tipo de Aeronave
        public bool ValidarTipoAeronave(string tipoAeronave)
        {
            return Regex.IsMatch(tipoAeronave, @"^[A-Z0-9]+$");
        }

        // 3. Validación de la Matrícula
        public bool ValidarMatricula(string matricula)
        {
            return Regex.IsMatch(matricula, @"^[A-Z0-9]+$");
        }

        // 4. Validación del Número de Vuelo
        public bool ValidarNumeroVuelo(string numeroVuelo)
        {
            return Regex.IsMatch(numeroVuelo, @"^[A-Z0-9]+$");
        }

        // 5. Validación del Piloto al Mando
        public bool ValidarPiloto(string piloto)
        {
            return Regex.IsMatch(piloto, @"^([A-Z]+\s){1,}[A-Z]+(?:\/[A-Z]+\s[A-Z]+)*$");
        }

        // 6. Validación de Personas a Bordo
        public bool ValidarPersonasABordo(string personas)
        {
            return int.TryParse(personas, out int result) && result > 0;
        }

        // 7. Validación de Procedencia/Ruta/Destino
        public bool ValidarProcedenciaRutaDestino(string procedenciaRutaDestino)
        {
            return Regex.IsMatch(procedenciaRutaDestino, @"^([A-Z]{4})(\/[A-Z]{4})?(\/[A-Z]{4})$");
        }

        // 8. Validación de la Descripción del Evento
        public bool ValidarDescripcionEvento(string descripcion)
        {
            return descripcion.Length <= 500;
        }

        // 9. Validación de Información Adicional
        public bool ValidarInformacionAdicional(string informacion)
        {
            return informacion.Length <= 500;
        }

        // 10. Validación de Hora UTC y Fecha del Evento
        public bool ValidarHoraYFechaEvento(string horaFecha)
        {
            return Regex.IsMatch(horaFecha, @"^(2[0-3]|[01]?[0-9]):[0-5]?[0-9] UTC\/\d{2}-\d{2}-\d{4}$");
        }

        // 11. Validación de Apellido/Nombre del Personal ATS
        public bool ValidarPersonal(string personalATS)
        {
            return Regex.IsMatch(personalATS, @"^([A-Z]+(?:\s[A-Z]+)+)(/[A-Z]+(?:\s[A-Z]+)+)*$");
        }
    }
}

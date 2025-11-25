$(function () {

    

    $(document).on('click', '.nav-tabs a', function (e) {
        e.preventDefault();
        cargarIndicador($(this).data('id'));
    });


    var firstTab = $('.nav-tabs li:first-child a');
    var firstTabId = firstTab.data('id') || 1; // Si es undefined, asignar 1

    cargarIndicador(firstTabId);

    function cargarIndicador(tabId) {
        
        $.ajax({
            type: 'GET',
            url: '/BandejaRBS/Indicador',
            data: {
                Index: $("#XID_VIGILANCIA_RBS").val(),
                Id_Indicador: tabId
            },
            datatype: "html",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#divIndicador').html(data);
                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });
    }


    $(document).on('change', 'input[id^="CANT_REALIZADOS_"], input[id^="CANT_RECHAZADOS_"]', function () {
        var inputId = $(this).attr('id');
        var rowId = inputId.split('_')[3]; // ID del mes
        var prefix = inputId.split('_')[2]; // PRE o CUR

        
        var $serviciosRealizados = $('#CANT_REALIZADOS_' + prefix + '_' + rowId);
        var $tarjetasRechazadas = $('#CANT_RECHAZADOS_' + prefix + '_' + rowId);

        if (!$serviciosRealizados.data('autoNumeric')) {
            $serviciosRealizados.autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
        }

        if (!$tarjetasRechazadas.data('autoNumeric')) {
            $tarjetasRechazadas.autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
        }

        
        var serviciosRealizados = parseFloat($serviciosRealizados.autoNumeric('get')) || 0;
        var tarjetasRechazadas = parseFloat($tarjetasRechazadas.autoNumeric('get')) || 0;

        var incidentRate = serviciosRealizados > 0 ? (tarjetasRechazadas * 10) / serviciosRealizados : 0;
        
        $('#INCIDENTE_RATE_' + prefix + '_' + rowId).val(incidentRate.toFixed(2));

        calcularPromedioYDesviacionPre();
        calcularPromedioYDesviacion();

        var listaIndicadores = capturarDatosTabla();

        var nivel = evaluarNivelIndicador();

        $('#NIVEL_INDICADOR').text(nivel);

        enviarDatosAjax(listaIndicadores);
    });



    
    function calcularPromedioYDesviacion() {
        var total = 0;
        var values = [];
        var count = 0;

        $('#tblContenido input[id^="INCIDENTE_RATE_"]').each(function () {
            var value = parseFloat($(this).val()) || 0;
            total += value;
            values.push(value);
            count++;
        });

        var promedio = count > 0 ? total / count : 0;

        $('#PROMEDIO_INCIDENTE_RATE').val(promedio.toFixed(2));

        var sd = calcularDesviacionEstandar(values, promedio);

        $('#SD_INCIDENTE_RATE').val(sd.toFixed(2));

        // Calcula los valores de AVE_1SD, AVE_2SD y AVE_3SD
        var promedioVal = parseFloat($('#PROMEDIO_INCIDENTE_RATE').val()) || 0;
        var sdVal = parseFloat($('#SD_INCIDENTE_RATE').val()) || 0;

        var ave1SD = promedioVal + sdVal;
        $('#AVE_1SD').val(ave1SD.toFixed(2));

        var ave2SD = promedioVal + 2 * sdVal;
        $('#AVE_2SD').val(ave2SD.toFixed(2));

        var ave3SD = promedioVal + 3 * sdVal;
        $('#AVE_3SD').val(ave3SD.toFixed(2));
    }

    function calcularPromedioYDesviacionPre() {
        var total = 0;
        var values = [];
        var count = 0;

        $('#tblContenidoAnt input[id^="INCIDENTE_RATE_PRE_"]').each(function () {
            var value = parseFloat($(this).val()) || 0;
            total += value;
            values.push(value);
            count++;
        });

        var promedio = count > 0 ? total / count : 0;

        $('#PROMEDIO_INCIDENTE_RATE_PRE').val(promedio.toFixed(2));

        var sd = calcularDesviacionEstandar(values, promedio);

        $('#SD_INCIDENTE_RATE_PRE').val(sd.toFixed(2));

        // Calcula los valores de AVE_1SD_PRE, AVE_2SD_PRE y AVE_3SD_PRE
        var promedioVal = parseFloat($('#PROMEDIO_INCIDENTE_RATE_PRE').val()) || 0;
        var sdVal = parseFloat($('#SD_INCIDENTE_RATE_PRE').val()) || 0;

        var ave1SD = promedioVal + sdVal;
        $('#AVE_1SD_PRE').val(ave1SD.toFixed(2));

        var ave2SD = promedioVal + 2 * sdVal;
        $('#AVE_2SD_PRE').val(ave2SD.toFixed(2));

        var ave3SD = promedioVal + 3 * sdVal;
        $('#AVE_3SD_PRE').val(ave3SD.toFixed(2));

        var current_year = (90 / 100) * promedioVal

        $('#tblContenido tr').each(function () {
            $(this).find('input[id^="AVE_1SD_"]').val(ave1SD.toFixed(2));
            $(this).find('input[id^="AVE_2SD_"]').val(ave2SD.toFixed(2));
            $(this).find('input[id^="AVE_3SD_"]').val(ave3SD.toFixed(2));
            $(this).find('input[id^="TARGET_LINE_"]').val(current_year.toFixed(2));
        });

        $('#TARGET_LINE').val(current_year.toFixed(2));

    }

    function calcularDesviacionEstandar(values, promedio) {
        var sumatoria = 0;
        var count = values.length;

        for (var i = 0; i < count; i++) {
            sumatoria += Math.pow(values[i] - promedio, 2);
        }

        // Calcular la desviación estándar poblacional (DESVESTP)
        return count > 0 ? Math.sqrt(sumatoria / count) : 0;
    }

    function capturarDatosTabla() {

        var activeTab = $('#tabs .active a');
        var dataId = activeTab.data('id');

        var listaIndicadores = [];

        $('#tblContenidoAnt tr').each(function () {
            var row = $(this);

            // Obtener los valores de cada fila
            var idMes = row.find('input[id^="CANT_REALIZADOS_PRE_"]').attr('id')?.split('_')[3];
            if (idMes) {
                var cantRealizados = parseFloat(row.find('input[id^="CANT_REALIZADOS_PRE_"]').val()) || 0;
                var cantRechazados = parseFloat(row.find('input[id^="CANT_RECHAZADOS_PRE_"]').val()) || 0;
                var incidentRate = parseFloat(row.find('input[id^="INCIDENTE_RATE_PRE_"]').val()) || 0;

                // Crear objeto que coincide con la estructura de tu clase T_GEND_INDICADOR_ANIO_RBS
                var indicador = {
                    XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS_PRE").val(),
                    ID_INDICADOR_RBS: dataId,
                    ID_MES: idMes,
                    CANT_REALIZADOS: cantRealizados,
                    CANT_RECHAZADOS: cantRechazados,
                    INCIDENTE_RATE: incidentRate
                };

                // Añadir el objeto a la lista
                listaIndicadores.push(indicador);
            }
        });

        $('#tblContenido tr').each(function () {
            var row = $(this);

            // Obtener los valores de cada fila
            var idMes = row.find('input[id^="CANT_REALIZADOS_CUR_"]').attr('id')?.split('_')[3];
            if (idMes) {
                var cantRealizados = parseFloat(row.find('input[id^="CANT_REALIZADOS_CUR_"]').val()) || 0;
                var cantRechazados = parseFloat(row.find('input[id^="CANT_RECHAZADOS_CUR_"]').val()) || 0;
                var incidentRate = parseFloat(row.find('input[id^="INCIDENTE_RATE_CUR_"]').val()) || 0;

                // Crear objeto que coincide con la estructura de tu clase T_GEND_INDICADOR_ANIO_RBS
                var indicador = {
                    XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
                    ID_INDICADOR_RBS: dataId,
                    ID_MES: idMes,
                    CANT_REALIZADOS: cantRealizados,
                    CANT_RECHAZADOS: cantRechazados,
                    INCIDENTE_RATE: incidentRate
                };

                // Añadir el objeto a la lista
                listaIndicadores.push(indicador);
            }
        });

        return listaIndicadores;
    }

    // Definir la función para evaluar el nivel del indicador
    function evaluarNivelIndicador() {
        // Obtener los valores de las desviaciones estándar desde los inputs
        var ave1SD = parseFloat($('#AVE_1SD_PRE').val());
        var ave2SD = parseFloat($('#AVE_2SD_PRE').val());
        var ave3SD = parseFloat($('#AVE_3SD_PRE').val());

        // Inicializar un array para almacenar los valores de INCIDENTE_RATE_
        var incidentRateValues = [];

        // Recorremos los inputs de INCIDENTE_RATE_
        $('input[id^="INCIDENTE_RATE_CUR_"]').each(function () {
            var value = parseFloat($(this).val());
            if (!isNaN(value)) {
                incidentRateValues.push(value);
            }
        });

        console.log(incidentRateValues);
        // Inicializar nivel de indicador
        var nivel = 1;
        var consecutivos1 = 0;
        var consecutivos2 = 0;
        var consecutivos3 = 0;

        // Recorrer los valores de la columna "Incident Rate*"
        for (var i = 0; i < incidentRateValues.length; i++) {
            var incidentRateValue = incidentRateValues[i];
            console.log(incidentRateValue);

            if (incidentRateValue > ave1SD) {
                consecutivos1++;

                if (consecutivos1 === 3) {
                    nivel = 3; // Si hay 3 consecutivos mayores a ave1SD, pasa a nivel 3
                    break;     // Terminamos la evaluación ya que hemos alcanzado el nivel máximo
                } else if (consecutivos1 === 2) {
                    nivel = 2; // Si hay 2 consecutivos mayores a ave1SD, pasa a nivel 2
                } else if (consecutivos1 === 1) {
                    nivel = 2; // Si hay 1 consecutivos mayores a ave1SD, pasa a nivel 2
                }
            } else {
                consecutivos1 = 0; // Si el valor no supera ave1SD, reseteamos el contador
            }
            
            if (incidentRateValue > ave2SD) {
                consecutivos2++;

                if (consecutivos2 === 2) {
                    nivel = 3; // Si hay 2 consecutivos mayores a ave2SD, pasa a nivel 3
                    break;     // Terminamos la evaluación ya que hemos alcanzado el nivel máximo
                } else if (consecutivos2 === 1) {
                    nivel = 2; // Si hay 1 consecutivos mayores a ave2SD, pasa a nivel 2
                } 
            } else {
                consecutivos2 = 0; // Si el valor no supera ave2SD, reseteamos el contador
            }

            if (incidentRateValue > ave3SD) {
                consecutivos3++;
                if (consecutivos3 === 1) {
                    nivel = 3; // Si hay 1 consecutivos mayores a ave3SD, pasa a nivel 3
                    break;     // Terminamos la evaluación ya que hemos alcanzado el nivel máximo
                } 
            } else {
                consecutivos3 = 0; // Si el valor no supera ave2SD, reseteamos el contador
            }


        }


        // Retornar el nivel calculado
        return nivel;
    }


    function enviarDatosAjax(listaIndicadores) {


        var activeTab = $('#tabs .active a');
        var dataId = activeTab.data('id');

        var T_GENM_RESULT_INDICADOR_RBS = {
            XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val()
        }

        var l_Resutado = [];

        var Preceding_Result = {
            XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS_PRE").val(),
            ID_INDICADOR_RBS: dataId,
            PROMEDIO: $("#PROMEDIO_INCIDENTE_RATE_PRE").val(),
            DESVIACION: $("#SD_INCIDENTE_RATE_PRE").val(),
            AVE_1SD: $("#AVE_1SD_PRE").val(),
            AVE_2SD: $("#AVE_2SD_PRE").val(),
            AVE_3SD: $("#AVE_3SD_PRE").val(),
            TARGET_LINE: $("#PROMEDIO_INCIDENTE_RATE_PRE").val(),
            NIVEL: 0
        };

        l_Resutado.push(Preceding_Result);

        var Current_Result = {
            XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
            ID_INDICADOR_RBS: dataId,
            PROMEDIO: $("#PROMEDIO_INCIDENTE_RATE").val(),
            DESVIACION: $("#SD_INCIDENTE_RATE").val(),
            AVE_1SD: $("#AVE_1SD").val(),
            AVE_2SD: $("#AVE_2SD").val(),
            AVE_3SD: $("#AVE_3SD").val(),
            TARGET_LINE: $('#TARGET_LINE').val(),
            NIVEL: $('#NIVEL_INDICADOR').html()
        };

        l_Resutado.push(Current_Result);

        console.log(T_GENM_RESULT_INDICADOR_RBS);
        console.log(l_Resutado);
        console.log(listaIndicadores);


        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/BandejaRBS/SaveIndicador",
            contentType: "application/json",
            data: JSON.stringify({
                o_Data: T_GENM_RESULT_INDICADOR_RBS,
                listaResutado: l_Resutado,
                listaIndicadores: listaIndicadores
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    errorAddModelo("divError", "ulListaError", data.Errors);
                    desbloqObject();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });

    }
    
    $(document).on('mouseenter', '[data-toggle="tooltip"]', function () {        
        if (!$(this).data('bs.tooltip')) {
            $(this).tooltip({
                container: 'body',
                boundary: 'window',
                html: true,
                placement: 'left'
            }).tooltip('show'); 

            $('.tooltip-inner').css({
                'max-width': '600px',
            });
        }
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });

});


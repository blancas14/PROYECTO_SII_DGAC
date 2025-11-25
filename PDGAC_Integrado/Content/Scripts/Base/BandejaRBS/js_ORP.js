$(function () {

    $('[data-toggle="tooltip"]').tooltip({
        container: 'body',
        boundary: 'window',
        html: true
    });

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    $(".cmbListaORP").change(function () {

        var identi = $(this).attr("identificador");

        var cmbORP = $("#cmbListaResutado_" + identi + " option:selected").val();

        var dataPuntaje = $(this).find(':selected').attr('data-puntaje');
        var peso = parseFloat($("#PESO_" + identi).text().replace(',', '.'));

        
        var resultado;

        if (peso === '' || isNaN(peso) || typeof dataPuntaje === 'undefined') {
            resultado = 0;
        } else {
            peso = parseFloat(peso);
            resultado = dataPuntaje * peso;

            if (!Number.isInteger(resultado)) {
                resultado = resultado.toFixed(2);
            }
        }

        $("#PUNTAJE_X_PESO_" + identi).text(resultado);

        var count1 = 0;
        var count2 = 0;
        var count3 = 0;
        var countNA = 0;

        var totalPuntaje = 0;

        // Recorrer todos los selects con la clase 'cmbListaORP'
        $('.cmbListaORP').each(function () {
            var valorSeleccionado = $(this).find(':selected').text().trim();

            // Incrementar el contador correspondiente según el valor seleccionado
            if (valorSeleccionado === '1') {
                count1++;
            } else if (valorSeleccionado === '2') {
                count2++;
            } else if (valorSeleccionado === '3') {
                count3++;
            } else if (valorSeleccionado === 'N/A') {
                countNA++;
            }

            var identificador = $(this).attr("identificador");
            var puntajePeso = parseFloat($("#PUNTAJE_X_PESO_" + identificador).text());
            if (!isNaN(puntajePeso)) {
                totalPuntaje += puntajePeso;
            }
        });

        var totalSeleccionados = count1 + count2 + count3 + countNA;

        $("#countNivel1").text(count1);
        $("#countNivel2").text(count2);
        $("#countNivel3").text(count3);
        $("#countNA").text(countNA);
        $("#totalPreguntas").text(totalSeleccionados);

        $("#totalPuntaje").text(totalPuntaje.toFixed(2));

        var categoriaORP = "";

        $("#tblResultado tr").each(function () {
            var rangoI = parseFloat($(this).find("td:nth-child(2)").text().trim());
            var rangoF = parseFloat($(this).find("td:nth-child(3)").text().trim());
            var puntaje = $(this).find("td:nth-child(4)").text().trim();
            
            if (totalPuntaje >= rangoI && totalPuntaje <= rangoF) {
                categoriaORP = puntaje;
            }
        });
        
        // Mostrar la categoría ORP en la tabla
        $("#numeroCategoria").text(categoriaORP);
        
        saveComboGeneral();
        

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });

});


function saveComboGeneral() {

    /*var o_RBS = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val()
    };*/

    var o_RBS = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
        TOTAL_NIVEL_01: $("#countNivel1").text(),
        TOTAL_NIVEL_02: $("#countNivel2").text(),
        TOTAL_NIVEL_03: $("#countNivel3").text(),
        TOTAL_NIVEL_NA: $("#countNA").text(),
        TOTAL_PREGUNTA_NIVEL: $("#totalPreguntas").text(),
        PUNTAJE_TOTAL: $("#totalPuntaje").text(),
        NUM_CATEGORIA: $("#numeroCategoria").text()
    };
    console.log(o_RBS);

    var l_Contenido = [];
    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        

        var ident = $(this).attr("identificador");

        var dataContenido = {
            XID_ORP_NIVEL_RBS: $(element).find("#XID_ORP_NIVEL_RBS_" + ident).val(),
            ID_NIVEL_ORP_RBS: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            ID_ORP_RBS: $(element).find("#ID_ORP_RBS_" + ident).val(),
            PESO: $(element).find("#PESO_" + ident).text(),
            PUNTAJE_X_PESO: $(element).find("#PUNTAJE_X_PESO_" + ident).text(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val()
        }
        l_Contenido.push(dataContenido);


    });
    

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveORP",
        contentType: "application/json",
        data: JSON.stringify({
            o_RBS: o_RBS,
            l_Contenido: l_Contenido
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
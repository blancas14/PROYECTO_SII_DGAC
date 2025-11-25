$(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    $(".cmbListaIDE").change(function () {

        var identi = $(this).attr("identificador");

        var cmbORP = $("#cmbListaResutado_" + identi + " option:selected").val();

        var dataPuntaje = $(this).find(':selected').attr('data-puntaje');

        //console.log(dataPuntaje);

        if (dataPuntaje === '' || isNaN(dataPuntaje) || typeof dataPuntaje === 'undefined') {
            dataPuntaje = 0;
            $("#PUNTAJE_" + identi).text(dataPuntaje);
        } else {
            $("#PUNTAJE_" + identi).text(dataPuntaje);
        }
        

        var totalPuntaje = 0;
        $('.cmbListaIDE').each(function () {
            var valorSeleccionado = $(this).find(':selected').text().trim();

            
            var identificador = $(this).attr("identificador");
            var puntajePeso = parseInt($("#PUNTAJE_" + identificador).text());
            //console.log(puntajePeso);
            puntajePeso = isNaN(puntajePeso) ? 0 : puntajePeso;

            //console.log(puntajePeso);

            totalPuntaje += puntajePeso;
        });

        $("#totalPuntaje").text(totalPuntaje);

        var categoriaIDE = "";

        $("#tblLeyenda tr").each(function () {
            var rangoI = parseFloat($(this).find("td:nth-child(4)").text().trim());
            var rangoF = parseFloat($(this).find("td:nth-child(5)").text().trim());
            var letra = $(this).find("td:nth-child(3)").text().trim();

            if (totalPuntaje >= rangoI && totalPuntaje <= rangoF) {
                categoriaIDE = letra;
            }
        });
        
        $("#categoriaIdE").text(categoriaIDE);

        saveComboGeneral();
        

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });


});


function saveComboGeneral() {

    var o_RBS = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
        PUNTAJE_TOTAL_IDE: $("#totalPuntaje").text(),
        CATEGORIA_IDE: $("#categoriaIdE").text()
    };

    var l_Contenido = [];
    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            XID_IDE_CRITERIO_RBS: $(element).find("#XID_IDE_CRITERIO_RBS_" + ident).val(),
            ID_NIVEL_IDE_RBS: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            ID_CRITERIO_IDE_RBS: $(element).find("#ID_CRITERIO_IDE_RBS_" + ident).val(),
            PUNTAJE: $(element).find("#PUNTAJE_" + ident).text(),
        }
        l_Contenido.push(dataContenido);


    });


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveIDE",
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
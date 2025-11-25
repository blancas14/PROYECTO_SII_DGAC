$(function () {

    $("#ID_AERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#txtFechaI").css("width", "100%").kendoDatePicker();
    $("#txtFechaF").css("width", "100%").kendoDatePicker();

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        showPreview: false        
    });

    $(".kMaskedTextBox").css("width", "100%").kendoMaskedTextBox({
        mask: "00:00"
    }).on("change", function () {
        var valor = $(this).val();
        var partesHora = valor.split(":");

        if (partesHora.length === 2) {
            var horas = parseInt(partesHora[0], 10);
            var minutos = parseInt(partesHora[1], 10);

            if (isNaN(horas) || isNaN(minutos) || horas < 0 || horas > 23 || minutos < 0 || minutos > 59) {
                bootbox.alert("Ingrese una hora válida en formato UTC (00:00 a 23:59)");
                $(this).val("");
            }
        } else {
            bootbox.alert("Ingrese una hora válida en formato UTC (00:00 a 23:59)");
            $(this).val("");
        }
    });

    $("#btnSaveNotam").click(function () {

        if (valida()) {
            SaveNotam();
        }
        
    });


});

$(document).on("change", "#txtFechaI", function () {

    var fechaInicial = $("#txtFechaI").data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaF").data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);

});

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/Notam/DownloadAdjuntos?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}


function SaveNotam() {

    if (!valida()) {
        return;
    }

    var ids = [];

    $('#lista-archivos li').each(function () {
        var id = $(this).attr('id');
        if (id) {
            ids.push(id);
        }
    });

    var idsConcatenados = ids.join(',');

    var formData = new FormData();

    var o_Notam = {
        XID_NOTAM: $("#XID_NOTAM").val(),
        ID_AERODROMO: $.trim($("#ID_AERODROMO").data("kendoComboBox").value()),
        FECHA_INICIO: $("#txtFechaI").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        FECHA_FIN: $("#txtFechaF").data("kendoDatePicker").value(),
        HORA_FIN: $("#HORA_FIN").val(),
        COMENTARIO: $("#COMENTARIO").val(),
        ARCHIVO_LISTA: idsConcatenados
    };

    var o_Notam = JSON.stringify(o_Notam);
    formData.append("o_Datos_Notam", o_Notam);

    var totalArchivo = document.getElementById("file_archivo").files.length;
    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/Notam/SaveNotam',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                desbloqObject();
            } else {
                let mensajeTitulo = '';
                let mensajeTexto = '';
                console.log(data.dataCondicion);
                if (data.dataCondicion === 1) {
                    mensajeTitulo = '¡Registro exitoso!';
                    mensajeTexto = 'El NOTAM ha sido registrado correctamente con el siguiente código:';
                    codigoHTML = '<h3 class="text-primary"><strong>' + data.dataNumero + '</strong></h3>';
                } else if (data.dataCondicion === 0) {
                    mensajeTitulo = '¡Actualización exitosa!';
                    mensajeTexto = 'El NOTAM ha sido actualizado correctamente.';
                    codigoHTML = '';
                } else {
                    mensajeTitulo = 'Operación no realizada';
                    mensajeTexto = 'El NOTAM no ha sido procesado.';
                    codigoHTML = '';
                }

                bootbox.alert({
                    title: "Notam",
                    message: '<div class="text-center">' +
                        '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                        '<br /><br />' +
                        '<h2 class="text-success"><strong>' + mensajeTitulo + '</strong></h2>' +
                        '<h3><strong>' + mensajeTexto + '</strong></h3>' +
                        codigoHTML +
                        '</div>',
                    callback: function () {
                        window.location = "/Notam/Index";
                    }
                });


            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el aeropuerto" }] })
    }        
    if ($("#txtFechaI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaI").parents("span").addClass("valError");
        objData.push({ "txtFechaI": [{ ErrorMessage: "Debe ingresar una fecha inicio válida" }] })
    }
    if ($("#HORA_INICIO").val() == "") {
        flg = false;
        $("#HORA_INICIO").parents("span").addClass("valError");
        objData.push({ "HORA_INICIO": [{ ErrorMessage: "Debe ingresar una hora de inicio" }] })
    }
    if ($("#txtFechaF").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaF").parents("span").addClass("valError");
        objData.push({ "txtFechaF": [{ ErrorMessage: "Debe ingresar una fecha fin válida" }] })
    }
    if ($("#HORA_FIN").val() == "") {
        flg = false;
        $("#HORA_FIN").parents("span").addClass("valError");
        objData.push({ "HORA_FIN": [{ ErrorMessage: "Debe ingresar una hora de fin" }] })
    }
    if ($("#COMENTARIO").val() == "") {
        flg = false;
        $("#COMENTARIO").parents("span").addClass("valError");
        objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar un comentario" }] })
    }
    // Validar que la fecha fin no sea menor a la fecha inicio
    var fechaI = $("#txtFechaI").data("kendoDatePicker").value();
    var fechaF = $("#txtFechaF").data("kendoDatePicker").value();
    if (fechaI != null && fechaF != null && fechaI > fechaF) {
        flg = false;
        $("#txtFechaF").parents("span").addClass("valError");
        objData.push({ "txtFechaF": [{ ErrorMessage: "La fecha fin no puede ser menor que la fecha inicio." }] });
    }

    // Validar Archivos
    var archivos = document.getElementById("file_archivo").files;
    var extensionesPermitidas = ['pdf','png', 'jpg', 'jpeg'];
    var maxSizeMB = 5;
    var maxFiles = 5;

    if (archivos.length > 0) {
        if (archivos.length > maxFiles) {
            flg = false;
            objData.push({ "file_archivo": [{ ErrorMessage: "Solo se permite subir hasta 5 archivos." }] });
        } else {
            for (var i = 0; i < archivos.length; i++) {
                var archivo = archivos[i];
                var ext = archivo.name.split('.').pop().toLowerCase();
                var sizeMB = archivo.size / (1024 * 1024);

                if (!extensionesPermitidas.includes(ext)) {
                    flg = false;
                    objData.push({ "file_archivo": [{ ErrorMessage: "El archivo '" + archivo.name + "' tiene una extensión no permitida." }] });
                }

                if (sizeMB > maxSizeMB) {
                    flg = false;
                    objData.push({ "file_archivo": [{ ErrorMessage: "El archivo '" + archivo.name + "' supera el tamaño máximo de 5 MB." }] });
                }
            }
        }
    }


    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}

function eliminarArchivo(idx) {

    $('#' + idx).remove();
}
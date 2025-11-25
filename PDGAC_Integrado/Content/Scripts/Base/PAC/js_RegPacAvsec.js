$(function () {

    cargarDiscrepancia(1);

    
});

function cargarDiscrepancia(indice) {

    var index = $('#XID_OFICIO_INSPECCION').val();


    $.ajax({
        type: 'GET',
        url: '/PAC/MostrarDiscrepancia',
        datatype: "html",
        data: { Index: index, Indice: indice },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#hdnIndiceActual').val(indice);
            $('#divMostrarDiscrepancia').html(data);


            $('#file_archivo').fileinput({
                language: 'es',
                showUpload: false,
                //maxFileSize: 5242880,
                //maxFileCount: 5,
                showPreview: false,
                //browseLabel: '',
                //removeLabel: '',
                //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4']
            });

            var fecha_inspeccion = $("#FECHA_INSPECCION").val();
            
            $("#txtFechaI").css("width", "100%").kendoDatePicker();
            $("#txtFechaF").css("width", "100%").kendoDatePicker();

            var fechaPickerInicial = $("#txtFechaI").data("kendoDatePicker");
            fechaPickerInicial.min(fecha_inspeccion);

            var maxLength = 4000;
            $("#OBSERVACION").keyup(function () {
                var length = $(this).val().length;
                var length = maxLength - length;
                $('#charsPlan').text(length + ' caracteres restantes');
            });

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

}

function cargarSiguiente() {
    var actual = parseInt($('#hdnIndiceActual').val());
    cargarDiscrepancia(actual + 1);
}

function cargarAnterior() {
    var actual = parseInt($('#hdnIndiceActual').val());
    cargarDiscrepancia(actual - 1);
}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#OBSERVACION").val() == "") {
        flg = false;
        $("#OBSERVACION").parents("span").addClass("valError");
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar el plan de acción" }] })
    }
    if ($("#txtFechaI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaI").parents("span").addClass("valError");
        objData.push({ "txtFechaI": [{ ErrorMessage: "Debe ingresar una fecha inicio válida" }] })
    }
    if ($("#txtFechaF").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaF").parents("span").addClass("valError");
        objData.push({ "txtFechaF": [{ ErrorMessage: "Debe ingresar una fecha fin válida" }] })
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
    var extensionesPermitidas = ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4'];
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
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function guardarDiscrepancia(indice, flg_btn) {

    if (!valida()) {
        return;
    }

    var formData = new FormData();

    var T_GENM_PAC_DS = {
        XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
        INDICE: indice,
        FLG_ENVIAR: flg_btn
    }
    console.log(T_GENM_PAC_DS);

    var T_GEND_DISCREPANCIA_PAC_DS = {
        XID_DISCREPANCIA_PAC_DS: $("#XID_DISCREPANCIA_PAC_DS").val(),
        ID_DISCREPANCIA: $("#ID_DISCREPANCIA").val(),
        ID_INSPECCION: $("#ID_INSPECCION").val(),
        ID_TIPO_INSPECCION: $("#ID_TIPO_INSPECCION").val(),
        FECHA_INICIO: $("#txtFechaI").data("kendoDatePicker").value(),
        FECHA_FIN: $("#txtFechaF").data("kendoDatePicker").value(),
        OBSERVACION: $("#OBSERVACION").val()
    }
    console.log(T_GEND_DISCREPANCIA_PAC_DS);

    var o_T_GENM_PAC_DS = JSON.stringify(T_GENM_PAC_DS);
    var o_T_GEND_DISCREPANCIA_PAC_DS = JSON.stringify(T_GEND_DISCREPANCIA_PAC_DS);

    formData.append("o_Datos_PAC", o_T_GENM_PAC_DS);
    formData.append("o_Datos_Discrepancia_PAC", o_T_GEND_DISCREPANCIA_PAC_DS);

    var totalArchivo = document.getElementById("file_archivo").files.length;
    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PAC/SavePacDiscrepancia',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                if (data.envio) {
                    bootbox.alert({
                        message: "<b>" + data.mensaje + "</b>",
                        callback: function () {
                            window.location.href = "/PAC/IndexAvsec";
                        }
                    });
                } else {
                    if (flg_btn == 0) {
                        bootbox.alert({
                            message: "<b>" + data.mensaje + "</b>",
                            callback: function () {
                                cargarDiscrepancia(parseInt(data.indice) + 1);
                            }
                        });
                    } else {
                        bootbox.alert({
                            message: "<b>" + data.mensaje + "</b>"
                        });
                    }

                }


            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/PAC/DownloadAdjuntos?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}


function eliminarArchivo(idx) {

    console.log(idx);

    

    bootbox.confirm("¿Esta seguro que desea eliminar el archivo seleccionado?.", function (res) {
        if (res) {

            var o_Archivo = {
                ID_ARCHIVO_PAC_DS: idx
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PAC/BorrarArchivo',
                type: 'POST',
                data: JSON.stringify({
                    o_Archivo_PAC: o_Archivo
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {

                        $("#archivo-" + idx).remove();
                    }

                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    });
}

$(document).on("change", "#txtFechaI", function () {

    var fechaInicial = $("#txtFechaI").data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaF").data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);

});
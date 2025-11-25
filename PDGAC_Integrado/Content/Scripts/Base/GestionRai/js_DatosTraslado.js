$(function () {

    $('#file_solicitud').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 3,
        showPreview: false,
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'],
    });

    $("#ID_SITUACION_NOTIFICACION").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if (cmb.value() == 4) {
                    $("#divCt").hide();
                    $("#divPersona").hide();
                } else {
                    $("#divCt").show();
                    $("#divPersona").show();
                }
            }
        }
    });

    $("#ID_COORDINACION_TECNICA").kendoComboBox({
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
            else {

                if ($.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value()) != "" && $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/GestionRai/GetInspectorTrasladoRai',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_REPORTE_RAI").val()),
                            Id_CT: $.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {
                                l_Inspectores = data.data;

                                var html = '';
                                var inspectoresAgrupados = groupBy(l_Inspectores, 'DESC_HABILITACION');
                                console.log(inspectoresAgrupados);

                                Object.keys(inspectoresAgrupados).forEach(function (rap) {
                                    html += '<fieldset>';
                                    html += '<legend class="legenda2"><strong>' + rap + '</strong></legend>';


                                    inspectoresAgrupados[rap].forEach(function (inspector) {
                                        html += '<div class="checkbox">';
                                        html += '<label>';
                                        html += '<input type="checkbox" class="inspector-checkbox" id="inspector_' + inspector.ID_USUARIO + '" name="inspectores" value="' + inspector.ID_USUARIO + '" />';
                                        html += inspector.NOMBRE_INSPECTOR;
                                        html += '</label>';
                                        html += '</div>';
                                    });

                                    html += '</fieldset>';
                                    html += '<br />';
                                });

                                $('#inspectores-container').html(html);



                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }

            }
        }
    });


    $("#ID_USUARIO").kendoComboBox({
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

    $("#btnSaveMensaje").click(function () {

        if (valida()) {
            SaveEnviarRai();
            //if (validFileType()) {
            //    if (validCantFile()) {
            //        if (validSizeFile()) {
            //            SaveEnviarRai();
            //        }
            //    }
            //}
        }
    });

    $('#inspectores-container').on('change', '.inspector-checkbox', function () {
        $('.inspector-checkbox').not(this).prop('checked', false); // Desmarcar todos los demás checkboxes
    });

});

function groupBy(arr, key) {
    return arr.reduce(function (grouped, item) {
        var group = item[key];
        if (!grouped[group]) {
            grouped[group] = [];
        }
        grouped[group].push(item);
        return grouped;
    }, {});
}
function SaveEnviarRai() {

    var idx = 0;
    $('input[name*="inspectores"]').each(function () {
        if ($(this).is(':checked')) {

            idx = $(this).val();
            console.log(idx);

        }
    });

    var T_GEND_TRASLADAR_RAI = {
        XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
        ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val(),
        MENSAJE: $("#MENSAJE").val(),
        ID_USUARIO: idx
    }



    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/GestionRai/SaveEnviarRai',
        type: 'POST',
        data: JSON.stringify({ o_Rai: T_GEND_TRASLADAR_RAI }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
            } else {

                bootbox.alert({
                    message: "<b>SE TRASLADO EL SUCESO RAI</b>",
                    callback: function () {
                        window.location = "/CargaReportesRai/IndexTrasladar";
                    }
                })

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}

function valida() {

    $(".valError").removeClass("valError");
    $(".inspector-checkbox").removeClass("checkbox-error");
    var objData = [];

    var flg = true;
    const minimoSeleccionados = 1;

    if ($("#MENSAJE").val() == "") {
        flg = false;
        $("#MENSAJE").parents("span").addClass("valError");
        objData.push({ "MENSAJE": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }
    if ($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == null || $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_COORDINACION_TECNICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_COORDINACION_TECNICA": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    const seleccionados = $('.inspector-checkbox:checked').length;

    if (seleccionados < minimoSeleccionados) {
        flg = false;
        $('.inspector-checkbox').not(':checked').addClass("checkbox-error");
        objData.push({ "INSPECTORES": [{ ErrorMessage: `Debe seleccionar un inspector` }] });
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


function validFileType() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var allowedExtensions = ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt'];
    var files = document.getElementById("file_solicitud").files;

    for (var i = 0; i < files.length; i++) {
        var file = files[i];
        var fileExtension = file.name.split('.').pop().toLowerCase();

        if (allowedExtensions.indexOf(fileExtension) === -1) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " tiene una extensión no permitida." }] })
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


function validCantFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    console.log(totalFiles);

    if (totalFiles > 3) {
        flg = false;
        objData.push({ "file_solicitud": [{ ErrorMessage: "Ha excedido el límite de archivos permitidos (3)." }] })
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


function validSizeFile() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_solicitud").files.length;
    var maxSize = 5242880;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        if (file.size > maxSize) {
            flg = false;
            objData.push({ "file_solicitud": [{ ErrorMessage: "El archivo " + file.name + " excede el tamaño máximo permitido." }] })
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

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}
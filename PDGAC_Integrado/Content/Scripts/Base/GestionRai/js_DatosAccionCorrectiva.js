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
                /*
                if ($.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value()) != "" && $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/GestionRai/GetPersonalRai',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_CT: $.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {
                                l_Usuario = data.data;

                                var lObjeto = [];
                                var multiselect = $("#ID_USUARIO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                $.each(l_Usuario, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.FULLNAME_PERSONA_NATURAL
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_USUARIO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselectSuceso = $("#ID_USUARIO").data("kendoComboBox");
                    multiselectSuceso.setDataSource(lObjeto);
                    multiselectSuceso.value([]);
                }
                */




                if ($.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value()) != "" && $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/GestionRai/GetInspectorRai',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_DATOS_RAI").val()),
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
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        SaveArchivo();
                    }
                }
            }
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
function SaveArchivo() {

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var MENSAJE = $("#MENSAJE").val();
    var XID_DATOS_RAI = $("#XID_DATOS_RAI").val();
    var ID_SITUACION_NOTIFICACION = $("#ID_SITUACION_NOTIFICACION").val();
    var ID_COORDINACION_TECNICA = $("#ID_COORDINACION_TECNICA").val();
    //var ID_USUARIO = $("#ID_USUARIO").val();
    var IDENTIFICADOR = $("#IDENTIFICADOR").val();

    var idx = 0;
    $('input[name*="inspectores"]').each(function () {
        if ($(this).is(':checked')) {

            idx = $(this).val();
            console.log(idx);

        }
    });



    formData.append("MENSAJE", MENSAJE);
    formData.append("XID_DATOS_RAI", XID_DATOS_RAI);
    formData.append("ID_SITUACION_NOTIFICACION", ID_SITUACION_NOTIFICACION);
    formData.append("ID_COORDINACION_TECNICA", ID_COORDINACION_TECNICA);
    //formData.append("ID_USUARIO", ID_USUARIO);
    formData.append("ID_USUARIO", idx);
    formData.append("IDENTIFICADOR", IDENTIFICADOR);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }

    $.ajax({
        type: 'POST',
        url: '/GestionRai/SaveMensaje',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                desbloqObject();
                return;
            }

            bootbox.alert({
                title: "Notificación de Formalización",
                message: '<h4 class="text-center">' +
                    '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                    '<br /><br />' +
                    data.errores +
                    '</h4>',
                callback: function () {
                    $("#FLG_ENVIADO").val(data.flg_enviado);
                    $("#contenedor").modal('hide');
                    CargargridBandeja();
                    if (data.flg_situacion == 4) {
                        $("#btnAddMensaje").hide();
                    }
                    $("#FLG_MENSAJE").val(data.flg_mensaje);
                }
            });

            desbloqObject();


        }
    });

}
function valida() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#MENSAJE").val() == "") {
        flg = false;
        $("#MENSAJE").parents("span").addClass("valError");
        objData.push({ "MENSAJE": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }
    if ($("#ID_SITUACION_NOTIFICACION").data("kendoComboBox").value() == null || $("#ID_SITUACION_NOTIFICACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SITUACION_NOTIFICACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SITUACION_NOTIFICACION": [{ ErrorMessage: "Debe seleccionar la situación" }] })
    } else {
        if ($("#ID_SITUACION_NOTIFICACION").data("kendoComboBox").value() != 4) {

            if ($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == null || $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_COORDINACION_TECNICA_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_COORDINACION_TECNICA": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
            }
            if ($("#ID_USUARIO").data("kendoComboBox").value() == null || $("#ID_USUARIO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_USUARIO_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_USUARIO": [{ ErrorMessage: "Debe seleccionar la persona a derivar" }] })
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
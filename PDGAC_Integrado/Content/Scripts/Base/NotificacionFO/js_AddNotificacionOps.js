var l_Codigo_Suceso;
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
       
    $("#ID_PERSONA_JURIDICA").kendoComboBox({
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

                if ($.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/NotificacionFO/GetAnioSuceso',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            In_Id_Tipo_Suceso: $("#ID_TIPO_SUCESO_NO").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                l_Ano_Suceso = data.data;

                                var lObjeto = [];
                                var multiselect = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                                /*lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });*/
                                $.each(l_Ano_Suceso, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_ANO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_ANO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselectSuceso = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
                                multiselectSuceso.setDataSource(lObjeto);
                                multiselectSuceso.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselectSuceso = $("#ID_ANO").data("kendoComboBox");
                    multiselectSuceso.setDataSource(lObjeto);
                    multiselectSuceso.value([]);

                    var lObjeto = [];
                    var multiselectSuceso = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
                    multiselectSuceso.setDataSource(lObjeto);
                    multiselectSuceso.value([]);
                }


            }
        }
    });

    $("#ID_ANO").kendoComboBox({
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
                if ($.trim($("#ID_ANO").data("kendoComboBox").value()) != "" && $("#ID_ANO").data("kendoComboBox").value() != null)
                {                    
                    $.ajax({
                        datatype: 'json',
                        url: '/NotificacionFO/GetCodigoOps',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Id_Anio: $.trim($("#ID_ANO").data("kendoComboBox").text())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                l_Codigo_Suceso = data.data;
                                console.log(l_Codigo_Suceso);

                                var lObjeto = [];
                                var multiselect = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                /*lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });*/
                                $.each(l_Codigo_Suceso, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_SUCESO_NO,
                                        text: value.NUMERO_GENERADO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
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
                    var multiselectSuceso = $("#ID_CODIGO_SUCESO").data("kendoComboBox");
                    multiselectSuceso.setDataSource(lObjeto);
                    multiselectSuceso.value([]);
                }
                    
            }
        }
    });

    $("#ID_CODIGO_SUCESO").kendoComboBox({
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
                var selectedValue = cmb.value();
                //console.log(selectedValue);
                //console.log(l_Codigo_Suceso);

                var selectedSuceso = l_Codigo_Suceso.find(function (suceso) {
                    return suceso.ID_SUCESO_NO == selectedValue;
                });
                //console.log(selectedSuceso);

                if (selectedSuceso) {
                    $("#CORREO_1").val(selectedSuceso.CORREO_NOTIFICADOR_NO);
                    //console.log(selectedSuceso.CORREO_NOTIFICADOR_NO);
                }
            }
        }
    });

    $("#agregarCorreo").click(function () {
        var correoAdjunto = $("#CORREO_2").val().trim();
        if (validaEmail(correoAdjunto)) {
            if (!correoYaAgregado(correoAdjunto)) {
                $("#correoAdjuntoContainer").append("<div class='correo-item'>" + correoAdjunto + " <i class='eliminar-correo fa fa-times eliminar-icono-rojo'></i></div>");
                $("#CORREO_2").val('');
            } else {
                bootbox.alert("Este correo ya ha sido agregado");
            }
        }
        else {
            bootbox.alert("Debe ingresar un correo válido");
        }
    });


    $("#ID_SITUACION_FO").kendoComboBox({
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

    $("#btnSaveArchivo").click(function () {

        if (valida()) {
            if (validFileType()) {
                if (validCantFile()) {
                    if (validSizeFile()) {
                        saveNotificacion();
                    }
                }
            }            
        }

    });


});

$(document).on('click', '.eliminar-correo', function () {
    $(this).parent('.correo-item').remove();
});


function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}


function saveNotificacion() {

    var formData = new FormData();

    var totalPdf = document.getElementById("file_solicitud").files.length;

    var correosUnicos = {};
    var correo1 = $("#CORREO_1").val().trim();
    if (correo1) {
        correosUnicos[correo1] = true;
    }
    $("#correoAdjuntoContainer").children().each(function () {
        var correoAdjunto = $(this).text().trim();
        if (correoAdjunto) {
            correosUnicos[correoAdjunto] = true;
        }
    });
    
    var CORREO = Object.keys(correosUnicos).join(';');    
    var XID_BANDEJA_FO = $("#XID_BANDEJA_FO").val();
    var XID_NOTIFICACION_FO = $("#XID_NOTIFICACION_FO").val();
    var ID_SUCESO_NO = $("#ID_CODIGO_SUCESO").val();
    var ID_PERSONA_JURIDICA = $("#ID_PERSONA_JURIDICA").val();
    var ID_SITUACION_FO = $("#ID_SITUACION_FO").val();
    var DESCRIPCION = $("#DESCRIPCION").val();

    formData.append("XID_BANDEJA_FO", XID_BANDEJA_FO);
    formData.append("XID_NOTIFICACION_FO", XID_NOTIFICACION_FO);
    formData.append("ID_SUCESO_NO", ID_SUCESO_NO);
    formData.append("ID_PERSONA_JURIDICA", ID_PERSONA_JURIDICA);
    formData.append("ID_SITUACION_FO", ID_SITUACION_FO);
    formData.append("DESCRIPCION", DESCRIPCION);
    formData.append("CORREO", CORREO);

    for (var i = 0; i < totalPdf; i++) {
        var file = document.getElementById("file_solicitud").files[i];
        formData.append("file_solicitud", file);
    }


    $.ajax({
        type: 'POST',
        url: '/NotificacionFO/SaveNotificacionOps',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                desbloqObject();
            } else {   
                $("#contenedor").modal('hide');
                CargargridNotificacion();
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

    if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }
    if ($("#ID_ANO").data("kendoComboBox").value() == null || $("#ID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#ID_CODIGO_SUCESO").data("kendoComboBox").value() == null || $("#ID_CODIGO_SUCESO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CODIGO_SUCESO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CODIGO_SUCESO": [{ ErrorMessage: "Debe seleccionar el código" }] })
    }
    if ($("#CORREO_1").val() == "") {
        flg = false;
        $("#CORREO_1").parents("span").addClass("valError");
        objData.push({ "CORREO_1": [{ ErrorMessage: "Debe ingresar un correo" }] })
    } else {
        if (!validaEmail($("#CORREO_1").val())) {
            flg = false;
            $("#CORREO_1").parents("span").addClass("valError");
            objData.push({ "CORREO_1": [{ ErrorMessage: "Debe ingresar un correo válido" }] })
        }
    }
    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar un mensaje" }] })
    }
    if ($("#ID_SITUACION_FO").data("kendoComboBox").value() == null || $("#ID_SITUACION_FO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SITUACION_FO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SITUACION_FO": [{ ErrorMessage: "Debe seleccionar la situación" }] })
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


function validaEmail(email) {

    var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

function correoYaAgregado(correo) {
    
    var correosAgregados = false;
    $("#correoAdjuntoContainer div").each(function () {
    
        if ($(this).text().trim() === correo) {
            correosAgregados = true;
            return false;
        }
    });
    return correosAgregados;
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
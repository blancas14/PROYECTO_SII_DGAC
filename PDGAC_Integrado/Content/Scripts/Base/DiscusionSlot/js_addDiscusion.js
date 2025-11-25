var correosAgregados = [];
$(function () {

    $("#txtFechaInicioProg").css("width", "100%").kendoDatePicker();
    $("#txtFechaFinProg").css("width", "100%").kendoDatePicker();

    $("#txtFechaIniPlazo").css("width", "100%").kendoDatePicker();
    $("#txtFechaFinPlazo").css("width", "100%").kendoDatePicker();



    $("#ID_TEMPORADA_SLOT").kendoComboBox({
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
                $("#OCURRENCIA").val('');
                $("#NRO_VUELO").val('');

                if ($.trim($("#ID_TEMPORADA_SLOT").data("kendoComboBox").value()) != "" && $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetEmpresaAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#ID_TEMPORADA_SLOT").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {

                                var lista_Empresa = data.data;
                                                                
                                var lObjeto = [];
                                var multiselect = $("#ID_AERODROMO_OD").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#NRO_VUELO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Empresa, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_PERSONA_JURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#ID_PERSONA_JURIDICA").data("kendoComboBox");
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
                    var multiselect = $("#ID_PERSONA_JURIDICA").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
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
                $("#OCURRENCIA").val('');
                $("#NRO_VUELO").val('');

                if ($.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetAeropuertoAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#ID_TEMPORADA_SLOT").val(),
                            Id_Empresa: $("#ID_PERSONA_JURIDICA").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {

                                var lista_Aerodromo = data.data;

                                var lObjeto = [];
                                var multiselect = $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#NRO_VUELO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Aerodromo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_AERODROMO,
                                        text: value.IATA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#ID_AERODROMO_OD").data("kendoComboBox");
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
                    var multiselect = $("#ID_AERODROMO_OD").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#ID_AERODROMO_OD").kendoComboBox({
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
                $("#OCURRENCIA").val('');
                $("#NRO_VUELO").val('');

                if ($.trim($("#ID_AERODROMO_OD").data("kendoComboBox").value()) != "" && $("#ID_AERODROMO_OD").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetTipoOperacionAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#ID_TEMPORADA_SLOT").val(),
                            Id_Empresa: $("#ID_PERSONA_JURIDICA").val(),
                            Id_Aerodromo_Origen: $("#ID_AERODROMO_OD").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {

                                var lista_Tipo_Operacion = data.data;

                                var lObjeto = [];
                                var multiselect = $("#NRO_VUELO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Tipo_Operacion, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_TIPO_OPERA_SLOT,
                                        text: value.ABREVIATURA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox");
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
                    var multiselect = $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }

            }
        }
    });

    $("#ID_TIPO_OPERA_SLOT").kendoComboBox({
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
                $("#OCURRENCIA").val('');
                $("#NRO_VUELO").val('');

                if ($.trim($("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value()) != "" && $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetNroVueloAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#ID_TEMPORADA_SLOT").val(),
                            Id_Empresa: $("#ID_PERSONA_JURIDICA").val(),
                            Id_Aerodromo_Origen: $("#ID_AERODROMO_OD").val(),
                            Id_Tipo_Operacion: $("#ID_TIPO_OPERA_SLOT").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {

                                var lista_Nro_Vuelo = data.data;

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Nro_Vuelo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.NRO_VUELO,
                                        text: value.NRO_VUELO
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#NRO_VUELO").data("kendoComboBox");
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

                }
            }
        }
    });

    $("#NRO_VUELO").kendoComboBox({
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
                var idTemporada = $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value().trim();
                var idAerolinea = $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value().trim();
                var idDestino = $("#ID_AERODROMO_OD").data("kendoComboBox").value().trim();
                var idTipoOperacion = $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value().trim();
                var numeroVuelo = $("#NRO_VUELO").data("kendoComboBox").value().trim();

                if (!idTemporada || !idAerolinea || !idDestino || !idTipoOperacion || !numeroVuelo) {
                    $("#OCURRENCIA").val('');
                    return;
                }

                $.ajax({
                    url: '/DiscusionSlot/GetOcurrenciaFecha',
                    type: 'POST',
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    data: {
                        Id_Temporada: idTemporada,
                        Id_Aerolinea: idAerolinea,
                        Id_Destino: idDestino,
                        Id_Tipo_Operacion: idTipoOperacion,
                        In_Nro_Vuelo: numeroVuelo
                    },
                    success: function (result) {
                        
                        $("#OCURRENCIA").val(result.o_Discusion.OCURRENCIA + '-' + numeroVuelo);

                        var dpInicio = $("#txtFechaInicioProg").data("kendoDatePicker");
                        var dpFin = $("#txtFechaFinProg").data("kendoDatePicker");

                        dpInicio.value(result.o_Discusion.DESC_FECHA_INICIO_PROG);
                        dpInicio.min(result.o_Discusion.DESC_FECHA_INICIO_PROG);
                        dpInicio.max(result.o_Discusion.DESC_FECHA_FIN_PROG);

                        dpFin.value(result.o_Discusion.DESC_FECHA_FIN_PROG);
                        dpFin.min(result.o_Discusion.DESC_FECHA_INICIO_PROG);
                        dpFin.max(result.o_Discusion.DESC_FECHA_FIN_PROG);

                        //$("#txtFechaInicioProg").data("kendoDatePicker").value(result.o_Discusion.DESC_FECHA_INICIO_PROG);
                        //$("#txtFechaFinProg").data("kendoDatePicker").value(result.o_Discusion.DESC_FECHA_FIN_PROG);
                        desbloqObject();
                    },
                    error: function () {
                        desbloqObject();
                        bootbox.alert("Error al generar la ocurrencia");
                    }
                });
            }
        }
    });


    $("#ID_SITUACION_SLOT").kendoComboBox({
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

    

    
    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        showPreview: false        
    });

    $("#agregarCorreo").click(function () {
        var correoAdjunto = $("#CORREO").val().trim();
        if (validaEmail(correoAdjunto)) {
            if (!correoYaAgregado(correoAdjunto)) {
                $("#correoAdjuntoContainer").append(
                    "<div class='correo-item' data-correo='" + correoAdjunto + "'>" +
                    correoAdjunto + " <i class='eliminar-correo fa fa-times eliminar-icono-rojo'></i>" +
                    "</div>"
                );
                $("#CORREO").val('');
            } else {
                bootbox.alert("Este correo ya ha sido agregado");
            }
        }
        else {
            bootbox.alert("Debe ingresar un correo válido");
        }
    });

    $("#btnSaveDiscusion").click(function () {

        //if (valida()) {
        //    SaveDiscusion();
        //}
        SaveDiscusion();
    });


});

$(document).on("change", "#txtFechaInicioProg", function () {

    var fechaInicial = $("#txtFechaInicioProg").data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaFinProg").data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);

});

$(document).on("change", "#txtFechaIniPlazo", function () {

    var fechaInicial = $("#txtFechaIniPlazo").data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaFinPlazo").data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);

});

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/DiscusionSlot/DownloadAdjuntos?"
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


function SaveDiscusion() {

    if (!valida()) {
        return;
    }

    
    var formData = new FormData();

    var o_Discusion = {
        XID_DISCUSION_SLOT: $("#XID_DISCUSION_SLOT").val(),
        ID_AERODROMO_OD: $.trim($("#ID_AERODROMO_OD").data("kendoComboBox").value()),
        ID_TEMPORADA_SLOT: $.trim($("#ID_TEMPORADA_SLOT").data("kendoComboBox").value()),
        ID_PERSONA_JURIDICA: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()),
        ID_TIPO_OPERA_SLOT: $.trim($("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value()),
        OCURRENCIA: $("#OCURRENCIA").val(),
        NRO_VUELO: $.trim($("#NRO_VUELO").data("kendoComboBox").value()),
        COMENTARIO: $("#COMENTARIO").val(),
        ID_SITUACION_SLOT: $.trim($("#ID_SITUACION_SLOT").data("kendoComboBox").value()),
        FECHA_INICIO_PROG: $("#txtFechaInicioProg").data("kendoDatePicker").value(),
        FECHA_FIN_PROG: $("#txtFechaFinProg").data("kendoDatePicker").value(),
        FECHA_INICIO_PLAZO: $("#txtFechaIniPlazo").data("kendoDatePicker").value(), 
        FECHA_FIN_PLAZO: $("#txtFechaFinPlazo").data("kendoDatePicker").value()
    };

    var o_Discusion = JSON.stringify(o_Discusion);
    formData.append("o_Datos_Discusion", o_Discusion);

    var totalArchivo = document.getElementById("file_archivo").files.length;
    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DiscusionSlot/SaveDiscusion',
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
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.Errors);
                desbloqObject();
            } else {

                let mensajeTitulo = '';
                let mensajeTexto = '';
                
                if (data.dataCondicion === 1) {
                    mensajeTitulo = '¡Registro exitoso!';
                    mensajeTexto = 'La solicitud se ha registrado y notificado por correo con el siguiente código:';
                    codigoHTML = '<h3 class="text-primary"><strong>' + data.dataNumero + '</strong></h3>';
                } else if (data.dataCondicion === 0) {
                    mensajeTitulo = '¡Respuesta enviada!';
                    mensajeTexto = 'La respuesta se ha registrado correctamente. Se ha notificado al participante correspondiente.';
                    codigoHTML = '';
                } else {
                    mensajeTitulo = 'Operación no realizada';
                    mensajeTexto = 'El registro no ha sido procesado.';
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
                        window.location = "/DiscusionSlot/Index";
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
    $(".valError").removeClass("valErrorContainer");
    var objData = [];
    var flg = true;
       
    if ($("#ID_TEMPORADA_SLOT").data("kendoComboBox").value() == null || $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TEMPORADA_SLOT_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TEMPORADA_SLOT": [{ ErrorMessage: "Debe seleccionar la temporada" }] })
    }
    if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }
    if ($("#ID_AERODROMO_OD").data("kendoComboBox").value() == null || $("#ID_AERODROMO_OD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_OD_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_OD": [{ ErrorMessage: "Debe seleccionar el destino" }] })
    }
    if ($("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value() == null || $("#ID_TIPO_OPERA_SLOT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_OPERA_SLOT_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_OPERA_SLOT": [{ ErrorMessage: "Debe seleccionar el tipo de operación" }] })
    }
    if ($("#OCURRENCIA").val() == "") {
        flg = false;
        $("#OCURRENCIA").parents("span").addClass("valError");
        objData.push({ "OCURRENCIA": [{ ErrorMessage: "Debe ingresar una ocurrencia" }] })
    }
    if ($("#NRO_VUELO").data("kendoComboBox").value() == null || $("#NRO_VUELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="NRO_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "NRO_VUELO": [{ ErrorMessage: "Debe seleccionar el número de vuelo" }] })
    }
    if ($("#txtFechaInicioProg").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaInicioProg").parents("span").addClass("valError");
        objData.push({ "txtFechaInicioProg": [{ ErrorMessage: "Debe ingresar una fecha inicio de operación válida" }] })
    }
    if ($("#txtFechaFinProg").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFinProg").parents("span").addClass("valError");
        objData.push({ "txtFechaFinProg": [{ ErrorMessage: "Debe ingresar una fecha fin de operación válida" }] })
    }
    if ($("#COMENTARIO").val() == "") {
        flg = false;
        $("#COMENTARIO").parents("span").addClass("valError");
        objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar un comentario" }] })
    }
    if ($("#ID_SITUACION_SLOT").data("kendoComboBox").value() == null || $("#ID_SITUACION_SLOT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SITUACION_SLOT_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SITUACION_SLOT": [{ ErrorMessage: "Debe seleccionar la situación" }] })
    }
    if ($("#txtFechaIniPlazo").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIniPlazo").parents("span").addClass("valError");
        objData.push({ "txtFechaIniPlazo": [{ ErrorMessage: "Debe ingresar una fecha de registro válida" }] })
    }
    if ($("#txtFechaFinPlazo").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFinPlazo").parents("span").addClass("valError");
        objData.push({ "txtFechaFinPlazo": [{ ErrorMessage: "Debe ingresar una fecha de plazo válida" }] })
    }
    
        
    // Validar Archivos
    var archivos = document.getElementById("file_archivo").files;
    var extensionesPermitidas = ['pdf', 'jpg', 'jpeg', 'png'];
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
$(document).ready(function () {
    $("#rootwizard").bootstrapWizard({
        nextSelector: ".button-next",
        previousSelector: ".button-previous",
        onNext: function (tab, navigation, index) {
            if (index == 2) {
                var dataItemModelo = $("#XID_MODELO_RPAS").data("kendoComboBox").dataItem(
                    $("#XID_MODELO_RPAS").data("kendoComboBox").select());
                var objData = {
                    XID_MODELO_RPAS: (!dataItemModelo || dataItemModelo.XID_MODELO_RPAS === "") ? "" : $("#XID_MODELO_RPAS").val(),
                    MARCA: $("#MARCA").val(),
                    MODELO: $("#MODELO").val(),
                    NUMERO_SERIE: $("#NUMERO_SERIE").val(),
                    XURL_FOTO_AERONAVE: $("#XURL_FOTO_AERONAVE").val(),
                    XID_PAIS: $("#XID_PAIS").val(),
                    XID_TIPO_MOTOR_RPAS: $("#XID_TIPO_MOTOR_RPAS").val(),
                    CANT_MOTOR: $("#CANT_MOTOR").val(),
                    FRECUENCIA: $("#FRECUENCIA").val(),
                    PESO_MAX_DESPEGUE: $("#PESO_MAX_DESPEGUE").val(),
                    MIN_AUTONOMIA: $("#MIN_AUTONOMIA").val(),
                    NOM_MAN_OPERACION: $("#NOM_MAN_OPERACION").val(),
                    XURL_MAN_OPERACION: $("#XURL_MAN_OPERACION").val(),
                    FLG_PARACAIDAS: $('input[name="FLG_PARACAIDAS"]:checked').val(),
                    XURL_FOTO_PARACAIDAS: $("#XURL_FOTO_PARACAIDAS").val(),
                    FLG_CAMARA: $('input[name="FLG_CAMARA"]:checked').val(),
                    FLG_CONDICIONES: $('input[name="FLG_CONDICIONES"]').is(":checked")
                };

                console.log("objData: ", objData);

                var errors = [];

                if (!objData.MARCA || objData.MARCA.trim() === "") {
                    errors.push("El campo Marca es obligatorio.");
                } else if (objData.MARCA.length > 99) {
                    errors.push("El campo Marca no debe contener más de 99 caracteres.");
                }

                if (!objData.MODELO || objData.MODELO.trim() === "") {
                    errors.push("El campo Modelo es obligatorio.");
                } else if (objData.MODELO.length > 99) {
                    errors.push("El campo Modelo no debe contener más de 99 caracteres.");
                }

                if (!objData.NUMERO_SERIE || objData.NUMERO_SERIE.trim() === "") {
                    errors.push("El campo Número de serie es obligatorio.");
                } else if (!/^[a-z0-9]+$/i.test(objData.NUMERO_SERIE.trim())) {
                    errors.push("El campo Número de serie sólo puede contener letras y números.");
                }

                if (!objData.XURL_FOTO_AERONAVE || objData.XURL_FOTO_AERONAVE.trim() === "") {
                    errors.push("El campo Fotografía número de serie es obligatorio.");
                } else {
                    var file = $("#XURL_FOTO_AERONAVE")[0].files[0];
                    if (["png", "jpg"].indexOf(file.name.split('.').pop().toLowerCase()) == -1) {
                        errors.push("El campo Fotografía número de serie debe ser un archivo de tipo: jpg, png.");
                    } else if (file.size > 2000000) {
                        errors.push("El campo Fotografía número de serie no puede pasar los 2 MB.");
                    }
                }

                if (!objData.XID_PAIS || objData.XID_PAIS.trim() === "") {
                    errors.push("El campo País de fabricación es obligatorio.");
                }

                if (!objData.XID_TIPO_MOTOR_RPAS || objData.XID_TIPO_MOTOR_RPAS.trim() === "") {
                    errors.push("El campo Tipo de motores es obligatorio.");
                }

                if (!objData.CANT_MOTOR || objData.CANT_MOTOR.trim() === "") {
                    errors.push("El campo Cantidad de motores es obligatorio.");
                } else if (objData.CANT_MOTOR <= 0) {
                    errors.push("El campo Cantidad de motores debe ser mayor que 0.");
                }

                if (!objData.FRECUENCIA || objData.FRECUENCIA.trim() === "") {
                    errors.push("El campo Frecuencia de control (GHz) es obligatorio.");
                } else if (objData.FRECUENCIA <= 0) {
                    errors.push("El campo Frecuencia de control (GHz) debe ser mayor que 0.");
                }

                if (!objData.PESO_MAX_DESPEGUE || objData.PESO_MAX_DESPEGUE.trim() === "") {
                    errors.push("El campo Masa (peso) máxima de despegue (Kg) es obligatorio.");
                } else if (objData.PESO_MAX_DESPEGUE <= 0) {
                    errors.push("El campo Masa (peso) máxima de despegue (Kg) debe ser mayor que 0.");
                }

                if (!objData.MIN_AUTONOMIA || objData.MIN_AUTONOMIA.trim() === "") {
                    errors.push("El campo Autonomía (minutos) es obligatorio.");
                }

                //if (!objData.NOM_MAN_OPERACION || objData.NOM_MAN_OPERACION.trim() === "") {
                //    errors.push("El campo Manual de operación del RPAS es obligatorio.");
                //}

                if (!objData.XID_MODELO_RPAS) {
                    if (!objData.XURL_MAN_OPERACION || objData.XURL_MAN_OPERACION.trim() === "") {
                        errors.push("El campo Manual de operación del RPAS es obligatorio.");
                    } else {
                        var file = $("#XURL_MAN_OPERACION")[0].files[0];
                        if (file.name.split('.').pop().toLowerCase() != "pdf") {
                            errors.push("El campo Manual de operación del RPAS debe ser un archivo de tipo: pdf.");
                        } else if (file.size > 100000000) {
                            errors.push("El campo Manual de operación del RPAS no puede pasar los 100 MB.");
                        }
                    }
                }

                if (!objData.FLG_PARACAIDAS) {
                    errors.push("El campo Paracaídas de emergencia es obligatorio.");
                }

                if (objData.FLG_PARACAIDAS == 1) {
                    if (!objData.XURL_FOTO_PARACAIDAS || objData.XURL_FOTO_PARACAIDAS.trim() === "") {
                        errors.push("El campo Fotografía del Paracaídas es obligatorio.");
                    } else {
                        var file = $("#XURL_FOTO_PARACAIDAS")[0].files[0];
                        if (["png", "jpg"].indexOf(file.name.split('.').pop().toLowerCase()) == -1) {
                            errors.push("El campo Fotografía del Paracaídas debe ser un archivo de tipo: jpg, png.");
                        } else if (file.size > 2000000) {
                            errors.push("El campo Fotografía del Paracaídas no puede pasar los 2 MB.");
                        }
                    }
                }

                if (!objData.FLG_CAMARA) {
                    errors.push("El campo Cámara de video es obligatorio.");
                }

                if (!objData.FLG_CONDICIONES) {
                    errors.push("Debe aceptar la declaración jurada.");
                }

                if (errors.length > 0) {
                    var message = $("<ul>");
                    $.each(errors, function (index, value) {
                        var li = $("<li/>").text(value).appendTo(message);
                    });
                    bootbox.alert({
                        title: "No se puede grabar",
                        message: message,
                        buttons: {
                            ok: {
                                label: 'Aceptar',
                                className: 'btn-primary'
                            }
                        }
                    });
                    return false;
                }
            }

            var objData = {
                MARCA: $("#MARCA").val(),
                MODELO: $("#MODELO").val(),
                NUMERO_SERIE: $("#NUMERO_SERIE").val(),
                DIRECCION_EMPRESA: $("#DIRECCION_EMPRESA").val(),
                XURL_FOTO_AERONAVE: $("#XURL_FOTO_AERONAVE").val(),
                PAIS: $("#XID_PAIS option:selected").text(),
                TIPO_MOTOR_RPAS: $("#XID_TIPO_MOTOR_RPAS option:selected").text(),
                CANT_MOTOR: $("#CANT_MOTOR").val(),
                FRECUENCIA: $("#FRECUENCIA").val(),
                PESO_MAX_DESPEGUE: $("#PESO_MAX_DESPEGUE").val(),
                MIN_AUTONOMIA: $("#MIN_AUTONOMIA").val(),
                NOM_MAN_OPERACION: $("#NOM_MAN_OPERACION").val(),
                FLG_PARACAIDAS: $('input[name="FLG_PARACAIDAS"]:checked').val(),
                XURL_FOTO_PARACAIDAS: $("#XURL_FOTO_PARACAIDAS").val(),
                FLG_CAMARA: $('input[name="FLG_CAMARA"]:checked').val(),
                INFO_ADICIONAL: $("#INFO_ADICIONAL").val()
            };

            $("#pMarca").html(objData.MARCA);
            $("#pModelo").html(objData.MODELO);
            $("#pNumeroSerie").html(objData.NUMERO_SERIE);
            $("#pPais").html(objData.PAIS);
            $("#pTipoMotorRpas").html(objData.TIPO_MOTOR_RPAS);
            $("#pCantMotor").html(objData.CANT_MOTOR);
            $("#pFrecuencia").html(objData.FRECUENCIA);
            $("#pPesoMaxDespegue").html(objData.PESO_MAX_DESPEGUE);
            $("#pMinAutonomia").html(objData.MIN_AUTONOMIA);
            $("#pNomManOperacion").html(objData.NOM_MAN_OPERACION);
            $("#pFlgParacaidas").html(objData.FLG_PARACAIDAS == "1" ? "Sí" : "No");
            $("#pFlgCamara").html(objData.FLG_CAMARA == "1" ? "Sí" : "No");
            $("#pInfoAdicional").html(objData.INFO_ADICIONAL);
            if (objData.XURL_FOTO_AERONAVE) {
                const file = $("#XURL_FOTO_AERONAVE")[0].files[0];
                const reader = new FileReader();
                reader.onload = function (e) {
                    $("#imgFotoAeronave").attr("src", e.target.result);
                    $("#imgFotoAeronave").show();
                };
                reader.readAsDataURL(file);
            }
            if (objData.XURL_FOTO_PARACAIDAS) {
                const file = $("#XURL_FOTO_PARACAIDAS")[0].files[0];
                const reader = new FileReader();
                reader.onload = function (e) {
                    $("#imgFotoParacaidas").attr("src", e.target.result);
                    $("#divFotoParacaidas2").show();
                };
                reader.readAsDataURL(file);
            } else {
                $("#imgFotoParacaidas").attr("src", "");
                $("#divFotoParacaidas2").hide();
            }
        }
    });

    $("#XID_MARCA_RPAS").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MARCA_RPAS",
        change: function (e) {
            var dataItem = e.sender.dataItem(e.sender.select());
            console.log("XID_MARCA_RPAS > dataItem: ", dataItem);
            if (!dataItem) {
                var select = $("#XID_MODELO_RPAS").data("kendoComboBox");
                select.setDataSource([{ XID_MODELO_RPAS: "", DESCRIPCION: "" }]);
                select.value("");

                $("#XID_PAIS").data("kendoComboBox").value("");
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").value("");
                $("#CANT_MOTOR").data("kendoNumericTextBox").value(0);
                $("#FRECUENCIA").data("kendoNumericTextBox").value(0);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").value(0);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").value(0);
                $("#NOM_MAN_OPERACION").val("");

                $("#XID_PAIS").data("kendoComboBox").enable(true);
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").enable(true);
                $("#CANT_MOTOR").data("kendoNumericTextBox").enable(true);
                $("#FRECUENCIA").data("kendoNumericTextBox").enable(true);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").enable(true);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").enable(true);
                $("#NOM_MAN_OPERACION").removeClass("bg-white");
                $("#XURL_MAN_OPERACION").prop("disabled", true);
            } else {
                var objData = {
                    XID_MARCA_RPAS: dataItem.XID_MARCA_RPAS
                };
                $.ajax({
                    type: "GET",
                    dataType: "json",
                    url: "/TramiteRPAS/AjaxSelectModeloRpas",
                    data: objData,
                    beforeSend: function () {
                        $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: "none", background: "transparent" }, baseZ: 2000 });
                    },
                    success: function (data) {
                        data.unshift({ XID_MODELO_RPAS: "", DESCRIPCION: "" });
                        var select = $("#XID_MODELO_RPAS").data("kendoComboBox");
                        console.log("data: ", data);
                        select.setDataSource(data);
                        select.value("");

                        $("#XID_PAIS").data("kendoComboBox").enable(true);
                        $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").enable(true);
                        $("#CANT_MOTOR").data("kendoNumericTextBox").enable(true);
                        $("#FRECUENCIA").data("kendoNumericTextBox").enable(true);
                        $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").enable(true);
                        $("#MIN_AUTONOMIA").data("kendoNumericTextBox").enable(true);
                        $("#XURL_MAN_OPERACION").prop("disabled", false);

                        $("#XID_PAIS").data("kendoComboBox").value("");
                        $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").value("");
                        $("#CANT_MOTOR").data("kendoNumericTextBox").value(0);
                        $("#FRECUENCIA").data("kendoNumericTextBox").value(0);
                        $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").value(0);
                        $("#MIN_AUTONOMIA").data("kendoNumericTextBox").value(0);
                        $("#NOM_MAN_OPERACION").addClass("bg-white");
                        $("#NOM_MAN_OPERACION").val("");

                        $.unblockUI();
                    }
                });
            }
            $("#MARCA").val(this.text());
            $("#MODELO").val("");
        }
    });

    $("#XID_MODELO_RPAS").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MODELO_RPAS",
        change: function (e) {
            var dataItem = e.sender.dataItem(e.sender.select());
            console.log("XID_MODELO_RPAS > dataItem: ", dataItem);
            if (!dataItem || dataItem.XID_MODELO_RPAS === "") {
                $("#XID_PAIS").data("kendoComboBox").value("");
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").value("");
                $("#CANT_MOTOR").data("kendoNumericTextBox").value(0);
                $("#FRECUENCIA").data("kendoNumericTextBox").value(0);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").value(0);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").value(0);
                $("#NOM_MAN_OPERACION").val("");

                $("#XID_PAIS").data("kendoComboBox").enable(true);
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").enable(true);
                $("#CANT_MOTOR").data("kendoNumericTextBox").enable(true);
                $("#FRECUENCIA").data("kendoNumericTextBox").enable(true);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").enable(true);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").enable(true);
                $("#NOM_MAN_OPERACION").addClass("bg-white");
                $("#XURL_MAN_OPERACION").prop("disabled", false);
            } else {
                $("#XID_PAIS").data("kendoComboBox").value(dataItem.XID_PAIS);
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").value(dataItem.XID_TIPO_MOTOR_RPAS);
                $("#CANT_MOTOR").data("kendoNumericTextBox").value(dataItem.CANT_MOTOR);
                $("#FRECUENCIA").data("kendoNumericTextBox").value(dataItem.FRECUENCIA);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").value(dataItem.PESO_MAX_DESPEGUE);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").value(dataItem.MIN_AUTONOMIA);
                $("#NOM_MAN_OPERACION").val(dataItem.NOM_MAN_OPERACION);

                $("#XID_PAIS").data("kendoComboBox").enable(false);
                $("#XID_TIPO_MOTOR_RPAS").data("kendoDropDownList").enable(false);
                $("#CANT_MOTOR").data("kendoNumericTextBox").enable(false);
                $("#FRECUENCIA").data("kendoNumericTextBox").enable(false);
                $("#PESO_MAX_DESPEGUE").data("kendoNumericTextBox").enable(false);
                $("#MIN_AUTONOMIA").data("kendoNumericTextBox").enable(false);
                $("#NOM_MAN_OPERACION").removeClass("bg-white");
                $("#XURL_MAN_OPERACION").prop("disabled", true);
            }
            $("#MODELO").val(this.text());
        }
    });

    $("#XID_PAIS").kendoComboBox({
        filter: "startswith",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PAIS",
        change: function () {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_MOTOR_RPAS").kendoDropDownList();

    $('input[name="FLG_PARACAIDAS"]').change(function () {
        var flgParacaidas = $(this).filter(":checked").val();
        if (flgParacaidas === "1") {
            $("#divFotoParacaidas").show();
        } else {
            $("#divFotoParacaidas").hide();
            $("#txtFotoParacaidas").val("");
            $("#XURL_FOTO_PARACAIDAS").val("");
        }
    });

    $('[data-toggle="file"]').change(function (e) {
        var file = e.target.files[0];
        var target = $(this).data("target");
        if ($.isEmptyObject(file)) {
            $(target).val("");
        } else {
            $(target).val(file.name.split('\\').pop());
        }
    });

    $("#CANT_MOTOR").kendoNumericTextBox({
        format: "#",
        min: 0,
        decimals: 0,
        restrictDecimals: true
    });

    $("#FRECUENCIA").kendoNumericTextBox({
        format: "#.00 GHz",
        min: 0,
        decimals: 2
    });

    $("#PESO_MAX_DESPEGUE").kendoNumericTextBox({
        format: "#.000 Kg",
        min: 0,
        decimals: 3
    });

    $("#MIN_AUTONOMIA").kendoNumericTextBox({
        format: "# minutos",
        min: 0,
        decimals: 0,
        restrictDecimals: true
    });

    $("#btnCancelar").click(function (e) {
        e.preventDefault();
        closeIframe({ canceled: true });
    });

    $("#frmSaveTransaccionRPAS").submit(function (e) {
        e.preventDefault();
        var dataItemMarca = $("#XID_MARCA_RPAS").data("kendoComboBox").dataItem(
            $("#XID_MARCA_RPAS").data("kendoComboBox").select());
        var dataItemModelo = $("#XID_MODELO_RPAS").data("kendoComboBox").dataItem(
            $("#XID_MODELO_RPAS").data("kendoComboBox").select());
        var formData = new FormData();
        formData.append("XID_TRANSACCION_RPAS", $("#XID_TRANSACCION_RPAS").val());
        formData.append("XID_MARCA_RPAS", (!dataItemMarca || dataItemMarca.XID_MARCA_RPAS === "") ? "" : $("#XID_MARCA_RPAS").val());
        formData.append("XID_MODELO_RPAS", (!dataItemModelo || dataItemModelo.XID_MODELO_RPAS === "") ? "" : $("#XID_MODELO_RPAS").val(),);
        formData.append("MARCA", $("#MARCA").val().trim());
        formData.append("MODELO", $("#MODELO").val().trim());
        formData.append("NUMERO_SERIE", $("#NUMERO_SERIE").val().trim());
        formData.append("XURL_FOTO_AERONAVE", $("#XURL_FOTO_AERONAVE")[0].files[0]);
        formData.append("XID_PAIS", $("#XID_PAIS").val());
        formData.append("XID_TIPO_MOTOR_RPAS", $("#XID_TIPO_MOTOR_RPAS").val());
        formData.append("CANT_MOTOR", $("#CANT_MOTOR").val());
        formData.append("FRECUENCIA", $("#FRECUENCIA").val());
        formData.append("PESO_MAX_DESPEGUE", $("#PESO_MAX_DESPEGUE").val());
        formData.append("MIN_AUTONOMIA", $("#MIN_AUTONOMIA").val());
        formData.append("NOM_MAN_OPERACION", $("#NOM_MAN_OPERACION").val());
        formData.append("XURL_MAN_OPERACION", $("#XURL_MAN_OPERACION")[0].files[0]);
        formData.append("FLG_PARACAIDAS", $('input[name="FLG_PARACAIDAS"]:checked').val() == "1");
        formData.append("XURL_FOTO_PARACAIDAS", $("#XURL_FOTO_PARACAIDAS")[0].files[0]);
        formData.append("FLG_CAMARA", $('input[name="FLG_CAMARA"]:checked').val() == "1");
        formData.append("INFO_ADICIONAL", $("#INFO_ADICIONAL").val());
        formData.append("FLG_CONDICIONES", $('input[name="FLG_CONDICIONES"]').is(":checked"));

        for (var pair of formData.entries()) {
            console.log(pair[0] + ', ' + pair[1]);
        }

        bootbox.confirm({
            message: "¿Confirma que desea enviar el registro de su RPAS?",
            buttons: {
                confirm: {
                    label: 'Sí, confirmar',
                    className: 'btn-primary'
                },
                cancel: {
                    label: 'Cancelar',
                    className: 'btn-default'
                }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/TramiteRPAS/AjaxSaveTransaccionRPAS",
                        processData: false,
                        contentType: false,
                        data: formData,
                        beforeSend: function () {
                            $.blockUI({ message: '<p class="lead">Registrando la información, por favor espere un momento...</p>' });
                        },
                        success: function (data) {
                            $.unblockUI();
                            console.log("data = ", data);
                            if (!data.Rpta) {
                                var message = $("<ul>");
                                $.each(data.Errors, function (index, value) {
                                    var li = $("<li/>").text(value).appendTo(message);
                                });
                                bootbox.alert({
                                    title: "No se puede grabar",
                                    message: message,
                                    buttons: {
                                        ok: {
                                            label: 'Aceptar',
                                            className: 'btn-primary'
                                        }
                                    }
                                });
                            } else {
                                bootbox.alert({
                                    title: "Proceso Completado",
                                    message: "El Registro de la Aeronave Pilotada a distancia (RPA) ha sido creada correctamente.<br/>" +
                                        "Este formulario se cerrará, pero RECUERDE que debe COMPLETAR el registro de la solicitud en la plataforma MPV.<br/>" +
                                        "Recuerde que las notificaciones se le enviarán al correo registrado en la MPV: " + data.CORREO,
                                    buttons: {
                                        ok: {
                                            label: 'Aceptar',
                                            className: 'btn-primary'
                                        }
                                    },
                                    callback: function () {
                                        closeIframe({});
                                    }
                                });
                            }
                        }
                    });
                }
            }
        });
    });
});

function closeIframe(data) {
    data = $.extend({}, data, { action: "cerradoRpas" });
    const mpvWindow = window.parent ?? window.opener;

    const fallbackUrls = [
        URL_MPV,
        "http://localhost:44444/",
        "http://mtc-dvweb04/mpv/",
        "http://mtc-dvweb04/"
    ];

    $.each(fallbackUrls, function (index, value) {
        try {
            mpvWindow.postMessage(data, value);
        } catch (error) {
            console.log(error);
        }
    });
}
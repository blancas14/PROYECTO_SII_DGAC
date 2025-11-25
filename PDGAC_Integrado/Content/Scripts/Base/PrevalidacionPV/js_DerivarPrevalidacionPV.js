$(document).ready(function () {
    $("#XID_PV_AREA_EVALUACION_1").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PV_AREA_EVALUACION_1").data("kendoComboBox").value()) != "" && $("#XID_PV_AREA_EVALUACION_1").data("kendoComboBox").value() != null) {
                    var idAreaEvaluacion = $.trim($("#XID_PV_AREA_EVALUACION_1").data("kendoComboBox").value());
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/PrevalidacionPV/ListaColaboradores',
                        type: 'POST',
                        data: JSON.stringify({ idAreaEvaluacion: idAreaEvaluacion }),
                        beforeSend: function () {
                            var comboBox = $("#XID_PV_AUTOR_EVALUACION_1").data("kendoComboBox");
                            if (comboBox) {
                                comboBox.value('');
                                comboBox.dataSource.data([]);
                            }
                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Colaboradores;
                            //console.log(JsonResponse.l_Colaboradores);
                            console.log(data);
                            if (data.length == 0) {
                                $("#XID_PV_AUTOR_EVALUACION_1").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[LA LISTA DE COLABORADORES EN ESTA AREA SE ENCUENTRA VACIA, POR FAVOR ELIJA OTRA AREA]"
                                });
                            } else {
                                $("#XID_PV_AUTOR_EVALUACION_1").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[SELECCIONE]",
                                    dataTextField: "NOMBRE_EVALUADOR",
                                    dataValueField: "XID_PV_AUTOR_EVALUACION",
                                    dataSource: data
                                });
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });
                    console.log(idAreaEvaluacion);
                }
            }
        },
    });

    $("#XID_PV_AREA_EVALUACION_2").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PV_AREA_EVALUACION_2").data("kendoComboBox").value()) != "" && $("#XID_PV_AREA_EVALUACION_2").data("kendoComboBox").value() != null) {
                    var idAreaEvaluacion = $.trim($("#XID_PV_AREA_EVALUACION_2").data("kendoComboBox").value());
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/PrevalidacionPV/ListaColaboradores',
                        type: 'POST',
                        data: JSON.stringify({ idAreaEvaluacion: idAreaEvaluacion }),
                        beforeSend: function () {
                            var comboBox = $("#XID_PV_AUTOR_EVALUACION_2").data("kendoComboBox");
                            if (comboBox) {
                                comboBox.value('');
                                comboBox.dataSource.data([]);
                            }
                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Colaboradores;
                            //console.log(JsonResponse.l_Colaboradores);
                            console.log(data);
                            if (data.length == 0) {
                                $("#XID_PV_AUTOR_EVALUACION_2").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[LA LISTA DE COLABORADORES EN ESTA AREA SE ENCUENTRA VACIA, POR FAVOR ELIJA OTRA AREA]"
                                });
                            } else {
                                $("#XID_PV_AUTOR_EVALUACION_2").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[SELECCIONE]",
                                    dataTextField: "NOMBRE_EVALUADOR",
                                    dataValueField: "XID_PV_AUTOR_EVALUACION",
                                    dataSource: data
                                });
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });
                    console.log(idAreaEvaluacion);
                }
            }
        },
    });

    $("#XID_PV_AREA_EVALUACION_3").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PV_AREA_EVALUACION_3").data("kendoComboBox").value()) != "" && $("#XID_PV_AREA_EVALUACION_3").data("kendoComboBox").value() != null) {
                    var idAreaEvaluacion = $.trim($("#XID_PV_AREA_EVALUACION_3").data("kendoComboBox").value());
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/PrevalidacionPV/ListaColaboradores',
                        type: 'POST',
                        data: JSON.stringify({ idAreaEvaluacion: idAreaEvaluacion }),
                        beforeSend: function () {
                            var comboBox = $("#XID_PV_AUTOR_EVALUACION_3").data("kendoComboBox");
                            if (comboBox) {
                                comboBox.value('');
                                comboBox.dataSource.data([]);
                            }
                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_Colaboradores;
                            //console.log(JsonResponse.l_Colaboradores);
                            console.log(data);
                            if (data.length == 0) {
                                $("#XID_PV_AUTOR_EVALUACION_3").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[LA LISTA DE COLABORADORES EN ESTA AREA SE ENCUENTRA VACIA, POR FAVOR ELIJA OTRA AREA]"
                                });
                            } else {
                                $("#XID_PV_AUTOR_EVALUACION_3").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[SELECCIONE]",
                                    dataTextField: "NOMBRE_EVALUADOR",
                                    dataValueField: "XID_PV_AUTOR_EVALUACION",
                                    dataSource: data
                                });
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        //console.log("Request Failed: " + err);
                    });
                    console.log(idAreaEvaluacion);
                }
            }
        },
    });

    $("#XID_PV_AUTOR_EVALUACION_1").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_PV_AUTOR_EVALUACION_2").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_PV_AUTOR_EVALUACION_3").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    var maxLength = 950;
    $('#OBSERVACION_1').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObs1').text(length + ' caracteres restantes');
    });

    $('#OBSERVACION_2').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObs2').text(length + ' caracteres restantes');
    });

    $('#OBSERVACION_3').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObs3').text(length + ' caracteres restantes');
    });

    $("#docAdjunto1").click(function () {
        var nombreFile = $(this).data('nombre-file');
        var url = $(this).data('url') + '?FILE=' + encodeURIComponent(nombreFile);
        window.open(url);
    });
    $("#docAdjunto2").click(function () {
        var nombreFile = $(this).data('nombre-file');
        var url = $(this).data('url') + '?FILE=' + encodeURIComponent(nombreFile);
        window.open(url);
    });
    $("#docAdjunto3").click(function () {
        var nombreFile = $(this).data('nombre-file');
        var url = $(this).data('url') + '?FILE=' + encodeURIComponent(nombreFile);
        window.open(url);
    });
});

function validDatosDerivacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    /* var cont_checkbox = 0;*/

    if ($("#XID_PV_AREA_EVALUACION_1").val() == null || $("#XID_PV_AREA_EVALUACION_1").val() == "") {
        flg = false;
        $('[aria-owns="XID_PV_AREA_EVALUACION_1_listbox"]').parents("span").addClass("valError");
        console.log($('#XID_PV_PREVALIDAR_TIT_HAB').val());
        console.log($('#XID_PV_PREVALIDAR_OPSPECS').val());
        var errorMessage = (($('#XID_PV_PREVALIDAR_TIT_HAB').val() != "") || ($('#XID_PV_PREVALIDAR_OPSPECS').val() != "")) ? "Debe seleccionar el área de derivación." : ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar el área de derivación para el certificado de matrícula." : "Debe seleccionar el área de derivación para la licencia.";
        objData.push({ "XID_PV_AREA_EVALUACION_1": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#XID_PV_AUTOR_EVALUACION_1").val() == null || $("#XID_PV_AUTOR_EVALUACION_1").val() == "") {
        flg = false;
        $('[aria-owns="XID_PV_AUTOR_EVALUACION_1_listbox"]').parents("span").addClass("valError");
        var errorMessage = ($('#XID_PV_PREVALIDAR_TIT_HAB').val() != "" || $('#XID_PV_PREVALIDAR_OPSPECS').val() != "") ? "Debe seleccionar un colaborador." : ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar un colaborador para derivar el certificado de matrícula." : "Debe seleccionar un colaborador para derivar la licencia.";
        objData.push({ "XID_PV_AUTOR_EVALUACION_1": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#OBSERVACION_1").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#XID_PV_PREVALIDAR_TIT_HAB').val() != "" || $('#XID_PV_PREVALIDAR_OPSPECS').val() != "") ? "Debe ingresar una observación." : ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe ingresar una observación para derivar el certificado de matrícula." : "Debe ingresar una observación para derivar la licencia.";
        objData.push({ "OBSERVACION_1": [{ ErrorMessage: errorMessage }] })
    }
    if (($("#XID_PV_PREVALIDAR_AERONAVE").val() != null && $("#XID_PV_PREVALIDAR_AERONAVE").val() != "") || ($("#XID_PV_PREVALIDAR_TRIPU").val() != null && $("#XID_PV_PREVALIDAR_TRIPU").val() != "")) {
        if ($("#XID_PV_AREA_EVALUACION_2").val() == null || $("#XID_PV_AREA_EVALUACION_2").val() == "") {
            flg = false;
            $('[aria-owns="XID_PV_AREA_EVALUACION_2_listbox"]').parents("span").addClass("valError");
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar el área de derivación para el certificado de aeronavegabilidad." : "Debe seleccionar el área de derivación para el apto médico.";
            objData.push({ "XID_PV_AREA_EVALUACION_2": [{ ErrorMessage: errorMessage }] });
        }
        if ($("#XID_PV_AUTOR_EVALUACION_2").val() == null || $("#XID_PV_AUTOR_EVALUACION_2").val() == "") {
            flg = false;
            $('[aria-owns="XID_PV_AUTOR_EVALUACION_2_listbox"]').parents("span").addClass("valError");
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar un colaborador para derivar el certificado de aeronavegabilidad." : "Debe seleccionar un colaborador para derivar el apto médico.";
            objData.push({ "XID_PV_AUTOR_EVALUACION_2": [{ ErrorMessage: errorMessage }] });
        }
        if ($("#OBSERVACION_2").val().trim() == "") {
            flg = false;
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe ingresar una observación para derivar el certificado de aeronavegabilidad." : "Debe ingresar una observación para derivar el apto médico.";
            objData.push({ "OBSERVACION_2": [{ ErrorMessage: errorMessage }] })
        }
        if ($("#XID_PV_AREA_EVALUACION_3").val() == null || $("#XID_PV_AREA_EVALUACION_3").val() == "") {
            flg = false;
            $('[aria-owns="XID_PV_AREA_EVALUACION_3_listbox"]').parents("span").addClass("valError");
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar el área de derivación para el seguro de la aeronave." : "Debe seleccionar el área de derivación para la competencia lingüística.";
            objData.push({ "XID_PV_AREA_EVALUACION_3": [{ ErrorMessage: errorMessage }] });
        }
        if ($("#XID_PV_AUTOR_EVALUACION_3").val() == null || $("#XID_PV_AUTOR_EVALUACION_3").val() == "") {
            flg = false;
            $('[aria-owns="XID_PV_AUTOR_EVALUACION_3_listbox"]').parents("span").addClass("valError");
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe seleccionar un colaborador para derivar el seguro de la aeronave." : "Debe seleccionar un colaborador para derivar la competencia lingüística.";
            objData.push({ "XID_PV_AUTOR_EVALUACION_3": [{ ErrorMessage: errorMessage }] });
        }
        if ($("#OBSERVACION_3").val().trim() == "") {
            flg = false;
            var errorMessage = ($('#XID_PV_PREVALIDAR_AERONAVE').val() != "") ? "Debe ingresar una observación para derivar el seguro de la aeronave." : "Debe ingresar una observación para derivar la competencia lingüística.";
            objData.push({ "OBSERVACION_3": [{ ErrorMessage: errorMessage }] })
        }
    }
    if (flg) {
        $("#divErrorDerivacion").hide();
    }
    else {
        $("#divErrorDerivacion").html('<strong>No se puede derivar</strong><ul id="ulListaErrorDerivacion"></ul>');
        errorAddJS("divErrorDerivacion", "ulListaErrorDerivacion", objData)
    }
    return flg;
}

$("#btnSendDerivacion").bind("click", function () {
    if (validDatosDerivacion()) {
        bootbox.confirm("¿Está seguro de realizar la derivación?", function (result) {
            if (result) {
                var L_DERIVACION = [];
                var T_GENM_PV_DERIVACION_PREVALID = {
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA_SOLICITANTE").val().trim(),
                    XID_PV_AREA_EVALUACION: $("#XID_PV_AREA_EVALUACION_1").val().trim(),
                    XID_USUARIO_DESTINO: $("#XID_PV_AUTOR_EVALUACION_1").val().trim(),
                    XID_PV_CAT_PREVALI_TIPO_ADJ: $("#XID_PV_CAT_PREVALI_TIPO_ADJ_1").val().trim(),
                    TIPO_ADJUNTO_ESP: $("#TIPO_ADJUNTO_ESP_1").val().trim(),               
                    XID_PV_PREVALIDAR_FILE: $("#XID_PV_PREVALIDAR_FILE_1").val().trim(),
                    OBSERVACION_DERIVACION: $("#OBSERVACION_1").val().trim(),
                };
                L_DERIVACION.push(T_GENM_PV_DERIVACION_PREVALID);

                if (($("#XID_PV_PREVALIDAR_AERONAVE").val() != null && $("#XID_PV_PREVALIDAR_AERONAVE").val() != "") || ($("#XID_PV_PREVALIDAR_TRIPU").val() != null && $("#XID_PV_PREVALIDAR_TRIPU").val() != "")) {
                    T_GENM_PV_DERIVACION_PREVALID = {
                        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA_SOLICITANTE").val().trim(),
                        XID_PV_AREA_EVALUACION: $("#XID_PV_AREA_EVALUACION_2").val().trim(),
                        XID_USUARIO_DESTINO: $("#XID_PV_AUTOR_EVALUACION_2").val().trim(),
                        XID_PV_CAT_PREVALI_TIPO_ADJ: $("#XID_PV_CAT_PREVALI_TIPO_ADJ_2").val().trim(),
                        TIPO_ADJUNTO_ESP: $("#TIPO_ADJUNTO_ESP_2").val().trim(),
                        XID_PV_PREVALIDAR_FILE: $("#XID_PV_PREVALIDAR_FILE_2").val().trim(),
                        OBSERVACION_DERIVACION: $("#OBSERVACION_2").val().trim(),
                    };
                    L_DERIVACION.push(T_GENM_PV_DERIVACION_PREVALID);

                    T_GENM_PV_DERIVACION_PREVALID = {
                        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA_SOLICITANTE").val().trim(),
                        XID_PV_AREA_EVALUACION: $("#XID_PV_AREA_EVALUACION_3").val().trim(),
                        XID_USUARIO_DESTINO: $("#XID_PV_AUTOR_EVALUACION_3").val().trim(),
                        XID_PV_CAT_PREVALI_TIPO_ADJ: $("#XID_PV_CAT_PREVALI_TIPO_ADJ_3").val().trim(),
                        TIPO_ADJUNTO_ESP: $("#TIPO_ADJUNTO_ESP_3").val().trim(),
                        XID_PV_PREVALIDAR_FILE: $("#XID_PV_PREVALIDAR_FILE_3").val().trim(),
                        OBSERVACION_DERIVACION: $("#OBSERVACION_3").val().trim(),
                    };
                    L_DERIVACION.push(T_GENM_PV_DERIVACION_PREVALID);
                }

                console.log(L_DERIVACION);

                var BEPrevalidacionPV = {
                    o_GENM_PV_PREVALIDAR_TIT_HAB: { XID_PV_PREVALIDAR_TIT_HAB: $("#XID_PV_PREVALIDAR_TIT_HAB").val().trim() },
                    o_GENM_PV_PREVALIDAR_OPSPECS: { XID_PV_PREVALIDAR_OPSPECS: $("#XID_PV_PREVALIDAR_OPSPECS").val().trim() },
                    o_GENM_PV_PREVALIDAR_AERONAVE: { XID_PV_PREVALIDAR_AERONAVE: $("#XID_PV_PREVALIDAR_AERONAVE").val().trim() },
                    o_GENM_PV_PREVALIDAR_TRIPU: { XID_PV_PREVALIDAR_TRIPU: $("#XID_PV_PREVALIDAR_TRIPU").val().trim() },
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA_SOLICITANTE").val().trim(),
                    XID_USUARIO_SOLICITANTE: $("#XID_USUARIO_SOLICITANTE").val().trim(),                  
                    CATEGORIA: $("#CATEGORIA").val().trim(),
                    l_GENM_PV_DERIVACION_PREVALID: L_DERIVACION
                }

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/PrevalidacionPV/SaveDerivacionPrevalidacion',
                    type: 'POST',
                    data: JSON.stringify({
                        o_BEPrevalidacionPV: BEPrevalidacionPV,
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorDerivacion", "ulListaErrorDerivacion", data.errores);
                        } else {
                            bootbox.alert({
                                message: '<h4 class="text-center">Se ha derivado la documentación con éxito.</h4>',
                                callback: function () {
                                    bloquoteObject();
                                    window.location = "/PrevalidacionPV/Index";
                                }
                            });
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
});
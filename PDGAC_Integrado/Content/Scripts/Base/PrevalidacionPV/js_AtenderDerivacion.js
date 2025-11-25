$(document).ready(function () {
    $(window).load(function () {

    });

    var fecha = new Date();
    var anio = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $("#FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    $("#FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    $("#XID_PAIS_EMISION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_PV_PREVALIDAR_TIT_HAB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_PV_CAT_PREVALI_TIPO_ADJ").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_FABRICANTE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_MODELO_TIPO_AERONAVE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIPO_LICENCIA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_SITUACION_AERONAVE").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("input[name='FLG_ACTUALIZAR_DOCUMENTACION'][value='0']").prop('checked', true);
    bloquearDesbloquearDatos();

    $("input[name='FLG_ACTUALIZAR_DOCUMENTACION']").on("change", function () {
        bloquearDesbloquearDatos();
    });

    if ($("#FLG_ATENDIDO").val() == "true") {
        $(`#XID_PV_ESTADO_RESPUESTA, #OBSERVACION_RESPUESTA, #FLG_ACTUALIZAR_DOCUMENTACION`).prop("disabled", true);
    }

    $("#XID_PV_ESTADO_RESPUESTA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    var maxLength = 950;
    $('#OBSERVACION_RESPUESTA').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObs1').text(length + ' caracteres restantes');
    });

    $("#verDocumentacion").click(function () {
        var url = '';
        var nombreFile = $(this).data('nombre-file');
        if ($("#CATEGORIA").val() == "TITULO HABILITANTE") {
            url = $(this).attr('data-url1') + '?FILE=' + encodeURIComponent(nombreFile);
        }
        if ($("#CATEGORIA").val() == "ESPECIFICACIONES DE OPERACION") {
            url = $(this).attr('data-url2') + '?FILE=' + encodeURIComponent(nombreFile);
        }
        if ($("#CATEGORIA").val() == "INFORMACION DE LA FLOTA DE AERONAVES") {
            url = $(this).attr('data-url3') + '?FILE=' + encodeURIComponent(nombreFile);
        }
        if ($("#CATEGORIA").val() == "PERSONAL AERONAUTICO") {
            url = $(this).attr('data-url4') + '?FILE=' + encodeURIComponent(nombreFile);
        }
        window.open(url);
    });

    $("#btnRegistrarRespuesta").click(function () {
        if (ValidarDatos()) {
            var T_GENM_PV_DERIVACION_PREVALID = {
                XID_PV_DERIVACION_PREVALID: $("#XID_PV_DERIVACION_PREVALID").val().trim(),
                NOMBRE_RAZON_SOCIAL: $("#NOMBRE_RAZON_SOCIAL").val().trim(),
                CATEGORIA: $("#CATEGORIA").val().trim(),
                TIPO_ADJUNTO: $("#TIPO_ADJUNTO").val().trim(),
                XID_PV_ESTADO_PREVALIDACION: $("#XID_PV_ESTADO_RESPUESTA").data("kendoComboBox").value(),
                OBSERVACION_RESPUESTA: $("#OBSERVACION_RESPUESTA").val().trim(),
                FLG_ATENDIDO: $("#FLG_ATENDIDO").val().trim(),
                FLG_ACTUALIZAR_DOCUMENTACION: $("input[name=FLG_ACTUALIZAR_DOCUMENTACION]:checked").val(),
                XID_PV_PREVALIDAR_TIT_HAB: $("#XID_PV_PREVALIDAR_TIT_HAB").val() == undefined ? null : $("#XID_PV_PREVALIDAR_TIT_HAB").data("kendoComboBox").value(),
                XID_PAIS_EMISION: $("#XID_PAIS_EMISION").val() == undefined ? null : $("#XID_PAIS_EMISION").data("kendoComboBox").value(),
                XID_PV_CAT_PREVALI_TIPO_ADJ: $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == undefined ? null : $("#XID_PV_CAT_PREVALI_TIPO_ADJ").data("kendoComboBox").value(),
                CORRELATIVO: $("#CORRELATIVO").val() == undefined ? null : $("#CORRELATIVO").val().trim(),
                TIPO_OPERACION: $("#TIPO_OPERACION").val() == undefined ? null : $("#TIPO_OPERACION").val().trim(),  
                TIPO_AERONAVE: $("#TIPO_AERONAVE").val() == undefined ? null : $("#TIPO_AERONAVE").val().trim(), 
                MATRICULA: $("#MATRICULA").val() == undefined ? null : $("#MATRICULA").val().trim(), 
                AREA_OPERACION: $("#AREA_OPERACION").val() == undefined ? null : $("#AREA_OPERACION").val().trim(), 
                XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val() == undefined ? null : $("#XID_FABRICANTE_PA").data("kendoComboBox").value(),
                XID_MODELO_TIPO_AERONAVE_PA: $("#XID_MODELO_TIPO_AERONAVE_PA").val() == undefined ? null : $("#XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").value(),
                PESO_BASICO_VACIO: $("#PESO_BASICO_VACIO").val() == undefined ? null : $("#PESO_BASICO_VACIO").val().trim(), 
                XID_SITUACION_AERONAVE: $("#XID_SITUACION_AERONAVE").val() == undefined ? null : $("#XID_SITUACION_AERONAVE").data("kendoComboBox").value(),
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val() == undefined ? null : $("#XID_TIPO_LICENCIA").data("kendoComboBox").value(),
                NUMERO_LICENCIA: $("#NUMERO_LICENCIA").val() == undefined ? null : $("#NUMERO_LICENCIA").val().trim(), 
                NOMBRE: $("#NOMBRE").val() == undefined ? null : $("#NOMBRE").val().trim(),
                APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val() == undefined ? null : $("#APELLIDO_PATERNO").val().trim(),
                APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val() == undefined ? null : $("#APELLIDO_MATERNO").val().trim(),
                FECHA_EMISION: $("#FECHA_EMISION").val().trim(),
                FECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO").val().trim()
            }
            console.log(T_GENM_PV_DERIVACION_PREVALID);
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PrevalidacionPV/SaveRespuestaDerivacion',
                type: 'POST',
                data: JSON.stringify({ o_GENM_PV_DERIVACION_PREVALID: T_GENM_PV_DERIVACION_PREVALID }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorAtenderDerivacion", "ulListaErrorAtenderDerivacion", data.errores);
                    } else {
                        var mensaje;
                        if ($("#FLG_ATENDIDO").val() == "false") {
                            mensaje = "Se ha respondido la solicitud con éxito.";
                        }
                        else {
                            mensaje = "Se ha subsanado la solicitud con éxito.";
                        }
                        bootbox.alert({
                            message: '<h4 class="text-center">' + mensaje + '</h4>',
                            callback: function () {
                                bloquoteObject();
                                window.location = "/PrevalidacionPV/Bandeja";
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
});

function bloquearDesbloquearDatos() {
    var Desbloquear = $("input[name='FLG_ACTUALIZAR_DOCUMENTACION']:checked").val() === "1";
    if (Desbloquear) {
        if($("#CATEGORIA").val() == "TITULO HABILITANTE") {
            $(`#CORRELATIVO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(true);
            $("#XID_PV_CAT_PREVALI_TIPO_ADJ").data("kendoComboBox").enable(true);
        }
        if ($("#CATEGORIA").val() == "ESPECIFICACIONES DE OPERACION") {
            $(`#TIPO_OPERACION, #TIPO_AERONAVE, #AREA_OPERACION, #MATRICULA_AERONAVE, #FECHA_EMISION, #FECHA_VENCIMIENTO, #btnAgregarMatricula, #btnEliminarMatricula`).prop("disabled", false);
            $("#XID_PV_PREVALIDAR_TIT_HAB").data("kendoComboBox").enable(true);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(true);
            $("#XID_PV_CAT_PREVALI_TIPO_ADJ").data("kendoComboBox").enable(true);
        }
        if ($("#CATEGORIA").val() == "INFORMACION DE LA FLOTA DE AERONAVES") {
            //$(`#MATRICULA, #PESO_BASICO_VACIO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            $(`#FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            //$("#XID_FABRICANTE_PA").data("kendoComboBox").enable(true);
            //$("#XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable(true);
            $("#XID_SITUACION_AERONAVE").data("kendoComboBox").enable(true);
        }
        if ($("#CATEGORIA").val() == "PERSONAL AERONAUTICO") {
            //$(`#NUMERO_LICENCIA, #NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            $(`#FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            //$("#XID_PAIS_EMISION").data("kendoComboBox").enable(true);
            //$("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
        }
    } else {
        if ($("#CATEGORIA").val() == "TITULO HABILITANTE") {
            $(`#CORRELATIVO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", true);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(false);
            $("#XID_PV_CAT_PREVALI_TIPO_ADJ").data("kendoComboBox").enable(false);
        }
        if ($("#CATEGORIA").val() == "ESPECIFICACIONES DE OPERACION") {
            $(`#TIPO_OPERACION, #TIPO_AERONAVE, #AREA_OPERACION, #MATRICULA_AERONAVE, #MATRICULA, #FECHA_EMISION, #FECHA_VENCIMIENTO, #btnAgregarMatricula, #btnEliminarMatricula`).prop("disabled", true);
            $("#XID_PV_PREVALIDAR_TIT_HAB").data("kendoComboBox").enable(false);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(false);
            $("#XID_PV_CAT_PREVALI_TIPO_ADJ").data("kendoComboBox").enable(false);
        }
        if ($("#CATEGORIA").val() == "INFORMACION DE LA FLOTA DE AERONAVES") {
            $(`#MATRICULA, #PESO_BASICO_VACIO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", true);
            $("#XID_FABRICANTE_PA").data("kendoComboBox").enable(false);
            $("#XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable(false);
            $("#XID_SITUACION_AERONAVE").data("kendoComboBox").enable(false);
        }
        if ($("#CATEGORIA").val() == "PERSONAL AERONAUTICO") {
            $(`#NUMERO_LICENCIA, #NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", true);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(false);
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
        }
    }
}

function ValidarDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PV_ESTADO_RESPUESTA").val() == null || $("#XID_PV_ESTADO_RESPUESTA").val() == "") {
        flg = false;
        $('[aria-owns="XID_PV_ESTADO_RESPUESTA_listbox"]').parents("span").addClass("valError");
        var errorMessage = 'Debe ingresar un estado para la revisión.';
        objData.push({ "XID_PV_ESTADO_RESPUESTA": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#OBSERVACION_RESPUESTA").val().trim() == "") {
        flg = false;
        var errorMessage = 'Debe de ingresar una observación a la solicitud, ya sea favorable o no favorable.';
        objData.push({ "OBSERVACION_RESPUESTA": [{ ErrorMessage: errorMessage }] })
    }
    if ($("input[name='FLG_ACTUALIZAR_DOCUMENTACION']:checked").val() == "1") {
        if ($("#CATEGORIA").val() == "TITULO HABILITANTE") {
            if ($("#XID_PAIS_EMISION").val() == null || $("#XID_PAIS_EMISION").val() == "") {
                flg = false;
                $('[aria-owns="XID_PAIS_EMISION_listbox"]').parents("span").addClass("valError");
                var errorMessage = 'El campo país de emisión es obligatorio.';
                objData.push({ "XID_PAIS_EMISION": [{ ErrorMessage: errorMessage }] });
            }
            if ($("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == null || $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == "") {
                flg = false;
                $('[aria-owns="XID_PV_CAT_PREVALI_TIPO_ADJ_listbox"]').parents("span").addClass("valError");
                var errorMessage = 'El campo tipo de adjunto es obligatorio.';
                objData.push({ "XID_PV_CAT_PREVALI_TIPO_ADJ": [{ ErrorMessage: errorMessage }] });
            }
            if ($("#CORRELATIVO").val() == "") {
                flg = false;
                objData.push({ "CORRELATIVO": [{ ErrorMessage: "Debe ingresar el correlativo de la documentación adjunta." }] })
            }
        }
        if ($("#CATEGORIA").val() == "ESPECIFICACIONES DE OPERACION") {
            if ($("#XID_PV_PREVALIDAR_TIT_HAB").val() == null || $("#XID_PV_PREVALIDAR_TIT_HAB").val() == "") {
                flg = false;
                $('[aria-owns="XID_PV_PREVALIDAR_TIT_HAB_listbox"]').parents("span").addClass("valError");
                var errorMessage = 'El campo certificado asociado es obligatorio.';
                objData.push({ "XID_PV_PREVALIDAR_TIT_HAB": [{ ErrorMessage: errorMessage }] });
            }
            if ($("#XID_PAIS_EMISION").val() == null || $("#XID_PAIS_EMISION").val() == "") {
                flg = false;
                $('[aria-owns="XID_PAIS_EMISION_listbox"]').parents("span").addClass("valError");
                var errorMessage = 'El campo país de emisión es obligatorio.';
                objData.push({ "XID_PAIS_EMISION": [{ ErrorMessage: errorMessage }] });
            }
            if ($("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == null || $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == "") {
                flg = false;
                $('[aria-owns="XID_PV_CAT_PREVALI_TIPO_ADJ_listbox"]').parents("span").addClass("valError");
                var errorMessage = 'El campo tipo de adjunto es obligatorio.';
                objData.push({ "XID_PV_CAT_PREVALI_TIPO_ADJ": [{ ErrorMessage: errorMessage }] });
            }
            if ($("#TIPO_OPERACION").val().trim() == "") {
                flg = false;
                var errorMessage = 'Debe ingresar los tipos de operación.';
                objData.push({ "TIPO_OPERACION": [{ ErrorMessage: errorMessage }] })
            }
            if ($("#TIPO_AERONAVE").val().trim() == "") {
                flg = false;
                var errorMessage = 'Debe ingresar los tipos de aeronave.';
                objData.push({ "TIPO_AERONAVE": [{ ErrorMessage: errorMessage }] })
            }
            if ($("#MATRICULA").val().trim() == "") {
                flg = false;
                var errorMessage = 'Debe ingresar al menos una matrícula en la lista.';
                objData.push({ "MATRICULA": [{ ErrorMessage: errorMessage }] })
            }
            if ($("#AREA_OPERACION").val().trim() == "") {
                flg = false;
                var errorMessage = 'Debe ingresar las áreas de operación.'
                objData.push({ "AREA_OPERACION": [{ ErrorMessage: errorMessage }] })
            }
        }
        if ($("#CATEGORIA").val() == "INFORMACION DE LA FLOTA DE AERONAVES") {
            $(`#MATRICULA, #PESO_BASICO_VACIO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            $("#XID_FABRICANTE_PA").data("kendoComboBox").enable(true);
            $("#XID_MODELO_TIPO_AERONAVE_PA").data("kendoComboBox").enable(true);
        }
        if ($("#CATEGORIA").val() == "PERSONAL AERONAUTICO") {
            $(`#NUMERO_LICENCIA, #NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO, #FECHA_EMISION, #FECHA_VENCIMIENTO`).prop("disabled", false);
            $("#XID_PAIS_EMISION").data("kendoComboBox").enable(true);
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
        }      
    }
    if (flg) {
        $("#divErrorAtenderDerivacion").hide();
    }
    else {
        $("#divErrorAtenderDerivacion").html('<strong>No se puede derivar</strong><ul id="ulListaErrorAtenderDerivacion"></ul>');
        errorAddJS("divErrorAtenderDerivacion", "ulListaErrorAtenderDerivacion", objData)
    }
    return flg;
}

$("#btnAgregarMatricula").bind("click", function () {
    $("#divErrorMatricula").hide();
    var matriculaAeronave = $("#MATRICULA_AERONAVE").val().trim();
    var listaMatricula = [];

    if ($("#MATRICULA").val().trim() == "") {
        listaMatricula = [];
    }
    else {
        listaMatricula = $("#MATRICULA").val().trim().split(/\s+/);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PrevalidacionPV/AgregarMatriculaAeronave',
        type: 'POST',
        data: JSON.stringify({
            matricula: matriculaAeronave,
            l_matricula: listaMatricula,
            flg_ingles: $('#FLG_INGLES').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede realizar la acción" : "Cannot perform action";
                $("#divErrorMatricula").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorMatricula"></ul>');
                errorAddModelo("divErrorMatricula", "ulListaErrorMatricula", data.errores);
            } else {
                $("#MATRICULA").val(data.matricula.join(' '));
                $("#MATRICULA_AERONAVE").val('');
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
});

$("#btnEliminarMatricula").bind("click", function () {
    $("#divErrorMatricula").hide();
    var matriculaAeronave = $("#MATRICULA_AERONAVE").val().trim();
    var listaMatricula = [];

    if ($("#MATRICULA").val().trim() == "") {
        listaMatricula = [];
    }
    else {
        listaMatricula = $("#MATRICULA").val().trim().split(/\s+/);
        //listaMatricula = $("#MATRICULA").val().trim().split(' | ');
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PrevalidacionPV/EliminarMatriculaAeronave',
        type: 'POST',
        data: JSON.stringify({
            matricula: matriculaAeronave,
            l_matricula: listaMatricula,
            flg_ingles: $('#FLG_INGLES').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede realizar la acción" : "Cannot perform action";
                $("#divErrorMatricula").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorMatricula"></ul>');
                errorAddModelo("divErrorMatricula", "ulListaErrorMatricula", data.errores);
            } else {
                $("#MATRICULA").val(data.matricula.join(' '));
                $("#MATRICULA_AERONAVE").val('');
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
});
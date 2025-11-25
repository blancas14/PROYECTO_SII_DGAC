
$(document).ready(function () {
    //validarCoordinacionTecnica();
});

$(function () {

    $("#XFECHAINICIO").css("width", "100%").kendoDatePicker();
    $("#XFECHAFIN").css("width", "100%").kendoDatePicker();
    
    $("#XID_TIPO_ACTIVIDAD").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_INSPECTOR").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($.trim($("#XID_INSPECTOR").data("kendoComboBox").value()) != "" && $("#XID_INSPECTOR").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/OrdenInspeccion/datoCoordinacionTecnicaInspector',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        XID_INSPECTOR: $.trim($("#XID_INSPECTOR").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        $(".valError").removeClass("valError");

                        if (!data.rpta) {
                            errorAddModelo("divErrorOrdenInspeccion", "ulListaError", data.errores);
                        } else {
                            $("#divErrorOrdenInspeccion").hide();
                            var Coordinacion_Tecnica = data.result.Coordinacion_Tecnica;
                              
                            if (Coordinacion_Tecnica == "-") {
                                 
                                $("#lblDirector").show();
                                $("#lblDireccion").show();
                                $("#lblCoordinadocionTecnica").hide();
                                $("#lblCoordinador").hide();

                                $("#XID_DIRECTOR").val(data.result.Id_Director);
                                $("#XDIRECTOR").val(data.result.Director); 
                                $("#XID_DIRECCION").val(data.result.Id_Direccion);
                                $("#XDIRECCION").val(data.result.Direccion);

                                $("#XID_COORDINACION_TECNICA").val(data.result.Id_Coordinacion_Tecnica);
                                $("#XCOORDINACION_TECNICA").val(data.result.Coordinacion_Tecnica);
                                $("#XID_COORDINADOR_TECNICO").val(data.result.Id_Coordinador_Tecnico);
                                $("#XCOORDINADOR_TECNICO").val(data.result.Coordinador_Tecnico);

                            } else {
                                $("#lblCoordinadocionTecnica").show();
                                $("#lblCoordinador").show();
                                $("#lblDirector").hide();
                                $("#lblDireccion").hide();

                                $("#XID_COORDINACION_TECNICA").val(data.result.Id_Coordinacion_Tecnica);
                                $("#XCOORDINACION_TECNICA").val(data.result.Coordinacion_Tecnica); 
                                $("#XID_COORDINADOR_TECNICO").val(data.result.Id_Coordinador_Tecnico);
                                $("#XCOORDINADOR_TECNICO").val(data.result.Coordinador_Tecnico);

                                $("#XID_DIRECTOR").val(data.result.Id_Director);
                                $("#XDIRECTOR").val(data.result.Director);
                                $("#XID_DIRECCION").val(data.result.Id_Direccion);
                                $("#XDIRECCION").val(data.result.Direccion);

                            } 
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            }
            else {
                $("#XCOORDTECN_INSPECTOR").val('');
                $("#XCOORDINADOR").val('');
                $("#XDIRECTOR").val('');
                $("#XDIRECCION").val('');

                $("#lblDirector").hide();
                $("#lblDireccion").hide();
                $("#lblCoordinadocionTecnica").hide();
                $("#lblCoordinador").hide();
            }
        },
    });

    $("#XID_COMPANIA").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_PSJTERRESTRE").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_PSJAEREO").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_MOVILIDAD").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_MONEDA").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_VIATICO").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_ESTADO").css("width", "100%").kendoComboBox({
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
        },
    });

    $("#XID_ESTADO").data("kendoComboBox").value('1');
      
    $("#XID_TIPOINSPECCION").css("width", "100%").kendoComboBox({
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
        },
    });


});

  
$("#btnGuardarOrdenInspeccion").bind("click", function () {
     
    if (!validGeneral()) {
        return; 
    }

    var T_GEND_ORDEN_INSPECCION = {
        XCORRELATIVO: $("#XCORRELATIVO").val(),
        XID_ORDEN_INSPECCION: $("#XID_ORDEN_INSPECCION").val(),
        XID_TIPO_ACTIVIDAD: $("#XID_TIPO_ACTIVIDAD").data("kendoComboBox").value(),
        XID_INSPECTOR: $("#XID_INSPECTOR").data("kendoComboBox").value(),
        XINSPECTOR: $("#XID_INSPECTOR").data("kendoComboBox").text(),
        XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val(),
        XCOORDINACION_TECNICA: $("#XCOORDINACION_TECNICA").val(),
        XID_COORDINADOR_TECNICO: $("#XID_COORDINADOR_TECNICO").val(),
        XCOORDINADOR_TECNICO: $("#XCOORDINADOR_TECNICO").val(),
        XID_DIRECTOR: $("#XID_DIRECTOR").val(),
        XDIRECTOR: $("#XDIRECTOR").val(),
        XID_DIRECCION: $("#XID_DIRECCION").val(),
        XDIRECCION: $("#XDIRECCION").val(),
        XEVALUADO: $("#XEVALUADO").val(),
        XID_COMPANIA: $("#XID_COMPANIA").data("kendoComboBox").value(),
        XCOMPANIA: $("#XID_COMPANIA").data("kendoComboBox").text(),
        XMOTIVO: $("#XMOTIVO").val(),
        XFECHAINICIO: $("#XFECHAINICIO").val(),
        XFECHAFIN: $("#XFECHAFIN").val(),
        XLUGAR: $("#XLUGAR").val(),
        XCOMPROBANTE: $("#XCOMPROBANTE").val(),
        XID_MONEDA: $("#XID_MONEDA").data("kendoComboBox").value(),
        XID_VIATICO: $("#XID_VIATICO").data("kendoComboBox").value(),
        XID_PSJTERRESTRE: $("#XID_PSJTERRESTRE").data("kendoComboBox").value(),
        XID_PSJAEREO: $("#XID_PSJAEREO").data("kendoComboBox").value(),
        XID_MOVILIDAD: $("#XID_MOVILIDAD").data("kendoComboBox").value(),
        XID_ESTADO: $("#XID_ESTADO").data("kendoComboBox").value(),
        XID_TIPOINSPECCION: $("#XID_TIPOINSPECCION").data("kendoComboBox").value()
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/OrdenInspeccion/UpdateOrdenInspeccion',
        type: 'POST',
        data: JSON.stringify({ objOrdenInspeccionDS: T_GEND_ORDEN_INSPECCION }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) { 
            console.log(data);   
            if (!data.rpta) {
                errorAddModelo("divErrorOrdenInspeccion", "ulListaError", data.errores); 
            } else {
                $("#contenedor").modal('hide');
                CargarGridOrdenInspeccion();
                bootbox.alert("Se guardo con éxito la orden de inspección.");
            }

            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        return false;
    });

});

function validarCampoTexto(idCampo, nombreCampo, regex, minLength, maxLength, obligatorio = true, objData) {
    const valor = $(`#${idCampo}`).val().trim();

    if (obligatorio && valor === "") {
        objData.push({ [idCampo]: [{ ErrorMessage: `Debe ingresar el ${nombreCampo.toLowerCase()}.` }] });
        $(`#${idCampo}`).parents("span").addClass("valError");
        return false;
    }

    if (valor.length < minLength) {
        objData.push({ [idCampo]: [{ ErrorMessage: `El campo ${nombreCampo.toLowerCase()} debe tener al menos ${minLength} caracteres.` }] });
        $(`#${idCampo}`).parents("span").addClass("valError");
        return false;
    }

    if (valor.length > maxLength) {
        objData.push({ [idCampo]: [{ ErrorMessage: `El campo ${nombreCampo.toLowerCase()} no debe exceder ${maxLength} caracteres.` }] });
        $(`#${idCampo}`).parents("span").addClass("valError");
        return false;
    }
    console.log(valor, 'evaluado');
    if (!regex.test(valor)) {
        console.log(valor, 'evaluado entro');
        objData.push({ [idCampo]: [{ ErrorMessage: `El campo ${nombreCampo.toLowerCase()} contiene caracteres no permitidos.` }] });
        $(`#${idCampo}`).parents("span").addClass("valError");
        return false;
    }

    return true;
}

function validGeneral() {
    $(".valError").removeClass("valError");

    const regexTexto = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\/\-]+$/;
    const regexEvaluado = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$/;
    const regexMotivo = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$/;
    const regexLugar = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]+$/;
    const regexComprobante = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,\s\-/°:]*$/;

    const objData = [];
    let flg = true;

    // Validaciones select simples
    const selects = [
        { id: "XID_TIPO_ACTIVIDAD", label: "actividad" },
        { id: "XID_INSPECTOR", label: "inspector" },
        { id: "XID_COMPANIA", label: "compañía" },
        //{ id: "XID_MONEDA", label: "tipo de moneda" },
        //{ id: "XID_VIATICO", label: "viático" },
        //{ id: "XID_PSJTERRESTRE", label: "pasaje terrestre" },
        //{ id: "XID_PSJAEREO", label: "pasaje aéreo" },
        //{ id: "XID_MOVILIDAD", label: "movilidad" },
        { id: "XID_ESTADO", label: "estado" },
        { id: "XID_TIPOINSPECCION", label: "tipo de inspección" }
    ];

    selects.forEach(({ id, label }) => {
        if ($(`#${id} option:selected`).val() === "") {
            flg = false;
            $(`#${id}`).parents("span").addClass("valError");
            objData.push({ [id]: [{ ErrorMessage: `Debe seleccionar ${label}` }] });
        }
    });

    // Validaciones de campos de texto con condiciones
    if ($("#XCOORDINACION_TECNICA").val().trim() === "-") {
        if (!validarCampoTexto("XDIRECTOR", "Director", regexTexto, 1, 250, true, objData)) flg = false;
        if (!validarCampoTexto("XDIRECCION", "Dirección", regexTexto, 1, 250, true, objData)) flg = false;
    } else {
        if (!validarCampoTexto("XCOORDINACION_TECNICA", "Coordinación técnica", regexTexto, 1, 250, true, objData)) flg = false;
        if (!validarCampoTexto("XCOORDINADOR_TECNICO", "Coordinador técnico", regexTexto, 1, 250, true, objData)) flg = false;
    }

    // Validaciones de texto estándar
    if (!validarCampoTexto("XEVALUADO", "Evaluado", regexEvaluado, 0, 250, false, objData)) flg = false;
    if (!validarCampoTexto("XCOMPROBANTE", "Comprobante de pago", regexComprobante, 0, 250, false, objData)) flg = false;
    if (!validarCampoTexto("XLUGAR", "Lugar", regexLugar, 1, 200, true, objData)) flg = false;
    if (!validarCampoTexto("XMOTIVO", "Motivo", regexMotivo, 1, 1200, true, objData)) flg = false;

    // Validación de fechas Kendo
    if ($("#XFECHAINICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#XFECHAINICIO").parents("span").addClass("valError");
        objData.push({ "XFECHAINICIO": [{ ErrorMessage: "Debe ingresar una fecha de inicio válido." }] });
    }

    if ($("#XFECHAFIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#XFECHAFIN").parents("span").addClass("valError");
        objData.push({ "XFECHAFIN": [{ ErrorMessage: "Debe ingresar una fecha de fin válido." }] });
    }

    if (($("#XID_VIATICO").data("kendoComboBox").value() == "" || $("#XID_VIATICO").data("kendoComboBox").value() == "1") &&
        ($("#XID_PSJTERRESTRE").data("kendoComboBox").value() == "" || $("#XID_PSJTERRESTRE").data("kendoComboBox").value() == "1") &&
        ($("#XID_PSJAEREO").data("kendoComboBox").value() == "" || $("#XID_PSJAEREO").data("kendoComboBox").value() == "1") &&
        ($("#XID_MOVILIDAD").data("kendoComboBox").value() == "" || $("#XID_MOVILIDAD").data("kendoComboBox").value() == "1")
    ) {
        if (!($("#XID_MONEDA").data("kendoComboBox").value() == null || $("#XID_MONEDA").data("kendoComboBox").value() == "")) {
            flg = false;
            $("#XID_MONEDA").parents("span").addClass("valError");
            objData.push({ "XID_MONEDA": [{ ErrorMessage: "No debe ingresar un tipo de moneda si no se ingresan valores de viático, pasajes o movilidad." }] })
        }

    } else {

        if (($("#XID_MONEDA").data("kendoComboBox").value() == null || $("#XID_MONEDA").data("kendoComboBox").value() == "")) {
            flg = false;
            $("#XID_MONEDA").parents("span").addClass("valError");
            objData.push({ "XID_MONEDA": [{ ErrorMessage: "Debe ingresar una moneda válida." }] })

        }
    }

    // Mostrar errores si los hay
    if (!flg) {
        $("#divErrorOrdenInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divErrorOrdenInspeccion", "ulListaError", objData);
        $("#divErrorOrdenInspeccion").show();
    } else {
        $("#divErrorOrdenInspeccion").hide();
    }

    return flg;
}
$(document).ready(function () {
    CargarDatosKendoUi();

    if ($("#XID_EVALUACION_LIC").val().trim() == "") {
        $("#FECHA_ACTUALIZACION").val('');
        $("#FECHA_VENCIMIENTO").val('');
        $("#FECHA_PRORROGA").val('');
        $("#FECHA_PROX_EVALUACION").val('');
        $("#Prorroga").hide();
    }
});

function CargarDatosKendoUi() {
        
    $("#XID_TIPO_EVALUACION_LIC").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            $("#FECHA_PROX_EVALUACION").data("kendoDatePicker").value(null);
            $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(null);
            $("#FECHA_VENCIMIENTO").data("kendoDatePicker").enable(true);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value()) != "" && $("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value() != null) {
                    changeTipoEvaluacion($.trim($("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value()));
                }
            }
        },
    });
    
    $("#FECHA_EXPEDICION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_ACTUALIZACION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_VENCIMIENTO").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_PRORROGA").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_PROX_EVALUACION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker({
        change: function () {
            var XID_VENCIMIENTO_LICENCIA = $("#XID_VENCIMIENTO_LICENCIA").val();
            var XID_TIPO_EVALUACION_LIC = $("#XID_TIPO_EVALUACION_LIC").val();
            var FLG_PERIODO_VENCIMIENTO = $("#FLG_PERIODO_VENCIMIENTO").val();
            var PERIODO_VENCIMIENTO = $("#PERIODO_VENCIMIENTO").val();

            var FECHA_PROX_EVALUACION = this.value();
            var FECHA_VENCIMIENTO = "";
            
            try {
                if (isTrue(FLG_PERIODO_VENCIMIENTO) && XID_VENCIMIENTO_LICENCIA == XID_TIPO_EVALUACION_LIC) {

                    FECHA_VENCIMIENTO = FECHA_PROX_EVALUACION.addMonths(PERIODO_VENCIMIENTO);

                    //$("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(kendo.toString(FECHA_VENCIMIENTO.setToLastDateInMonth(), 'd'));
                }

                $.each(periodos, function (idx, obj) {
                    if (obj.key == XID_TIPO_EVALUACION_LIC) {
                        console.log(XID_TIPO_EVALUACION_LIC);
                        if (obj.label == -1) {
                            console.log(obj.label);
                            $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(null);
                            $("#FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);
                        } else {
                            FECHA_VENCIMIENTO = FECHA_PROX_EVALUACION.addMonths(obj.label * 12);
                            console.log(obj.label * 12);
                            console.log(FECHA_VENCIMIENTO);
                        }
                    }
                });
            } catch (e) {
                console.log("error");
                console.log(e);
            }

            if (FECHA_VENCIMIENTO) {
                $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(kendo.toString(FECHA_VENCIMIENTO.setToLastDateInMonth(), 'd'));
            }
        }
    });
}

$("#btnRegistrarEvaluacion").bind("click", function () {

    if (validDatosEvaluacion()) {

        var T_GENM_EVALUACION = {
            ID_EVALUACION_LIC: 0,
            XID_TIPO_EVALUACION_LIC: $("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value(),
            XID_LICENCIA: $("#XID_LICENCIA").val().trim(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val().trim(),
            FECHA_EXPEDICION: $("#FECHA_EXPEDICION").data("kendoDatePicker").value(),//$("#FECHA_EXPEDICION").data("kendoDatePicker").value(),
            FECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(),
            FECHA_PRORROGA: $("#FECHA_PRORROGA").data("kendoDatePicker").value(),
            FECHA_PROX_EVALUACION: $("#FECHA_PROX_EVALUACION").data("kendoDatePicker").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_EVALUACION_LIC: $("#XID_EVALUACION_LIC").val().trim()

        }

        console.log(T_GENM_EVALUACION);


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/LicenciaHabilitacion/SaveEvaluacion',
            type: 'POST',
            data: JSON.stringify({ objEvaluacion: T_GENM_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEvaluacion", "ulListaErrorEvaluacion", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                    $("body").find("#gridLicencias").data('kendoGrid').refresh();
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

function validDatosEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    var fecha_evaluacion = $("#FECHA_PROX_EVALUACION").val();  //fecha_evaluacion
    var fecha_vencimiento = $("#FECHA_VENCIMIENTO").val();  //fecha_vencimiento

    if ($("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value() == null || $("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_EVALUACION_LIC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_EVALUACION_LIC": [{ ErrorMessage: "Debe seleccionar el tipo de Evaluación" }] })

    }

    //if (isDate($("#FECHA_EXPEDICION").val()) == false) {
    //    flg = false;
    //    $("#FECHA_EXPEDICION").parents("span").addClass("valError");
    //    objData.push({ "FECHA_EXPEDICION": [{ ErrorMessage: "Debe ingresar una fecha de expedición válida" }] })
    //}

    var valida_fechas = validate_fechaMayorQue(fecha_evaluacion, fecha_vencimiento);

    if (valida_fechas == 0) {
        flg = false;
        $("#FECHA_PROX_EVALUACION").parents("span").addClass("valError");
        $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_PROX_EVALUACION": [{ ErrorMessage: "La Fecha de Evaluación debe ser menor a la Fecha de Vencimiento o Póxima Evaluación" }] })
    }

    //if ($("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value() != null || $("#XID_TIPO_EVALUACION_LIC").data("kendoComboBox").value() != "") {
        
    //    if ($("#XFLG_PRORROGA").val() == "1") {
    //        var fecha_evaluacion = $("#FECHA_PRORROGA").val();
    //        var valida_fechas_prorroga = validate_fechaMayorQue(fecha_evaluacion, fecha_vencimiento);

    //        if (valida_fechas_prorroga == 0) {
    //            flg = false;
    //            $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
    //            $("#FECHA_PRORROGA").parents("span").addClass("valError");
    //            objData.push({ "FECHA_PRORROGA": [{ ErrorMessage: "La Fecha de Vencimiento o Próxima Evaluación debe ser menor a la Fecha de Vencimiento de Prórroga de Evaluación" }] })
    //        }
    //    }

    //}

    if (flg) {
        $("#divErrorEvaluacion").hide();
    }
    else {
        $("#divErrorEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEvaluacion"></ul>');
        errorAddJS("divErrorEvaluacion", "ulListaErrorEvaluacion", objData)
    }

    return flg;
}

function changeTipoEvaluacion(xId) {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/LicenciaHabilitacion/EncontrarProrroga',
        type: 'POST',
        data: JSON.stringify({ objIdTipoEvaluacion: xId }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorEvaluacion", "ulListaErrorEvaluacion", data.errores);
            } else {
                $("#XFLG_PRORROGA").val(data.XFLG_PRORROGA);
                console.log($("#XFLG_PRORROGA").val());
                if (data.XFLG_PRORROGA == "1") {
                    $("#Prorroga").show();
                    $("#FECHA_PRORROGA").val('');
                    $("#FECHA_PRORROGA").data("kendoDatePicker").value('');
                } else {
                    $("#Prorroga").hide();
                    $("#FECHA_PRORROGA").val('')
                    $("#FECHA_PRORROGA").data("kendoDatePicker").value('');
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
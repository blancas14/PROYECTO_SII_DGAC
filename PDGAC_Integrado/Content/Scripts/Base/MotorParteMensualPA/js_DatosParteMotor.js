$(document).ready(function () {


    $("#CICLO_FECHA_TURM").kendoDatePicker();
    $("#CICLO_FECHA_TURM").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#HORA_FECHA_TURM").kendoDatePicker();
    $("#HORA_FECHA_TURM").kendoMaskedTextBox({
        mask: "00/00/0000"
    });
    /*
    $("#FECHA_INFORMACION_PARTE").kendoDatePicker();
    $("#FECHA_INFORMACION_PARTE").kendoMaskedTextBox({
        mask: "00/00/0000"
    });
    */

    $("#XTIPO_SITUACION_PARTE").kendoComboBox({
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

    $("#XID_MES").kendoComboBox({
        placeholder: "[MES]",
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


    $("#XID_ANO").kendoComboBox({
        placeholder: "[AÑO]",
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


    disabledDivInicialParteMotor();

    calculoHoraMotor();
    //calculoLimiteMotor();
    calculoCicloMotor();
    //calculoLimiteCicloMotor();

    $("#HORA_TOTAL_ANTERIOR_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_TOTAL_ANTERIOR_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $("#HORA_MES_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_MES_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $("#HORA_ACUMULADO_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_ACUMULADO_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $("#HORA_LIMITE_OH_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_LIMITE_OH_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $("#HORA_ULTIMO_OH_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_ULTIMO_OH_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });
    $("#HORA_OPERACION_HORA").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#HORA_OPERACION_MINUTO").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });

    $("#CICLO_TOTAL_ANTERIOR").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#CICLO_HORA_MES").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });    
    $("#CICLO_TOTAL_ACUMULADO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#CICLO_LIMITE_OH").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#CICLO_ULTIMO_OH").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#CICLO_OPERACION").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $(".evaltotalhora").blur(function () {
        fnTotalHora('HORA_TOTAL_ANTERIOR_HORA', 'HORA_TOTAL_ANTERIOR_MINUTO', 'HORA_MES_HORA', 'HORA_MES_MINUTO', 'HORA_ACUMULADO_HORA', 'HORA_ACUMULADO_MINUTO');
    });

    /*
    $("#HORA_MES_HORA").blur(function () {
        EvaluaDisponibilidad();
    });

    $("#HORA_MES_MINUTO").blur(function () {
        EvaluaDisponibilidad();
    });
   
    
    $("#CICLO_HORA_MES").blur(function () {

        var CICLO_LIMITE_OH = $("#CICLO_LIMITE_OH").val();

        if (Number(CICLO_LIMITE_OH) <= 0) {
            fnTotalCiclo('CICLO_TOTAL_ANTERIOR', 'CICLO_HORA_MES', 'CICLO_TOTAL_ACUMULADO');
        }
        else
        {
            EvaluaDisponibilidadCiclo();

            //evalua disponibilidad
            var CICLO_OPERACION = $("#CICLO_OPERACION").val();
            if (Number(CICLO_OPERACION) < 0) {

                var XCICLO_HORA_MES = $("#XCICLO_HORA_MES").val();
                console.log(XCICLO_HORA_MES);
                $("#CICLO_HORA_MES").val(XCICLO_HORA_MES);
                EvaluaDisponibilidadCiclo();
                bootbox.alert("El <b>Ciclo del Mes</b> no debe superar la <b>Disponibilidad para Operar</b>");

            }
        }

        
    });
    */


    $("#HORA_LIMITE_OH_HORA").blur(function (e) {
        if (Number($("#HORA_ULTIMO_OH_HORA").val()) == Number($("#HORA_LIMITE_OH_HORA").val())) {
            if (Number($("#HORA_LIMITE_OH_MINUTO").val()) < Number($("#HORA_ULTIMO_OH_MINUTO").val())) {
                bootbox.alert("El Limite Overh. (Min) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Min) de la Aeronave");
                $("#HORA_ULTIMO_OH_MINUTO").val(0);
            }
        }
        if (Number($("#HORA_LIMITE_OH_HORA").val()) < Number($("#HORA_ULTIMO_OH_HORA").val())) {
            bootbox.alert("El Limite Overh. (Hora) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Hora) de la Aeronave");
            $("#HORA_ULTIMO_OH_HORA").val(0);
        }
    });

    $("#HORA_ULTIMO_OH_HORA").blur(function (e) {
        if (Number($("#HORA_ULTIMO_OH_HORA").val()) == Number($("#HORA_LIMITE_OH_HORA").val())) {
            if (Number($("#HORA_LIMITE_OH_MINUTO").val()) < Number($("#HORA_ULTIMO_OH_MINUTO").val())) {
                bootbox.alert("El Limite Overh. (Min) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Min) de la Aeronave");
                $("#HORA_ULTIMO_OH_MINUTO").val(0);
            }
        }
        if (Number($("#HORA_LIMITE_OH_HORA").val()) < Number($("#HORA_ULTIMO_OH_HORA").val())) {
            bootbox.alert("El Limite Overh. (Hora) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Hora) de la Aeronave");
            $("#HORA_ULTIMO_OH_HORA").val(0);
        }
    });


    $("#HORA_ULTIMO_OH_MINUTO").blur(function (e) {
        if (Number($("#HORA_ULTIMO_OH_HORA").val()) == Number($("#HORA_LIMITE_OH_HORA").val())) {
            if (Number($("#HORA_LIMITE_OH_MINUTO").val()) < Number($("#HORA_ULTIMO_OH_MINUTO").val())) {
                bootbox.alert("El Limite Overh. (Min) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Min) de la Aeronave");
                $("#HORA_ULTIMO_OH_MINUTO").val(0);
            }
        }
    });

    $("#HORA_LIMITE_OH_MINUTO").blur(function (e) {
        if (Number($("#HORA_ULTIMO_OH_HORA").val()) == Number($("#HORA_LIMITE_OH_HORA").val())) {
            if (Number($("#HORA_LIMITE_OH_MINUTO").val()) < Number($("#HORA_ULTIMO_OH_MINUTO").val())) {
                bootbox.alert("El Limite Overh. (Min) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Min) de la Aeronave");
                $("#HORA_ULTIMO_OH_MINUTO").val(0);
            }
        }
    });

    $(".evalaeronavehora").blur(function () {
        fnRemanenteHora('HORA_LIMITE_OH_HORA', 'HORA_LIMITE_OH_MINUTO', 'HORA_ULTIMO_OH_HORA', 'HORA_ULTIMO_OH_MINUTO', 'HORA_OPERACION_HORA', 'HORA_OPERACION_MINUTO');
    });

    
    $(".evaltotalciclo").blur(function () {
        fnTotalCiclo('CICLO_TOTAL_ANTERIOR', 'CICLO_HORA_MES', 'CICLO_TOTAL_ACUMULADO');
    });
    
    
    $("#CICLO_LIMITE_OH").blur(function (e) {
        if (Number($("#CICLO_LIMITE_OH").val()) < Number($("#CICLO_ULTIMO_OH").val())) {
            bootbox.alert("El Límite Overh.(Ciclo) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Ciclo) de la Aeronave");
            $("#CICLO_ULTIMO_OH").val(0);
        }
    });
    
    $("#CICLO_ULTIMO_OH").blur(function (e) {
        if (Number($("#CICLO_LIMITE_OH").val()) < Number($("#CICLO_ULTIMO_OH").val())) {
            bootbox.alert("El Límite Overh.(Ciclo) de la Aeronave no puede ser menor que el Desde Ult. Overhaul (Ciclo) de la Aeronave");
            $("#CICLO_ULTIMO_OH").val(0);
        }
    });
    
    $(".evalaeronaveciclo").blur(function () {
        fnRemanenteCiclo('CICLO_LIMITE_OH', 'CICLO_ULTIMO_OH', 'CICLO_OPERACION');
    });

    var data = $("#XPARTE_MOTOR_PA").val();

    if (data.length > 1) {
        disabledDivPartemotor();
        $("#btnRegistroParteMensualMotor2").attr("disabled", true);
        $("#XFLG_EDITAR_PMDA").val('1');
    }
    else {
        $("#XFLG_EDITAR_PMDA").val('0');
    }



    $("#btnRegistroParteMensualMotor").click(function () {
        if (validParteMotor()) {


            var message = "Se procederá a registrar:<br><h2 class='text-primary'>" + $("#HORA_MES_HORA").val() + " Hrs. " + $("#HORA_MES_MINUTO").val() + " Min.</h2><br>";

            bootbox.confirm(message + " al parte mensual del motor con N° Serie <b>" + $("#txtMotSerie").val() + "</b><br>¿Esta seguro de continuar con el proceso de registro del parte mensual?", function (result) {
                if (result) {

                    var objConforAjax = [];

                    var dataParteMotor = {
                        XMOTOR_AERONAVE_PA: $("#XMOTOR_AERONAVE_PA").val(),
                        XAERONAVE_PA: $("#txtAeronave").val(),
                        XCONTREGISTRO: $("#txtContRegistro").val(),
                        XTIPO_SITUACION: $("#XTIPO_SITUACION_PARTE").data("kendoComboBox").value(),
                        //FECHA_INFORMACION: $("#FECHA_INFORMACION_PARTE").val().trim(),
                        FECHA_INFORMACION: '',
                        XDESMES: $("#XID_MES").data("kendoComboBox").value(),
                        XDESANO: $("#XID_ANO").data("kendoComboBox").value(),
                        HORA_FECHA_TURM: $("#HORA_FECHA_TURM").val(),
                        HORA_TOTAL_ANTERIOR_HORA: $("#HORA_TOTAL_ANTERIOR_HORA").val(),
                        HORA_TOTAL_ANTERIOR_MINUTO: $("#HORA_TOTAL_ANTERIOR_MINUTO").val(),
                        HORA_MES_HORA: $("#HORA_MES_HORA").val(),
                        HORA_MES_MINUTO: $("#HORA_MES_MINUTO").val(),
                        HORA_ACUMULADO_HORA: $("#HORA_ACUMULADO_HORA").val(),
                        HORA_ACUMULADO_MINUTO: $("#HORA_ACUMULADO_MINUTO").val(),
                        HORA_LIMITE_OH_HORA: $("#HORA_LIMITE_OH_HORA").val(),
                        HORA_LIMITE_OH_MINUTO: $("#HORA_LIMITE_OH_MINUTO").val(),
                        HORA_ULTIMO_OH_HORA: $("#HORA_ULTIMO_OH_HORA").val(),
                        HORA_ULTIMO_OH_MINUTO: $("#HORA_ULTIMO_OH_MINUTO").val(),
                        HORA_OPERACION_HORA: $("#HORA_OPERACION_HORA").val(),
                        HORA_OPERACION_MINUTO: $("#HORA_OPERACION_MINUTO").val(),
                        HORA_OBSERVACION: $("#HORA_OBSERVACION").val(),
                        CICLO_FECHA_TURM: $("#CICLO_FECHA_TURM").val(),
                        CICLO_TOTAL_ANTERIOR: $("#CICLO_TOTAL_ANTERIOR").val(),
                        CICLO_HORA_MES: $("#CICLO_HORA_MES").val(),
                        CICLO_TOTAL_ACUMULADO: $("#CICLO_TOTAL_ACUMULADO").val(),
                        CICLO_LIMITE_OH: $("#CICLO_LIMITE_OH").val(),
                        CICLO_ULTIMO_OH: $("#CICLO_ULTIMO_OH").val(),
                        CICLO_OPERACION: $("#CICLO_OPERACION").val(),
                        CICLO_OBSERVACION: $("#CICLO_OBSERVACION").val(),
                        XPARTE_MOTOR_PA: $("#XPARTE_MOTOR_PA").val().trim(),
                        XITEM: $("#XITEM").val().trim()
                    }

                    console.log(dataParteMotor);


                    $.ajax({
                        datatype: 'json',
                        url: '/MotorParteMensualPA/SaveDatosParteMotor',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            dataParteMotor: dataParteMotor
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorDatoMotor", "ulListaErrorDatoMotor", data.errores);
                            } else {
                                
                                $("#contenedorModalNewParteMotor").modal('hide');
                                $("#contenedor").modal('hide');
                                $("#btnBuscarBandejaEmpresa").trigger("click");
                                //window.location = "/MotorParteMensualPA/ListaDatosParteMotor" + '?Index=' + data.newidaeronave;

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


    $("#btnRegistroParteMensualMotor2").click(function () {
        if (validParteMotor()) {

            var message = "Se procederá a modificar:<br><h2 class='text-primary'>" + $("#HORA_MES_HORA").val() + " Hrs. " + $("#HORA_MES_MINUTO").val() + " Min.</h2><br>";

            bootbox.confirm(message + " al parte mensual del motor con N° Serie <b>" + $("#txtMotSerie").val() + "</b><br>¿Esta seguro de continuar con el proceso de actualización del parte mensual?", function (result) {
                if (result) {

                    var objConforAjax = [];

                    var dataParteMotor = {
                        XMOTOR_AERONAVE_PA: $("#XMOTOR_AERONAVE_PA").val(),
                        XAERONAVE_PA: $("#txtAeronave").val(),
                        XCONTREGISTRO: $("#txtContRegistro").val(),
                        XTIPO_SITUACION: $("#XTIPO_SITUACION_PARTE").data("kendoComboBox").value(),
                        //FECHA_INFORMACION: $("#FECHA_INFORMACION_PARTE").val().trim(),
                        FECHA_INFORMACION: '',
                        XDESMES: $("#XID_MES").data("kendoComboBox").value(),
                        XDESANO: $("#XID_ANO").data("kendoComboBox").value(),
                        HORA_FECHA_TURM: $("#HORA_FECHA_TURM").val(),
                        HORA_TOTAL_ANTERIOR_HORA: $("#HORA_TOTAL_ANTERIOR_HORA").val(),
                        HORA_TOTAL_ANTERIOR_MINUTO: $("#HORA_TOTAL_ANTERIOR_MINUTO").val(),
                        HORA_MES_HORA: $("#HORA_MES_HORA").val(),
                        HORA_MES_MINUTO: $("#HORA_MES_MINUTO").val(),
                        HORA_ACUMULADO_HORA: $("#HORA_ACUMULADO_HORA").val(),
                        HORA_ACUMULADO_MINUTO: $("#HORA_ACUMULADO_MINUTO").val(),
                        HORA_LIMITE_OH_HORA: $("#HORA_LIMITE_OH_HORA").val(),
                        HORA_LIMITE_OH_MINUTO: $("#HORA_LIMITE_OH_MINUTO").val(),
                        HORA_ULTIMO_OH_HORA: $("#HORA_ULTIMO_OH_HORA").val(),
                        HORA_ULTIMO_OH_MINUTO: $("#HORA_ULTIMO_OH_MINUTO").val(),
                        HORA_OPERACION_HORA: $("#HORA_OPERACION_HORA").val(),
                        HORA_OPERACION_MINUTO: $("#HORA_OPERACION_MINUTO").val(),
                        HORA_OBSERVACION: $("#HORA_OBSERVACION").val(),
                        CICLO_FECHA_TURM: $("#CICLO_FECHA_TURM").val(),
                        CICLO_TOTAL_ANTERIOR: $("#CICLO_TOTAL_ANTERIOR").val(),
                        CICLO_HORA_MES: $("#CICLO_HORA_MES").val(),
                        CICLO_TOTAL_ACUMULADO: $("#CICLO_TOTAL_ACUMULADO").val(),
                        CICLO_LIMITE_OH: $("#CICLO_LIMITE_OH").val(),
                        CICLO_ULTIMO_OH: $("#CICLO_ULTIMO_OH").val(),
                        CICLO_OPERACION: $("#CICLO_OPERACION").val(),
                        CICLO_OBSERVACION: $("#CICLO_OBSERVACION").val(),
                        XPARTE_MOTOR_PA: $("#XPARTE_MOTOR_PA").val().trim(),
                        XITEM: $("#XITEM").val().trim()
                    }

                    console.log(dataParteMotor);


                    $.ajax({
                        datatype: 'json',
                        url: '/MotorParteMensualPA/SaveDatosParteMotor',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            dataParteMotor: dataParteMotor
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorDatoMotor", "ulListaErrorDatoMotor", data.errores);
                            } else {
                                $("#contenedorModalNewParteMotor").modal('hide');
                                gridParteMensualMotor();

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




    $("#btnModificarParteMensualMotor").click(function () {
        console.log('editar');

        $("#btnModificarParteMensualMotor").hide()
        $("#btnRegistroParteMensualMotor2").removeAttr("disabled");

        $("#HORA_TOTAL_ANTERIOR_HORA").removeAttr("disabled");
        $("#HORA_TOTAL_ANTERIOR_MINUTO").removeAttr("disabled");
        $("#HORA_MES_HORA").removeAttr("disabled");
        $("#HORA_MES_MINUTO").removeAttr("disabled");
        $("#HORA_LIMITE_OH_HORA").removeAttr("disabled");
        $("#HORA_LIMITE_OH_MINUTO").removeAttr("disabled");
        $("#HORA_ULTIMO_OH_HORA").removeAttr("disabled");
        $("#HORA_ULTIMO_OH_MINUTO").removeAttr("disabled");
        $("#HORA_OBSERVACION").removeAttr("disabled");
        $("#CICLO_TOTAL_ANTERIOR").removeAttr("disabled");
        $("#CICLO_HORA_MES").removeAttr("disabled");
        $("#CICLO_LIMITE_OH").removeAttr("disabled");
        $("#CICLO_ULTIMO_OH").removeAttr("disabled");
        $("#CICLO_OBSERVACION").removeAttr("disabled");

        $("#XTIPO_SITUACION_PARTE").data("kendoComboBox").enable(true);
        $("#CICLO_FECHA_TURM").data("kendoDatePicker").enable(true);
        $("#HORA_FECHA_TURM").data("kendoDatePicker").enable(true);
        //$("#FECHA_INFORMACION_PARTE").data("kendoDatePicker").enable(true);

        $("#XID_MES").data("kendoComboBox").enable(true);
        $("#XID_ANO").data("kendoComboBox").enable(true);

    });

    
});

function fnRemanenteHora(HORA_LIMITE_OH_HORA, HORA_LIMITE_OH_MINUTO, HORA_ULTIMO_OH_HORA, HORA_ULTIMO_OH_MINUTO, HORA_OPERACION_HORA, HORA_OPERACION_MINUTO) {
    var HORA_LIMITE_OH_HORA = $("#" + HORA_LIMITE_OH_HORA).val();
    var HORA_LIMITE_OH_MINUTO = $("#" + HORA_LIMITE_OH_MINUTO).val();

    var HORA_ULTIMO_OH_HORA = $("#" + HORA_ULTIMO_OH_HORA).val();
    var HORA_ULTIMO_OH_MINUTO = $("#" + HORA_ULTIMO_OH_MINUTO).val();

    var TOTALHORA = (((Number(HORA_LIMITE_OH_HORA) * 60) + Number(HORA_LIMITE_OH_MINUTO)) - ((Number(HORA_ULTIMO_OH_HORA * 60) + Number(HORA_ULTIMO_OH_MINUTO))));

    $('#' + HORA_OPERACION_HORA).val(parseInt(TOTALHORA / 60));
    $('#' + HORA_OPERACION_MINUTO).val(parseInt(TOTALHORA % 60));

    EvaluaDisponibilidad();

    var XHORA_OPERACION_HORA_EVALUA = $("#XHORA_OPERACION_HORA_EVALUA").val();
    var XHORA_OPERACION_MINUTO_EVALUA = $("#XHORA_OPERACION_MINUTO_EVALUA").val();
    if ((Number(XHORA_OPERACION_HORA_EVALUA) + Number(XHORA_OPERACION_MINUTO_EVALUA) <= 0)) {
        $("#HORA_OPERACION_HORA").val('0');
        $("#HORA_OPERACION_MINUTO").val('0');
        $("#HORA_ULTIMO_OH_HORA").val('0');
        $("#HORA_ULTIMO_OH_MINUTO").val('0');
    }


}

function fnRemanenteCiclo(CICLO_LIMITE_OH, CICLO_ULTIMO_OH, CICLO_OPERACION) {
    var CICLO_LIMITE_OH = $("#" + CICLO_LIMITE_OH).val();

    var CICLO_ULTIMO_OH = $("#" + CICLO_ULTIMO_OH).val();

    var TOTALHORA = (Number(CICLO_LIMITE_OH) - Number(CICLO_ULTIMO_OH));

    $('#' + CICLO_OPERACION).val(parseInt(TOTALHORA));

    CalculaDisponibilidad();

    var XCICLO_OPERACION_EVALUA = $("#XCICLO_OPERACION_EVALUA").val();
    if ((Number(XCICLO_OPERACION_EVALUA) <= 0)) {
        $("#CICLO_OPERACION").val('0');
        $("#CICLO_ULTIMO_OH").val('0');

    }
}

function fnTotalHora_2(HORA_TOTAL_ANTERIOR_HORA, HORA_TOTAL_ANTERIOR_MINUTO, HORA_MES_HORA, HORA_MES_MINUTO, HORA_ACUMULADO_HORA, HORA_ACUMULADO_MINUTO) {
    var HORA_TOTAL_ANTERIOR_HORA = $("#" + HORA_TOTAL_ANTERIOR_HORA).val();
    var HORA_TOTAL_ANTERIOR_MINUTO = $("#" + HORA_TOTAL_ANTERIOR_MINUTO).val();

    var HORA_MES_HORA = $("#" + HORA_MES_HORA).val();
    var HORA_MES_MINUTO = $("#" + HORA_MES_MINUTO).val();

    var TOTALHORA = (((Number(HORA_TOTAL_ANTERIOR_HORA) * 60) + Number(HORA_TOTAL_ANTERIOR_MINUTO)) + ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));

    $('#' + HORA_ACUMULADO_HORA).val(parseInt(TOTALHORA / 60));
    $('#' + HORA_ACUMULADO_MINUTO).val(parseInt(TOTALHORA % 60));
}

function fnTotalHora(HORA_TOTAL_ANTERIOR_HORA, HORA_TOTAL_ANTERIOR_MINUTO, HORA_MES_HORA, HORA_MES_MINUTO, HORA_ACUMULADO_HORA, HORA_ACUMULADO_MINUTO) {
    var HORA_TOTAL_ANTERIOR_HORA = $("#" + HORA_TOTAL_ANTERIOR_HORA).val();
    var HORA_TOTAL_ANTERIOR_MINUTO = $("#" + HORA_TOTAL_ANTERIOR_MINUTO).val();

    var HORA_MES_HORA = $("#" + HORA_MES_HORA).val();
    var HORA_MES_MINUTO = $("#" + HORA_MES_MINUTO).val();



    var TOTALHORA = (((Number(HORA_TOTAL_ANTERIOR_HORA) * 60) + Number(HORA_TOTAL_ANTERIOR_MINUTO)) + ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));

    $('#' + HORA_ACUMULADO_HORA).val(parseInt(TOTALHORA / 60));
    $('#' + HORA_ACUMULADO_MINUTO).val(parseInt(TOTALHORA % 60));

    //LIMITE OVERHOULT
    var HORA_LIMITE_OH_HORA = $("#HORA_LIMITE_OH_HORA").val();
    var HORA_LIMITE_OH_MINUTO = $("#HORA_LIMITE_OH_MINUTO").val();

    var TOTAL_LIMITE_OH = Number(HORA_LIMITE_OH_HORA) * 60 + Number(HORA_LIMITE_OH_MINUTO);

    if (TOTAL_LIMITE_OH > 0) {

        if (Number($("#XFLG_EDITAR_PMDA").val()) == 1) {

            //OBTENGO MI VALOR INICIAL

            var XHORA_MES_HORA_EVALUA = $("#XHORA_MES_HORA_EVALUA").val();
            var XHORA_MES_MINUTO_EVALUA = $("#XHORA_MES_MINUTO_EVALUA").val();

            var XTOT_EVALUA = (Number(XHORA_MES_HORA_EVALUA) * 60 + Number(XHORA_MES_MINUTO_EVALUA))

            console.log('cambia');

            //DESDE EL ULTIMO OVER
            var HORA_ULTIMO_OH_HORA = $("#XHORA_ULTIMO_OH_HORA").val();
            var HORA_ULTIMO_OH_MINUTO = $("#XHORA_ULTIMO_OH_MINUTO").val();

            var TOTALHORAOVER = (((Number(HORA_ULTIMO_OH_HORA) * 60) + Number(HORA_ULTIMO_OH_MINUTO)) + ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));
            $("#HORA_ULTIMO_OH_HORA").val(parseInt((TOTALHORAOVER - XTOT_EVALUA) / 60));
            $("#HORA_ULTIMO_OH_MINUTO").val(parseInt((TOTALHORAOVER - XTOT_EVALUA) % 60));

            //DISP. PARA OPERAR
            var HORA_OPERACION_HORA = $("#XHORA_OPERACION_HORA").val();
            var HORA_OPERACION_MINUTO = $("#XHORA_OPERACION_MINUTO").val();

            var TOTALHORADISP = (((Number(HORA_OPERACION_HORA) * 60) + Number(HORA_OPERACION_MINUTO)) - ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));
            $("#HORA_OPERACION_HORA").val(parseInt((TOTALHORADISP) / 60));
            $("#HORA_OPERACION_MINUTO").val(parseInt((TOTALHORADISP) % 60));

            //CALCULO NUEVA DISP. PARA OPERAR

            var HORA_OPERACION_HORA = $("#HORA_OPERACION_HORA").val();
            var HORA_OPERACION_MINUTO = $("#HORA_OPERACION_MINUTO").val();

            var TOTALHORADISP = (((Number(HORA_OPERACION_HORA) * 60) + Number(HORA_OPERACION_MINUTO)) + Number(XTOT_EVALUA));
            $("#HORA_OPERACION_HORA").val(parseInt((TOTALHORADISP) / 60));
            $("#HORA_OPERACION_MINUTO").val(parseInt((TOTALHORADISP) % 60));

        }
        else {
            //DESDE EL ULTIMO OVER
            var HORA_ULTIMO_OH_HORA = $("#XHORA_ULTIMO_OH_HORA").val();
            var HORA_ULTIMO_OH_MINUTO = $("#XHORA_ULTIMO_OH_MINUTO").val();

            var TOTALHORAOVER = (((Number(HORA_ULTIMO_OH_HORA) * 60) + Number(HORA_ULTIMO_OH_MINUTO)) + ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));
            $("#HORA_ULTIMO_OH_HORA").val(parseInt(TOTALHORAOVER / 60));
            $("#HORA_ULTIMO_OH_MINUTO").val(parseInt(TOTALHORAOVER % 60));

            //DISP. PARA OPERAR
            var HORA_OPERACION_HORA = $("#XHORA_OPERACION_HORA").val();
            var HORA_OPERACION_MINUTO = $("#XHORA_OPERACION_MINUTO").val();

            var TOTALHORADISP = (((Number(HORA_OPERACION_HORA) * 60) + Number(HORA_OPERACION_MINUTO)) - ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));
            $("#HORA_OPERACION_HORA").val(parseInt(TOTALHORADISP / 60));
            $("#HORA_OPERACION_MINUTO").val(parseInt(TOTALHORADISP % 60));


            if (TOTALHORADISP < 0) {
                var _LIMITE_OVER_HORA = $("#HORA_LIMITE_OH_HORA").val();
                var _LIMITE_OVER_MINUTO = $("#HORA_LIMITE_OH_MINUTO").val();

                //var _DISP_OPERA = (((Number(_LIMITE_OVER_HORA) * 60) + Number(_LIMITE_OVER_MINUTO)) - ((Number(HORA_MES_HORA * 60) + Number(HORA_MES_MINUTO))));
                $("#HORA_OPERACION_HORA").val($("#HORA_LIMITE_OH_HORA").val());
                $("#HORA_OPERACION_MINUTO").val($("#HORA_LIMITE_OH_MINUTO").val());

            }

        }


    }

    EvaluaDisponibilidad();

    
}

function EvaluaDisponibilidad()  {
    var HORA_OPERACION_HORA = $("#HORA_OPERACION_HORA").val();
    var HORA_OPERACION_MINUTO = $("#HORA_OPERACION_MINUTO").val();

    var XHORA_OPERACION_MINUTO_EVALUA = $("#XHORA_OPERACION_HORA_EVALUA").val();
    var XHORA_OPERACION_MINUTO_EVALUA = $("#XHORA_OPERACION_MINUTO_EVALUA").val();

    var HORA_LIMITE_OH_HORA = $("#HORA_LIMITE_OH_HORA").val();
    var HORA_LIMITE_OH_MINUTO = $("#HORA_LIMITE_OH_MINUTO").val();

    var TOTAL_LIMITE_OH = Number(HORA_LIMITE_OH_HORA) * 60 + Number(HORA_LIMITE_OH_MINUTO);

    if (TOTAL_LIMITE_OH == 0) {
        fnTotalHora_2('HORA_TOTAL_ANTERIOR_HORA', 'HORA_TOTAL_ANTERIOR_MINUTO', 'HORA_MES_HORA', 'HORA_MES_MINUTO', 'HORA_ACUMULADO_HORA', 'HORA_ACUMULADO_MINUTO');
    }
    else {

        if (Number(HORA_OPERACION_HORA) + Number(HORA_OPERACION_MINUTO) < 0) {

            $("#HORA_OPERACION_HORA").val('0');
            $("#HORA_OPERACION_MINUTO").val('0');
            $("#XHORA_OPERACION_HORA_EVALUA").val('0');
            $("#XHORA_OPERACION_MINUTO_EVALUA").val('0');
            $("#HORA_ULTIMO_OH_HORA").val('0');
            $("#HORA_ULTIMO_OH_MINUTO").val('0');

        }

    }

}


function fnTotalCiclo(CICLO_TOTAL_ANTERIOR, CICLO_HORA_MES, CICLO_TOTAL_ACUMULADO) {
    var CICLO_TOTAL_ANTERIOR = $("#" + CICLO_TOTAL_ANTERIOR).val();
    var CICLO_HORA_MES = $("#" + CICLO_HORA_MES).val();
    var TOTALHORA = (Number(CICLO_TOTAL_ANTERIOR) + Number(CICLO_HORA_MES));

    $('#' + CICLO_TOTAL_ACUMULADO).val(parseInt(TOTALHORA));


    //LIMITE OVERHOULT

    var CICLO_LIMITE_OH = $("#CICLO_LIMITE_OH").val();

    if (Number(CICLO_LIMITE_OH) > 0) {
        if (Number($("#XFLG_EDITAR_PMDA").val()) == 1) {
            //OBTENGO MI VALOR INICIAL
            var XCICLO_HORA_MES_EVALUA = $("#XCICLO_HORA_MES_EVALUA").val();


            //DESDE EL ULTIMO OVER
            var CICLO_ULTIMO_OH = $("#XCICLO_ULTIMO_OH").val();

            var TOTALCICLOOVER = ((Number(CICLO_ULTIMO_OH)) + (Number(CICLO_HORA_MES)));
            $("#CICLO_ULTIMO_OH").val(parseInt(Number(TOTALCICLOOVER) - Number(XCICLO_HORA_MES_EVALUA)));

            //DISP. PARA OPERAR
            var CICLO_OPERACION = $("#XCICLO_OPERACION").val();

            var TOTALCICLODISP = ((Number(CICLO_OPERACION)) - (Number(CICLO_HORA_MES)));
            $("#CICLO_OPERACION").val(parseInt(TOTALCICLODISP));

            //CALCULO NUEVA DISP. PARA OPERAR

            var CICLO_OPERACION = $("#CICLO_OPERACION").val();

            var TOTALCICLODISP = ((Number(CICLO_OPERACION)) - (Number(XCICLO_HORA_MES_EVALUA)));
            $("#CICLO_OPERACION").val(parseInt(TOTALCICLODISP));

        }
        else {
            console.log('entra');
            //DESDE EL ULTIMO OVER
            var CICLO_ULTIMO_OH = $("#XCICLO_ULTIMO_OH").val();

            console.log(CICLO_ULTIMO_OH + '-' + CICLO_HORA_MES);

            var TOTALCICLOOVER = ((Number(CICLO_ULTIMO_OH)) + (Number(CICLO_HORA_MES)));

            console.log(TOTALCICLOOVER);
            $("#CICLO_ULTIMO_OH").val(TOTALCICLOOVER);

            //DISP. PARA OPERAR
            /* var CICLO_OPERACION = $("#XCICLO_OPERACION").val();
 
             var TOTALCICLODISP = ((Number(CICLO_OPERACION)) - (Number(CICLO_HORA_MES))); 
             $("#CICLO_OPERACION").val(TOTALCICLODISP);
 
             */

            var CICLO_LIMITE_OH = $("#CICLO_LIMITE_OH").val();
            var CICLO_ULTIMO_OH = $("#CICLO_ULTIMO_OH").val();
            var TOTALCICLODISP = ((Number(CICLO_LIMITE_OH)) - (Number(CICLO_ULTIMO_OH)));
            $("#CICLO_OPERACION").val(TOTALCICLODISP);

        }
    }


    CalculaDisponibilidad();

}

function CalculaDisponibilidad() {
    var CICLO_OPERACION = $("#CICLO_OPERACION").val();

    var XCICLO_OPERACION_EVALUA = $("#XCICLO_OPERACION_EVALUA").val();

    var CICLO_LIMITE_OH = $("#CICLO_LIMITE_OH").val();

    var TOTAL_LIMITE_OH = Number(CICLO_LIMITE_OH);

    if (TOTAL_LIMITE_OH == 0) {
        fnTotalCiclo_2('CICLO_TOTAL_ANTERIOR', 'CICLO_HORA_MES', 'CICLO_TOTAL_ACUMULADO');
    }
    else {

        if (Number(CICLO_OPERACION) < 0) {

            $("#CICLO_OPERACION").val('0');
            $("#XCICLO_OPERACION_EVALUA").val('0');
            $("#CICLO_ULTIMO_OH").val('0');

        }

    }
}

function fnTotalCiclo_2(CICLO_TOTAL_ANTERIOR, CICLO_HORA_MES, CICLO_TOTAL_ACUMULADO) {
    var CICLO_TOTAL_ANTERIOR = $("#" + CICLO_TOTAL_ANTERIOR).val();

    var CICLO_HORA_MES = $("#" + CICLO_HORA_MES).val();

    var TOTALHORA = ((Number(CICLO_TOTAL_ANTERIOR)) + (Number(CICLO_HORA_MES)));

    $('#' + CICLO_TOTAL_ACUMULADO).val(parseInt(TOTALHORA));
}

$("#btnCancelarDatosParteMotor").click(function () {
    $("#contenedorModalNewParteMotor").modal('hide');
});
$("#closeParteMotor").click(function () {
    $("#contenedorModalNewParteMotor").modal('hide');
});

function disabledDivInicialParteMotor() {
    $("#txtMotSerie").toggleDisable();
    $("#txtMotFabricante").toggleDisable();
    $("#txtMotModelo").toggleDisable();
    $("#txtMotPosicion").toggleDisable();
       
    $("#HORA_ACUMULADO_HORA").toggleDisable();
    $("#HORA_ACUMULADO_MINUTO").toggleDisable();

    $("#HORA_OPERACION_HORA").toggleDisable();
    $("#HORA_OPERACION_MINUTO").toggleDisable();
       
    $("#CICLO_TOTAL_ACUMULADO").toggleDisable();

    $("#CICLO_OPERACION").toggleDisable();

}

function disabledDivPartemotor() {
    
    $("#HORA_TOTAL_ANTERIOR_HORA").toggleDisable();
    $("#HORA_TOTAL_ANTERIOR_MINUTO").toggleDisable();
    $("#HORA_MES_HORA").toggleDisable();
    $("#HORA_MES_MINUTO").toggleDisable();
    $("#HORA_ACUMULADO_HORA").toggleDisable();
    $("#HORA_ACUMULADO_MINUTO").toggleDisable();
    $("#HORA_LIMITE_OH_HORA").toggleDisable();
    $("#HORA_LIMITE_OH_MINUTO").toggleDisable();
    $("#HORA_ULTIMO_OH_HORA").toggleDisable();
    $("#HORA_ULTIMO_OH_MINUTO").toggleDisable();
    $("#HORA_OPERACION_HORA").toggleDisable();
    $("#HORA_OPERACION_MINUTO").toggleDisable();
    $("#HORA_OBSERVACION").toggleDisable();
    $("#CICLO_TOTAL_ANTERIOR").toggleDisable();
    $("#CICLO_HORA_MES").toggleDisable();
    $("#CICLO_TOTAL_ACUMULADO").toggleDisable();
    $("#CICLO_LIMITE_OH").toggleDisable();
    $("#CICLO_ULTIMO_OH").toggleDisable();
    $("#CICLO_OPERACION").toggleDisable();
    $("#CICLO_OBSERVACION").toggleDisable();

    $("#XTIPO_SITUACION_PARTE").data("kendoComboBox").enable(false);

    $("#CICLO_FECHA_TURM").data("kendoDatePicker").enable(false);
    $("#HORA_FECHA_TURM").data("kendoDatePicker").enable(false);
    //$("#FECHA_INFORMACION_PARTE").data("kendoDatePicker").enable(false);
    $("#XID_MES").data("kendoComboBox").enable(false);
    $("#XID_ANO").data("kendoComboBox").enable(false);
 
}

function validParteMotor() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
   /*
    if ($("#FECHA_INFORMACION_PARTE").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INFORMACION_PARTE").parents("span").addClass("valError");
        objData.push({ "FECHA_INFORMACION_PARTE": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha información" }] })
    }
    */
    if ($("#XID_MES").data("kendoComboBox").value() == null || $("#XID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MES": [{ ErrorMessage: "Debe seleccionar el mes de Informacion" }] })
    }
    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año de Informacion" }] })
    }
    if ($("#XTIPO_SITUACION_PARTE").data("kendoComboBox").value() == null || $("#XTIPO_SITUACION_PARTE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPO_SITUACION_PARTE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_SITUACION_PARTE": [{ ErrorMessage: "Debe seleccionar la situación" }] })
    }
    /*
    if ($("#HORA_FECHA_TURM").val().trim() != "" && ($("#HORA_FECHA_TURM").data("kendoDatePicker").value() == null || $("#HORA_FECHA_TURM").val() == '01/01/1900')) {
        flg = false;
        $("#HORA_FECHA_TURM").parents("span").addClass("valError");
        objData.push({ "HORA_FECHA_TURM": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de T.U.R.M." }] })
    }

    if ($("#CICLO_FECHA_TURM").val().trim() != "" && ($("#CICLO_FECHA_TURM").data("kendoDatePicker").value() == null || $("#CICLO_FECHA_TURM").val() == '01/01/1900')) {
        flg = false;
        $("#CICLO_FECHA_TURM").parents("span").addClass("valError");
        objData.push({ "CICLO_FECHA_TURM": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de C.U.R.M" }] })
    }
    */
    if ($("#HORA_TOTAL_ANTERIOR_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_TOTAL_ANTERIOR_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_TOTAL_ANTERIOR_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_TOTAL_ANTERIOR_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_MES_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_MES_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_MES_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_MES_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_ACUMULADO_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_ACUMULADO_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_ACUMULADO_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_ACUMULADO_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_LIMITE_OH_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_LIMITE_OH_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_LIMITE_OH_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_LIMITE_OH_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_ULTIMO_OH_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_ULTIMO_OH_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_ULTIMO_OH_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_ULTIMO_OH_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_OPERACION_HORA").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_OPERACION_HORA": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#HORA_OPERACION_MINUTO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_OPERACION_MINUTO": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#CICLO_TOTAL_ANTERIOR").val().trim() == "") {
        flg = false;
        objData.push({ "CICLO_TOTAL_ANTERIOR": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#CICLO_HORA_MES").val().trim() == "") {
        flg = false;
        objData.push({ "CICLO_HORA_MES": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#CICLO_LIMITE_OH").val().trim() == "") {
        flg = false;
        objData.push({ "CICLO_LIMITE_OH": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#CICLO_ULTIMO_OH").val().trim() == "") {
        flg = false;
        objData.push({ "CICLO_ULTIMO_OH": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }
    if ($("#CICLO_OPERACION").val().trim() == "") {
        flg = false;
        objData.push({ "CICLO_OPERACION": [{ ErrorMessage: "Debe ingresar el registro" }] })
    }

    if (flg) {
        $("#divErrorDatoMotor").hide();
    }
    else {
        $("#divErrorDatoMotor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatoMotor"></ul>');
        errorAddJS("divErrorDatoMotor", "ulListaErrorDatoMotor", objData)
    }

    return flg;
}

function calculoHoraMotor(){
    var HORAANTERIOR = Number($("#HORA_TOTAL_ANTERIOR_HORA").val());
    var MINUTOANTERIOR = Number($("#HORA_TOTAL_ANTERIOR_MINUTO").val());

    var HORAMES = Number($("#HORA_MES_HORA").val());
    var HORAMESMINUTO = Number($("#HORA_MES_MINUTO").val());
    
    var TOTALHORA = Number(((HORAANTERIOR*60)+MINUTOANTERIOR)+((HORAMES*60)+HORAMESMINUTO));

    var NEWHORA = parseInt(TOTALHORA / 60);
    var NEWMINUTO = parseInt(TOTALHORA % 60);
    
    $('#HORA_ACUMULADO_HORA').val(NEWHORA);
    $('#HORA_ACUMULADO_MINUTO').val(NEWMINUTO);

}

function calculoCicloMotor() {
    var CICLO_TOTAL_ANTERIOR = Number($("#CICLO_TOTAL_ANTERIOR").val());

    var CICLO_HORA_MES = Number($("#CICLO_HORA_MES").val());

    var TOTALCICLO = Number((CICLO_TOTAL_ANTERIOR * 60) + (CICLO_HORA_MES * 60));

    var NEWCICLO = parseInt(TOTALCICLO / 60);

    $('#CICLO_TOTAL_ACUMULADO').val(NEWCICLO);

}
/*
function calculoLimiteMotor() {
    var HORA_LIMITE_OH_HORA = Number($("#HORA_LIMITE_OH_HORA").val());
    var HORA_LIMITE_OH_MINUTO = Number($("#HORA_LIMITE_OH_MINUTO").val());

    var HORA_ULTIMO_OH_HORA = Number($("#HORA_ULTIMO_OH_HORA").val());
    var HORA_ULTIMO_OH_MINUTO = Number($("#HORA_ULTIMO_OH_MINUTO").val());

    var TOTALLIMITE = Number(((HORA_LIMITE_OH_HORA * 60) + HORA_LIMITE_OH_MINUTO) - ((HORA_ULTIMO_OH_HORA * 60) + HORA_ULTIMO_OH_MINUTO));

    var NEWHORA = parseInt(TOTALLIMITE / 60);
    var NEWMINUTO = parseInt(TOTALLIMITE % 60);

    $('#HORA_OPERACION_HORA').val(NEWHORA);
    $('#HORA_OPERACION_MINUTO').val(NEWMINUTO);

}

function calculoCicloMotor() {
    var CICLO_TOTAL_ANTERIOR = Number($("#CICLO_TOTAL_ANTERIOR").val());

    var CICLO_HORA_MES = Number($("#CICLO_HORA_MES").val());

    var TOTALCICLO = Number((CICLO_TOTAL_ANTERIOR * 60) + (CICLO_HORA_MES * 60));

    var NEWCICLO = parseInt(TOTALCICLO / 60);

    $('#CICLO_TOTAL_ACUMULADO').val(NEWCICLO);

}

function calculoLimiteCicloMotor() {
    var CICLO_LIMITE_OH = Number($("#CICLO_LIMITE_OH").val());

    var CICLO_ULTIMO_OH = Number($("#CICLO_ULTIMO_OH").val());

    var TOTALLIMITECICLO = Number((CICLO_LIMITE_OH * 60) - (CICLO_ULTIMO_OH * 60));

    var CICLO_OPERACION = parseInt(TOTALLIMITECICLO / 60);

    $('#CICLO_OPERACION').val(CICLO_OPERACION);

}

$('#HORA_TOTAL_ANTERIOR_HORA').blur(function () {
    calculoHoraMotor();
});
$('#HORA_TOTAL_ANTERIOR_MINUTO').blur(function () {
    calculoHoraMotor();
});
$('#HORA_MES_HORA').blur(function () {
    calculoHoraMotor();
});
$('#HORA_MES_MINUTO').blur(function () {
    calculoHoraMotor();
});
$('#HORA_LIMITE_OH_HORA').blur(function () {
    calculoLimiteMotor();
});
$('#HORA_LIMITE_OH_MINUTO').blur(function () {
    calculoLimiteMotor();
});
$('#HORA_ULTIMO_OH_HORA').blur(function () {
    calculoLimiteMotor();
});
$('#HORA_ULTIMO_OH_MINUTO').blur(function () {
    calculoLimiteMotor();
});

$('#CICLO_TOTAL_ANTERIOR').blur(function () {
    calculoCicloMotor();
});
$('#CICLO_HORA_MES').blur(function () {
    calculoCicloMotor();
});
$('#CICLO_LIMITE_OH').blur(function () {
    calculoLimiteCicloMotor();
});
$('#CICLO_ULTIMO_OH').blur(function () {
    calculoLimiteCicloMotor();
});

*/
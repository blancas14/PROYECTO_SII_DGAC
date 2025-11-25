$(document).ready(function () {

    $("#txtFechaDesde").kendoDatePicker();
    $("#txtFechaHasta").kendoDatePicker();

    $("#txtHisFechaDocumento").kendoDatePicker();
    $("#txtHisFechaCambioMotor").kendoDatePicker();
      
    gridHistoricoMotor();
    
    $("#addHistoricoMotor").click(function () { actionRegHistoricoMotor('N'); });
    $("#btnRegistroModalMotor").click(function () { GuardarCambioMotor(); });
    $("#btnCancelModalMotor").click(function () { CanelarModalMotor(); });
    $("#btnCancelarModalMotor").click(function () { CanelarModalMotor(); });
    $("#btnBuscarCambiosMotor").click(function () { ConsultaCambioMotor(); });
    //$("#addHistoricoMotor").click(function () {

    //    var url = $(this).attr('data-url');
    //    var divModal = $(this).attr('data-div');
    //    var divContenedor = $(this).attr('data-contenedor');

    //    var seccionModal = ".seccionModal2";
    //    var seccionContenedor = ".contenedor2";

    //    if (divModal) {
    //        seccionModal = "#" + divModal;
    //    }

    //    if (divContenedor) {
    //        seccionContenedor = "#" + divContenedor;
    //    }

    //    $.ajax({
    //        url: url,
    //        beforeSend: function () {
    //            bloquoteObject();
    //        },
    //        success: function (data) {
    //            desbloqObject();
    //            $(seccionModal).html(data);
    //            $(seccionContenedor).modal('show');
    //        }
    //    });

    //});

});

function CanelarModalMotor() {
    $("#modalMotor").modal('hide');
}

function gridHistoricoMotor() {

    var KDPFECHA_DESDE = $("#txtFechaDesde").data("kendoDatePicker");
    var KDPFECHA_HASTA = $("#txtFechaHasta").data("kendoDatePicker");
    var FECHA_DOCUMENTO = new Date(1999, 1, 1);
    var FECHA_CAMBIO = new Date(1999, 1, 1);

    FECHA_DESDE = KDPFECHA_DESDE.value();
    FECHA_HASTA = KDPFECHA_HASTA.value();

    var oCambioMotor = {
        XAERONAVE_PA: $("#txtAeronave").val(),
        XMOTOR_AERONAVE_PA: $("#XMOTOR_AERONAVE_PA").val(),
        XITEM: $("#XITEM").val(),
        XCONTREGISTRO: $("#txtContReg").val(),
        NUMERO_SERIE_ANTERIOR: $("#txtPorSerieAnterior").val(),
        NUMERO_SERIE_NUEVO: $("#txtPorNuevaSerie").val()
    };



    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ParteMensualPA/ListaCambioMotores",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ aeronave: oCambioMotor, fec_ini: '', fec_fin: '', page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_CambioMotor",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XAERONAVE_PA: { type: "string" },
                    XCAMBIO_MOTOR_PA: { type: "string" },
                    XMOTOR_AERONAVE_PA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    MATRICULA: { type: "string" },
                    NUMERO_SERIE_ANTERIOR: { type: "string" },
                    NUMERO_SERIE_NUEVO: { type: "string" },
                    DOCUMENTO_CAMBIO: { type: "string" },
                    XFECHA_DOCUMENTO: { type: "string" },
                    XFECHA_CAMBIO_MOTOR: { type: "string" },
                    OBSERVACION: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    $("#gridHistoricoMotor").kendoGrid({
        sortable: true,
        resizable: true,
        dataSource: dataSource,
        //change: onChange,
        selectable: true,
        sortable: true,
        pageable: true,
        columns: [
            {
                field: "XAERONAVE_PA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCAMBIO_MOTOR_PA",
                width: 90,
                title: "ID_CAMBIO_MOTOR_PA",
                hidden: true
            }, {
                field: "XMOTOR_AERONAVE_PA",
                width: 90,
                title: "ID_MOTOR_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "ID_CONTREGISTRO",
                hidden: true
            }, {
                field: "MATRICULA",
                width: 90,
                title: "MATRICULA",
                hidden: true
            }, {
                field: "NUMERO_SERIE_ANTERIOR",
                title: "SERIE ANTERIOR",
                width: 150
            }, {
                field: "NUMERO_SERIE_NUEVO",
                title: "SERIE ACTUAL",
                width: 150
            }, {
                field: "DOCUMENTO_CAMBIO",
                title: "DOCUMENTO DE CAMBIO",
                width: 150
            }, {
                field: "XFECHA_DOCUMENTO",
                title: "FECHA DOCUMENTO",
                width: 130
            }, {
                field: "XFECHA_CAMBIO_MOTOR",
                title: "FECHA CAMBIO",
                width: 130
            }, {
                field: "OBSERVACION",
                title: "OBSERVACION",
                width: 150
            }]
    });

}

//Eventos de registro para historico motor
function actionRegHistoricoMotor(objAction) {
    if ($("#txtSituacionBandeja").val() == 2) {
        switch (objAction) {

            case 'N':
                //LIMPIAR INPUTS
                $("#hdActionMotor").val('N');
                $("#txtHisActSerie").val('');
                $("#txtHisDocumento").val('');
                $("#txtHisObservacion").val('');

                //LIMPIAR FECHAS
                $("#txtHisFechaDocumento").val('');
                $("#txtHisFechaCambioMotor").val('');
                //LIMPIAR COMBOS
                //$("#FABRICANTE_MOTOR option:first").attr('selected', 'selected');

                //habilita campos
                $("#txtHisActSerie").removeAttr("readonly");
                $("#txtHisDocumento").removeAttr("readonly");
                $("#txtHisObservacion").removeAttr("readonly");

                $("#txtHisFechaDocumento").removeAttr("disabled");
                $("#txtHisFechaCambioMotor").removeAttr("disabled");

                //Abre Modal
                $("#modalMotor").modal('show');
                $("#divMatriculaNuevo").show();
                $("#divMatriculaData").hide();
                $("#divSerieAnteriorNuevo").show();
                $("#divSerieAnteriorData").hide();
                $("#btnRegistroModalMotor").show();
                $(".valError").removeClass("valError");
                $("#divErrorMotor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMotor"></ul>');
                $("#divErrorMotor").hide();
                break;

            case 'D':

                break;
        }
    } else {

        bootbox.alert("No puede registrar un nuevo cambio de motor de la aeronave porque aún la empresa no ha enviado el nuevo registro de la aeronave");
    }
}

function GuardarCambioMotor() {
    if (validaCambioMotor()) {
        var KDPFECHA_DOC = $("#txtHisFechaDocumento").data("kendoDatePicker");
        var KDPFECHA_CAMBIO = $("#txtHisFechaCambioMotor").data("kendoDatePicker");
        var FECHA_DOCUMENTO = new Date(1999, 1, 1);
        var FECHA_CAMBIO = new Date(1999, 1, 1);

        FECHA_DOCUMENTO = KDPFECHA_DOC.value();
        FECHA_CAMBIO = KDPFECHA_CAMBIO.value();

        var oCambioMotor = {
            XAERONAVE_PA: $("#txtAeronave").val(),
            XMOTOR_AERONAVE_PA: $("#XMOTOR_AERONAVE_PA").val(),
            XITEM: $("#XITEM").val(),
            NUMERO_SERIE_ANTERIOR: $("#txtHisAntSerie").val(),
            NUMERO_SERIE_NUEVO: $("#txtHisActSerie").val(),
            DOCUMENTO_CAMBIO: $("#txtHisDocumento").val(),
            FECHA_DOCUMENTO: FECHA_DOCUMENTO,
            FECHA_CAMBIO_MOTOR: FECHA_CAMBIO,
            OBSERVACION: $("#txtHisObservacion").val(),
            XCONTREGISTRO: $("#txtContReg").val(),
            MATRICULA: $("#XMATRICULA_SAVE").val()
        };

        console.log(oCambioMotor);
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ConsultaCambioAeronavePAMotor/SaveCambioMotor',
            type: 'POST',
            data: JSON.stringify({ oCambioMotor: oCambioMotor }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMotor", "ulListaErrorMotor", data.errores);
                    desbloqObject();
                } else {

                    $("#modalMotor").modal('hide');
                    $("#contenedor").modal('hide');
                    $("#btnBuscarBandejaEmpresa").trigger("click");
                    /*
                    console.log(data.newidaeronave);
                    bootbox.alert("El registro de la autorización esta completo!");
                    $("#modalMotor").modal('hide');
                    ConsultaCambioMotorInicial();
                    window.location = "/ConsultaCambioAeronavePAMotor/ListaCambioMotor" + '?Index=' + data.newidaeronave;
                    */

                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }

}

function validaCambioMotor() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var FechaDocumento = isDate($("#txtHisFechaDocumento").val());
    var FechaCambioMotor = isDate($("#txtHisFechaCambioMotor").val());

    if ($("#txtHisAntSerie").val().trim() == "") {
        flg = false;
        objData.push({ "txtHisAntSerie": [{ ErrorMessage: "Debe ingresar un antiguo número serie" }] })
    }
    if ($("#txtHisActSerie").val().trim() == "") {
        flg = false;
        objData.push({ "txtHisActSerie": [{ ErrorMessage: "Debe seleccionar un nuevo número de serie" }] })
    }
    /*
    if (FechaDocumento == false) {
        flg = false;
        objData.push({ "txtHisFechaDocumento": [{ ErrorMessage: "Debe ingresar una Fecha documento Valida" }] })
    }
    */
    /*
    if (FechaCambioMotor == false) {
        flg = false;
        objData.push({ "txtHisFechaCambioMotor": [{ ErrorMessage: "Debe ingresar una Fecha de  Cambio de motor Valida" }] })
    }*/
    /*
    if ($("#txtHisDocumento").val().trim() == "") {
        flg = false;
        objData.push({ "txtHisDocumento": [{ ErrorMessage: "Debe ingresar documento de inscripción" }] })
    }
    */
    if (flg) {
        $("#divErrorMotor").hide();
    }
    else {
        $("#divErrorMotor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMotor"></ul>');
        errorAddJS("divErrorMotor", "ulListaErrorMotor", objData)
    }
    return flg;
}

function ConsultaCambioMotor() {

    gridHistoricoMotor();
}
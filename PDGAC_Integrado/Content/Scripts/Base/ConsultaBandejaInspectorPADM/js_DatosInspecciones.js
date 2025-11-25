$(document).ready(function () {

    $("#FECHA_INICIO_INSPEC").kendoDatePicker();
    $("#FECHA_INICIO_INSPEC").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_FIN_INSPEC").kendoDatePicker();
    $("#FECHA_FIN_INSPEC").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_INFORME").kendoDatePicker();
    $("#FECHA_INFORME").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_CERT_OTOR").kendoDatePicker();
    $("#FECHA_CERT_OTOR").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_CERT_VENC").kendoDatePicker();
    $("#FECHA_CERT_VENC").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_INSPECCION").kendoDatePicker();
    $("#FECHA_INSPECCION").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_INSCRIPCION").kendoDatePicker();
    $("#FECHA_INSCRIPCION").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_PESO_BAL").kendoDatePicker();
    $("#FEC_VENC_PESO_BAL").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_ALTIMERO").kendoDatePicker();
    $("#FEC_VENC_ALTIMERO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_ESTATICA").kendoDatePicker();
    $("#FEC_VENC_ESTATICA").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_COMP_MAG").kendoDatePicker();
    $("#FEC_VENC_COMP_MAG").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_VELOCIMETRO").kendoDatePicker();
    $("#FEC_VENC_VELOCIMETRO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_VENC_ATC").kendoDatePicker();
    $("#FEC_VENC_ATC").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_CANCELACION").kendoDatePicker();
    $("#FEC_CANCELACION").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    



    if ($("#FEC_VENC_PESO_BAL").data("kendoDatePicker").value() == null || $("#FEC_VENC_PESO_BAL").val() == "01/01/1900") {
        $("#FEC_VENC_PESO_BAL").data("kendoDatePicker").value("");
        $("#FEC_VENC_PESO_BAL").val('');
    }
    if ($("#FEC_VENC_ALTIMERO").data("kendoDatePicker").value() == null || $("#FEC_VENC_ALTIMERO").val() == "01/01/1900") {
        $("#FEC_VENC_ALTIMERO").data("kendoDatePicker").value("");
        $("#FEC_VENC_ALTIMERO").val('');
    }
    if ($("#FEC_VENC_ESTATICA").data("kendoDatePicker").value() == null || $("#FEC_VENC_ESTATICA").val() == "01/01/1900") {
        $("#FEC_VENC_ESTATICA").data("kendoDatePicker").value("");
        $("#FEC_VENC_ESTATICA").val('');
    }
    if ($("#FEC_VENC_COMP_MAG").data("kendoDatePicker").value() == null || $("#FEC_VENC_COMP_MAG").val() == "01/01/1900") {
        $("#FEC_VENC_COMP_MAG").data("kendoDatePicker").value("");
        $("#FEC_VENC_COMP_MAG").val('');
    }
    if ($("#FEC_VENC_VELOCIMETRO").data("kendoDatePicker").value() == null || $("#FEC_VENC_VELOCIMETRO").val() == "01/01/1900") {
        $("#FEC_VENC_VELOCIMETRO").data("kendoDatePicker").value("");
        $("#FEC_VENC_VELOCIMETRO").val('');
    }
    if ($("#FEC_VENC_ATC").data("kendoDatePicker").value() == null || $("#FEC_VENC_ATC").val() == "01/01/1900") {
        $("#FEC_VENC_ATC").data("kendoDatePicker").value("");
        $("#FEC_VENC_ATC").val('');
    }

    $("#XID_AERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#XID_AERODROMO").data("kendoComboBox").value("");
            $("#XID_AERODROMO").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_SITUACION_AERONAVE_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").value("");
            $("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XLUGARTRAMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#XLUGARTRAMO").data("kendoComboBox").value("");
            $("#XLUGARTRAMO").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#txtEstados").toggleDisable();
    $("#txtInspector1").toggleDisable();
    $("#txtInspector2").toggleDisable();
    $("#XPAIS").toggleDisable();


    cargaPeru();

    disabledFecha();


    $('#FECHA_FIN_INSPEC').blur(function () {
        var valor = $('#FECHA_FIN_INSPEC').val().trim();

        if (valor.length > 0)
        {
            var valor2 = valor;
            $('#FECHA_INSPECCION').val(valor2);
        } else {
            $('#FECHA_INSPECCION').val(valor);
        }

    });



    var data = $("#XDATOSINSPECCIONPA").val();
    var lugar = $('input[name=ID_LUGAR_INSP_PA]:checked').val()
    /*
    if (data.length > 1) {
        disabledDivDatosInspeccion();
        //cargaPaises();
    }
    else {
        $("#nacional").click(function () {
            var peru = $("#txtPeru").val();
            $("#XPAIS").val(peru);
            cargaPeru();
            $("#XPAIS").toggleDisable();
        });

        $("#internacional").click(function () {
            $("#XPAIS").val('');
            cargaPaises();
            $("#XPAIS").toggleEnable();
        });

    }
    */
    $("#nacional").click(function () {
        var peru = $("#txtPeru").val();
        $("#XPAIS").val(peru);
        cargaPeru();
        $("#XPAIS").toggleDisable();
    });

    $("#internacional").click(function () {
        $("#XPAIS").val('');
        cargaPaises();
        $("#XPAIS").toggleEnable();
    });

    if (lugar == 1) {
        var peru = $("#txtPeru").val();
        $("#XPAIS").val(peru);
    } else {
        // $("#XPAIS").val('');
    }

    

});

$("#btnCancelarDatosinspecciones").click(function () {
    $("#contenedorModalDataInspec").modal('hide');
});
$("#closeDatosinspecciones").click(function () {
    $("#contenedorModalDataInspec").modal('hide');
});

function disabledFecha() {
    $("#FECHA_INSPECCION").data("kendoDatePicker").enable(false);
}

function disabledDivDatosInspeccion() {
    $("#PAIS").toggleDisable();
    $("#nacional").toggleDisable();
    $("#internacional").toggleDisable();
    $("#XLUGARTRAMO").toggleDisable();
    $("#XESTADOINSPECCIONPA").toggleDisable();
    $("#OBSERVACION").toggleDisable();
    $("#INFORME").toggleDisable();
    $("#OBS_REG_INSCRIP_ORLC").toggleDisable();

    $("#XLUGARTRAMO").data("kendoComboBox").enable(false);
    $("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").enable(false);
    $("#XID_AERODROMO").data("kendoComboBox").enable(false);

    $("#FECHA_INICIO_INSPEC").data("kendoDatePicker").enable(false);
    $("#FECHA_FIN_INSPEC").data("kendoDatePicker").enable(false);
    $("#FECHA_INFORME").data("kendoDatePicker").enable(false);
    $("#FECHA_CERT_OTOR").data("kendoDatePicker").enable(false);
    $("#FECHA_CERT_VENC").data("kendoDatePicker").enable(false);
    $("#FECHA_INSPECCION").data("kendoDatePicker").enable(false);
    $("#FECHA_INSCRIPCION").data("kendoDatePicker").enable(false);

    $("#FEC_VENC_PESO_BAL").data("kendoDatePicker").enable(false);
    $("#FEC_VENC_ALTIMERO").data("kendoDatePicker").enable(false);
    $("#FEC_VENC_ESTATICA").data("kendoDatePicker").enable(false);
    $("#FEC_VENC_COMP_MAG").data("kendoDatePicker").enable(false);
    $("#FEC_VENC_VELOCIMETRO").data("kendoDatePicker").enable(false);
    $("#FEC_VENC_ATC").data("kendoDatePicker").enable(false);


    $("#btnRegistrarDataInspeccion").hide();
}

function validDatosInspeccion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_INICIO_INSPEC").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INICIO_INSPEC").parents("span").addClass("valError");
        objData.push({ "FECHA_INICIO_INSPEC": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha inicio de la inspeccion" }] })
    }
    if ($("#FECHA_FIN_INSPEC").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_FIN_INSPEC").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN_INSPEC": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha fin de la inspeccion" }] })
    }
    if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XPAIS": [{ ErrorMessage: "Debe ingresar el país" }] })
    }
    if ($("#XLUGARTRAMO").data("kendoComboBox").value() == null || $("#XLUGARTRAMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XLUGARTRAMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XLUGARTRAMO": [{ ErrorMessage: "Debe seleccionar el lugar/tramo" }] })
    }
    if ($("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_SITUACION_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_SITUACION_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar el estado de la aeronave" }] })
    }
    if ($("#FECHA_INSCRIPCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INSCRIPCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSCRIPCION": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de inscripción" }] })
    }
    /*
    if ($("#INFORME").val().trim() == "") {
        flg = false;
        objData.push({ "INFORME": [{ ErrorMessage: "Debe ingresar el informe" }] })
    }
    */
    if ($("#FECHA_INFORME").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INFORME").parents("span").addClass("valError");
        objData.push({ "FECHA_INFORME": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha del informe" }] })
    }
    if ($("#FECHA_INSPECCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de inspeccion" }] })
    }
    if ($("#FECHA_CERT_OTOR").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CERT_OTOR").parents("span").addClass("valError");
        objData.push({ "FECHA_CERT_OTOR": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de certificado de otorgamiento" }] })
    }
    if ($("#XESTADOINSPECCIONPA  option:selected").val() == "") {
        flg = false;
        objData.push({ "XESTADOINSPECCIONPA": [{ ErrorMessage: "Debe seleccionar el estado de inspección" }] })
    }
    if ($("#FECHA_CERT_VENC").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CERT_VENC").parents("span").addClass("valError");
        objData.push({ "FECHA_CERT_VENC": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de certificado de vencimiento" }] })
    }
    /*
    if (validate_fechaMayorQue($("#FECHA_CERT_OTOR").val(), $("#FECHA_CERT_VENC").val()) == 0) {
       flg = false;
       objData.push({ "FECHA_CERT_VENC": [{ ErrorMessage: "La Feha de Inicio de Autorización debe ser menor o igual que la Fecha de Fin" }] })
    }
    */
    if ($("#FEC_VENC_PESO_BAL").val().trim() != "" && $("#FEC_VENC_PESO_BAL").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_PESO_BAL").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_PESO_BAL": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. Peso-Bal" }] })
    }
    if ($("#FEC_VENC_ALTIMERO").val().trim() != "" && $("#FEC_VENC_ALTIMERO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_ALTIMERO").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_ALTIMERO": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. Altímetros" }] })
    }
    if ($("#FEC_VENC_ESTATICA").val().trim() != "" && $("#FEC_VENC_ESTATICA").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_ESTATICA").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_ESTATICA": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. P Estática" }] })
    }
    if ($("#FEC_VENC_COMP_MAG").val().trim() != "" && $("#FEC_VENC_COMP_MAG").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_COMP_MAG").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_COMP_MAG": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. Comp-Mag" }] })
    }
    if ($("#FEC_VENC_VELOCIMETRO").val().trim() != "" && $("#FEC_VENC_VELOCIMETRO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_VELOCIMETRO").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_VELOCIMETRO": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. Velocímetro" }] })
    }
    if ($("#FEC_VENC_ATC").val().trim() != "" && $("#FEC_VENC_ATC").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENC_ATC").parents("span").addClass("valError");
        objData.push({ "FEC_VENC_ATC": [{ ErrorMessage: "Debe ingresar una fecha valida para la Fecha Venc. ATC" }] })
    }
    /*if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar la observación" }] })
    }
    */
    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        $("#divErrorDatosInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosInspeccion"></ul>');
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }

    return flg;
}

function cargaPeru() {
    var ObjPais;
    $.ajax({
        datatype: 'json',
        url: '/ConsultaBandejaInspectorPADM/cargaPeru',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');
            //ObjPais = JsonResponse.Object;
            $("#XPAIS").html('');

            $("#XPAIS").kendoComboBox({
                placeholder: "Seleccione Pais",
                dataTextField: "DESCRIPCION",
                dataValueField: "XPAIS",
                filter: "contains",
                dataSource: JsonResponse.l_Peru,
                open: function () {
                    $("#XPAIS").data("kendoComboBox").value("");
                    $("#XPAIS").data("kendoComboBox").text("");
                },
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            // console.log(JsonResponse.l_Peru);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

function cargaPaises() {
    var ObjPais;
    $.ajax({
        datatype: 'json',
        url: '/ConsultaBandejaInspectorPADM/cargaPaises',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');
            //ObjPais = JsonResponse.Object;
            $("#XPAIS").html('');

            $("#XPAIS").kendoComboBox({
                placeholder: "Seleccione Pais",
                dataTextField: "DESCRIPCION",
                dataValueField: "XPAIS",
                filter: "contains",
                open: function () {
                    $("#XPAIS").data("kendoComboBox").value("");
                    $("#XPAIS").data("kendoComboBox").text("");
                },
                dataSource: JsonResponse.l_Pais,
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            //console.log(JsonResponse.l_Pais);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

$("#btnRegistrarDataInspeccion").bind("click", function () {


    if (validDatosInspeccion()) {

        
        var DATOS_INSPECCION_PA = {
            ID_DATOS_INSPECCION_PA: 0,
            ID_ASIG_INSPECTOR_PA: 0,
            ID_LUGAR_INSP_PA: $('input[name=ID_LUGAR_INSP_PA]:checked').val(),
            ID_LUGAR_TRAMO: 0,
            ID_AERONAVE_PA: 0,
            CONTREGISTRO: 0,
            ID_PAIS: 0,
            ID_ESTADO_INSPECCION_PA: 0,
            INFORME: $("#INFORME").val().trim(),
            OBSERVACION: $("#OBSERVACION").val(),
            FECHA_INICIO_INSPEC: $("#FECHA_INICIO_INSPEC").val(),
            FECHA_FIN_INSPEC: $("#FECHA_FIN_INSPEC").val(),
            FECHA_INFORME: $("#FECHA_INFORME").val(),
            FECHA_CERT_OTOR: $("#FECHA_CERT_OTOR").val(),
            FECHA_CERT_VENC: $("#FECHA_CERT_VENC").val(),
            FECHA_INSPECCION: $("#FECHA_INSPECCION").val(),
            FECHA_INSCRIPCION: $("#FECHA_INSCRIPCION").val(),
            FLG_ESTADO: null,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XPAIS: $("#XPAIS").val().trim(),
            XASIGINSPECTORPA: $("#txtInspectoresx").val().trim(),
            XDATOSINSPECCIONPA: $("#XDATOSINSPECCIONPA").val().trim(),
            XASIGINSPECCIONPA: $("#txtAsignaInspeccion").val().trim(),
            XLUGARINSPPA: 0,
            XLUGARTRAMO: $("#XLUGARTRAMO").data("kendoComboBox").value(),
            MATRICULA: 0,
            NUMERO_SERIE: 0,
            XRAZONSOCIAL: 0,
            XCATEGORIAAERONAVE: 0,
            XDESRAP: 0,
            XESTADOAERONAVE: 0,
            XAERONAVE_PA_BANDEJA: $("#txtAeronavepabandeja").val().trim(),
            XCOUNT: 0,
            XESTADOINSPECCIONPA: $("#XESTADOINSPECCIONPA").val().trim(),
            XCONTREGISTRO: $("#txtContaregistro").val().trim(),
            XAERONAVEPA: $("#txtAeronave").val().trim(),
            XID_SITUACION_AERONAVE_PA: $("#XID_SITUACION_AERONAVE_PA").data("kendoComboBox").value(),
            XID_AERODROMO: $("#XID_AERODROMO").data("kendoComboBox").value(),
            XFEC_VENC_PESO_BAL: $("#FEC_VENC_PESO_BAL").val(),
            XFEC_VENC_ALTIMERO: $("#FEC_VENC_ALTIMERO").val(),
            XFEC_VENC_ESTATICA: $("#FEC_VENC_ESTATICA").val(),
            XFEC_VENC_COMP_MAG: $("#FEC_VENC_COMP_MAG").val(),
            XFEC_VENC_VELOCIMETRO: $("#FEC_VENC_VELOCIMETRO").val(),
            XFEC_VENC_ATC: $("#FEC_VENC_ATC").val(),
            FEC_CANCELACION: $("#FEC_CANCELACION").val(),
            DOC_CANCELACION: $("#DOC_CANCELACION").val(),
            OBS_REG_INSCRIP_ORLC: $("#OBS_REG_INSCRIP_ORLC").val()
        }


        console.log(DATOS_INSPECCION_PA);



        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ConsultaBandejaInspectorPADM/SaveRegistraDatosInspeccion',
            type: 'POST',
            data: JSON.stringify({ objDatosInspeccion: DATOS_INSPECCION_PA, objPersonaJuridica: $('#txtPersonaJuridica').val() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", data.errores);
                } else {
                    $("#contenedorModalDataInspec").modal('hide');
                    //cargarGridListaInspecciones();
                    //reload();
                    $("#contenedor").modal('hide');
                    $("#btnBuscarConsultaInspector").click();
                    //cargarGridConsultaInspector();


                    //window.location = window.location;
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

$(document).ready(function () {

    var d = new Date();
    var n = d.getMonth();
    //console.log(n+1);
    var aaaa = d.getFullYear() - 17;
    //var mm = n + 1;

    $("#NUMERO_DOCUMENTO_C").focus();

    $(".selectKombo").css("width", "100%").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        placeholder:"[SELECCIONE]",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_CTDOCUMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        placeholder: "[SELECCIONE]",
        change: function () {
            var cmb = this;

            if (TestConection())
            {

                ClearInputDNI();

                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#XID_CTDOCUMENTO").data("kendoComboBox").value()) != "" && $("#XID_CTDOCUMENTO").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/Trabajador/EvaluaTDoc',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                xid_TipoDocumento: $.trim($("#XID_CTDOCUMENTO").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                $("#NUMERO_DOCUMENTO_C").val('');
                                $("#NUMERO_DOCUMENTO_C").focus();

                                if (!data.rpta)
                                {
                                    $("#contenedor").modal('hide');
                                    bootbox.alert(data.errores); 
                                }
                                else {

                                    /*PROPIEADES DEL INPUT*/
                                    $("#NUMERO_DOCUMENTO_C").attr('maxlength', data.max_caracter);
                                    $("#NUMERO_DOCUMENTO_C").attr('minlength', data.min_caracter);
                                    $("#NUMERO_DOCUMENTO_C").attr('data-valid', data.data_valid);

                                    if(data.flg_consulta)
                                        $("#ConsultaDNI").show();
                                    else
                                        $("#ConsultaDNI").hide();
                                }
                                    

                                    

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });
                    }
                }
            }
        }
    });
    
    $("#XID_CDEPARTAMENTO").change(function () {
        ChangeDepartamento();
    });

    $("#XID_CPROVINCIA").change(function () {
        ChangeProvincia();
    });

    $("#FECHA_NACIMIENTO_C").css("width", "100%").kendoDatePicker({
        //min: new Date(aaaa, parseInt(mm) - 1, 1),
        //max: new Date(aaaa, mm, 0),
        max: new Date(aaaa, parseInt(12), 0),
        //max: new Date(today),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#FECHA_NACIMIENTO_C").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#btnGrabarTrabajador").click(function (e) {

        $(".valError").removeClass("valError");

            //Datos de la Persona Natural
            var oPersonaNatural = {
                XPERSONANATURAL: '0',
                NOMBRE: $("#NOMBRES_C").val(),
                APELLIDO_PATERNO: $("#APELLIDO_PATERNO_C").val(),
                APELLIDO_MATERNO: $("#APELLIDO_MATERNO_C").val(),
                XID_TIPO_DOCUMENTO: $("#XID_CTDOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO_C").val(),
                CORREO: $("#CORREO_C").val(),
                TELEFONO: $("#TELEFONO_C").val(),
                TELEFONO_ADICIONAL: $("#TELEFONO_ADICIONAL_C").val(),
                DIRECCION: $("#DIRECCION_C").val(),
                XID_CDEPARTAMENTO: $("#XID_CDEPARTAMENTO").val(),
                FECHA_NACIMIENTO: $("#FECHA_NACIMIENTO_C").val(),
                FLG_ESTADO: true,
                XTIPOGENERO: $('#XID_CGENERO').val(),
                XTIPOESTADOCIVIL: $('#XID_CESTADOCIVIL').val(),
                XPAIS: $('#XID_CPAIS').val(),
                XID_NACIONALIDAD: $('#XID_CNACIONALIDAD').val(),
                XDEPARTAMENTO: $('#XID_CDEPARTAMENTO').val(),
                XPROVINCIA: $('#XID_CPROVINCIA').val(),
                XDISTRITO: $('#XID_CDISTRITO').val()

            };

        //Datos del Trabajador
            var Trabajador = {
                ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value(),
                ID_DIRECCION_MTC: $("#ID_DIRECCION_MTC").data("kendoComboBox").value(),
                ID_CARGO_DGAC: $("#ID_CARGO_DGAC").data("kendoComboBox").value(),
                ID_ESPECIALIDAD: $("#ID_ESPECIALIDAD").data("kendoComboBox").value(),
                ID_TIPO_CONTRATO: $("#ID_TIPO_CONTRATO").data("kendoComboBox").value(),
                FEC_CONTRATO: $('#FEC_CONTRATO').val(),
                FEC_FIN: $('#FEC_FIN').val(),
                NUM_CAS: $('#NUM_CAS').val(),
                NUM_CONTRATO: $('#NUM_CONTRATO').val()
            };


            console.log(oPersonaNatural);
            console.log(Trabajador);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Trabajador/SaveTrabajadorDGAC',
                type: 'POST',
                data: JSON.stringify({
                    oPersonaNatural: oPersonaNatural,
                    Trabajador: Trabajador
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        cargarTrabajadorDGAC();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });



    });




    //Consulta documento DNI
    $("#ConsultaDNI").click(function () {
        var DNI = $.trim($("#NUMERO_DOCUMENTO_C").val());
        if (DNI == "") {
            bootbox.alert("<b>Numero de documento no valido.</b>");
        } else {
            $.ajax({
                dataType: "json",
                url: "/Contacto/ServicioReniec",
                data: {
                    NUMERO_DOCUMENTO: DNI
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    $("#APELLIDO_PATERNO_C").focus();

                    if (!data.rpta) {
                        bootbox.alert(data.errores);
                        LimpiarCampos();
                    } else {
                        var PERSONA_NATURAL = data.data;
                        $("#div_UBIGEO").show();
                        $("#div_EstCivil").show();
                        $("#data_UBIGEO").html(PERSONA_NATURAL.UBIGEO);
                        $("#data_EstCivil").html(PERSONA_NATURAL.ESTADO_CIVIL);
                        $("#APELLIDO_PATERNO_C").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                        $("#APELLIDO_MATERNO_C").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                        $("#NOMBRES_C").val(PERSONA_NATURAL.NOMBRE);
                        $("#DIRECCION_C").val(PERSONA_NATURAL.DIRECCION);

                        if ($.trim(PERSONA_NATURAL.XTIPOESTADOCIVIL).length > 0)
                            $("#XID_CESTADOCIVIL").data("kendoComboBox").value(PERSONA_NATURAL.XTIPOESTADOCIVIL);
                            //$("#XID_CESTADOCIVIL").val(PERSONA_NATURAL.XTIPOESTADOCIVIL);

                        DisabledInputSearchDNI();
                    }
                    desbloqObject();
                }
            });
        }
    });

    $("#RefreshConsulta").click(function () {
        LimpiarCampos();
    });

});

function TestConection() {
    var flg = false;
    $.ajax({
        dataType: "json",
        url: "/TramiteOnline/TestConnection",
        async: false,
        success: function (data) {
            flg =  true;
        }
    });

    return flg;
}
    
  
function LimpiarCampos() {
    EnabledInputSearchDNI();
    ClearInputDNI();
    ClearInputAll();
}

function DisabledInputSearchDNI() {
    $("#XID_CTDOCUMENTO").data("kendoComboBox").enable(false);
    $("#NUMERO_DOCUMENTO_C").prop('disabled', true);
    $("#APELLIDO_PATERNO_C").prop('disabled', true);
    $("#APELLIDO_MATERNO_C").prop('disabled', true);
    $("#NOMBRES_C").prop('disabled', true);
    $("#DIRECCION_C").prop('disabled', true);
}

function EnabledInputSearchDNI() {
    $("#XID_CTDOCUMENTO").data("kendoComboBox").enable(true);
    $("#NUMERO_DOCUMENTO_C").prop('disabled', false);
    $("#APELLIDO_PATERNO_C").prop('disabled', false);
    $("#APELLIDO_MATERNO_C").prop('disabled', false);
    $("#NOMBRES_C").prop('disabled', false);
    $("#DIRECCION_C").prop('disabled', false);
}

function ClearInputDNI() {
    $("#NUMERO_DOCUMENTO_C").val('');
    $("#APELLIDO_PATERNO_C").val('');
    $("#APELLIDO_MATERNO_C").val('');
    $("#NOMBRES_C").val('');
    $("#DIRECCION_C").val('');

    $("#NUMERO_DOCUMENTO_C").focus();
    $("#data_UBIGEO").html('');
    $("#div_UBIGEO").hide();

    $("#data_EstCivil").html('');
    $("#div_EstCivil").hide();
}

function ClearInputAll() {
    $("#XID_CGENERO").data("kendoComboBox").value('');
    $("#XID_CESTADOCIVIL").data("kendoComboBox").value('');
    $("#TELEFONO_C").val(''); 
    $("#TELEFONO_ADICIONAL_C").val('');
    $("#CORREO_C").val('');
    $("#FECHA_NACIMIENTO_C").val('');

    $("#XID_CPAIS").data("kendoComboBox").value('');
    $("#XID_CNACIONALIDAD").data("kendoComboBox").value('');
    $("#XID_CDEPARTAMENTO").val('');
    CargarProvincia('');
}


function validDatosContactoPNatural() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_NACIMIENTO_C").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_NACIMIENTO_C").parents("span").addClass("valError");
        objData.push({ "FECHA_NACIMIENTO_C": [{ ErrorMessage: "Debe ingresar la Fecha de Nacimiento" }] })
    }

    if (flg) {
        $("#divErrorPersonaNatural").hide();
    }
    else {
        $("#divErrorPersonaNatural").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPersonaNatural"></ul>');
        errorAddJS("divErrorPersonaNatural", "ulListaErrorPersonaNatural", objData)
    }

    return flg;
}



//Change Departamento
function ChangeDepartamento() {
    //alert($("#XID_CDEPARTAMENTO").val());
    CargarProvincia($("#XID_CDEPARTAMENTO").val());
}

//Change Provincia
function ChangeProvincia() {
    CargarDistrito($("#XID_CPROVINCIA").val());
}

//Cargar Datos de Provincia
function CargarProvincia(depart) {
    var departamento = depart;
    var data;
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PersonaNatural/CargarProvincia',
        type: 'POST',
        data: JSON.stringify({ XDEPARTAMENTO: departamento }),
        beforeSend: function () {

        },
        success: function (JsonResponse) {

            data = JsonResponse.l_GENM_PROVINCIA;
            $("#XID_CPROVINCIA").find('option').remove();
            $('#XID_CPROVINCIA').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));
            $.each(data, function (index, value) {
                $('#XID_CPROVINCIA').append($('<option>', {
                    value: value.XID_CPROVINCIA,
                    text: value.DESCRIPCION
                }));
            });

            $("#XID_CPROVINCIA").removeAttr("disabled");

            //Limpiamos distrito
            $("#XID_CDISTRITO").find('option').remove();
            $('#XID_CDISTRITO').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

//Cargar Datos de Distrito
function CargarDistrito(provin) {
    var provincia = provin;
    var data;
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PersonaNatural/CargarDistrito',
        type: 'POST',
        data: JSON.stringify({ XPROVINCIA: provincia }),
        beforeSend: function () {
        },
        success: function (JsonResponse) {
            data = JsonResponse.l_GENM_DISTRITO;

            $("#XID_CDISTRITO").find('option').remove();
            $('#XID_CDISTRITO').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));
            $.each(data, function (index, value) {
                $('#XID_CDISTRITO').append($('<option>', {
                    value: value.XID_CDISTRITO,
                    text: value.DESCRIPCION
                }));
            });
            $("#XID_CDISTRITO").removeAttr("disabled");
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}
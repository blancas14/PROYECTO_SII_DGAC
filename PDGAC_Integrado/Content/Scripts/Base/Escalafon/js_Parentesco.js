$(document).ready(function () {

    if ($("#Id_Pasaporte").val() != 2 )
    {
        $("#ConsultaDNI").show();
    }


    $('#FLG_RESPONSABLE').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#XID_TIPO_DOCUMENTO").change(function () {
        debugger;
        if($.trim($(this).val()).length>0){
            EvaluTipoDocumento($(this).val());
            $("#NUMERO_DOCUMENTO").val('');
            $("#APELLIDO_PATERNO").val('');
            $("#APELLIDO_MATERNO").val('');
            $("#NOMBRES").val('');
            $("#DIRECCION").val('');
            $("#XID_ESTADOCIVIL").val('');

            var id = $(this).val();
            var _pass = $("#Id_Pasaporte").val()

            if (id == _pass) {
                $("#ConsultaDNI").attr("disabled", "disabled");
                $("#ConsultaDNI").hide();
            } else {
                $("#ConsultaDNI").removeAttr("disabled");
                $("#ConsultaDNI").show();
            }

            $("#NUMERO_DOCUMENTO").focus();
        }
        else
            $("#ConsultaDNI").hide();

        
    });


    $("#ConsultaDNI").click(function () {
        var DNI = $.trim($("#NUMERO_DOCUMENTO").val());
        var TIPO_DOC = $.trim($("#XID_TIPO_DOCUMENTO").val());
        if (DNI == "") {
            bootbox.alert("<b>Numero de documento no valido.</b>");
        } else {
            $.ajax({
                dataType: "json",
                url: "/Escalafon/ServiciosDoc",
                data: {
                    NUMERO_DOCUMENTO: DNI,
                    XID_TIPO_DOCUMENTO: TIPO_DOC,
                    XPERSONANATURAL: $("#XID_CONOCIDO_PARENTESCO").val()

                },
                beforeSend: function () {
                    bloquoteObject();
                    $("#ConsultaDNI").attr("disabled", false);
                },
                success: function (data) {

                    if (!data.rpta) {
                        if (!data.flg_consulta) {
                            bootbox.alert('<h5 class="text-primary">SII-DGAC</h5>' + data.errores);
                        }
                        else {
                            bootbox.alert('SII-DGAC<br>Ocurrio un error al procesar su solicitud');
                            //ErrorAddJSHtmlPVN("div_doc", data.errores);
                            $("#APELLIDO_PATERNO").val('');
                            $("#APELLIDO_MATERNO").val('');
                            $("#NOMBRES").val('');
                            $("#DIRECCION").val('');
                            $("#DIRECCION_RENIEC").val('');
                            $("#div_UBIGEO").hide();
                            $("#data_UBIGEO").html('');
                            ("#data_CIVIL").html('');
                        }

                    } else {
                        var PERSONA_NATURAL = data.data;
                        $("#APELLIDO_PATERNO").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                        $("#APELLIDO_MATERNO").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                        $("#NOMBRES").val(PERSONA_NATURAL.NOMBRE);
                        $("#DIRECCION").val(PERSONA_NATURAL.DIRECCION_RENIEC);
                        $("#DIRECCION_RENIEC").val(PERSONA_NATURAL.DIRECCION_RENIEC);
                        $("#div_UBIGEO").show();
                        $("#data_UBIGEO").html(PERSONA_NATURAL.UBIGEO);
                        $("#data_CIVIL").html(PERSONA_NATURAL.XTIPOESTADOCIVIL);
                    }

                    $("#ConsultaDNI").attr("disabled", false);
                    desbloqObject();
                }
            });
        }
    });

    $(".selectKombo").css("width", "100%").kendoComboBox({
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

    $("#APELLIDO_PATERNO").focus();

    $("#XDEPARTAMENTO").change(function () {
        ChangeDepartamento();
    });
    $("#XPROVINCIA").change(function () {
        ChangeProvincia();
    });

    $("#FECHA_NACIMIENTO").kendoDatePicker();

    /*
    $("#btnGrabarContacto").click(function (e) {

        if (validDatosContactoPNCargo()) {

            bootbox.confirm("¿Desea grabar a la nueva persona?", function (res) {
                if (res) {
                    var oContactoPNatural = {
                        ID_PERSONA_NATURAL_C: $("#ID_PERSONA_NATURAL_C").val(),
                        XID_CPNATURAL: $("#XID_CPNATURAL").val(),
                        NOMBRES_C: $("#NOMBRES_C").val(),
                        APELLIDO_PATERNO_C: $("#APELLIDO_PATERNO_C").val(),
                        APELLIDO_MATERNO_C: $("#APELLIDO_MATERNO_C").val(),
                        XID_CTDOCUMENTO: $("#XID_CTDOCUMENTO").val(),
                        NUMERO_DOCUMENTO_C: $("#NUMERO_DOCUMENTO_C").val(),
                        CORREO_C: $("#CORREO_C").val(),
                        TELEFONO_C: $("#TELEFONO_C").val(),
                        DIRECCION_C: $("#DIRECCION_C").val(),
                        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
                        FECHA_NACIMIENTO_C: $("#FECHA_NACIMIENTO_C").val(),

                        FLG_ESTADO_C: $('#FLG_ESTADO_C').is(':checked') == true ? true : false,
                        ID_USUARIO_REG_C: $("#ID_USUARIO_REG_C").val(),
                        FEC_REG_C: $("#FEC_REG_C").val(),
                        ID_USUARIO_ACT_C: $("#ID_USUARIO_ACT_C").val(),
                        FEC_ACT_C: $("#FEC_ACT_C").val(),
                        TELEFONO_ADICIONAL_C: $("#TELEFONO_ADICIONAL_C").val(),

                        XID_CGENERO: $('#XID_CGENERO').val(),
                        XID_CESTADOCIVIL: $('#XID_CESTADOCIVIL').val(),
                        XID_CPAIS: $('#XID_CPAIS').val(),
                        XDEPARTAMENTO: $('#XDEPARTAMENTO').val(),
                        XPROVINCIA: $('#XPROVINCIA').val(),
                        XDISTRITO: $('#XDISTRITO').val(),
                        XID_CNACIONALIDAD: $('#XID_CNACIONALIDAD').val(),
                        XCARGO: $('#XCARGO').data("kendoComboBox").value()
                    };

                    var XPERSONAJURIDICA = $("#XPERSONAJURIDICA").val();

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Contacto/SaveAddContacto',
                        type: 'POST',
                        data: JSON.stringify({ oContactoPNatural: oContactoPNatural, XPERSONAJURIDICA: XPERSONAJURIDICA }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                $(".div_reniec").hide();
                                $(".div_info").hide();
                                errorAddModelo("divErrorPersonaNatural", "ulListaErrorPersonaNatural", data.errores);
                            } else {
                                $("#contenedor").modal('hide');
                                cargarGridContacto();
                                //bootbox.alert("Se procedio a registrar el contacto");
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                    });
                }
            });
        }
    });
    */



    $("#NUEVO_FAMILIAR").submit(function (e) {
        debugger;

        $(".valError").removeClass("valError");

        var formData = new FormData(document.getElementById("NUEVO_FAMILIAR"));
        var _XPERSONANATURAL = $("#XPERSONANATURAL").val();
        var _XID_TRABAJADOR = $("#XID_TRABAJADOR").val();
        var _XID_CONOCIDO_PARENTESCO = $("#XID_CONOCIDO_PARENTESCO").val();

        formData.append("XPERSONANATURAL", _XPERSONANATURAL);
        formData.append("XID_TRABAJADOR", _XID_TRABAJADOR);
        formData.append("XID_CONOCIDO_PARENTESCO", _XID_CONOCIDO_PARENTESCO);

        e.preventDefault();

        $.ajax({
            type: 'POST',
            url: "/Escalafon/SaveFamiliar",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    $('.contenedor').modal('hide');
                    ajaxGrid.Refresh();
                    addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
                }
                desbloqObject();
            }
        });
    });


});


function validDatosContactoPNatural() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_NACIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_NACIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_NACIMIENTO": [{ ErrorMessage: "Debe ingresar la Fecha de Nacimiento" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}


//Change Departamento
function ChangeDepartamento() {
    //alert($("#XDEPARTAMENTO").val());
    CargarProvincia($("#XDEPARTAMENTO").val());
}

//Change Provincia
function ChangeProvincia() {
    CargarDistrito($("#XPROVINCIA").val());
}

//Cargar Datos de Provincia
function CargarProvincia(depart) {
    var departamento = depart;
    console.log(departamento);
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
            console.log(data);
            $("#XPROVINCIA").find('option').remove();
            $('#XPROVINCIA').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));

            $("#XDISTRITO").find('option').remove();
            $('#XDISTRITO').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));

            $.each(data, function (index, value) {
                $('#XPROVINCIA').append($('<option>', {
                    value: value.XPROVINCIA,
                    text: value.DESCRIPCION
                }));
            });

            $("#XPROVINCIA").removeAttr("disabled");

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

            $("#XDISTRITO").find('option').remove();
            $('#XDISTRITO').append($('<option>', {
                value: '',
                text: '[SELECCIONE]'
            }));
            $.each(data, function (index, value) {
                $('#XDISTRITO').append($('<option>', {
                    value: value.XDISTRITO,
                    text: value.DESCRIPCION
                }));
            });
            $("#XDISTRITO").removeAttr("disabled");
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

function EvaluTipoDocumento(tipo_documento) {
    $.ajax({
        dataType: "json",
        url: "/Escalafon/EvaluaTipoDoc",
        data: {
            XID_TIPO_DOCUMENTO: tipo_documento
        },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            /*PROPIEADES DEL INPUT*/
            $("#NUMERO_DOCUMENTO").attr('maxlength', data.max_caracter);
            $("#NUMERO_DOCUMENTO").attr('minlength', data.min_caracter);
            $("#NUMERO_DOCUMENTO").attr('data-valid', data.data_valid);
            desbloqObject();
        }
    });
}
$(document).ready(function () {
    $(window).load(function () {

        $("#ConsultaDNI").click(function () {
            var DNI = $.trim($("#NUMERO_DOCUMENTO").val());
            var TIPO_DOC = $.trim($("#XID_TIPO_DOCUMENTO").val());
            if (DNI == "") {
                bootbox.alert("<b>Numero de documento no valido.</b>");
            } else {
                $.ajax({
                    dataType: "json",
                    url: "/PersonaNatural/Servicios",
                    data: {
                        NUMERO_DOCUMENTO: DNI,
                        TIPO_DOCUMENTO: TIPO_DOC
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        $("#APELLIDO_PATERNO").focus();

                        $("#data_UBIGEO").html('');
                        $("#APELLIDO_PATERNO").val('');
                        $("#APELLIDO_MATERNO").val('');
                        $("#NOMBRE").val('');
                        $("#DIRECCION").val('');
                        $("#XID_CESTADOCIVIL").val('');
                        if (!data.rpta) {
                            $("#div_error_RENIEC").show();
                            $("#mesage_RENIEC").html(data.errores);
                            if (!data.flg_conexion) {
                                $("#APELLIDO_PATERNO").val('');
                                $("#APELLIDO_MATERNO").val('');
                                $("#NOMBRE").val('');
                                $("#DIRECCION").val('');
                                $("#APELLIDO_PATERNO").prop('readonly', false);
                                $("#APELLIDO_MATERNO").prop('readonly', false);
                                $("#NOMBRE").prop('readonly', false);
                            } 
                        } else {
                            var PERSONA_NATURAL = data.data;
                            $("#div_UBIGEO").show();
                            $("#data_UBIGEO").html(PERSONA_NATURAL.UBIGEO);
                            $("#APELLIDO_PATERNO").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                            $("#APELLIDO_MATERNO").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                            $("#NOMBRE").val(PERSONA_NATURAL.NOMBRE);
                            $("#DIRECCION").val(PERSONA_NATURAL.DIRECCION);

                            if ($.trim(PERSONA_NATURAL.XTIPOESTADOCIVIL).length > 0)
                                $("#XID_CESTADOCIVIL").val(PERSONA_NATURAL.XTIPOESTADOCIVIL);
                        }
                        desbloqObject();
                    }
                });
            }
        });

        $("#XDEPARTAMENTO").change(function () {
            ChangeDepartamento();
        });
        $("#XPROVINCIA").change(function () {
            ChangeProvincia();
        });

        $("#APELLIDO_PATERNO").blur(function () {
            console.log('www');
            var apellido_pat = $("#APELLIDO_PATERNO").val().trim();
            var apellido_mat = $("#APELLIDO_MATERNO").val().trim();
            var nombre = $("#NOMBRE").val().trim().charAt(0);
        
            var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"
        
            $("#CORREO").val(total_name.toLowerCase());
        });

        $("#APELLIDO_MATERNO").blur(function () {
            console.log('www');
            var apellido_pat = $("#APELLIDO_PATERNO").val().trim();
            var apellido_mat = $("#APELLIDO_MATERNO").val().trim();
            var nombre = $("#NOMBRE").val().trim().charAt(0);

            var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"

            $("#CORREO").val(total_name.toLowerCase());
        });

        $("#NOMBRE").blur(function () {
            console.log('www');
            var apellido_pat = $("#APELLIDO_PATERNO").val().trim();
            var apellido_mat = $("#APELLIDO_MATERNO").val().trim();
            var nombre = $("#NOMBRE").val().trim().charAt(0);

            var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"

            $("#CORREO").val(total_name.toLowerCase());
        });

        

    });

});


//Change Departamento
function ChangeDepartamento() {
    //alert($("#cbxDepartamento").val());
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
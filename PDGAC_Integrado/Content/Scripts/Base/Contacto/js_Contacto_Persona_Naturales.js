$(document).ready(function () {
    $(window).load(function () {
        //alert('manuel');

        $("#XID_CDEPARTAMENTO").change(function () {
            ChangeDepartamento();
        });
        $("#XID_CPROVINCIA").change(function () {
            ChangeProvincia();
        });

    });
    $("#APELLIDO_PATERNO_C").focus();

    $("#ConsultaDNI").click(function () {
        var DNI = $.trim($("#NUMERO_DOCUMENTO_C").val());
        var TIPO_DOC = $.trim($("#XID_CTDOCUMENTO").val());
        if (DNI == "") {
            bootbox.alert("<b>Numero de documento no valido.</b>");
        } else {
            $.ajax({
                dataType: "json",
                url: "/Contacto/ServicioReniec",
                data: {
                    NUMERO_DOCUMENTO: DNI,
                    TIPO_DOCUMENTO: TIPO_DOC
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    $("#APELLIDO_PATERNO_C").focus();

                    $("#data_UBIGEO").html('');
                    $("#APELLIDO_PATERNO_C").val('');
                    $("#APELLIDO_MATERNO_C").val('');
                    $("#NOMBRES_C").val('');
                    $("#DIRECCION_C").val('');
                    $("#XID_CESTADOCIVIL").val('');

                    if (!data.rpta) {
                        $("#div_error_RENIEC").show();
                        $("#mesage_RENIEC").html(data.errores);
                    } else {
                        var PERSONA_NATURAL = data.data;
                        $("#div_UBIGEO").show();
                        $("#data_UBIGEO").html(PERSONA_NATURAL.UBIGEO);
                        $("#APELLIDO_PATERNO_C").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                        $("#APELLIDO_MATERNO_C").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                        $("#NOMBRES_C").val(PERSONA_NATURAL.NOMBRE);
                        $("#DIRECCION_C").val(PERSONA_NATURAL.DIRECCION);

                        if ($.trim(PERSONA_NATURAL.XTIPOESTADOCIVIL).length > 0)
                            $("#XID_CESTADOCIVIL").val(PERSONA_NATURAL.XTIPOESTADOCIVIL);
                    }
                    desbloqObject();
                }
            });
        }
    });

});

$("#APELLIDO_PATERNO_C").blur(function () {

    var apellido_pat = $("#APELLIDO_PATERNO_C").val().trim();
    var apellido_mat = $("#APELLIDO_MATERNO_C").val().trim();
    var nombre = $("#NOMBRES_C").val().trim().charAt(0);

    var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"

    $("#CORREO_C").val(total_name.toLowerCase());
});

$("#APELLIDO_MATERNO_C").blur(function () {

    var apellido_pat = $("#APELLIDO_PATERNO_C").val().trim();
    var apellido_mat = $("#APELLIDO_MATERNO_C").val().trim();
    var nombre = $("#NOMBRES_C").val().trim().charAt(0);

    var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"

    $("#CORREO_C").val(total_name.toLowerCase());
});

$("#NOMBRES_C").blur(function () {

    var apellido_pat = $("#APELLIDO_PATERNO_C").val().trim();
    var apellido_mat = $("#APELLIDO_MATERNO_C").val().trim();
    var nombre = $("#NOMBRES_C").val().trim().charAt(0);

    var total_name = apellido_pat + apellido_mat + nombre + "@gmail.com"

    $("#CORREO_C").val(total_name.toLowerCase());
});
//Change Departamento
function ChangeDepartamento() {
    alert($("#XID_CDEPARTAMENTO").val());
    CargarProvincia($("#XID_CDEPARTAMENTO").val());
}

//Change Provincia
function ChangeProvincia() {
    CargarDistrito($("#XID_CPROVINCIA").val());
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
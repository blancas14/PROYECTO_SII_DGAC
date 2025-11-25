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

$('#txtBuscarNombreCompleto').typeahead({
    source: function (query, process) {
        if (query.length > 2) {
            return $.getJSON(
                '/Contacto/ListarPersonas',
                { filtro: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);

                });
        }
    },

    displayText: function (item) { return item.label; },
    updater: function (item) {
        //Guardar el valor en hidden 
        console.log("'" + item.value + "' selected.");
        $("#XPERSONA_NATURAL").val(item.value);
        var tipo = "contacto";
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AeronavePADM/ConsultarPersona',
            type: 'POST',
            data: JSON.stringify({ Index: item.value }),// { PersonaNatural: $("#XPERSONA_NATURAL").val().trim() },
            beforeSend: function () {
                //bloquoteModal('frmCiudad');
            },
            success: function (JsonResponse) {
                var data = JsonResponse.o_GenmPersonaNatural;
               
                $("#XID_CTDOCUMENTO").val(data.XID_TIPO_DOCUMENTO);
                $("#NUMERO_DOCUMENTO_C").val(data.NUMERO_DOCUMENTO);
                $("#XID_CGENERO").val(data.XTIPOGENERO);
                $("#XID_CESTADOCIVIL").val(data.XTIPOESTADOCIVIL);
                $("#APELLIDO_PATERNO_C").val(data.APELLIDO_PATERNO);
                $("#APELLIDO_MATERNO_C").val(data.APELLIDO_MATERNO);
                $("#NOMBRES_C").val(data.NOMBRE);
                $("#DIRECCION_C").val(data.DIRECCION);
                $("#TELEFONO_C").val(data.TELEFONO);
                $("#TELEFONO_ADICIONAL_C").val(data.TELEFONO_ADICIONAL);
                $("#CORREO_C").val(data.CORREO);
                $("#FECHA_NACIMIENTO_C").val(from[0] + "/" + from[1] + "/" + from[2]);
                $("#XID_CPAIS").val(data.XPAIS);
                $("#XID_CNACIONALIDAD").val(data.XID_NACIONALIDAD);
                $("#XID_CDEPARTAMENTO").val(data.XDEPARTAMENTO);
                

                $("#XID_CPROVINCIA").find('option').remove();
                $('#XID_CPROVINCIA').append($('<option>', {
                    value: '',
                    text: '[SELECCIONE]'
                }));
                $.each(data.T_GENM_PROVINCIA, function (index, value) {
                    $('#XID_CPROVINCIA').append($('<option>', {
                        value: value.XID_CPROVINCIA,
                        text: value.DESCRIPCION
                    }));
                });

                $("#XID_CDISTRITO").find('option').remove();
                $('#XID_CDISTRITO').append($('<option>', {
                    value: '',
                    text: '[SELECCIONE]'
                }));
                $.each(data.T_GENM_DISTRITO, function (index, value) {
                    $('#XID_CDISTRITO').append($('<option>', {
                        value: value.XID_CDISTRITO,
                        text: value.DESCRIPCION
                    }));
                });
                
                $("#XID_CPROVINCIA").val(data.XPROVINCIA);
                $("#XID_CDISTRITO").val(data.XDISTRITO);


                $("#ContactoRepre_XCONTACTO").val("");
                $("#ContactoRepre_NOMBRE_COMPLETO").val("");
                $("#ContactoRepre_CARGO_DESCRIPCION").val("");
                $("#ContactoRepre_CORREO").val("");
                $("#ContactoRepre_TELEFONO").val("");

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });

        return item.label;
    }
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
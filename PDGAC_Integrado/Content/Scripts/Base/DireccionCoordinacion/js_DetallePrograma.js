


$(document).ready(function () {
    $(window).load(function () {


    });

    CargaCursos();

    $("#btnRemoveCurso").on("click", function (e) {
        e.preventDefault();

        var url = $(this).attr("data-url");
        if (url == null || $.trim(url).length == 0)
            return bootbox.alert("No tiene seleccionado ningun curso");
        else {
            bootbox.confirm("¿Estas seguro de deshabilitar el curso?", function (result) {
                if (result) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            $(".div_DataTemario").html('');
                            $(".div_temario").hide();
                            $(".div_funciones").hide();
                            CargaCursos();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        $(".div_cursos").html("Request Failed: " + err);
                        desbloqObject();
                    });
                }
            });
        }
        
    });

    $("#btnRemoveTema").on("click", function (e) {
        e.preventDefault();

        var url = $(this).attr("data-url");
        if (url == null || $.trim(url).length == 0)
            return bootbox.alert("No tiene seleccionado ningun temario");
        else {
            bootbox.confirm("¿Estas seguro de deshabilitar el Tema?", function (result) {
                if (result) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            CargaDatail_Temario($('input[name="RbtnCursos"]:checked').val())
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        $(".div_cursos").html("Request Failed: " + err);
                        desbloqObject();
                    });
                }
            });
        }

    });

});



function SelectTemario(data) {
    var XID_DPROGRAMA_ESPECIALIDAD = $('input[name="RbtnCursos"]:checked').val();
    var XID_CURSO_ESPECIALIDAD = $('input[name="RbtnTemario"]:checked').val();
    $("#btnEditTema").attr("data-url", "/DireccionCoordinacion/TemarioCurso?XID_DPROGRAMA_ESPECIALIDAD=" + XID_DPROGRAMA_ESPECIALIDAD + "&XID_CURSO_ESPECIALIDAD=" + XID_CURSO_ESPECIALIDAD);
    $("#btnRemoveTema").attr("data-url", "/DireccionCoordinacion/DeleteTemario?XID_CURSO_ESPECIALIDAD=" + XID_CURSO_ESPECIALIDAD);
}

function CargaTemario(data) {
    $.ajax({
        dataType: "json",
        url: "/DireccionCoordinacion/TestConnection",
        async:false,
        success: function (Response) {
            MuestraTemario(data);
            MuestraFunciones(data);
        }
    });
    
}

function MuestraFunciones(data) {
    $(".div_funciones").show();
    //$(".div_Datafunciones").html(data);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DireccionCoordinacion/ListarEspecialidadesAsoc',
        type: 'POST',
        data: JSON.stringify({ XID_DPROGRAMA_CAPACITACION: data }),
        beforeSend: function () {
            $(".div_Datafunciones").html("Cargando...")
        },
        success: function (Response) {
            $(".div_Datafunciones").html(Response.String_Espec);
            
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        $(".div_Datafunciones").html("Request Failed: " + err);
        desbloqObject();
    });
}

function MuestraTemario(data) {
    $("#btnEditCurso").attr("data-url", "/DireccionCoordinacion/CursoEspecialidad?XID_DPROGRAMA_ESPECIALIDAD=" + data);
    $("#btnRemoveCurso").attr("data-url", "/DireccionCoordinacion/DeleteCurso?XID_DPROGRAMA_ESPECIALIDAD=" + data);

    $("#btnEditTema").attr("data-url", "");
    $("#btnRemoveTema").attr("data-url", "");

    $("#btnEditFuncion").attr("data-url", "/DireccionCoordinacion/EspecialidadDip?XID_DPROGRAMA_CAPACITACION=" + data);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DireccionCoordinacion/ListaTemario',
        type: 'POST',
        data: JSON.stringify({ XID_DPROGRAMA_ESPECIALIDAD: data }),
        beforeSend: function () {
            bloquoteDiv(".div_temario");
        },
        success: function (Response) {
            $(".div_DataTemario").html(Response.String_Temario);
            $(".div_temario").show();
            CargaDatail_Temario(Response.XID_DPROGRAMA_ESPECIALIDAD);

            desbloqDiv(".div_temario");
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        $(".div_cursos").html("Request Failed: " + err);
        desbloqObject();
    });
}

function CargaDatail_Temario(data)
{
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DireccionCoordinacion/ListaDetalleTemario',
        type: 'POST',
        data: JSON.stringify({ XID_DPROGRAMA_ESPECIALIDAD: data }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (Response) {
            $(".div_DetailTemario").html(Response.String_Detail);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        $(".div_DetailTemario").html("Request Failed: " + err);
        desbloqObject();
    });
}

function CargaCursos() {
    var _dc = $("#XID_DIRECCION_COORDINACION").val();

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DireccionCoordinacion/ListaCursos',
        type: 'POST',
        data: JSON.stringify({ XID_DIRECCION_COORDINACION: _dc }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $(".div_cursos").html(data.String_Cursos);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        $(".div_cursos").html("Request Failed: " + err);
        desbloqObject();
    });

}
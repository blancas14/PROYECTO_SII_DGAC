$(document).ready(function () {

    $('.filearchivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 3,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //uploadUrl: "/InspeccionListaDSA/FileDiscrepancia",
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'],
    });

    CargarAula();

    $('#guardarPublicacion').submit(function (e) {
        e.preventDefault();

        if ($('#XID_AULA').val() == "") {
            bootbox.alert("Seleccione un aula");
        } else {
            $.ajax({
                url: "/InstructorAvsec/GuardarPublicacion",
                data: new FormData(this),
                method: 'POST',
                processData: false,
                contentType: false,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $('#divErrorArchivo').css('display', 'none');
                    if (!data.rpta) {
                        errorAddModelo('divErrorArchivo', 'ulListaErrorArchivo', data.errores);
                    } else {
                        console.log('1');
                        LimpiarPublicacion()
                        crearPublicacion($('#XID_AULA').val());
                    }
                    desbloqObject();
                },
                error: function (request, status, error) {
                    alert('error');
                    desbloqObject();
                }
            });
        }

        
    });

    //$("#btnSaveComment_12").click(function (e) {
    //    var ident = $(this).attr("identificador");
    //    console.log(ident);

    //});

});

function CargarAula() {
    var datasource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                url: "/InstructorAvsec/ListarAula",
                dataType: 'json',
                cache: false
            }
        },
        schema: {
            model: {
                id: 'id',
                hasChildren: 'hasChildren',
                children: 'items',
                fields: {                    
                    text: 'text',
                }
            }
        }
    });

    var treeview = $("#treeview").kendoTreeView({
        dataSource: datasource,
        select: function (e) {
            var id = $("#treeview").getKendoTreeView().dataItem(e.node).id;
            crearPublicacion(id);
            
        },
        messages: {
            loading: "Cargando..."
        }
    });

}


function crearPublicacion(id) {
    
    $('#XID_AULA').val(id)
    //console.log($("#XID_AULA").val());

    $.ajax({
        type: 'GET',
        url: '/InstructorAvsec/Contenido?Id_Aula=' + $("#XID_AULA").val(),
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divPublicacion').html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });
    
    
}

function crearContenidoPublicado(id) {
    
    if ($.trim(id) != "")
    {
        $('#XID_AULA').val(id)
        //console.log($("#XID_AULA").val());

        $.ajax({
            type: 'GET',
            url: '/InstructorAvsec/GetContenido?Id_Aula=' + $("#XID_AULA").val(),
            datatype: 'json',
            contentType: "application/json",
            type: 'POST',
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //$('#spanHora_38').html('ss');
                var l_resultado = data.resultado;
                //$('#spanHora_38').html(data.resultado);

                $.each(l_resultado, function (index, value) {
                    var res = value.split("*");
                    console.log(res);
                    $('#spanHora_' + res[0]).html(res[1]);
                });

                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });
    }
}


//var myVar = setInterval(function () { crearContenidoPublicado($("#XID_AULA").val()); }, 5000);

function abrirArchivo(Id, nombre) {
    var strRuta = "/InstructorAvsec/DownloadArchivo?";
    strRuta += "Index=" + Id;
    strRuta += "&Nombre=" + nombre;
    window.open(strRuta);
}


$(document).on("click", "#divPublicacion .btnsaveCommentario", function () {

    var ident = $(this).attr("identificador");
    if (validComentario(ident)) {

        var T_GENM_MENSAJE_PUBLICACION = {
            ID_PUBLICACION: ident,
            ID_MENSAJE_ORIGEN: $("#txtComentOrigen_" + ident).val(),
            DESCRIPCION: $("#MENSAJE_" + ident).val(),
            CANTIDAD_MENSAJE: $("#CANTIDAD_MENSAJE_" + ident).html()
        }
        //console.log(T_GENM_MENSAJE_PUBLICACION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InstructorAvsec/SaveComentario',
            type: 'POST',
            data: JSON.stringify({
                o_T_GENM_MENSAJE_PUBLICACION: T_GENM_MENSAJE_PUBLICACION
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $('#divErrorComentario').css('display', 'none');
                if (!data.rpta) {
                    errorAddModelo("divErrorComentario_" + ident, "ulListaErrorComentario_" + ident, data.errores);
                } else {
                    $("#MENSAJE_" + ident).val('');
                    var comentario = "<div class='well'>";
                    comentario += "<div class='media'>";
                    comentario += "<div class='media-left'>";
                    comentario += "<a href='#'>";
                    comentario += "<img class='media-object' alt='' src='/Upload/foto_persona_natural?img=" + data.object.ID_PERSONA_NATURAL + ".jpg' style='width: 64px; height: 64px; border-radius:100%'>";
                    comentario += "</a>";
                    comentario += "</div>";
                    comentario += "<div class='media-body'>";
                    comentario += "<p>" + data.object.DESCRIPCION + "</p>";
                    comentario += "</div>";
                    comentario += "</div>";
                    comentario += "</div>";
                    /*
                    var comentario = $("<div class='media'>")
                        .append("<div class='media-left'>")
                        .append("<a href='#'>")
                        .append("<img class='media-object' alt='' src='/Upload/foto_persona_natural?img='" + data.object.ID_PERSONA_NATURAL + " style='width: 64px; height: 64px; border-radius:100%'>")
                        .append("<div class='media-body'>")
                        .append("<p>Holalala</p>");
                      */  
                    $('#collapseExample_' + data.object.ID_PUBLICACION).append(comentario).fadeIn("slow");
                    $("#CANTIDAD_MENSAJE_" + ident).html(parseInt(data.object.CANTIDAD_MENSAJE) + 1);
                    //$("#MENSAJE_" + ident).val('');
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

function validComentario(id) {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
    if ($("#MENSAJE_" + id).val().trim() == "") {
        flg = false;        
    }

    if (flg) {
        $("#divErrorComentario_" + id).hide();
    }
    else {
        var divError = "divErrorComentario_" + id;        
        var listaError = "ulListaErrorComentario_" + id;
        
        errorAddMessage(divError,listaError, "Debe ingresar un comentario");
    }

    return flg;
}

function LimpiarPublicacion() {
    $("#TITULO").val('');
    $("#MENSAJE").val('');
    $(".fileinput-remove").click();
}
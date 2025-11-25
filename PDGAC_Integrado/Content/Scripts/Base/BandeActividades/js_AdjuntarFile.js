$(document).ready(function () {
    CargarAdjuntos();
});

$("#btnAdjuntarDocumentoDGAC").click(function () {

    $("#divError").hide();

    var formData = new FormData();
    var totalFiles = document.getElementById("NOM_FILE").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("NOM_FILE").files[i];
        formData.append("Documento_Adjunto", file);
    }

    formData.append("XID_RESPUESTA_REUNION", $("#XID_RESPUESTA_REUNION_FILE").val());
    formData.append("DESC_ADJUNTO", $("#DESC_ADJUNTO").val());

    $.ajax({
        type: 'POST',
        url: '/BandeActividades/SaveAdjunto',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {

        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                bootbox.alert("Se Adiciono el documento adjunto Correctamente");

                $("#DESC_ADJUNTO").val('');
                $("#NOM_FILE").val('');
                $("#DESC_ADJUNTO").focus();
                CargarAdjuntos();
            }
        }
    });

});


function CargarAdjuntos() {
    $("#gridArchivos").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandeActividades/ListaAdjuntos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_respuesta_reunion: $('#XID_RESPUESTA_REUNION_FILE').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_ADJUNTO_CERTIF",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RESPUESTA_REUNION: { type: "string" },
                    DESC_ADJUNTO: { type: "string" },
                    STR_FEC_REG: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridArchivos").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                title: "XID_ADJUNTO_CERTIF",
                width: 150,
                hidden: true,
                field: "XID_ADJUNTO_CERTIF"
            }, {
                title: "XID_RESPUESTA_REUNION",
                width: 150,
                hidden: true,
                field: "XID_RESPUESTA_REUNION"
            }, {
                title: "<div align='center'>NOMBRE DEL ARCHIVO</div>",
                width: 320,
                field: "DESC_ADJUNTO"
            }, {
                title: "<div align='center'>FEC. REGISTRO</div>",
                width: 100,
                field: "STR_FEC_REG"
            }, {
                field: "FLG_ESTADO",
                title: "ACCION",
                template: "# if (FLG_ESTADO == true) { #" +
                    "<a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Descargar Documento' href='/BandeActividades/DownloadDocumento?xid_adjunto=#=XID_ADJUNTO_CERTIF#' target='_blank'><span class='glyphicon glyphicon-download'></span></a>&nbsp;&nbsp;" +
                    "# if (MostrarCampoEliminar()) { #" +
                    "<a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Documento' onclick='RemoveAdjunto(\"#=XID_ADJUNTO_CERTIF#\")'><span class='glyphicon glyphicon-remove'></span></a>" +
                    "# } #" +
                    "# } #",
                width: 50
            }]
    }).data("kendoGrid");
}

function MostrarCampoEliminar() {
    var orden = $('#ORDEN').val();
    var faseCertificacionActual = $('#FASE_CERTIFICACION_ACTUAL').val();
    var nroCertificado = $('#NRO_CERTIFICADO').val();
 
    if (orden === faseCertificacionActual && nroCertificado =="") {
        return true;
    } else {
        return false;
    }
}

function RemoveAdjunto(dato) {
    if (dato.length > 0) {
        bootbox.confirm("¿Estas seguro de eliminar el documento adjunto?", function (result) {
            if (result) {

                $.ajax({
                    url: 'RemoveAdjunto',
                    data: {
                        xid_adjunto: dato
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        desbloqObject();
                        console.log(data);
                        if (!data.rpta) {
                            bootbox.alert(data.errores);
                        } else {
                            bootbox.alert(data.errores);
                            CargarAdjuntos();
                        }
                    }
                });

            }
        });
    }
}


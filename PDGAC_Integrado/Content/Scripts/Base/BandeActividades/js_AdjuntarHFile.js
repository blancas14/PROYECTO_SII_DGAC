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

    formData.append("XID_HDESIGNACION_RESPUESTA", $("#XID_HDESIGNACION_RESPUESTA").val());
    formData.append("DESC_ADJUNTO", $("#DESC_ADJUNTO").val());

    $.ajax({
        type: 'POST',
        url: '/BandeActividades/SaveHAdjunto',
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
                url: "/BandeActividades/ListaHAdjuntos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_hdesignacion_respuesta: $('#XID_HDESIGNACION_RESPUESTA').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_HADJUNTO_ITEM_CERTIF",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_HADJUNTO_ITEM: { type: "string" },
                    XID_HDESIGNACION_RESPUESTA: { type: "string" },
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
                title: "XID_HADJUNTO_ITEM",
                width: 150,
                hidden: true,
                field: "XID_HADJUNTO_ITEM"
            }, {
                title: "XID_HDESIGNACION_RESPUESTA",
                width: 150,
                hidden: true,
                field: "XID_HDESIGNACION_RESPUESTA"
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
                    "<a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Descargar Documento' href='/BandeActividades/DownloadHDocumento?xid_adjunto=#=XID_HADJUNTO_ITEM#' target='_blank'><span class='glyphicon glyphicon-download'></span></a>&nbsp;&nbsp;" +
                    "# if (MostrarCampoEliminar()) { #" +
                    "<a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Documento' onclick='RemoveAdjunto(\"#=XID_HADJUNTO_ITEM#\")'><span class='glyphicon glyphicon-remove'></span></a>" +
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

    if (orden === faseCertificacionActual && nroCertificado == "") {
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
                    url: 'RemoveHAdjunto',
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
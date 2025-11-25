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

    formData.append("XID_ACCIDENTE_AEREO_PA", $("#XID_ACCIDENTE_AEREO_PA").val());
    formData.append("NOM_ARCHIVO", $("#NOM_ARCHIVO").val());

    $.ajax({
        type: 'POST',
        url: '/AeronaveAccidentes/SaveAdjunto',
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

                $("#NOM_ARCHIVO").val('');
                $("#NOM_FILE").val('');
                $("#NOM_ARCHIVO").focus();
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
                url: "/AeronaveAccidentes/ListaAdjuntos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_accidente_aereo: $('#XID_ACCIDENTE_AEREO_PA').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_ADJUNTO_ACCIDENTE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ACCIDENTE_AEREO_PA: { type: "string" },
                    NOM_ARCHIVO: { type: "string" },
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
                title: "XID_ADJUNTO_ACCIDENTE",
                width: 150,
                hidden: true,
                field: "XID_ADJUNTO_ACCIDENTE"
            }, {
                title: "XID_ACCIDENTE_AEREO_PA",
                width: 150,
                hidden: true,
                field: "XID_ACCIDENTE_AEREO_PA"
            }, {
                title: "<div align='center'>NOMBRE DEL ARCHIVO</div>",
                width: 320,
                field: "NOM_ARCHIVO"
            }, {
                title: "<div align='center'>FEC. REGISTRO</div>",
                width: 100,
                field: "STR_FEC_REG"
            }, {
                field: "FLG_ESTADO",
                title: "ACCION",
                template: "# if (FLG_ESTADO == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Descargar Documento' href='/AeronaveAccidentes/DownloadDocumento?xid_adjunto=" + "#=XID_ADJUNTO_ACCIDENTE#" + "'  target='_blank' ><span class='glyphicon glyphicon-download'></span></a>&nbsp;&nbsp; <a class='btn btn-danger btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Documento' onclick=RemoveAdjunto(" +"'"+ "#=XID_ADJUNTO_ACCIDENTE#" +"'"+ ")><span class='glyphicon glyphicon-remove'></span></a> # } #",
                width: 50
            }]
    }).data("kendoGrid");
}


function RemoveAdjunto(dato)
{
    if (dato.length > 0)
    {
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


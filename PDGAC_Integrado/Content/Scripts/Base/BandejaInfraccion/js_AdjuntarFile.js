$(document).ready(function () {

    //console.log($("#XID_DETALLE").val());
    //console.log($("#XID_INFRAC").val())
    CargarAdjuntos();
});


$("#btnAdjuntarDocumentoDGAC").click(function () {

    var formData = new FormData();
    var totalFiles = document.getElementById("NOM_FILE").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("NOM_FILE").files[i];
        formData.append("Documento_Adjunto", file);
    }

    formData.append("XID_DETALLE_INFRACCION", $("#XID_DETALLE").val());
    formData.append("XID_INFRACCION", $("#XID_INFRAC").val());
    formData.append("NOM_ARCHIVO", $("#NOM_ARCHIVO").val());

    $.ajax({
        type: 'POST',
        url: '/BandejaInfraccion/SaveAdjunto',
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
                alert('se adiciono correctamente el adjunto');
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
                url: "/BandejaInfraccion/ListaAdjuntos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_detalle_infrac: $('#XID_DETALLE').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_ADJUNTO_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ADJUNTO: { type: "string" },
                    XID_DETALLE_INFRACCION: { type: "string" },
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
                title: "XID_ADJUNTO",
                width: 50,
                hidden: true,
                field: "XID_ADJUNTO"
            }, {
                title: "XID_DETALLE_INFRACCION",
                width: 150,
                hidden: true,
                field: "XID_DETALLE_INFRACCION"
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
                title: "ACCIÓN",
                //template: "# if (FLG_ESTADO == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Descargar Documento' onclick='DownloadFile();'  target='_blank' ><span class='glyphicon glyphicon-download'></span></a> # } #",
                template: "# if (FLG_ESTADO == true) {# <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Descargar Documento' href='/BandejaInfraccion/DownloadDocumento?xid_adjunto=" + "#=XID_ADJUNTO#" + "'  target='_blank' ><span class='glyphicon glyphicon-download'></span></a> # } #",
                width: 50
            }]
    }).data("kendoGrid");
}

function DownloadFile() {

    var dataDetalleAdjunto = $("#gridArchivos").data("kendoGrid");
    var itemDataAdjunto = dataDetalleAdjunto.dataItem(dataDetalleAdjunto.select());

    if (itemDataAdjunto != undefined) {
        var str_adjunto = itemDataAdjunto.XID_ADJUNTO;

    }
    else {
        bootbox.alert("Seleccione el adjunto a descargar");
    }

    return str_adjunto;
}


/*
function DownloadFile() {
    var dataDetalleAdjunto = $("#gridArchivos").data("kendoGrid");
    var itemDataAdjunto = dataDetalleAdjunto.dataItem(dataDetalleAdjunto.select());

    if (itemDataAdjunto != undefined) {

        var str_adjunto=itemDataAdjunto.XID_ADJUNTO;
        console.log(str_adjunto);

        $.ajax({
            url: 'DownloadDocumento?xid_adjunto=' + str_adjunto,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
            }
        });

    }
    else {
        bootbox.alert("Seleccione el adjunto a descargar");
    }

}
*/

//<a class="btn btn-default btn-xs" data-toggle="tooltip" data-placement="top" title="Descargar Documento" href="/DocumentoDGAC/DownloadDocumento?ID_DOCUMENTO=' + data + '" target="_blank"><span class="glyphicon glyphicon-download"></span></a>'
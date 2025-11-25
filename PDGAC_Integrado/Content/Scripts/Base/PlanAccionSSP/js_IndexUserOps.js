$(function () {
    
    
    CargargridBandeja();

    $("#btnAddRespuesta").on("click", function (e) {
        if (tramiteFinalizadoFO()) {
            bootbox.alert("El proceso ha finalizado.");
        } else {
            if (!verificarSituacionFO()) {
                bootbox.alert("Debe esperar la respuesta de la DGAC.");
            } else {
                modalAjaxRequestGet("/PlanAccionSSP/addRespuesta", "", "", "");
            }
        }        
        
    });

    $("#btnActualizar").on("click", function (e) {
        e.preventDefault();

        var Id_Notificacion = $("#XID_NOTIFICACION_FO").val();

        
        $.ajax({
            dataType: "json",
            url: "/PlanAccionSSP/ConsultarRecepcion?Id_Notificacion=" + Id_Notificacion,
            success: function (data) {
                CargargridBandeja();
                
            }
        });

    });

});



function CargargridBandeja() {

    $("#gridBandeja").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PlanAccionSSP/ListarBandeja",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Index: $('#XID_NOTIFICACION_FO').val()
                });
            }
        },
        schema: {
            data: "l_Observacion",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_NOTIFICACION_FO: { type: "string" },
                    XFECHA_RECEPCION_I: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XFECHA_ENVIO_I: { type: "string" },
                    LOGIN_I: { type: "string" },
                    XFECHA_RECEPCION_F: { type: "string" },
                    RESPUESTA: { type: "string" },
                    XFECHA_ENVIO_F: { type: "string" },
                    LOGIN_F: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    ID_SITUACION_FO: { type: "string" },
                    NOMBRE_ARCHIVO_I: { type: "string" },
                    NOMBRE_ARCHIVO_F: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridBandeja").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        columns: [{
            title: "ENVÍOS",
            headerAttributes: {
                style: "background-color: #88ef9f;"
            },
            columns: [
                {
                    field: "XID_BANDEJA_FO",
                    title: "XID_BANDEJA_FO",
                    hidden: true
                }, {
                    field: "XFECHA_RECEPCION_I",
                    title: "F. RECEPCIÓN",
                    template: function (dataItem) {
                        if (dataItem.XFECHA_ENVIO_I) {
                            var fechaHora = dataItem.XFECHA_ENVIO_I.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-recepcion">' + fecha + '</span><span class="badge badge-recepcion">' + hora + '</span></div>';
                            }
                        }
                        return '';

                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>RECEPCIÓN</div></div>',
                    hidden: true
                }, {
                    field: "XFECHA_ENVIO_I",
                    title: "FECHA ENVÍO",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_ENVIO_I) {
                            var fechaHora = dataItem.XFECHA_ENVIO_I.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-envio">' + fecha + '</span><span class="badge badge-envio">' + hora + '</span></div>';
                            }
                        }
                        return '';
                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>ENVÍO</div></div>'
                }, {
                    field: "DESCRIPCION",
                    title: "MENSAJE",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    attributes: {
                        style: "vertical-align: top;"
                    },
                    template: function (dataItem) {
                        return '<span class="badge badge-usuario">' + dataItem.LOGIN_I + '</span><div style="text-align: justify;">' + dataItem.DESCRIPCION + '</div>';
                    },
                    width: 200
                }, {
                    title: "<i class='fa fa-file-pdf-o' data-toggle='tooltip' data-placement='bottom' title='Archivos Adjuntos'></i>",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        if (dataItem.NOMBRE_ARCHIVO_I) {

                            var archivos = dataItem.NOMBRE_ARCHIVO_I.split('^');
                            var enlaces = '';

                            for (var i = 0; i < archivos.length; i++) {

                                var archivoInfo = archivos[i].split('|');
                                if (archivoInfo.length === 2) {
                                    var nombreServidor = archivoInfo[0];
                                    var nombreReal = archivoInfo[1];
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/PlanAccionSSP/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
                                }
                            }

                            return enlaces;
                        }
                        return '';
                    },
                    width: 40
                }
            ]
        }, {
            title: "RESPUESTA DE LA COMPAÑÍA",
            headerAttributes: {
                style: "background-color: #9dbee0;"
            },
            columns: [
                {
                    field: "XFECHA_RECEPCION_F",
                    title: "F. RECEPCIÓN",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_RECEPCION_F) {
                            var fechaHora = dataItem.XFECHA_RECEPCION_F.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-recepcion"">' + fecha + '</span><span class="badge badge-recepcion"">' + hora + '</span></div>';
                            }
                        }
                        return '';
                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>RECEPCIÓN</div></div>'
                }, {
                    field: "RESPUESTA",
                    title: "RESPUESTA",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    attributes: {
                        style: "vertical-align: top;"
                    },
                    template: function (dataItem) {
                        return '<span class="badge badge-usuario">' + dataItem.LOGIN_F + '</span><div style="text-align: justify;">' + dataItem.RESPUESTA + '</div>';
                    },
                    width: 200
                }, {
                    field: "XFECHA_ENVIO_F",
                    title: "FECHA ENVÍO",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_ENVIO_F) {
                            var fechaHora = dataItem.XFECHA_ENVIO_F.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-envio"">' + fecha + '</span><span class="badge badge-envio"">' + hora + '</span></div>';
                            }
                        }
                        return '';

                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>ENVÍO</div></div>'
                }, {
                    title: "<i class='fa fa-file-pdf-o' data-toggle='tooltip' data-placement='bottom' title='Archivos Adjuntos'></i>",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        if (dataItem.NOMBRE_ARCHIVO_F) {

                            var archivos = dataItem.NOMBRE_ARCHIVO_F.split('^');
                            var enlaces = '';

                            for (var i = 0; i < archivos.length; i++) {

                                var archivoInfo = archivos[i].split('|');
                                if (archivoInfo.length === 2) {
                                    var nombreServidor = archivoInfo[0];
                                    var nombreReal = archivoInfo[1];
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/PlanAccionSSP/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
                                }
                            }

                            return enlaces;
                        }
                        return '';
                    },
                    width: 40
                }
            ]
        }, {
            title: "ESTADO",
            columns: [
                {
                    field: "DESC_SITUACION",
                    title: "SITUACIÓN",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        var claseCSS = '';

                        if (dataItem.ID_SITUACION_FO === "1") {
                            claseCSS = 'badge badge-tramite';

                        } else if (dataItem.ID_SITUACION_FO === "2") {
                            claseCSS = 'badge badge-derivado';
                        } else if (dataItem.ID_SITUACION_FO === "3") {
                            claseCSS = 'badge badge-recepcion';
                        } else {
                            claseCSS = 'badge badge-finalizado';
                        }
                        return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION + '</span></div>';
                    },
                    width: 90
                }
            ]
        }]


    }).data("kendoGrid");

}



function verificarSituacionFO() {
    var grid = $("#gridBandeja").data("kendoGrid");
    var data = grid.dataSource.data(); 
    
    for (var i = 0; i < data.length; i++) {
        //console.log(data[i]);
        if (data[i].ID_SITUACION_FO == "3") {            
            return true; 
        }
    }

    return false;
}

function tramiteFinalizadoFO() {
    var grid = $("#gridBandeja").data("kendoGrid");
    var data = grid.dataSource.data();

    for (var i = 0; i < data.length; i++) {
        console.log(data[i]);
        if (data[i].ID_SITUACION_FO == "4") {
            return true;
        }
    }

    return false;
}

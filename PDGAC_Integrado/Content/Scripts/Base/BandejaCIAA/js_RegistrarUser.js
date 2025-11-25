$(function () {

   
    loadObservacion();

    $("#gridObservacion").on("click", ".k-grid-AddRespuesta", function (e) {
        e.preventDefault();

        e.preventDefault();

        var grid = $("#gridObservacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxRequestGet("/BandejaCIAA/Respuesta", "", "", "Index=" + dataItem.XID_OBSERVACION_CIAA);

    });

    $("#gridObservacion").on("click", ".k-grid-RegRespuesta", function (e) {
        e.preventDefault();

        var grid = $("#gridObservacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxRequestGet("/BandejaCIAA/Respuesta", "", "", "Index=" + dataItem.XID_OBSERVACION_CIAA);

    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        var Id_Suceso_Aereo = $("#XID_SUCESO_AEREO").val();

        $.ajax({
            dataType: "json",
            url: "/BandejaCIAA/ConsultarRecepcion?Id_Suceso_Aereo=" + Id_Suceso_Aereo,
            success: function (data) {
                loadObservacion();
            }
        });
    });

    $("#btnBack").on("click", function (e) {
        e.preventDefault();

        url = "/BandejaCiaa/Index";
        window.location = url;

    });

});

function loadObservacion() {

    $("#gridObservacion").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandejaCIAA/ListarObservacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Index: $('#XID_SUCESO_AEREO').val()
                });
            }
        },
        schema: {
            data: "l_Observacion",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_OBSERVACION_CIAA: { type: "string" },
                    XFECHA_RECEPCION_I: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XFECHA_ENVIO_I: { type: "string" },
                    LOGIN_I: { type: "string" },
                    XFECHA_RECEPCION_F: { type: "string" },
                    RESPUESTA: { type: "string" },
                    XFECHA_ENVIO_F: { type: "string" },
                    LOGIN_F: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    ID_SITUACION_CIAA: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridObservacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        columns: [{
            title: "ENVÍOS CIAA",
            headerAttributes: {
                style: "background-color: #88ef9f;"
            },
            columns: [
                {
                    field: "XID_OBSERVACION_CIAA",
                    title: "XID_OBSERVACION_CIAA",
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
                    title: "F. ENVÍO",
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
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/BandejaCIAA/_DownloadFile?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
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
                    title: "F. ENVÍO",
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
                        var enlaces = (dataItem.ID_SITUACION_CIAA === "1" || dataItem.ID_SITUACION_CIAA === "3") ? "<a class='btn btn-primary btn-xs k-grid-AddRespuesta' data-toggle='tooltip' data-placement='bottom' title='Agregar Respuesta'><i class='fa fa-pencil'></i></a> " : "";
                        
                        if (dataItem.NOMBRE_ARCHIVO_F) {

                            var archivos = dataItem.NOMBRE_ARCHIVO_F.split('^');
                            
                            for (var i = 0; i < archivos.length; i++) {

                                var archivoInfo = archivos[i].split('|');
                                if (archivoInfo.length === 2) {
                                    var nombreServidor = archivoInfo[0];
                                    var nombreReal = archivoInfo[1];
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/BandejaCIAA/_DownloadFile?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
                                }
                            }

                            return enlaces;
                        }
                        return enlaces;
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

                        if (dataItem.ID_SITUACION_CIAA === "1") {
                            claseCSS = 'badge badge-tramite';

                        } else if (dataItem.ID_SITUACION_CIAA === "2") {
                            claseCSS = 'badge badge-derivado';
                        } else if (dataItem.ID_SITUACION_CIAA === "3") {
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

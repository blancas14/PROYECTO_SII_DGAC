$(document).ready(function () {

    CargargridBandeja();


    $("#l_ID_TAXONOMIA_SUCESO").css("width", "100%").kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TAXONOMIA_SUCESO",
        placeholder: "[SELECCIONE]",
        itemTemplate: '<div class="categoria-list">' +
            '<h5 class="fw-semibold">#: data.DESCRIPCION.split("|")[0] #</h5>' +
            '<p class="small">#: data.DESCRIPCION.split("|")[1] #</p>' +
            '</div>',
        tagTemplate: '#: data.DESCRIPCION.split(" |")[0] #',
        filter: "contains",
    });

    $("#btnAddMensaje").click(function () {

        var flg_mensaje = $("#FLG_MENSAJE").val();
        var flg_situacion = $("#FLG_SITUACION").val();
        var Id_Datos_Rai = $("#XID_DATOS_RAI").val();

        if (flg_situacion == "4") {
            bootbox.alert("El proceso ha finalizado");
        } else {
            if (flg_mensaje == "0") {
                bootbox.alert("Debe esperar la respuesta para vovlver a enviar el mensaje");
            } else {
                modalAjaxRequestGet("/GestionRai/DatosAccionCorrectiva", "", "", "Index=" + Id_Datos_Rai);
            }
        }


    });

    $("#btnActualizar").on("click", function (e) {
        e.preventDefault();

        var Id_Identificador = $("#IDENTIFICADOR").val();

        $.ajax({
            dataType: "json",
            url: "/GestionRai/ValidarMensaje?Id_Identificador=" + Id_Identificador,
            success: function (data) {
                CargargridBandeja();
                $("#FLG_MENSAJE").val(data.flg_mensaje);
                $("#FLG_SITUACION").val(data.flg_situacion);

            }
        });
    });

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        //maxFileCount: 5,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        allowedFileExtensions: ['docx', 'xlsx', 'pptx', 'pdf', 'doc', 'xls', 'ppt', 'png', 'jpg', 'jpeg', 'txt', 'avi', 'mpeg', 'rar', 'zip', 'mp4']
    });

    //Guardar
    $("#btnSaveAC").click(function () {

        saveAC();

    });

    $("#btnDescargar").click(function () {
        var Idx = $("#XID_REPORTE_RAI").val();
        descargarArchivo(Idx);
    });

    $("#btnGuardarAdrep").click(function () {

        saveAdrep();

    });

});


function saveAC() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_DATOS_RAI = {
        XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
        XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
        ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HORA_SUCESO").val(),
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val(),
        XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val(),
        ID_AREA_RESTRICTIVA_RAI_l: $("#l_ID_AREA_RESTRICTIVA_RAI").data("kendoMultiSelect").value().join(),
        ID_TIPO_OCURRENCIA_RAI_l: $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect").value().join(),
        FLG_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? true : false,
        LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").text()) : $("#LUGAR_OCURRENCIA").val().toUpperCase(),
        ID_LUGAR_OCURRENCIA: $('#FLG_OCURRENCIA').is(':checked') == true ? $.trim($("#ID_LUGAR_OCURRENCIA").data("kendoComboBox").value()) : 0
    }
    console.log(T_GENM_DATOS_RAI);



    var o_T_GENM_DATOS_RAI = JSON.stringify(T_GENM_DATOS_RAI);
    var o_T_GENM_ADICIONALES_RAI = JSON.stringify(T_GENM_ADICIONALES_RAI);
    var lDatosBasico = JSON.stringify(l_Datos_Basico);

    //var lDatosLicencia = JSON.stringify(l_Datos_Licencia);

    formData.append("o_Datos_Rai", o_T_GENM_DATOS_RAI);
    formData.append("o_Adicionales_Rai", o_T_GENM_ADICIONALES_RAI);
    formData.append("l_Basico", lDatosBasico);
    //formData.append("l_Licencia", lDatosLicencia);

    var totalArchivo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/GestionRai/SaveRai',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {

                bootbox.alert({
                    message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                    callback: function () {
                        window.location = "/CargaReportesRai/Index";
                    }
                })

            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

}


function saveAdrep() {


    if ($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == null || $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == "") {
        bootbox.alert("Debe seleccionar al menos una categoría ADREP");
    } else {
        var o_Rai = {
            XID_DATOS_RAI: $("#XID_DATOS_RAI").val(),
            ID_TAXONOMIA_SUCESO_l: $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join(),
            IDENTIFICADOR: $("#IDENTIFICADOR").val()
        };


        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/GestionRai/SaveAdrep",
            contentType: "application/json",
            data: JSON.stringify(o_Rai),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    errorAddModelo("divErrorDatosSuceso", "ulListaErrorDatosSuceso", data.Errors);
                    desbloqObject();
                } else {
                    bootbox.alert({
                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/GestionRai/RegistrarAC?Index=" + $("#XID_REPORTE_RAI").val() + "&Ident=" + $("#IDENTIFICADOR").val();
                        }
                    })
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
    }



}


function CargargridBandeja() {

    $("#gridBandeja").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/GestionRai/ListarBandeja",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Index: $('#XID_DATOS_RAI').val(),
                    Ident: $('#IDENTIFICADOR').val()
                });
            }
        },
        schema: {
            data: "l_Observacion",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_BANDEJA_RAI: { type: "string" },
                    XFECHA_RECEPCION_I: { type: "string" },
                    MENSAJE: { type: "string" },
                    XFECHA_ENVIO_I: { type: "string" },
                    LOGIN_I: { type: "string" },
                    XFECHA_RECEPCION_F: { type: "string" },
                    RESPUESTA: { type: "string" },
                    XFECHA_ENVIO_F: { type: "string" },
                    LOGIN_F: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    ID_SITUACION_NOTIFICACION: { type: "string" },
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
                    field: "XID_BANDEJA_RAI",
                    title: "XID_BANDEJA_RAI",
                    hidden: true
                }, {
                    field: "XFECHA_RECEPCION_I",
                    title: "F. RECEPCIÓN",
                    template: function (dataItem) {
                        if (dataItem.XFECHA_RECEPCION_I) {
                            var fechaHora = dataItem.XFECHA_RECEPCION_I.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-recepcion">' + fecha + '</span><span class="badge badge-recepcion">' + hora + '</span></div>';
                            }
                        }
                        return '';

                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>RECEPCIÓN</div></div>'
                }, {
                    field: "MENSAJE",
                    title: "MENSAJE",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    attributes: {
                        style: "vertical-align: top;"
                    },
                    template: function (dataItem) {
                        return '<span class="badge badge-usuario">' + dataItem.LOGIN_I + '</span><div style="text-align: justify;">' + dataItem.MENSAJE + '</div>';
                    },
                    width: 200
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
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/GestionRai/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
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
            title: "RESPUESTA",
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
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/GestionRai/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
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
                        console.log(dataItem.ID_SITUACION_NOTIFICACION)
                        if (dataItem.ID_SITUACION_NOTIFICACION === "1") {
                            claseCSS = 'badge badge-tramite';

                        } else if (dataItem.ID_SITUACION_NOTIFICACION === "2") {
                            claseCSS = 'badge badge-derivado';
                        } else if (dataItem.ID_SITUACION_NOTIFICACION === "3") {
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

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/GestionRai/DownloadRai?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}
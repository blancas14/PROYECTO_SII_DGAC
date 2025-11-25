$(function () {
    
    $(".clsfechaI").css("width", "100%").kendoDatePicker();
    $(".clsfechaF").css("width", "100%").kendoDatePicker();
    

    $("#FECHA_PLAN_ACCION").css("width", "100%").kendoDatePicker({
        min: new Date(new Date().getFullYear(), 0, 1),
        max: new Date(),
        change: function (e) {
            
            var selectedDate = e.sender.value();
           
            $("#tblData tr.recorrerfila").each(function (index, element) {
                
                var ident = $(this).attr("identificador");
                
                var fechaPickerInicial = $("#txtFechaI_" + ident).data("kendoDatePicker");
                fechaPickerInicial.value(null); 
                fechaPickerInicial.min(selectedDate);
                fechaPickerInicial.max(new Date());

                var fechaPickerFinal = $("#txtFechaF_" + ident).data("kendoDatePicker");
                fechaPickerFinal.value(null);
                fechaPickerFinal.min(selectedDate);
                fechaPickerFinal.max(new Date());

            });
            

        }
    });

    $("#signature").jSignature({
        width: "100%", 
        height: "100%",
        color: "#000000",
        lineWidth: 3,
        "background-color": "#BDBDBD"
    });

    //CargargridPlanAccion();
    CargargridBandeja();

    $("#agregarFila").click(function () {
        addNuevaFila();        
    });

    $("#saveFila").click(function () {
        if (!verificarSituacionFO()) {
            bootbox.alert("Debe esperar la respuesta de la DGAC.");
        } else {
            if (obtenerSumaFlg() > 0) {
                bootbox.alert("Debe enviar el Plan de Acción a la DGAC.");
            } else {
                if (validaDatos()) {
                    if (validarCamposVacios()) {
                        saveDatos();
                    }
                }
            }
        } 
        
    });

    $(".btnResetFirma").click(function () {
        $('#signature').jSignature('clear');
        
    });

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
var archivosSeleccionadosGlobal = [];
function addNuevaFila() {
    
    var objDataAjax = [];
    
    $("#tblData tr.recorrerfila").each(function (index, element) {
        
        
        var ident = $(this).attr("identificador");    
        var flg_archivo = false;
        var nombresArchivos = [];
        
        var archivosSeleccionados = $(element).find("#txtFile_" + ident)[0];
        if (archivosSeleccionados !== undefined) {
            if (archivosSeleccionados.files.length > 0) {

                for (var i = 0; i < archivosSeleccionados.files.length; i++) {
                    nombresArchivos.push(archivosSeleccionados.files[i].name);                    
                    archivosSeleccionadosGlobal.push({
                        archivo: archivosSeleccionados.files[i],
                        identificador: ident
                    });
                }
                flg_archivo = true;
            }
            
        } else {
            nombresArchivos = $("#archivosLabel_" + ident).html();
            
        }
        

        var datos = {
            XID_DET_PLAN_ACCION: $(element).find("#txtDetalle_" + ident).val(),
            IDENTIFICADOR: ident,
            MEDIDAS: $(element).find("#txtMedidas_" + ident).val(),
            CAUSAS: $(element).find("#txtAnalisis_" + ident).val(),
            FECHA_INICIO: $(element).find("#txtFechaI_" + ident).val(),
            FECHA_TERMINO: $(element).find("#txtFechaF_" + ident).val(),
            RESPONSABLE: $(element).find("#txtResponsable_" + ident).val(),
            FLG_ARCHIVO: flg_archivo,
            ARCHIVO: nombresArchivos
        }

        objDataAjax.push(datos);
    });
    console.log(objDataAjax);

    $("#tblData tr.recorrerfila").remove();
    
    $.each(objDataAjax, function (index, item) {

        var nFilas = $("#tblData tr.recorrerfila").length + 1;
        
        var archivosHTML = '';
        
        if (item.FLG_ARCHIVO) {            
            archivosHTML = "<td><label id='archivosLabel_" + item.IDENTIFICADOR + "'>";
            for (var i = 0; i < item.ARCHIVO.length; i++) {
                archivosHTML += item.ARCHIVO[i] + '<br>';
            }
            archivosHTML += "</label></td>";
        } else {
            
            if (item.ARCHIVO != "" && item.ARCHIVO != null) {
                archivosHTML = "<td><label id='archivosLabel_" + item.IDENTIFICADOR + "'>" + item.ARCHIVO + "</label></td>";
                
            } else {
                archivosHTML = "<td><input type='file' class='form-control' multiple='multiple' id='txtFile_" + item.IDENTIFICADOR + "' name='txtFile_" + item.IDENTIFICADOR + "' /></td>";
                
            }
            
        }

        

        var data = "<tr class='recorrerfila' identificador='" + item.IDENTIFICADOR + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='txtDetalle_" + item.IDENTIFICADOR + "' name='txtDetalle_" + item.IDENTIFICADOR + "' value='" + item.XID_DET_PLAN_ACCION + "' /></td>"
            + "<td>" + nFilas + "</td>"
            + "<td><textarea class='form-control' rows='3' id='txtMedidas_" + item.IDENTIFICADOR + "' name = 'txtMedidas_" + item.IDENTIFICADOR + "' >" + item.MEDIDAS + "</textarea></td>"
            + "<td><textarea class='form-control' rows='3' id='txtAnalisis_" + item.IDENTIFICADOR + "' name = 'txtAnalisis_" + item.IDENTIFICADOR + "' >" + item.CAUSAS + "</textarea></td>"
            + "<td><input type='text' class='form-control clsfechaI' id='txtFechaI_" + item.IDENTIFICADOR + "' name='txtFechaI_" + item.IDENTIFICADOR + "'  value='" + item.FECHA_INICIO + "' /></td>"
            + "<td><input type='text' class='form-control clsfechaF' id='txtFechaF_" + item.IDENTIFICADOR + "' name='txtFechaF_" + item.IDENTIFICADOR + "'  value='" + item.FECHA_TERMINO + "' /></td>"
            + archivosHTML
            + "<td><textarea class='form-control' rows='3' id='txtResponsable_" + item.IDENTIFICADOR + "' name = 'txtResponsable_" + item.IDENTIFICADOR + "' >" + item.RESPONSABLE + "</textarea></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfila('" + item.IDENTIFICADOR + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblData").append(data);
        $("#txtFechaI_" + item.IDENTIFICADOR).css("width", "100%").kendoDatePicker();
        $("#txtFechaF_" + item.IDENTIFICADOR).css("width", "100%").kendoDatePicker();

        var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();

        var fechaPickerInicial = $("#txtFechaI_" + item.IDENTIFICADOR).data("kendoDatePicker");
        fechaPickerInicial.value(item.FECHA_INICIO);
        fechaPickerInicial.min(fecha_plan);
        fechaPickerInicial.max(new Date());

        var fechaPickerFinal = $("#txtFechaF_" + item.IDENTIFICADOR).data("kendoDatePicker");
        fechaPickerFinal.value(item.FECHA_TERMINO);
        fechaPickerFinal.min(fecha_plan);
        fechaPickerFinal.max(new Date());

    });

    var nFilas = $("#tblData tr.recorrerfila").length + 1;
    console.log(nFilas);

    var maxIdentificador = getMaxIdentificador();
    var nextIdentificador = maxIdentificador + 1;

    var data = "<tr class='recorrerfila' identificador='" + nextIdentificador + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='txtDetalle_" + nextIdentificador + "' name='txtDetalle_" + nextIdentificador + "' /></td>"
        + "<td>" + nFilas + "</td>"
        + "<td><textarea class='form-control' rows='3' id='txtMedidas_" + nextIdentificador + "' name = 'txtMedidas_" + nextIdentificador + "' ></textarea></td>"
        + "<td><textarea class='form-control' rows='3' id='txtAnalisis_" + nextIdentificador + "' name = 'txtAnalisis_" + nextIdentificador + "' ></textarea></td>"
        + "<td><input type='text' class='form-control clsfechaI' id='txtFechaI_" + nextIdentificador + "' name='txtFechaI_" + nextIdentificador + "' /></td>"
        + "<td><input type='text' class='form-control clsfechaF' id='txtFechaF_" + nextIdentificador + "' name='txtFechaF_" + nextIdentificador + "' /></td>"
        + "<td><input type='file' class='form-control' multiple = 'multiple' id='txtFile_" + nextIdentificador + "' name='txtFile_" + nextIdentificador + "'  /></td>"
        + "<td><textarea class='form-control' rows='3' id='txtResponsable_" + nextIdentificador + "' name = 'txtResponsable_" + nextIdentificador + "' ></textarea></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfila('" + nextIdentificador + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblData").append(data);
    $("#txtFechaI_" + nextIdentificador).css("width", "100%").kendoDatePicker();
    $("#txtFechaF_" + nextIdentificador).css("width", "100%").kendoDatePicker();

    var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();
    
    var fechaPickerInicial = $("#txtFechaI_" + nextIdentificador).data("kendoDatePicker");
    fechaPickerInicial.value(null);
    fechaPickerInicial.min(fecha_plan);
    fechaPickerInicial.max(new Date());

    var fechaPickerFinal = $("#txtFechaF_" + nextIdentificador).data("kendoDatePicker");
    fechaPickerFinal.value(null);
    fechaPickerFinal.min(fecha_plan);
    fechaPickerFinal.max(new Date());

    
    
}


function eliminarfila(ident) {
    
    $("tr[identificador='" + ident + "']").remove();
        
    $("#tblData tr.recorrerfila").each(function (index) {
        $(this).find("td:nth-child(2)").text(index + 1);
    });
}

function getMaxIdentificador() {
    var maxIdentificador = 0;
    $("#tblData tr.recorrerfila").each(function () {
        var identificador = parseInt($(this).attr("identificador"));
        if (!isNaN(identificador) && identificador > maxIdentificador) {
            maxIdentificador = identificador;
        }
    });
    return maxIdentificador;
}

function saveDatos() {
    
    var formData = new FormData();

    $("#tblData tr.recorrerfila").each(function (index, element) {
        var ident = $(this).attr("identificador");


        var archivosSeleccionados = $(element).find("#txtFile_" + ident)[0];
        if (archivosSeleccionados !== undefined) {
            if (archivosSeleccionados.files.length > 0) {

                for (var i = 0; i < archivosSeleccionados.files.length; i++) {
                    
                    archivosSeleccionadosGlobal.push({
                        archivo: archivosSeleccionados.files[i],
                        identificador: ident
                    });
                }                
            }
        }

        formData.append("detalle[" + index + "].XID_DET_PLAN_ACCION", $(element).find("#txtDetalle_" + ident).val());
        formData.append("detalle[" + index + "].IDENTIFICADOR", ident);
        formData.append("detalle[" + index + "].MEDIDAS", $(element).find("#txtMedidas_" + ident).val());
        formData.append("detalle[" + index + "].CAUSAS", $(element).find("#txtAnalisis_" + ident).val());
        formData.append("detalle[" + index + "].FECHA_INICIO", $(element).find("#txtFechaI_" + ident).val());
        formData.append("detalle[" + index + "].FECHA_TERMINO", $(element).find("#txtFechaF_" + ident).val());
        formData.append("detalle[" + index + "].RESPONSABLE", $(element).find("#txtResponsable_" + ident).val());


    });

    var signatureData = $("#signature").jSignature("getData", "image");
    var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();
    
    console.log(signatureData);
    console.log(fecha_plan);
    
    formData.append("cabecera.XID_NOTIFICACION_FO", $("#XID_NOTIFICACION_FO").val());
    formData.append("cabecera.XID_PLAN_ACCION_FO", $("#XID_PLAN_ACCION_FO").val());
    formData.append("cabecera.ID_PERSONA_JRUIDICA", $("#o_T_GENM_SUCESO_NO_ID_PERSONA_JURIDICA").val());
    formData.append("cabecera.RAZON_SOCIAL", $("#divRazonSocial").text());
    formData.append("cabecera.DESCRIPCION", $("#DESCRIPCION").val());
    formData.append("cabecera.RAP", $("#RAP").val());
    formData.append("cabecera.CADENA_FIRMA", signatureData[1]);
    formData.append("cabecera.PERSONA", $("#PERSONA").val());
    formData.append("cabecera.FECHA_PLAN_ACCION", $("#FECHA_PLAN_ACCION").val());
    
    

    for (var i = 0; i < archivosSeleccionadosGlobal.length; i++) {
        var identificador = archivosSeleccionadosGlobal[i].identificador;
        var archivo = archivosSeleccionadosGlobal[i].archivo;
        formData.append("archivos[" + identificador + "]", archivo);
    }

    $.ajax({
        datatype: 'json',
        url: '/PlanAccionSSP/SavePlanAccionUser',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                //window.location = "/BandejaSucesoNO/IndexNav";
                CargargridPlanAccion();
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

}


function CargargridPlanAccion() {
    $("#gridPlanAccion").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PlanAccionSSP/ListarPlanAccion"
            },
            parameterMap: function (options, operation) {
                return {
                    Index: $("#XID_NOTIFICACION_FO").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "l_Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_PLAN_ACCION_FO: { type: "string" },
                    FECHA_PLAN: { type: "string" },
                    NUM_ANO_PLAN: { type: "string" },
                    XID_FILE_PLAN_ACCION_FO: { type: "string" },
                    FLG_ACTIVO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPlanAccion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PLAN_ACCION_FO",
                title: "XID_PLAN_ACCION_FO",
                hidden: true
            }, {
                field: "FLG_ACTIVO",
                title: "FLG_ACTIVO",
                hidden: true
            }, {
                field: "NUM_ANO_PLAN",
                title: "CÓDIGO",
                flex: 1
                //width: 100
            }, {
                field: "FECHA_PLAN",
                title: "FECHA PLAN ACCIÓN",
                flex: 1
                //width: 200
            },{
                field: "ID_FILE_PLAN_ACCION_FO",
                title: "ID_FILE_PLAN_ACCION_FO",
                hidden: true
            }, {
                title: "...",
                template: "<div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-DescargarPdf' target='_blank' href='/PlanAccionSSP/_DownloadPdfPA?Index=#=ID_FILE_PLAN_ACCION_FO#' data-toggle='tooltip' data-placement='bottom' title='Descargar Plan Acción' ><span class='glyphicon glyphicon-save'></span></a>" +
                    "# if (FLG_ACTIVO == 1) {# <a class='btn btn-success btn-xs k-grid-EnviarRespuesta' data-toggle='tooltip' data-placement='bottom' title='Enviar Respuesta' ><span class='glyphicon glyphicon-envelope'></span></a> #}  # " +                    
                    "</div>",
                width: 120
            }]
    });
}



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


function validaDatos() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
 
    if ($("#FECHA_PLAN_ACCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PLAN_ACCION").parents("span").addClass("valError");
        objData.push({ "FECHA_PLAN_ACCION": [{ ErrorMessage: "Debe ingresar una fecha válida" }] })
    }
    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar una descripción" }] })
    } 
    if ($("#RAP").val() == "") {
        flg = false;
        $("#RAP").parents("span").addClass("valError");
        objData.push({ "RAP": [{ ErrorMessage: "Debe ingresar una norma afectada" }] })
    }
    if ($("#signature").jSignature('getData', 'native').length === 0) {
        flg = false;
        $("#signature").parents("span").addClass("valError");
        objData.push({ "signature": [{ ErrorMessage: "Debe ingresar una firma" }] })
    }
    if ($("#PERSONA").val() == "") {
        flg = false;
        $("#PERSONA").parents("span").addClass("valError");
        objData.push({ "PERSONA": [{ ErrorMessage: "Debe ingresar el nombre del firmante" }] })
    }

    if (flg) {
        $("#divErrorCabecera").hide();
    }
    else {
        $("#divErrorCabecera").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCabecera"></ul>');
        errorAddJS("divErrorCabecera", "ulListaErrorCabecera", objData)
    }

    return flg;
}

function validarCamposVacios() {
    $(".valError").removeClass("valError");
    var objDataMensaje = [];
    var flg = true;

    if ($("#tblData tr.recorrerfila").length === 0) {
        bootbox.alert("Debe haber al menos una fila en la tabla");
    } else {
        $("#tblData tr.recorrerfila").each(function (index, fila) {
            var ident = $(fila).attr("identificador");

            var Item = $(fila).find("td").eq(1).html();

            if ($(fila).find("#txtMedidas_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtMedidas_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una descripción" }] })
                errorObject("txtMedidas_" + ident);
            }
            if ($(fila).find("#txtAnalisis_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtAnalisis_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar un análisis" }] })
                errorObject("txtAnalisis_" + ident);
            }
            if ($(fila).find("#txtFechaI_" + ident).data("kendoDatePicker").value() == null) {
                flg = false;
                objDataMensaje.push({ "txtFechaI_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una fecha inicio válida" }] })
                $(fila).find("#txtFechaI_" + ident).parents("span").addClass("valError");
            }
            if ($(fila).find("#txtFechaF_" + ident).data("kendoDatePicker").value() == null) {
                flg = false;
                objDataMensaje.push({ "txtFechaF_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una fecha termino válida" }] })
                $(fila).find("#txtFechaF_" + ident).parents("span").addClass("valError");
            }
            if ($(fila).find("#txtResponsable_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtResponsable_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar un responsable" }] })
                errorObject("txtResponsable_" + ident);
            }

        });

        
    }
    if (flg) {
        $("#divErrorDetalle").hide();
    }
    else {
        $("#divErrorDetalle").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDetalle"></ul>');
        errorAddJS("divErrorDetalle", "ulListaErrorDetalle", objDataMensaje)
    }

    return flg;
    
}

function obtenerSumaFlg() {
    var grid = $("#gridPlanAccion").data("kendoGrid");
    var data = grid.dataSource.data();
    var sumaFLG_ACTIVO = 0;

    for (var i = 0; i < data.length; i++) {
        sumaFLG_ACTIVO += parseInt(data[i].FLG_ACTIVO);
    }

    return sumaFLG_ACTIVO;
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

$(document).on("change", ".clsfechaI", function () {

    var identificador = $(this).closest('tr').attr('identificador');
    
    var fechaInicial = $("#txtFechaI_" + identificador).data("kendoDatePicker").value();
   
    var fechaFinal = $("#txtFechaF_" + identificador).data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);
    fechaFinal.max(new Date());

});
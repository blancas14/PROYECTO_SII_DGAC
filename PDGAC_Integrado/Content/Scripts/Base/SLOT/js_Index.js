$(document).ready(function () {

    $("#txtFechaIniUtc").css("width", "100%").kendoDatePicker();
    $("#txtFechaFinUtc").css("width", "100%").kendoDatePicker();

    $("#txtFechaIniLT").css("width", "100%").kendoDatePicker();
    $("#txtFechaFinLT").css("width", "100%").kendoDatePicker();

    $("#txtFechaIniLT").data("kendoDatePicker").enable(false);
    $("#txtFechaFinLT").data("kendoDatePicker").enable(false);

    $("#chkLT").change(function () {
        if ($(this).is(":checked")) {
            $("#txtFechaIniLT").data("kendoDatePicker").enable(true);
            $("#txtFechaFinLT").data("kendoDatePicker").enable(true);

            $("#txtFechaIniUtc").data("kendoDatePicker").enable(false);
            $("#txtFechaFinUtc").data("kendoDatePicker").enable(false);
        } else {
            $("#txtFechaIniUtc").data("kendoDatePicker").enable(true);
            $("#txtFechaFinUtc").data("kendoDatePicker").enable(true);

            $("#txtFechaIniLT").data("kendoDatePicker").enable(false);
            $("#txtFechaFinLT").data("kendoDatePicker").enable(false);
        }
    });


    $("#txtTemporada").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtTemporada").data("kendoComboBox").value()) != "" && $("#txtTemporada").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Slot/GetEmpresaFechaTemporada',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Empresa = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtAerolinea").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Empresa, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_PERSONA_JURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(oEmpresa);
                                });

                                var multiselect = $("#txtAerolinea").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var dpInicioUTC = $("#txtFechaIniUtc").data("kendoDatePicker");
                                var dpFinUTC = $("#txtFechaFinUtc").data("kendoDatePicker");

                                dpInicioUTC.value(data.fecha_inicio_utc);
                                dpInicioUTC.min(data.fecha_inicio_utc);
                                dpInicioUTC.max(data.fecha_fin_utc);

                                dpFinUTC.value(data.fecha_fin_utc);
                                dpFinUTC.min(data.fecha_inicio_utc);
                                dpFinUTC.max(data.fecha_fin_utc);

                                var dpInicioLT = $("#txtFechaIniLT").data("kendoDatePicker");
                                var dpFinLT = $("#txtFechaFinLT").data("kendoDatePicker");

                                dpInicioLT.value(data.fecha_inicio_lt);
                                dpInicioLT.min(data.fecha_inicio_lt);
                                dpInicioLT.max(data.fecha_fin_lt);

                                dpFinLT.value(data.fecha_fin_lt);
                                dpFinLT.min(data.fecha_inicio_lt);
                                dpFinLT.max(data.fecha_fin_lt);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtAerolinea").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtAerolinea").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtAerolinea").data("kendoComboBox").value()) != "" && $("#txtAerolinea").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetAeropuertoAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Aerodromo = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Aerodromo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_AERODROMO,
                                        text: value.IATA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtAeropuerto").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtAeropuerto").data("kendoComboBox").value()) != "" && $("#txtAeropuerto").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetTipoOperacionAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val(),
                            Id_Aerodromo_Origen: $("#txtAeropuerto").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Tipo_Operacion = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Tipo_Operacion, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_TIPO_OPERA_SLOT,
                                        text: value.ABREVIATURA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtTipoOperacion").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                if ($.trim($("#txtTipoOperacion").data("kendoComboBox").value()) != "" && $("#txtTipoOperacion").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetNroVueloAsigSlot',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val(),
                            Id_Aerodromo_Origen: $("#txtAeropuerto").val(),
                            Id_Tipo_Operacion: $("#txtTipoOperacion").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Nro_Vuelo = data.data;

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Nro_Vuelo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.NRO_VUELO,
                                        text: value.NRO_VUELO
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                }
            }
        }
    });

    $("#txtNroVuelo").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#txtEtiqueta").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#ID_ETIQUETA_SLOT").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_TEMPORADA_SLOT").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    cargarGrid();

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        showPreview: false,
        //maxFileSize: 5242880,
        //maxFileCount: 10,
        layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        allowedFileExtensions: ['csv'],
    });

    $('#file_archivo').on('fileloaded', function (event) {
        $("#divSubirArchivo").show();
        $("#btnValidarData").show();
        
    });

    $('#file_archivo').on('filecleared', function (event) {
        $("#divSubirArchivo").hide();
        $("#btnValidarData").hide();
        $("#divError").hide();
        $("#ID_ETIQUETA_SLOT").data("kendoComboBox").value('');
        $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value('');
    });

    $("#btnValidarData").on("click", function () {

        if (!valida()) {
            return;
        }

        var formData = new FormData();

        var idTemporada = $("#ID_TEMPORADA_SLOT").val();
                
        formData.append("In_Temporada_Slot", idTemporada);

        var totalPdf = document.getElementById("file_archivo").files.length;

        for (var i = 0; i < totalPdf; i++) {
            var file = document.getElementById("file_archivo").files[i];
            formData.append("Documento_Adjunto", file);
        }


        $.ajax({
            type: 'POST',
            url: '/Slot/ValidarFileData',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
                $("#divError").hide();
                $("#ulListaError").empty();
            },
            success: function (data) {
                
                if (!data.rpta) {
                    $("#divError").show();
                    $("#ulListaError").empty();

                    $.each(data.errores, function (key, value) {
                        $("#ulListaError").append("<li>" + key + ": " + value + "</li>");
                    });
                } else {
                    bootbox.alert({
                        title: "Válidación de Archivo Slot",
                        message: '<div class="text-center">' +
                            '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                            '<br /><br />' +
                            '<h2 class="text-success"><strong>' + data.mensaje + '</strong></h2>' +
                            '<h3><strong>Total de registros validados:' + data.totalRegistros + '</strong></h3>' +
                            '</div>',
                        callback: function () {
                            $("#btnValidarData").hide();
                            $("#btnProcesarData").show();
                        }
                    });                    
                }
                desbloqObject();
            }
        });
    });

    
    $("#btnProcesarData").click(function () {

        if (!valida()) {
            return;
        }

        var formData = new FormData();

        var idEtiqueta = $("#ID_ETIQUETA_SLOT").val();
        var idTemporada = $("#ID_TEMPORADA_SLOT").val();

        formData.append("In_Etiqueta_Slot", idEtiqueta);
        formData.append("In_Temporada_Slot", idTemporada);

        var totalPdf = document.getElementById("file_archivo").files.length;

        for (var i = 0; i < totalPdf; i++) {
            var file = document.getElementById("file_archivo").files[i];
            formData.append("Documento_Adjunto", file);
        }

        $.ajax({
            type: 'POST',
            url: '/SLOT/SaveData',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
                $("#divError").hide();
                $("#ulListaError").empty();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    $("#divError").show();
                    $("#ulListaError").empty();

                    $.each(data.errores, function (key, value) {
                        $("#ulListaError").append("<li>" + key + ": " + value + "</li>");
                    });
                } else {

                    bootbox.alert({
                        title: "Carga de Archivo Slot",
                        message: '<div class="text-center">' +
                            '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                            '<br /><br />' +
                            '<h2 class="text-success"><strong>' + data.mensaje + '</strong></h2>' +
                            '<h3><strong>Total de registros cargados:' + data.totalRegistros + '</strong></h3>' +
                            '</div>',
                        callback: function () {
                            window.location = "/Slot/Index";
                        }
                    });


                }

                desbloqObject();
            }
        });

    });

    $("#btnRptExcel").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();
        $("#divErrorBuscar").hide();

        if (validDatos()) {
            if (validFecha()) {

                var Id_Temporada_Slot = $('#txtTemporada').val();
                var Id_Aerolinea = $('#txtAerolinea').val();
                var Id_Aeropuerto = $('#txtAeropuerto').val();
                var Id_Tipo_Operacion = $('#txtTipoOperacion').val();
                var Flight = $('#txtNroVuelo').val();
                var Aircraft = $('#txtAircraft').val();
                var Id_Etiqueta_Slot = $('#txtEtiqueta').val();
                var str_fec_ini = $('#txtFechaIniUtc').val();
                var str_fec_fin = $('#txtFechaFinUtc').val();
                var str_fec_ini_LT = $('#txtFechaIniLT').val();
                var str_fec_fin_LT = $('#txtFechaFinLT').val();
                var usarFechaLT = $("#chkLT").is(":checked");

                var strRuta = "/Slot/ExportarExcel?"

                strRuta += "Id_Temporada_Slot=" + Id_Temporada_Slot;
                strRuta += "&Id_Aerolinea=" + Id_Aerolinea;
                strRuta += "&Id_Aeropuerto=" + Id_Aeropuerto;
                strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
                strRuta += "&Flight=" + Flight;
                strRuta += "&Aircraft=" + Aircraft;
                strRuta += "&Id_Etiqueta_Slot=" + Id_Etiqueta_Slot;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;
                strRuta += "&str_fec_ini_LT=" + str_fec_ini_LT;
                strRuta += "&str_fec_fin_LT=" + str_fec_fin_LT;
                strRuta += "&usarFechaLT=" + usarFechaLT;

                
                window.open(strRuta);
            }
        }

    });

    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnSubirArchivo").click(function () {

        $("#divCargaArchivo").show();
        $("#btnCancelarData").show();
        $("#btnProcesarData").hide();
        $("#btnValidarData").hide();
    });

    $("#btnCancelarData").click(function () {

        $("#divCargaArchivo").hide();
        $("#btnProcesarData").hide();
        $("#file_archivo").fileinput('clear');
        $("#ID_ETIQUETA_SLOT").data("kendoComboBox").value('');
        $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value('');
    });

    $("#btnLimpiar").click(function () {
        window.location = "/Slot/Index";
    });

});

function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_ETIQUETA_SLOT").data("kendoComboBox").value() == null || $("#ID_ETIQUETA_SLOT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ETIQUETA_SLOT_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ETIQUETA_SLOT": [{ ErrorMessage: "Debe seleccionar la etiqueta" }] })
    }
    if ($("#ID_TEMPORADA_SLOT").data("kendoComboBox").value() == null || $("#ID_TEMPORADA_SLOT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TEMPORADA_SLOT_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TEMPORADA_SLOT": [{ ErrorMessage: "Debe seleccionar la temporada" }] })
    }



    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function cargarGrid() {

    $("#ajaxDiv").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Slot/ListarSlot",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Temporada_Slot: $('#txtTemporada').val(),
                    Id_Aerolinea: $('#txtAerolinea').val(),
                    Id_Aeropuerto: $('#txtAeropuerto').val(),              
                    Id_Tipo_Operacion: $('#txtTipoOperacion').val(),
                    Flight: $('#txtNroVuelo').val(),
                    Aircraft: $('#txtAircraft').val(),
                    Id_Etiqueta_Slot: $('#txtEtiqueta').val(),
                    str_fec_ini: $('#txtFechaIniUtc').val(),
                    str_fec_fin: $('#txtFechaFinUtc').val(),
                    str_fec_ini_LT: $('#txtFechaIniLT').val(),
                    str_fec_fin_LT: $('#txtFechaFinLT').val(),
                    usarFechaLT: $("#chkLT").is(":checked"),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ASIGNA_SLOT: { type: "string" },
                    FLIGHT: { type: "string" },
                    AIRPORT: { type: "string" },
                    SEASON: { type: "string" },
                    AD: { type: "string" },
                    SEATS: { type: "string" },
                    AIRCRAFT: { type: "string" },
                    OD: { type: "string" },
                    VIA: { type: "string" },
                    S_FECHA_UTC: { type: "string" },
                    S_TIME_UTC: { type: "string" },
                    R_TIME_UTC: { type: "string" },
                    S_FECHA_LT: { type: "string" },
                    S_TIME_LT: { type: "string" },
                    R_TIME_LT: { type: "string" },
                    RSN: { type: "string" },
                    SERV: { type: "string" },
                    TERMINAL: { type: "string" },
                    DESC_ETIQUETA: { type: "string" },
                    CODIGO_OACI: { type: "string" },
                    LOGIN: { type: "string" },
                    FECHA_REGISTRO: { type: "string" },
                    ID_ETIQUETA_SLOT: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#ajaxDiv").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            { field: "XID_ASIGNA_SLOT", hidden: true },
            {
                field: "CODIGO_OACI",
                title: "AIRLINE",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "FLIGHT",
                title: "FLIGHT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "AIRPORT",
                title: "AIRPORT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "SEASON",
                title: "SEASON",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "AD",
                title: "AD",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "SEATS",
                title: "SEATS",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "AIRCRAFT",
                title: "AIRCRAFT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "OD",
                title: "OD",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "VIA",
                title: "VIA",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "S_FECHA_UTC",
                title: "S_FECHA_UTC",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "S_TIME_UTC",
                title: "S_TIME_UTC",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "R_TIME_UTC",
                title: "R_TIME_UTC",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "S_FECHA_LT",
                title: "S_FECHA_LT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "S_TIME_LT",
                title: "S_TIME_LT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "R_TIME_LT",
                title: "R_TIME_LT",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "RSN",
                title: "RSN",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "SERV",
                title: "SERV",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "TERMINAL",
                title: "TERMINAL",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            },
            {
                field: "DESC_ETIQUETA",
                title: "ETIQUETA",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                },
                template: function (dataItem) {
                    return '<div style="text-align: center;">' + dataItem.DESC_ETIQUETA + '</div>';
                }
            },
            {
                field: "LOGIN",
                title: "LOGIN",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                },
                hidden: true
            },
            {
                field: "FECHA_REGISTRO",
                title: "FECHA_REGISTRO",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                },
                hidden: true
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                    "<a class='btn btn-success btn-xs k-grid-FDP' data-toggle='tooltip' data-placement='bottom' title='Consolidado FDP'><span class='glyphicon glyphicon-eye-open'></span></a>" + " " +
                    "<a class='btn btn-primary btn-xs k-grid-Final' data-toggle='tooltip' data-placement='bottom' title='Revisar FDP'><span class='glyphicon glyphicon-eye-open'></span></a>" +
                    "</div>",
                width: 90,
                hidden: true
            }],
        dataBound: function (e) {
            var grid = this;
            var items = grid.items();

            $(items).each(function () {
                var dataItem = grid.dataItem(this);
                var td = $(this).find("td:eq(19)");

                if (dataItem.ID_ETIQUETA_SLOT === "1") {
                    td.addClass("bg-gris-claro");
                } else if (dataItem.ID_ETIQUETA_SLOT === "2") {
                    td.addClass("bg-verde-claro");
                } else {
                    td.addClass("bg-blanco");
                }
            });
        }
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var usarFechaUtc = $("#chkLT").is(":checked");

    if (usarFechaUtc)
    {
        if ($("#txtFechaIniLT").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaIniLT").parents("span").addClass("valError");
            objData.push({ "txtFechaIniLT": [{ ErrorMessage: "Debe ingresar una fecha de inicio LT valida" }] })
        }
        if ($("#txtFechaFinLT").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaFinLT").parents("span").addClass("valError");
            objData.push({ "txtFechaFinLT": [{ ErrorMessage: "Debe ingresar una fecha fin LT valida" }] })
        }
    }
    else
    {
        if ($("#txtFechaIniUtc").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaIniUtc").parents("span").addClass("valError");
            objData.push({ "txtFechaIniUtc": [{ ErrorMessage: "Debe ingresar una fecha de inicio UTC valida" }] })
        }
        if ($("#txtFechaFinUtc").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaFinUtc").parents("span").addClass("valError");
            objData.push({ "txtFechaFinUtc": [{ ErrorMessage: "Debe ingresar una fecha fin UTC valida" }] })
        }
    }
    

    if (flg) {
        $("#divErrorBuscar").hide();
    }
    else {
        $("#divErrorBuscar").html('<strong>No se puede buscar</strong><ul id="ulListaErrorBuscar"></ul>');
        errorAddJS("divErrorBuscar", "ulListaErrorBuscar", objData)
    }

    return flg;
}


function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var usarFechaUtc = $("#chkLT").is(":checked");

    if (usarFechaUtc) {
        if ($("#txtFechaIniLT").data("kendoDatePicker").value() > $("#txtFechaFinLT").data("kendoDatePicker").value()) {
            flg = false;
            $("#txtFechaFinLT").parents("span").addClass("valError");
            objData.push({ "txtFechaFinUtc": [{ ErrorMessage: "La Fecha Fin LT no dene ser menor que la Fecha de Inicio LT" }] })
        }
    }
    else {
        if ($("#txtFechaIniUtc").data("kendoDatePicker").value() > $("#txtFechaFinUtc").data("kendoDatePicker").value()) {
            flg = false;
            $("#txtFechaFinUtc").parents("span").addClass("valError");
            objData.push({ "txtFechaFinUtc": [{ ErrorMessage: "La Fecha Fin UTC no dene ser menor que la Fecha de Inicio UTC" }] })
        }
    }

    if (flg) {
        $("#divErrorBuscar").hide();
    }
    else {
        $("#divErrorBuscar").html('<strong>No se puede buscar</strong><ul id="ulListaErrorBuscar"></ul>');
        errorAddJS("divErrorBuscar", "ulListaErrorBuscar", objData)
    }

    return flg;
}
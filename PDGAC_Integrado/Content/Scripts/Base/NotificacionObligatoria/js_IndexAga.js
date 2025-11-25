$(document).ready(function () {

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    
    $('#datetimepickerHoraRegistro').clockpicker();
    $("#btnRefreshMatricula").toggleDisable();


    $('.slectOne').each(function () {
        var ident = $(this).attr("identificador");
        if ($(this).is(':checked')) {
            $("#ID_DET_TITULO_NO_" + ident).show();
        }
    });

    $('.slectTwo').each(function () {
        var ident = $(this).attr("identificador");
        if ($(this).is(':checked')) {
            $("#ID_DET_TITULO_NO_" + ident).show();
        }
    });


    $('.slectOne').on('change', function () {
        
        $('.slectOne').not(this).prop('checked', false);        
        $(".combotitulo").hide();

        if ($(this).is(':checked')) {
            var ident = $(this).attr("identificador");
            $("#ID_DET_TITULO_NO_" + ident).show();
        } else {
            $("#ID_DET_TITULO_NO_" + ident).hide();
        }
        
        

        $('.slectTwo').each(function () {
            $('.slectTwo').not(this).prop('checked', false);
        });

    });


    $('.slectTwo').on('change', function () {
        $('.slectTwo').not(this).prop('checked', false);
        $(".combotitulo").hide();

        if ($(this).is(':checked')) {
            var ident = $(this).attr("identificador");
            $("#ID_DET_TITULO_NO_" + ident).show();
        } else {
            $("#ID_DET_TITULO_NO_" + ident).hide();
        }

        $('.slectOne').each(function () {
            $('.slectOne').not(this).prop('checked', false);            
        });

    });


    $("#FLG_MATRICULA_DGAC").bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#XID_HABILITACION").kendoComboBox({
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

    $("#XID_UBICACION_SUCESO").kendoComboBox({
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

    $("#ID_AERODROMO").kendoComboBox({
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
                if ($.trim($("#ID_AERODROMO").data("kendoComboBox").value()) != "" && $("#ID_AERODROMO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/NotificacionObligatoria/GetOperadorAerodromo",
                        data: {
                            Index: $("#ID_AERODROMO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.valid) {

                                errorAddMessage("divErrorDatosAerodromo", "ulListaErrorDatosAerodromo", data.dato.MESSAGE);
                                
                            }
                            else {
                                console.log(data.dato.DESC_OPERADOR);
                                $('#divAeropuerto').html(data.dato.DESC_OPERADOR);
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

    
    $("#XID_FASE_VUELO").kendoComboBox({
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

    $("#XID_AERONAVE_PA").kendoComboBox({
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
                LimpiarMatricula();
                if ($.trim($("#XID_AERONAVE_PA").data("kendoComboBox").value()) != "" && $("#XID_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/NotificacionObligatoria/ListarMatricula",
                        data: {
                            Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.valid) {

                                errorAddMessage("divErrorDatosBasico", "ulListaErrorDatosBasico", data.dato.MESSAGE);
                                $("#btnAddMatricula").toggleDisable();
                            }
                            else {
                                $('#ID_AERONAVE_PA').val(data.dato.ID_AERONAVE_PA);
                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $('#DESC_EMPRESA').val(data.dato.RAZON_SOCIAL);
                                $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                                $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                                $("#btnAddMatricula").toggleEnable();
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

    $('.toggles').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    //Datos Aeronave
    $("#btnAddMatricula").toggleDisable();

    $("#btnAddMatricula").click(function () {
        AddMatricula();
    });

    loadDatosBasico();

    $("#gridDatosBasico").on("click", ".k-grid-EliminarMatricula", function (e) {
        e.preventDefault();
        var grid = $("#gridDatosBasico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar la matricula " + dataItem.MATRICULA + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    //Datos Vehiculo
    
    $("#btnAddVehiculo").click(function () {
        AddVehiculo();
    });

    loadDatosVehiculo();

    $("#gridDatosVehiculo").on("click", ".k-grid-EliminarVehiculo", function (e) {
        e.preventDefault();
        var grid = $("#gridDatosVehiculo").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar el vehículo " + dataItem.VEHICULO + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    //Guardar AGA
    $("#btnSaveNO").click(function () {
        if (validaTipoSuceso()) {
            if (validAeropuerto()) {
                if (validSuceso()) {
                    if (validObservacion()) {
                        if (validaArchivo()) {
                            saveGeneral();
                        }
                    }
                    
                }
            }            
        }
    });

    var maxLength = 4000;
    $('#OBS_SUCESO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaSucesoNO/IndexAga";
        window.location = url;
    });

    $("#btnBackAdmin").bind("click", function () {
        url = "/BandejaSucesoNO/Index";
        window.location = url;
    });

    $("#btnBackDSA").bind("click", function () {
        url = "/BandejaSucesoNO/IndexLiderAga";
        window.location = url;
    });

    $("#MATRICULA").blur(function (e) {
        if ($("#MATRICULA").val() != "") {

            $("#divErrorAeronave").hide();
            LimpiarMatricula();

            $.ajax({
                dataType: "json",
                url: "/NotificacionObligatoria/getNameMatricula",
                data: {
                    Index: $("#MATRICULA").val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.valid) {

                        errorAddMessage("divErrorAeronave", "ulListaErrorAeronave", data.message);

                    }
                    else {

                        if (!data.valid2) {
                            $('#ID_AERONAVE_PA').val(0);
                            $('#XID_MODELO_PA').val('');
                            $('#DESC_MODELO').val('');
                            $('#NRO_SERIE').val('');
                            $('#DESC_EMPRESA').val('');
                            $('#XID_FABRICANTE_PA').val('');
                            $('#DESC_FABRICANTE').val('');
                            $("#DESC_MODELO").toggleEnable();
                            $("#DESC_EMPRESA").toggleEnable();
                            $("#NRO_SERIE").toggleEnable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('off');
                            $('#matTrue').hide();
                            $('#matFalse').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                            $("#btnAddMatricula").toggleEnable();
                        }
                        else {
                            $('#ID_AERONAVE_PA').val(data.dato.ID_AERONAVE_PA);
                            //$('#MATRICULA').val(data.dato.MATRICULA);
                            $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                            $('#DESC_MODELO').val(data.dato.XDESMODELO);
                            $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                            $('#DESC_EMPRESA').val(data.dato.RAZON_SOCIAL);
                            $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                            $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                            $("#DESC_MODELO").toggleDisable();
                            $("#DESC_EMPRESA").toggleDisable();
                            $("#NRO_SERIE").toggleDisable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
                            $('#matFalse').hide();
                            $('#matTrue').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                            $("#btnAddMatricula").toggleEnable();
                        }

                    }

                    desbloqObject();

                }
            });
        }
    });

    $("#btnRefreshMatricula").click(function () {
        LimpiarMatricula();
        $('#MATRICULA').val('');
        $("#DESC_MODELO").toggleEnable();
        $("#DESC_EMPRESA").toggleEnable();
        $("#NRO_SERIE").toggleEnable();
        $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        $('#matTrue').hide();
        $('#matFalse').hide();
        $("#btnRefreshMatricula").toggleDisable();
        $("#MATRICULA").toggleEnable();
        $("#btnAddMatricula").toggleDisable();
    });
});

function validaTipoSuceso() {
    
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var cantidad = 0;

    var listTipo = [];
    $('input[name*="chkTitulo"]').each(function () {
        if ($(this).is(':checked')) {
            listTipo.push($(this).val());
        }
    });

    var listTipoAccidente = [];
    $('.slectOne').each(function () {
        if ($(this).is(':checked')) {
            listTipoAccidente.push($(this).val());
        }
    });

    var listTipoSuceso = [];
    $('.slectTwo').each(function () {
        if ($(this).is(':checked')) {
            listTipoSuceso.push($(this).val());
        }
    });
    
    if (listTipo.length == 0) {
        flg = false;
        objData.push({ "chkTitulo": [{ ErrorMessage: "Debe seleccionar el tipo de suceso" }] });
    } else {
        if (listTipoAccidente.length > 0 && listTipoSuceso.length > 0) {
            flg = false;
            objData.push({ "chkTipificacion": [{ ErrorMessage: "No puede seleccionar Accidentes e Incidentes Graves y Sucesos de Seguridad Operacional a la misma vez" }] });
        }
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

function validAeropuerto() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el nombre del aerodromo" }] })
        $("#ID_AERODROMO").data("kendoComboBox").focus();
    }
    

    if (flg) {
        $("#divErrorDatosAerodromo").hide();
    }
    else {
        $("#divErrorDatosAerodromo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAerodromo"></ul>');
        errorAddJS("divErrorDatosAerodromo", "ulListaErrorDatosAerodromo", objData)
    }

    return flg;
}

function validSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#FECHA_SUCESO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_SUCESO").parents("span").addClass("valError");
        objData.push({ "FECHA_SUCESO": [{ ErrorMessage: "Debe ingresar la fecha del suceso" }] })
        $("#FECHA_SUCESO").focus();
    }
    if ($("#XID_UBICACION_SUCESO").data("kendoComboBox").value() == null || $("#XID_UBICACION_SUCESO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_UBICACION_SUCESO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_UBICACION_SUCESO": [{ ErrorMessage: "Debe ingresar la ubicación del suceso" }] })
        $("#XID_UBICACION_SUCESO").data("kendoComboBox").focus();
    }
    if ($("#HORA_SUCESO").val() == "") {
        flg = false;
        $("#HORA_SUCESO").parents("span").addClass("valError");
        objData.push({ "HORA_SUCESO": [{ ErrorMessage: "Debe seleccionar la hora de suceso" }] })
        $("#HORA_SUCESO").focus();
    }

    if (flg) {
        $("#divErrorDatosSuceso").hide();
    }
    else {
        $("#divErrorDatosSuceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSuceso"></ul>');
        errorAddJS("divErrorDatosSuceso", "ulListaErrorDatosSuceso", objData)
    }

    return flg;
}

function validObservacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#OBS_SUCESO").val() == "") {
        flg = false;
        $("#OBS_SUCESO").parents("span").addClass("valError");
        objData.push({ "OBS_SUCESO": [{ ErrorMessage: "Debe ingresar la observacion del suceso" }] })
        $("#OBS_SUCESO").focus();
    }

    if (flg) {
        $("#divErrorDatosObs").hide();
    }
    else {
        $("#divErrorDatosObs").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosObs"></ul>');
        errorAddJS("divErrorDatosObs", "ulListaErrorDatosObs", objData)
    }

    return flg;
}

function saveGeneral() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_SUCESO_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO").val(),
        RAZON_SOCIAL: $("#divRazonSocial").html(),
        XID_HABILITACION: $("#XID_HABILITACION").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HORA_SUCESO").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        NOMBRE_EXPLOTADOR: $("#divAeropuerto").html(),
        LOCALIZACION_POSICION: $("#LOCALIZACION_POSICION").val(),
        XID_UBICACION_SUCESO: $("#XID_UBICACION_SUCESO").val(),
        NUMERO_VUELO: $("#NUMERO_VUELO").val(),
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        XID_NATURALEZA_VUELO: $("#XID_NATURALEZA_VUELO").val(),
        XID_FASE_VUELO: $("#XID_FASE_VUELO").val(),
        FLG_NOTIFICA: $('#FLG_NOTIFICA').is(':checked') == true ? true : false
    }
    console.log(T_GENM_SUCESO_NO);

    //Grid Datos Basico
    var l_Datos_Basico = [];
    var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid");
    if (gridDatosBasico != null) {

        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
        $.each(gridDatosBasico, function (index, item) {
            var objDatosBasico = {
                XID_DATOS_BASICO_NO: item.XID_DATOS_BASICO_NO,
                XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
                ID_AERONAVE_PA: item.ID_AERONAVE_PA,
                MATRICULA: item.MATRICULA,
                XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                DESC_FABRICANTE: item.DESC_FABRICANTE,
                XID_MODELO_PA: item.XID_MODELO_PA,
                DESC_MODELO: item.DESC_MODELO,
                NRO_SERIE: item.NRO_SERIE,
                DESC_EMPRESA: item.DESC_EMPRESA,
                FLG_MATRICULA_DGAC: item.FLG_MATRICULA_DGAC

            }
            l_Datos_Basico.push(objDatosBasico);
        });
    }
    console.log(l_Datos_Basico);

    //Grid Datos Vehiculo
    var l_Datos_Vehiculo = [];
    var gridDatosVehiculo = $("#gridDatosVehiculo").data("kendoGrid");
    if (gridDatosVehiculo != null) {

        var gridDatosVehiculo = $("#gridDatosVehiculo").data("kendoGrid").dataSource.data();
        $.each(gridDatosVehiculo, function (index, item) {
            var objDatosVehiculo = {
                XID_DATOS_VEHICULO_NO: item.XID_DATOS_VEHICULO_NO,
                XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
                VEHICULO: item.VEHICULO,
                PLACA_RODAJE: item.PLACA_RODAJE,
                CODIGO_AD: item.CODIGO_AD,
                PROPIETARIO: item.PROPIETARIO
            }
            l_Datos_Vehiculo.push(objDatosVehiculo);
        });
    }
    console.log(l_Datos_Vehiculo);

    var T_GEND_DET_TITULO_NO = {};
    var l_Titulo_Suceso = [];
    $('input[name*="chkTitulo"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');
            var T_GEND_TITULO_SUCESO_NO = {
                XID_DET_TITULO_SUCESO_NO: array_inspeccion[0],
                ID_TITULO_SUCESO_NO: array_inspeccion[1]
            }

            l_Titulo_Suceso.push(T_GEND_TITULO_SUCESO_NO);

            var idx2 = $("#ID_DET_TITULO_NO_" + array_inspeccion[1]).val();
            console.log(idx2);
            if (idx2 != undefined) {
                var array2 = idx2.split('|');

                T_GEND_TITULO_SUCESO_NO = {
                    XID_DET_TITULO_SUCESO_NO: array2[0],
                    ID_TITULO_SUCESO_NO: array2[1]
                }
                l_Titulo_Suceso.push(T_GEND_TITULO_SUCESO_NO);

            }
            
        }
    });
    console.log(l_Titulo_Suceso);
    

    var o_T_GENM_SUCESO_NO = JSON.stringify(T_GENM_SUCESO_NO);
    var lDatosBasico = JSON.stringify(l_Datos_Basico);
    var lDatosVehiculo = JSON.stringify(l_Datos_Vehiculo);
    var lTituloSuceso = JSON.stringify(l_Titulo_Suceso);

    formData.append("oSuceso", o_T_GENM_SUCESO_NO);
    formData.append("lDatosBasico", lDatosBasico);
    formData.append("lDatosVehiculo", lDatosVehiculo);
    formData.append("lTituloSuceso", lTituloSuceso);

    var totalArchivo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }
    
    $.ajax({
        datatype: 'json',
        url: '/NotificacionObligatoria/SaveAgaNO',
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
                desbloqObject();
            } else {
                window.location = "/BandejaSucesoNO/IndexAga";
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });
    
}

function loadDatosBasico() {

    $("#gridDatosBasico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/NotificacionObligatoria/ListarDatosBasico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_SUCESO_NO').val() });
            }
        },
        schema: {
            data: "l_DATOS_BASICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DATOS_BASICO_NO: { type: "string" },
                    ID_AERONAVE_PA: { type: "string" },
                    MATRICULA: { type: "string" },
                    NRO_SERIE: { type: "string" },
                    XID_MODELO_PA: { type: "string" },
                    DESC_MODELO: { type: "string" },
                    DESC_EMPRESA: { type: "string" },
                    XID_FABRICANTE_PA: { type: "string" },
                    DESC_FABRICANTE: { type: "string" },
                    FLG_MATRICULA_DGAC: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridDatosBasico").kendoGrid({

        dataSource: dataSource,
        //selectable: true,
        columns: [
            {
                field: "XID_DATOS_BASICO_NO",
                title: "XID_DATOS_BASICO_NO",
                hidden: true
            }, {
                field: "ID_AERONAVE_PA",
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "MATRICULA",
                title: "MATRÍCULA",
                width: 110
            }, {
                field: "NRO_SERIE",
                title: "NRO SERIE",
                width: 110
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "TIPO DE AERONAVE",
                flex: 1
            }, {
                field: "DESC_EMPRESA",
                title: "EXPLOTADOR AÉREO",
                flex: 1
            }, {
                field: "XID_FABRICANTE_PA",
                title: "XID_FABRICANTE_PA",
                hidden: true
            }, {
                field: "DESC_FABRICANTE",
                title: "DESC_FABRICANTE",
                hidden: true
            }, {
                field: "FLG_MATRICULA_DGAC",
                title: "FLG_MATRICULA_DGAC",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarMatricula' data-toggle='tooltip' data-placement='bottom' title='Eliminar Matricula'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddMatricula() {
    if (ValidaMatricula()) {

        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridDatosBasico, function (index, item) {
            if ($.trim(item.MATRICULA).toUpperCase() == $.trim($("#MATRICULA").val()).toUpperCase()) {
                bootbox.alert("La matrícula ya esta agregada");
                flg = false;
                return false;
            }
        })
        

        if (flg) {
            $("#gridDatosBasico")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_DATOS_BASICO_NO: "",
                            ID_AERONAVE_PA: $("#ID_AERONAVE_PA").val(),
                            MATRICULA: $("#MATRICULA").val().toUpperCase(),
                            XID_MODELO_PA: $("#XID_MODELO_PA").val(),
                            DESC_MODELO: $("#DESC_MODELO").val().toUpperCase(),
                            NRO_SERIE: $("#NRO_SERIE").val().toUpperCase(),
                            DESC_EMPRESA: $("#DESC_EMPRESA").val().toUpperCase(),
                            XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
                            DESC_FABRICANTE: $("#DESC_FABRICANTE").val().toUpperCase(),
                            FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false
                        });
            LimpiarMatricula();
            
            $('#MATRICULA').val('');
            $("#DESC_MODELO").toggleEnable();
            $("#DESC_EMPRESA").toggleEnable();
            $("#NRO_SERIE").toggleEnable();
            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
            $('#matTrue').hide();
            $('#matFalse').hide();
            $("#btnRefreshMatricula").toggleDisable();
            $("#MATRICULA").toggleEnable();
            $("#btnAddMatricula").toggleDisable();
        }
    }
}

function ValidaMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#MATRIUCLA").val() == "") {
        flg = false;
        objData.push({ "MATRIUCLA": [{ ErrorMessage: "Debe ingresar una matrícula" }] })
    }
    if (flg) {
        $("#divErrorAeronave").hide();
    }
    else {
        $("#divErrorAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAeronave"></ul>');
        errorAddJS("divErrorAeronave", "ulListaErrorAeronave", objData)
    }

    return flg;

}

function LimpiarMatricula() {

    $("#XID_DATOS_BASICO_NO").val('');
    $("#ID_AERONAVE_PA").val('');
    //$("#MATRICULA").val('');
    $("#XID_MODELO_PA").val('');
    $("#DESC_MODELO").val('');
    $("#NRO_SERIE").val('');
    $("#DESC_EMPRESA").val('');
    $("#XID_FABRICANTE_PA").val('');
    $("#DESC_FABRICANTE").val('');
}

function loadDatosVehiculo() {

    $("#gridDatosVehiculo").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/NotificacionObligatoria/ListarDatosVehiculo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_SUCESO_NO').val() });
            }
        },
        schema: {
            data: "l_DATOS_VEHICULO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DATOS_VEHICULO_NO: { type: "string" },
                    VEHICULO: { type: "string" },
                    PLACA_RODAJE: { type: "string" },
                    CODIGO_AD: { type: "string" },
                    PROPIETARIO: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridDatosVehiculo").kendoGrid({

        dataSource: dataSource,
        //selectable: true,
        columns: [
            {
                field: "XID_DATOS_VEHICULO_NO",
                title: "XID_DATOS_VEHICULO_NO",
                hidden: true
            }, {
                field: "VEHICULO",
                title: "VEHÍCULO",
                flex: 1
            }, {
                field: "PLACA_RODAJE",
                title: "PLACA RODAJE",
                flex: 1
            }, {
                field: "CODIGO_AD",
                title: "CÓDIGO ASIGNADO VEHÍCULO",
                flex: 1
            }, {
                field: "PROPIETARIO",
                title: "PROPIETARIO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarVehiculo' data-toggle='tooltip' data-placement='bottom' title='Eliminar Vehiculo'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddVehiculo() {
    if (ValidaVehiculo()) {

        var gridDatosVehiculo = $("#gridDatosVehiculo").data("kendoGrid").dataSource.data();
        var flg = true;

        /*
        $.each(gridDatosVehiculo, function (index, item) {
            if ($.trim(item.VEHICULO).toUpperCase() == $.trim($("#VEHICULO").val()).toUpperCase()) {
                bootbox.alert("El vehículo ya esta agregada");
                flg = false;
                return false;
            }
        })*/

        if (flg) {
            $("#gridDatosVehiculo")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_DATOS_VEHICULO_NO: "",
                            VEHICULO: $("#VEHICULO").val().toUpperCase(),
                            PLACA_RODAJE: $("#PLACA_RODAJE").val().toUpperCase(),
                            CODIGO_AD: $("#CODIGO_AD").val().toUpperCase(),
                            PROPIETARIO: $("#PROPIETARIO").val().toUpperCase()
                        });
            LimpiarVehiculo();
        }
    }
}

function ValidaVehiculo() {
    
    var flg = true;
    
    
    if ($("#VEHICULO").val() == "" && $("#PLACA_RODAJE").val() == "" && $("#CODIGO_AD").val() == "" && $("#PROPIETARIO").val() == "")
    {
        
        bootbox.alert("Debe ingresar al menos un dato del vehículo");
        flg = false;
        //$("#VEHICULO").parents("span").addClass("valError");
        //objData.push({ "VEHICULO": [{ ErrorMessage: "Debe ingresar al menos un dato del vehículo" }] })
    }
   

    return flg;
}


function validaArchivo() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var totalArchivo = document.getElementById("file_archivo").files.length;
    console.log(totalArchivo);

    if (totalArchivo > 5) {

        flg = false;
        objData.push({ "file_archivo": [{ ErrorMessage: "El máximo número de archivos a adjuntar es 5 archivos" }] })

    }
    if (flg) {
        $("#divErrorArchivo").hide();
    }
    else {
        $("#divErrorArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorArchivo"></ul>');
        errorAddJS("divErrorArchivo", "ulListaErrorArchivo", objData)
    }

    return flg;
};

function LimpiarVehiculo() {

    $("#XID_DATOS_VEHICULO_NO").val('');
    $("#VEHICULO").val('');
    $("#PLACA_RODAJE").val('');
    $("#CODIGO_AD").val('');
    $("#PROPIETARIO").val('');
}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/NotificacionObligatoria/DownloadArchivo?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 200000);
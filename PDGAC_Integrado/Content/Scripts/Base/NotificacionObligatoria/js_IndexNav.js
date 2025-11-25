$(document).ready(function () {

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    
    $("#FECHA_REPORTE").css("width", "100%").kendoDatePicker();
    $('#datetimepickerHoraRegistro').clockpicker();
    $("#btnRefreshMatricula").toggleDisable();
    $("#btnRefreshPersonal").hide();
    //$("#btnCancelAeronavePiloto").hide();
    $('#FECHA_REPORTE').data('kendoDatePicker').enable(false);

    $('[data-tool="tooltip"]').tooltip();
    //$("input.myClass[type=checkbox]")
    $('a[data-toggle=tab]').click(function () {
        console.log(this.id);
        console.log($(this).attr('data-nombre'));
        var nombres = $(this).attr('data-nombre')
        $(".labelTitulo").html(nombres);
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
    
    $("#ID_AERODROMO_ORIGEN").kendoComboBox({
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

    $("#ID_AERODROMO_DESTINO").kendoComboBox({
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
                $("#divErrorDatosBasico").hide();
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
                                
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

    $("#XID_TIPO_LICENCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            $("#divErrorDatosTripulante").hide();
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            
            LimpiarPersonalAeronautico();
            $("#NRO_LICENCIA").val('');

        }
    });
    //Datos Basicos

    $("#gridDatosBasico").on("click", ".k-grid-EliminarInfo", function (e) {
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
    
    //Datos Aeronave
    loadDatosBasico();

    $("#NRO_PASAJERO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $("#btnAddInfo").click(function () {
        AddAddInfo();
    });

    $("#btnSearchPersonal").click(function () {
        _GetInfoPersonal();
    });

    $('#NRO_LICENCIA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoPersonal();
        }
    });

    $("#btnRefreshPersonal").click(function () {
        LimpiarPersonalAeronautico();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
        $("#NRO_LICENCIA").val('');
        $("#btnSearchPersonal").show();
        $("#btnRefreshPersonal").hide();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
        $("#NRO_LICENCIA").toggleEnable();
    });

    $("#btnRefreshMatricula").click(function () {
        LimpiarMatricula();

        $('#MATRICULA').val('');
        $("#DESC_MODELO").toggleDisable();
        $("#DESC_EMPRESA").toggleDisable();
        $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        $('#matTrue').hide();
        $('#matFalse').hide();
        $("#btnRefreshMatricula").toggleDisable();
        $("#MATRICULA").toggleEnable();
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaSucesoNO/IndexNav";
        window.location = url;
    });

    $("#btnBackAdmin").bind("click", function () {
        url = "/BandejaSucesoNO/Index";
        window.location = url;
    });

    $("#btnBackDSA").bind("click", function () {
        url = "/BandejaSucesoNO/IndexLiderNav";
        window.location = url;
    });

    $("#btnAddAeronavePiloto").click(function () {
        
        $('#divDatoAeronave').show();
        $('#divDatoPiloto').show();
        $('#divListado').show();
        $('#btnAddAeronavePiloto').hide();
        $('#btnCancelAeronavePiloto').show();
        $('#FLG_DATA_AIR_PILOT').val(1);
    });

    $("#btnCancelAeronavePiloto").click(function () {

        $('#divDatoAeronave').hide();
        $('#divDatoPiloto').hide();
        $('#divListado').hide();
        $('#btnAddAeronavePiloto').show();
        $('#btnCancelAeronavePiloto').hide();
        $('#FLG_DATA_AIR_PILOT').val(0);
    });

    //Guardar Nav
    $("#btnSaveNAV").click(function () {
         
        if (validAerodromo()) {
            if (validEvento()) {
                if (validSuceso()) {
                    if (validBasico()) {
                        if (validArchivo()) {
                            saveGeneral();
                        }
                    }
                }
            }
        }

    });

    $("#FLG_MATRICULA_DGAC").bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#btnClearPersonaLic").bind("click", function () {
        
        $("#NRO_LICENCIA").val('');
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
        $("#NOMBRE_COMPLETO").val('');

        $("#ID_PERSONAL_AERONAUTICO").val('0');
        $("#NOMBRES").val('');
        $("#APELLIDO_PATERNO").val('');
        $("#APELLIDO_MATERNO").val('');
        $("#DESC_TIPO_LICENCIA").val('');
        $("#ID_LICENCIA").val('0');
        $("#ID_TIPO_LICENCIA").val('0');

        $("#NOMBRE_COMPLETO").toggleEnable();
    });

    $("#btnClearPersona").bind("click", function () {
        $("#ID_TIPO_DOCU_NOTIFICADOR_NO").val(0);
        $("#NUMERO_DNI_NOTIFICADOR_NO").val('');
        $("#NOMBRE_SUPERVISOR").val('')
        $("#NOMBRE_NOTIFICADOR_NO").val('');
        $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val('');
        $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val('');
        $("#NRO_LIC_NOT").val('');
        $("#DESC_TIPO_LIC_NOT").val('');
        $("#NOMBRE_SUPERVISOR").toggleEnable();
    });

    /*
    $('#FLG_MATRICULA_DGAC').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divMatriculaOn").show();
            $("#divMatriculaOff").hide();

            $("#MATRICULA").val('');
            $("#DESC_EMPRESA").val('');
            $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
            $("#ID_AERONAVE_PA").val('0');
            $("#XID_MODELO_PA").val('');
            $("#DESC_MODELO").val('');
            $("#XID_FABRICANTE_PA").val('');
            $("#DESC_FABRICANTE").val('');
            

            $("#DESC_MODELO").toggleDisable();
            $("#DESC_EMPRESA").toggleDisable();
        }
        else {
            $("#divMatriculaOn").hide();
            $("#divMatriculaOff").show();

            $("#MATRICULA").val('');
            $("#DESC_EMPRESA").val('');
            $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
            $("#ID_AERONAVE_PA").val('0');
            $("#XID_MODELO_PA").val('');
            $("#DESC_MODELO").val('');
            $("#XID_FABRICANTE_PA").val('');
            $("#DESC_FABRICANTE").val('');
            

            $("#DESC_MODELO").toggleEnable();
            $("#DESC_EMPRESA").toggleEnable();
        }
    });
    */
    $("#FLG_ORIGEN").bootstrapToggle({
        on: 'OACI',
        off: 'OTRO'
    });

    $('#FLG_ORIGEN').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divOrigenOn").show();
            $("#divOrigenOff").hide();

            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#DESC_ORIGEN").val('');
        }
        else {
            $("#divOrigenOn").hide();
            $("#divOrigenOff").show();

            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#DESC_ORIGEN").val('');
        }
    });

    $("#FLG_DESTINO").bootstrapToggle({
        on: 'OACI',
        off: 'OTRO'
    });

    $('#FLG_DESTINO').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divDestinoOn").show();
            $("#divDestinoOff").hide();

            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#DESC_DESTINO").val('');
        }
        else {
            $("#divDestinoOn").hide();
            $("#divDestinoOff").show();

            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#DESC_DESTINO").val('');
        }
    });

    var maxLength = 4000;
    $("#OBS_SUCESO").keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });

    $(".clsradio").click(function () {
        var radioValue = $("input[name='inlineRadioBus']:checked").val();
        console.log(radioValue);
        if (radioValue == "1") {
            
            $("#divNombreAeronautico").show();
            $("#divTipoLicencia").hide();

            $("#NRO_LICENCIA").val('');
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NOMBRE_COMPLETO").val('');

            $("#ID_PERSONAL_AERONAUTICO").val('0');
            $("#NOMBRES").val('');
            $("#APELLIDO_PATERNO").val('');
            $("#APELLIDO_MATERNO").val('');
            $("#DESC_TIPO_LICENCIA").val('');
            $("#ID_LICENCIA").val('0');
            $("#ID_TIPO_LICENCIA").val('0');

            $("#NOMBRE_COMPLETO").toggleEnable();
            $("#btnClearPersonaLic").toggleEnable();

        } else {
            
            $("#divNombreAeronautico").show();
            $("#divTipoLicencia").show();

            $("#NRO_LICENCIA").val('');
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NOMBRE_COMPLETO").val('');

            $("#ID_PERSONAL_AERONAUTICO").val('0');
            $("#NOMBRES").val('');
            $("#APELLIDO_PATERNO").val('');
            $("#APELLIDO_MATERNO").val('');
            $("#DESC_TIPO_LICENCIA").val('');
            $("#ID_LICENCIA").val('0');
            $("#ID_TIPO_LICENCIA").val('0');

            $("#NOMBRE_COMPLETO").toggleDisable();
            $("#btnClearPersonaLic").toggleDisable();
        }
    });

    $('#NOMBRE_COMPLETO').typeahead({
        source: function (query, process) {
            if (query.length > 2) {
                return $.getJSON(
                '/NotificacionObligatoria/ListarPersonal',
                { In_Criterio: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                            ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                            ID_LICENCIA: item.ID_LICENCIA,
                            NOMBRES: item.NOMBRES,
                            APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                            APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                            DESC_TIPO_LICENCIA: item.DESCRIPCION_ESPANOL,
                            NRO_LICENCIA: item.NRO_LICENCIA,
                            ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA
                        });
                    });
                    return process(dato);

                });
            }            
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {
            
            $("#ID_PERSONAL_AERONAUTICO").val(item.ID_PERSONAL_AERONAUTICO);
            $("#NOMBRES").val(item.NOMBRES);
            $("#APELLIDO_PATERNO").val(item.APELLIDO_PATERNO);
            $("#APELLIDO_MATERNO").val(item.APELLIDO_MATERNO);
            $("#ID_TIPO_LICENCIA").val(item.ID_TIPO_LICENCIA);
            $("#ID_LICENCIA").val(item.ID_LICENCIA);
            $("#NRO_LICENCIA").val(item.NRO_LICENCIA);
            $("#DESC_TIPO_LICENCIA").val(item.DESC_TIPO_LICENCIA);
            $("#NOMBRE_COMPLETO").toggleDisable();
            return item.NOMBRE_COMPLETO;


        },
        //afterSelect: function (args) {
        //    //console.log($("#XID_PERSONAL_AERONAUTICO").val());
        //    console.log(args);
        //}
    });

    $('#NOMBRE_SUPERVISOR').typeahead({
        source: function (query, process) {
            if (query.length > 2) {
                return $.getJSON(
                '/NotificacionObligatoria/ListarPersonalNav',
                { In_Criterio: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            ID_TIPO_DOCUMENTO: item.ID_TIPO_DOCUMENTO,
                            NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                            NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                            NOMBRES: item.NOMBRES,
                            APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                            APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                            DESC_TIPO_LICENCIA: item.DESCRIPCION_ESPANOL,
                            NRO_LICENCIA: item.NRO_LICENCIA
                        });
                    });
                    return process(dato);

                });
            }
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {

            $("#ID_TIPO_DOCU_NOTIFICADOR_NO").val(item.ID_TIPO_DOCUMENTO);
            $("#NUMERO_DNI_NOTIFICADOR_NO").val(item.NUMERO_DOCUMENTO);
            $("#NOMBRE_SUPERVISOR").val(item.NOMBRE_COMPLETO)
            $("#NOMBRE_NOTIFICADOR_NO").val(item.NOMBRES);
            $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val(item.APELLIDO_PATERNO);
            $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val(item.APELLIDO_MATERNO);
            $("#NRO_LIC_NOT").val(item.NRO_LICENCIA);
            $("#DESC_TIPO_LIC_NOT").val(item.DESC_TIPO_LICENCIA);
            $("#NOMBRE_SUPERVISOR").toggleDisable();
            return item.NOMBRE_COMPLETO;


        },
        //afterSelect: function (args) {
        //    //console.log($("#XID_PERSONAL_AERONAUTICO").val());
        //    console.log(args);
        //}
    });

    $("#MATRICULA").blur(function (e) {
        if ($("#MATRICULA").val() != "") {
            
            $("#divErrorDatosBasico").hide();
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

                        errorAddMessage("divErrorDatosBasico", "ulListaErrorDatosBasico", data.message);

                    }
                    else {

                        if (!data.valid2)
                        {
                            $('#ID_AERONAVE_PA').val(0);
                            $('#XID_MODELO_PA').val('');
                            $('#DESC_MODELO').val('');
                            $('#NRO_SERIE').val('');
                            $('#DESC_EMPRESA').val('');
                            $('#XID_FABRICANTE_PA').val('');
                            $('#DESC_FABRICANTE').val('');
                            $("#DESC_MODELO").toggleEnable();
                            $("#DESC_EMPRESA").toggleEnable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('off');
                            $('#matTrue').hide();
                            $('#matFalse').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                        }
                        else
                        {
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
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
                            $('#matFalse').hide();
                            $('#matTrue').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
                        }

                    }

                    desbloqObject();

                }
            });
        }
    });

    

});



function LimpiarRepresentante() {

    $("#NOMBRE_NOTIFICADOR_NO").val('');
    $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val('');
    $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val('');
    $("#DIRECCION_NOTIFICADOR_NO").val('');
    $("#CORREO_NOTIFICADOR_NO").val('');
    $("#TELEFONO_NOTIFICADOR_NO").val('');
    $("#DESC_CARGO_NOTIFICADOR_NO").val('');
}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetDatosNotificador",
            data: {
                XID_TIPO_DOCUMENTO: $("#XTIPO_DOCU_NOTIFICADOR_NO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DNI_NOTIFICADOR_NO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosNotificador", "ulListaErrorDatosNotificador", data.errores);
                    if (data.flg_conexion) {
                        //$("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRE_NOTIFICADOR_NO").val('');
                        $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val('');
                        $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val('');
                        $("#NOMBRE_NOTIFICADOR_NO").toggleEnable();
                        $("#APELLIDO_PATERNO_NOTIFICADOR_NO").toggleEnable();
                        $("#APELLIDO_MATERNO_NOTIFICADOR_NO").toggleEnable();
                        //$("#btnAddRepresentante").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRE_NOTIFICADOR_NO').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_NOTIFICADOR_NO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_NOTIFICADOR_NO').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }
}

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XTIPO_DOCU_NOTIFICADOR_NO").data("kendoComboBox").value() == null || $("#XTIPO_DOCU_NOTIFICADOR_NO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPO_DOCU_NOTIFICADOR_NO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_DOCU_NOTIFICADOR_NO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DNI_NOTIFICADOR_NO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DNI_NOTIFICADOR_NO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosNotificador").hide();
    }
    else {
        $("#divErrorDatosNotificador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosNotificador"></ul>');
        errorAddJS("divErrorDatosNotificador", "ulListaErrorDatosNotificador", objData)
    }

    return flg;
}



function loadDatosBasico() {

    $("#gridDatosBasico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/NotificacionObligatoria/ListarDatosBasicoNav",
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
                    FLG_MATRICULA_DGAC: { type: "string" },
                    MATRICULA: { type: "string" },
                    NRO_VUELO: { type: "string" },
                    NRO_SERIE: { type: "string" },
                    XID_MODELO_PA: { type: "string" },
                    DESC_MODELO: { type: "string" },
                    DESC_EMPRESA: { type: "string" },
                    XID_FABRICANTE_PA: { type: "string" },
                    DESC_FABRICANTE: { type: "string" },
                    FLG_ORIGEN: { type: "string" },
                    ID_AERODROMO_ORIGEN: { type: "string" },
                    DESC_ORIGEN: { type: "string" },
                    FLG_DESTINO: { type: "string" },
                    ID_AERODROMO_DESTINO: { type: "string" },
                    DESC_DESTINO: { type: "string" },
                    RUTA: { type: "string" },
                    NRO_PASAJERO: { type: "string" },
                    XID_DATOS_LICENCIA_NO: { type: "string" },
                    ID_PERSONAL_AERONAUTICO: { type: "string" },
                    ID_TIPO_LICENCIA: { type: "string" },
                    ID_LICENCIA: { type: "string" },
                    DESC_TIPO_LICENCIA: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" }                   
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
                field: "FLG_MATRICULA_DGAC",
                title: "FLG_MATRICULA_DGAC",
                hidden: true
            }, {
                field: "NRO_VUELO",
                title: "IDENTIFICACIÓN VUELO",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                width: 110
            }, {
                field: "NRO_VUELO",
                title: "NRO VUELO",
                hidden: true
            }, {
                field: "NRO_SERIE",
                title: "NRO SERIE",
                hidden: true
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "MODELO",
                width: 120
            }, {
                field: "DESC_EMPRESA",
                title: "EMPRESA",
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
                field: "FLG_ORIGEN",
                title: "FLG_ORIGEN",
                hidden: true
            }, {
                field: "ID_AERODROMO_ORIGEN",
                title: "ID_AERODROMO_ORIGEN",
                hidden: true
            }, {
                field: "DESC_ORIGEN",
                title: "ORIGEN",
                flex: 1
            }, {
                field: "FLG_DESTINO",
                title: "FLG_DESTINO",
                hidden: true
            }, {
                field: "ID_AERODROMO_DESTINO",
                title: "ID_AERODROMO_DESTINO",
                hidden: true
            }, {
                field: "DESC_DESTINO",
                title: "DESTINO",
                flex: 1
            }, {
                field: "RUTA",
                title: "RUTA",
                hidden: true
            }, {
                field: "NRO_PASAJERO",
                title: "NRO_PASAJERO",
                hidden: true
            }, {
                field: "XID_DATOS_LICENCIA_NO",
                title: "XID_DATOS_LICENCIA_NO",
                hidden: true
            }, {
                field: "ID_PERSONAL_AERONAUTICO",
                title: "ID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "ID_TIPO_LICENCIA",
                title: "ID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "ID_LICENCIA",
                title: "ID_LICENCIA",
                hidden: true
            }, {
                field: "DESC_TIPO_LICENCIA",
                title: "TIPO LICENCIA",
                hidden: true
            }, {
                field: "NRO_LICENCIA",
                title: "NRO",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                hidden: true
            }, {
                field: "APELLIDO_PATERNO",
                title: "APELLIDO_PATERNO",
                hidden: true
            }, {
                field: "APELLIDO_MATERNO",
                title: "APELLIDO_MATERNO",
                hidden: true
            }, {
                field: "NOMBRE_COMPLETO",
                title: "PILOTO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarInfo' data-toggle='tooltip' data-placement='bottom' title='Eliminar Matricula'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}


function AddAddInfo() {
    if (ValidaMatricula()) {

        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridDatosBasico, function (index, item) {
            if ($.trim(item.MATRICULA).toUpperCase() == $.trim($("#MATRICULA").val()).toUpperCase()) {
                bootbox.alert("La matricula ya esta agregada");
                flg = false;
                return false;
            }
        });
        /*
        $.each(gridDatosBasico, function (index, item) {
            if ($.trim(item.ID_TIPO_LICENCIA) != null || $.trim(item.ID_TIPO_LICENCIA) != "" || $.trim(item.ID_TIPO_LICENCIA) != 0) {
                if ($.trim(item.ID_TIPO_LICENCIA) + '' + $.trim(item.NRO_LICENCIA) == $.trim($("#ID_TIPO_LICENCIA").val()) + '' + $.trim($("#NRO_LICENCIA").val())) {
                    bootbox.alert("El personal aeronútico ya esta agregado");
                    flg = false;
                    return false;
                }
            }
            
        });
        */

        if (flg) {
            $("#gridDatosBasico")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_DATOS_BASICO_NO: "",
                            ID_AERONAVE_PA: $("#ID_AERONAVE_PA").val(),
                            FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false,
                            MATRICULA: $("#MATRICULA").val().toUpperCase(),
                            NRO_VUELO: $("#NRO_VUELO").val().toUpperCase(),
                            NRO_SERIE: $("#NRO_SERIE").val().toUpperCase(),
                            XID_MODELO_PA: $("#XID_MODELO_PA").val(),
                            DESC_MODELO: $("#DESC_MODELO").val().toUpperCase(),
                            DESC_EMPRESA: $("#DESC_EMPRESA").val().toUpperCase(),
                            XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
                            DESC_FABRICANTE: $("#DESC_FABRICANTE").val().toUpperCase(),
                            FLG_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? true : false,
                            ID_AERODROMO_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value()) : 0,
                            DESC_ORIGEN: $('#FLG_ORIGEN').is(':checked') == true ? $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").text()) : $("#DESC_ORIGEN").val().toUpperCase(),
                            FLG_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? true : false,
                            ID_AERODROMO_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value()) : 0,
                            DESC_DESTINO: $('#FLG_DESTINO').is(':checked') == true ? $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").text()) : $("#DESC_DESTINO").val().toUpperCase(),
                            RUTA: $("#RUTA").val(),
                            NRO_PASAJERO: $("#NRO_PASAJERO").val(),
                            XID_DATOS_LICENCIA_NO: "",
                            ID_PERSONAL_AERONAUTICO: $("#ID_PERSONAL_AERONAUTICO").val(),
                            ID_TIPO_LICENCIA: $("#ID_TIPO_LICENCIA").val(),
                            ID_LICENCIA: $("#ID_LICENCIA").val(),
                            DESC_TIPO_LICENCIA: $("#DESC_TIPO_LICENCIA").val(),
                            NRO_LICENCIA: $("#NRO_LICENCIA").val(),
                            NOMBRES: $("#NOMBRES").val(),
                            APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
                            APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
                            NOMBRE_COMPLETO: $("#ID_LICENCIA").val() == 0 ? $("#NOMBRE_COMPLETO").val().toUpperCase() : ($("#NOMBRES").val() + ' ' + $("#APELLIDO_PATERNO").val() + ' ' + $("#APELLIDO_MATERNO").val())
                        });
            LimpiarMatricula();
            $('#MATRICULA').val('');
            $("#NRO_VUELO").val('');
            $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
            $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
            $("#RUTA").val('');
            $("#NRO_PASAJERO").val('');
            $("#DESC_ORIGEN").val('');
            $("#DESC_DESTINO").val('');

            $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
            $('#matTrue').hide();
            $('#matFalse').hide();
            $("#btnRefreshMatricula").toggleDisable();
            $("#MATRICULA").toggleEnable();

            LimpiarPersonalAeronautico();
            //$("#XID_AERONAVE_PA").data("kendoComboBox").value('');

            $("#XID_TIPO_LICENCIA").data("kendoComboBox").value('');
            $("#NRO_LICENCIA").val('');
            $("#btnSearchPersonal").show();
            $("#btnRefreshPersonal").hide();
            $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
            $("#NRO_LICENCIA").toggleEnable();
            $("#NOMBRE_COMPLETO").toggleEnable();
            $("#divErrorDatosTripulante").hide();
        }
    }
}

function ValidaMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#MATRICULA").val() == null || $("#MATRICULA").val() == "") {
        flg = false;
        $("#MATRICULA").parents("span").addClass("valError");
        objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar una matricula" }] })
    }

    if ($("#NRO_VUELO").val() == null || $("#NRO_VUELO").val() == "") {
        flg = false;
        $("#NRO_VUELO").parents("span").addClass("valError");
        objData.push({ "NRO_VUELO": [{ ErrorMessage: "Debe ingresar la identificación del vuelo" }] })
    }
        

    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;

}

function ValidaPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar la licencia" }] })
    }
    if ($("#NRO_LICENCIA").val() == null || $("#NRO_LICENCIA").val() == "") {
        flg = false;
        $("#NRO_LICENCIA").parents("span").addClass("valError");
        objData.push({ "NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el nro licencia" }] })
    }

    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;

}


function saveGeneral() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_SUCESO_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        ID_TITULO_SUCESO_NO: $("input[name='inlineRadioOptions']:checked").val(),
        RAZON_SOCIAL: $("#divRazonSocial p").html(),        
        XID_HABILITACION: $("#XID_HABILITACION").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HORA_SUCESO").val(),
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        OBS_ADICIONAL: $("#OBS_ADICIONAL").val(),
        OBS_TITULO: $("#OBS_TITULO").val(),
        FLG_DATA_AIR_PILOT: $("#FLG_DATA_AIR_PILOT").val()
    }
    //console.log(T_GENM_SUCESO_NO);

    var T_GENM_DATOS_AERODROMO_NO = {
        XID_DATOS_AERODROMO_NO: $("#XID_DATOS_AERODROMO_NO").val(),
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_AERODROMO: $("#XID_AERODROMO").val(),
        XID_DEPENDENCIA_ATS: $("#XID_DEPENDENCIA_ATS").val(),
        CODIGO_DEPENDENCIA: $("#CODIGO_DEPENDENCIA").val()
    }
    //console.log(T_GENM_DATOS_AERODROMO_NO);

    var T_GENM_NOTIFICADOR_NO = {
        NRO_LIC_NOT: $("#NRO_LIC_NOT").val(),
        ID_TIPO_DOCU_NOTIFICADOR_NO: $("#ID_TIPO_DOCU_NOTIFICADOR_NO").val(),
        NUMERO_DNI_NOTIFICADOR_NO: $("#NUMERO_DNI_NOTIFICADOR_NO").val(),
        DESC_TIPO_LIC_NOT: $("#DESC_TIPO_LIC_NOT").val(),
        NOMBRE_SUPERVISOR: $("#NOMBRE_SUPERVISOR").val(),
        NOMBRE_NOTIFICADOR_NO: $("#NOMBRE_NOTIFICADOR_NO").val(),
        APELLIDO_PATERNO_NOTIFICADOR_NO: $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val(),
        APELLIDO_MATERNO_NOTIFICADOR_NO: $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val()
    }
    //console.log(T_GENM_NOTIFICADOR_NO);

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
                FLG_MATRICULA_DGAC: item.FLG_MATRICULA_DGAC,
                MATRICULA: item.MATRICULA,
                NRO_VUELO: item.NRO_VUELO,
                XID_MODELO_PA: item.XID_MODELO_PA,
                DESC_MODELO: item.DESC_MODELO,
                XID_FABRICANTE_PA: item.XID_FABRICANTE_PA,
                DESC_FABRICANTE: item.DESC_FABRICANTE,
                NRO_SERIE: item.NRO_SERIE,
                DESC_EMPRESA: item.DESC_EMPRESA,
                FLG_ORIGEN: item.FLG_ORIGEN,
                ID_AERODROMO_ORIGEN: item.ID_AERODROMO_ORIGEN,
                DESC_ORIGEN: item.DESC_ORIGEN,
                FLG_DESTINO: item.FLG_DESTINO,
                ID_AERODROMO_DESTINO: item.ID_AERODROMO_DESTINO,
                DESC_DESTINO: item.DESC_DESTINO,
                RUTA: item.RUTA,
                NRO_PASAJERO: item.NRO_PASAJERO,
                XID_DATOS_LICENCIA_NO: item.XID_DATOS_LICENCIA_NO,
                ID_PERSONAL_AERONAUTICO: item.ID_PERSONAL_AERONAUTICO,
                NOMBRES: item.NOMBRES,
                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                ID_TIPO_LICENCIA: item.ID_TIPO_LICENCIA,
                ID_LICENCIA: item.ID_LICENCIA,
                NRO_LICENCIA: item.NRO_LICENCIA,
                NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
            }
            l_Datos_Basico.push(objDatosBasico);
        });
    }
    console.log(l_Datos_Basico);
    
    var o_T_GENM_SUCESO_NO = JSON.stringify(T_GENM_SUCESO_NO);
    var o_T_GENM_DATOS_AERODROMO_NO = JSON.stringify(T_GENM_DATOS_AERODROMO_NO);
    var o_T_GENM_NOTIFICADOR_NO = JSON.stringify(T_GENM_NOTIFICADOR_NO);
    var lDatosBasico = JSON.stringify(l_Datos_Basico);

    //var lDatosLicencia = JSON.stringify(l_Datos_Licencia);

    formData.append("o_Suceso", o_T_GENM_SUCESO_NO);
    formData.append("o_Aerodromo", o_T_GENM_DATOS_AERODROMO_NO);
    formData.append("o_Notificador", o_T_GENM_NOTIFICADOR_NO);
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
        url: '/NotificacionObligatoria/SaveNavNO',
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
                window.location = "/BandejaSucesoNO/IndexNav";

            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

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
    //$("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
    //$("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
    //$("#NRO_VUELO").val('');
    //$("#RUTA").val('');
    //$("#NRO_PASAJERO").val('');
}

function _GetInfoPersonal() {
    if (ValidaInfoPersonal()) {
        LimpiarPersonalAeronautico();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetPersonalLicencia",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data.dato);
                //$('#FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {
                    
                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                }
                else {
                    $("#ID_PERSONAL_AERONAUTICO").val(data.dato.ID_PERSONAL_AERONAUTICO);
                    $('#NOMBRES').val(data.dato.NOMBRES);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                    $('#NOMBRE_COMPLETO').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#ID_TIPO_LICENCIA").val(data.dato.o_Genm_Licencia.ID_TIPO_LICENCIA);
                    $("#ID_LICENCIA").val(data.dato.o_Genm_Licencia.ID_LICENCIA);
                    $("#DESC_TIPO_LICENCIA").val(data.dato.o_Genm_Licencia.DESC_TIPO_LICENCIA);
                    /*
                    if (!data.dato.FLAG_RESULT) {

                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                        $('#NOMBRE_COMPLETO').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $("#btnAddPersonal").toggleEnable();
                        $('#FLG_VENCIDO_TRIPULANTE').val('0');
                        $('#DESC_TIPO_LICENCIA').val(data.dato.o_Genm_Licencia.DESCRIPCION_ESPANOL);
                        errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                    }
                    else {
                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                        $('#NOMBRE_COMPLETO').val(data.dato.NOMBRES + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $('#FLG_VENCIDO_TRIPULANTE').val('1');
                        $('#DESC_TIPO_LICENCIA').val(data.dato.o_Genm_Licencia.DESCRIPCION_ESPANOL);
                        
                    }*/
                    $("#btnSearchPersonal").hide();
                    $("#btnRefreshPersonal").show();
                    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
                    $("#NRO_LICENCIA").toggleDisable();
                }


                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }
}

function LimpiarPersonalAeronautico() {
    $("#NOMBRES").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#DESC_TIPO_LICENCIA").val('');
    $("#NOMBRE_COMPLETO").val('');

    $("#FLG_RESULT").val('');
    $("#XFECHA_APTO_MEDICO").val('');
    $("#FLG_VENCIDO_TRIPULANTE").val('');

    $("#ID_PERSONAL_AERONAUTICO").val(0);
    $("#ID_TIPO_LICENCIA").val(0);
    $("#ID_LICENCIA").val(0);
}

function ValidaInfoPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar un tipo de licencia" }] })
    }
    if ($("#NRO_LICENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el número de licencia" }] })
    }    

    if (flg) {
        $("#divErrorDatosTripulante").hide();
    }
    else {
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddJS("divErrorDatosTripulante", "ulListaErrorDatosTripulante", objData)
    }

    return flg;
}

function validAerodromo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    
    if ($("#CODIGO_DEPENDENCIA").val() == "") {
        flg = false;
        $("#CODIGO_DEPENDENCIA").parents("span").addClass("valError");
        objData.push({ "CODIGO_DEPENDENCIA": [{ ErrorMessage: "Debe ingresar el codigo de dependencia" }] })
        $("#CODIGO_DEPENDENCIA").focus();
    }

    if (flg) {
        $("#divErrorDatosDependencia").hide();
    }
    else {
        $("#divErrorDatosDependencia").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosDependencia"></ul>');
        errorAddJS("divErrorDatosDependencia", "ulListaErrorDatosDependencia", objData)
    }

    return flg;
}

function validEvento() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#OBS_TITULO").val() == "") {
        flg = false;
        $("#OBS_TITULO").parents("span").addClass("valError");
        objData.push({ "OBS_TITULO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
        $("#OBS_TITULO").focus();
    }

    if (flg) {
        $("#divDatosEvento").hide();
    }
    else {
        $("#divDatosEvento").html('<strong>No se puede grabar</strong><ul id="ulListaDatosEvento"></ul>');
        errorAddJS("divDatosEvento", "ulListaDatosEvento", objData)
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
    if ($("#HORA_SUCESO").val() == "") {
        flg = false;
        $("#HORA_SUCESO").parents("span").addClass("valError");
        objData.push({ "HORA_SUCESO": [{ ErrorMessage: "Debe seleccionar la hora de suceso" }] })
        $("#HORA_SUCESO").focus();
    }
    if ($("#OBS_SUCESO").val() == "") {
        flg = false;
        $("#OBS_SUCESO").parents("span").addClass("valError");
        objData.push({ "OBS_SUCESO": [{ ErrorMessage: "Debe ingresar la observacion del suceso" }] })
        $("#OBS_SUCESO").focus();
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

function validBasico() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
    var flg_dato = $("#FLG_DATA_AIR_PILOT").val();

    if (flg_dato == 1) {        
        var count = $("#gridDatosBasico").data("kendoGrid").dataSource.view().length;
        if (count == 0) {
            flg = false;
        }
    }

    

    if (flg) {
        $("#divValidaBasico").hide();
    }
    else {
        errorAddMessage("divValidaBasico", "ulListaValidaasico", "Debe ingresar al menos un registro");
    }

    return flg;
}

function validArchivo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#NOMBRE_SUPERVISOR").val() == "") {
        flg = false;
        $("#NOMBRE_SUPERVISOR").parents("span").addClass("valError");
        objData.push({ "NOMBRE_SUPERVISOR": [{ ErrorMessage: "Debe ingresar al personal que notifica" }] })
        $("#NOMBRE_SUPERVISOR").focus();
    }

    var totalArchivo = document.getElementById("file_archivo").files.length;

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
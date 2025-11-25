$(document).ready(function () {

    var otro_titulo = $("#idOtroTitulo").val();

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    $('#datetimepickerHoraRegistro').clockpicker();

    $("#HOUR").autoNumeric('init', { vMin: 0, vMax: 24, aSep: '' });
    $("#MINUTES").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '', lZero: 'keep' });


    $("#VELOCIDAD").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#NIVEL_VUELO_ALTITUD").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $("#DIRECCION_AMB").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: ''});
    $("#VELOCIDAD_AMB").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#ALTITUD_AMB").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#VISIBILIDAD").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: '' });
    $("#TEMPERATURA").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });

    $("#btnRefreshMatricula").toggleDisable();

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
    /*
    $("#XID_PERSONA_JURIDICA").kendoComboBox({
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
    */
    /*
    $("#XID_GIRO").kendoComboBox({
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

                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/NotificacionObligatoria/ListaHabilitacion",
                        data: {
                            Id_PJ: $("#XID_PERSONA_JURIDICA").val(),
                            Id_Giro: $("#XID_GIRO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var l_Habilitacion = data.l_Habilitacion;

                                var lObjetoHabilitacion = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoComboBox");
                                multiselectHab.setDataSource(lObjetoHabilitacion);
                                multiselectHab.value([]);

                                lObjetoHabilitacion.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_Habilitacion, function (index, value) {
                                    var Objeto = {
                                        value: value.XHABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHabilitacion.push(Objeto);
                                });
                                var multiselect = $("#XID_HABILITACION").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoHabilitacion);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });
    */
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
            }
        }
    });

    $("#ID_TITULO_SUCESO_NO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",/*
        dataBound: function (e) {
            $("#DESC_TITULO").hide("slow");
            $("#DESC_TITULO").val('');

        },*/
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if (cmb.value() == otro_titulo) {
                    $("#DESC_TITULO").show("slow");
                    $("#DESC_TITULO").val('');
                    $("#DESC_TITULO").toggleEnable();
                } else {
                    $("#DESC_TITULO").show("slow");
                    $("#DESC_TITULO").val(cmb.text());                    
                    $("#DESC_TITULO").toggleDisable();
                }
                
            }
        }
    });

    $("#XID_TIPO_NUBE").kendoComboBox({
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

    $("#ID_TIPO_SERVICIO_SSP").kendoComboBox({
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

    $("#FLG_MATRICULA_DGAC").bootstrapToggle({
        on: 'SI',
        off: 'NO'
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
                        $("#divErrorAeronave").hide();
                        if (!data.valid2) {
                            $('#ID_AERONAVE_PA').val(0);
                            $('#XID_MODELO_PA').val('');
                            $('#DESC_MODELO').val('');
                            $('#NRO_SERIE').val('');
                            $("#DESC_MODELO").toggleEnable();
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
                            $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                            $('#DESC_MODELO').val(data.dato.XDESMODELO);
                            $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                            $("#DESC_MODELO").toggleDisable();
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

    //Datos del Notificador
    $("#FECHA_NOTIFICA").css("width", "100%").kendoDatePicker();

    $("#XTIPO_DOCU_NOTIFICADOR_NO").kendoComboBox({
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

            LimpiarRepresentante();
            $("#NUMERO_DNI_NOTIFICADOR_NO").val('');
            $("#btnAddRepresentante").toggleDisable();
        }
    });

    //buscar Notificador
    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $('#NUMERO_DNI_NOTIFICADOR_NO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    //Datos Aeronave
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
                                $("#btnAddMatricula").toggleEnable();
                            }

                            desbloqObject();

                        }
                    });
                }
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

    $("#btnAddMatricula").toggleDisable();

    $("#btnAddMatricula").click(function () {
        AddMatricula();
    });

    $("#btnRefreshMatricula").click(function () {
        LimpiarMatricula();
        $('#MATRICULA').val('');
        $("#DESC_MODELO").toggleEnable();
        $("#NRO_SERIE").toggleEnable();
        $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        $('#matTrue').hide();
        $('#matFalse').hide();
        $("#btnRefreshMatricula").toggleDisable();
        $("#MATRICULA").toggleEnable();
        $("#btnAddMatricula").toggleDisable();
    });

    //DATOS FASE Y NATURALEZA DE VUELO
    $("#XID_NATURALEZA_VUELO").kendoComboBox({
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

    //DATOS AMBIENTALES
    $("#XID_TIPO_PRECIPITACION").kendoComboBox({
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

    $("#XID_TIPO_INTENSIDAD").kendoComboBox({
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

    $("#XID_TIPO_HELADA").kendoComboBox({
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

    $("#XID_ESTADO_PISTA").kendoComboBox({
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

    $("#XID_TIPO_CATEGORIA").kendoComboBox({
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

    $("#XID_TIPO_VISIBILIDAD").kendoComboBox({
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

    $("#XID_TIPO_NIEBLA").kendoComboBox({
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

    $("#XID_TIPO_TURBULENCIA").kendoComboBox({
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


    //Guardar OPS
    $("#btnSaveNO").click(function () {

        if (validaDatosSuceso()) {
            if (validaDatosOtroSuceso()) {
                if (validaDatosObs()) {
                    if (validBasico()) {
                        if (validaArchivo()) {
                            saveGeneral();
                        }
                    }
                }
            }
                       
        }

    });

    $(".dropdown-menu li a").click(function () {
        $(this).parents(".dropdown").find('.btn').html($(this).text() + ' <span class="caret"></span>');

        var btnValue = $(this).attr("btn-value");
        var uniValue = $(this).attr("uni-value");

        $('#' + btnValue).attr("uni-value", uniValue);
    });


    $("#btnBack").bind("click", function () {
        url = "/BandejaSucesoNO/IndexOps";
        window.location = url;
    });

    $("#btnBackAdmin").bind("click", function () {
        url = "/BandejaSucesoNO/Index";
        window.location = url;
    });

    $("#btnBackDSA").bind("click", function () {
        url = "/BandejaSucesoNO/IndexLiderOps";
        window.location = url;
    });

    var maxLength = 4000;
    $("#OBS_SUCESO").keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });
    
    $('#MINUTES').blur(function () {
        if ($('#MINUTES').val().length > 0) {
            var numCeros = '00'; // pon el nº de ceros que necesites
            var valor = $('#MINUTES').val();
            var valor2 = numCeros.substring(0, numCeros.length - valor.length) + valor;
            $('#MINUTES').val(valor2);  //obj.value = valor;   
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
                    ID_AERODROMO_ORIGEN: { type: "string" },
                    ID_AERODROMO_DESTINO: { type: "string" },
                    DESC_AERODROMO_ORIGEN: { type: "string" },
                    DESC_AERODROMO_DESTINO: { type: "string" },
                    RUMBO: { type: "string" },
                    VELOCIDAD: { type: "string" },
                    NIVEL_VUELO_ALTITUD: { type: "string" },
                    IAS: { type: "string" },
                    FLG_EDTOPS: { type: "boolean" },
                    FIR: { type: "string" },
                    XID_FASE_VUELO: { type: "string" },
                    DESC_FASE_VUELO: { type: "string" },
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
                width: 140
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "MODELO",
                width: 130
            }, {
                field: "XID_FASE_VUELO",
                title: "XID_FASE_VUELO",
                hidden: true
            }, {
                field: "DESC_FASE_VUELO",
                title: "FASE VUELO",
                width: 170
            }, {
                field: "ID_AERODROMO_ORIGEN",
                title: "ID_AERODROMO_ORIGEN",
                hidden: true
            }, {
                field: "ID_AERODROMO_DESTINO",
                title: "ID_AERODROMO_DESTINO",
                hidden: true
            }, {
                field: "DESC_AERODROMO_ORIGEN",
                title: "ORIGEN",
                flex: 1
            }, {
                field: "DESC_AERODROMO_DESTINO",
                title: "DESTINO",
                flex: 1
            }, {
                field: "RUMBO",
                title: "RUMBO",
                flex: 1,
                hidden: true
            }, {
                field: "VELOCIDAD",
                title: "VELOCIDAD",
                flex: 1,
                hidden: true
            }, {
                field: "NIVEL_VUELO_ALTITUD",
                title: "NIVEL VUELO/ALTITUD",
                flex: 1,
                hidden: true
            }, {
                field: "IAS",
                title: "IAS",
                flex: 1,
                hidden: true
            }, {
                field: "FLG_EDTOPS",
                title: "EDTOPS",
                template: "# if (FLG_EDTOPS == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150,
                hidden: true
            }, {
                field: "FIR",
                title: "FIR",
                flex: 1,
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
                bootbox.alert("La matricula ya esta agregada");
                flg = false;
                return false;
            }
        })
        console.log($('#FLG_EDTOPS').val());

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
                            ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
                            ID_AERODROMO_DESTINO: $("#ID_AERODROMO_DESTINO").val(),
                            DESC_AERODROMO_ORIGEN: $.trim($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").text()),
                            DESC_AERODROMO_DESTINO: $.trim($("#ID_AERODROMO_DESTINO").data("kendoComboBox").text()),
                            RUMBO: $("#RUMBO").val(),
                            VELOCIDAD: $("#VELOCIDAD").val(),
                            NIVEL_VUELO_ALTITUD: $("#NIVEL_VUELO_ALTITUD").val(),
                            IAS: $("#IAS").val(),
                            FLG_EDTOPS: $('#FLG_EDTOPS').is(':checked') == true ? true : false,
                            FIR: $("#FIR").val(),
                            XID_FASE_VUELO: $("#XID_FASE_VUELO").val(),
                            DESC_FASE_VUELO: $.trim($("#XID_FASE_VUELO").data("kendoComboBox").text()),
                            FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false
                        });
            LimpiarMatricula();
            $('#MATRICULA').val('');
            $("#DESC_MODELO").toggleEnable();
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

    var flg_matricula = $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false;

    if ($("#MATRIUCLA").val() == "") {
        flg = false;
        objData.push({ "MATRIUCLA": [{ ErrorMessage: "Debe ingresar una matricula" }] })
    }

    if ($("#DESC_MODELO").val() == "") {
        flg = false;
        objData.push({ "DESC_MODELO": [{ ErrorMessage: "Debe ingresar el tipo de aeronave" }] })
    }

    if ($("#NRO_SERIE").val() == "") {
        flg = false;
        objData.push({ "NRO_SERIE": [{ ErrorMessage: "Debe ingresar el numero de serie" }] })
    }

    if ($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_ORIGEN": [{ ErrorMessage: "Debe seleccionar un origen" }] })
    }

    if ($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_DESTINO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_DESTINO": [{ ErrorMessage: "Debe seleccionar un destino" }] })
    }

    if ($("#XID_FASE_VUELO").data("kendoComboBox").value() == null || $("#XID_FASE_VUELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FASE_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FASE_VUELO": [{ ErrorMessage: "Debe seleccionar una fase de vuelo" }] })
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
    $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
    $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
    $("#DESC_AERODROMO_ORIGEN").val('');
    $("#DESC_AERODROMO_DESTINO").val('');
    $("#RUMBO").val('');
    $("#VELOCIDAD").val('0.00');
    $("#NIVEL_VUELO_ALTITUD").val('0');
    $("#IAS").val('');
    $("#FIR").val('');
    $("#XID_FASE_VUELO").data("kendoComboBox").value('');
    $("#DESC_FASE_VUELO").val('');

}



function saveGeneral() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_SUCESO_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO").val(),
        RAZON_SOCIAL: $("#divRazonSocial p").html(),
        XID_HABILITACION: $("#XID_HABILITACION").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HOUR").val() + ':' + $("#MINUTES").val(),
        ID_AERODROMO: $("#ID_AERODROMO").val(),
        LOCALIZACION_POSICION: $("#LOCALIZACION_POSICION").val(),
        NUMERO_VUELO: $("#NUMERO_VUELO").val(),
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        XID_NATURALEZA_VUELO: $("#XID_NATURALEZA_VUELO").val(),
        XID_FASE_VUELO: $("#XID_FASE_VUELO").val(),
        ID_TIPO_SERVICIO_SSP: $("#ID_TIPO_SERVICIO_SSP").val(),
        DESC_TITULO: $("#DESC_TITULO").val()
    }
    console.log(T_GENM_SUCESO_NO);

    //Datos Ambientales
    var T_GENM_DATOS_AMBIENTALES_NO = {
        XID_DATOS_AMBIENTALES_NO: $("#XID_DATOS_AMBIENTALES_NO").val(),
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        DIRECCION_AMB: $("#DIRECCION_AMB").val(),
        VELOCIDAD_AMB: $("#VELOCIDAD_AMB").val(),
        XID_TIPO_NUBE: $("#XID_TIPO_NUBE").val(),
        ALTITUD_AMB: $("#ALTITUD_AMB").val(),
        UN_OCTAVO_AMB: $("#UN_OCTAVO_AMB").val(),
        XID_TIPO_PRECIPITACION: $("#XID_TIPO_PRECIPITACION").val(),
        XID_TIPO_INTENSIDAD: $("#XID_TIPO_INTENSIDAD").val(),
        XID_ESTADO_PISTA: $("#XID_ESTADO_PISTA").val(),
        XID_TIPO_CATEGORIA: $("#XID_TIPO_CATEGORIA").val(),
        VISIBILIDAD: $("#VISIBILIDAD").val(),
        XID_TIPO_VISIBILIDAD: $("#XID_TIPO_VISIBILIDAD").val(),
        XID_TIPO_NIEBLA: $("#XID_TIPO_NIEBLA").val(),
        XID_TIPO_HELADA: $("#XID_TIPO_HELADA").val(),
        XID_TIPO_TURBULENCIA: $("#XID_TIPO_TURBULENCIA").val(),
        TEMPERATURA: $("#TEMPERATURA").val()
    }
    console.log(T_GENM_DATOS_AMBIENTALES_NO);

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
                XID_MODELO_PA: item.XID_MODELO_PA,
                DESC_MODELO: item.DESC_MODELO,
                NRO_SERIE: item.NRO_SERIE,
                ID_AERODROMO_ORIGEN: item.ID_AERODROMO_ORIGEN,
                ID_AERODROMO_DESTINO: item.ID_AERODROMO_DESTINO,
                DESC_AERODROMO_ORIGEN: item.DESC_AERODROMO_ORIGEN,
                DESC_AERODROMO_DESTINO: item.DESC_AERODROMO_DESTINO,
                RUMBO: item.RUMBO,
                VELOCIDAD: item.VELOCIDAD,
                NIVEL_VUELO_ALTITUD: item.NIVEL_VUELO_ALTITUD,
                IAS: item.IAS,
                FLG_EDTOPS: item.FLG_EDTOPS,
                FIR: item.FIR,
                XID_FASE_VUELO: item.XID_FASE_VUELO
            }
            l_Datos_Basico.push(objDatosBasico);
        });
    }
    console.log(l_Datos_Basico);
    
    var o_T_GENM_SUCESO_NO = JSON.stringify(T_GENM_SUCESO_NO);
    var o_T_GENM_DATOS_AMBIENTALES_NO = JSON.stringify(T_GENM_DATOS_AMBIENTALES_NO);
    var lDatosBasico = JSON.stringify(l_Datos_Basico);

    formData.append("o_Suceso", o_T_GENM_SUCESO_NO);
    formData.append("o_Ambiental", o_T_GENM_DATOS_AMBIENTALES_NO);
    formData.append("l_Basico", lDatosBasico);

    var totalArchivo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/NotificacionObligatoria/SaveOpsNO',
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

                window.location = "/BandejaSucesoNO/IndexOps";
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        
    });

}


function validaDatosSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == null || $("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TITULO_SUCESO_NO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TITULO_SUCESO_NO": [{ ErrorMessage: "Debe seleccionar el titulo del suceso" }] })
        $("#ID_TITULO_SUCESO_NO").data("kendoComboBox").focus();
    }

    if ($("#XID_HABILITACION").data("kendoComboBox").value() == null || $("#XID_HABILITACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_HABILITACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_HABILITACION": [{ ErrorMessage: "Debe seleccionar la rap" }] })
        $("#XID_HABILITACION").data("kendoComboBox").focus();
    }

    if ($("#ID_TIPO_SERVICIO_SSP").data("kendoComboBox").value() == null || $("#ID_TIPO_SERVICIO_SSP").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_SERVICIO_SSP_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_SERVICIO_SSP": [{ ErrorMessage: "Debe seleccionar el tipo de servicio" }] })
        $("#ID_TIPO_SERVICIO_SSP").data("kendoComboBox").focus();
    }

    if ($("#FECHA_SUCESO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_SUCESO").parents("span").addClass("valError");
        objData.push({ "FECHA_SUCESO": [{ ErrorMessage: "Debe ingresar una fecha de suceso valida" }] })
        $("#FECHA_SUCESO").focus();
    }

    if ($("#HOUR").val() == null || $("#HOUR").val() == "") {
        flg = false;
        $("#HOUR").parents("span").addClass("valError");
        objData.push({ "HOUR": [{ ErrorMessage: "Debe ingresar la hora de suceso" }] })
        $("#HOUR").focus();
    }

    if ($("#MINUTES").val() == null || $("#MINUTES").val() == "") {
        flg = false;
        $("#MINUTES").parents("span").addClass("valError");
        objData.push({ "MINUTES": [{ ErrorMessage: "Debe ingresar los minutos de la hora de suceso" }] })
        $("#MINUTES").focus();
    }

    if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el lugar" }] })
        $("#ID_AERODROMO").data("kendoComboBox").focus();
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

function validaDatosOtroSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];

    var otro_titulo = $("#idOtroTitulo").val();

    var flg = true;

    if ($("#ID_TITULO_SUCESO_NO").data("kendoComboBox").value() == otro_titulo) {

        if ($("#DESC_TITULO").val() == null || $("#DESC_TITULO").val() == "") {
            flg = false;
            $("#DESC_TITULO").parents("span").addClass("valError");
            objData.push({ "DESC_TITULO": [{ ErrorMessage: "Debe ingresar una descripción" }] })
            $("#DESC_TITULO").focus();
        }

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


function validaDatosObs() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
      
    if ($("#OBS_SUCESO").val() == null || $("#OBS_SUCESO").val() == "") {
        flg = false;
        $("#OBS_SUCESO").parents("span").addClass("valError");
        objData.push({ "OBS_SUCESO": [{ ErrorMessage: "Debe ingresar una observación" }] })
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

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/NotificacionObligatoria/DownloadArchivo?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function validBasico() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var count = $("#gridDatosBasico").data("kendoGrid").dataSource.view().length;
    if (count == 0) {
        flg = false;
    }

    if (flg) {
        $("#divErrorAeronave").hide();
    }
    else {
        $("#MATRICULA").focus();
        errorAddMessage("divErrorAeronave", "ulListaErrorAeronave", "Debe ingresar al menos una matrícula");
    }

    return flg;
}


function validaArchivo() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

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
};

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 200000);
$(document).ready(function () {

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;
    var dia = fecha.getDate();

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });
    $('#datetimepickerHoraRegistro').clockpicker();
    //$("#btnRefreshMatricula").toggleDisable();

    $('[data-tool="tooltip"]').tooltip();

    $("#HOUR").autoNumeric('init', { vMin: 0, vMax: 24, aSep: '' });
    $("#MINUTES").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '', lZero: 'keep' });

    $("#VELOCIDAD_AMB").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#ALTITUD_AMB").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#NIVEL_VUELO_ALTITUD").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#NRO_PASAJERO").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: '' });
    $("#DIRECCION_AMB").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: '' });
    $("#TEMPERATURA").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    $("#VISIBILIDAD").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: '' });
    $("#NRO_TRIPULANTE").autoNumeric('init', { vMin: 0, vMax: 999999999999999999999999999, aSep: '' });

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

    $("#FLG_DETERMINADO").bootstrapToggle({
        on: 'OACI',
        off: 'NO DETERMINADO'
    });

    $('#FLG_DETERMINADO').change(function () {
        var chk = $(this).prop('checked');
        //$("#divErrorMatricula").hide();
        if (chk) {
            $("#divAerodromos").show();
            $("#ID_AERODROMO").data("kendoComboBox").value('');
        }
        else {
            $("#divAerodromos").hide();
        }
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

    

    $("#FLG_MATRICULA_DGAC").bootstrapToggle({
        on: 'SI',
        off: 'NO'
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

                        if (!data.valid2) {
                            $('#ID_AERONAVE_PA').val(0);
                            $('#XID_MODELO_PA').val('');
                            $('#DESC_MODELO').val('');
                            $('#NRO_SERIE').val('');
                            $('#DESC_EMPRESA').val('');
                            $('#XID_FABRICANTE_PA').val('');
                            $('#DESC_FABRICANTE').val('');
                            $("#DESC_MODELO").toggleEnable();
                            $("#DESC_FABRICANTE").toggleEnable();
                            $("#NRO_SERIE").toggleEnable();
                            $('#FLG_MATRICULA_DGAC').bootstrapToggle('off');
                            $('#matTrue').hide();
                            $('#matFalse').show();
                            $("#btnRefreshMatricula").toggleEnable();
                            $("#MATRICULA").toggleDisable();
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
                            $("#DESC_FABRICANTE").toggleDisable();
                            $("#NRO_SERIE").toggleDisable();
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

    $("#btnRefreshMatricula").click(function () {
        LimpiarMatricula();

        $('#MATRICULA').val('');
        $("#NRO_SERIE").toggleDisable();
        $("#DESC_FABRICANTE").toggleDisable();
        $("#DESC_MODELO").toggleDisable();
        $('#FLG_MATRICULA_DGAC').bootstrapToggle('on');
        $('#matTrue').hide();
        $('#matFalse').hide();
        $("#btnRefreshMatricula").toggleDisable();
        $("#MATRICULA").toggleEnable();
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

    $("#XID_ESPECIE_AVE").kendoComboBox({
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

    $("#XID_TAMANO_AVE").kendoComboBox({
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


    
    
    var ddl = $("#XID_ESPECIE_AVE").kendoComboBox({
        filter: "contains", change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    }).data("kendoComboBox");
    
    $('body').kendoTooltip({
        filter: 'ul#XID_ESPECIE_AVE_listbox.k-list li.k-item',
        position: 'right',
        content: function (e) {
            var item = ddl.dataItem($(e.target));
            var array = item.value.split('^');
            
            var result = array[1];
            return result;
        }
    });
    

    $("#XID_AVE_OBSERVADA").kendoComboBox({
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

    $("#XID_AVE_GOLPEADA").kendoComboBox({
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

    $("#XID_PARTE_AERONAVE").kendoComboBox({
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
    $("#btnSaveIBIS").click(function () {
        
        if (validaDatosSuceso()) {
            if (validaDatosObs()) {
                if (validaDatosAves()) {
                    //if (validaDatosAfecta()) {
                        if (validaDatosBasico()) {
                            if (validaDatosImpacto()) {
                                if (validaDatosNaturaleza()) {
                                    if (validaDatosAmbiental()) {
                                        if (validaArchivo()) {
                                            saveGeneral();
                                        }
                                    }                        
                                }                                     
                            }                          
                       }                                                
                    //}              
                }                
            }           
        }

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaSucesoNO/IndexIbis";
        window.location = url;
    });

    $("#btnBackAdmin").bind("click", function () {
        url = "/BandejaSucesoNO/Index";
        window.location = url;
    });

    $("#btnBackDSA").bind("click", function () {
        url = "/BandejaSucesoNO/IndexLiderIbis";
        window.location = url;
    });

    var maxLength = 4000;
    $("#OBS_SUCESO").keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObSuceso').text(length + ' caracteres restantes');
    });

    var maxLengthx = 4000;
    $("#OBS_ADICIONAL").keyup(function () {
        var length = $(this).val().length;
        var length = maxLengthx - length;
        $('#charsObsAdicional').text(length + ' caracteres restantes');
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

function validaDatosSuceso() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    
    var flg_aerodromo = $('#FLG_DETERMINADO').is(':checked') == true ? true : false;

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

    if (flg_aerodromo) {
        if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el aeródromo" }] })
            $("#ID_AERODROMO").data("kendoComboBox").focus();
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

function validaDatosAves() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
        
    if ($("#XID_ESPECIE_AVE").data("kendoComboBox").value() == null || $("#XID_ESPECIE_AVE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ESPECIE_AVE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TAMANO_AVE": [{ ErrorMessage: "Debe seleccionar el campo nombre común o características" }] })
        $("#XID_ESPECIE_AVE").data("kendoComboBox").focus();
    }
    if ($("#XID_TAMANO_AVE").data("kendoComboBox").value() == null || $("#XID_TAMANO_AVE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TAMANO_AVE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TAMANO_AVE": [{ ErrorMessage: "Debe seleccionar el campo tamaño" }] })
        $("#XID_TAMANO_AVE").data("kendoComboBox").focus();
    }
    if ($("#XID_AVE_OBSERVADA").data("kendoComboBox").value() == null || $("#XID_AVE_OBSERVADA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AVE_OBSERVADA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AVE_OBSERVADA": [{ ErrorMessage: "Debe seleccionar el campo observadas" }] })
        $("#XID_AVE_OBSERVADA").data("kendoComboBox").focus();
    }
    if ($("#XID_AVE_GOLPEADA").data("kendoComboBox").value() == null || $("#XID_AVE_GOLPEADA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AVE_GOLPEADA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AVE_GOLPEADA": [{ ErrorMessage: "Debe seleccionar el campo golpeadas" }] })
        $("#XID_AVE_GOLPEADA").data("kendoComboBox").focus();
    }

    if (flg) {
        $("#divErrorDatosAve").hide();
    }
    else {
        $("#divErrorDatosAve").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAve"></ul>');
        errorAddJS("divErrorDatosAve", "ulListaErrorDatosAve", objData)
    }

    return flg;
}

function validaDatosAfecta() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    /*
    if ($("#XID_PARTE_AERONAVE").data("kendoComboBox").value() == null || $("#XID_PARTE_AERONAVE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PARTE_AERONAVE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PARTE_AERONAVE": [{ ErrorMessage: "Debe seleccionar el campo tamaño" }] })
        $("#XID_PARTE_AERONAVE").data("kendoComboBox").focus();
    }*/

    //Parte Aeronave
    var flgOtraParte = false;
    var listParte = [];
    $('input[name*="chkParteAeronave"]').each(function () {
        if ($(this).is(':checked')) {
            var array = $(this).val().split('|');
            listParte.push(array[1]);
            if (array[1] == 99999) {
                flgOtraParte = true;
            }
        }
    });
    console.log(listParte);

    if (listParte.length == 0) {
        flg = false;
        objData.push({ "chkParteAeronave": [{ ErrorMessage: "Debe seleccionar las partes de la aeronave" }] });
    } else {
        if (flgOtraParte) {
            if ($("#DESC_OTRA_PARTE").val() == null || $("#DESC_OTRA_PARTE").val() == "") {
                flg = false;
                $("#DESC_OTRA_PARTE").parents("span").addClass("valError");
                objData.push({ "DESC_OTRA_PARTE": [{ ErrorMessage: "Debe ingresar una descripción" }] })
                $("#DESC_OTRA_PARTE").focus();
            }
        }
    }

    //Consecuencia
    var flgOtro = false;
    var listTipo = [];
    $('input[name*="chkConsecuencia"]').each(function () {
        if ($(this).is(':checked')) {
            var array = $(this).val().split('|');
            listTipo.push(array[1]);
            if (array[1] == 99999) {
                flgOtro = true;
            }
        }
    });
    console.log(listTipo);

    if (listTipo.length == 0) {
        flg = false;
        objData.push({ "chkConsecuencia": [{ ErrorMessage: "Debe seleccionar las consecuencias para el vuelo" }] });
    } else {
        if (flgOtro) {
            if ($("#DESC_OTRO").val() == null || $("#DESC_OTRO").val() == "") {
                flg = false;
                $("#DESC_OTRO").parents("span").addClass("valError");
                objData.push({ "DESC_OTRO": [{ ErrorMessage: "Debe ingresar una descripción" }] })
                $("#DESC_OTRO").focus();
            }
        }
    }
    


    if (flg) {
        $("#divErrorDatosAfecta").hide();
    }
    else {
        $("#divErrorDatosAfecta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAfecta"></ul>');
        errorAddJS("divErrorDatosAfecta", "ulListaErrorDatosAfecta", objData)
    }

    return flg;
}

function validaDatosBasico() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#MATRICULA").val() == null || $("#MATRICULA").val() == "") {
        flg = false;
        $("#MATRICULA").parents("span").addClass("valError");
        objData.push({ "MATRICULA": [{ ErrorMessage: "Debe ingresar la matrícula" }] })
        $("#MATRICULA").focus();
    }/*
    if ($("#DESC_FABRICANTE").val() == null || $("#DESC_FABRICANTE").val() == "") {
        flg = false;
        $("#DESC_FABRICANTE").parents("span").addClass("valError");
        objData.push({ "DESC_FABRICANTE": [{ ErrorMessage: "Debe ingresar el fabricante" }] })
        $("#DESC_FABRICANTE").focus();
    }
    if ($("#DESC_MODELO").val() == null || $("#DESC_MODELO").val() == "") {
        flg = false;
        $("#DESC_MODELO").parents("span").addClass("valError");
        objData.push({ "DESC_MODELO": [{ ErrorMessage: "Debe ingresar el tipo aeronave" }] })
        $("#DESC_MODELO").focus();
    }
    if ($("#NRO_SERIE").val() == null || $("#NRO_SERIE").val() == "") {
        flg = false;
        $("#NRO_SERIE").parents("span").addClass("valError");
        objData.push({ "NRO_SERIE": [{ ErrorMessage: "Debe ingresar la serie" }] })
        $("#NRO_SERIE").focus();
    }*/
    if ($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_DESTINO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_DESTINO": [{ ErrorMessage: "Debe ingresar el aeródromo de arribo o llegada" }] })
        $("#ID_AERODROMO_DESTINO").data("kendoComboBox").focus();
    }
    /*
    if ($("#o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE").val() == null || $("#o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE").val() == "") {
        flg = false;
        $("#o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE").parents("span").addClass("valError");
        objData.push({ "o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE": [{ ErrorMessage: "Debe ingresar la serie del motor" }] })
        $("#o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE").focus();
    }
    if ($("#o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT").val() == null || $("#o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT").val() == "") {
        flg = false;
        $("#o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT").parents("span").addClass("valError");
        objData.push({ "o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT": [{ ErrorMessage: "Debe ingresar la marca del motor" }] })
        $("#o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT").focus();
    }
    if ($("#o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT").val() == null || $("#o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT").val() == "") {
        flg = false;
        $("#o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT").parents("span").addClass("valError");
        objData.push({ "o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT": [{ ErrorMessage: "Debe ingresar el modelo del motor" }] })
        $("#o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT").focus();
    }*/

    if (flg) {
        $("#divErrorAeronave").hide();
    }
    else {
        $("#divErrorAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAeronave"></ul>');
        errorAddJS("divErrorAeronave", "ulListaErrorAeronave", objData)
    }

    return flg;
}

function validaDatosImpacto() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#XID_FASE_VUELO").data("kendoComboBox").value() == null || $("#XID_FASE_VUELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FASE_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FASE_VUELO": [{ ErrorMessage: "Debe seleccionar el campo fase de vuelo" }] })
        $("#XID_FASE_VUELO").data("kendoComboBox").focus();
    }
    /*if ($("#NIVEL_VUELO_ALTITUD").val() == null || $("#NIVEL_VUELO_ALTITUD").val() == "") {
        flg = false;
        $("#NIVEL_VUELO_ALTITUD").parents("span").addClass("valError");
        objData.push({ "NIVEL_VUELO_ALTITUD": [{ ErrorMessage: "Debe ingresar la altura AGL" }] })
        $("#NIVEL_VUELO_ALTITUD").focus();
    }
    if ($("#PISTA_UTILIZADA").val() == null || $("#PISTA_UTILIZADA").val() == "") {
        flg = false;
        $("#PISTA_UTILIZADA").parents("span").addClass("valError");
        objData.push({ "PISTA_UTILIZADA": [{ ErrorMessage: "Debe ingresar la pista utilizada" }] })
        $("#PISTA_UTILIZADA").focus();
    }
    if ($("#RUMBO").val() == null || $("#RUMBO").val() == "") {
        flg = false;
        $("#RUMBO").parents("span").addClass("valError");
        objData.push({ "RUMBO": [{ ErrorMessage: "Debe ingresar el rumbo" }] })
        $("#RUMBO").focus();
    }
    if ($("#IAS").val() == null || $("#IAS").val() == "") {
        flg = false;
        $("#IAS").parents("span").addClass("valError");
        objData.push({ "IAS": [{ ErrorMessage: "Debe ingresar la velocidad indicada" }] })
        $("#IAS").focus();
    }*/
    
    if (flg) {
        $("#divErrorDatosImpacto").hide();
    }
    else {
        $("#divErrorDatosImpacto").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosImpacto"></ul>');
        errorAddJS("divErrorDatosImpacto", "ulListaErrorDatosImpacto", objData)
    }

    return flg;
}


function validaDatosNaturaleza() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#XID_NATURALEZA_VUELO").data("kendoComboBox").value() == null || $("#XID_NATURALEZA_VUELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_NATURALEZA_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FASE_VUELO": [{ ErrorMessage: "Debe ingresar el campo naturaleza vuelo" }] })
        $("#XID_NATURALEZA_VUELO").data("kendoComboBox").focus();
    }
    

    if (flg) {
        $("#divErrorDatosNaturaleza").hide();
    }
    else {
        $("#divErrorDatosNaturaleza").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosNaturaleza"></ul>');
        errorAddJS("divErrorDatosNaturaleza", "ulListaErrorDatosNaturaleza", objData)
    }

    return flg;
}

function validaDatosAmbiental() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    
    /*if ($("#DIRECCION_AMB").val() == null || $("#DIRECCION_AMB").val() == "") {
        flg = false;
        $("#DIRECCION_AMB").parents("span").addClass("valError");
        objData.push({ "DIRECCION_AMB": [{ ErrorMessage: "Debe ingresar la dirección del viento" }] })
        $("#DIRECCION_AMB").focus();
    }
    if ($("#VELOCIDAD_AMB").val() == null || $("#VELOCIDAD_AMB").val() == "") {
        flg = false;
        $("#VELOCIDAD_AMB").parents("span").addClass("valError");
        objData.push({ "VELOCIDAD_AMB": [{ ErrorMessage: "Debe ingresar la velocidad del viento" }] })
        $("#VELOCIDAD_AMB").focus();
    }*/
    if ($("#XID_TIPO_NUBE").data("kendoComboBox").value() == null || $("#XID_TIPO_NUBE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_NUBE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_NUBE": [{ ErrorMessage: "Debe seleccionar el campo tipo nubosidad" }] })
        $("#XID_TIPO_NUBE").data("kendoComboBox").focus();
    }/*
    if ($("#ALTITUD_AMB").val() == null || $("#ALTITUD_AMB").val() == "") {
        flg = false;
        $("#ALTITUD_AMB").parents("span").addClass("valError");
        objData.push({ "ALTITUD_AMB": [{ ErrorMessage: "Debe ingresar la altitud de la nube" }] })
        $("#ALTITUD_AMB").focus();
    }*/
    if ($("#XID_TIPO_PRECIPITACION").data("kendoComboBox").value() == null || $("#XID_TIPO_PRECIPITACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_PRECIPITACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_PRECIPITACION": [{ ErrorMessage: "Debe seleccionar el campo tipo de precipitación" }] })
        $("#XID_TIPO_PRECIPITACION").data("kendoComboBox").focus();
    }
    if ($("#XID_TIPO_INTENSIDAD").data("kendoComboBox").value() == null || $("#XID_TIPO_INTENSIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_INTENSIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_INTENSIDAD": [{ ErrorMessage: "Debe seleccionar el campo tipo de intensidad" }] })
        $("#XID_TIPO_INTENSIDAD").data("kendoComboBox").focus();
    }
    if ($("#XID_TIPO_CATEGORIA").data("kendoComboBox").value() == null || $("#XID_TIPO_CATEGORIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_CATEGORIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_CATEGORIA": [{ ErrorMessage: "Debe seleccionar el campo tipo de categoría" }] })
        $("#XID_TIPO_CATEGORIA").data("kendoComboBox").focus();
    }
    /*if ($("#VISIBILIDAD").val() == null || $("#VISIBILIDAD").val() == "") {
        flg = false;
        $("#VISIBILIDAD").parents("span").addClass("valError");
        objData.push({ "VISIBILIDAD": [{ ErrorMessage: "Debe ingresar la visibilidad" }] })
        $("#VISIBILIDAD").focus();
    }
    if ($("#XID_TIPO_VISIBILIDAD").data("kendoComboBox").value() == null || $("#XID_TIPO_VISIBILIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_VISIBILIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_VISIBILIDAD": [{ ErrorMessage: "Debe seleccionar la condición de visibilidad" }] })
        $("#XID_TIPO_VISIBILIDAD").data("kendoComboBox").focus();
    }
    if ($("#XID_TIPO_NIEBLA").data("kendoComboBox").value() == null || $("#XID_TIPO_NIEBLA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_NIEBLA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_NIEBLA": [{ ErrorMessage: "Debe seleccionar la niebla" }] })
        $("#XID_TIPO_NIEBLA").data("kendoComboBox").focus();
    }
    if ($("#XID_TIPO_TURBULENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_TURBULENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_TURBULENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_TURBULENCIA": [{ ErrorMessage: "Debe seleccionar la turbulencia" }] })
        $("#XID_TIPO_TURBULENCIA").data("kendoComboBox").focus();
    }
    if ($("#TEMPERATURA").val() == null || $("#TEMPERATURA").val() == "") {
        flg = false;
        $("#TEMPERATURA").parents("span").addClass("valError");
        objData.push({ "TEMPERATURA": [{ ErrorMessage: "Debe ingresar la temperatura exterior" }] })
        $("#TEMPERATURA").focus();
    }*/

    if (flg) {
        $("#divErrorDatosAmbiental").hide();
    }
    else {
        $("#divErrorDatosAmbiental").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosAmbiental"></ul>');
        errorAddJS("divErrorDatosAmbiental", "ulListaErrorDatosAmbiental", objData)
    }

    return flg;
}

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
                    FIR: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridDatosBasico").kendoGrid({

        dataSource: dataSource,
        selectable: true,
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
                title: "MATRICULA",
                flex: 1
            }, {
                field: "NRO_SERIE",
                title: "NRO_SERIE",
                flex: 1
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "MODELO",
                flex: 1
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
                flex: 1
            }, {
                field: "VELOCIDAD",
                title: "VELOCIDAD",
                flex: 1
            }, {
                field: "NIVEL_VUELO_ALTITUD",
                title: "NIVEL VUELO/ALTITUD",
                flex: 1
            }, {
                field: "IAS",
                title: "IAS",
                flex: 1
            }, {
                field: "FLG_EDTOPS",
                title: "EDTOPS",
                template: "# if (FLG_EDTOPS == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }, {
                field: "FIR",
                title: "FIR",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarMatricula' data-toggle='tooltip' data-placement='bottom' title='Eliminar Matricula'><span class='glyphicon glyphicon-trash'></span></a> " +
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
            if ($.trim(item.MATRICULA) == $.trim($("#MATRICULA").val())) {
                bootbox.alert("La matricula ya esta agregada");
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
                            MATRICULA: $("#MATRICULA").val(),
                            XID_MODELO_PA: $("#XID_MODELO_PA").val(),
                            DESC_MODELO: $("#DESC_MODELO").val(),
                            NRO_SERIE: $("#NRO_SERIE").val(),
                            ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
                            ID_AERODROMO_DESTINO: $("#ID_AERODROMO_DESTINO").val(),
                            DESC_AERODROMO_ORIGEN: $("#DESC_AERODROMO_ORIGEN").val(),
                            DESC_AERODROMO_DESTINO: $("#DESC_AERODROMO_DESTINO").val(),
                            RUMBO: $("#RUMBO").val(),
                            VELOCIDAD: $("#VELOCIDAD").val(),
                            NIVEL_VUELO_ALTITUD: $("#NIVEL_VUELO_ALTITUD").val(),
                            IAS: $("#IAS").val(),
                            FLG_EDTOPS: $("#FLG_EDTOPS").val(),
                            FIR: $("#FIR").val()
                        });
            LimpiarMatricula();
            $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
        }
    }
}

function ValidaMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar una matricula" }] })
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

    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;

}

function LimpiarMatricula() {

    //$("#XID_DATOS_BASICO_NO").val('');
    $("#ID_AERONAVE_PA").val('');
    $("#XID_MODELO_PA").val('');
    $("#DESC_MODELO").val('');
    $("#NRO_SERIE").val('');
    $("#XID_FABRICANTE_PA").val('');
    $("#DESC_FABRICANTE").val('');
}

function saveGeneral() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_SUCESO_NO = {
        XID_SUCESO_NO: $("#XID_SUCESO_NO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        RAZON_SOCIAL: $("#divRazonSocial p").html(),        
        XID_HABILITACION: $("#XID_HABILITACION").val(),
        FECHA_SUCESO: $("#FECHA_SUCESO").data("kendoDatePicker").value(),
        HORA_SUCESO: $("#HOUR").val() + ':' + $("#MINUTES").val(),
        ID_AERODROMO: $('#FLG_DETERMINADO').is(':checked') == true ? $("#ID_AERODROMO").val() : 0,
        OBS_SUCESO: $("#OBS_SUCESO").val(),
        XID_NATURALEZA_VUELO: $("#XID_NATURALEZA_VUELO").val(),
        FLG_DETERMINADO: $('#FLG_DETERMINADO').is(':checked') == true ? true : false,
        OBS_ADICIONAL: $("#OBS_ADICIONAL").val()
    }
    console.log(T_GENM_SUCESO_NO);
    
    //Datos Aves
    var T_GENM_DATOS_AVES_NO = {
        XID_DATOS_AVES_NO: $("#XID_DATOS_AVES_NO").val(),
        DESCRIPCION_AVE: $("#DESCRIPCION_AVE").val(),
        XID_TAMANO_AVE: $("#XID_TAMANO_AVE").val(),
        XID_AVE_OBSERVADA: $("#XID_AVE_OBSERVADA").val(),
        XID_AVE_GOLPEADA: $("#XID_AVE_GOLPEADA").val(),
        XID_ESPECIE_AVE: $("#XID_ESPECIE_AVE").val().split('^')[0]
    }
    console.log(T_GENM_DATOS_AVES_NO);

    //Datos Afectacion
    var T_GENM_AFECTACION = {
        XID_AFECTACION: $("#XID_AFECTACION").val(),
        //XID_PARTE_AERONAVE: $("#XID_PARTE_AERONAVE").val(),
        //DESC_PARTE_AERONAVE: $("#DESC_PARTE_AERONAVE").val(),
        FLG_TRIP_NOTIFICADA: $('#FLG_TRIP_NOTIFICADA').is(':checked') == true ? true : false
    }
    console.log(T_GENM_AFECTACION);

    var l_Parte_Aeronave = [];
    $('input[name*="chkParteAeronave"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');
            var T_GEND_AERONAVE_AFECTADA = {
                XID_AERONAVE_AFECTADA: array_inspeccion[0],
                ID_PARTE_AERONAVE: array_inspeccion[1],
                XID_AFECTACION: $("#XID_AFECTACION").val(),
                DESCRIPCION: $("#DESC_OTRA_PARTE").val()
            }
            l_Parte_Aeronave.push(T_GEND_AERONAVE_AFECTADA);
        }
    });
    console.log(l_Parte_Aeronave);

    var l_Consecuencia = [];
    $('input[name*="chkConsecuencia"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');
            var T_GEND_CONSE_AFECTADA = {
                XID_CONSE_AFECTADA: array_inspeccion[0],
                ID_CONSECUENCIA_VUELO: array_inspeccion[1],
                XID_AFECTACION: $("#XID_AFECTACION").val(),
                DESCRIPCION: $("#DESC_OTRO").val()
            }
            l_Consecuencia.push(T_GEND_CONSE_AFECTADA);
        }
    });
    console.log(l_Consecuencia);

    var T_GENM_DATOS_BASICO_NO = {
        XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
        ID_AERONAVE_PA: $("#ID_AERONAVE_PA").val(),
        MATRICULA: $("#MATRICULA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
        ID_AERODROMO_DESTINO: $("#ID_AERODROMO_DESTINO").val(),
        FLG_MATRICULA_DGAC: $('#FLG_MATRICULA_DGAC').is(':checked') == true ? true : false,
        DESC_CAUSA_FALLO: $("#DESC_CAUSA_FALLO").val(),
        XID_FASE_VUELO: $("#XID_FASE_VUELO").data("kendoComboBox").value(),
        NIVEL_VUELO_ALTITUD: $("#NIVEL_VUELO_ALTITUD").val(),
        PISTA_UTILIZADA: $("#PISTA_UTILIZADA").val(),
        RUMBO: $("#RUMBO").val(),
        IAS: $("#IAS").val(),
        NRO_PASAJERO: $("#NRO_PASAJERO").val(),
        NRO_TRIPULANTE: $("#NRO_TRIPULANTE").val()
    }

    var T_GENM_DATOS_MOTOR_NO = {
        XID_DATOS_MOTOR_NO: $("#o_T_GENM_DATOS_MOTOR_NO_XID_DATOS_MOTOR_NO").val(),
        XID_DATOS_BASICO_NO: $("#XID_DATOS_BASICO_NO").val(),
        NUMERO_SERIE: $("#o_T_GENM_DATOS_MOTOR_NO_NUMERO_SERIE").val(),
        DESC_FABRICANTE_MOT: $("#o_T_GENM_DATOS_MOTOR_NO_DESC_FABRICANTE_MOT").val(),
        DESC_MODELO_MOT: $("#o_T_GENM_DATOS_MOTOR_NO_DESC_MODELO_MOT").val()
    }
    
    //Datos Ambientales
    var T_GENM_DATOS_AMBIENTALES_NO = {
        XID_DATOS_AMBIENTALES_NO: $("#XID_DATOS_AMBIENTALES_NO").val(),
        DIRECCION_AMB: $("#DIRECCION_AMB").val(),
        VELOCIDAD_AMB: $("#VELOCIDAD_AMB").val(),
        XID_TIPO_NUBE: $("#XID_TIPO_NUBE").val(),
        ALTITUD_AMB: $("#ALTITUD_AMB").val(),
        UN_OCTAVO_AMB: $("#UN_OCTAVO_AMB").val(),
        XID_TIPO_PRECIPITACION: $("#XID_TIPO_PRECIPITACION").val(),
        XID_TIPO_INTENSIDAD: $("#XID_TIPO_INTENSIDAD").val(),
        XID_TIPO_CATEGORIA: $("#XID_TIPO_CATEGORIA").val(),
        VISIBILIDAD: $("#VISIBILIDAD").val(),
        XID_TIPO_VISIBILIDAD: $("#XID_TIPO_VISIBILIDAD").val(),
        XID_TIPO_NIEBLA: $("#XID_TIPO_NIEBLA").val(),
        XID_TIPO_TURBULENCIA: $("#XID_TIPO_TURBULENCIA").val(),
        TEMPERATURA: $("#TEMPERATURA").val()
    }
    console.log(T_GENM_DATOS_AMBIENTALES_NO);

    var o_T_GENM_SUCESO_NO = JSON.stringify(T_GENM_SUCESO_NO);
    var o_T_GENM_DATOS_AVES_NO = JSON.stringify(T_GENM_DATOS_AVES_NO);
    var o_T_GENM_AFECTACION = JSON.stringify(T_GENM_AFECTACION);
    var l_Parte_Aeronave = JSON.stringify(l_Parte_Aeronave);
    var l_Consecuencia = JSON.stringify(l_Consecuencia);
    var o_T_GENM_DATOS_BASICO_NO = JSON.stringify(T_GENM_DATOS_BASICO_NO);
    var o_T_GENM_DATOS_MOTOR_NO = JSON.stringify(T_GENM_DATOS_MOTOR_NO);
    var o_T_GENM_DATOS_AMBIENTALES_NO = JSON.stringify(T_GENM_DATOS_AMBIENTALES_NO);
    
    formData.append("o_Suceso", o_T_GENM_SUCESO_NO);
    formData.append("o_Aves", o_T_GENM_DATOS_AVES_NO);
    formData.append("o_Afectacion", o_T_GENM_AFECTACION);
    formData.append("l_Parte_Aeronave", l_Parte_Aeronave);
    formData.append("l_Consecuencia", l_Consecuencia);
    formData.append("o_Basico", o_T_GENM_DATOS_BASICO_NO);
    formData.append("o_Motor", o_T_GENM_DATOS_MOTOR_NO);
    formData.append("o_Ambiental", o_T_GENM_DATOS_AMBIENTALES_NO);

    var totalArchivo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalArchivo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento", file);
    }
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/NotificacionObligatoria/SaveIbisNO',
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

                window.location = "/BandejaSucesoNO/IndexIbis";
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });

}

function activarCheck(elemento, nombreText) {
    
    var chk = $(elemento).prop('checked');
    var array_check = elemento.value.split('|');

    if (array_check[1] == 99999) {
        if (chk) {
            $("#" + nombreText).val('');
            $("#" + nombreText).removeClass("hidden");
        }
        else {
            $("#" + nombreText).val('');
            $("#" + nombreText).addClass("hidden");
        }
    }
    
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
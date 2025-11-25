$(document).ready(function () {

    $('#file_declaracion').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 1,
        showPreview: false,
        //browseLabel: '',
        //removeLabel: '',
        //allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'],
    });

    $('#file_evento').fileinput({
        language: 'es',
        showUpload: false,
        //maxFileSize: 5242880,
        //maxFileCount: 5,
        showPreview: false,
        //browseLabel: '',
        //removeLabel: '',
        //allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png', 'mp3'],
    });

    $("#FECHA_INCIDENTE").css("width", "100%").kendoDatePicker({
        min: new Date(new Date().getFullYear(), 0, 1),
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    
    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $("#FECHA_NACIMIENTO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa - 18, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }

        }
    });
    
    $("#ID_CIUDAD_ORIGEN").kendoComboBox({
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

    $("#ID_CIUDAD_DESTINO").kendoComboBox({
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

    $("#XID_TIPO_DOCUMENTO").kendoComboBox({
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
                $("#NUMERO_DOCUMENTO").val('');
                $("#NOMBRES").val('');
                $("#APELLIDO_PATERNO").val('');
                $("#APELLIDO_MATERNO").val('');
                $("#ID_TIPO_GENERO").data("kendoComboBox").value('');
                $("#ID_NACIONALIDAD").data("kendoComboBox").value('');
                $("#FECHA_NACIMIENTO").data("kendoDatePicker").value('');
                $("#NOMBRES").toggleDisable();
                $("#APELLIDO_PATERNO").toggleDisable();
                $("#APELLIDO_MATERNO").toggleDisable();
            }
        }
    });

    $("#ID_NACIONALIDAD").kendoComboBox({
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

    $("#ID_TIPO_GENERO").kendoComboBox({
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

    $("#ConsultaDNI").click(function () {
        var DNI = $.trim($("#NUMERO_DOCUMENTO").val());
        var TIPODOC = $.trim($("#NUMERO_DOCUMENTO").val());

        if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "")
        {
            bootbox.alert("<b>Debe seleccionar el tipo de documento.</b>");
        }
        else {
            if (DNI == "") {
                bootbox.alert("<b>Debe ingresar un número de documento.</b>");
            } else {
                $.ajax({
                    dataType: "json",
                    url: "/PasajeroPertubador/GetDatosPersona",
                    data: {
                        XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                        NUMERO_DOCUMENTO: DNI
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        $("#APELLIDO_PATERNO").focus();

                        if (!data.rpta) {
                            bootbox.alert(data.errores);

                            if (data.flg_conexion) {
                                //$("#btnAddRepresentante").toggleDisable();
                            } else {
                                $("#NOMBRES").val('');
                                $("#APELLIDO_PATERNO").val('');
                                $("#APELLIDO_MATERNO").val('');
                                $("#ID_TIPO_GENERO").data("kendoComboBox").value('');
                                $("#ID_NACIONALIDAD").data("kendoComboBox").value('');
                                $("#NOMBRES").toggleEnable();
                                $("#APELLIDO_PATERNO").toggleEnable();
                                $("#APELLIDO_MATERNO").toggleEnable();
                                //$("#btnAddRepresentante").toggleEnable();
                            }

                        } else {
                            var PERSONA_NATURAL = data.dato;
                            $("#APELLIDO_PATERNO").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                            $("#APELLIDO_MATERNO").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                            $("#NOMBRES").val(PERSONA_NATURAL.NOMBRE);
                            $("#ID_TIPO_GENERO").data("kendoComboBox").value('');
                            $("#ID_NACIONALIDAD").data("kendoComboBox").value('');
                            $("#FECHA_NACIMIENTO").data("kendoDatePicker").value('');
                        }
                        desbloqObject();
                    }
                });
            }
        }
        
    });

    $("#RefreshConsulta").click(function () {
        $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(true);
        $("#NUMERO_DOCUMENTO").prop('disabled', false)
        $("#NUMERO_DOCUMENTO").val('');
        $("#NOMBRES").val('');
        $("#APELLIDO_PATERNO").val('');
        $("#APELLIDO_MATERNO").val('');
        $("#ID_TIPO_GENERO").data("kendoComboBox").value('');
        $("#ID_NACIONALIDAD").data("kendoComboBox").value('');
        $("#FECHA_NACIMIENTO").data("kendoDatePicker").value('');
    });

    $("#btnSaveVuelo").click(function () {
        
        if (validaDatosVuelo()) {
            if (validFileTypeDecla()) {
                if (validSizeFileDecla()) {
                    if (validaDatosPasajero()) {
                        if (validaDatosConducta()) {
                            if (validaTipificacion()) {
                                if (validaOtraTipificacion()) {
                                    if (validaDatosIncidente()) {
                                        if (validFileTypeEve()) {
                                            if (validCantFileEve()) {
                                                if (validSizeFileEve()) {
                                                    if (validaDatosEvento()) {
                                                        if (validaOtraAccion()) {
                                                            saveGeneral();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        
                                    }
                                }
                            }
                        }
                    }
                }
            }            
        }
        


    });

    
    $("#btnBack").bind("click", function () {
        url = "/PasajeroPertubador/BandejaVuelo";
        window.location = url;
    });

    $("#btnBackEmpresa").bind("click", function () {
        url = "/PasajeroPertubador/Main";
        window.location = url;
    });

    $("#btnAddPasajero").click(function () {
        AddPasajero();
    });

    $("#gridPasajero").on("click", ".k-grid-EliminarPasajero", function (e) {
        e.preventDefault();
        var grid = $("#gridPasajero").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al pasajero" + dataItem.NOMBRES + " " + dataItem.APELLIDO_PATERNO + " " + dataItem.APELLIDO_MATERNO + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    loadPasajero();

    $(".clstipifica").click(function () {
        
        if ($(this).is(':checked')) {
            $("#OBS_TIPIFICACION").val('');
            $("#divObsTipifica").show();
        } else {
            $("#OBS_TIPIFICACION").val('');
            $("#divObsTipifica").hide();
        }

    });

    $(".clsaccion").click(function () {
       
        if ($(this).is(':checked')) {
            $("#OBS_ACCION").val('');
            $("#divObsAccion").show();
        } else {
            $("#OBS_ACCION").val('');
            $("#divObsAccion").hide();
        }

    });

});

function validaDatosVuelo() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#FECHA_INCIDENTE").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INCIDENTE").parents("span").addClass("valError");
        objData.push({ "FECHA_INCIDENTE": [{ ErrorMessage: "Debe ingresar una fecha de incidente" }] })
        $("#FECHA_INCIDENTE").focus();
    }

    if ($("#NRO_VUELO").val() == "") {
        flg = false;
        $("#NRO_VUELO").parents("span").addClass("valError");
        objData.push({ "NRO_VUELO": [{ ErrorMessage: "Debe ingresar el nro vuelo" }] })
        $("#NRO_VUELO").focus();
    }

    if ($("#ID_CIUDAD_ORIGEN").data("kendoComboBox").value() == null || $("#ID_CIUDAD_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CIUDAD_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CIUDAD_ORIGEN": [{ ErrorMessage: "Debe seleccionar la ciudad de origen" }] })
        $("#ID_CIUDAD_ORIGEN").data("kendoComboBox").focus();
    }

    if ($("#ID_CIUDAD_DESTINO").data("kendoComboBox").value() == null || $("#ID_CIUDAD_DESTINO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CIUDAD_DESTINO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CIUDAD_DESTINO": [{ ErrorMessage: "Debe seleccionar la ciudad de destino" }] })
        $("#ID_CIUDAD_DESTINO").data("kendoComboBox").focus();
    }

    if (flg) {
        $("#divErrorVuelo").hide();
    }
    else {
        $("#divErrorVuelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorVuelo"></ul>');
        errorAddJS("divErrorVuelo", "ulListaErrorVuelo", objData)
    }

    return flg;
}

function validaDatosPasajero() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var count = $("#gridPasajero").data("kendoGrid").dataSource.view().length;
    if (count == 0) {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar al menos un pasajero" }] })
        $("#NUMERO_DOCUMENTO").focus();
    }


    if (flg) {
        $("#divErrorPasajero").hide();
    }
    else {
        $("#divErrorPasajero").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPasajero"></ul>');
        errorAddJS("divErrorPasajero", "ulListaErrorPasajero", objData)
    }

    return flg;
}

function validaDatosConducta() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
        
    var listTipificacion = [];
    $('input[name*="chkTipificacion"]').each(function () {
        if ($(this).is(':checked')) {
            listTipificacion.push($(this).val());
        }
    });

    if (listTipificacion.length == 0) {
        flg = false;
        objData.push({ "chkTipificacion": [{ ErrorMessage: "Debe seleccionar al menos una tipificación" }] })
        
    } 
    
    if (flg) {
        $("#divErrorConducta").hide();
    }
    else {
        $("#divErrorConducta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorConducta"></ul>');
        errorAddJS("divErrorConducta", "ulListaErrorConducta", objData)
    }

    return flg;
}

function validaDatosEvento() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var listAccion = [];
    $('input[name*="chkAccion"]').each(function () {
        if ($(this).is(':checked')) {
            listAccion.push($(this).val());
        }
    });

    if (listAccion.length == 0) {
        flg = false;
        objData.push({ "chkAccion": [{ ErrorMessage: "Debe seleccionar al menos una acción" }] })
    } 

    if (flg) {
        $("#divErrorAccion").hide();
    }
    else {
        $("#divErrorAccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAccion"></ul>');
        errorAddJS("divErrorAccion", "ulListaErrorAccion", objData)
    }

    return flg;
}

function validaTipificacion() {
    var idtipifica = $("#XID_TIPIFICA").val();
    console.log(idtipifica);
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var cantidad = 0;

    var listTipificacion2 = [];
    $('input[name*="chkTipificacion2"]').each(function () {
        if ($(this).is(':checked')) {
            listTipificacion2.push($(this).val());
        }
    });

    var listTipificacion = [];
    $('input[name*="chkTipificacion"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');

            if (array_inspeccion[1] == idtipifica) {
                cantidad = 1;
            }
            
        }
    });

    if (cantidad == 1 && listTipificacion2.length == 0)
    {    
        flg = false;
        objData.push({ "chkTipificacion": [{ ErrorMessage: "Debe seleccionar las opciones de incumplimiento de ordenes" }] });
    } else
    {
        if (cantidad == 0 && listTipificacion2.length > 0)
        {
            flg = false;
            objData.push({ "chkTipificacion": [{ ErrorMessage: "Debe seleccionar la opcion de incumplimiento de ordenes" }] });
        }
    }

    if (flg) {
        $("#divErrorConducta").hide();
    }
    else {
        $("#divErrorConducta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorConducta"></ul>');
        errorAddJS("divErrorConducta", "ulListaErrorConducta", objData)
    }

    return flg;
}

function validaOtraTipificacion() {
    var chkEstado = $(".clstipifica").is(':checked');
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if (chkEstado) {
        if ($("#OBS_TIPIFICACION").val() == "") {
            flg = false;
            $("#OBS_TIPIFICACION").parents("span").addClass("valError");
            objData.push({ "OBS_TIPIFICACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
            $("#OBS_TIPIFICACION").focus();
        }
    }

    if (flg) {
        $("#divErrorConducta").hide();
    }
    else {
        $("#divErrorConducta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorConducta"></ul>');
        errorAddJS("divErrorConducta", "ulListaErrorConducta", objData)
    }

    return flg;
}

function validaOtraAccion() {
    var chkEstado = $(".clsaccion").is(':checked');
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if (chkEstado) {
        if ($("#OBS_ACCION").val() == "") {
            flg = false;
            $("#OBS_ACCION").parents("span").addClass("valError");
            objData.push({ "OBS_ACCION": [{ ErrorMessage: "Debe ingresar una observación" }] })
            $("#OBS_ACCION").focus();
        }
    }

    if (flg) {
        $("#divErrorAccion").hide();
    }
    else {
        $("#divErrorAccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAccion"></ul>');
        errorAddJS("divErrorAccion", "ulListaErrorAccion", objData)
    }

    return flg;
}


function validaDatosIncidente() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#OBS_INCIDENTE").val() == "") {
        flg = false;
        $("#OBS_INCIDENTE").parents("span").addClass("valError");
        objData.push({ "OBS_INCIDENTE": [{ ErrorMessage: "Debe ingresar el incidente" }] })
        $("#OBS_INCIDENTE").focus();
    }

    if (flg) {
        $("#divErrorIncidente").hide();
    }
    else {
        $("#divErrorIncidente").html('<strong>No se puede grabar</strong><ul id="ulListaErrorIncidente"></ul>');
        errorAddJS("divErrorIncidente", "ulListaErrorIncidente", objData)
    }

    return flg;
}

function saveGeneral() {

    var formData = new FormData();

    //Datos Suceso
    var T_GENM_VUELO_PERTUBADOR = {
        XID_VUELO_PERTUBADOR: $("#XID_VUELO_PERTUBADOR").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        RAZON_SOCIAL: $("#divRazonSocial p").html(),
        FECHA_INCIDENTE: $("#FECHA_INCIDENTE").data("kendoDatePicker").value(),
        NRO_VUELO: $("#NRO_VUELO").val(),
        ID_CIUDAD_ORIGEN: $("#ID_CIUDAD_ORIGEN").val(),
        ID_CIUDAD_DESTINO: $("#ID_CIUDAD_DESTINO").val(),
        OBS_INCIDENTE: $("#OBS_INCIDENTE").val(),
        OBS_TRIPULACION: $("#OBS_TRIPULACION").val(),
        ANIO_GEN: $("#ANIO_GEN").val(),
        NUMERO_GEN: $("#NUMERO_GEN").val()
    }
    console.log(T_GENM_VUELO_PERTUBADOR);

    //Grid Pasajero
    var l_Pasajero = [];
    var gridPasajero = $("#gridPasajero").data("kendoGrid");
    if (gridPasajero != null) {

        var gridPasajero = $("#gridPasajero").data("kendoGrid").dataSource.data();
        $.each(gridPasajero, function (index, item) {
            var T_GENM_PASAJERO_PERTUBADOR = {
                XID_PASAJERO_PERTUBADOR: item.XID_PASAJERO_PERTUBADOR,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                XID_PERSONA_JURIDICA: item.XID_PERSONA_JURIDICA,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NOMBRES: item.NOMBRES,
                APELLIDO_PATERNO: item.APELLIDO_PATERNO,
                APELLIDO_MATERNO: item.APELLIDO_MATERNO,
                ID_NACIONALIDAD: item.ID_NACIONALIDAD,
                ID_TIPO_GENERO: item.ID_TIPO_GENERO,
                XFECHA_NACIMIENTO: item.XFECHA_NACIMIENTO
            }
            l_Pasajero.push(T_GENM_PASAJERO_PERTUBADOR);
        });
    }

    console.log(l_Pasajero);

    var l_Tipificacion = [];
    $('input[name*="chkTipificacion"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');

            var T_GEND_TIPIFICACION_VUELO = {
                XID_TIPIFICACION_VUELO: array_inspeccion[0],
                XID_TIPIFICACION: array_inspeccion[1],
                OBSERVACION: $("#OBS_TIPIFICACION").val()
            }

            l_Tipificacion.push(T_GEND_TIPIFICACION_VUELO);
        }
    });
    console.log(l_Tipificacion);

   
    
    var l_Accion = [];
    $('input[name*="chkAccion"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');

            var T_GEND_ACCION_VUELO = {
                XID_ACCION_VUELO: array_inspeccion[0],
                XID_ACCION: array_inspeccion[1],
                OBSERVACION: $("#OBS_ACCION").val()
            }

            l_Accion.push(T_GEND_ACCION_VUELO);
        }
    });

    console.log(l_Accion);

    var o_T_GENM_VUELO_PERTUBADOR = JSON.stringify(T_GENM_VUELO_PERTUBADOR);
    var lPasajero = JSON.stringify(l_Pasajero);
    var lTipificacion = JSON.stringify(l_Tipificacion);
    var lAccion = JSON.stringify(l_Accion);

    formData.append("oVuelo", o_T_GENM_VUELO_PERTUBADOR);
    formData.append("lPasajero", lPasajero);
    formData.append("lTipificacion", lTipificacion);
    formData.append("lAccion", lAccion);

    var totalDeclaracion = document.getElementById("file_declaracion").files.length;
    
    for (var i = 0; i < totalDeclaracion; i++) {
        var file = document.getElementById("file_declaracion").files[i];
        formData.append("Documento_Declaracion", file);
    }

    var totalEvento = document.getElementById("file_evento").files.length;

    for (var i = 0; i < totalEvento; i++) {
        var file = document.getElementById("file_evento").files[i];
        formData.append("Documento_Evento", file);
    }
    
    $.ajax({
        datatype: 'json',
        url: '/PasajeroPertubador/SaveVuelo',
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
                if (data.url) {

                    bootbox.alert({
                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/PasajeroPertubador/BandejaVuelo";
                        }
                    })

                    
                }
                else
                {
                    bootbox.alert({
                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/PasajeroPertubador/Main";
                        }
                    })
                    
                }

                
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });
    

}

function loadPasajero() {

    $("#gridPasajero").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PasajeroPertubador/ListarPasajero",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_VUELO_PERTUBADOR').val() });
            }
        },
        schema: {
            data: "l_PASAJERO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PASAJERO_PERTUBADOR: { type: "string" },
                    XID_TIPO_DOCUMENTO: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_NACIONALIDAD: { type: "string" },
                    ID_NACIONALIDAD: { type: "string" },
                    DESC_GENERO: { type: "string" },
                    ID_TIPO_GENERO: { type: "string" },
                    XFECHA_NACIMIENTO: { type: "string" }
                }
            }
        }

    });



    var grid = $("#gridPasajero").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_PASAJERO_PERTUBADOR",
                title: "XID_PASAJERO_PERTUBADOR",
                hidden: true
            },{
                field: "XID_TIPO_DOCUMENTO",
                title: "XID_TIPO_DOCUMENTO",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NUMERO DOCUMENTO",
                flex: 1
            }, {
                field: "DESC_NACIONALIDAD",
                title: "NACIONALIDAD",
                flex: 1
            }, {
                field: "ID_NACIONALIDAD",
                title: "ID_NACIONALIDAD",
                hidden: true
            }, {
                field: "DESC_GENERO",
                title: "SEXO",
                flex: 1
            }, {
                field: "ID_TIPO_GENERO",
                title: "ID_TIPO_GENERO",
                hidden: true
            }, {
                field: "XFECHA_NACIMIENTO",
                title: "FECHA NACIMIENTO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarPasajero' data-toggle='tooltip' data-placement='bottom' title='Eliminar Pasajero'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddPasajero() {
    if (ValidaPasajero()) {
        
        var gridDatos = $("#gridPasajero").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridDatos, function (index, item) {
            if ($.trim(item.DESC_TIPO_DOCUMENTO + '-' + item.NUMERO_DOCUMENTO) == $.trim($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").text() + '-' + $("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("El numero de documento ya esta agregada");
                flg = false;
                return false;
            }
        })

        if (flg) {
            $("#gridPasajero")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_PASAJERO_PERTUBADOR: "",
                            XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                            NOMBRES: $("#NOMBRES").val(),
                            APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
                            APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
                            DESC_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").text(),
                            NUMERO_DOCUMENTO:  $("#NUMERO_DOCUMENTO").val(),
                            DESC_NACIONALIDAD: $("#ID_NACIONALIDAD").data("kendoComboBox").text(),
                            ID_NACIONALIDAD: $("#ID_NACIONALIDAD").val(),
                            DESC_GENERO: $("#ID_TIPO_GENERO").data("kendoComboBox").text(),
                            ID_TIPO_GENERO: $("#ID_TIPO_GENERO").val(),
                            XFECHA_NACIMIENTO: $("#FECHA_NACIMIENTO").val()
                        });
            LimpiarPasajero();
            //$("#XID_AERONAVE_PA").data("kendoComboBox").value('');
        }

    }
}

function LimpiarPasajero() {

    $("#XID_PASAJERO_PERTUBADOR").val('');
    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value('');
    $("#NOMBRES").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#NUMERO_DOCUMENTO").val('');
    $("#ID_NACIONALIDAD").data("kendoComboBox").value('');
    $("#ID_TIPO_GENERO").data("kendoComboBox").value('');
    $("#FECHA_NACIMIENTO").data("kendoDatePicker").value('');

}

function ValidaPasajero() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] })
        $("#XID_TIPO_DOCUMENTO").focus();
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
        $("#NUMERO_DOCUMENTO").focus();
    }
    if ($("#NOMBRES").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRES": [{ ErrorMessage: "Debe ingresar el nombre" }] })
        $("#NOMBRES").focus();
    }
    if ($("#APELLIDO_PATERNO").val().trim() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO": [{ ErrorMessage: "Debe ingresar el apellido paterno" }] })
        $("#APELLIDO_PATERNO").focus();
    }
    if ($("#ID_NACIONALIDAD").data("kendoComboBox").value() == null || $("#ID_NACIONALIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_NACIONALIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_NACIONALIDAD": [{ ErrorMessage: "Debe seleccionar la nacionalidad" }] })
        $("#ID_NACIONALIDAD").focus();
    }
    if ($("#ID_TIPO_GENERO").data("kendoComboBox").value() == null || $("#ID_TIPO_GENERO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_GENERO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_GENERO": [{ ErrorMessage: "Debe seleccionar el sexo" }] })
        $("#ID_TIPO_GENERO").focus();
    }
    if ($("#FECHA_NACIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_NACIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_NACIMIENTO": [{ ErrorMessage: "Debe ingresar una fecha de nacimiento" }] })
        $("#FECHA_NACIMIENTO").focus();
    }
    


    if (flg) {
        $("#divErrorPasajero").hide();
    }
    else {
        $("#divErrorPasajero").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPasajero"></ul>');
        errorAddJS("divErrorPasajero", "ulListaErrorPasajero", objData)
    }

    return flg;

}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/PasajeroPertubador/DownloadArchivo?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function validFileTypeDecla() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var allowedExtensions = ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'];

    // Obtener los archivos del primer campo de archivo
    var files1 = document.getElementById("file_declaracion").files;
    for (var i = 0; i < files1.length; i++) {
        var file = files1[i];
        var fileExtension = file.name.split('.').pop().toLowerCase();
        if (allowedExtensions.indexOf(fileExtension) === -1) {
            flg = false;
            objData.push({ "file_declaracion": [{ ErrorMessage: "El archivo " + file.name + " tiene una extensión no permitida." }] });
            $("#file_declaracion").focus();
        }
    }


    if (flg) {
        $("#divErrorVuelo").hide();
    } else {
        $("#divErrorVuelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorVuelo"></ul>');
        errorAddJS("divErrorVuelo", "ulListaErrorVuelo", objData);
    }

    return flg;
}

function validFileTypeEve() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var allowedExtensions = ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png', 'mp3'];

    // Obtener los archivos del primer campo de archivo
    var files1 = document.getElementById("file_evento").files;
    for (var i = 0; i < files1.length; i++) {
        var file = files1[i];
        var fileExtension = file.name.split('.').pop().toLowerCase();
        if (allowedExtensions.indexOf(fileExtension) === -1) {
            flg = false;
            objData.push({ "file_evento": [{ ErrorMessage: "El archivo " + file.name + " tiene una extensión no permitida." }] });
            $("#file_evento").focus();
        }
    }


    if (flg) {
        $("#divErrorIncidente").hide();
    } else {
        $("#divErrorIncidente").html('<strong>No se puede grabar</strong><ul id="ulListaErrorIncidente"></ul>');
        errorAddJS("divErrorIncidente", "ulListaErrorIncidente", objData);
    }

    return flg;
}


function validCantFileEve() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_evento").files.length;
    console.log(totalFiles);

    if (parseInt(totalFiles) > 5) {
        flg = false;
        objData.push({ "file_evento": [{ ErrorMessage: "Ha excedido el límite de archivos permitidos (5)." }] })
        $("#file_evento").focus();
    }


    if (flg) {
        $("#divErrorIncidente").hide();
    }
    else {
        $("#divErrorIncidente").html('<strong>No se puede grabar</strong><ul id="ulListaErrorIncidente"></ul>');
        errorAddJS("divErrorIncidente", "ulListaErrorIncidente", objData)
    }

    return flg;
}


function validSizeFileDecla() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_declaracion").files.length;
    var maxSize = 5242880;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_declaracion").files[i];
        if (file.size > maxSize) {
            flg = false;
            objData.push({ "file_declaracion": [{ ErrorMessage: "El archivo " + file.name + " excede el tamaño máximo permitido." }] })
            $("#file_declaracion").focus();
        }

    }


    if (flg) {
        $("#divErrorVuelo").hide();
    }
    else {
        $("#divErrorVuelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorVuelo"></ul>');
        errorAddJS("divErrorVuelo", "ulListaErrorVuelo", objData)
    }

    return flg;
}


function validSizeFileEve() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;
    var totalFiles = document.getElementById("file_evento").files.length;
    var maxSize = 5242880;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_evento").files[i];
        if (file.size > maxSize) {
            flg = false;
            objData.push({ "file_evento": [{ ErrorMessage: "El archivo " + file.name + " excede el tamaño máximo permitido." }] })
            $("#file_evento").focus();
        }

    }


    if (flg) {
        $("#divErrorIncidente").hide();
    }
    else {
        $("#divErrorIncidente").html('<strong>No se puede grabar</strong><ul id="ulListaErrorIncidente"></ul>');
        errorAddJS("divErrorIncidente", "ulListaErrorIncidente", objData)
    }

    return flg;
}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 10000);
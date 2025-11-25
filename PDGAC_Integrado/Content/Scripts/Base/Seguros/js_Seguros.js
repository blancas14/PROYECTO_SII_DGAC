$(document).ready(function () {
    $("#txtFechaFinalVigencia").css("width", "100%").kendoDatePicker({
        depth: "year",
        start: "year",
        format: "MM/yyyy",
    });

    $("#txtFechaFinalVigencia").kendoMaskedTextBox({
        mask: "00/0000"
    });

    $(".KendoCombo").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
        },

    });

    gridConsultaSeguros('');

    $('#txtBuscarPorRazonSocial').typeahead({
        source: function (query, process) {
            return $.getJSON(
                '/PersonaJuridica/ListaPersonaJuridica',
                { filtro: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);

                });
        },
        displayText: function (item) { return item.label; }
    });

    $("#btnBuscarSeguro").click(function () {
        checkedIds = {};

        $(".k-state-selected input[type=checkbox]").each(function () {
            if (typeof this.checked != "undefined") {
                if (this.checked) {
                    this.checked = false;
                }
            }
        });
        $(".k-state-selected").removeClass("k-state-selected");
        cargarGridConsultaAeronaveSeguros();
    });


    $("#btnExportarSeguro").click(function () {
        Fn_ExportarSeguros();
    });

    $("#btnNuevoSeguro").bind("click", function () {
        NuevoRegistroRegistroModal();
    });

    $("#btnActSeguro").bind("click", function () {
        ActualizarRegistroModal();
    });

    $("#btnGrabarPoliza").click(function () {
        GrabarPoliza();
    });


    $("#btnAgregarCobertura").bind("click", function () {
        NuevoRegistroCobertura();
    });

    $("#btnGuardarCobertura").bind("click", function () {
        GuardarCobertura();
    });


    $('#txtPorMatriculaAeronave').typeahead({
        minLength: 4,
        source: function (query, process) {

            return $.ajax({
                datatype: 'json',
                url: '/CargaReportesRai/ListaMatricula',
                type: 'GET',
                contentType: "application/json",
                data: { filtro: query },
                beforeSend: function () {
                    $("#span_consulta").show();
                },
                success: function (data) {
                    $("#span_consulta").hide();
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            checkedIds = {};
            cargarGridConsultaAeronaveSeguros();
        }
        
    });

    
    $('#txtPorMatriculaAeronave').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($('#txtPorMatriculaAeronave').val()).length > 3) {
            checkedIds = {};
            cargarGridConsultaAeronaveSeguros();
        }
    });
    


    $("#txtMontocobertura").autoNumeric('init', { vMin: 0, vMax: 99999999999999, aSep: '' ,mDec: '2', aPad: false});

});


function Fn_ExportarSeguros() {
    

    var Id_Matricula = $('#txtPorMatriculaAeronave').val();
    var Id_RazonSocial = $("#txtBuscarPorRazonSocial").val();
    var Id_tipo_poliza = $("#XTIPO_VENCIMIENTO_POLIZA_BUSCAR").val();
    var Id_fec_fin = $("#txtFechaFinalVigencia").val();


        var strRuta = "/Seguros/ExporToExcelRPT?"
        strRuta += "txtMatricula=" + Id_Matricula;
        strRuta += "&txtRazonSocial=" + Id_RazonSocial;
        strRuta += "&tipo_poliza=" + Id_tipo_poliza;
        strRuta += "&fec_fin=" + Id_fec_fin;

        console.log(strRuta);
        window.open(strRuta);

}

function NuevoRegistroCobertura(){
    $("#contenedorModalCobertura").modal('show');
    $("#txtMontocobertura").val('');
    $("#XCOBERTURA_SEGURO").val(''),
    $("#XSEGUROS").val('');
    $("#XTIPO_COBERTURA").val('');
    $(".valError").removeClass("valError");
    $("#divErrorCobertura").hide();

}


var checkedIds = {};
var ListBandeja = [];

function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridConsultaSeguros").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        console.log("Bien");
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.id] = { "ID_SEGUROS": dataItem.XSEGUROS, "IDCONTREG": dataItem.XCONTREGISTRO, "IDAERONAVEPA": dataItem.XAERONAVE_PA, "MATRICULA": dataItem.MATRICULA, "XPERSONA_JURIDICA" : dataItem.XPERSONA_JURIDICA  };

    } else {
        console.log("Mal");
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
    }

    console.log("CheckedIdsFuncion");
    console.log(checkedIds);
}


function GrabarPoliza() {

    if (validarSeguro()) {
        bloquoteObject();
        $("#FECHA_INICIO_VIGENCIA").focus();
        $("#FECHA_FIN_VIGENICIA").focus();
        $("#OBSERVACION").focus();

        var KDPFECHA_INICIO_VIGENCIA = $("#FECHA_INICIO_VIGENCIA").data("kendoDatePicker");
        var KDPFECHA_FIN_VIGENICIA = $("#FECHA_FIN_VIGENICIA").data("kendoDatePicker");

        var FECHA_INICIO = new Date(1999, 1, 1);
        var FECHA_FIN = new Date(1999, 1, 1);

        FECHA_INICIO = KDPFECHA_INICIO_VIGENCIA.value();
        FECHA_FIN = KDPFECHA_FIN_VIGENICIA.value();


    var oSeguros = {
        XSEGUROS: $("#XSEGUROS").val(),
        XCOMPANIA_SEGUROS: $("#XCOMPANIA_SEGUROS").val(),
        FECHA_INICIO_VIGENCIA: FECHA_INICIO,
        FECHA_FIN_VIGENICIA: FECHA_FIN,
        //XTIPO_COBERTURA: $("#XTIPO_COBERTURA").val(),
        LIMITE_GEOGRAFICO: $("#LIMITE_GEOGRAFICO").val(),
        XTIPO_VENCIMIENTO_POLIZA: $("#XTIPO_VENCIMIENTO_POLIZA").val(),
        OBSERVACION: $("#OBSERVACION").val()
    };

    var objCoberturaAjax = [];
    var gridCobertura = $("#gridCobertura").data("kendoGrid").dataSource.data();
        
    $.each(gridCobertura, function (index, item) {
        
        var dataCobertura = {
            XCOBERTURA_SEGURO:item.XCOBERTURA_SEGURO,
            XSEGUROS: item.XSEGUROS,
            XTIPO_COBERTURA: item.XTIPO_COBERTURA,
            MONTO: item.MONTO
        }
        objCoberturaAjax.push(dataCobertura);
    });


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/Seguros/SavePoliza',
        type: 'POST',
        data: JSON.stringify({ objMatricula: ListBandeja, oSeguros: oSeguros, objCobertura: objCoberturaAjax }),
        beforeSend: function () {
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorSeguros", "ulListaErrorSeguros", data.errores);
                desbloqObject();
            } else {
                $("#contenedorModalRegistro").modal('hide');
                checkedIds = {};

                $(".k-state-selected input[type=checkbox]").each(function () {
                    if (typeof this.checked != "undefined") {
                        if (this.checked) {
                            this.checked = false;
                        }
                    }
                });
                $(".k-state-selected").removeClass("k-state-selected");
                //cargarGridConsultaAeronaveSeguros();
                $("body").find("#gridConsultaSeguros").data('kendoGrid').dataSource.read();
                desbloqObject();
                //window.location = window.location;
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


function NuevoRegistroRegistroModal() {
    $("#divErrorSeguros").hide();
    //var objData = [];
    //errorAddJS("divErrorSeguros", "ulListaErrorSeguros", objData)
    var grid = $("#gridConsultaSeguros").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridConsultaSeguros");
    var selectedItem = grid.dataItem(selectedRows[0]);



    if (selectedItem != undefined) {
                ListBandeja = [];
                console.log("checkedIds");
                console.log(checkedIds);
                $.each(checkedIds, function (index, item) {
                    if (item.ID_SEGUROS == "") {
                        seguros = " ";
                    } else {
                        seguros = item.ID_SEGUROS;
                    }

                    var T_GEND_AERONAVE_PA_BANDEJA = {
                        XSEGUROS: seguros,
                        XAERONAVE_PA: item.IDAERONAVEPA,
                        CONTREGISTRO: item.IDCONTREG,
                        MATRICULA: item.MATRICULA,
                        XPERSONA_JURIDICA: item.XPERSONA_JURIDICA
                    }

                    ListBandeja.push(T_GEND_AERONAVE_PA_BANDEJA);
                });


                $("#contenedorModalRegistro").modal('show');
                $("#FECHA_INICIO_VIGENCIA").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
                $("#FECHA_FIN_VIGENICIA").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
                $("#FECHA_INICIO_VIGENCIA").val('');
                $("#FECHA_FIN_VIGENICIA").val('');
                $("#XCOMPANIA_SEGUROS").val('');
                $("#LIMITE_GEOGRAFICO").val('');
                $("#XTIPO_VENCIMIENTO_POLIZA").val('');
                $("#OBSERVACION").val('');
                
                gridCobertura('');
                $("#gridCobertura").data('kendoGrid').dataSource.data([]);
       
    }
    else {
        //alert("Seleccione al menos un registro!!!");
        bootbox.alert("Seleccione un registro de la tabla");
    }

    
}

function ActualizarRegistroModal() {
    var banderaActualizarModel = 0;
    $("#divErrorSeguros").hide();
    var objData = [];
    $(".valError").removeClass("valError");
    //errorAddJS("divErrorSeguros", "ulListaErrorSeguros", objData)
    var grid = $("#gridConsultaSeguros").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridConsultaSeguros");

    var selectedItem = grid.dataItem(selectedRows[0]);
    if (selectedItem != undefined) {
        ListBandeja = [];
        var seguros = "";
        $.each(checkedIds, function (index, item) {
            console.log("ID_SEGUROS");
            console.log(item.ID_SEGUROS);
            if (item.ID_SEGUROS == "") {
                seguros = " ";
            } else {
                seguros = item.ID_SEGUROS;
                banderaActualizarModel = banderaActualizarModel + 1;
            }

            var T_GEND_AERONAVE_PA_BANDEJA = {
                XSEGUROS: seguros,
                XAERONAVE_PA: item.IDAERONAVEPA,
                CONTREGISTRO: item.IDCONTREG,
                MATRICULA: item.MATRICULA,
                XPERSONA_JURIDICA: item.XPERSONA_JURIDICA
            }

            ListBandeja.push(T_GEND_AERONAVE_PA_BANDEJA);
        });


        if (banderaActualizarModel > 0) {
            $("#contenedorModalRegistro").modal('show');
            $("#FECHA_INICIO_VIGENCIA").kendoDatePicker();
            $("#FECHA_FIN_VIGENICIA").kendoDatePicker();


            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Seguros/DetallePoliza',
                type: 'POST',
                data: JSON.stringify({ objMatricula: ListBandeja }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {

                        $("#XCOMPANIA_SEGUROS").val('');
                        $("#FECHA_INICIO_VIGENCIA").val('');
                        $("#FECHA_FIN_VIGENICIA").val('');
                        $("#LIMITE_GEOGRAFICO").val('');
                        $("#XTIPO_VENCIMIENTO_POLIZA").val('');
                        $("#OBSERVACION").val('');
                        gridCobertura('');
                        desbloqObject();
                    } else {

                        var dataseguro = data.l_seguros;
                        console.log(data);
                        $("#XSEGUROS").val(dataseguro[0].XSEGUROS);
                        $("#XCOMPANIA_SEGUROS").val(dataseguro[0].XCOMPANIA_SEGUROS);
                        $("#FECHA_INICIO_VIGENCIA").val(dataseguro[0].XFECHA_INICIO);
                        $("#FECHA_FIN_VIGENICIA").val(dataseguro[0].XFECHA_FIN);
                        $("#XTIPO_COBERTURA").val(dataseguro[0].XTIPO_COBERTURA);
                        $("#LIMITE_GEOGRAFICO").val(dataseguro[0].LIMITE_GEOGRAFICO);
                        $("#XTIPO_VENCIMIENTO_POLIZA").val(dataseguro[0].XTIPO_VENCIMIENTO_POLIZA);
                        $("#OBSERVACION").val(dataseguro[0].OBSERVACION);

                        gridCobertura(data.l_Gend_cobertura_Seguro);

                        desbloqObject();

                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });
        } else {
            bootbox.alert("Debe hacer clic en el botón Registrar Seguros");
        }     




    }
    else {
        //alert("Seleccione al menos un registro!!!");
        bootbox.alert("Seleccione un registro de la tabla");
    }


}

function NuevoModal() {

    $("#FECHA_INICIO_VIGENCIA").val('');
    $("#FECHA_FIN_VIGENICIA").val('');
    $("#LIMITE_GEOGRAFICO").val('');
    OBSERVACION: $("#OBSERVACION").val('');

}


function cargarGridConsultaAeronaveSeguros() {
    bloquoteObject();
    $("#gridConsultaSeguros").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Seguros/ListarSeguro",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ txtMatricula: $('#txtPorMatriculaAeronave').val(), txtRazonSocial: $("#txtBuscarPorRazonSocial").val(), tipo_poliza: $("#XTIPO_VENCIMIENTO_POLIZA_BUSCAR").val(), fec_fin: $("#txtFechaFinalVigencia").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_SEGUROS",
            total: "pageSize",
            type: 'json',
            model: {
                id: "XCONTREGISTRO",
                fields: {
                    XSEGUROS: { type: "string" },
                    XAERONAVE_PA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    MATRICULA: { type: "string" },
                    DESCRIPCION_COMPAÑIA : { type: "string" },
                    TIPO_VENCIMIENTO_POLIZA: { type: "string" }
                }
            }
        },
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    
    var grid = $("#gridConsultaSeguros").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        dataBound: function () {
            $.unblockUI();
            var count = grid.dataSource.total();
            if (count == 0 ) {
                bootbox.alert("No se encontraron datos");
            }
        },
        columns: [
            {
                title: "<div style='text-align:center;'>MARCAR <br><input id='header-chb', type='checkbox', class='check-box' title='Seleccionar las matrículas visibles en la tabla'/></div>",
                width: 100,
                template: "<input type='checkbox' class='checkbox' />"
            }, {
                field: "XSEGUROS",
                width: 90,
                title: "ID_SEGUROS",
                hidden: true
            }, {
                field: "XAERONAVE_PA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "ID_CONTREGISTRO",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                width: 90,
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                width: 120
            }, {
                field: "RAZON_SOCIAL",
                title: "RAZON SOCIAL",
                flex: 1
            }, {
                field: "DESCRIPCION_COMPAÑIA",
                title: "COMPAÑIA SEGURO",
                flex: 1
            }, {
                field: "TIPO_VENCIMIENTO_POLIZA",
                title: "TIPO DE VENCIMIENTO <br> DE POLIZA",
                width: 230
            }, {
                field: "XFECHA_FIN_VIGENICIA",
                title: "F. VIGENCIA",
                width: 120
            }]
    }).data("kendoGrid");

    //bind click event to the checkbox
    grid.table.on("click", ".checkbox", selectRow);


    $('#header-chb').change(function (ev) {
        console.log('check');
        var checked = ev.target.checked;
        $('.checkbox').each(function (idx, item) {
            if (checked) {
                if (!($(item).closest('tr').is('.k-state-selected'))) {
                    $(item).click();
                }
            } else {
                if ($(item).closest('tr').is('.k-state-selected')) {
                    $(item).click();
                }
            }
        });
    });


}


function gridConsultaSeguros(dataSeguro) {
    
    $("#gridConsultaSeguros").kendoGrid({
        sortable: true,
        resizable: true,
        dataSource: {
            data: dataSeguro,
            pageSize: 5
        },
        selectable: "multiple",
        sortable: true,
        pageable: true,
        columns: [
            {
                //title: "<input id='checkAll', type='checkbox', class='check-box' />",
                title: "MARCAR",
                width: 80,
                template: "<input type='checkbox' class='checkbox' />"
                //template: "# if(XSITUACIONBANDEJA == 1 ) {# <input type='checkbox' class='checkbox' /> #} else if(XSITUACIONBANDEJA == 3) {# <input type='checkbox' class='checkbox' /> #} else {# <div>&nbsp;</div> #} #"
                //template: "# if(XSITUACIONBANDEJA == 1 ) {# <input type='checkbox' class='checkbox' /> #} else {# <div>&nbsp;</div> #} #"
            }, {
                field: "XSEGUROS",
                width: 90,
                title: "ID_SEGUROS",
                hidden: true
            }, {
                field: "XAERONAVE_PA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "ID_CONTREGISTRO",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                width: 90,
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                width: 150
            }, {
                field: "RAZON_SOCIAL",
                title: "RAZON SOCIAL",
                width: 150
            }, {
                field: "DESCRIPCION_COMPAÑIA",
                title: "COMPAÑIA SEGURO",
                width: 150
            }, {
                field: "TIPO_VENCIMIENTO_POLIZA",
                title: "VENCIMIENTO POLIZA",
                width: 130
            }]
    });
}


function gridCobertura(data) {

    $("#gridCobertura").kendoGrid({
        sortable: true,
        resizable: true,
        selectable: "multiple",
        dataSource: {
            data: data,
            pageSize: 5
        },
        sortable: true,
        pageable: true,
        columns: [
            {
                field: "XCOBERTURA_SEGURO",
                width: 90,
                title: "ID_COBERTURA_SEGURO",
                hidden: true
            }, {
                field: "XSEGUROS",
                width: 90,
                title: "ID_SEGUROS",
                hidden: true
            },{
                field: "XTIPO_COBERTURA",
                width: 150,
                title: "ID_TIPO_COBERTURA",
                hidden: true
            }, {
                field: "TIPO_COBERTURA",
                title: "TIPO COBERTURA",
                width: 250
            }, {
                field: "MONTO",
                title: "MONTO",
                width: 100
            }, {
                title: "ELIMINAR",
                template: "<a class='k-button k-button-icontext k-grid-cancel' ><span class='k-icon k-cancel'></span>Eliminar</a>",
                width: 50
            }/*, {
                command: [{
                    name: "Eliminar",
                    //template: "<a style='margin-left:3px;' class='btn btn-primary btn-xs  k-grid-info'><span class='glyphicon glyphicon-hourglass'></span></a>",
                    imageClass: "k-icon k-i-close",
                    click: function (e) {
                        e.preventDefault();
                        var dataItem = this.dataItem($(e.target).closest("tr"));

                        bootbox.confirm("Esta seguro de eliminar la cobertura", function (result) {
                            var dataSource = $("#gridCobertura").data("kendoGrid").dataSource;
                            dataSource.remove(dataItem);
                            dataSource.sync();
                        });
                    }
                }], title: "ELIMINAR", width: 100
            }*/]
    });
}




$(document).on("click", "#gridCobertura .k-grid-cancel", function (e) {
    e.preventDefault();
    var grid = $("#gridCobertura").data("kendoGrid");
    var dataItem = grid.dataItem($(this).closest("tr"));
    console.log(dataItem);
    

    bootbox.confirm("¿Está seguro de eliminar la cobertura?", function (res) {
        if (res) {
            var dataSource = $("#gridCobertura").data("kendoGrid").dataSource;
            dataSource.remove(dataItem);
            dataSource.sync();
        }
    });

});



function validarSeguro() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var FechaInicial = isDate($("#FECHA_INICIO_VIGENCIA").val());
    var FechaFin = isDate($("#FECHA_FIN_VIGENICIA").val());


    if ($("#XCOMPANIA_SEGUROS").val().trim() == "") {
        flg = false;
        objData.push({ "XCOMPANIA_SEGUROS": [{ ErrorMessage: "Debe seleccionar la compañia de seguros" }] })
    }

    if (FechaInicial == false) {
        flg = false;
        objData.push({ "FECHA_INICIO_VIGENCIA": [{ ErrorMessage: "Debe ingresar una fecha de inicio válida" }] })
        $("#FECHA_INICIO_VIGENCIA").parents("span").addClass("valError");
    }
    if (FechaFin == false) {
        flg = false;
        objData.push({ "FECHA_FIN_VIGENICIA": [{ ErrorMessage: "Debe ingresar una fecha de fin válida" }] })
        $("#FECHA_FIN_VIGENICIA").parents("span").addClass("valError");
    }

    if ($("#LIMITE_GEOGRAFICO").val().trim() == "") {
        flg = false;
        objData.push({ "LIMITE_GEOGRAFICO": [{ ErrorMessage: "Debe seleccionar el límite geográfico" }] })
    }
    if ($("#XTIPO_VENCIMIENTO_POLIZA").val().trim() == "") {
        flg = false;
        objData.push({ "XTIPO_VENCIMIENTO_POLIZA": [{ ErrorMessage: "Debe ingresar el tipo de vencimiento póliza" }] })
    }
    
    if (validate_fechaMayorQue($("#FECHA_INICIO_VIGENCIA").val(), $("#FECHA_FIN_VIGENICIA").val()) == 0) {
        flg = false;
        objData.push({ "FECHA_INICIAL": [{ ErrorMessage: "La fecha inicial debe ser menor que la fecha de fin" }] })
        $("#FECHA_INICIO_VIGENCIA").parents("span").addClass("valError");
        $("#FECHA_FIN_VIGENICIA").parents("span").addClass("valError");
    }

    if ($("#gridCobertura").data("kendoGrid").dataSource.total() === 0) {
        flg = false;
        objData.push({ "gridCobertura": [{ ErrorMessage: "Debe ingresar al menos una cobertura" }] })
        $("#gridCobertura").parents("span").addClass("valError");
    }
    

    if (flg) {
        $("#divErrorSeguros").hide();
    }
    else {
        $("#divErrorSeguros").html('<strong>No se puede grabar</strong><ul id="ulListaErrorSeguros"></ul>');
        errorAddJS("divErrorSeguros", "ulListaErrorSeguros", objData)
    }
    return flg;
}

function validaCobertura() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var gridCobertura = $("#gridCobertura").data("kendoGrid").dataSource.data();

    
        $.each(gridCobertura, function (index, item) {
        if (item.XTIPO_COBERTURA == $("#XTIPO_COBERTURA option:selected").val()) {
            flg = false;
            //bootbox.alert("Debe seleccionar otro tipo de cobertura");
            objData.push({ "TIPO_COBERTURA": [{ ErrorMessage: "La cobertura que desea agregar ya esta registrada" }] })
        }
    });
    

    if ($("#XTIPO_COBERTURA").val().trim() == "") {
        flg = false;
        objData.push({ "XTIPO_COBERTURA": [{ ErrorMessage: "Debe seleccionar un tipo de cobertura" }] })
    }

    if ($("#txtMontocobertura").val().trim() == "") {
        flg = false;
        objData.push({ "txtMontocobertura": [{ ErrorMessage: "Debe seleccionar un monto para la cobertura" }] })
    }

    if (flg) {
        $("#divErrorCertificacion").hide();
    }
    else {
        $("#divErrorCobertura").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCobertura"></ul>');
        errorAddJS("divErrorCobertura", "ulListaErrorCobertura", objData)
    }

    return flg;
}

function GuardarCobertura() {

    
    if (validaCobertura()) {

    $("#gridCobertura")
                       .data("kendoGrid")
                       .dataSource
                       .insert({
                           XCOBERTURA_SEGURO: $("#XCOBERTURA_SEGURO").val(),
                           XSEGUROS: $("#XSEGUROS").val(),
                           XTIPO_COBERTURA: $("#XTIPO_COBERTURA option:selected").val(),
                           TIPO_COBERTURA: $("#XTIPO_COBERTURA option:selected").text(),
                           MONTO: $("#txtMontocobertura").val()
                       });
    $("#contenedorModalCobertura").modal('hide');
    }
}


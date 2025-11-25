$(document).ready(function () {
    var anioSeleccionado = $("#txtAnioSeleccionado").val();
    
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    if (anioSeleccionado !== '' && !isNaN(anioSeleccionado)) {
        var anio = parseInt(anioSeleccionado);

        var fechaInicio = new Date(anio, 0, 1);
        var fechaFin = new Date(anio, 11, 31);

        var datepickerIni = $("#txtFechaIni").data("kendoDatePicker");
        var datepickerFin = $("#txtFechaFin").data("kendoDatePicker");


        if (datepickerIni && datepickerFin) {
            datepickerIni.min(fechaInicio);
            datepickerIni.max(fechaFin);
            datepickerIni.value(fechaInicio);

            datepickerFin.min(fechaInicio);
            datepickerFin.max(fechaFin);
            datepickerFin.value(fechaFin);
        } else {
            $("#txtFechaIni").kendoDatePicker({
                min: fechaInicio,
                max: fechaFin,
                value: fechaInicio
            });

            $("#txtFechaFin").kendoDatePicker({
                min: fechaInicio,
                max: fechaFin,
                value: fechaFin
            });
        }
    }

    $("#txtAerodromo").kendoComboBox({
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

    $("#txtAnio").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');

                var lObjeto = [];
                var multiselect = $("#txtNumero").data("kendoComboBox");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            } else {
                var anioSeleccionado = cmb.text();
                if ($.trim(anioSeleccionado) !== "" && !isNaN(anioSeleccionado)) {
                    var anio = parseInt(anioSeleccionado);

                    var fechaInicio = new Date(anio, 0, 1);
                    var fechaFin = new Date(anio, 11, 31);

                    var datepickerIni = $("#txtFechaIni").data("kendoDatePicker");
                    var datepickerFin = $("#txtFechaFin").data("kendoDatePicker");

                    datepickerIni.min(fechaInicio);
                    datepickerIni.max(fechaFin);
                    datepickerFin.min(fechaInicio);
                    datepickerFin.max(fechaFin);

                    datepickerIni.value(fechaInicio);
                    datepickerFin.value(fechaFin);
                }

                if ($.trim($("#txtAnio").data("kendoComboBox").value()) != "" && $("#txtAnio").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Notam/GetNumero',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $("#txtAnio").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var l_T_Genm_Numero = data.data;

                                var lObjeto = [];
                                $.each(l_T_Genm_Numero, function (index, value) {
                                    var oNumero = {
                                        value: value.ID_NOTAM,
                                        text: value.NUMERO_GENERADO
                                    }
                                    lObjeto.push(oNumero);
                                });


                                var multiselect = $("#txtNumero").data("kendoComboBox");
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
                    var multiselect = $("#txtNumero").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtNumero").kendoComboBox({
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

    $("#btnRegNotam").click(function () {

        modalAjaxRequestGet("/Notam/addNotam", "", "", "");

    });
    
    $("#btnVerSuceso").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/BandejaSucesoNO/IndexAdmin';

            var url = urlx + '?Index=' + itemDatadetalle.XID_SUCESO_NO + '&Tipo=' + itemDatadetalle.ID_TIPO_SUCESO_NO;
            
            

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {
        
        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnExcelNotam").click(function () {

        if (validDatosExcel()) {
            if (validFecha()) {
                
                var Id_Aerodromo = $('#txtAerodromo').val();
                var Id_Ano = $('#txtAnio').val();
                var Id_Numero = $('#txtNumero').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = "/Notam/ExportarExcel?"

                strRuta += "Id_Aerodromo=" + Id_Aerodromo;
                strRuta += "&Id_Ano=" + Id_Ano;
                strRuta += "&Id_Numero=" + Id_Numero;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;

                window.open(strRuta);

            }
        }
    });

    $("#grid").on("click", ".k-grid-Editar", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_NOTAM);       

        modalAjaxRequestGet("/Notam/addNotam", "", "", 'Index=' + dataItem.XID_NOTAM);

    });


    $("#grid").on("click", ".k-grid-Seguimiento", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_NOTAM);

        modalAjaxRequestGet("/Notam/addSeguimiento", "", "", 'Index=' + dataItem.XID_NOTAM);

    });

    $("#btnLimpiar").click(function () {
        window.location = "/Notam/Index";        
    });

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Notam/ListaNotam",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Aerodromo: $('#txtAerodromo').val(),
                    Id_Ano: $('#txtAnio').val(),
                    Id_Numero: $('#txtNumero').val(),
                    str_fec_ini: $('#txtFechaIni').val(),
                    str_fec_fin: $('#txtFechaFin').val(),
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
                    XID_NOTAM: { type: "string" },
                    IATA: { type: "string" },
                    COMENTARIO: { type: "string" },
                    FECHA_HORA_INICIO: { type: "string" },
                    FECHA_HORA_FIN: { type: "string" },
                    NUMERO_GENERADO: { type: "string" },
                    LOGIN: { type: "string" },
                    FECHA_REGISTRO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_NOTAM",
                title: "XID_NOTAM",
                hidden: true
            }, {
                field: "NUMERO_GENERADO",
                title: "CÓDIGO",
                width: 110
            }, {
                field: "IATA",
                title: "AEROPUERTO",
                width: 120
            }, {
                field: "FECHA_HORA_INICIO",
                title: "FECHA INICIO",
                width: 130
            }, {
                field: "FECHA_HORA_FIN",
                title: "FECHA FIN",
                width: 130
            }, {
                field: "COMENTARIO",
                title: "COMENTARIO",
                flex: 1
            }, {
                field: "LOGIN",
                title: "USUARIO",
                width: 120
            }, {
                field: "FECHA_REGISTRO",
                title: "FECHA REGISTRO",
                width: 150
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Editar NOTAM'><span class='glyphicon glyphicon-pencil'></span></a> " +
                    "<a class='btn btn-success btn-xs k-grid-Seguimiento' data-toggle='tooltip' data-placement='bottom' title='Seguimiento'><span class='glyphicon glyphicon-signal'></span></a> " +
                            "</div>",
                width: 90
            }]
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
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

function validDatosExcel() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        
    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede descargar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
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
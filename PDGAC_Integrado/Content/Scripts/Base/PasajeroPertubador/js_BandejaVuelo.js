$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();
    
    $("#txtPersonaJuridica").kendoComboBox({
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

    $("#btnVerVuelo").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/PasajeroPertubador/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_VUELO_PERTUBADOR;

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {

        if (validDatos()) {
            cargarGrid();
        }
    });

    $("#btnExcelVuelo").click(function () {

        if (validDatos()) {
            if (validFecha()) {

                var Id_Persona_Juridica = $('#txtPersonaJuridica').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = "/PasajeroPertubador/DescargarVuelos?"
                strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;

                window.open(strRuta);

            }
        }
    });

    $("#grid").on("click", ".k-grid-DescargarVuelo", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var strRuta = "/PasajeroPertubador/DownloadDocumento?"
            strRuta += "Index=" + itemData.XID_VUELO_PERTUBADOR;
            window.open(strRuta);
        }     

    });

    $("#grid").on("click", ".k-grid-Enviar", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var urlx = '/PasajeroPertubador/EnviarNotificacion';

            var url = urlx + '?Index=' + itemData.XID_VUELO_PERTUBADOR;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }

    });
    

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PasajeroPertubador/ListaPasajero",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Juridica: $('#txtPersonaJuridica').val(),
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
                    XID_VUELO_PERTUBADOR: { type: "string" },
                    XFECHA_INCIDENTE: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    NUMERO_GEN: { type: "string" },
                    NRO_VUELO: { type: "string" },
                    ID_PERSONA_JURIDICA: { type: "string" },
                    ID_ESTADO_REGISTRO: { type: "string" }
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
                field: "XID_VUELO_PERTUBADOR",
                title: "XID_VUELO_PERTUBADOR",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "EMPRESA",
                flex: 1
            }, {
                field: "XFECHA_INCIDENTE",
                title: "FECHA INCIDENTE",
                flex: 1
            }, {
                field: "NRO_VUELO",
                title: "NRO VUELO",
                flex: 1
            }, {
                field: "NUMERO_GEN",
                title: "NUMERO GENERADO",
                flex: 1
            }, {
                field: "ID_ESTADO_REGISTRO",
                title: "ID_ESTADO_REGISTRO",
                hidden: true
            }, {
                title: "...",
                template: "<div align=center> " +
                    "# if (ID_ESTADO_REGISTRO == 1) {# <a class='btn btn-default btn-xs k-grid-DescargarVuelo' data-toggle='tooltip' data-placement='bottom' title='DESCARGAR REPORTE' data-original-title='Descargar Reporte' ><span class='fa fa-file-pdf-o fa-2x'></span></a> " +
                          "# } " +
                          // " <a class='btn btn-default btn-xs k-grid-Enviar' data-toggle='tooltip' data-placement='bottom' title='ENVIAR CORREO' data-original-title='Enviar Correo' ><span class='fa fa fa-envelope-o fa-2x'></span></a> # } " +
                          "else{# #} #" +
                          "</div>",
                width: 100
            }],
        dataBound: function (e) {
            // get the index of the UnitsInStock cell
            var columns = e.sender.columns;
            var columnIndex = this.wrapper.find(".k-grid-header [data-field=" + "ID_ESTADO_REGISTRO" + "]").index();
            //console.log(columns);
            //console.log(columnIndex);

            // iterate the table rows and apply custom row and cell styling
            var rows = e.sender.tbody.children();
            for (var j = 0; j < rows.length; j++) {
                var row = $(rows[j]);
                var dataItem = e.sender.dataItem(row);

                var estado = dataItem.get("ID_ESTADO_REGISTRO");
                //var discontinued = dataItem.get("Discontinued");

                if (estado == 1) {
                    row.addClass("vueloCumplido");
                } else if (estado == 2) {
                    row.addClass("vueloPorCumplir");
                } 
                /*var cell = row.children().eq(columnIndex);
                cell.addClass(getUnitsInStockClass(units));
                */
            }

        }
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
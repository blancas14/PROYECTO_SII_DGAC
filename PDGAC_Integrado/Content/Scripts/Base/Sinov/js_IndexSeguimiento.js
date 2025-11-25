$(document).ready(function () {
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    cargarGrid();
    
    $("#btnBuscar").click(function () {
        
        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#grid").on("click", ".k-grid-Seguimiento", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem);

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
            url: "/Sinov/Seguimiento",
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                XID_SINOV_DGAC: dataItem.XID_SINOV_DGAC,
                NUM_GENERADO: dataItem.NUM_GENERADO
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    $("#grid").on("click", ".k-grid-VerRegCumplido", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem);
        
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
            url: "/Sinov/DataRegistro",
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                XID_SINOV_DGAC: dataItem.XID_SINOV_DGAC,
                NUM_GENERADO: dataItem.NUM_GENERADO,
                OBSERVACION: dataItem.OBSERVACION,
                DESC_FECHA_HORA: dataItem.DESC_FECHA_HORA,
                DESC_AERODROMO: dataItem.DESC_AERODROMO,
                DESC_CIUDAD: dataItem.DESC_CIUDAD,
                DESC_NOTIFICADOR: dataItem.DESC_NOTIFICADOR
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });
        
    });

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Sinov/ListaDataSinov",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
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
                    XID_SINOV_DGAC: { type: "string" },
                    DESC_NOTIFICADOR: { type: "string" },
                    DESC_FECHA_HORA: { type: "string" },
                    DESC_AERODROMO: { type: "string" },
                    DESC_CIUDAD: { type: "string" },
                    OBSERVACION: { type: "string" },
                    NUM_GENERADO: { type: "string" },
                    ID_SITUACION_FO: { type: "string" },
                    DESC_SITUACION_FO: { type: "string" },
                    NUM_GENERADO: { type: "string" },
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
                field: "XID_SINOV_DGAC",
                title: "XID_SINOV_DGAC",
                hidden: true
            }, {
                field: "NUM_GENERADO",
                title: "NÚMERO GENERADO",
                flex: 1
            }, {
                field: "DESC_NOTIFICADOR",
                title: "NOTIFICADOR",
                flex: 1
            }, {
                field: "DESC_FECHA_HORA",
                title: "FECHA OCURRENCIA",
                flex: 1
            }, {
                field: "DESC_AERODROMO",
                title: "AERÓDROMO",
                flex: 1
            }, {
                field: "DESC_CIUDAD",
                title: "CIUDAD",
                flex: 1
            }, {
                field: "OBSERVACION",
                title: "OBSERVACIÓN"
            }, {
                field: "ID_SITUACION_FO",
                title: "<div style='text-align:center;'><strong>SITUACIÓN</strong></div>",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';

                    if (dataItem.ID_SITUACION_FO === "2") {
                        claseCSS = 'badge badge-derivado';
                    }
                    if (dataItem.ID_SITUACION_FO === "4") {
                        claseCSS = 'badge badge-finalizado';
                    }
                    if (dataItem.ID_SITUACION_FO === "1") {
                        claseCSS = 'badge badge-tramite';
                    }

                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION_FO + '</span></div>';
                },
                width: 120
            },{
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-default btn-xs k-grid-VerRegCumplido' data-toggle='tooltip' data-placement='bottom' title='Ver Notificación'><span class='fa fa-eye'></span></a> " +
                            "<a class='btn btn-success btn-xs k-grid-Seguimiento' data-toggle='tooltip' data-placement='bottom' title='Seguimiento'><span class='fa fa-signal'></span></a> " +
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

    if ($("#txtTipoSuceso").data("kendoComboBox").value() == null || $("#txtTipoSuceso").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="txtTipoSuceso_listbox"]').parents("span").addClass("valError");
        objData.push({ "txtTipoSuceso": [{ ErrorMessage: "Debe seleccionar un Tipo de Suceso" }] })
    }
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
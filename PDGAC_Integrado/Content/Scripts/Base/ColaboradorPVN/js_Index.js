var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            /*{
                width: 50,
                template: templateFunction,
            },*/
            { field: "XID_PERMISO_VUELO", hidden: true },
            { field: "XCONT_PERMISO", hidden: true },
            { field: "STR_EXPEDIENTE_TUPA", title: "Expediente", width: "120px" },
            { field: "RAZON_SOCIAL", title: "Razon Social", width: "250px" },
            { field: "DESC_AUTORIZACION", title: "Permiso", width: "200px" },
            { field: "STR_FEC_TRAMITE", title: "Fecha de Trámite", width: "120px" },
            {
                title: "Acciones"
                , width: "85px"
                //, template: '<a class="btn btn-success btn-xs" onClick="showPVN(' + "'" + '#:XCONT_PERMISO#' + "'," + "'" + '#:ID_TIPO_AMBITO#' + "'" + ');"><span title="Ver detalle del permiso" class="glyphicon glyphicon-eye-open"></span></a>'
                , template: TemplateShowPV

            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/ColaboradorPVN/ListarConceptoPagoOnline",
                        type: "GET",
                        data: function () {
                            return {
                                RAZON_SOCIAL: $('#RAZON_SOCIAL').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            pageable: {
                pageSize: 10
            },
            selectable: "simple"
        };

        grid.kendoGrid(gridOptions);

    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);
    };


    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

function showPVN(xid, tipo) {

    var class_btn = xid;

    var elemento = document.getElementById(class_btn);
    setDataItem(elemento);

    if (tipo == '1')
        var url = "/TramitePVN/DetalleTramite?xid=" + xid;
    else
        var url = "/TramitePVI/DetalleTramite?xid=" + xid;
        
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

function TemplateShowPV(dataItem) {

    var class_btn = dataItem.XCONT_PERMISO;

    var cell = "";
    var item = "";
    item += '<a id="' + class_btn + '" class="btn btn-success btn-xs" onClick="showPVN(' + "'" + dataItem.XCONT_PERMISO + "'," + "'" + dataItem.ID_TIPO_AMBITO + "'" + ');"><span title="Ver detalle del permiso" class="glyphicon glyphicon-eye-open"></span></a>'
    cell += item;
    return cell;
    
};

function templateFunction(dataItem) {
    var cell = "";
    var item = "";
    item += "<label>"
    item += "<input type='radio' class='radio' name='RbtnRadio' onclick='setDataItem(this);' value='" + dataItem.XID_PERMISO_VUELO + "' />";
    item += "</label>"
    cell += item;
    return cell;
};

function setDataItem(item) {
    //debugger;
    UnselectedRow();

    var grid = $("#ajaxDiv>div").data("kendoGrid");
    var row = $(item).closest("tr");
    row.addClass("k-state-selected");

    /*var dataItem = grid.dataItem(row);
    console.log(dataItem);
    */
}


function UnselectedRow() {
    $('.btn-success').each(function (idx, item) {
        $(item).closest('tr').removeClass("k-state-selected");
    });
}



$(function () {
    ajaxGrid.Initialize();

    $("#BusquedaConceptoPagoOnline").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnAtenderPVN").on("click", function (e) {

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var row = $(".k-state-selected").closest("tr");
        var dataItem = grid.dataItem(row);

        if (dataItem == null) return bootbox.alert("Seleccione un registro de la tabla");
       
        //bootbox.confirm("¿Estas seguro de realizar la atencion de Permiso de vuelo Nacional?", function (result) { 
        //});

        var url = $(this).attr('data-url') + '?XID_PERMISO_VUELO=' + dataItem.XID_PERMISO_VUELO + "&XID_DERIVACION_PERMISO_AUT=" + dataItem.XID_DERIVACION_PERMISO_AUT;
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

    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#RAZON_SOCIAL').val("");

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });
});
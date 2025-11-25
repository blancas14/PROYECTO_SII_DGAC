var total = 0;


var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_EVAL_PRACTICA_ONLINE", hidden: true },
            { field: "XID_SOLICITANTE_EVALUACION", hidden: true },            
            //{ field: "ARCHIVO_FOTO", title: "FOTO", width: "100px", template: '<img src="/Upload/foto_percard?img=#:ARCHIVO_FOTO#" width="100%"/>' },
            //{ field: "NOMBRE_SOLICITANTE", title: "SOLICITANTE", template: '<p>#:PERSONAL_AERONAUTICO#</p> #:TIPO_DOCUMENTO#: #:NUMERO_DOCUMENTO#' },
            { field: "NOMBRE_SOLICITANTE", width: "400px", title: "SOLICITANTE" },
            { field: "DESC_TDOCUMENTO", title: "TIPO DOCUMENTO" },
            { field: "NUM_DOCUMENTO", title: "Nº DOCUMENTO" },
            { field: "DESC_TRAMITE", width: "400px", title: "TRÁMITE" },
            { field: "XFECH_SOLICITUD", /*width: "110px", */title: "FECHA SOLICITUD" },
            { field: "CORREO",/* width: "180px", */title: "CORREO" },
            { field: "ID_ESTADO_SOLICITUD_EVAL",title: "ID_ESTADO_SOLICITUD_EVAL", hidden: false },
            { field: "FLG_TRAMITE", title: "TRAMITE", hidden: false },
            { field: "FLG_DERIVADO", title: "DERIVADO", hidden: false },
            { field: "FLG_PROGRAMADO", title: "PROGRAMADO", hidden: false },
            { field: "FLG_INSPECCIONADO", title: "INSPECCIONADO", hidden: false },
            { field: "ID_SITUACION_EVAL_PRACTICA", title: "ID_SITUACION_EVAL_PRACTICA", hidden: false }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/EvalPracticaOnline/ListarSolicitudEval",
                        type: "GET",
                        data: function () {
                            return {
                                NOMBRE_SOLICITANTE: $('#NOMBRE_SOLICITANTE').val(),
                                NUM_DOCUMENTO: $('#NUM_DOCUMENTO').val()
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
            dataBound: function(e) {
                // get the index of the UnitsInStock cell
                var columns = e.sender.columns;
                var columnIndex = this.wrapper.find(".k-grid-header [data-field=" + "ID_ESTADO_SOLICITUD_EVAL" + "]").index();
                //console.log(columns);
                //console.log(columnIndex);
                
                // iterate the table rows and apply custom row and cell styling
                var rows = e.sender.tbody.children();
                for (var j = 0; j < rows.length; j++) {
                    var row = $(rows[j]);
                    var dataItem = e.sender.dataItem(row);

                    var estado = dataItem.get("ID_ESTADO_SOLICITUD_EVAL");
                    var situacion = dataItem.get("ID_SITUACION_EVAL_PRACTICA");
                    var pagado = dataItem.get("FLG_TRAMITE");
                    
                    
                    if (estado == 21) {

                        if (pagado == "0") {
                            row.addClass("aprobado");
                        }else{
                            if (situacion == 2) {
                                row.addClass("pagado");
                            } else if (situacion == 3) {
                                row.addClass("expediente");
                            } else if (situacion == 4) {
                                row.addClass("derivado");
                            } else if (situacion == 5) {
                                row.addClass("programado");
                            } else if (situacion == 6) {
                                row.addClass("inspeccionado");
                            }
                        }
                        

                    } else {
                        if (estado == 1) {
                            row.addClass("pendiente");
                        } else if (estado == 22) {
                            row.addClass("desaprobado");
                        }
                    }
                    
                    
                    /*var cell = row.children().eq(columnIndex);
                    cell.addClass(getUnitsInStockClass(units));
                    */
                }
                
            },
            selectable: 'simple',
            pageable: {
                pageSize: 10
            }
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

$(function () {
    ajaxGrid.Initialize();

    $("#BusquedaConceptoEvaluacionOnline").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/EvalPracticaOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnVerSolicitud").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");
        
        var urlx = '/EvalPracticaOnline/VerSolicitud';

        var url = urlx + '?Index=' + selectedItem.XID_EVAL_PRACTICA_ONLINE;

        bloquoteObject();

        window.location = url;
        

        
    });

    $("#btnVerTramite").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

        if (selectedItem.FLG_TRAMITE == "0") return bootbox.alert("No ha realizado el pago");

        var urlx = '/EvalPracticaOnline/VerTramite';

        var url = urlx + '?Index=' + selectedItem.XID_EVAL_PRACTICA_ONLINE;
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

    $("#btnDerivar").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

        if (selectedItem.FLG_TRAMITE == "0") return bootbox.alert("No ha realizado pago");

        if (selectedItem.FLG_DERIVADO == "1") return bootbox.alert("Ya se encuentra derivado la solicitud");

        if (selectedItem.ID_ESTADO_SOLICITUD_EVAL == 21)
        {
            var urlx = '/EvalPracticaOnline/DerivarSolicitud';

            var url = urlx + '?Index=' + selectedItem.XID_EVAL_PRACTICA_ONLINE;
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
        else
        {
            return bootbox.alert("El registro seleccionado no se encuentra aproabada");
        }
        

        


    });

    $("#btnTrazabilidad").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

        //if (selectedItem.FLG_DERIVADO == "0") return bootbox.alert("No ha derivado la solicitud");

        var urlx = '/EvalPracticaOnline/TrazabilidadEvaluacion';

        var url = urlx + '?Index=' + selectedItem.XID_EVAL_PRACTICA_ONLINE;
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

        $('#PERSONAL_AERONAUTICO').val("");
        $('#NUMERO_DOCUMENTO').val("");

        $.ajax({
            dataType: "json",
            url: "/EvalPracticaOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    

});
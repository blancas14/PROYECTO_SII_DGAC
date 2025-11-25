$(document).ready(function () {
    CargarGridDrones();

    $("#btnBuscarDrones").submit(function (e) {
        e.preventDefault();
        CargarGridDrones();
    });

    $("#addNewOperador").click(function () {

        var url = $(this).attr('data-url');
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

    $("#addModifyOperador").click(function () {

        var dataDetalleDrones = $("#GridDrones").data("kendoGrid");
        var itemDataTipoDrones = dataDetalleDrones.dataItem(dataDetalleDrones.select());
        if (itemDataTipoDrones != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemDataTipoDrones.XID_OPERADOR_DRONES;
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
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    /**
     * Update: 23032022
     */
    $("#GridDrones").on("click", ".k-grid-ModificarOperadorRPAS", function (e) {
        e.preventDefault();
        var grid = $("#GridDrones").data("kendoGrid");
        var itemDataTipoDrones = grid.dataItem($(e.currentTarget).closest("tr"));

        var url = '/Drones/Operador?Index=' + itemDataTipoDrones.XID_OPERADOR_DRONES;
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
    $("#GridDrones").on("click", ".k-grid-EliminarOperadorRPAS", function (e) {
        e.preventDefault();
        var grid = $("#GridDrones").data("kendoGrid");
        var itemDataTipoDrones = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("<h3>¿Esta seguro que desea eliminar al Operador RPAS</h3>", function (res) {
            if (res) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Drones/EliminarOperador',
                    type: 'POST',
                    data: JSON.stringify({
                        Id_Operador_Drones: itemDataTipoDrones.XID_OPERADOR_DRONES
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.rpta) {
                            errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            CargarGridDrones();
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    console.log(jqxhr, textStatus, error);
                    desbloqObject();
                });
            }
        });
    });
});


function CargarGridDrones() {

    $("#GridDrones").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Drones/ListarOperadorDrones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objnNombre: $('#Nombres').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_OPERADOR_DRONES",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    ID_OPERADOR_DRONES: { type: "string" },
                    XID_OPERADOR_DRONES: { type: "string" },
                    NOMBRE_OPERADOR: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_ACREDITACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#GridDrones").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //detailTemplate: kendo.template($("#template").html()),
        //detailInit: detailInit,
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        //height: 400,
        columns: [
            {
                field: "XID_OPERADOR_DRONES",
                title: "XID_OPERADOR_DRONES",
                hidden: true
            }, {
                field: "NOMBRE_OPERADOR",
                title: "NOMBRE COMPLETO",
                width: 400
            }, {
                field: "TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NÚMERO DOCUMENTO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-primary btn-xs k-grid-ModificarOperadorRPAS' data-toggle='tooltip' data-placement='bottom' title='Modificar Operador RPAS'><i class='fa fa-edit'></i></a> " +
                    "<a class='btn btn-danger btn-xs k-grid-EliminarOperadorRPAS' data-toggle='tooltip' data-placement='bottom' title='Eliminar Operador RPAS'><i class='fa fa-trash'></i></a>",
                width: 100
            }]
    }).data("kendoGrid");

}
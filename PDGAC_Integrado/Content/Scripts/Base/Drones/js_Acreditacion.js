$(document).ready(function () {
    CargarGridAcreditacion();

    $("#btnBuscarDrones").submit(function (e) {
        e.preventDefault();
        CargarGridAcreditacion();
    });

    $("#addNewAcreditacion").click(function () {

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

    $("#addModifyAcreditacion").click(function () {


        var dataDetalleDrones = $("#GridDrones").data("kendoGrid");
        var itemDataTipoDrones = dataDetalleDrones.dataItem(dataDetalleDrones.select());
        if (itemDataTipoDrones != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemDataTipoDrones.XNUMERO_ACREDITACION;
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

});


function CargarGridAcreditacion() {

    $("#GridDrones").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Drones/ListarAcredtacionrDrones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objnNombre: $('#Nombres').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_ACREDITACION_DRONES",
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
                    XNUMERO_ACREDITACION: { type: "string" },
                    DES_NUMERO_ACREDITACION: { type: "string" },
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
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        columns: [
            {
                field: "XID_OPERADOR_DRONES",
                title: "XID_OPERADOR_DRONES",
                hidden: true
            }, {
                field: "XNUMERO_ACREDITACION",
                title: "XNUMERO_ACREDITACION",
                hidden: true
            }, {
                field: "NOMBRE_OPERADOR",
                title: "NOMBRE OPERADOR",
                flex: 1
            }, {
                field: "TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NÚMERO DOCUMENTO",
                flex: 1
            }, {
                field: "DES_NUMERO_ACREDITACION",
                title: "NUMERO ACREDITACIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}
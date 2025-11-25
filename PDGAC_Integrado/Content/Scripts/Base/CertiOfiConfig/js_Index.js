$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridConfiguracionCertiOfi();

    $("#gridConfiguracionCertiOfi").on("click", ".k-grid-UpdateConfiguracionCertiOfi", function (e) {
        e.preventDefault();

        var grid = $("#gridConfiguracionCertiOfi").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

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
            type: "GET",
            dataType: "html",
            url: "/CertiOfiConfig/ConfigCertiOfi?XID_CONFIGURACION_CERTI_OFI=" + dataItem.XID_CONFIGURACION_CERTI_OFI,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal("show");
            }
        });
    });
});

function buildGridConfiguracionCertiOfi() {
    $("#gridConfiguracionCertiOfi").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CertiOfiConfig/AjaxSearchConfiguracionCertiOfi"
            },
            parameterMap: function (options, operation) {
                return {
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_CONFIGURACION_CERTI_OFI: { type: "string" },
                    NOMBRE: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridConfiguracionCertiOfi").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CONFIGURACION_CERTI_OFI",
                title: "XID_CONFIGURACION_CERTI_OFI",
                hidden: true
            }, {

                field: "NOMBRE",
                title: "NOMBRE",
                width: 200
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-primary btn-sm k-grid-UpdateConfiguracionCertiOfi' data-toggle='tooltip' data-placement='bottom' title='Editar'><i class='fa fa-edit'></i></a> ",
                width: 80
            }]
    });
}

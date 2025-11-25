$(document).ready(function () {
    $(window).load(function () {

        $("#XID_TIPO_AMBITO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }

                cargarGridTipoPermiso();
            },
        });

        cargarGridTipoPermiso();

        $("#ModifyTipoDocPerimso").click(function () {

            var dataDetalleColorOjo = $("#gridTipoPermiso").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_PERMISO_AMBITO_AUT;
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
});

function cargarGridTipoPermiso() {

    $("#gridTipoPermiso").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AsociacionDocPermiso/ListarPermisoAmbito",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ XID_TIPO_AMBITO: $("#XID_TIPO_AMBITO").data("kendoComboBox").value(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_PERMISO_AMBITO_AUT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PERMISO_AMBITO_AUT: { type: "string" },
                    DESC_AMBITO: { type: "string" },
                    DESC_TIPO_AUTORIZACION: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoPermiso").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",

        columns: [
            {
                field: "XID_PERMISO_AMBITO_AUT",
                title: "ID_PERMISO_AMBITO_AUT",
                hidden: true
            }, {
                field: "DESC_AMBITO",
                title: "AMBITO",
                width: 100
            }, {
                field: "DESC_TIPO_AUTORIZACION",
                title: "PERMISO DE VUELO",
                width: 250
            }]
    }).data("kendoGrid");

}
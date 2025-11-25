
$(document).ready(function () {
    $(window).load(function () {
        CargarTreeView();
    });

    $("#btnResponsableDGAC").click(function () {
        var treeView = $("#treeview").data("kendoTreeView"),
            selected = treeView.select(),
            item = treeView.dataItem(selected);

        if (item) {
            var url = $(this).attr('data-url') + '?IndexMenu=' + item.id + '&nombre=' + item.text;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');
            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) 
                seccionModal = "#" + divModal;

            if (divContenedor) 
                seccionContenedor = "#" + divContenedor;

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
            bootbox.alert("Debe Seleccionar una Unidad Organica");
        }
    });
});
function CargarTreeView() {
    var datasource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                url: "/PvGestionMaestros/ListarTree",
                dataType: 'json',
                cache: false
            }
        },
        schema: {
            model: {
                id: 'id',
                hasChildren: 'hasChildren',
                children: 'items',
                fields: {
                    text: 'text'
                }
            }
        }
    });

    var treeview = $("#treeview").kendoTreeView({
        dataSource: datasource,
        dragAndDrop: false,
    });
}

function _GetInfoColaborador(xid_usuario) {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PvGestionMaestros/GetColaborador',
        type: 'POST',
        data: JSON.stringify({ xid_usuario: xid_usuario }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            $("#nomAccount").html(data.o_GENM_TRABAJADOR.NOMBRE_COMPLETO);
            $("#DirecAccount").html(data.o_GENM_TRABAJADOR.DIRECCION_MTC);
            $("#CoordiAccount").html(data.o_GENM_TRABAJADOR.COORDINACION_TECNICA);
            $("#CargoAccount").html(data.o_GENM_TRABAJADOR.CARGO);
            $("#EspecAccount").html(data.o_GENM_TRABAJADOR.ESPECIALIDAD);
            $("#CorreoAccount").html(data.o_GENM_TRABAJADOR.CORREO_TRABAJADOR);
            $("#imgAccount").attr("src", "data:image/png;base64," + data.o_GENM_TRABAJADOR.ARCHIVO_FOTO);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}
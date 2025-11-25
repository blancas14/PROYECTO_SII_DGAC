$(document).ready(function () {
    

    CargarTreeView();

    

    //$("#btnVistaPrevia").click(function () {
    //    $("#divLista").html("");

    //    var Index = $("#XID_LISTA_VERIFICACION_DSA").val();

    //    console.log(Index);


    //    $.ajax({
    //        datatype: 'json',
    //        contentType: "application/json",
    //        url: '/ContenidoListaDSA/VistaPrevia',
    //        type: 'POST',
    //        data: JSON.stringify({
    //            Index: Index
    //        }),
    //        beforeSend: function () {

    //        },
    //        success: function (data) {
    //            console.log(data);

    //            $("#divLista").show();
    //            $("#divLista").html(data.resultado);

    //        }
    //    }).fail(function (jqxhr, textStatus, error) {
    //        var err = textStatus + ', ' + error;
    //        console.log("Request Failed: " + err);
    //    });


    //});

    $("#btnCollapse").click(function () {
        console.log('9');
        var treeview = $("#treeview").data("kendoTreeView");
        treeview.collapse(document.getElementById("firstItem"));
        treeview.collapse(".k-item");
    });

    $("#btnExpand").click(function () {

        var treeview = $("#treeview").data("kendoTreeView");
        treeview.collapse(document.getElementById("firstItem"));
        treeview.expand(".k-item");
    });


});



function CargarTreeView() {
    var datasource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                url: "/ContenidoFormato/ListarTree?Index=" + $("#XID_FORMATO_AMBIENTAL").val(),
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
        dragAndDrop: true,
        drop: onDrop,
        dataBound: ondata,
        select: function (e) {
            //console.log('1');
            //$("#btnEditarContenido").toggleEnable();
            var id = $("#treeview").getKendoTreeView().dataItem(e.node).id;
            $("#XID_CONTENIDO_FORMATO").val(id);
            $("#btnEditarContenido").attr("data-url", "/ContenidoFormato/Contenido?Index=" + id);
        },
        messages: {
            loading: "Cargando..."
        }
    });

    console.log('3');
}


function CambiarUrl(EsNuevo) {
    var id = $("#IdOpcion").val();

    if (!EsNuevo) {
        atributoEditar = globalRutaServidor + "Opcion/Editar?IdOpcion=" + id + "&IdGrupoOpcion=0&IdAplicacion=" + $("#Id_Aplicacion").val();
    }
    else {
        atributoEditar = globalRutaServidor + "Opcion/Editar?IdOpcion=0&IdGrupoOpcion=" + id + "&IdAplicacion=" + $("#Id_Aplicacion").val();
    }

    $("#btnEditarContenido").attr("data-url", atributoEditar);
};

function EditarOpcion() {

    CambiarUrl(false);
    $("#btnEditarContenido").click();
};

function NuevaOpcion() {

    CambiarUrl(true);
    $("#btnEditarContenido").click();
};

function EliminarOpcion() { };

function VerPermisos() { };

function ondata() {

    var tree = $("#treeview").data("kendoTreeView");
    window.setTimeout(function () {
        $("#treeview").find(".k-item").each(
            function () {
                var e = tree.dataItem(this);
            });

        $('#context-menu').kendoContextMenu({
            target: ".k-item",
            select: function (e) {
                var sel = $(e.item).attr('id');

                if (sel == "modalNuevaOpcion") {
                    NuevaOpcion();
                }
                else if (sel == "modalEditarOpcion") {
                    EditarOpcion();
                }
                else if (sel == "modalEliminarOpcion") {
                    EliminarOpcion();
                }
                else {
                    VerPermisos();
                }
            },
            alignToAnchor: true,
        });

    }, 0);

    //tree.collapse(".k-item");
}



function MoverOpcion(IdSource, IdTarget, Psc) {

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/ContenidoFormato/MoverOpcionGrupo',
        type: 'POST',
        data: JSON.stringify({
            Id_Opcion_Source: IdSource,
            Id_Opcion_Target: IdTarget,
            Posicion: Psc
        }),
        beforeSend: function () {

        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                var data = $("#treeview").data('kendoTreeView');
                data.dataSource.read();

            }
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}

function onDrop(e) {

    var IdSource = $("#treeview").getKendoTreeView().dataItem(e.sourceNode).id;

    if ($("#treeview").getKendoTreeView().dataItem(e.dropTarget) == null) {
        return;
    }

    var IdTarget = $("#treeview").getKendoTreeView().dataItem(e.dropTarget).id;

    if (IdSource == IdTarget) {
        return;
    }

    /*
    var r = confirm("¿Está seguro de mover la opcion?");
    console.log(r);
    if (!r) {
        console.log('222');
        e.setValid();
        return;
    }
    */

    MoverOpcion(IdSource, IdTarget, e.dropPosition)

}

//$(document).on("click", "#btnVerLista", function () {

//    var Index = $("#XID_FORMATO_AMBIENTAL").val();
//    var strRuta = "/ContenidoFormato/DescargarListaVerificacion?";

//    strRuta += "Index=" + Index;
//    window.open(strRuta);

//});
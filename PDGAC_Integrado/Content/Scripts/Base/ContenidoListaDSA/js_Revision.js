$(function () {
    buildListViewRevision();
});

function buildListViewRevision() {
    $("#listViewRevision").html("");
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/ContenidoListaDSA/AjaxSearchRevision"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            },
            model: {
                fields: {
                    XID_LISTA_VERIFICACION_DSA: { type: "string" },
                    DESC_LISTA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FEC_REG: { type: "date" },
                    NOMBRE_LISTA: { type: "string" },
                    REVISION: { type: "number" },
                    FECHA_REVISION: { type: "date" },
                    COD_LISTA_PS: { type: "number" },
                    DESC_CT: { type: "string" },
                    DESC_TIPO_INSPECCION: { type: "string" },
                    DESC_GIRO: { type: "string" },
                    DESC_HABILITACION: { type: "string" }
                }
            }
        },
        schema: {
            data: "Revisiones",
            total: "TotalVirtual"
        },
        pageSize: 2,
        serverPaging: true
    });

    $("#pagerBusqueda").kendoPager({
        dataSource: dataSource,
        buttonCount: 1
    });

    $("#listViewRevision").kendoListView({
        dataSource: dataSource,
        template: kendo.template($("#template").html())
    });

    $("#listViewRevision").on("click", ".k-list-VerLista", function (e) {
        e.preventDefault();

        var listView = $("#listViewRevision").data("kendoListView");
        var oGenmListaVerificacionDSA = listView.dataItem($(e.currentTarget).closest("div"));
        console.log(oGenmListaVerificacionDSA);
        var strRuta = "/ContenidoListaDSA/DescargarListaVerificacion?Index=" + oGenmListaVerificacionDSA.XID_LISTA_VERIFICACION_DSA + "&Id_Tipo_Configuracion=" + oGenmListaVerificacionDSA.ID_TIPO_CONFIGURACION;

        window.open(strRuta);
    });
}


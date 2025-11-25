$(function () {
    buildListViewUserObject();

    $("#formBusqueda").submit(function (e) {
        e.preventDefault();
        buildListViewUserObject();
    });

    $("#OBJECT_TYPE").css("width", "100%").kendoDropDownList({
        change: function () {
            buildListViewUserObject();
        }
    });
});

function buildListViewUserObject() {
    $("#listViewBusqueda").html("");
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/Consultame/SearchObjetosUsuario"
            },
            parameterMap: function (options, operation) {
                return {
                    OBJECT_TYPE: $("#OBJECT_TYPE").val(),
                    OBJECT_NAME: $("#OBJECT_NAME").val()
                };
            }
        },
        schema: {
            data: "ObjetosUsuario",
            total: "TotalVirtual"
        },
        pageSize: 10
    });

    $("#pagerBusqueda").kendoPager({
        dataSource: dataSource,
        buttonCount: 1
    });

    $("#listViewBusqueda").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: kendo.template('<div class="list-group-item">#: OBJECT_NAME #</div>'),
        change: function () {
            buildPartiallResultadoTabla();
        }
    });
}

function buildPartiallResultadoTabla() {
    $("#partialResultadoTabla").html("");

    var listView = $("#listViewBusqueda").data("kendoListView");
    var selected = listView.select();
    if (selected.length > 0) {
        var index = $(selected[0]).index();
        var dataItem = listView.dataSource.view()[index];
        var objData = {
            OBJECT_NAME: dataItem.OBJECT_NAME,
            OBJECT_TYPE: $("#OBJECT_TYPE").val()
        };
        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/Consultame/ResultadoTabla",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $("#partialResultadoTabla").html(data);
                $(".code").highlight({
                    source: 1,
                    zebra: 1,
                    indent: "space",
                    list: "ol",
                    attribute: "data-language"
                });
            },
            complete: function (xhr, status) {
                desbloqObject();
            }
        });
    }
}
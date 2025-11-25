$(function () {
    $FRMSAVEACTIVIDADCARGO = $("#frmSaveActividadCargo");

    buildListViewActividadCargo();

    var maxLength = 2500;

    $("#DESCRIPCION", $FRMSAVEACTIVIDADCARGO).keyup(function (e) {
        var length = $(this).val().length;
        var length = maxLength - length;
        $("#chars", $FRMSAVEACTIVIDADCARGO).html(length + " caracteres restantes");
    });

    $(".cancel", $FRMSAVEACTIVIDADCARGO).click(function (e) {
        e.preventDefault();
        $("#listViewActividadCargo").data("kendoListView").clearSelection();
    });

    $(".trash", $FRMSAVEACTIVIDADCARGO).click(function (e) {
        e.preventDefault();
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $("#FLG_ESTADO", $FRMSAVEACTIVIDADCARGO).val("0");
                $("#frmSaveActividadCargo").trigger("submit");
            }
        });
    });

    $("#frmSaveActividadCargo").on("reset", function (e) {
        e.preventDefault();
        $("#XID_ACTIVIDAD_CARGO", $FRMSAVEACTIVIDADCARGO).val("");
        $('[data-ref="XID_ACTIVIDAD_CARGO"]', $FRMSAVEACTIVIDADCARGO).html("0000");
        $("#DESCRIPCION", $FRMSAVEACTIVIDADCARGO).val("");
        $("#chars", $FRMSAVEACTIVIDADCARGO).html("");
        $("#FLG_ESTADO", $FRMSAVEACTIVIDADCARGO).val("yes");
        $(".add", $FRMSAVEACTIVIDADCARGO).show();
        $(".trash", $FRMSAVEACTIVIDADCARGO).hide();
        $(".edit", $FRMSAVEACTIVIDADCARGO).hide();
        $("#frmSaveActividadCargo").find(".form-group").removeClass("has-error");
        $("#divError").hide();
    });

    $("#frmSaveActividadCargo").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_ACTIVIDAD_CARGO: $("#XID_ACTIVIDAD_CARGO", this).val(),
            XID_CARGO_DGAC: $("#XID_CARGO_DGAC", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).boolVal()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/CargoTrabajador/SaveActividadCargo",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveActividadCargo", data.Errors);
                } else {
                    buildListViewActividadCargo();
                    $("#divError").hide();
                    $("#frmSaveActividadCargo").trigger("reset");
                }
                desbloqObject();
            }
        });
    });
});

function buildListViewActividadCargo() {
    $("#listViewActividadCargo").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CargoTrabajador/ListarActividadCargo"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_CARGO_DGAC: $("#XID_CARGO_DGAC").val()
                };
            }
        }
    });

    $("#listViewActividadCargo").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: NRO_ACTIVIDAD #. #= excerpt(DESCRIPCION) #</div>',
        change: function (e) {
            $("#frmSaveActividadCargo").trigger("reset");
            var listView = e.sender;
            var element = listView.select();
            var dataItem = listView.dataItem(element[0]);
            if (dataItem) {
                $("#XID_ACTIVIDAD_CARGO", $FRMSAVEACTIVIDADCARGO).val(dataItem.XID_ACTIVIDAD_CARGO);
                $('[data-ref="XID_ACTIVIDAD_CARGO"]', $FRMSAVEACTIVIDADCARGO).html(leftPad(dataItem.NRO_ACTIVIDAD, 4));
                $("#DESCRIPCION", $FRMSAVEACTIVIDADCARGO).val(dataItem.DESCRIPCION);
                $(".add", $FRMSAVEACTIVIDADCARGO).hide();
                $(".trash", $FRMSAVEACTIVIDADCARGO).show();
                $(".edit", $FRMSAVEACTIVIDADCARGO).show();
            }
        },
        dataBound: function () {
            var total = dataSource.total();
            $("#infoActividadCargo").html(total);
        }
    });

    $("#listViewActividadCargo").kendoSortable({
        filter: ".list-group-item",
        cursor: "move",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.1);
        },
        change: function (e) {
            var listView = $("#listViewActividadCargo").data("kendoListView");
            var reorderedElements = $("#listViewActividadCargo").find(".list-group-item");
            var objData = [];
            reorderedElements.each(function (index) {
                var dataItem = listView.dataItem(this);
                if (dataItem) {
                    objData.push({
                        XID_ACTIVIDAD_CARGO: dataItem.XID_ACTIVIDAD_CARGO,
                        DESCRIPCION: dataItem.DESCRIPCION,
                        NRO_ACTIVIDAD: (index + 1)
                    });
                }
            });
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                url: "/CargoTrabajador/OrdenarActividadCargo",
                data: JSON.stringify(objData),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        showErrorModelState("frmSaveActividadCargo", data.Errors);
                    } else {
                        buildListViewActividadCargo();
                        $("#divError").hide();
                        $("#frmSaveActividadCargo").trigger("reset");
                    }
                    desbloqObject();
                }
            });
        }
    });
}
